using System.Diagnostics;
using System.Runtime.InteropServices;

namespace C__Programming_Project;

internal static class ScreenEffects
{
    [DllImport("kernel32.dll", ExactSpelling = true)]
    private static extern IntPtr GetConsoleWindow();

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndAfter, int x, int y, int cx, int cy, uint flags);

    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int cmd);

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern IntPtr GetAncestor(IntPtr hwnd, uint gaFlags);

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

    private const int SW_RESTORE = 9;
    private const uint SWP_NOZORDER = 0x0004;
    private const uint SWP_SHOWWINDOW = 0x0040;
    private const uint GA_ROOT = 2;

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT { public int Left, Top, Right, Bottom; }

    // ─────────────────────────────────────────────────────────── Public ─────────────────────────────────────────────────────

    /// <summary>Shakes the console window. Handles both conhost and Windows Terminal.</summary>
    public static void Shake(int intensity = 25, int durationMs = 800)
    {
        bool wasInAlternateBuffer = AlternateBuffer.IsActive;
        if (wasInAlternateBuffer) AlternateBuffer.Exit();

        try
        {
            IntPtr windowToShake = FindWindowToShake();
            if (windowToShake != IntPtr.Zero)
                PerformShake(windowToShake, intensity, durationMs);
        }
        finally
        {
            if (wasInAlternateBuffer)
            {
                ConsoleHelper.EnableAnsiSupport();
                AlternateBuffer.Enter();
                ScreenLayout.DrawLayout(); // borders need redrawing after buffer switch
            }
        }
    }

    // ────────────────────────────────────────────────────────── Private ─────────────────────────────────────────────────────

    private static IntPtr FindWindowToShake()
    {
        // conhost: GetConsoleWindow returns the actual visible window
        IntPtr consoleWindow = GetConsoleWindow();
        if (consoleWindow != IntPtr.Zero)
        {
            if (GetWindowRect(consoleWindow, out RECT rect))
            {
                int w = rect.Right - rect.Left;
                int h = rect.Bottom - rect.Top;

                if (w > 50 && h > 50)
                    return consoleWindow;
            }

            // Windows Terminal: console window is hidden, root ancestor is the WT frame
            IntPtr rootWindow = GetAncestor(consoleWindow, GA_ROOT);
            if (rootWindow != IntPtr.Zero && rootWindow != consoleWindow)
                return rootWindow;
        }

        return GetForegroundWindow();
    }

    private static void PerformShake(IntPtr handleWnd, int intensity, int durationMs)
    {
        ShowWindow(handleWnd, SW_RESTORE);
        if (!GetWindowRect(handleWnd, out RECT rect)) return;

        int origX = rect.Left, origY = rect.Top;
        int width = rect.Right - rect.Left, height = rect.Bottom - rect.Top;
        if (width <= 0 || height <= 0) return;

        var random = new Random();
        var sw = Stopwatch.StartNew();

        while (sw.ElapsedMilliseconds < durationMs)
        {
            int offsetX = random.Next(-intensity, intensity + 1);
            int offsetY = random.Next(-intensity, intensity + 1);
            SetWindowPos(handleWnd, IntPtr.Zero, origX + offsetX, origY + offsetY, width, height, SWP_SHOWWINDOW | SWP_NOZORDER);
            Thread.Sleep(20);
        }

        SetWindowPos(handleWnd, IntPtr.Zero, origX, origY, width, height, SWP_SHOWWINDOW | SWP_NOZORDER);
    }
}
