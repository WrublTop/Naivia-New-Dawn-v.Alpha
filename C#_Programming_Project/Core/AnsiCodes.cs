namespace C__Programming_Project;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                       ANSI ESCAPE CODES                                                                                                                     ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Centralized ANSI escape code constants used across the application.
/// Eliminates duplication of ANSI strings in animation and UI classes.
/// </summary>
internal static class AnsiCodes
{
    /// <summary>Clear screen and move cursor to home position.</summary>
    public const string Clear = "\x1b[2J\x1b[H";

    /// <summary>Hide cursor.</summary>
    public const string HideCursor = "\x1b[?25l";

    /// <summary>Show cursor.</summary>
    public const string ShowCursor = "\x1b[?25h";

    /// <summary>Reset all text attributes.</summary>
    public const string Reset = "\x1b[0m";

    /// <summary>Enter alternate screen buffer (preserves main buffer).</summary>
    public const string EnterAltBuffer = "\x1b[?1049h";

    /// <summary>Exit alternate screen buffer (restores main buffer).</summary>
    public const string ExitAltBuffer = "\x1b[?1049l";

    /// <summary>Bold text.</summary>
    public const string Bold = "\x1b[1m";

    /// <summary>Dim text.</summary>
    public const string Dim = "\x1b[2m";

    /// <summary>Move cursor to specific position. Use with string.Format or interpolation.</summary>
    /// <remarks>Usage: $"\x1b[{row};{col}H" or string.Format(CursorPosition, row, col)</remarks>
    public const string CursorPositionFormat = "\x1b[{0};{1}H";

    /// <summary>Set foreground color (24-bit). Use with RGB values.</summary>
    /// <remarks>Usage: $"\x1b[38;2;{r};{g};{b}m"</remarks>
    public const string FgColorFormat = "\x1b[38;2;{0};{1};{2}m";

    /// <summary>Set background color (24-bit). Use with RGB values.</summary>
    /// <remarks>Usage: $"\x1b[48;2;{r};{g};{b}m"</remarks>
    public const string BgColorFormat = "\x1b[48;2;{0};{1};{2}m";

    /// <summary>
    /// Moves cursor to specified row and column.
    /// </summary>
    public static string MoveCursor(int row, int col) => $"\x1b[{row};{col}H";

    /// <summary>
    /// Sets foreground color using RGB values.
    /// </summary>
    public static string SetFgColor(int r, int g, int b) => $"\x1b[38;2;{r};{g};{b}m";

    /// <summary>
    /// Sets foreground color using semicolon-separated RGB string (e.g., "255;128;64").
    /// </summary>
    public static string SetFgColor(string rgb) => $"\x1b[38;2;{rgb}m";
}
