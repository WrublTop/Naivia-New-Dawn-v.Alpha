using Spectre.Console;
using System.Text;

namespace C__Programming_Project;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                        OPTIONS SCREEN                                                                                                      ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Interactive options menu for main menu. Styled consistently with loading animation.
/// Uses incremental rendering to avoid flicker.
/// </summary>
internal static class OptionsScreen
{
    private const string CLEAR = "\x1b[2J\x1b[H";
    private const string HIDE_CURSOR = "\x1b[?25l";
    private const string SHOW_CURSOR = "\x1b[?25h";
    private const string RESET = "\x1b[0m";

    // Bar colors matching MirhaBlossomAnimation
    private const string BarFilledColor = "193;91;77";   // Ember orange
    private const string BarEmptyColor = "30;30;44";     // Dark indigo
    private const string BarBracketColor = "74;74;96";   // Muted indigo

    private static readonly string[] OptionsArt =
    [
        @" ██████╗ ██████╗ ████████╗██╗ ██████╗ ███╗   ██╗███████╗",
        @"██╔═══██╗██╔══██╗╚══██╔══╝██║██╔═══██╗████╗  ██║██╔════╝",
        @"██║   ██║██████╔╝   ██║   ██║██║   ██║██╔██╗ ██║███████╗",
        @"██║   ██║██╔═══╝    ██║   ██║██║   ██║██║╚██╗██║╚════██║",
        @"╚██████╔╝██║        ██║   ██╗╚██████╔╝██║ ╚████║███████║",
        @" ╚═════╝ ╚═╝        ╚═╝   ╚═╝ ╚═════╝ ╚═╝  ╚═══╝╚══════╝"
    ];

    private static readonly StringBuilder Buffer = new(8192);
    private static string[]? _gradients;

    // Layout cache
    private static int _cachedWidth, _cachedHeight;
    private static int _startY;
    private const int FrameWidth = 62;
    private const int BarWidth = 20;

    // Option labels - now localized dynamically
    private static string[] GetLabels() =>
    [
        Loc.Get("options.text_speed"),
        Loc.Get("options.skip_typewriter"),
        Loc.Get("options.music_volume"),
        Loc.Get("options.typewriter_volume"),
        Loc.Get("options.typewriter_sound"),
        Loc.Get("options.language"),
        Loc.Get("options.back")
    ];

    // ────────────────────────────────────────────────────────────── Public API ─────────────────────────────────────────────────────────

    public static void Show()
    {
        Console.Write(HIDE_CURSOR + CLEAR);
        Console.Out.Flush();

        PreCalculateGradients();

        try
        {
            _cachedWidth = ConsoleHelper.SafeWindowWidth;
            _cachedHeight = ConsoleHelper.SafeWindowHeight;

            int selectedIndex = 0;
            const int optionCount = 7;

            // Initial full render
            RenderFull(selectedIndex);

            while (true)
            {
                int currentWidth = ConsoleHelper.SafeWindowWidth;
                int currentHeight = ConsoleHelper.SafeWindowHeight;

                // Only full redraw on resize
                if (currentWidth != _cachedWidth || currentHeight != _cachedHeight)
                {
                    _cachedWidth = currentWidth;
                    _cachedHeight = currentHeight;
                    Console.Write(CLEAR);
                    RenderFull(selectedIndex);
                }

                if (ConsoleHelper.IsKeyAvailable())
                {
                    var key = ConsoleHelper.SafeReadKey(intercept: true);
                    if (!key.HasValue) continue;

                    int prevIndex = selectedIndex;
                    bool needsFullRedraw = false;

                    switch (key.Value.Key)
                    {
                        case ConsoleKey.UpArrow:
                        case ConsoleKey.W:
                            selectedIndex = (selectedIndex - 1 + optionCount) % optionCount;
                            break;

                        case ConsoleKey.DownArrow:
                        case ConsoleKey.S:
                            selectedIndex = (selectedIndex + 1) % optionCount;
                            break;

                        case ConsoleKey.LeftArrow:
                        case ConsoleKey.A:
                            AdjustOption(selectedIndex, -1);
                            if (selectedIndex == 5) needsFullRedraw = true; // Language change
                            else RenderOptionLine(selectedIndex, true);
                            break;

                        case ConsoleKey.RightArrow:
                        case ConsoleKey.D:
                            AdjustOption(selectedIndex, 1);
                            if (selectedIndex == 5) needsFullRedraw = true; // Language change
                            else RenderOptionLine(selectedIndex, true);
                            break;

                        case ConsoleKey.Enter:
                        case ConsoleKey.Spacebar:
                            if (selectedIndex == optionCount - 1) return;
                            ToggleOption(selectedIndex);
                            if (selectedIndex == 5) needsFullRedraw = true; // Language change
                            else RenderOptionLine(selectedIndex, true);
                            break;

                        case ConsoleKey.Escape:
                            return;
                    }

                    if (needsFullRedraw)
                    {
                        Console.Write(CLEAR);
                        RenderFull(selectedIndex);
                        continue;
                    }

                    // Selection changed - update only affected lines
                    if (prevIndex != selectedIndex)
                    {
                        RenderOptionLine(prevIndex, false);
                        RenderOptionLine(selectedIndex, true);
                    }
                }

                Thread.Sleep(16);
            }
        }
        finally
        {
            Console.Write(SHOW_CURSOR);
            ConsoleHelper.SetCursorVisible(true);
        }
    }

    // ────────────────────────────────────────────────────────────── Option Logic ─────────────────────────────────────────────────────────

    private static void AdjustOption(int index, int direction)
    {
        switch (index)
        {
            case 0: // Text Speed
                if (direction > 0) Settings.CycleTextSpeedUp();
                else Settings.CycleTextSpeedDown();
                break;
            case 2: // Music Volume
                if (direction > 0) Settings.IncreaseMusicVolume(0.1f);
                else Settings.DecreaseMusicVolume(0.1f);
                break;
            case 3: // Typewriter Volume
                if (direction > 0) Settings.IncreaseTypewriterVolume(0.1f);
                else Settings.DecreaseTypewriterVolume(0.1f);
                break;
            case 5: // Language
                Settings.CycleLanguage();
                break;
        }

        // Auto-save after every change
        SettingsPersistence.Save();
    }

    private static void ToggleOption(int index)
    {
        switch (index)
        {
            case 0: Settings.CycleTextSpeedUp(); break;
            case 1: Settings.ToggleSkipTypewriter(); break;
            case 4: Settings.ToggleTypewriterSound(); break;
            case 5: Settings.CycleLanguage(); break;
        }

        // Auto-save after every change
        SettingsPersistence.Save();
    }

    // ────────────────────────────────────────────────────────────── Layout ─────────────────────────────────────────────────────────────

    private static void PreCalculateGradients()
    {
        int totalLines = 25; // art(6) + spacing(2) + frame(1) + options(8) + frame(1) + spacing(2) + footer(1)
        _gradients = new string[totalLines];

        for (int i = 0; i < totalLines; i++)
        {
            _gradients[i] = MineralGradient.GetHex(i, totalLines, compressed: true);
        }
    }

    private static int GetCenterX(int contentWidth) => Math.Max(1, (_cachedWidth - contentWidth) / 2 + 1);

    // ────────────────────────────────────────────────────────────── Full Render ─────────────────────────────────────────────────────────

    private static void RenderFull(int selectedIndex)
    {
        Buffer.Clear();

        int totalHeight = 20; // Approximate total content height
        _startY = Math.Max(1, (_cachedHeight - totalHeight) / 2);
        int currentLine = 0;
        int screenY = _startY;

        // TITLE ART - Cold Indigo gradient
        int titleX = GetCenterX(OptionsArt[0].Length);
        foreach (var line in OptionsArt)
        {
            Buffer.Append($"\x1b[{screenY};{titleX}H");
            AppendWithColor(line, _gradients![currentLine++], bold: true);
            screenY++;
        }

        screenY += 2;
        currentLine += 2;

        // FRAME TOP
        int frameX = GetCenterX(FrameWidth);
        Buffer.Append($"\x1b[{screenY};{frameX}H");
        AppendBorder(FrameWidth, true, _gradients![currentLine++]);
        screenY += 2;

        Console.Write(Buffer.ToString());
        Console.Out.Flush();

        // OPTIONS (7 lines)
        for (int i = 0; i < 7; i++)
        {
            RenderOptionLineAt(screenY + i, i, i == selectedIndex);
        }
        screenY += 8; // 7 options + 1 spacing

        // FRAME BOTTOM
        Buffer.Clear();
        Buffer.Append($"\x1b[{screenY};{frameX}H");
        AppendBorder(FrameWidth, false, _gradients![Math.Min(currentLine + 7, _gradients.Length - 1)]);

        Console.Write(Buffer.ToString());
        Console.Out.Flush();

        screenY += 2;

        // CONTROLS HINT - Use Spectre.Console for pretty rendering
        Console.SetCursorPosition(0, screenY);

        string hint = $"[{Theme.EmberMuted}]↑↓[/] [{Theme.EmberText}]{Loc.Get("options.navigate")}[/]  " +
                     $"[dim]│[/]  " +
                     $"[{Theme.EmberMuted}]←→[/] [{Theme.EmberText}]{Loc.Get("options.adjust")}[/]  " +
                     $"[dim]│[/]  " +
                     $"[{Theme.EmberMuted}]Enter[/] [{Theme.EmberText}]{Loc.Get("options.toggle")}[/]  " +
                     $"[dim]│[/]  " +
                     $"[{Theme.EmberMuted}]Esc[/] [{Theme.EmberText}]{Loc.Get("options.back")}[/]";

        AnsiConsole.Write(Align.Center(new Markup(hint)));
    }

    // ────────────────────────────────────────────────────────────── Incremental Render ─────────────────────────────────────────────────

    private static void RenderOptionLine(int index, bool isSelected)
    {
        // Calculate screen Y for this option
        // startY + art(6) + spacing(2) + frame+spacing(2) + index
        int screenY = _startY + 6 + 2 + 2 + index;
        RenderOptionLineAt(screenY, index, isSelected);
    }

    private static void RenderOptionLineAt(int screenY, int index, bool isSelected)
    {
        var labels = GetLabels();
        if (index < 0 || index >= labels.Length) return;

        Buffer.Clear();

        // Clear line first
        Buffer.Append($"\x1b[{screenY};1H");
        Buffer.Append(new string(' ', _cachedWidth));

        // Calculate content positioning - center a 56 char wide content area
        int contentWidth = 56;
        int contentX = GetCenterX(contentWidth);

        Buffer.Append($"\x1b[{screenY};{contentX}H");

        string label = labels[index];

        // Cursor (2 chars)
        if (isSelected)
            Buffer.Append($"\x1b[38;2;{BarFilledColor}m\x1b[1m▸ {RESET}");
        else
            Buffer.Append("  ");

        // Label (22 chars padded)
        string labelColor = isSelected ? BarFilledColor : "160;140;130";
        Buffer.Append($"\x1b[38;2;{labelColor}m{label,-22}{RESET}");

        // Value (remaining space)
        switch (index)
        {
            case 0: // Text Speed
                AppendTextSpeedValue(isSelected);
                break;
            case 1: // Skip Typewriter
                AppendToggleValue(Settings.SkipTypewriterEnabled);
                break;
            case 2: // Music Volume
                AppendVolumeBar(Settings.MusicVolume, isSelected);
                break;
            case 3: // Typewriter Volume
                AppendVolumeBar(Settings.TypewriterVolume, isSelected);
                break;
            case 4: // Typewriter Sound
                AppendToggleValue(Settings.TypewriterSoundEnabled);
                break;
            case 5: // Language
                AppendLanguageValue(Settings.LanguageName, isSelected);
                break;
            case 6: // Back - no value
                break;
        }

        Console.Write(Buffer.ToString());
        Console.Out.Flush();
    }

    // ────────────────────────────────────────────────────────────── Value Formatters ─────────────────────────────────────────────────

    private static void AppendTextSpeedValue(bool isSelected)
    {
        string arrowColor = isSelected ? BarFilledColor : BarBracketColor;
        string textColor = isSelected ? BarFilledColor : "160;140;130";

        Buffer.Append($"\x1b[38;2;{arrowColor}m◄ {RESET}");
        Buffer.Append($"\x1b[38;2;{textColor}m{Settings.LocalizedTextSpeedName,-12}{RESET}");
        Buffer.Append($"\x1b[38;2;{arrowColor}m ►{RESET}");
    }

    private static void AppendToggleValue(bool isOn)
    {
        string onText = Loc.Get("options.on");
        string offText = Loc.Get("options.off");

        if (isOn)
        {
            // ON is bright, OFF is dim
            Buffer.Append($"\x1b[38;2;{BarFilledColor}m\x1b[1m■ {onText}  {RESET}");
            Buffer.Append($"\x1b[38;2;{BarEmptyColor}m□ {offText}{RESET}");
        }
        else
        {
            // ON is dim, OFF is bright red
            Buffer.Append($"\x1b[38;2;{BarEmptyColor}m□ {onText}  {RESET}");
            Buffer.Append($"\x1b[38;2;180;60;60m\x1b[1m■ {offText}{RESET}");
        }
    }

    private static void AppendVolumeBar(float volume, bool isSelected)
    {
        string arrowColor = isSelected ? BarFilledColor : BarBracketColor;

        // Round to nearest 10% to avoid weird values like 9%, 39%
        int percentRaw = (int)Math.Round(volume * 100);
        int percentRounded = (int)(Math.Round(volume * 10) * 10);

        int filled = (int)Math.Round(volume * BarWidth);
        int empty = BarWidth - filled;

        // Arrow and bracket
        Buffer.Append($"\x1b[38;2;{arrowColor}m◄[{RESET}");

        // Filled portion - using ▌ like loading bar
        if (filled > 0)
            Buffer.Append($"\x1b[38;2;{BarFilledColor}m{new string('▌', filled)}{RESET}");

        // Empty portion
        if (empty > 0)
            Buffer.Append($"\x1b[38;2;{BarEmptyColor}m{new string('▌', empty)}{RESET}");

        // Close bracket and percentage (use raw percent for accuracy)
        Buffer.Append($"\x1b[38;2;{arrowColor}m]{RESET}");
        Buffer.Append($"\x1b[38;2;{(isSelected ? BarFilledColor : "160;140;130")}m {percentRaw,3}%{RESET}");
        Buffer.Append($"\x1b[38;2;{arrowColor}m ►{RESET}");
    }

    private static void AppendLanguageValue(string language, bool isSelected)
    {
        string arrowColor = isSelected ? BarFilledColor : BarBracketColor;

        Buffer.Append($"\x1b[38;2;{arrowColor}m◄ {RESET}");
        Buffer.Append($"\x1b[38;2;{(isSelected ? BarFilledColor : "160;140;130")}m{language,-20}{RESET}");
        Buffer.Append($"\x1b[38;2;{arrowColor}m ►{RESET}");
    }

    // ────────────────────────────────────────────────────────────── Helpers ─────────────────────────────────────────────────────────────

    private static void AppendWithColor(string text, string hexColor, bool bold = false)
    {
        string rgb = HexToRgb(hexColor);
        Buffer.Append($"\x1b[38;2;{rgb}m");
        if (bold) Buffer.Append("\x1b[1m");
        Buffer.Append(text);
        Buffer.Append(RESET);
    }

    private static void AppendBorder(int width, bool isTop, string hexColor)
    {
        char left = isTop ? '╔' : '╚';
        char right = isTop ? '╗' : '╝';
        Buffer.Append($"\x1b[38;2;{HexToRgb(hexColor)}m{left}{new string('═', width - 2)}{right}{RESET}");
    }

    private static string HexToRgb(string hex)
    {
        hex = hex.TrimStart('#');
        int r = Convert.ToInt32(hex.Substring(0, 2), 16);
        int g = Convert.ToInt32(hex.Substring(2, 2), 16);
        int b = Convert.ToInt32(hex.Substring(4, 2), 16);
        return $"{r};{g};{b}";
    }
}
