using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

public class RgpLauncher2 : Form
{
    [DllImport("user32.dll", CharSet = CharSet.Auto)] static extern IntPtr FindWindow(string cls, string title);
    [DllImport("user32.dll")] static extern bool EnumChildWindows(IntPtr parent, EnumProc cb, IntPtr l);
    delegate bool EnumProc(IntPtr h, IntPtr l);
    [DllImport("user32.dll", CharSet = CharSet.Auto)] static extern int GetWindowText(IntPtr h, System.Text.StringBuilder s, int n);
    [DllImport("user32.dll")] static extern bool IsWindow(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h, int id, uint mod, uint vk);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h, int id);
    [DllImport("kernel32.dll")] static extern IntPtr CreateJobObject(IntPtr a, string name);
    [DllImport("kernel32.dll")] static extern bool SetInformationJobObject(IntPtr job, int infoClass, IntPtr info, uint len);
    [DllImport("kernel32.dll")] static extern bool AssignProcessToJobObject(IntPtr job, IntPtr process);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int index);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int index, int value);

    [StructLayout(LayoutKind.Sequential)] struct RECT { public int Left, Top, Right, Bottom; }
    [StructLayout(LayoutKind.Sequential)] struct JOBOBJECT_BASIC_LIMIT_INFORMATION
    {
        public long PerProcessUserTimeLimit;
        public long PerJobUserTimeLimit;
        public uint LimitFlags;
        public UIntPtr MinimumWorkingSetSize;
        public UIntPtr MaximumWorkingSetSize;
        public uint ActiveProcessLimit;
        public UIntPtr Affinity;
        public uint PriorityClass;
        public uint SchedulingClass;
    }
    [StructLayout(LayoutKind.Sequential)] struct IO_COUNTERS
    {
        public ulong ReadOperationCount, WriteOperationCount, OtherOperationCount;
        public ulong ReadTransferCount, WriteTransferCount, OtherTransferCount;
    }
    [StructLayout(LayoutKind.Sequential)] struct JOBOBJECT_EXTENDED_LIMIT_INFORMATION
    {
        public JOBOBJECT_BASIC_LIMIT_INFORMATION BasicLimitInformation;
        public IO_COUNTERS IoInfo;
        public UIntPtr ProcessMemoryLimit;
        public UIntPtr JobMemoryLimit;
        public UIntPtr PeakProcessMemoryUsed;
        public UIntPtr PeakJobMemoryUsed;
    }

    const uint MOD_ALT = 1, MOD_CONTROL = 2;
    const int WM_HOTKEY = 0x0312;
    const uint JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE = 0x2000;
    const int GWL_STYLE = -16;
    const int WS_SYSMENU = 0x00080000;
    const int WS_MINIMIZEBOX = 0x00020000;
    const int WS_MAXIMIZEBOX = 0x00010000;

    Process game;
    IntPtr job;
    NotifyIcon tray;
    System.Windows.Forms.Timer poll;
    ExitButton exitButton;
    IntPtr top, child;

    public RgpLauncher2()
    {
        ShowInTaskbar = false;
        WindowState = FormWindowState.Minimized;
        Opacity = 0;
        CreateHandle();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        try { Run(); }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "RGP");
            Quit();
        }
    }

    void Run()
    {
        string exe = Path.Combine(Application.StartupPath, "rgp.exe");
        if (!File.Exists(exe)) throw new Exception("找不到 rgp.exe，请把启动器和 rgp.exe 放在同一目录。");

        job = CreateJobObject(IntPtr.Zero, null);
        if (job != IntPtr.Zero)
        {
            var info = new JOBOBJECT_EXTENDED_LIMIT_INFORMATION();
            info.BasicLimitInformation.LimitFlags = JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE;
            int len = Marshal.SizeOf(info);
            IntPtr p = Marshal.AllocHGlobal(len);
            Marshal.StructureToPtr(info, p, false);
            SetInformationJobObject(job, 9, p, (uint)len);
            Marshal.FreeHGlobal(p);
        }

        game = Process.Start(new ProcessStartInfo(exe)
        {
            WorkingDirectory = Application.StartupPath,
            UseShellExecute = true
        });
        if (job != IntPtr.Zero && game != null) AssignProcessToJobObject(job, game.Handle);

        RegisterHotKey(Handle, 1, MOD_CONTROL | MOD_ALT, (uint)Keys.Q);

        tray = new NotifyIcon();
        tray.Icon = SystemIcons.Application;
        tray.Text = "RGP - 涂鸦骑士";
        tray.Visible = true;
        var menu = new ContextMenuStrip();
        menu.Items.Add("退出游戏 (Ctrl+Alt+Q)", null, (s, a) => Quit());
        tray.ContextMenuStrip = menu;
        tray.DoubleClick += (s, a) => Quit();

        exitButton = new ExitButton();
        exitButton.Clicked += Quit;
        exitButton.Show();

        poll = new System.Windows.Forms.Timer { Interval = 400 };
        poll.Tick += (s, a) =>
        {
            if (top == IntPtr.Zero)
            {
                top = FindWindow(null, "Microsoft Visual FoxPro");
                if (top != IntPtr.Zero)
                {
                    int style = GetWindowLong(top, GWL_STYLE);
                    style &= ~(WS_SYSMENU | WS_MINIMIZEBOX | WS_MAXIMIZEBOX);
                    SetWindowLong(top, GWL_STYLE, style);
                }
            }
            if (top != IntPtr.Zero && child == IntPtr.Zero)
            {
                child = FindChildDeep(top, "RGP");
                if (child != IntPtr.Zero) PositionButton();
            }
            if (top != IntPtr.Zero && !IsWindow(top)) { Quit(); return; }
            if (top != IntPtr.Zero && !IsWindowVisible(top)) { Quit(); return; }
            if (child != IntPtr.Zero && !IsWindow(child)) { Quit(); return; }
            if (game != null && game.HasExited) { Quit(); return; }
        };
        poll.Start();
    }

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

    void PositionButton()
    {
        if (exitButton == null || !exitButton.IsHandleCreated) return;
        RECT r;
        if (GetWindowRect(child, out r))
        {
            var wa = Screen.PrimaryScreen.WorkingArea;
            int x = r.Right - exitButton.Width - 8;
            int y = r.Top - exitButton.Height - 6;
            if (x + exitButton.Width > wa.Right || x < wa.Left) x = wa.Right - exitButton.Width - 8;
            if (y < wa.Top + 8) y = wa.Top + 8;
            exitButton.Location = new Point(x, y);
        }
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
        if (exitButton != null) exitButton.Hide();
        UnregisterHotKey(Handle, 1);
        try { if (game != null && !game.HasExited) game.Kill(); }
        catch
        {
            try { if (game != null) Process.Start(new ProcessStartInfo("taskkill", "/F /PID " + game.Id) { CreateNoWindow = true, UseShellExecute = false }); }
            catch { }
        }
        if (game != null) { try { game.WaitForExit(2000); } catch { } }
        if (job != IntPtr.Zero) { CloseHandle(job); job = IntPtr.Zero; }
        Application.Exit();
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new RgpLauncher2());
    }
}

public class ExitButton : Form
{
    public event Action Clicked;
    Label label;

    public ExitButton()
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        TopMost = true;
        ShowInTaskbar = false;
        BackColor = Color.FromArgb(200, 32, 32);
        Size = new Size(96, 30);

        label = new Label();
        label.Text = "退出游戏";
        label.ForeColor = Color.White;
        label.Dock = DockStyle.Fill;
        label.TextAlign = ContentAlignment.MiddleCenter;
        label.Font = new Font("Microsoft YaHei", 9F, FontStyle.Bold);
        label.Cursor = Cursors.Hand;
        label.Click += (s, e) => { if (Clicked != null) Clicked(); };
        Controls.Add(label);
    }
}