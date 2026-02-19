using C__Programming_Project.GameSystems.Managers;
using C__Programming_Project.GameSystems.Narrative.Engine;
using System.Text;

namespace C__Programming_Project;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                               GAME ACTIONS ENUM                                                                                            ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

[Flags]
public enum GameActions
{
    None = 0,
    S = 1 << 0,
    Q = 1 << 1,
    T = 1 << 2,
    N = 1 << 3,
    F5 = 1 << 4,
    F6 = 1 << 5,
    F9 = 1 << 6,
    All = S | Q | T | N | F5 | F6 | F9
}

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                                 INPUT HANDLER                                                                                              ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

internal static class InputHandler
{
    private static int _selectedChoiceIndex = 0;
    private static string _lastSceneId = "";

    private static DateTime _lastTypewriterRefresh = DateTime.Now;
    private static (int W, int H) _lastSize;

    public static int SelectedChoiceIndex => _selectedChoiceIndex;

    public static void ChooseNextAction(GameActions actions = GameActions.All)
    {
        InitializeState(actions);

        while (true)
        {
            ResetSelectionOnSceneChange();

            if (StoryEngine.IsDualStreamActive)
            {
                var dualContext = StoryEngine.GetDualStreamContext();
                _ = DualStreamInputHandler.RunDualStream(dualContext);
                StoryEngine.ResumeDualStreamScene();
                UIManager.FullRedraw(actions);
                continue;
            }

            if (ConsoleHelper.IsKeyAvailable())
            {
                if (ProcessInput(actions)) return;
            }

            if (ShouldRefresh())
            {
                UIManager.FullRedraw(actions);
                UpdateRefreshTimers();
            }

            Thread.Sleep(GameConfiguration.INPUT_POLL_INTERVAL_MS);
        }
    }

    private static void InitializeState(GameActions actions)
    {
        UIManager.FullRedraw(actions);
        _lastSize = (ConsoleHelper.SafeWindowWidth, ConsoleHelper.SafeWindowHeight);
        UpdateRefreshTimers();
    }

    private static void ResetSelectionOnSceneChange()
    {
        string currentId = Narrative.CurrentScene?.Id ?? "";
        if (_lastSceneId != currentId)
        {
            _selectedChoiceIndex = 0;
            _lastSceneId = currentId;
        }
    }

    private static bool ShouldRefresh()
    {
        var currentSize = (ConsoleHelper.SafeWindowWidth, ConsoleHelper.SafeWindowHeight);
        if (_lastSize != currentSize)
        {
            _lastSize = currentSize;
            _lastTypewriterRefresh = DateTime.Now;
            return true;
        }

        if (Narrative.IsTypewriting &&
            (DateTime.Now - _lastTypewriterRefresh).TotalMilliseconds >= GameConfiguration.TYPEWRITER_REFRESH_INTERVAL_MS)
            return true;

        return false;
    }

    private static void UpdateRefreshTimers() => _lastTypewriterRefresh = DateTime.Now;

    private static bool ProcessInput(GameActions allowed)
    {
        var keyInfo = ConsoleHelper.SafeReadKey(true);
        if (keyInfo == null) return false;
        var key = keyInfo.Value;

        // Notebook editing mode
        if (NotebookManager.IsEditing || (key.Key == ConsoleKey.N && (key.Modifiers & ConsoleModifiers.Control) != 0))
            return HandleNotebookInput(key, allowed);

        if (HandleNarrativeScroll(key, allowed))
            return false;

        var choices = Narrative.GetCurrentChoices();
        if (choices != null && choices.Count > 0 && !Narrative.IsTypewriting)
        {
            if (HandleChoiceNavigation(key, choices, allowed)) return false;
            if (HandleSelection(key, choices)) return true;
        }

        return HandleGlobalHotkeys(key, allowed);
    }

    private static bool HandleNarrativeScroll(ConsoleKeyInfo key, GameActions allowed)
    {
        bool scrolled = false;

        switch (key.Key)
        {
            case ConsoleKey.PageUp:
                scrolled = UIManager.ScrollNarrativeUp(5);
                break;
            case ConsoleKey.PageDown:
                scrolled = UIManager.ScrollNarrativeDown(5);
                break;
            case ConsoleKey.Home:
                while (UIManager.ScrollNarrativeUp(10)) { }
                scrolled = true;
                break;
            case ConsoleKey.End:
                while (UIManager.ScrollNarrativeDown(10)) { }
                scrolled = true;
                break;
            case ConsoleKey.UpArrow when !HasActiveChoices():
                scrolled = UIManager.ScrollNarrativeUp(1);
                break;
            case ConsoleKey.DownArrow when !HasActiveChoices():
                scrolled = UIManager.ScrollNarrativeDown(1);
                break;
        }

        if (scrolled)
        {
            UIManager.FullRedraw(allowed);
            return true;
        }
        return false;
    }

    private static bool HasActiveChoices()
    {
        var choices = Narrative.GetCurrentChoices();
        return choices != null && choices.Count > 1 && !Narrative.IsTypewriting;
    }

    private static bool HandleChoiceNavigation(ConsoleKeyInfo key, IReadOnlyList<ChoiceOption> choices, GameActions allowed)
    {
        int count = choices.Count;
        int oldIndex = _selectedChoiceIndex;

        switch (key.Key)
        {
            case ConsoleKey.UpArrow:
            case ConsoleKey.W:
                _selectedChoiceIndex = (_selectedChoiceIndex - 1 + count) % count;
                break;
            case ConsoleKey.DownArrow:
            case ConsoleKey.S when count > 1:
                _selectedChoiceIndex = (_selectedChoiceIndex + 1) % count;
                break;
            default:
                return false;
        }

        if (_selectedChoiceIndex != oldIndex)
            UIManager.FullRedraw(allowed);
        return true;
    }

    private static bool HandleNotebookInput(ConsoleKeyInfo key, GameActions allowed)
    {
        if ((key.Modifiers & ConsoleModifiers.Control) != 0 && key.Key == ConsoleKey.N)
        {
            if (allowed.HasFlag(GameActions.N))
            {
                NotebookManager.ToggleEditing();
                UIManager.FullRedraw(allowed);
            }
            return false;
        }

        if ((key.Modifiers & ConsoleModifiers.Control) != 0)
        {
            int chapter = key.Key switch
            {
                ConsoleKey.D1 => 1,
                ConsoleKey.D2 => 2,
                ConsoleKey.D3 => 3,
                _ => 0
            };

            if (chapter != 0 && allowed.HasFlag(GameActions.N))
            {
                NotebookManager.SelectChapterFromHotkey(Narrative.StoryProgress, chapter);
                UIManager.FullRedraw(allowed);
                return false;
            }
        }

        if (NotebookManager.IsEditing && NotebookManager.HandleNoteInput(key))
            UIManager.FullRedraw(allowed);
        return false;
    }

    private static bool HandleSelection(ConsoleKeyInfo key, IReadOnlyList<ChoiceOption> choices)
    {
        int index = -1;

        switch (key.Key)
        {
            case ConsoleKey.Enter:
            case ConsoleKey.Spacebar:
            case ConsoleKey.S when choices.Count == 1:
                index = _selectedChoiceIndex;
                break;
            case ConsoleKey.D1: index = 0; break;
            case ConsoleKey.D2: index = 1; break;
            case ConsoleKey.D3: index = 2; break;
            case ConsoleKey.D4: index = 3; break;
        }

        if (index >= 0 && index < choices.Count)
        {
            _selectedChoiceIndex = index;
            return ExecuteChoice(choices[index]);
        }
        return false;
    }

    private static bool ExecuteChoice(ChoiceOption choice)
    {
        if (choice.NextSceneId == "return_to_menu") return true;

        if (!string.IsNullOrEmpty(choice.RequiresFlag) && !StoryFlags.Has(choice.RequiresFlag))
            return false;

        Narrative.SelectChoice(_selectedChoiceIndex);
        _selectedChoiceIndex = 0;
        return false;
    }

    private static bool HandleGlobalHotkeys(ConsoleKeyInfo key, GameActions allowed)
    {
        return key.Key switch
        {
            ConsoleKey.Q when allowed.HasFlag(GameActions.Q) => Toggle(QuestManager.ToggleVisibility, allowed),
            ConsoleKey.T when allowed.HasFlag(GameActions.T) => Toggle(TeamManager.ToggleVisibility, allowed),
            ConsoleKey.N when allowed.HasFlag(GameActions.N) => Toggle(NotebookManager.ToggleVisibility, allowed),
            ConsoleKey.F5 when allowed.HasFlag(GameActions.F5) => QuickSave(allowed),
            ConsoleKey.F6 when allowed.HasFlag(GameActions.F6) => Menu(SaveManager.ShowSaveMenu, allowed),
            ConsoleKey.F9 when allowed.HasFlag(GameActions.F9) => Menu(SaveManager.ShowLoadMenu, allowed),
            ConsoleKey.Escape => ConfirmReturnToMenu(allowed),
            ConsoleKey.Spacebar when Narrative.IsTypewriting && Settings.SkipTypewriterEnabled => SkipTypewriter(allowed),
#if DEBUG
            ConsoleKey.F12 => DebugSceneJump(allowed),
#endif
            _ => false
        };
    }

    /// <summary>ESC menu with Save & Exit / Exit / Cancel options.</summary>
    private static bool ConfirmReturnToMenu(GameActions allowed)
    {
        UIState.PauseTimer();
        ConsoleHelper.SetCursorVisible(true);

        bool shouldExit = false;

        AlternateBuffer.RunInMainBufferRaw(() =>
        {
            try
            {
                Console.Write("\x1b[?25l\x1b[2J\x1b[H");
                Console.Out.Flush();

                int windowWidth = ConsoleHelper.SafeWindowWidth;
                int windowHeight = ConsoleHelper.SafeWindowHeight;

                string[] titleArt =
                [
                    @"██████╗ ███████╗████████╗██╗   ██╗██████╗ ███╗   ██╗",
                    @"██╔══██╗██╔════╝╚══██╔══╝██║   ██║██╔══██╗████╗  ██║",
                    @"██████╔╝█████╗     ██║   ██║   ██║██████╔╝██╔██╗ ██║",
                    @"██╔══██╗██╔══╝     ██║   ██║   ██║██╔══██╗██║╚██╗██║",
                    @"██║  ██║███████╗   ██║   ╚██████╔╝██║  ██║██║ ╚████║",
                    @"╚═╝  ╚═╝╚══════╝   ╚═╝    ╚═════╝ ╚═╝  ╚╝╚═╝  ╚═══╝"
                ];

                string[] options = ["Save & Exit", "Exit without saving", "Cancel (return to game)"];
                string[] cursorFrames = [">  ", ">> ", ">>>", ">> "];

                int longestOption = options.Max(o => o.Length);
                int frameWidth = longestOption + 8;

                int titleHeight = titleArt.Length;
                int totalHeight = titleHeight + 2 + 1 + 1 + options.Length + 1 + 1 + 2 + 1;
                int startY = Math.Max(0, (windowHeight - totalHeight) / 2);

                var gradients = new string[totalHeight];
                for (int i = 0; i < totalHeight; i++)
                    gradients[i] = TitleScreen.GetVerticalGradientColor(i, totalHeight);

                var buffer = new StringBuilder(8192);
                int currentLine = 0;

                for (int i = 0; i < startY; i++)
                    buffer.Append('\n');

                int titlePadding = Math.Max(0, (windowWidth - titleArt[0].Length) / 2);
                foreach (var line in titleArt)
                {
                    buffer.Append(new string(' ', titlePadding));
                    buffer.Append($"\x1b[38;2;{HexToRgb(gradients[currentLine])}m\x1b[1m{line}\x1b[0m\n");
                    currentLine++;
                }

                buffer.Append("\n\n");
                currentLine += 2;

                int framePadding = Math.Max(0, (windowWidth - frameWidth) / 2);
                buffer.Append(new string(' ', framePadding));
                buffer.Append($"\x1b[38;2;{HexToRgb(gradients[currentLine])}m╔{new string('═', frameWidth - 2)}╗\x1b[0m\n");
                currentLine++;

                buffer.Append('\n');
                currentLine++;

                Console.Write(buffer.ToString());
                Console.Out.Flush();

                int selectedIndex = 0;
                int cursorFrame = 0;
                var lastCursorUpdate = DateTime.Now;

                int[] optionYPositions = new int[options.Length];
                int[] textXPositions = new int[options.Length];
                int[] cursorXPositions = new int[options.Length];

                for (int i = 0; i < options.Length; i++)
                {
                    optionYPositions[i] = startY + titleHeight + 2 + 1 + 1 + i;
                    textXPositions[i] = Math.Max(0, (windowWidth - options[i].Length) / 2);
                    cursorXPositions[i] = Math.Max(0, textXPositions[i] - 4);
                }

                int bottomBorderY = startY + titleHeight + 2 + 1 + 1 + options.Length + 1;
                int footerY = bottomBorderY + 2;

                void UpdateCursor(int index, string cursor, string rgb)
                {
                    Console.SetCursorPosition(cursorXPositions[index], optionYPositions[index]);
                    Console.Write($"\x1b[38;2;{rgb}m\x1b[1m{cursor}\x1b[0m");
                }

                void RenderOptionLine(int index, bool isSelected)
                {
                    Console.SetCursorPosition(0, optionYPositions[index]);
                    Console.Write(new string(' ', windowWidth));

                    if (isSelected)
                    {
                        string rgb = HexToRgb(Theme.EmberText);
                        Console.SetCursorPosition(cursorXPositions[index], optionYPositions[index]);
                        Console.Write($"\x1b[38;2;{rgb}m\x1b[1m{cursorFrames[0]}\x1b[0m");
                        Console.SetCursorPosition(textXPositions[index], optionYPositions[index]);
                        Console.Write($"\x1b[38;2;{rgb}m\x1b[1m{options[index]}\x1b[0m");
                    }
                    else
                    {
                        string rgb = HexToRgb(Theme.EmberMuted);
                        Console.SetCursorPosition(textXPositions[index], optionYPositions[index]);
                        Console.Write($"\x1b[38;2;{rgb}m\x1b[2m{options[index]}\x1b[0m");
                    }
                }

                for (int i = 0; i < options.Length; i++)
                    RenderOptionLine(i, i == selectedIndex);

                currentLine += options.Length + 1;

                Console.SetCursorPosition(0, bottomBorderY);
                buffer.Clear();
                buffer.Append(new string(' ', framePadding));
                buffer.Append($"\x1b[38;2;{HexToRgb(gradients[currentLine])}m╚{new string('═', frameWidth - 2)}╝\x1b[0m\n");
                Console.Write(buffer.ToString());
                Console.Out.Flush();

                currentLine++;

                string footer = "Press any key to continue...";
                int footerPadding = Math.Max(0, (windowWidth - footer.Length) / 2);
                Console.SetCursorPosition(footerPadding, footerY);
                Console.Write($"\x1b[38;2;{HexToRgb(Theme.VergiumPale)}m\x1b[2m{footer}\x1b[0m");
                Console.Out.Flush();

                while (true)
                {
                    if ((DateTime.Now - lastCursorUpdate).TotalMilliseconds >= GameConfiguration.CURSOR_ANIMATION_DELAY_MS)
                    {
                        cursorFrame = (cursorFrame + 1) % 4;
                        lastCursorUpdate = DateTime.Now;

                        string rgb = HexToRgb(Theme.EmberText);
                        UpdateCursor(selectedIndex, cursorFrames[cursorFrame], rgb);
                        Console.Out.Flush();
                    }

                    if (ConsoleHelper.IsKeyAvailable())
                    {
                        var key = ConsoleHelper.SafeReadKey(true);
                        if (!key.HasValue) { Thread.Sleep(16); continue; }

                        int previousIndex = selectedIndex;

                        switch (key.Value.Key)
                        {
                            case ConsoleKey.UpArrow:
                            case ConsoleKey.W:
                                selectedIndex = (selectedIndex - 1 + options.Length) % options.Length;
                                break;
                            case ConsoleKey.DownArrow:
                            case ConsoleKey.S:
                                selectedIndex = (selectedIndex + 1) % options.Length;
                                break;
                            case ConsoleKey.Enter:
                            case ConsoleKey.Spacebar:
                                shouldExit = selectedIndex switch
                                {
                                    0 => HandleSaveAndExit(),
                                    1 => true,
                                    _ => false
                                };
                                return;
                            case ConsoleKey.Escape:
                                shouldExit = false;
                                return;
                        }

                        if (previousIndex != selectedIndex)
                        {
                            cursorFrame = 0;
                            lastCursorUpdate = DateTime.Now;
                            RenderOptionLine(previousIndex, false);
                            RenderOptionLine(selectedIndex, true);
                            Console.Out.Flush();
                        }
                    }

                    Thread.Sleep(16);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error in menu: {ex.Message}");
                shouldExit = false;
            }
            finally
            {
                Console.Write("\x1b[?25h");
                ConsoleHelper.SetCursorVisible(true);
            }
        });

        ConsoleHelper.SetCursorVisible(false);
        UIState.ResumeTimer();

        if (!shouldExit)
        {
            ScreenLayout.DrawLayout();
            UIManager.FullRedraw(allowed);
        }

        return shouldExit;
    }

    private static bool HandleSaveAndExit()
    {
        try
        {
            Console.Clear();

            int windowWidth = ConsoleHelper.SafeWindowWidth;
            int windowHeight = ConsoleHelper.SafeWindowHeight;

            string title = "═══ SAVING GAME ═══";
            int startY = Math.Max(0, (windowHeight - 8) / 2);

            var buffer = new StringBuilder(2048);
            for (int i = 0; i < startY; i++)
                buffer.Append('\n');

            buffer.Append(new string(' ', Math.Max(0, (windowWidth - title.Length) / 2)));
            buffer.Append($"\x1b[38;2;{HexToRgb(Theme.EmberGlow)}m\x1b[1m{title}\x1b[0m\n\n");

            Console.Write(buffer.ToString());
            Console.Out.Flush();

            bool success = SaveManager.Save(1, "Auto-save (ESC)");

            buffer.Clear();

            if (success)
            {
                string msg = "✓ Game saved successfully!";
                buffer.Append(new string(' ', Math.Max(0, (windowWidth - msg.Length) / 2)));
                buffer.Append($"\x1b[38;2;{HexToRgb(Theme.VeylithActive)}m{msg}\x1b[0m\n\n");
            }
            else
            {
                string msg = "✗ Save failed.";
                buffer.Append(new string(' ', Math.Max(0, (windowWidth - msg.Length) / 2)));
                buffer.Append($"\x1b[38;2;{HexToRgb(Theme.RiviniteActive)}m{msg}\x1b[0m\n\n");
            }

            string footer = "Press any key to return to game...";
            buffer.Append(new string(' ', Math.Max(0, (windowWidth - footer.Length) / 2)));
            buffer.Append($"\x1b[38;2;{HexToRgb(Theme.VergiumPale)}m{footer}\x1b[0m\n");

            Console.Write(buffer.ToString());
            Console.Out.Flush();

            if (success) { Thread.Sleep(800); return true; }
            else { Console.ReadKey(true); return false; }
        }
        catch
        {
            int windowWidth = ConsoleHelper.SafeWindowWidth;
            string errorMsg = "✗ Save error. Press any key to return to game.";
            Console.SetCursorPosition(Math.Max(0, (windowWidth - errorMsg.Length) / 2), ConsoleHelper.SafeWindowHeight / 2);
            Console.Write($"\x1b[38;2;{HexToRgb(Theme.RiviniteActive)}m{errorMsg}\x1b[0m");
            Console.ReadKey(true);
            return false;
        }
    }

    private static bool QuickSave(GameActions allowed)
    {
        _ = SaveManager.QuickSave();
        UIManager.FullRedraw(allowed);
        return false;
    }

    private static bool SkipTypewriter(GameActions allowed)
    {
        Narrative.SkipTypewriter();
        UIManager.FullRedraw(allowed);
        return false;
    }

    private static bool Toggle(Action toggle, GameActions allowed)
    {
        toggle();
        UIManager.FullRedraw(allowed);
        return false;
    }

    private static bool Menu(Action menu, GameActions allowed)
    {
        ConsoleHelper.SetCursorVisible(true);
        menu();
        ConsoleHelper.SetCursorVisible(false);

        ScreenLayout.DrawLayout();
        UIManager.FullRedraw(allowed);
        return false;
    }

    private static string HexToRgb(string hex)
    {
        hex = hex.TrimStart('#');
        int r = Convert.ToInt32(hex[..2], 16);
        int g = Convert.ToInt32(hex[2..4], 16);
        int b = Convert.ToInt32(hex[4..6], 16);
        return $"{r};{g};{b}";
    }

#if DEBUG
    private static bool DebugSceneJump(GameActions allowed) => false;
#endif
}