using System.Runtime.InteropServices;

namespace C__Programming_Project;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                            CONSOLE HELPER                                                                                                  ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Safe wrappers around Console APIs that can throw in piped/redirected scenarios.
/// </summary>
internal static class ConsoleHelper
{
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr GetStdHandle(int nStdHandle);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);

    private const int STD_OUTPUT_HANDLE = -11;
    private const uint ENABLE_VIRTUAL_TERMINAL_PROCESSING = 0x0004;

    public static void EnableAnsiSupport()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) return;

        var handle = GetStdHandle(STD_OUTPUT_HANDLE);
        if (handle == IntPtr.Zero) return;

        if (GetConsoleMode(handle, out uint mode))
        {
            mode |= ENABLE_VIRTUAL_TERMINAL_PROCESSING;
            SetConsoleMode(handle, mode);
        }
    }

    public static void SafeSetCursor(int left, int top)
    {
        try
        {
            int bh = Console.BufferHeight;
            int bw = Console.BufferWidth;
            if (left < 0 || top < 0 || top >= bh) return;
            Console.SetCursorPosition(Math.Min(left, bw - 1), top);
        }
        catch { }
    }

    public static void SetCursorVisible(bool visible)
    {
        try { Console.CursorVisible = visible; } catch { }
    }

    public static void SafeClear()
    {
        try { Console.Clear(); } catch { }
    }

    public static bool IsKeyAvailable()
    {
        try { return Console.KeyAvailable; }
        catch { return false; }
    }

    public static ConsoleKeyInfo? SafeReadKey(bool intercept = true)
    {
        try { return Console.ReadKey(intercept); }
        catch { return null; }
    }

    public static int SafeBufferHeight => TryGet(() => Console.BufferHeight, 24);
    public static int SafeWindowWidth => TryGet(() => Console.WindowWidth, 80);
    public static int SafeWindowHeight => TryGet(() => Console.WindowHeight, 24);

    private static int TryGet(Func<int> getter, int fallback)
    {
        try { return getter(); }
        catch { return fallback; }
    }
}
