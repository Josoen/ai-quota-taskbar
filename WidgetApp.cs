using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace AiQuotaTaskbar
{
    internal static class Native
    {
        public const int WS_POPUP = unchecked((int)0x80000000);
        public const int WS_EX_LAYERED = 0x00080000;
        public const int WS_EX_TOPMOST = 0x00000008;
        public const int WS_EX_TOOLWINDOW = 0x00000080;
        public const int WS_EX_NOACTIVATE = 0x08000000;

        public const int ULW_ALPHA = 0x00000002;
        public const byte AC_SRC_OVER = 0x00;
        public const byte AC_SRC_ALPHA = 0x01;

        public const int WM_DESTROY = 0x0002;
        public const int WM_SETCURSOR = 0x0020;
        public const int WM_MOUSEMOVE = 0x0200;
        public const int WM_LBUTTONDOWN = 0x0201;
        public const int WM_LBUTTONUP = 0x0202;
        public const int WM_RBUTTONUP = 0x0205;
        public const int WM_MOUSELEAVE = 0x02A3;
        public const int WM_DISPLAYCHANGE = 0x007E;
        public const int WM_DPICHANGED = 0x02E0;

        public const int HTCLIENT = 1;
        public static readonly IntPtr IDC_ARROW = new IntPtr(32512);
        public static readonly IntPtr IDC_SIZEWE = new IntPtr(32644);

        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOMOVE = 0x0002;
        public const uint SWP_NOZORDER = 0x0004;
        public const uint SWP_NOACTIVATE = 0x0010;
        public const uint SWP_SHOWWINDOW = 0x0040;
        public const uint SWP_HIDEWINDOW = 0x0080;
        public const uint SWP_NOOWNERZORDER = 0x0200;
        public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        public static readonly IntPtr DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = new IntPtr(-4);

        public const uint TME_LEAVE = 0x00000002;

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT { public int X, Y; }

        [StructLayout(LayoutKind.Sequential)]
        public struct SIZE { public int cx, cy; }

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT { public int Left, Top, Right, Bottom; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct BLENDFUNCTION
        {
            public byte BlendOp;
            public byte BlendFlags;
            public byte SourceConstantAlpha;
            public byte AlphaFormat;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct TRACKMOUSEEVENT
        {
            public int cbSize;
            public uint dwFlags;
            public IntPtr hwndTrack;
            public uint dwHoverTime;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MONITORINFO
        {
            public int cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public uint dwFlags;
        }

        [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")] public static extern bool SetProcessDpiAwarenessContext(IntPtr value);
        [DllImport("user32.dll")] public static extern IntPtr FindWindow(string cls, string title);
        [DllImport("user32.dll")] public static extern IntPtr FindWindowEx(IntPtr parent, IntPtr childAfter, string cls, string title);
        [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);
        [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] public static extern IntPtr MonitorFromWindow(IntPtr hWnd, uint dwFlags);
        [DllImport("user32.dll")] public static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO mi);
        [DllImport("user32.dll", CharSet = CharSet.Auto)] public static extern int GetClassName(IntPtr hWnd, System.Text.StringBuilder sb, int max);
        [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);
        [DllImport("user32.dll")] public static extern bool UpdateLayeredWindow(IntPtr hWnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize, IntPtr hdcSrc, ref POINT pptSrc, int crKey, ref BLENDFUNCTION pblend, int dwFlags);
        [DllImport("user32.dll")] public static extern IntPtr GetDC(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
        [DllImport("gdi32.dll")] public static extern IntPtr CreateCompatibleDC(IntPtr hdc);
        [DllImport("gdi32.dll")] public static extern bool DeleteDC(IntPtr hdc);
        [DllImport("gdi32.dll")] public static extern IntPtr SelectObject(IntPtr hdc, IntPtr hObj);
        [DllImport("gdi32.dll")] public static extern bool DeleteObject(IntPtr hObj);
        [DllImport("user32.dll")] public static extern bool TrackMouseEvent(ref TRACKMOUSEEVENT lpEventTrack);
        [DllImport("user32.dll", CharSet = CharSet.Auto)] public static extern uint RegisterWindowMessage(string lpString);
        [DllImport("user32.dll")] public static extern bool SetCapture(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern bool ReleaseCapture();
        [DllImport("user32.dll")] public static extern bool GetCursorPos(out POINT lpPoint);
        [DllImport("user32.dll")] public static extern uint GetDpiForWindow(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);
        [DllImport("user32.dll")] public static extern IntPtr LoadCursor(IntPtr hInstance, IntPtr lpCursorName);
        [DllImport("user32.dll")] public static extern IntPtr SetCursor(IntPtr hCursor);
        public const int GWLP_HWNDPARENT = -8;
        public const uint GW_HWNDPREV = 3;

        [DllImport("user32.dll", EntryPoint = "SetWindowLongW")]
        private static extern int SetWindowLong32(IntPtr hWnd, int nIndex, int dwNewLong);
        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
        private static extern IntPtr SetWindowLongPtr64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);
        [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
        private static extern int GetWindowLong32(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
        private static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);

        public static IntPtr SetOwner(IntPtr hWnd, IntPtr owner)
        {
            if (IntPtr.Size == 8) return SetWindowLongPtr64(hWnd, GWLP_HWNDPARENT, owner);
            return new IntPtr(SetWindowLong32(hWnd, GWLP_HWNDPARENT, owner.ToInt32()));
        }

        public static IntPtr GetOwner(IntPtr hWnd)
        {
            if (IntPtr.Size == 8) return GetWindowLongPtr64(hWnd, GWLP_HWNDPARENT);
            return new IntPtr(GetWindowLong32(hWnd, GWLP_HWNDPARENT));
        }
    }

    internal sealed class TaskbarWidget : NativeWindow, IDisposable
    {
        private AppConfig _cfg;
        private UsageSnapshot _snapshot;
        private readonly System.Windows.Forms.Timer _refreshTimer;
        private readonly System.Windows.Forms.Timer _trackTimer;
        private readonly System.Windows.Forms.Timer _hoverShowTimer;
        private readonly ContextMenuStrip _menu;
        private readonly ModernMenuRenderer _menuRenderer;
        private ToolStripMenuItem _miModeRem;
        private ToolStripMenuItem _miModeUsed;
        private ToolStripMenuItem _miAutoStart;
        private PopupForm _popup;

        private readonly uint _wmTaskbarCreated;
        private readonly IntPtr _arrowCursor;
        private readonly IntPtr _sizeWeCursor;
        private IntPtr _lastTrayHwnd = IntPtr.Zero;
        private IntPtr _lastRebarHwnd = IntPtr.Zero;
        private Native.RECT _lastTrayRect;
        private Native.RECT _lastAnchorRect;
        private int _lastWidgetX;
        private int _lastWidth;
        private int _lastHeight;
        private bool _rebarReserved;
        private bool _lastHidden;
        private bool _shownOnce;
        private string _lastRenderKey = "";
        private bool _hovering;
        private bool _dragging;
        private int _dragStartCursorX;
        private int _dragStartOffsetX;
        private bool _dragMoved;
        private int _fetchingFlag;
        private bool _disposed;

        private readonly SynchronizationContext _uiCtx;
        private float _dpiScale = 1.0f;
        private float _trayScale = 1.0f;

        public TaskbarWidget()
        {
            _uiCtx = SynchronizationContext.Current ?? new WindowsFormsSynchronizationContext();
            _cfg = AppConfig.Load();
            _snapshot = new UsageSnapshot { Ok = false, NeedsKey = string.IsNullOrWhiteSpace(_cfg.ApiKey) && !_cfg.Mock, ErrorMessage = "正在获取..." };
            _wmTaskbarCreated = Native.RegisterWindowMessage("TaskbarCreated");
            _arrowCursor = Native.LoadCursor(IntPtr.Zero, Native.IDC_ARROW);
            _sizeWeCursor = Native.LoadCursor(IntPtr.Zero, Native.IDC_SIZEWE);

            var cp = new CreateParams
            {
                Caption = "AiQuotaTaskbarWidget",
                Style = Native.WS_POPUP,
                ExStyle = Native.WS_EX_LAYERED | Native.WS_EX_TOPMOST | Native.WS_EX_TOOLWINDOW | Native.WS_EX_NOACTIVATE,
                X = -1000,
                Y = -1000,
                Width = 10,
                Height = 10
            };
            CreateHandle(cp);
            UpdateDpiScale();

            _menuRenderer = new ModernMenuRenderer(ThemePalette.Create(IsDarkTheme()));
            _menu = BuildMenu();

            _refreshTimer = new System.Windows.Forms.Timer();
            _refreshTimer.Interval = _cfg.RefreshSeconds * 1000;
            _refreshTimer.Tick += (s, e) => TriggerFetchAsync();

            _trackTimer = new System.Windows.Forms.Timer();
            _trackTimer.Interval = 250;
            _trackTimer.Tick += (s, e) => SyncPositionAndVisibility(false);

            _hoverShowTimer = new System.Windows.Forms.Timer();
            _hoverShowTimer.Interval = 350;
            _hoverShowTimer.Tick += (s, e) =>
            {
                _hoverShowTimer.Stop();
                if (_hovering && !_dragging && !_lastHidden)
                    ShowPopup();
            };

            RenderAndPosition(true);
            _trackTimer.Start();
            _refreshTimer.Start();
            TriggerFetchAsync();
        }

        private ContextMenuStrip BuildMenu()
        {
            var menu = new ContextMenuStrip();
            menu.Renderer = _menuRenderer;
            menu.ShowImageMargin = true;
            menu.ShowCheckMargin = false;
            menu.AutoSize = true;
            menu.Padding = new Padding(0, 5, 0, 5);
            menu.Font = new Font("Microsoft YaHei UI", 9.2f);
            menu.DropShadowEnabled = true;

            var miRefresh = MakeMenuItem("立即刷新", (s, e) => TriggerFetchAsync());
            var miSettings = MakeMenuItem("设置…", (s, e) => OpenSettings());
            _miModeRem = MakeMenuItem("显示剩余金额", (s, e) => SetDisplayMode("remaining"));
            _miModeUsed = MakeMenuItem("显示已用金额", (s, e) => SetDisplayMode("used"));
            _miAutoStart = MakeMenuItem("开机自启", (s, e) => ToggleAutoStart());
            var miEditCfg = MakeMenuItem("编辑 config.json", (s, e) => OpenFile(AppConfig.ConfigPath));
            var miReload = MakeMenuItem("重新加载配置", (s, e) => ReloadConfig());
            var miResetPos = MakeMenuItem("重置位置", (s, e) => { _cfg.OffsetX = 0; _cfg.Save(); RenderAndPosition(true); });
            var miLog = MakeMenuItem("查看日志", (s, e) => { if (System.IO.File.Exists(AppConfig.LogPath)) OpenFile(AppConfig.LogPath); else MessageBox.Show("暂无错误日志。", "AI 额度", MessageBoxButtons.OK, MessageBoxIcon.Information); });
            var miExit = MakeMenuItem("退出", (s, e) => Application.Exit());
            miExit.Tag = "danger";

            menu.Items.Add(miRefresh);
            menu.Items.Add(miSettings);
            menu.Items.Add(MakeMenuSep());
            menu.Items.Add(_miModeRem);
            menu.Items.Add(_miModeUsed);
            menu.Items.Add(_miAutoStart);
            menu.Items.Add(MakeMenuSep());
            menu.Items.Add(miEditCfg);
            menu.Items.Add(miReload);
            menu.Items.Add(miResetPos);
            menu.Items.Add(miLog);
            menu.Items.Add(MakeMenuSep());
            menu.Items.Add(miExit);

            menu.Opening += (s, e) =>
            {
                _menuRenderer.SetPalette(ThemePalette.Create(IsDarkTheme()));
                _miModeRem.Checked = _cfg.DisplayMode != "used";
                _miModeUsed.Checked = _cfg.DisplayMode == "used";
                _miAutoStart.Checked = AppConfig.IsAutoStartEnabled();
                menu.MinimumSize = new Size(168, 0);
            };
            return menu;
        }

        private static ToolStripMenuItem MakeMenuItem(string text, EventHandler onClick)
        {
            return new ToolStripMenuItem(text, null, onClick)
            {
                AutoSize = false,
                Size = new Size(172, 30),
                Padding = new Padding(0, 2, 0, 2)
            };
        }

        private static ToolStripSeparator MakeMenuSep()
        {
            return new ToolStripSeparator { AutoSize = false, Size = new Size(172, 9) };
        }

        private void SetDisplayMode(string mode)
        {
            _cfg.DisplayMode = mode;
            _cfg.Save();
            RenderAndPosition(true);
            if (_popup != null && _popup.Visible) _popup.UpdateData(_snapshot, _cfg, IsDarkTheme());
        }

        private void ToggleAutoStart()
        {
            AppConfig.SetAutoStart(!AppConfig.IsAutoStartEnabled());
        }

        private void ReloadConfig()
        {
            _cfg = AppConfig.Load();
            _refreshTimer.Interval = _cfg.RefreshSeconds * 1000;
            RenderAndPosition(true);
            TriggerFetchAsync();
        }

        private void OpenFile(string path)
        {
            try
            {
                Process.Start(new ProcessStartInfo("notepad.exe", "\"" + path + "\"") { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                AppConfig.Log("OpenFile failed: " + ex.Message);
            }
        }

        private void OpenSettings()
        {
            HidePopup();
            using (var dlg = new SettingsForm(_cfg, IsDarkTheme()))
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    _cfg = dlg.Config;
                    _cfg.Save();
                    _refreshTimer.Interval = _cfg.RefreshSeconds * 1000;
                    RenderAndPosition(true);
                    TriggerFetchAsync();
                }
            }
        }

        private void TriggerFetchAsync()
        {
            if (Interlocked.CompareExchange(ref _fetchingFlag, 1, 0) != 0)
                return;

            var cfgSnapshot = CloneConfig(_cfg);
            ThreadPool.QueueUserWorkItem(_ =>
            {
                UsageSnapshot res;
                try
                {
                    res = UsageClient.Fetch(cfgSnapshot);
                }
                catch (Exception ex)
                {
                    res = new UsageSnapshot { Ok = false, ErrorMessage = ex.Message, FetchedAt = DateTime.Now };
                }
                finally
                {
                    Interlocked.Exchange(ref _fetchingFlag, 0);
                }

                if (_disposed) return;
                _uiCtx.Post(__ =>
                {
                    if (_disposed) return;
                    _snapshot = res;
                    RenderAndPosition(true);
                    if (_popup != null && _popup.Visible)
                        _popup.UpdateData(_snapshot, _cfg, IsDarkTheme());
                }, null);
            });
        }

        private static AppConfig CloneConfig(AppConfig c)
        {
            return new AppConfig
            {
                BaseUrl = c.BaseUrl,
                ApiKey = c.ApiKey,
                Timezone = c.Timezone,
                Window = c.Window,
                DisplayMode = c.DisplayMode,
                RefreshSeconds = c.RefreshSeconds,
                TimeoutSeconds = c.TimeoutSeconds,
                MaxSlots = c.MaxSlots,
                Currency = c.Currency,
                Decimals = c.Decimals,
                DailyLimit = c.DailyLimit,
                OffsetX = c.OffsetX,
                Mock = c.Mock,
                Theme = c.Theme
            };
        }

        private bool IsDarkTheme()
        {
            if (_cfg.Theme == "dark") return true;
            if (_cfg.Theme == "light") return false;
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", false))
                {
                    if (key != null)
                    {
                        var v = key.GetValue("SystemUsesLightTheme");
                        if (v is int) return ((int)v) == 0;
                    }
                }
            }
            catch { }
            return true;
        }

        private void UpdateDpiScale()
        {
            UpdateDpiScale(IntPtr.Zero);
        }

        private void UpdateDpiScale(IntPtr preferredHwnd)
        {
            IntPtr target = preferredHwnd;
            if (target == IntPtr.Zero) target = _lastTrayHwnd;
            if (target == IntPtr.Zero) target = Native.FindWindow("Shell_TrayWnd", null);
            if (target == IntPtr.Zero) target = Handle;
            try
            {
                if (target != IntPtr.Zero)
                {
                    uint dpi = Native.GetDpiForWindow(target);
                    if (dpi >= 96) { _dpiScale = dpi / 96.0f; return; }
                }
            }
            catch { }
            try
            {
                using (var g = Graphics.FromHwnd(IntPtr.Zero))
                    _dpiScale = g.DpiX / 96.0f;
            }
            catch { _dpiScale = 1.0f; }
        }

        private static int ScalePx(float px, float scale)
        {
            return Math.Max(1, (int)Math.Round(px * scale));
        }

        private int S(float px)
        {
            return ScalePx(px, _dpiScale);
        }

        private static bool CanReserveRebar(IntPtr tray, IntPtr rebar, Native.RECT tr, Native.RECT ar, Native.RECT rr)
        {
            if (tray == IntPtr.Zero || rebar == IntPtr.Zero) return false;
            if ((tr.Right - tr.Left) <= (tr.Bottom - tr.Top)) return false;
            if (rr.Bottom <= rr.Top || rr.Right <= rr.Left) return false;
            if (rr.Left >= ar.Left) return false;
            if (Math.Abs(rr.Top - tr.Top) > 4 || Math.Abs(rr.Bottom - tr.Bottom) > 4) return false;
            return true;
        }

        private static void SetChildWidthKeepPos(IntPtr hwnd, int width, int height)
        {
            if (hwnd == IntPtr.Zero || !Native.IsWindow(hwnd) || width <= 0 || height <= 0) return;
            Native.SetWindowPos(hwnd, IntPtr.Zero, 0, 0, width, height,
                Native.SWP_NOMOVE | Native.SWP_NOZORDER | Native.SWP_NOACTIVATE | Native.SWP_NOOWNERZORDER);
        }

        private void ApplyRebarReservation(IntPtr tray, Native.RECT tr, Native.RECT ar, int desiredRight)
        {
            var rebar = Native.FindWindowEx(tray, IntPtr.Zero, "ReBarWindow32", null);
            if (rebar == IntPtr.Zero)
            {
                _lastRebarHwnd = IntPtr.Zero;
                _rebarReserved = false;
                return;
            }

            Native.RECT rr;
            if (!Native.GetWindowRect(rebar, out rr) || !CanReserveRebar(tray, rebar, tr, ar, rr))
                return;

            int minRebarW = ScalePx(48, _trayScale);
            int targetRight = Math.Min(ar.Left, Math.Max(rr.Left + minRebarW, desiredRight));
            int targetW = targetRight - rr.Left;
            int rebarH = rr.Bottom - rr.Top;

            if (rr.Right != targetRight)
                SetChildWidthKeepPos(rebar, targetW, rebarH);

            // Also shrink MSTaskSwWClass if ReBarWindow32 did not propagate the resize
            var taskSw = Native.FindWindowEx(rebar, IntPtr.Zero, "MSTaskSwWClass", null);
            if (taskSw != IntPtr.Zero)
            {
                Native.RECT sr;
                if (Native.GetWindowRect(taskSw, out sr) && sr.Right != targetRight && targetRight > sr.Left)
                    SetChildWidthKeepPos(taskSw, targetRight - sr.Left, sr.Bottom - sr.Top);
            }

            _lastRebarHwnd = rebar;
            _rebarReserved = targetRight < ar.Left;
        }

        private void RestoreRebarWidth()
        {
            if (!_rebarReserved) return;

            var tray = _lastTrayHwnd != IntPtr.Zero && Native.IsWindow(_lastTrayHwnd)
                ? _lastTrayHwnd
                : Native.FindWindow("Shell_TrayWnd", null);
            if (tray == IntPtr.Zero || !Native.IsWindow(tray))
            {
                _lastRebarHwnd = IntPtr.Zero;
                _rebarReserved = false;
                return;
            }

            var rebar = _lastRebarHwnd != IntPtr.Zero && Native.IsWindow(_lastRebarHwnd)
                ? _lastRebarHwnd
                : Native.FindWindowEx(tray, IntPtr.Zero, "ReBarWindow32", null);
            var anchor = Native.FindWindowEx(tray, IntPtr.Zero, "TrayNotifyWnd", null);
            if (rebar == IntPtr.Zero || anchor == IntPtr.Zero)
            {
                _lastRebarHwnd = IntPtr.Zero;
                _rebarReserved = false;
                return;
            }

            Native.RECT tr, ar, rr;
            if (Native.GetWindowRect(tray, out tr) &&
                Native.GetWindowRect(anchor, out ar) &&
                Native.GetWindowRect(rebar, out rr) &&
                CanReserveRebar(tray, rebar, tr, ar, rr))
            {
                int fullW = ar.Left - rr.Left;
                if (fullW > 0 && rr.Right != ar.Left)
                    SetChildWidthKeepPos(rebar, fullW, rr.Bottom - rr.Top);

                var taskSw = Native.FindWindowEx(rebar, IntPtr.Zero, "MSTaskSwWClass", null);
                if (taskSw != IntPtr.Zero)
                {
                    Native.RECT sr;
                    if (Native.GetWindowRect(taskSw, out sr) && sr.Right != ar.Left && ar.Left > sr.Left)
                        SetChildWidthKeepPos(taskSw, ar.Left - sr.Left, sr.Bottom - sr.Top);
                }
            }

            _lastRebarHwnd = IntPtr.Zero;
            _rebarReserved = false;
        }

        private int ComputeMaxOffsetX(Native.RECT tr, Native.RECT ar, int widgetW, float scale)
        {
            int gap = ScalePx(4, scale);
            int minLeft = tr.Left + ScalePx(120, scale);
            var rebar = Native.FindWindowEx(_lastTrayHwnd, IntPtr.Zero, "ReBarWindow32", null);
            if (rebar != IntPtr.Zero)
            {
                Native.RECT rr;
                if (Native.GetWindowRect(rebar, out rr) && CanReserveRebar(_lastTrayHwnd, rebar, tr, ar, rr))
                    minLeft = rr.Left + ScalePx(48, scale);
            }
            return Math.Max(0, ar.Left - widgetW - gap - minLeft);
        }

        private bool IsFullscreenOverMonitor(IntPtr trayHwnd)
        {
            var fg = Native.GetForegroundWindow();
            if (fg == IntPtr.Zero || fg == Handle || fg == trayHwnd) return false;
            if (!Native.IsWindowVisible(fg)) return false;

            var sb = new System.Text.StringBuilder(64);
            Native.GetClassName(fg, sb, sb.Capacity);
            var cls = sb.ToString();
            if (cls == "Progman" || cls == "WorkerW" || cls == "Shell_TrayWnd" || cls == "Shell_SecondaryTrayWnd")
                return false;

            var hMonTray = Native.MonitorFromWindow(trayHwnd, 2);
            var hMonFg = Native.MonitorFromWindow(fg, 2);
            if (hMonTray != hMonFg) return false;

            var mi = new Native.MONITORINFO { cbSize = Marshal.SizeOf(typeof(Native.MONITORINFO)) };
            if (!Native.GetMonitorInfo(hMonTray, ref mi)) return false;
            Native.RECT r;
            if (!Native.GetWindowRect(fg, out r)) return false;

            return r.Left <= mi.rcMonitor.Left && r.Top <= mi.rcMonitor.Top &&
                   r.Right >= mi.rcMonitor.Right && r.Bottom >= mi.rcMonitor.Bottom;
        }

        private void SyncPositionAndVisibility(bool forceRender)
        {
            if (_disposed || Handle == IntPtr.Zero) return;

            var tray = Native.FindWindow("Shell_TrayWnd", null);
            if (tray == IntPtr.Zero || !Native.IsWindowVisible(tray))
            {
                if (!_lastHidden)
                {
                    RestoreRebarWidth();
                    Native.SetWindowPos(Handle, Native.HWND_TOPMOST, 0, 0, 0, 0, Native.SWP_HIDEWINDOW | Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
                    _lastHidden = true;
                    _shownOnce = false;
                }
                return;
            }

            bool fullscreen = IsFullscreenOverMonitor(tray);
            if (fullscreen)
            {
                if (!_lastHidden)
                {
                    HidePopup();
                    RestoreRebarWidth();
                    Native.SetWindowPos(Handle, Native.HWND_TOPMOST, 0, 0, 0, 0, Native.SWP_HIDEWINDOW | Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
                    _lastHidden = true;
                    _shownOnce = false;
                }
                return;
            }

            bool trayChanged = tray != _lastTrayHwnd;
            if (trayChanged && _lastTrayHwnd != IntPtr.Zero)
                RestoreRebarWidth();

            UpdateDpiScale(tray);
            var anchor = Native.FindWindowEx(tray, IntPtr.Zero, "TrayNotifyWnd", null);
            Native.RECT tr, ar;
            Native.GetWindowRect(tray, out tr);
            if (anchor != IntPtr.Zero)
                Native.GetWindowRect(anchor, out ar);
            else
                ar = new Native.RECT { Left = tr.Right - S(160), Top = tr.Top, Right = tr.Right, Bottom = tr.Bottom };

            bool changed = forceRender ||
                           trayChanged ||
                           !RectEq(tr, _lastTrayRect) ||
                           !RectEq(ar, _lastAnchorRect) ||
                           _lastHidden;

            _lastTrayHwnd = tray;
            _lastTrayRect = tr;
            _lastAnchorRect = ar;

            if (Native.GetOwner(Handle) != tray)
                Native.SetOwner(Handle, tray);

            if (!changed)
            {
                // Re-apply reservation if Explorer re-laid out ReBarWindow32 back to full width
                if (_shownOnce && !_lastHidden && _lastWidth > 0)
                {
                    int gap = ScalePx(4, _trayScale);
                    ApplyRebarReservation(tray, tr, ar, _lastWidgetX - gap);
                }
                return;
            }

            _lastHidden = false;
            RenderAndPosition(false);
        }

        private void AttachOwner(IntPtr tray)
        {
            if (Handle == IntPtr.Zero || tray == IntPtr.Zero) return;
            if (Native.GetOwner(Handle) != tray)
                Native.SetOwner(Handle, tray);
        }

        private static bool RectEq(Native.RECT a, Native.RECT b)
        {
            return a.Left == b.Left && a.Top == b.Top && a.Right == b.Right && a.Bottom == b.Bottom;
        }

        private void RenderAndPosition(bool forceRefreshPos)
        {
            if (_disposed || Handle == IntPtr.Zero) return;

            if (forceRefreshPos)
            {
                var tray = Native.FindWindow("Shell_TrayWnd", null);
                if (tray == IntPtr.Zero) return;
                if (_lastTrayHwnd != IntPtr.Zero && _lastTrayHwnd != tray)
                    RestoreRebarWidth();
                UpdateDpiScale(tray);
                var anchor = Native.FindWindowEx(tray, IntPtr.Zero, "TrayNotifyWnd", null);
                Native.GetWindowRect(tray, out _lastTrayRect);
                if (anchor != IntPtr.Zero)
                    Native.GetWindowRect(anchor, out _lastAnchorRect);
                else
                    _lastAnchorRect = new Native.RECT { Left = _lastTrayRect.Right - S(160), Top = _lastTrayRect.Top, Right = _lastTrayRect.Right, Bottom = _lastTrayRect.Bottom };
                _lastTrayHwnd = tray;
                AttachOwner(tray);
            }
            else if (_lastTrayHwnd != IntPtr.Zero)
            {
                UpdateDpiScale(_lastTrayHwnd);
                AttachOwner(_lastTrayHwnd);
            }

            int trayH = Math.Max(S(32), _lastTrayRect.Bottom - _lastTrayRect.Top);
            float scale = trayH / 40.0f;
            _trayScale = scale;
            float fontSize = Math.Max(11.0f, (float)Math.Round(15.0f * scale));
            float iconSize = (float)Math.Round(18.0f * scale);
            float iconGap = (float)Math.Round(6.0f * scale);
            int padX = ScalePx(8, scale);
            int slotGap = ScalePx(14, scale);
            int edgeGap = ScalePx(4, scale);

            var items = BuildRenderItems();
            bool dark = IsDarkTheme();

            var keySb = new System.Text.StringBuilder(128);
            keySb.Append(dark ? 'D' : 'L').Append('|').Append(_hovering ? 'H' : 'N').Append('|')
                 .Append(_lastAnchorRect.Left).Append(',').Append(_lastTrayRect.Top).Append(',')
                 .Append(trayH).Append(',').Append(_cfg.OffsetX).Append('|');
            for (int i = 0; i < items.Length; i++)
            {
                keySb.Append(items[i].WinId).Append(':').Append(items[i].Text).Append(':')
                     .Append(Math.Round(items[i].Ratio, 3)).Append(':').Append(items[i].Fill.ToArgb()).Append(';');
            }
            string renderKey = keySb.ToString();
            if (_shownOnce && !_lastHidden && renderKey == _lastRenderKey)
                return;
            _lastRenderKey = renderKey;

            int[] slotWidths = new int[items.Length];
            int[] barWidths = new int[items.Length];

            var tfFlags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
            using (var font = CreateCrispFont(fontSize))
            {
                int minBarW = (int)Math.Round(36.0f * scale);
                for (int i = 0; i < items.Length; i++)
                {
                    int tw = TextRenderer.MeasureText(items[i].Text, font, new Size(int.MaxValue, int.MaxValue), tfFlags).Width;
                    int bw = Math.Max(minBarW, tw);
                    barWidths[i] = bw;
                    slotWidths[i] = (int)Math.Round(2.0f * scale + iconSize + iconGap + bw + 2.0f * scale);
                }
            }

            int totalSlotsW = 0;
            for (int i = 0; i < slotWidths.Length; i++) totalSlotsW += slotWidths[i];
            int w = padX * 2 + totalSlotsW + Math.Max(0, items.Length - 1) * slotGap;
            int h = trayH;

            using (var bmp = RenderBitmap(w, h, items, slotWidths, barWidths, slotGap, padX, fontSize, iconSize, iconGap, dark))
            {
                int maxOffset = ComputeMaxOffsetX(_lastTrayRect, _lastAnchorRect, w, scale);
                int effectiveOffset = Math.Max(0, Math.Min(_cfg.OffsetX, maxOffset));
                int x = _lastAnchorRect.Left - w - edgeGap - effectiveOffset;
                int y = _lastTrayRect.Top;

                _lastWidgetX = x;
                _lastWidth = w;
                _lastHeight = h;

                if (!_lastHidden && _lastTrayHwnd != IntPtr.Zero)
                    ApplyRebarReservation(_lastTrayHwnd, _lastTrayRect, _lastAnchorRect, x - edgeGap);

                ApplyLayeredBitmap(bmp, x, y);

                if (!_lastHidden && !_shownOnce)
                {
                    Native.SetWindowPos(Handle, Native.HWND_TOPMOST, x, y, w, h, Native.SWP_NOACTIVATE | Native.SWP_SHOWWINDOW);
                    _shownOnce = true;
                }
            }
        }

        private struct SlotRenderItem
        {
            public string WinId;
            public string Text;
            public double Ratio;
            public Color Fill;
            public bool HasData;
        }

        private SlotRenderItem[] BuildRenderItems()
        {
            bool dark = IsDarkTheme();
            Color fg = dark ? Color.FromArgb(255, 255, 255, 255) : Color.FromArgb(255, 18, 18, 22);
            Color warn = Color.FromArgb(255, 245, 158, 11);
            Color crit = Color.FromArgb(255, 239, 68, 68);

            if (_snapshot == null || !_snapshot.Ok || _snapshot.DisplaySlots.Count == 0)
            {
                bool needsKey = _snapshot != null && _snapshot.NeedsKey;
                return new[]
                {
                    new SlotRenderItem
                    {
                        WinId = "1d",
                        Text = needsKey ? "KEY" : "--",
                        Ratio = 0,
                        Fill = (!needsKey && _snapshot != null && !_snapshot.Ok) ? warn : fg,
                        HasData = false
                    }
                };
            }

            bool showUsed = _cfg.DisplayMode == "used";
            var list = new SlotRenderItem[_snapshot.DisplaySlots.Count];
            for (int i = 0; i < _snapshot.DisplaySlots.Count; i++)
            {
                var slot = _snapshot.DisplaySlots[i];
                double ratio = showUsed ? slot.UsedRatio : slot.RemainingRatio;
                double amount = showUsed ? slot.Used : slot.Remaining;

                Color fill = fg;
                if (!showUsed)
                {
                    if (ratio < 0.05) fill = crit;
                    else if (ratio < 0.20) fill = warn;
                }
                else
                {
                    if (ratio > 0.95) fill = crit;
                    else if (ratio > 0.80) fill = warn;
                }

                list[i] = new SlotRenderItem
                {
                    WinId = slot.Id,
                    Text = FormatAmount(amount, _cfg.Currency, _cfg.Decimals),
                    Ratio = ratio,
                    Fill = fill,
                    HasData = true
                };
            }
            return list;
        }

        private static string FormatAmount(double amount, string currency, int decimals)
        {
            if (Math.Abs(amount) >= 1000.0)
                return currency + Math.Round(amount, 0).ToString("0");
            string fmt = decimals > 0 ? ("0." + new string('0', decimals)) : "0";
            return currency + amount.ToString(fmt);
        }

        private struct PendingText
        {
            public string Text;
            public int X, Y, W, H;
            public Color Color;
        }

        private Bitmap RenderBitmap(int w, int h, SlotRenderItem[] items, int[] slotWidths, int[] barWidths, int slotGap, int padX, float fontSize, float iconSize, float iconGap, bool dark)
        {
            var bmp = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
            var pendingTexts = new PendingText[items.Length];
            Color fg = dark ? Color.FromArgb(255, 255, 255, 255) : Color.FromArgb(255, 18, 18, 22);
            Color track = dark ? Color.FromArgb(92, 255, 255, 255) : Color.FromArgb(64, 0, 0, 0);

            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                g.Clear(Color.Transparent);

                // 1/255 alpha ensures reliable hit-testing across full rect while staying invisible
                using (var hitBrush = new SolidBrush(Color.FromArgb(1, 0, 0, 0)))
                {
                    g.FillRectangle(hitBrush, 0, 0, w, h);
                }
                if (_hovering)
                {
                    Color pill = dark ? Color.FromArgb(28, 255, 255, 255) : Color.FromArgb(22, 0, 0, 0);
                    using (var path = RoundRect(new RectangleF(1, 3, w - 2, h - 6), 4))
                    using (var pb = new SolidBrush(pill))
                    {
                        g.FillPath(pb, path);
                    }
                }

                int cx = padX;
                for (int i = 0; i < items.Length; i++)
                {
                    var it = items[i];
                    pendingTexts[i] = DrawSlot(g, cx, 0, barWidths[i], h, it.WinId, it.Text, it.Ratio, fg, it.Fill, track, it.HasData, iconSize, iconGap);
                    cx += slotWidths[i] + slotGap;
                }
            }

            // Composite ClearType-hinted text AFTER Graphics is disposed so LockBits is always safe
            using (var font = CreateCrispFont(fontSize))
            {
                for (int i = 0; i < pendingTexts.Length; i++)
                {
                    var pt = pendingTexts[i];
                    DrawCrispText(bmp, pt.Text, font, pt.X, pt.Y, pt.W, pt.H, pt.Color);
                }
            }
            return bmp;
        }

        private PendingText DrawSlot(Graphics g, int x, int y, float barW, int h, string winId, string text, double ratio, Color fg, Color fill, Color track, bool hasData, float iconSize, float iconGap)
        {
            // Layout proportional to 40px taskbar height, pixel-snapped for maximum sharpness
            float scale = h / 40.0f;
            float iconX = (float)Math.Round(x + 2.0f * scale);
            float iconY = (float)Math.Round(y + (h - iconSize) / 2.0f);

            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            using (var pen = new Pen(fg, Math.Max(1.3f, 1.5f * scale)))
            {
                pen.LineJoin = LineJoin.Round;
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;

                if (winId == "7d" || winId == "30d")
                    DrawCalendarIcon(g, pen, iconX, iconY, iconSize);
                else if (winId == "5h")
                    DrawClockIcon(g, pen, iconX, iconY, iconSize);
                else
                    DrawSparkQuotaIcon(g, pen, iconX, iconY, iconSize);
            }

            int rightX = (int)Math.Round(iconX + iconSize + iconGap);
            int textY = (int)Math.Round(y + 5.0f * scale);
            int textH = (int)Math.Round(20.0f * scale);
            int textW = (int)Math.Ceiling(barW) + 6;

            // Razor-sharp integer-aligned progress bar
            g.PixelOffsetMode = PixelOffsetMode.Default;
            g.SmoothingMode = SmoothingMode.None;
            int barH = Math.Max(2, (int)Math.Round(3.0f * scale));
            int barY = (int)Math.Round(y + 27.0f * scale);
            int barWi = Math.Max(1, (int)Math.Round(barW));
            using (var trackBrush = new SolidBrush(track))
            {
                g.FillRectangle(trackBrush, rightX, barY, barWi, barH);
            }
            if (hasData && ratio > 0.005)
            {
                int fillW = Math.Max(2, (int)Math.Round(barWi * Math.Min(1.0, ratio)));
                using (var fillBrush = new SolidBrush(fill))
                {
                    g.FillRectangle(fillBrush, rightX, barY, fillW, barH);
                }
            }
            g.SmoothingMode = SmoothingMode.AntiAlias;

            return new PendingText { Text = text, X = rightX, Y = textY, W = textW, H = textH, Color = fg };
        }

        // Renders GDI ClearType-hinted text onto black, extracts neutral coverage as alpha,
        // and composites crisp pure-color text onto the premultiplied ARGB layered bitmap.
        private static void DrawCrispText(Bitmap dst, string text, Font font, int destX, int destY, int boxW, int boxH, Color fg)
        {
            if (string.IsNullOrEmpty(text) || boxW <= 0 || boxH <= 0) return;
            if (destX >= dst.Width || destY >= dst.Height) return;
            int copyW = Math.Min(boxW, dst.Width - destX);
            int copyH = Math.Min(boxH, dst.Height - destY);
            if (copyW <= 0 || copyH <= 0) return;

            using (var maskBmp = new Bitmap(boxW, boxH, PixelFormat.Format32bppRgb))
            {
                using (var mg = Graphics.FromImage(maskBmp))
                {
                    mg.Clear(Color.Black);
                    var flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine |
                                TextFormatFlags.Left | TextFormatFlags.VerticalCenter;
                    TextRenderer.DrawText(mg, text, font, new Rectangle(0, 0, boxW, boxH), Color.White, Color.Black, flags);
                }

                var rectSrc = new Rectangle(0, 0, copyW, copyH);
                var rectDst = new Rectangle(destX, destY, copyW, copyH);
                var srcData = maskBmp.LockBits(rectSrc, ImageLockMode.ReadOnly, PixelFormat.Format32bppRgb);
                var dstData = dst.LockBits(rectDst, ImageLockMode.ReadWrite, PixelFormat.Format32bppPArgb);
                try
                {
                    int srcStride = srcData.Stride;
                    int dstStride = dstData.Stride;
                    byte[] srcBuf = new byte[srcStride * copyH];
                    byte[] dstBuf = new byte[dstStride * copyH];
                    Marshal.Copy(srcData.Scan0, srcBuf, 0, srcBuf.Length);
                    Marshal.Copy(dstData.Scan0, dstBuf, 0, dstBuf.Length);

                    float fgA = fg.A / 255.0f;
                    float fgR = fg.R;
                    float fgG = fg.G;
                    float fgB = fg.B;

                    for (int row = 0; row < copyH; row++)
                    {
                        int sOff = row * srcStride;
                        int dOff = row * dstStride;
                        for (int col = 0; col < copyW; col++)
                        {
                            int si = sOff + col * 4;
                            int di = dOff + col * 4;
                            int bVal = srcBuf[si];
                            int gVal = srcBuf[si + 1];
                            int rVal = srcBuf[si + 2];
                            int maxVal = Math.Max(rVal, Math.Max(gVal, bVal));
                            if (maxVal == 0) continue;
                            int lum = (rVal + gVal + bVal) / 3;
                            // Blend max subpixel with mean so vertical ClearType stems stay pure white
                            double norm = (maxVal * 0.65 + lum * 0.35) / 255.0;
                            double cov = Math.Pow(norm, 0.72) * fgA;
                            if (cov > 1.0) cov = 1.0;
                            double inv = 1.0 - cov;

                            // Premultiplied source-over blend
                            double outA = cov + (dstBuf[di + 3] / 255.0) * inv;
                            dstBuf[di] = (byte)Math.Min(255, Math.Round(fgB * cov + dstBuf[di] * inv));
                            dstBuf[di + 1] = (byte)Math.Min(255, Math.Round(fgG * cov + dstBuf[di + 1] * inv));
                            dstBuf[di + 2] = (byte)Math.Min(255, Math.Round(fgR * cov + dstBuf[di + 2] * inv));
                            dstBuf[di + 3] = (byte)Math.Min(255, Math.Round(outA * 255.0));
                        }
                    }

                    Marshal.Copy(dstBuf, 0, dstData.Scan0, dstBuf.Length);
                }
                finally
                {
                    maskBmp.UnlockBits(srcData);
                    dst.UnlockBits(dstData);
                }
            }
        }

        private static Font CreateCrispFont(float emPx)
        {
            string[] candidates = { "Segoe UI", "Microsoft YaHei UI" };
            foreach (var name in candidates)
            {
                try
                {
                    var f = new Font(name, emPx, FontStyle.Regular, GraphicsUnit.Pixel);
                    if (string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase))
                        return f;
                    f.Dispose();
                }
                catch { }
            }
            return new Font(SystemFonts.DefaultFont.FontFamily, emPx, FontStyle.Regular, GraphicsUnit.Pixel);
        }

        // Minimal monochrome rounded chip / AI coin icon
        private static void DrawSparkQuotaIcon(Graphics g, Pen pen, float x, float y, float s)
        {
            var r = new RectangleF(x + s * 0.14f, y + s * 0.06f, s * 0.72f, s * 0.88f);
            using (var path = RoundRect(r, s * 0.34f))
            {
                g.DrawPath(pen, path);
            }
            // Minimal lightning/spark inside
            float cx = x + s * 0.50f;
            float cy = y + s * 0.50f;
            var pts = new[]
            {
                new PointF(cx + s * 0.06f, cy - s * 0.24f),
                new PointF(cx - s * 0.11f, cy + s * 0.02f),
                new PointF(cx + s * 0.02f, cy + s * 0.02f),
                new PointF(cx - s * 0.06f, cy + s * 0.24f),
            };
            g.DrawLines(pen, pts);
        }

        private static void DrawClockIcon(Graphics g, Pen pen, float x, float y, float s)
        {
            g.DrawEllipse(pen, x + s * 0.08f, y + s * 0.08f, s * 0.84f, s * 0.84f);
            float cx = x + s * 0.5f;
            float cy = y + s * 0.5f;
            g.DrawLine(pen, cx, cy, cx, cy - s * 0.24f);
            g.DrawLine(pen, cx, cy, cx + s * 0.18f, cy + s * 0.10f);
        }

        private static void DrawCalendarIcon(Graphics g, Pen pen, float x, float y, float s)
        {
            var r = new RectangleF(x + s * 0.06f, y + s * 0.18f, s * 0.88f, s * 0.72f);
            using (var path = RoundRect(r, s * 0.16f))
            {
                g.DrawPath(pen, path);
            }
            g.DrawLine(pen, r.Left, r.Top + s * 0.22f, r.Right, r.Top + s * 0.22f);
            g.DrawLine(pen, x + s * 0.30f, y + s * 0.08f, x + s * 0.30f, r.Top + s * 0.08f);
            g.DrawLine(pen, x + s * 0.70f, y + s * 0.08f, x + s * 0.70f, r.Top + s * 0.08f);
            g.DrawLine(pen, x + s * 0.30f, y + s * 0.64f, x + s * 0.70f, y + s * 0.64f);
        }

        private static GraphicsPath RoundRect(RectangleF r, float radius)
        {
            float d = radius * 2;
            var p = new GraphicsPath();
            p.AddArc(r.Left, r.Top, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        private void ApplyLayeredBitmap(Bitmap bmp, int x, int y)
        {
            IntPtr screenDc = Native.GetDC(IntPtr.Zero);
            IntPtr memDc = Native.CreateCompatibleDC(screenDc);
            IntPtr hBmp = IntPtr.Zero;
            IntPtr oldBmp = IntPtr.Zero;
            try
            {
                hBmp = bmp.GetHbitmap(Color.FromArgb(0));
                oldBmp = Native.SelectObject(memDc, hBmp);
                var ptSrc = new Native.POINT { X = 0, Y = 0 };
                var ptDst = new Native.POINT { X = x, Y = y };
                var sz = new Native.SIZE { cx = bmp.Width, cy = bmp.Height };
                var blend = new Native.BLENDFUNCTION
                {
                    BlendOp = Native.AC_SRC_OVER,
                    BlendFlags = 0,
                    SourceConstantAlpha = 255,
                    AlphaFormat = Native.AC_SRC_ALPHA
                };
                Native.UpdateLayeredWindow(Handle, screenDc, ref ptDst, ref sz, memDc, ref ptSrc, 0, ref blend, Native.ULW_ALPHA);
            }
            finally
            {
                if (oldBmp != IntPtr.Zero) Native.SelectObject(memDc, oldBmp);
                if (hBmp != IntPtr.Zero) Native.DeleteObject(hBmp);
                Native.DeleteDC(memDc);
                Native.ReleaseDC(IntPtr.Zero, screenDc);
            }
        }

        private void ShowPopup()
        {
            if (_popup == null || _popup.IsDisposed)
                _popup = new PopupForm();

            Native.RECT wr;
            Native.GetWindowRect(Handle, out wr);
            _popup.UpdateData(_snapshot, _cfg, IsDarkTheme());
            _popup.ShowAt(wr, _dpiScale);
        }

        private void HidePopup()
        {
            _hoverShowTimer.Stop();
            if (_popup != null && !_popup.IsDisposed && _popup.Visible)
                _popup.Hide();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == _wmTaskbarCreated && _wmTaskbarCreated != 0)
            {
                _lastTrayHwnd = IntPtr.Zero;
                _lastRebarHwnd = IntPtr.Zero;
                _rebarReserved = false;
                _shownOnce = false;
                _lastRenderKey = "";
                SyncPositionAndVisibility(true);
                return;
            }

            switch (m.Msg)
            {
                case Native.WM_SETCURSOR:
                    if ((m.LParam.ToInt32() & 0xFFFF) == Native.HTCLIENT)
                    {
                        Native.SetCursor((_dragging && _dragMoved) ? _sizeWeCursor : _arrowCursor);
                        m.Result = new IntPtr(1);
                        return;
                    }
                    break;

                case Native.WM_DISPLAYCHANGE:
                case Native.WM_DPICHANGED:
                    _lastRenderKey = "";
                    UpdateDpiScale();
                    SyncPositionAndVisibility(true);
                    break;

                case Native.WM_MOUSEMOVE:
                    if (_dragging)
                    {
                        Native.POINT pt;
                        Native.GetCursorPos(out pt);
                        int dx = _dragStartCursorX - pt.X;
                        if (Math.Abs(dx) > 4) _dragMoved = true;
                        if (_dragMoved)
                        {
                            int maxOffset = ComputeMaxOffsetX(_lastTrayRect, _lastAnchorRect, _lastWidth, _trayScale);
                            _cfg.OffsetX = Math.Max(0, Math.Min(maxOffset, _dragStartOffsetX + dx));
                            RenderAndPosition(false);
                        }
                        break;
                    }
                    if (!_hovering)
                    {
                        _hovering = true;
                        var tme = new Native.TRACKMOUSEEVENT
                        {
                            cbSize = Marshal.SizeOf(typeof(Native.TRACKMOUSEEVENT)),
                            dwFlags = Native.TME_LEAVE,
                            hwndTrack = Handle
                        };
                        Native.TrackMouseEvent(ref tme);
                        RenderAndPosition(false);
                        _hoverShowTimer.Start();
                    }
                    break;

                case Native.WM_MOUSELEAVE:
                    _hovering = false;
                    _hoverShowTimer.Stop();
                    RenderAndPosition(false);
                    if (_popup != null && _popup.Visible)
                    {
                        Native.POINT pt;
                        Native.GetCursorPos(out pt);
                        if (!_popup.Bounds.Contains(pt.X, pt.Y))
                            HidePopup();
                    }
                    break;

                case Native.WM_LBUTTONDOWN:
                    {
                        Native.POINT pt;
                        Native.GetCursorPos(out pt);
                        _dragging = true;
                        _dragMoved = false;
                        _dragStartCursorX = pt.X;
                        _dragStartOffsetX = _cfg.OffsetX;
                        Native.SetCapture(Handle);
                    }
                    break;

                case Native.WM_LBUTTONUP:
                    if (_dragging)
                    {
                        _dragging = false;
                        Native.ReleaseCapture();
                        if (_dragMoved)
                        {
                            _cfg.Save();
                        }
                        else
                        {
                            if (_popup != null && _popup.Visible)
                                HidePopup();
                            else
                                ShowPopup();
                        }
                    }
                    break;

                case Native.WM_RBUTTONUP:
                    {
                        HidePopup();
                        _hovering = false;
                        _hoverShowTimer.Stop();
                        RenderAndPosition(false);
                        Native.POINT pt;
                        Native.GetCursorPos(out pt);
                        _menu.Show(pt.X, pt.Y);
                    }
                    break;

                case Native.WM_DESTROY:
                    Dispose();
                    break;
            }
            base.WndProc(ref m);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            RestoreRebarWidth();
            _refreshTimer.Dispose();
            _trackTimer.Dispose();
            _hoverShowTimer.Dispose();
            if (_popup != null) _popup.Dispose();
            _menu.Dispose();
            if (Handle != IntPtr.Zero) DestroyHandle();
        }
    }

    internal sealed class PopupForm : Form
    {
        private UsageSnapshot _snap;
        private AppConfig _cfg;
        private bool _dark = true;
        private float _scale = 1.0f;

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= Native.WS_EX_TOOLWINDOW | Native.WS_EX_TOPMOST | Native.WS_EX_NOACTIVATE;
                return cp;
            }
        }

        public PopupForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            DoubleBuffered = true;
            Size = new Size(288, 150);
            MouseLeave += (s, e) => Hide();
        }

        public void UpdateData(UsageSnapshot snap, AppConfig cfg, bool dark)
        {
            _snap = snap;
            _cfg = cfg;
            _dark = dark;
            BackColor = ThemePalette.Create(dark).Surface;
            Invalidate();
        }

        public void ShowAt(Native.RECT anchor, float scale)
        {
            _scale = scale;
            int rows = (_snap != null && _snap.Windows.Count > 0) ? _snap.Windows.Count : 1;
            int w = (int)(296 * scale);
            int h = (int)((102 + rows * 38) * scale);
            if (_snap == null || !_snap.Ok) h = (int)(116 * scale);

            Size = new Size(w, h);
            UiDraw.ApplyRoundRegion(this, (int)Math.Round(10 * scale));
            var screen = Screen.FromPoint(new Point((anchor.Left + anchor.Right) / 2, (anchor.Top + anchor.Bottom) / 2)).Bounds;
            int x = anchor.Right - w;
            if (x < screen.Left + 6) x = screen.Left + 6;
            if (x + w > screen.Right - 6) x = screen.Right - w - 6;
            int y = anchor.Top - h - (int)(8 * scale);
            if (y < screen.Top + 6) y = anchor.Bottom + (int)(8 * scale);

            Location = new Point(x, y);
            Native.SetWindowPos(Handle, Native.HWND_TOPMOST, x, y, w, h, Native.SWP_NOACTIVATE | Native.SWP_SHOWWINDOW);
            Visible = true;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            var p = ThemePalette.Create(_dark);
            float s = _scale;
            Color track = _dark ? Color.FromArgb(62, 255, 255, 255) : Color.FromArgb(36, 0, 0, 0);

            using (var borderPath = UiDraw.RoundRect(new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f), 10 * s))
            using (var pen = new Pen(p.Border, 1))
                g.DrawPath(pen, borderPath);

            float pad = 16 * s;
            using (var fTitle = new Font("Microsoft YaHei UI", 12f * s, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var fBody = new Font("Microsoft YaHei UI", 12f * s, FontStyle.Regular, GraphicsUnit.Pixel))
            using (var fSmall = new Font("Microsoft YaHei UI", 10.5f * s, FontStyle.Regular, GraphicsUnit.Pixel))
            using (var bFg = new SolidBrush(p.Text))
            using (var bMuted = new SolidBrush(p.TextMuted))
            {
                string title = (_snap != null && _snap.IsMock) ? "AI 额度（演示）" : "AI 额度";
                g.DrawString(title, fTitle, bFg, pad, pad - 2);

                string timeStr = _snap != null ? _snap.FetchedAt.ToString("HH:mm:ss") : "--:--:--";
                var ts = g.MeasureString(timeStr, fSmall);
                g.DrawString(timeStr, fSmall, bMuted, Width - pad - ts.Width, pad);

                float y = pad + 26 * s;
                if (_snap == null || !_snap.Ok)
                {
                    string err = _snap == null ? "正在加载…" : _snap.ErrorMessage;
                    using (var bWarn = new SolidBrush(p.Warning))
                        g.DrawString(err, fBody, bWarn, pad, y);
                    y += 26 * s;
                    g.DrawString("右键挂件 → 设置，填入 API Key 或切换地址", fSmall, bMuted, pad, y);
                    g.DrawString("按住左键可在任务栏左右拖动位置", fSmall, bMuted, pad, y + 18 * s);
                    return;
                }

                string fmt = "0." + new string('0', _cfg.Decimals);
                string cur = _cfg.Currency;

                foreach (var w in _snap.Windows)
                {
                    bool showUsed = _cfg.DisplayMode == "used";
                    double ratio = showUsed ? w.UsedRatio : w.RemainingRatio;
                    Color fill = p.Success;
                    if ((!showUsed && ratio < 0.05) || (showUsed && ratio > 0.95)) fill = p.Danger;
                    else if ((!showUsed && ratio < 0.20) || (showUsed && ratio > 0.80)) fill = p.Warning;

                    string leftTxt = showUsed
                        ? string.Format("{0}已用 {1}{2}", w.Label, cur, w.Used.ToString(fmt))
                        : string.Format("{0}剩余 {1}{2}", w.Label, cur, w.Remaining.ToString(fmt));
                    string rightTxt = string.Format("{0}{1} / {0}{2}", cur, w.Used.ToString(fmt), w.Limit.ToString(fmt));
                    g.DrawString(leftTxt, fBody, bFg, pad, y);
                    var rs = g.MeasureString(rightTxt, fSmall);
                    g.DrawString(rightTxt, fSmall, bMuted, Width - pad - rs.Width, y + 1);

                    float barY = y + 20 * s;
                    float barW = Width - pad * 2;
                    using (var tp = UiDraw.RoundRect(new RectangleF(pad, barY, barW, 5 * s), 2.5f * s))
                    using (var bt = new SolidBrush(track))
                        g.FillPath(bt, tp);
                    float fw = Math.Max(4f * s, barW * (float)Math.Min(1.0, ratio));
                    if (ratio > 0.002)
                    {
                        using (var fp = UiDraw.RoundRect(new RectangleF(pad, barY, fw, 5 * s), 2.5f * s))
                        using (var bf = new SolidBrush(fill))
                            g.FillPath(bf, fp);
                    }

                    y += 38 * s;
                }

                using (var sp = new Pen(p.Separator, 1))
                    g.DrawLine(sp, pad, y - 2 * s, Width - pad, y - 2 * s);

                string stat1 = string.Format("今日 {0} 次请求 · {1} Tokens", _snap.TodayRequests, FormatTokens(_snap.TodayTokens));
                string stat2 = string.Format("RPM {0:0} · TPM {1} · 每 {2}s 刷新", _snap.Rpm, FormatTokens((long)_snap.Tpm), _cfg.RefreshSeconds);
                g.DrawString(stat1, fSmall, bMuted, pad, y + 6 * s);
                g.DrawString(stat2, fSmall, bMuted, pad, y + 23 * s);
            }
        }

        private static string FormatTokens(long n)
        {
            if (n >= 1000000) return (n / 1000000.0).ToString("0.00") + "M";
            if (n >= 1000) return (n / 1000.0).ToString("0.0") + "K";
            return n.ToString();
        }
    }

    internal sealed class SettingsForm : Form
    {
        public AppConfig Config { get; private set; }
        private readonly ThemePalette _p;
        private readonly DarkTextField _txtUrl;
        private readonly DarkTextField _txtKey;
        private readonly ModernButton _btnToggleKey;
        private readonly DarkNumberBox _numRefresh;
        private readonly DarkNumberBox _numOffset;
        private readonly DarkSelect _cmbWindow;
        private readonly DarkNumberBox _numSlots;
        private readonly DarkSelect _cmbMode;
        private readonly DarkToggle _tglMock;
        private readonly Label _lblStatus;
        private Color _statusBorder;
        private Color _statusBg;
        private bool _keyVisible;
        private bool _draggingHeader;
        private Point _dragStart;
        private static readonly string[] WindowValues = { "auto", "1d", "5h", "7d", "quota" };

        public SettingsForm(AppConfig current, bool dark)
        {
            _p = ThemePalette.Create(dark);
            _statusBorder = _p.Border;
            _statusBg = _p.SurfaceAlt;

            Config = new AppConfig
            {
                BaseUrl = current.BaseUrl,
                ApiKey = current.ApiKey,
                Timezone = current.Timezone,
                Window = current.Window,
                DisplayMode = current.DisplayMode,
                RefreshSeconds = current.RefreshSeconds,
                TimeoutSeconds = current.TimeoutSeconds,
                MaxSlots = current.MaxSlots,
                Currency = current.Currency,
                Decimals = current.Decimals,
                DailyLimit = current.DailyLimit,
                OffsetX = current.OffsetX,
                Mock = current.Mock,
                Theme = current.Theme
            };

            Text = "AI 额度设置";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            DoubleBuffered = true;
            BackColor = _p.Surface;
            ForeColor = _p.Text;
            Font = new Font("Microsoft YaHei UI", 9f);
            ClientSize = new Size(440, 506);
            UiDraw.ApplyRoundRegion(this, 10);

            // Header drag + close button
            var btnClose = new ModernButton(_p, "") { IsCloseButton = true };
            btnClose.SetBounds(Width - 44, 1, 43, 40);
            btnClose.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnClose);

            MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left && e.Y <= 52)
                {
                    _draggingHeader = true;
                    _dragStart = e.Location;
                }
            };
            MouseMove += (s, e) =>
            {
                if (_draggingHeader)
                    Location = new Point(Left + e.X - _dragStart.X, Top + e.Y - _dragStart.Y);
            };
            MouseUp += (s, e) => _draggingHeader = false;

            int padX = 24;
            int fullW = Width - padX * 2;
            int colGap = 16;
            int colW = (fullW - colGap) / 2;
            int y = 66;

            // Gateway URL
            AddFieldLabel("网关地址", padX, y);
            _txtUrl = new DarkTextField(_p) { Text = Config.BaseUrl };
            _txtUrl.SetBounds(padX, y + 20, fullW, 34);
            Controls.Add(_txtUrl);
            y += 66;

            // API Key + inline show/hide button
            AddFieldLabel("API Key", padX, y);
            _txtKey = new DarkTextField(_p) { Text = Config.ApiKey, RightPadding = 52 };
            _txtKey.Inner.PasswordChar = '•';
            _txtKey.SetBounds(padX, y + 20, fullW, 34);
            _btnToggleKey = new ModernButton(_p, "显示") { Radius = 4, Font = new Font("Microsoft YaHei UI", 8.2f) };
            _btnToggleKey.SetBounds(fullW - 52, 5, 46, 24);
            _btnToggleKey.Click += (s, e) =>
            {
                _keyVisible = !_keyVisible;
                _txtKey.Inner.PasswordChar = _keyVisible ? '\0' : '•';
                _btnToggleKey.Text = _keyVisible ? "隐藏" : "显示";
            };
            _txtKey.Controls.Add(_btnToggleKey);
            Controls.Add(_txtKey);
            y += 72;

            // 2-column grid: Refresh & OffsetX
            AddFieldLabel("刷新间隔（秒）", padX, y);
            _numRefresh = new DarkNumberBox(_p, 5, 3600, 5, Config.RefreshSeconds);
            _numRefresh.SetBounds(padX, y + 20, colW, 34);
            Controls.Add(_numRefresh);

            AddFieldLabel("左移偏移（px）", padX + colW + colGap, y);
            _numOffset = new DarkNumberBox(_p, 0, 1200, 10, Config.OffsetX);
            _numOffset.SetBounds(padX + colW + colGap, y + 20, colW, 34);
            Controls.Add(_numOffset);
            y += 66;

            // 2-column grid: Window & MaxSlots
            AddFieldLabel("窗口口径", padX, y);
            int winIdx = Array.IndexOf(WindowValues, Config.Window);
            if (winIdx < 0) winIdx = 0;
            _cmbWindow = new DarkSelect(_p, WindowValues, winIdx);
            _cmbWindow.SetBounds(padX, y + 20, colW, 34);
            Controls.Add(_cmbWindow);

            AddFieldLabel("最多显示格数", padX + colW + colGap, y);
            _numSlots = new DarkNumberBox(_p, 1, 2, 1, Config.MaxSlots);
            _numSlots.SetBounds(padX + colW + colGap, y + 20, colW, 34);
            Controls.Add(_numSlots);
            y += 66;

            // 2-column grid: Display mode & Mock toggle
            AddFieldLabel("金额口径", padX, y);
            _cmbMode = new DarkSelect(_p, new[] { "剩余金额", "已用金额" }, Config.DisplayMode == "used" ? 1 : 0);
            _cmbMode.SetBounds(padX, y + 20, colW, 34);
            Controls.Add(_cmbMode);

            AddFieldLabel("数据源", padX + colW + colGap, y);
            _tglMock = new DarkToggle(_p, "演示模式", Config.Mock);
            _tglMock.SetBounds(padX + colW + colGap, y + 23, colW, 28);
            Controls.Add(_tglMock);
            y += 68;

            // Status bar
            _lblStatus = new Label
            {
                Text = "API Key 仅保存在本机 config.json，不会上传。",
                ForeColor = _p.TextMuted,
                BackColor = _statusBg,
                Font = new Font("Microsoft YaHei UI", 8.6f),
                TextAlign = ContentAlignment.MiddleLeft
            };
            _lblStatus.SetBounds(padX + 12, y + 5, fullW - 24, 28);
            Controls.Add(_lblStatus);
            y += 50;

            // Footer buttons
            var btnTest = new ModernButton(_p, "测试连接") { Radius = 6 };
            btnTest.SetBounds(padX, y, 92, 34);
            btnTest.Click += (s, e) => TestConnection();
            Controls.Add(btnTest);

            var btnCancel = new ModernButton(_p, "取消") { Radius = 6 };
            btnCancel.SetBounds(Width - padX - 86 - 10 - 78, y, 78, 34);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnCancel);

            var btnOk = new ModernButton(_p, "保存") { IsPrimary = true, Radius = 6 };
            btnOk.SetBounds(Width - padX - 86, y, 86, 34);
            btnOk.Click += (s, e) => { ApplyToConfig(); DialogResult = DialogResult.OK; Close(); };
            Controls.Add(btnOk);

            KeyPreview = true;
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape) { DialogResult = DialogResult.Cancel; Close(); }
            };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            // Outer rounded border
            using (var borderPath = UiDraw.RoundRect(new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f), 10))
            using (var pen = new Pen(_p.Border, 1))
                g.DrawPath(pen, borderPath);

            // Title & subtle divider
            using (var fTitle = new Font("Microsoft YaHei UI", 11.5f, FontStyle.Bold))
            using (var fSub = new Font("Microsoft YaHei UI", 8.2f))
            using (var bText = new SolidBrush(_p.Text))
            using (var bSub = new SolidBrush(_p.TextMuted))
            {
                string headerTitle = "AI 额度设置";
                var titleSz = g.MeasureString(headerTitle, fTitle);
                g.DrawString(headerTitle, fTitle, bText, 24, 16);
                g.DrawString("任务栏挂件", fSub, bSub, 24 + titleSz.Width + 4, 20);
            }
            using (var sp = new Pen(_p.Separator, 1))
                g.DrawLine(sp, 24, 52, Width - 24, 52);

            // Status box background behind _lblStatus
            var sr = new RectangleF(24, _lblStatus.Top - 5, Width - 48, 38);
            using (var path = UiDraw.RoundRect(sr, 6))
            using (var bg = new SolidBrush(_statusBg))
            using (var pen = new Pen(_statusBorder, 1))
            {
                g.FillPath(bg, path);
                g.DrawPath(pen, path);
            }
        }

        private void AddFieldLabel(string text, int x, int y)
        {
            Controls.Add(new Label
            {
                Text = text,
                Left = x,
                Top = y,
                Width = 180,
                Height = 18,
                ForeColor = _p.TextMuted,
                BackColor = _p.Surface,
                Font = new Font("Microsoft YaHei UI", 8.5f)
            });
        }

        private void SetStatus(string msg, Color textColor, Color borderColor)
        {
            _lblStatus.Text = msg;
            _lblStatus.ForeColor = textColor;
            _statusBorder = borderColor;
            _lblStatus.BackColor = _statusBg;
            Invalidate(new Rectangle(20, _lblStatus.Top - 8, Width - 40, 44));
        }

        private void ApplyToConfig()
        {
            Config.BaseUrl = _txtUrl.Text;
            Config.ApiKey = _txtKey.Text;
            Config.RefreshSeconds = _numRefresh.Value;
            Config.OffsetX = _numOffset.Value;
            Config.Window = WindowValues[_cmbWindow.SelectedIndex];
            Config.MaxSlots = _numSlots.Value;
            Config.DisplayMode = _cmbMode.SelectedIndex == 1 ? "used" : "remaining";
            Config.Mock = _tglMock.Checked;
            Config.Normalize();
        }

        private void TestConnection()
        {
            ApplyToConfig();
            SetStatus("正在测试连接…", _p.TextMuted, _p.Border);
            Application.DoEvents();
            var snap = UsageClient.Fetch(Config);
            if (snap.Ok && snap.DisplaySlots.Count > 0)
            {
                var w = snap.DisplaySlots[0];
                SetStatus(string.Format("连接成功 · {0}剩余 {1}{2:0.00} / {1}{3:0.00}", w.Label, Config.Currency, w.Remaining, w.Limit), _p.Success, _p.Success);
            }
            else if (snap.Ok)
            {
                SetStatus("连接成功，但未返回限额窗口（可配置 dailyLimit）。", _p.Success, _p.Success);
            }
            else
            {
                SetStatus("失败：" + snap.ErrorMessage, _p.Danger, _p.Danger);
            }
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            bool createdNew;
            using (var mutex = new Mutex(true, "Local\\AiQuotaTaskbar_SingleInstance", out createdNew))
            {
                if (!createdNew) return;
                try
                {
                    if (!Native.SetProcessDpiAwarenessContext(Native.DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2))
                        Native.SetProcessDPIAware();
                }
                catch
                {
                    Native.SetProcessDPIAware();
                }
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                using (var widget = new TaskbarWidget())
                {
                    Application.Run();
                }
            }
        }
    }
}
