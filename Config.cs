using System;
using System.IO;
using System.Web.Script.Serialization;
using Microsoft.Win32;

namespace AiQuotaTaskbar
{
    public sealed class AppConfig
    {
        public string BaseUrl = "";
        public string ApiKey = "";
        public string Timezone = "Asia/Shanghai";
        /// <summary>auto | 1d | 5h | 7d | quota</summary>
        public string Window = "auto";
        /// <summary>remaining | used</summary>
        public string DisplayMode = "remaining";
        public int RefreshSeconds = 30;
        public int TimeoutSeconds = 12;
        public int MaxSlots = 2;
        public string Currency = "$";
        public int Decimals = 2;
        public double? DailyLimit = null;
        /// <summary>Horizontal shift left from TrayNotifyWnd left edge (physical px). Useful to avoid overlapping another taskbar widget.</summary>
        public int OffsetX = 0;
        public bool Mock = false;
        /// <summary>auto | dark | light</summary>
        public string Theme = "auto";

        public static string AppDir
        {
            get { return AppDomain.CurrentDomain.BaseDirectory; }
        }

        public static string ConfigPath
        {
            get { return Path.Combine(AppDir, "config.json"); }
        }

        public static string LogPath
        {
            get { return Path.Combine(AppDir, "ai_quota.log"); }
        }

        private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string RunValueName = "AiQuotaTaskbar";

        public static AppConfig Load()
        {
            var cfg = new AppConfig();
            try
            {
                if (!File.Exists(ConfigPath))
                {
                    cfg.Save();
                    return cfg;
                }
                var text = File.ReadAllText(ConfigPath);
                var ser = new JavaScriptSerializer();
                var loaded = ser.Deserialize<AppConfig>(text);
                if (loaded != null) cfg = loaded;
                cfg.Normalize();
            }
            catch (Exception ex)
            {
                Log("Load config failed: " + ex.Message);
            }
            return cfg;
        }

        public void Normalize()
        {
            BaseUrl = (BaseUrl ?? "").Trim().TrimEnd('/');
            ApiKey = (ApiKey ?? "").Trim();
            Timezone = string.IsNullOrWhiteSpace(Timezone) ? "Asia/Shanghai" : Timezone.Trim();
            Window = string.IsNullOrWhiteSpace(Window) ? "auto" : Window.Trim().ToLowerInvariant();
            DisplayMode = string.Equals(DisplayMode, "used", StringComparison.OrdinalIgnoreCase) ? "used" : "remaining";
            if (RefreshSeconds < 5) RefreshSeconds = 5;
            if (RefreshSeconds > 3600) RefreshSeconds = 3600;
            if (TimeoutSeconds < 3) TimeoutSeconds = 3;
            if (TimeoutSeconds > 60) TimeoutSeconds = 60;
            if (MaxSlots < 1) MaxSlots = 1;
            if (MaxSlots > 2) MaxSlots = 2;
            if (string.IsNullOrEmpty(Currency)) Currency = "$";
            if (Decimals < 0) Decimals = 0;
            if (Decimals > 4) Decimals = 4;
            if (OffsetX < 0) OffsetX = 0;
            Theme = (Theme ?? "auto").Trim().ToLowerInvariant();
            if (Theme != "dark" && Theme != "light") Theme = "auto";
        }

        public void Save()
        {
            Normalize();
            var ser = new JavaScriptSerializer();
            var raw = ser.Serialize(this);
            var pretty = FormatJson(raw);
            var tmp = ConfigPath + ".tmp";
            File.WriteAllText(tmp, pretty, new System.Text.UTF8Encoding(false));
            if (File.Exists(ConfigPath))
                File.Replace(tmp, ConfigPath, null);
            else
                File.Move(tmp, ConfigPath);
        }

        private static string FormatJson(string json)
        {
            var sb = new System.Text.StringBuilder(json.Length + 64);
            int indent = 0;
            bool inStr = false;
            bool esc = false;
            foreach (char ch in json)
            {
                if (inStr)
                {
                    sb.Append(ch);
                    if (esc) esc = false;
                    else if (ch == '\\') esc = true;
                    else if (ch == '"') inStr = false;
                    continue;
                }
                if (ch == '"') { inStr = true; sb.Append(ch); }
                else if (ch == '{' || ch == '[') { sb.Append(ch); sb.Append("\r\n"); indent++; sb.Append(' ', indent * 2); }
                else if (ch == '}' || ch == ']') { sb.Append("\r\n"); indent--; sb.Append(' ', indent * 2); sb.Append(ch); }
                else if (ch == ',') { sb.Append(",\r\n"); sb.Append(' ', indent * 2); }
                else if (ch == ':') { sb.Append(": "); }
                else { sb.Append(ch); }
            }
            sb.Append("\r\n");
            return sb.ToString();
        }

        public static bool IsAutoStartEnabled()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, false))
                {
                    return key != null && key.GetValue(RunValueName) != null;
                }
            }
            catch { return false; }
        }

        public static void SetAutoStart(bool enabled)
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, true))
                {
                    if (key == null) return;
                    if (enabled)
                    {
                        var exe = System.Reflection.Assembly.GetExecutingAssembly().Location;
                        key.SetValue(RunValueName, "\"" + exe + "\"");
                    }
                    else
                    {
                        key.DeleteValue(RunValueName, false);
                    }
                }
            }
            catch (Exception ex)
            {
                Log("SetAutoStart failed: " + ex.Message);
            }
        }

        public static void Log(string msg)
        {
            try
            {
                // Keep log small (< 256 KB)
                var fi = new FileInfo(LogPath);
                if (fi.Exists && fi.Length > 262144)
                {
                    var old = LogPath + ".bak";
                    if (File.Exists(old)) File.Delete(old);
                    File.Move(LogPath, old);
                }
                File.AppendAllText(LogPath, string.Format("[{0:yyyy-MM-dd HH:mm:ss}] {1}{2}", DateTime.Now, msg, Environment.NewLine));
            }
            catch { }
        }
    }
}
