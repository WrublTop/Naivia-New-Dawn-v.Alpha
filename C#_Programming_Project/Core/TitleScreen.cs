using C__Programming_Project.GameSystems.Managers;
using Spectre.Console;
using System.Text;

namespace C__Programming_Project;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                    PRODUCTION-QUALITY TITLE SCREEN                                                                                                           ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Production-quality title screen with frame buffering and smooth cursor animation.
/// </summary>
internal static class TitleScreen
{
    // ────────────────────────────────────────────────────────────── Constants ─────────────────────────────────────────────────────────
    
    private const string CLEAR = AnsiCodes.Clear;
    private const string HIDE_CURSOR = AnsiCodes.HideCursor;
    private const string SHOW_CURSOR = AnsiCodes.ShowCursor;
    private const string RESET = AnsiCodes.Reset;
    
    // ─────────────────────────────────────────────────────────────── Enums ──────────────────────────────────────────────────────────────────

    public enum MenuResult { NewGame, Continue, LoadGame, Options, Credits, Exit }

    // ────────────────────────────────────────────────────────────── Static Art ─────────────────────────────────────────────────────────────

    private static readonly string[] TitleArt =
    [
        @"███╗   ██╗ █████╗ ██╗██╗   ██╗██╗ █████╗ ",
        @"████╗  ██║██╔══██╗██║██║   ██║██║██╔══██╗",
        @"██╔██╗ ██║███████║██║██║   ██║██║███████║",
        @"██║╚██╗██║██╔══██║██║╚██╗ ██╔╝██║██╔══██║",
        @"██║ ╚████║██║  ██║██║ ╚████╔╝ ██║██║  ██║",
        @"╚═╝  ╚═══╝╚═╝  ╚═╝╚═╝  ╚═══╝  ╚═╝╚═╝  ╚═╝"
    ];

    private static readonly string[] SubtitleArt = [@"——— N E W   D A W N ———"];

    private static readonly string[] OptionsArt =
    [
        @" ██████╗ ██████╗ ████████╗██╗ ██████╗ ███╗   ██╗███████╗",
        @"██╔═══██╗██╔══██╗╚══██╔══╝██║██╔═══██╗████╗  ██║██╔════╝",
        @"██║   ██║██████╔╝   ██║   ██║██║   ██║██╔██╗ ██║███████╗",
        @"██║   ██║██╔═══╝    ██║   ██║██║   ██║██║╚██╗██║╚════██║",
        @"╚██████╔╝██║        ██║   ██╗╚██████╔╝██║ ╚████║███████║",
        @" ╚═════╝ ╚═╝        ╚═╝   ╚═╝ ╚═════╝ ╚═╝  ╚═══╝╚══════╝"
    ];

    private static readonly string[] CreditsArt =
    [
        @" ██████╗██████╗ ███████╗██████╗ ██╗████████╗███████╗",
        @"██╔════╝██╔══██╗██╔════╝██╔══██╗██║╚══██╔══╝██╔════╝",
        @"██║     ██████╔╝█████╗  ██║  ██║██║   ██║   ███████╗",
        @"██║     ██╔══██╗██╔══╝  ██║  ██║██║   ██║   ╚════██║",
        @"╚██████╗██║  ██║███████╗██████╔╝██║   ██║   ███████║",
        @" ╚═════╝╚═╝  ╚═╝╚══════╝╚═════╝ ╚═╝   ╚═╝   ╚══════╝"
    ];

    private static readonly string[] CursorFrames = [">  ", ">> ", ">>>", ">> "];

    // SaveGame/LoadGame Art (kept for SaveManager compatibility)
    public static readonly string[] SaveGameArt =
    [
        @"███████╗ █████╗ ██╗   ██╗███████╗     █████░░╗  █████╗ ███╗   ███╗███████╗",
        @"██╔════╝██╔══██╗██║   ██║██╔════╝    ██╔════╝ ██╔══██╗████╗ ████║██╔════╝",
        @"███████╗███████║██║   ██║█████╗      ██║  ███╗███████║██╔████╔██║█████╗  ",
        @"╚════██║██╔══██║╚██╗ ██╔╝██╔══╝      ██║   ██║██╔══██║██║╚██╔╝██║██╔══╝  ",
        @"███████║██║  ██║ ╚████╔╝ ███████╗    ╚██████╔╝██║  ██║██║ ╚═╝ ██║███████╗",
        @"╚══════╝╚═╝  ╚═╝  ╚═══╝  ╚══════╝     ╚═════╝ ╚═╝  ╚═╝╚═╝     ╚═╝╚══════╝"
    ];

    public static readonly string[] LoadGameArt =
    [
        @"██╗      ██████╗  █████╗ ██████╗      ██████╗  █████╗ ███╗   ███╗███████╗",
        @"██║     ██╔═══██╗██╔══██╗██╔══██╗    ██╔════╚██╔══██╗████╗ ████║██╔════╝",
        @"██║     ██║   ██║███████║██║  ██║    ██║  ███╗███████║██╔████╔██║█████╗  ",
        @"██╗     ██║   ██║██╔══██║██║  ██║    ██║   ██║██╔══██║██║╚██╔╝██║██╔══╝  ",
        @"███████╗╚██████╔╝██║  ██║██████╔╝    ╚██████╔╝██║  ██║██║ ╚═╝ ██║███████╗",
        @"╚══════╝ ╚═════╝ ╚═╝  ╚═╝╚═════╝      ╚═════╝ ╚═╝  ╚═╝╚═╝     ╚═╝╚══════╝"
    ];

    private static readonly StringBuilder Buffer = new(32768);
    
    // Pre-calculated gradient colors (computed once, reused forever)
    private static string[]? _mainMenuGradients = null;
    private static string[]? _creditsGradients = null;
    private static string[]? _optionsGradients = null;

    // ────────────────────────────────────────────────────────────── Layout ─────────────────────────────────────────────────────────────────

    private sealed record MenuLayout(
        int WindowWidth,
        int WindowHeight,
        int StartY,
        int TitlePadding,
        int SubtitlePadding,
        int FramePadding,
        int MenuPadding,
        int FrameWidth,
        int MenuStartY,
        int[] MenuLineYs
    );

    private static MenuLayout CalculateLayout(string[] options)
    {
        int windowWidth = ConsoleHelper.SafeWindowWidth;
        int windowHeight = ConsoleHelper.SafeWindowHeight;
        int titleWidth = TitleArt[0].Length;
        int subtitleWidth = SubtitleArt[0].Length;
        int maxOptionLength = options.Max(o => o.Length) + 5;
        int frameWidth = maxOptionLength + 2;
        
        // Calculate total content height
        int titleHeight = TitleArt.Length;
        int subtitleHeight = SubtitleArt.Length;
        int menuHeight = options.Length;
        int totalHeight = titleHeight + 1 + subtitleHeight + 2 + 1 + 1 + menuHeight + 1 + 1 + 2;
        
        int startY = Math.Max(0, (windowHeight - totalHeight) / 2);
        int currentY = startY;
        
        // Calculate absolute Y positions
        currentY += titleHeight + 1; // Title + blank
        currentY += subtitleHeight + 2; // Subtitle + 2 blanks
        currentY += 1 + 1; // Top border + blank
        int menuStartY = currentY;
        
        // Calculate each menu line Y position
        int[] menuLineYs = new int[options.Length];
        for (int i = 0; i < options.Length; i++)
        {
            menuLineYs[i] = currentY + i;
        }
        
        return new MenuLayout(
            windowWidth,
            windowHeight,
            startY,
            Math.Max(0, (windowWidth - titleWidth) / 2),
            Math.Max(0, (windowWidth - subtitleWidth) / 2),
            Math.Max(0, (windowWidth - frameWidth) / 2),
            Math.Max(0, (windowWidth - maxOptionLength) / 2),
            frameWidth,
            menuStartY,
            menuLineYs
        );
    }

    // ────────────────────────────────────────────────────────────── Public API ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Displays the main menu with smooth animated cursor and handles user navigation.
    /// Uses frame buffering and alternate buffer techniques from MirhaBlossomAnimationV3.
    /// </summary>
    public static MenuResult ShowMainMenu()
    {
        Console.Write(HIDE_CURSOR + CLEAR);
        Console.Out.Flush();
        
        try
        {
            string[] options = [
                Loc.Get("menu.new_game"),
                Loc.Get("menu.continue"),
                Loc.Get("menu.load_game"),
                Loc.Get("menu.options"),
                Loc.Get("menu.credits"),
                Loc.Get("menu.exit")
            ];
            int selectedIndex = 0;
            int cursorFrame = 0;
            var lastFrameTime = DateTime.Now;

            // Pre-calculate gradients ONCE
            PreCalculateMainMenuGradients(options.Length);
            
            var layout = CalculateLayout(options);
            
            // Track window size for resize detection
            int prevWidth = layout.WindowWidth;
            int prevHeight = layout.WindowHeight;
            
            RenderFullMenu(options, selectedIndex, cursorFrame, layout);

            while (true)
            {
                // Check for resize FIRST
                int currentWidth = ConsoleHelper.SafeWindowWidth;
                int currentHeight = ConsoleHelper.SafeWindowHeight;
                bool wasResized = (currentWidth != prevWidth || currentHeight != prevHeight);
                
                if (wasResized)
                {
                    // Recalculate layout with new dimensions
                    Console.Write(CLEAR);
                    prevWidth = currentWidth;
                    prevHeight = currentHeight;
                    layout = CalculateLayout(options);
                    RenderFullMenu(options, selectedIndex, cursorFrame, layout);
                }
                else
                {
                    // Normal cursor animation (only if no resize)
                    bool needsCursorUpdate = (DateTime.Now - lastFrameTime).TotalMilliseconds >= GameConfiguration.CURSOR_ANIMATION_DELAY_MS;
                    
                    if (needsCursorUpdate)
                    {
                        cursorFrame = (cursorFrame + 1) % CursorFrames.Length;
                        lastFrameTime = DateTime.Now;
                        UpdateCursorFrame(selectedIndex, cursorFrame, layout);
                    }
                }

                if (ConsoleHelper.IsKeyAvailable())
                {
                    var key = ConsoleHelper.SafeReadKey(intercept: true);
                    if (key is null)
                    {
                        Thread.Sleep(16);
                        continue;
                    }
                    
                    int previousIndex = selectedIndex;

                    switch (key.Value.Key)
                    {
                        case ConsoleKey.UpArrow or ConsoleKey.W:
                            selectedIndex = (selectedIndex - 1 + options.Length) % options.Length;
                            break;
                        case ConsoleKey.DownArrow or ConsoleKey.S:
                            selectedIndex = (selectedIndex + 1) % options.Length;
                            break;
                        case ConsoleKey.Enter or ConsoleKey.Spacebar:
                            Console.Write(SHOW_CURSOR);
                            return (MenuResult)selectedIndex;
                        case ConsoleKey.Escape:
                            Console.Write(SHOW_CURSOR);
                            return MenuResult.Exit;
                    }

                    if (previousIndex != selectedIndex)
                    {
                        cursorFrame = 0;
                        lastFrameTime = DateTime.Now;
                        UpdateMenuSelection(options, previousIndex, selectedIndex, layout);
                    }
                }

                Thread.Sleep(16); // ~60 FPS
            }
        }
        finally
        {
            Console.Write(SHOW_CURSOR);
        }
    }

    /// <summary>Displays splash screen with loading spinner.</summary>
    public static void ShowSplash(int durationMs = GameConfiguration.SPLASH_DURATION_MS)
    {
        Console.Write(HIDE_CURSOR + CLEAR);
        Console.Out.Flush();
        
        try
        {
            var layout = CalculateLayout([""]);
            RenderTitleOnly(layout);

            AnsiConsole.Status()
                .Spinner(Spinner.Known.Star)
                .SpinnerStyle(Style.Parse(Theme.VeylithActive))
                .Start($"[dim {Theme.VergiumMid}]Loading...[/]", _ => Thread.Sleep(durationMs));
        }
        finally
        {
            Console.Write(SHOW_CURSOR);
        }
    }

    /// <summary>Plays the Mirha Blossom loading animation with preloading.</summary>
    public static void ShowLoadingAnimation() => LoadingScreen.Play();

    /// <summary>Displays credits screen with gradient styling.</summary>
    public static void ShowCredits()
    {
        const string HIDE_CURSOR = "\x1b[?25l";
        const string SHOW_CURSOR = "\x1b[?25h";
        const string CLEAR = "\x1b[2J\x1b[H";
        
        Console.Write(HIDE_CURSOR + CLEAR);
        Console.Out.Flush();
        
        try
        {
            PreCalculateCreditsGradients();
            
            int prevWidth = ConsoleHelper.SafeWindowWidth;
            int prevHeight = ConsoleHelper.SafeWindowHeight;
            
            RenderCreditsScreen();
            
            // Resize-aware input loop
            while (true)
            {
                // Check for resize
                int currentWidth = ConsoleHelper.SafeWindowWidth;
                int currentHeight = ConsoleHelper.SafeWindowHeight;
                bool wasResized = (currentWidth != prevWidth || currentHeight != prevHeight);
                
                if (wasResized)
                {
                    // Re-render with new dimensions
                    Console.Write(CLEAR);
                    prevWidth = currentWidth;
                    prevHeight = currentHeight;
                    RenderCreditsScreen();
                }
                
                // Check for key press
                if (ConsoleHelper.IsKeyAvailable())
                {
                    var key = ConsoleHelper.SafeReadKey(intercept: true);
                    if (key.HasValue) // Any key exits
                        break;
                }
                
                Thread.Sleep(50); // Check resize ~20 times/second
            }
        }
        finally
        {
            Console.Write(SHOW_CURSOR);
            ConsoleHelper.SetCursorVisible(true);
        }
    }

    /// <summary>Displays options/settings screen with interactive controls.</summary>
    public static void ShowOptions()
    {
        OptionsScreen.Show();
    }

    // ────────────────────────────────────────────────────────────── Public Utilities (SaveManager API) ───────────────────────────────────────

    /// <summary>Escapes Spectre.Console markup characters.</summary>
    public static string EscapeMarkup(string text) => text.Replace("[", "[[").Replace("]", "]]");
    
    /// <summary>Gets vertical gradient color as hex string (compressed).</summary>
    public static string GetVerticalGradientColor(int lineIndex, int totalLines) =>
        MineralGradient.GetHex(lineIndex, totalLines, compressed: true);
    
    /// <summary>Renders a horizontal frame border with gradient coloring.</summary>
    public static void RenderUniformFramePublic(int width, bool isTop, string color)
    {
        char left = isTop ? '╔' : '╚';
        char right = isTop ? '╗' : '╝';
        AnsiConsole.Markup($"[{color}]{left}{new string('═', width - 2)}{right}[/]");
    }

    /// <summary>Checks if any valid save files exist.</summary>
    public static bool HasSaveFiles() => SaveManager.HasSaveFiles();

    /// <summary>Gets the slot number of the most recently saved game.</summary>
    public static int GetLatestSaveSlot() => SaveManager.GetLatestSaveSlot();

    // ────────────────────────────────────────────────────────────── Pre-Calculate Gradients ──────────────────────────────────────────────────

    private static void PreCalculateMainMenuGradients(int optionCount)
    {
        if (_mainMenuGradients != null) return;
        
        int totalLines = TitleArt.Length + 1 + SubtitleArt.Length + 2 + 1 + 1 + optionCount + 1 + 1 + 2;
        _mainMenuGradients = new string[totalLines];
        
        const int gradientShift = 2;
        for (int i = 0; i < totalLines; i++)
        {
            _mainMenuGradients[i] = MineralGradient.GetHex(i + gradientShift, totalLines, compressed: true);
        }
    }

    private static void PreCalculateCreditsGradients()
    {
        if (_creditsGradients != null) return;
        
        int totalLines = CreditsArt.Length + 2 + 3 + 9 + 2 + 3;
        _creditsGradients = new string[totalLines];
        
        for (int i = 0; i < totalLines; i++)
        {
            _creditsGradients[i] = MineralGradient.GetHex(i, totalLines, compressed: true);
        }
    }

    private static void PreCalculateOptionsGradients()
    {
        if (_optionsGradients != null) return;
        
        int totalLines = OptionsArt.Length + 2 + 3 + 4 + 2 + 4;
        _optionsGradients = new string[totalLines];
        
        for (int i = 0; i < totalLines; i++)
        {
            _optionsGradients[i] = MineralGradient.GetHex(i, totalLines, compressed: true);
        }
    }

    // ────────────────────────────────────────────────────────────── Main Menu Rendering ───────────────────────────────────────────────────────

    private static void RenderFullMenu(string[] options, int selectedIndex, int cursorFrame, MenuLayout layout)
    {
        Buffer.Clear();
        
        int currentLine = 0;
        
        // Vertical padding
        for (int i = 0; i < layout.StartY; i++)
            Buffer.Append('\n');
        
        // Title art - COLD INDIGO (structure)
        foreach (var line in TitleArt)
        {
            Buffer.Append(new string(' ', layout.TitlePadding));
            AppendWithColor(line, _mainMenuGradients![currentLine++], bold: true);
            Buffer.Append('\n');
        }
        
        Buffer.Append('\n');
        currentLine++;
        
        // Subtitle - COLD INDIGO (structure)
        foreach (var line in SubtitleArt)
        {
            Buffer.Append(new string(' ', layout.SubtitlePadding));
            AppendWithColor(line, _mainMenuGradients![currentLine++], bold: true);
            Buffer.Append('\n');
        }
        
        Buffer.Append("\n\n");
        currentLine += 2;
        
        // Top border - COLD INDIGO (structure)
        Buffer.Append(new string(' ', layout.FramePadding));
        AppendBorder(layout.FrameWidth, true, _mainMenuGradients![currentLine++]);
        Buffer.Append("\n\n");
        currentLine++;
        
        // Menu options - WARM ORANGE (text!)
        for (int i = 0; i < options.Length; i++)
        {
            Buffer.Append(new string(' ', layout.MenuPadding));
            bool isSelected = i == selectedIndex;
            
            if (isSelected)
            {
                // SELECTED: Bright burnt orange #C15B4D
                string textColor = HexToRgb(Theme.EmberText);
                Buffer.Append($"\x1b[38;2;{textColor}m\x1b[1m{CursorFrames[cursorFrame]}{options[i]}{RESET}");
            }
            else
            {
                // UNSELECTED: Dim orange (EmberMuted)
                string textColor = HexToRgb(Theme.EmberMuted);
                Buffer.Append($"\x1b[38;2;{textColor}m\x1b[2m   {options[i]}{RESET}");
            }
            Buffer.Append('\n');
            currentLine++; // Still track gradient line for border alignment
        }
        
        Buffer.Append('\n');
        currentLine++;
        
        // Bottom border - COLD INDIGO (structure)
        Buffer.Append(new string(' ', layout.FramePadding));
        string bottomBorderColor = _mainMenuGradients![currentLine++];
        AppendBorder(layout.FrameWidth, false, bottomBorderColor);
        Buffer.Append("\n\n");
        
        // Footer - SAME color as bottom border for consistency/readability
        string footer = Loc.Get("menu.footer");
        Buffer.Append(new string(' ', Math.Max(0, (layout.WindowWidth - footer.Length) / 2)));
        AppendWithColor(footer, bottomBorderColor);
        Buffer.Append('\n');
        
        Console.Write(Buffer.ToString());
        Console.Out.Flush();
    }

    private static void UpdateCursorFrame(int selectedIndex, int cursorFrame, MenuLayout layout)
    {
        // Use ANSI cursor positioning to update ONLY the cursor
        int lineY = layout.MenuLineYs[selectedIndex];
        Buffer.Clear();
        Buffer.Append($"\x1b[{lineY + 1};{layout.MenuPadding + 1}H"); // Move cursor
        
        // WARM ORANGE selection cursor
        string textColor = HexToRgb(Theme.EmberText);
        Buffer.Append($"\x1b[38;2;{textColor}m\x1b[1m{CursorFrames[cursorFrame]}{RESET}");
        
        Console.Write(Buffer.ToString());
        Console.Out.Flush();
    }

    private static void UpdateMenuSelection(string[] options, int oldIndex, int newIndex, MenuLayout layout)
    {
        Buffer.Clear();
        
        // Deselect old - DIM ORANGE
        int oldLineY = layout.MenuLineYs[oldIndex];
        Buffer.Append($"\x1b[{oldLineY + 1};1H"); // Move to start of line
        Buffer.Append(new string(' ', layout.WindowWidth)); // Clear line
        Buffer.Append($"\x1b[{oldLineY + 1};{layout.MenuPadding + 1}H"); // Reposition
        
        string dimColor = HexToRgb(Theme.EmberMuted);
        Buffer.Append($"\x1b[38;2;{dimColor}m\x1b[2m   {options[oldIndex]}{RESET}");
        
        // Select new - BRIGHT ORANGE #C15B4D
        int newLineY = layout.MenuLineYs[newIndex];
        Buffer.Append($"\x1b[{newLineY + 1};1H");
        Buffer.Append(new string(' ', layout.WindowWidth));
        Buffer.Append($"\x1b[{newLineY + 1};{layout.MenuPadding + 1}H");
        
        string brightColor = HexToRgb(Theme.EmberText);
        Buffer.Append($"\x1b[38;2;{brightColor}m\x1b[1m{CursorFrames[0]}{options[newIndex]}{RESET}");
        
        Console.Write(Buffer.ToString());
        Console.Out.Flush();
    }

    private static void RenderTitleOnly(MenuLayout layout)
    {
        Buffer.Clear();
        
        int totalTitleLines = TitleArt.Length + SubtitleArt.Length + 1;
        int startY = Math.Max(0, (layout.WindowHeight - (TitleArt.Length + SubtitleArt.Length + 4)) / 2);
        
        for (int i = 0; i < startY; i++)
            Buffer.Append('\n');
        
        for (int i = 0; i < TitleArt.Length; i++)
        {
            Buffer.Append(new string(' ', layout.TitlePadding));
            string color = MineralGradient.GetHex(i, totalTitleLines, compressed: false);
            AppendWithColor(TitleArt[i], color, bold: true);
            Buffer.Append('\n');
        }
        
        Buffer.Append('\n');
        
        for (int i = 0; i < SubtitleArt.Length; i++)
        {
            Buffer.Append(new string(' ', layout.SubtitlePadding));
            string color = MineralGradient.GetHex(TitleArt.Length + 1 + i, totalTitleLines, compressed: false);
            AppendWithColor(SubtitleArt[i], color, bold: true);
            Buffer.Append('\n');
        }
        
        Console.Write(Buffer.ToString());
        Console.Out.Flush();
    }

    // ────────────────────────────────────────────────────────────── Credits & Options Rendering ──────────────────────────────────────────────

    private static void RenderCreditsScreen()
    {
        Buffer.Clear();
        
        int windowWidth = ConsoleHelper.SafeWindowWidth;
        int totalLines = _creditsGradients!.Length;
        int currentLine = 0;
        
        CenterVertically(totalLines);
        
        // Title art - COLD INDIGO (structure)
        int titlePadding = Math.Max(0, (windowWidth - CreditsArt[0].Length) / 2);
        foreach (var line in CreditsArt)
        {
            Buffer.Append(new string(' ', titlePadding));
            AppendWithColor(line, _creditsGradients[currentLine++], bold: true);
            Buffer.Append('\n');
        }
        
        Buffer.Append("\n\n");
        currentLine += 2;
        
        // Frame - COLD INDIGO (structure)
        int frameWidth = 50;
        int framePadding = Math.Max(0, (windowWidth - frameWidth) / 2);
        
        Buffer.Append(new string(' ', framePadding));
        AppendBorder(frameWidth, true, _creditsGradients[currentLine++]);
        Buffer.Append('\n');
        Buffer.Append('\n');
        currentLine += 1;
        
        // Content (using Spectre.Console for table) - WARM ORANGE text
        Console.Write(Buffer.ToString());
        Console.Out.Flush();
        Buffer.Clear();

        var table = new Table()
            .Border(TableBorder.None)
            .HideHeaders()
            .AddColumn(new TableColumn("").Centered());

        // Use WARM ORANGE for all text content
        table.AddRow($"[bold {Theme.EmberGlow}]{Loc.Get("credits.game_design")}[/]");
        table.AddRow($"[{Theme.EmberText}]{Loc.Get("credits.author")}[/]");
        table.AddEmptyRow();
        table.AddRow($"[bold {Theme.EmberGlow}]{Loc.Get("credits.story_writing")}[/]");
        table.AddRow($"[{Theme.EmberText}]{Loc.Get("credits.author")}[/]");
        table.AddEmptyRow();
        table.AddRow($"[bold {Theme.EmberGlow}]{Loc.Get("credits.special_thanks")}[/]");
        table.AddRow($"[{Theme.EmberText}]{Loc.Get("credits.spectre_team")}[/]");
        table.AddRow($"[{Theme.EmberText}]{Loc.Get("credits.dotnet_community")}[/]");
        table.AddEmptyRow();
        table.AddRow($"[dim {Theme.EmberMuted}]{Loc.Get("credits.built_with")}[/]");

        AnsiConsole.Write(Align.Center(table));
        Console.WriteLine("\n");
        
        currentLine += 9; // Skip lines used by table
        
        Buffer.Append(new string(' ', framePadding));
        string bottomBorderColor = _creditsGradients[currentLine++];
        AppendBorder(frameWidth, false, bottomBorderColor);
        Buffer.Append("\n\n\n");
        
        // Footer - SAME color as bottom border for consistency/readability
        string footer = Loc.Get("credits.press_any_key");
        Buffer.Append(new string(' ', Math.Max(0, (windowWidth - footer.Length) / 2)));
        AppendWithColor(footer, bottomBorderColor);
        Buffer.Append('\n');
        
        Console.Write(Buffer.ToString());
        Console.Out.Flush();
    }

    private static void RenderOptionsScreen()
    {
        Buffer.Clear();
        
        int windowWidth = ConsoleHelper.SafeWindowWidth;
        int totalLines = _optionsGradients!.Length;
        int currentLine = 0;
        
        CenterVertically(totalLines);
        
        // Title art - COLD INDIGO (structure)
        int titlePadding = Math.Max(0, (windowWidth - OptionsArt[0].Length) / 2);
        foreach (var line in OptionsArt)
        {
            Buffer.Append(new string(' ', titlePadding));
            AppendWithColor(line, _optionsGradients[currentLine++], bold: true);
            Buffer.Append('\n');
        }
        
        Buffer.Append("\n\n");
        currentLine += 2;
        
        // Frame - COLD INDIGO (structure)
        int frameWidth = 35;
        int framePadding = Math.Max(0, (windowWidth - frameWidth) / 2);
        
        Buffer.Append(new string(' ', framePadding));
        AppendBorder(frameWidth, true, _optionsGradients[currentLine++]);
        Buffer.Append('\n');
        
        Console.Write(Buffer.ToString());
        Console.Out.Flush();
        Buffer.Clear();

        // Content table - WARM ORANGE text
        var table = new Table()
            .Border(TableBorder.None)
            .HideHeaders()
            .AddColumn(new TableColumn("").LeftAligned())
            .AddColumn(new TableColumn("").RightAligned());

        currentLine++;
        table.AddRow($"[{Theme.EmberText}]Music Volume[/]", $"[{Theme.AetheriteActive}]|||||.....[/]");
        table.AddRow($"[{Theme.EmberText}]Sound Effects[/]", $"[{Theme.AetheriteActive}]|||||||...[/]");
        table.AddRow($"[{Theme.EmberText}]Text Speed[/]", $"[{Theme.EmberText}]Normal[/]");
        table.AddRow($"[{Theme.EmberText}]Animations[/]", $"[{Theme.EmberText}]On[/]");

        AnsiConsole.Write(Align.Center(table));
        Console.WriteLine("\n");
        
        currentLine += 4;

        Buffer.Append(new string(' ', framePadding));
        string bottomBorderColor = _optionsGradients[currentLine++];
        AppendBorder(frameWidth, false, bottomBorderColor);
        Buffer.Append("\n\n\n");
        
        // Footer - keep WIP muted; make return prompt match bottom border brightness
        string workInProgress = "Work in Progress";
        Buffer.Append(new string(' ', Math.Max(0, (windowWidth - workInProgress.Length) / 2)));
        string wipColor = HexToRgb(Theme.EmberMuted);
        Buffer.Append($"\x1b[38;2;{wipColor}m\x1b[2m{workInProgress}{RESET}\n");
        
        string footer = "Press Enter or Escape to return";
        Buffer.Append(new string(' ', Math.Max(0, (windowWidth - footer.Length) / 2)));
        AppendWithColor(footer, bottomBorderColor);
        Buffer.Append('\n');
        
        Console.Write(Buffer.ToString());
        Console.Out.Flush();
    }

    // ────────────────────────────────────────────────────────────── Helper Methods ────────────────────────────────────────────────────────────

    private static void CenterVertically(int contentHeight)
    {
        int startY = Math.Max(0, (ConsoleHelper.SafeWindowHeight - contentHeight) / 2);
        for (int i = 0; i < startY; i++)
            Buffer.Append('\n');
    }

    private static void AppendWithColor(string text, string hexColor, bool bold = false, bool dim = false)
    {
        string style = bold ? "bold " : "";
        style += dim ? "dim " : "";
        Buffer.Append($"\x1b[38;2;{HexToRgb(hexColor)}m");
        if (bold) Buffer.Append("\x1b[1m");
        if (dim) Buffer.Append("\x1b[2m");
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
