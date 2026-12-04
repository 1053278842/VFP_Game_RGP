using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

public class RgpLauncher : Form
{
    [DllImport("user32.dll", CharSet = CharSet.Auto)] static extern IntPtr FindWindow(string cls, string title);
    [DllImport("user32.dll", CharSet = CharSet.Auto)] static extern IntPtr FindWindowEx(IntPtr parent, IntPtr child, string cls, string title);
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int index);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int index, int value);
    [DllImport("user32.dll")] static extern bool MoveWindow(IntPtr h, int x, int y, int w, int ht, bool repaint);
    [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] static extern bool IsWindow(IntPtr h);
    [DllImport("user32.dll")] static extern bool EnumChildWindows(IntPtr parent, EnumProc cb, IntPtr l);
    delegate bool EnumProc(IntPtr h, IntPtr l);
    static IntPtr FindChildDeep(IntPtr parent, string title)
    {
        IntPtr found = IntPtr.Zero;
        EnumChildWindows(parent, (h, l) =>
        {
            var sb = new System.Text.StringBuilder(256);
            GetWindowText(h, sb, 256);
            if (sb.ToString() == title) { found = h; return false; }
            return true;
        }, IntPtr.Zero);
        return found;
    }
    [DllImport("user32.dll", CharSet = CharSet.Auto)] static extern int GetWindowText(IntPtr h, System.Text.StringBuilder s, int n);
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] static extern bool SetMenu(IntPtr h, IntPtr menu);
    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h, int id, uint mod, uint vk);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h, int id);
    [DllImport("user32.dll")] static extern bool DestroyWindow(IntPtr h);
    [StructLayout(LayoutKind.Sequential)] struct RECT { public int Left, Top, Right, Bottom; }

    const int GWL_STYLE = -16;
    const int WS_CAPTION = 0x00C00000;
    const int WS_THICKFRAME = 0x00040000;
    const int WS_SYSMENU = 0x00080000;
    const int WS_MINIMIZEBOX = 0x00020000;
    const int WS_MAXIMIZEBOX = 0x00010000;
    const uint MOD_ALT = 1, MOD_CONTROL = 2;
    const int WM_HOTKEY = 0x0312;

    Process game;
    NotifyIcon tray;
    IntPtr top, child;
    System.Windows.Forms.Timer poll;

    public RgpLauncher()
    {
        ShowInTaskbar = false;
        WindowState = FormWindowState.Minimized;
        Opacity = 0;
        CreateHandle();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        try { Run(); } catch (Exception ex) { File.WriteAllText(Path.Combine(Application.StartupPath, "launcher.log"), ex.ToString()); Quit(); }
    }

    void Run()
    {
        string exe = Path.Combine(Application.StartupPath, "rgp.exe");
        if (!File.Exists(exe))
        {
            MessageBox.Show("找不到 rgp.exe，请把启动器和 rgp.exe 放在同一目录。", "RGP");
            Close();
            return;
        }
        game = Process.Start(new ProcessStartInfo(exe) { WorkingDirectory = Application.StartupPath, UseShellExecute = true });
        RegisterHotKey(Handle, 1, MOD_CONTROL | MOD_ALT, (uint)Keys.Q);

        tray = new NotifyIcon();
        tray.Icon = SystemIcons.Application;
        tray.Text = "RGP - 涂鸦骑士";
        tray.Visible = true;
        var menu = new ContextMenuStrip();
        menu.Items.Add("退出游戏 (Ctrl+Alt+Q)", null, (s, a) => Quit());
        tray.ContextMenuStrip = menu;

        poll = new System.Windows.Forms.Timer { Interval = 400 };
        poll.Tick += (s, a) =>
        {
            if (top == IntPtr.Zero)
            {
                top = FindWindow(null, "Microsoft Visual FoxPro");
            }
            if (top != IntPtr.Zero && child == IntPtr.Zero)
            {
                child = FindChildDeep(top, "RGP");
                if (child != IntPtr.Zero)
                {
                    TryBorderless();
                    SetForegroundWindow(top);
                }
            }
            if (top != IntPtr.Zero && child != IntPtr.Zero && (!IsWindow(top) || !IsWindow(child)))
            {
                Quit();
            }
            if (game != null && game.HasExited) Quit();
        };
        poll.Start();
    }

    void TryBorderless()
    {
        RECT r;
        GetClientRect(child, out r);
        int w = r.Right - r.Left;
        int h = r.Bottom - r.Top;
        if (w <= 0 || h <= 0) return;

        int screenW = Screen.PrimaryScreen.WorkingArea.Width;
        int screenH = Screen.PrimaryScreen.WorkingArea.Height;
        int x = (screenW - w) / 2;
        int y = (screenH - h) / 2;

        int style = GetWindowLong(top, GWL_STYLE);
        style &= ~(WS_CAPTION | WS_THICKFRAME | WS_SYSMENU | WS_MINIMIZEBOX | WS_MAXIMIZEBOX);
        SetWindowLong(top, GWL_STYLE, style);
        SetMenu(top, IntPtr.Zero);
        // 不改窗口大小，避免 VFP 表单被裁剪
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == 1) Quit();
        base.WndProc(ref m);
    }

    void Quit()
    {
        if (poll != null) poll.Stop();
        if (tray != null) tray.Visible = false;
        UnregisterHotKey(Handle, 1);
        try { if (game != null && !game.HasExited) game.Kill(); } catch { }
        Application.Exit();
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new RgpLauncher());
    }
}