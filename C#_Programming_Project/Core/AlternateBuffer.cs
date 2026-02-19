using Spectre.Console;

namespace C__Programming_Project;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                            ALTERNATE BUFFER                                                                                                ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

internal static class AlternateBuffer
{
    private static bool _isActive;
    public static bool IsActive => _isActive;

    public static void Enter()
    {
        if (_isActive) return;
        try { Console.Write(AnsiCodes.EnterAltBuffer); } catch { }
        Clear();
        _isActive = true;
    }

    public static void Exit()
    {
        if (!_isActive) return;
        try { Console.Write(AnsiCodes.ExitAltBuffer); } catch { }
        _isActive = false;
    }

    public static void Clear()
    {
        try { Console.Write(AnsiCodes.Clear); } catch { }
    }

    public static void RunInMainBuffer(Action action)
    {
        bool wasActive = _isActive;
        if (wasActive) Exit();

        try
        {
            ConsoleHelper.SafeClear();
            action();
            Console.WriteLine();

            int windowWidth = ConsoleHelper.SafeWindowWidth;
            string prompt = "Press any key to return to game...";
            int leftPad = Math.Max(0, (windowWidth - prompt.Length) / 2);

            Console.SetCursorPosition(leftPad, Console.CursorTop);
            AnsiConsole.MarkupLine($"[dim {Theme.StoneGray}]{prompt}[/]");

            Console.ReadKey(intercept: true);
        }
        finally
        {
            if (wasActive) Enter();
        }
    }

    /// <summary>Same as RunInMainBuffer but without the "Press any key" prompt.</summary>
    public static void RunInMainBufferRaw(Action action)
    {
        bool wasActive = _isActive;
        if (wasActive) Exit();

        try
        {
            ConsoleHelper.SafeClear();
            action();
        }
        finally
        {
            if (wasActive) Enter();
        }
    }
}
