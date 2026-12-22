using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Web.Script.Serialization;

namespace AiQuotaTaskbar
{
    public sealed class QuotaWindow
    {
        public string Id = "";
        public string Label = "";
        public double Limit;
        public double Used;
        public double Remaining;
        public string ResetAt = "";

        public double RemainingRatio
        {
            get
            {
                if (Limit <= 0) return 0;
                var r = Remaining / Limit;
                return r < 0 ? 0 : (r > 1 ? 1 : r);
            }
        }

        public double UsedRatio
        {
            get
            {
                if (Limit <= 0) return 0;
                var r = Used / Limit;
                return r < 0 ? 0 : (r > 1 ? 1 : r);
            }
        }
    }

    public sealed class UsageSnapshot
    {
        public bool Ok;
        public bool NeedsKey;
        public string ErrorMessage = "";
        public string Status = "";
        public string Mode = "";
        public List<QuotaWindow> Windows = new List<QuotaWindow>();
        public List<QuotaWindow> DisplaySlots = new List<QuotaWindow>();
        public double TodayCost;
        public long TodayRequests;
        public long TodayTokens;
        public double TotalCost;
        public long TotalRequests;
        public double Rpm;
        public double Tpm;
        public DateTime FetchedAt = DateTime.Now;
        public bool IsMock;
    }

    public static class UsageClient
    {
        static UsageClient()
        {
            // Support HTTPS endpoints cleanly on .NET Framework 4.x
            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            }
            catch { }
        }

        public static UsageSnapshot Fetch(AppConfig cfg)
        {
            if (cfg.Mock)
            {
                return BuildMock(cfg);
            }

            if (string.IsNullOrWhiteSpace(cfg.BaseUrl))
            {
                return new UsageSnapshot
                {
                    Ok = false,
                    NeedsKey = true,
                    ErrorMessage = "未配置网关地址（右键 → 设置）",
                    FetchedAt = DateTime.Now
                };
            }

            if (string.IsNullOrWhiteSpace(cfg.ApiKey))
            {
                return new UsageSnapshot
                {
                    Ok = false,
                    NeedsKey = true,
                    ErrorMessage = "未配置 API Key（右键 → 设置）",
                    FetchedAt = DateTime.Now
                };
            }

            try
            {
                var tz = Uri.EscapeDataString(cfg.Timezone);
                var url = cfg.BaseUrl + "/v1/usage?timezone=" + tz;
                var req = (HttpWebRequest)WebRequest.Create(url);
                req.Method = "GET";
                req.Accept = "application/json";
                req.Headers["Authorization"] = "Bearer " + cfg.ApiKey;
                req.Timeout = cfg.TimeoutSeconds * 1000;
                req.ReadWriteTimeout = cfg.TimeoutSeconds * 1000;
                req.KeepAlive = true;
                req.UserAgent = "AiQuotaTaskbar/1.0";

                string body;
                using (var resp = (HttpWebResponse)req.GetResponse())
                using (var stream = resp.GetResponseStream())
                using (var reader = new StreamReader(stream))
                {
                    body = reader.ReadToEnd();
                }

                return ParseResponse(body, cfg);
            }
            catch (WebException wex)
            {
                var msg = wex.Message;
                try
                {
                    var http = wex.Response as HttpWebResponse;
                    if (http != null)
                    {
                        string errBody = "";
                        using (var s = http.GetResponseStream())
                        if (s != null)
                            using (var r = new StreamReader(s)) errBody = r.ReadToEnd();

                        if ((int)http.StatusCode == 401 || errBody.IndexOf("INVALID_API_KEY", StringComparison.OrdinalIgnoreCase) >= 0)
                            msg = "INVALID_API_KEY（请检查 API Key）";
                        else
                            msg = string.Format("HTTP {0}", (int)http.StatusCode);
                    }
                    else if (wex.Status == WebExceptionStatus.Timeout)
                    {
                        msg = "连接超时";
                    }
                    else if (wex.Status == WebExceptionStatus.ConnectFailure)
                    {
                        msg = "无法连接网关";
                    }
                }
                catch { }
                AppConfig.Log("Fetch error: " + msg);
                return new UsageSnapshot { Ok = false, ErrorMessage = msg, FetchedAt = DateTime.Now };
            }
            catch (Exception ex)
            {
                AppConfig.Log("Fetch exception: " + ex.Message);
                return new UsageSnapshot { Ok = false, ErrorMessage = ex.Message, FetchedAt = DateTime.Now };
            }
        }

        public static UsageSnapshot BuildMock(AppConfig cfg)
        {
            var snap = new UsageSnapshot
            {
                Ok = true,
                IsMock = true,
                Mode = "quota_limited",
                Status = "active",
                TodayCost = 1.63,
                TodayRequests = 107,
                TodayTokens = 7178283,
                TotalCost = 6647.17,
                TotalRequests = 40787,
                Rpm = 3,
                Tpm = 275224,
                FetchedAt = DateTime.Now
            };
            snap.Windows.Add(new QuotaWindow
            {
                Id = "1d",
                Label = "今日",
                Limit = 200.0,
                Used = 72.0,
                Remaining = 128.0,
                ResetAt = DateTime.Today.AddDays(1).ToString("yyyy-MM-ddTHH:mm:ss+08:00")
            });
            snap.Windows.Add(new QuotaWindow
            {
                Id = "7d",
                Label = "本周",
                Limit = 1400.0,
                Used = 798.0,
                Remaining = 602.0,
                ResetAt = DateTime.Today.AddDays(4).ToString("yyyy-MM-ddTHH:mm:ss+08:00")
            });
            SelectDisplaySlots(snap, cfg);
            return snap;
        }

        private static UsageSnapshot ParseResponse(string json, AppConfig cfg)
        {
            var ser = new JavaScriptSerializer();
            var root = ser.DeserializeObject(json) as Dictionary<string, object>;
            if (root == null)
                throw new InvalidDataException("响应不是有效的 JSON 对象");

            var snap = new UsageSnapshot
            {
                Ok = true,
                Mode = GetStr(root, "mode"),
                Status = GetStr(root, "status"),
                FetchedAt = DateTime.Now
            };

            // usage.today / usage.total / rpm / tpm
            var usage = GetDict(root, "usage");
            if (usage != null)
            {
                var today = GetDict(usage, "today");
                if (today != null)
                {
                    snap.TodayCost = GetDouble(today, "actual_cost", GetDouble(today, "cost", 0));
                    snap.TodayRequests = (long)GetDouble(today, "requests", 0);
                    snap.TodayTokens = (long)GetDouble(today, "total_tokens", 0);
                }
                var total = GetDict(usage, "total");
                if (total != null)
                {
                    snap.TotalCost = GetDouble(total, "actual_cost", GetDouble(total, "cost", 0));
                    snap.TotalRequests = (long)GetDouble(total, "requests", 0);
                }
                snap.Rpm = GetDouble(usage, "rpm", 0);
                snap.Tpm = GetDouble(usage, "tpm", 0);
            }

            // 1. rate_limits[]
            var rlObj = GetVal(root, "rate_limits");
            var rlArr = rlObj as object[];
            if (rlArr == null && rlObj is ArrayList)
                rlArr = ((ArrayList)rlObj).ToArray();

            if (rlArr != null)
            {
                foreach (var item in rlArr)
                {
                    var d = item as Dictionary<string, object>;
                    if (d == null) continue;
                    var win = GetStr(d, "window").ToLowerInvariant();
                    var limit = GetDouble(d, "limit", 0);
                    var used = GetDouble(d, "used", 0);
                    var rem = HasKey(d, "remaining") ? GetDouble(d, "remaining", limit - used) : (limit - used);
                    if (limit > 0)
                    {
                        snap.Windows.Add(new QuotaWindow
                        {
                            Id = win,
                            Label = WindowLabel(win),
                            Limit = limit,
                            Used = used,
                            Remaining = rem,
                            ResetAt = GetStr(d, "reset_at")
                        });
                    }
                }
            }

            // 2. subscription fallback (Sub2API subscription deployments)
            if (snap.Windows.Count == 0)
            {
                var sub = GetDict(root, "subscription");
                if (sub != null)
                {
                    AddSubWindow(snap, sub, "1d", "今日", "daily_limit_usd", "daily_usage_usd");
                    AddSubWindow(snap, sub, "7d", "本周", "weekly_limit_usd", "weekly_usage_usd");
                    AddSubWindow(snap, sub, "30d", "本月", "monthly_limit_usd", "monthly_usage_usd");
                }
            }

            // 3. quota fallback
            if (snap.Windows.Count == 0)
            {
                var q = GetDict(root, "quota");
                if (q != null)
                {
                    var limit = GetDouble(q, "limit", GetDouble(q, "total", 0));
                    var used = GetDouble(q, "used", snap.TodayCost);
                    var rem = HasKey(q, "remaining") ? GetDouble(q, "remaining", limit - used) : (limit - used);
                    if (limit > 0)
                    {
                        snap.Windows.Add(new QuotaWindow
                        {
                            Id = "quota",
                            Label = "总额",
                            Limit = limit,
                            Used = used,
                            Remaining = rem
                        });
                    }
                }
            }

            // 4. manual daily_limit fallback
            if (snap.Windows.Count == 0 && cfg.DailyLimit.HasValue && cfg.DailyLimit.Value > 0)
            {
                var limit = cfg.DailyLimit.Value;
                snap.Windows.Add(new QuotaWindow
                {
                    Id = "1d",
                    Label = "今日",
                    Limit = limit,
                    Used = snap.TodayCost,
                    Remaining = Math.Max(0, limit - snap.TodayCost)
                });
            }

            SelectDisplaySlots(snap, cfg);
            return snap;
        }

        private static void AddSubWindow(UsageSnapshot snap, Dictionary<string, object> sub, string id, string label, string limitKey, string usedKey)
        {
            var limit = GetDouble(sub, limitKey, 0);
            if (limit <= 0) return;
            var used = GetDouble(sub, usedKey, 0);
            snap.Windows.Add(new QuotaWindow
            {
                Id = id,
                Label = label,
                Limit = limit,
                Used = used,
                Remaining = Math.Max(0, limit - used)
            });
        }

        private static void SelectDisplaySlots(UsageSnapshot snap, AppConfig cfg)
        {
            snap.DisplaySlots.Clear();
            if (snap.Windows.Count == 0) return;

            if (cfg.Window != "auto")
            {
                foreach (var w in snap.Windows)
                {
                    if (string.Equals(w.Id, cfg.Window, StringComparison.OrdinalIgnoreCase))
                    {
                        snap.DisplaySlots.Add(w);
                        return;
                    }
                }
            }

            // Auto: prefer 1d first, then 5h or 7d or remaining windows up to MaxSlots
            string[] order = { "1d", "5h", "7d", "30d", "quota" };
            foreach (var key in order)
            {
                if (snap.DisplaySlots.Count >= cfg.MaxSlots) break;
                foreach (var w in snap.Windows)
                {
                    if (string.Equals(w.Id, key, StringComparison.OrdinalIgnoreCase) && !snap.DisplaySlots.Contains(w))
                    {
                        snap.DisplaySlots.Add(w);
                        break;
                    }
                }
            }
            foreach (var w in snap.Windows)
            {
                if (snap.DisplaySlots.Count >= cfg.MaxSlots) break;
                if (!snap.DisplaySlots.Contains(w)) snap.DisplaySlots.Add(w);
            }
        }

        private static string WindowLabel(string id)
        {
            switch (id)
            {
                case "1d": return "今日";
                case "5h": return "5小时";
                case "7d": return "本周";
                case "30d": return "本月";
                case "quota": return "总额";
                default: return id;
            }
        }

        private static bool HasKey(Dictionary<string, object> d, string k)
        {
            return d != null && d.ContainsKey(k) && d[k] != null;
        }

        private static object GetVal(Dictionary<string, object> d, string k)
        {
            object v;
            return d != null && d.TryGetValue(k, out v) ? v : null;
        }

        private static Dictionary<string, object> GetDict(Dictionary<string, object> d, string k)
        {
            return GetVal(d, k) as Dictionary<string, object>;
        }

        private static string GetStr(Dictionary<string, object> d, string k)
        {
            var v = GetVal(d, k);
            return v == null ? "" : Convert.ToString(v, CultureInfo.InvariantCulture);
        }

        private static double GetDouble(Dictionary<string, object> d, string k, double def)
        {
            var v = GetVal(d, k);
            if (v == null) return def;
            double res;
            if (v is double) return (double)v;
            if (v is float) return (float)v;
            if (v is decimal) return (double)(decimal)v;
            if (v is int) return (int)v;
            if (v is long) return (long)v;
            if (double.TryParse(Convert.ToString(v, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out res))
                return res;
            return def;
        }
    }
}
