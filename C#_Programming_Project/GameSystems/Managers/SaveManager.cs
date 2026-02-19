using C__Programming_Project.GameSystems.Entities;
using Spectre.Console;
using System.Text;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace C__Programming_Project.GameSystems.Managers;

// ╔═════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                              SAVE MANAGER                                                                                                                   ║
// ╚═════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

internal static class SaveManager
{
    private static readonly ISerializer Serializer = new SerializerBuilder().WithNamingConvention(CamelCaseNamingConvention.Instance).Build();
    private static readonly IDeserializer Deserializer = new DeserializerBuilder().WithNamingConvention(CamelCaseNamingConvention.Instance).IgnoreUnmatchedProperties().Build();
    private static readonly StringBuilder Buffer = new(16384);

    // ─────────────────────────────────── Quick Save (F5) ───────────────────────────────────────────

    public static bool QuickSave() => Save(slot: 0, playerName: "Quick Save");
    public static bool QuickLoad() => Load(slot: 0);

    // ─────────────────────────────────── Save menu ───────────────────────────────────────────

    public static void ShowSaveMenu()
    {
        AlternateBuffer.RunInMainBufferRaw(() =>
        {
            // CRITICAL: Pause timer during save menu to prevent interference
            bool timerWasRunning = UIState.IsTimerRunning;
            if (timerWasRunning)
                UIState.PauseTimer();

            ConsoleHelper.SafeClear(); // Safe clear instead of manual ANSI
            Console.Write(AnsiCodes.HideCursor);
            Console.Out.Flush();

            try
            {
                // Render once
                RenderSaveScreen();

                // Wait for slot selection
                int? selectedSlot = null;
                while (selectedSlot == null)
                {
                    if (ConsoleHelper.IsKeyAvailable())
                    {
                        var keyInfo = ConsoleHelper.SafeReadKey(true);
                        if (keyInfo == null) { Thread.Sleep(16); continue; }

                        var key = keyInfo.Value.Key;

                        if (key == ConsoleKey.Escape || key == ConsoleKey.D0 || key == ConsoleKey.NumPad0)
                            return;

                        int slot = KeyToSlot(key);
                        if (slot >= 1 && slot <= GameConfiguration.MAX_SAVE_SLOT)
                            selectedSlot = slot;
                    }
                    Thread.Sleep(16);
                }

                // Phase 2: Enter name
                ConsoleHelper.SafeClear();
                RenderSaveNamePrompt(selectedSlot.Value);

                Console.Write(AnsiCodes.ShowCursor);
                ConsoleHelper.SetCursorVisible(true);

                string name = ReadSaveName();

                Console.Write(AnsiCodes.HideCursor);
                ConsoleHelper.SetCursorVisible(false);

                if (string.IsNullOrWhiteSpace(name))
                    name = "Quick Save";

                string sanitizedName = SanitizeInput(name, GameConfiguration.MAX_PLAYER_NAME_LENGTH);

                // Phase 3: Save and show result
                ConsoleHelper.SafeClear();
                bool success = Save(selectedSlot.Value, sanitizedName);
                RenderSaveResult(selectedSlot.Value, sanitizedName, success);

                ConsoleHelper.SafeReadKey(true);
            }
            finally
            {
                Console.Write(AnsiCodes.ShowCursor);
                ConsoleHelper.SetCursorVisible(true);

                // Resume timer if it was running
                if (timerWasRunning)
                    UIState.ResumeTimer();
            }
        });
    }

    private static void RenderSaveScreen()
    {
        Buffer.Clear();
        int windowWidth = ConsoleHelper.SafeWindowWidth;
        int windowHeight = ConsoleHelper.SafeWindowHeight;

        int totalLines = TitleScreen.SaveGameArt.Length + 2 + 1 + 9 + 1 + 2 + 1;
        int currentLine = 0;
        int startY = Math.Max(0, (windowHeight - totalLines) / 2);

        // Vertical centering
        for (int i = 0; i < startY; i++) Buffer.Append('\n');

        int titleWidth = TitleScreen.SaveGameArt[0].Length;
        int titlePadding = Math.Max(0, (windowWidth - titleWidth) / 2);

        // Title art
        for (int i = 0; i < TitleScreen.SaveGameArt.Length; i++)
        {
            currentLine++;
            Buffer.Append(new string(' ', titlePadding));
            // Manually replicate AnsiConsole.Markup but for buffer
            string hex = TitleScreen.GetVerticalGradientColor(currentLine - 1, totalLines);
            Buffer.Append(AnsiCodes.SetFgColor(HexToRgb(hex)));
            Buffer.Append(AnsiCodes.Bold);
            Buffer.Append(TitleScreen.SaveGameArt[i]); // Art is already simple string
            Buffer.Append(AnsiCodes.Reset);
            Buffer.Append('\n');
        }

        Buffer.Append("\n\n");
        currentLine += 2;

        int frameWidth = 55;
        int framePadding = Math.Max(0, (windowWidth - frameWidth) / 2);

        // Top border
        Buffer.Append(new string(' ', framePadding));
        AppendBorder(frameWidth, true, TitleScreen.GetVerticalGradientColor(currentLine++, totalLines));
        Buffer.Append('\n');

        // Slots
        PrintSlotsWithThemeToBuffer();
        currentLine += 9;

        // Bottom border
        Buffer.Append(new string(' ', framePadding));
        string bottomColor = TitleScreen.GetVerticalGradientColor(currentLine++, totalLines);
        AppendBorder(frameWidth, false, bottomColor);
        Buffer.Append("\n\n");

        // Instructions
        string instructions = Loc.Get("save.instructions");
        int instrPadding = Math.Max(0, (windowWidth - instructions.Length) / 2);
        Buffer.Append(new string(' ', instrPadding));
        string instrColor = TitleScreen.GetVerticalGradientColor(currentLine, totalLines);
        Buffer.Append(AnsiCodes.SetFgColor(HexToRgb(instrColor)));
        Buffer.Append(instructions);
        Buffer.Append(AnsiCodes.Reset);

        // Flush buffer
        Console.Write(Buffer.ToString());
        Console.Out.Flush();
    }

    // Helper to print slots to buffer instead of console
    private static void PrintSlotsWithThemeToBuffer()
    {
        for (int i = 1; i <= 9; i++)
        {
            var (name, progress, date, playtime, isEmpty) = GetSlotInfo(i);

            // Align center logic roughly
            // Assuming known frame width or general center alignment
            // For buffer simplicity, we'll center relative to window
            int windowWidth = ConsoleHelper.SafeWindowWidth;
            string lineContent;

            if (isEmpty)
                lineContent = $"{i}     {Loc.Get("save.slot_empty")}";
            else
                lineContent = $"{i}     {name} │ Ch.{progress} │ {playtime} │ {date}";

            int padding = Math.Max(0, (windowWidth - lineContent.Length) / 2);
            Buffer.Append(new string(' ', padding));

            if (isEmpty)
            {
                AppendWithColor($"{i}", Theme.EmberMuted);
                Buffer.Append("     ");
                AppendWithColor(Loc.Get("save.slot_empty"), Theme.VergiumPale, dim: true);
            }
            else
            {
                AppendWithColor($"{i}", Theme.EmberGlow);
                Buffer.Append("     ");
                AppendWithColor(name, Theme.EmberText);
                Buffer.Append(' ');
                AppendWithColor($"│ Ch.{progress} │ {playtime} │ {date}", Theme.EmberMuted, dim: true);
            }
            Buffer.Append('\n');
        }
    }

    private static void RenderSaveNamePrompt(int slot)
    {
        Buffer.Clear();
        int windowWidth = ConsoleHelper.SafeWindowWidth;
        int windowHeight = ConsoleHelper.SafeWindowHeight;
        int startY = Math.Max(0, (windowHeight - 8) / 2);

        for (int i = 0; i < startY; i++) Buffer.Append('\n');

        // Title
        string title = Loc.Get("save.save_to_slot").Replace("{0}", slot.ToString());
        int titlePad = Math.Max(0, (windowWidth - title.Length) / 2);
        Buffer.Append(new string(' ', titlePad));
        AppendWithColor(title, Theme.EmberGlow, bold: true);
        Buffer.Append("\n\n\n");

        // Prompt
        string prompt = Loc.Get("save.enter_name");
        int promptPad = Math.Max(0, (windowWidth - prompt.Length) / 2);
        Buffer.Append(new string(' ', promptPad));
        AppendWithColor(prompt, Theme.EmberText);
        Buffer.Append('\n');

        // Input indicator
        int inputPad = Math.Max(0, (windowWidth - 40) / 2);
        Buffer.Append(new string(' ', inputPad));
        AppendWithColor("> ", Theme.EmberText);

        // Final flush
        Console.Write(Buffer.ToString());
        Console.Out.Flush();
    }

    private static void RenderSaveResult(int slot, string name, bool success)
    {
        Buffer.Clear();
        int windowWidth = ConsoleHelper.SafeWindowWidth;
        int windowHeight = ConsoleHelper.SafeWindowHeight;
        int startY = Math.Max(0, (windowHeight - 6) / 2);

        for (int i = 0; i < startY; i++) Buffer.Append('\n');

        if (success)
        {
            string msg1 = Loc.Get("save.game_saved");
            Buffer.Append(new string(' ', Math.Max(0, (windowWidth - msg1.Length) / 2)));
            AppendWithColor(msg1, Theme.AetheriteActive, bold: true);
            Buffer.Append('\n');

            string msg2 = Loc.Get("save.slot_info").Replace("{0}", slot.ToString()).Replace("{1}", name);
            Buffer.Append(new string(' ', Math.Max(0, (windowWidth - msg2.Length) / 2)));
            AppendWithColor(msg2, Theme.EmberText);
            Buffer.Append('\n');
        }
        else
        {
            string msg1 = Loc.Get("save.save_failed");
            Buffer.Append(new string(' ', Math.Max(0, (windowWidth - msg1.Length) / 2)));
            // Red is not in Theme usually but commonly used for errors, using explicit red code or Theme error color if exists
            // Using standard red here as previously
            Buffer.Append(AnsiCodes.SetFgColor(255, 50, 50));
            Buffer.Append(AnsiCodes.Bold);
            Buffer.Append(msg1);
            Buffer.Append(AnsiCodes.Reset);
            Buffer.Append('\n');
        }

        Buffer.Append("\n\n");

        string footer = Loc.Get("save.press_continue");
        Buffer.Append(new string(' ', Math.Max(0, (windowWidth - footer.Length) / 2)));
        AppendWithColor(footer, Theme.VergiumPale, dim: true);
        Buffer.Append('\n');

        Console.Write(Buffer.ToString());
        Console.Out.Flush();
    }

    // ─────────────────────────────────── Load Menu ───────────────────────────────────────────

    public static void ShowLoadMenu()
    {
        int? slot = ShowLoadMenuAndGetSlot();
        if (slot.HasValue && slot.Value > 0) Load(slot.Value);
    }

    public static int? ShowLoadMenuAndGetSlot()
    {
        int? result = null;

        AlternateBuffer.RunInMainBufferRaw(() =>
        {
            // CRITICAL: Pause timer during load menu to prevent interference
            bool timerWasRunning = UIState.IsTimerRunning;
            if (timerWasRunning)
                UIState.PauseTimer();

            ConsoleHelper.SafeClear();
            Console.Write(AnsiCodes.HideCursor);
            Console.Out.Flush();

            try
            {
                bool deleteMode = false;
                bool needsRedraw = true;
                string statusMessage = "";

                while (true)
                {
                    if (needsRedraw)
                    {
                        ConsoleHelper.SafeClear();
                        RenderLoadScreen(deleteMode, statusMessage);
                        needsRedraw = false;
                    }

                    if (ConsoleHelper.IsKeyAvailable())
                    {
                        var keyInfo = ConsoleHelper.SafeReadKey(true);
                        if (keyInfo == null) { Thread.Sleep(16); continue; }

                        var key = keyInfo.Value.Key;
                        statusMessage = "";

                        // Toggle delete mode
                        if (key is ConsoleKey.D or ConsoleKey.Delete or ConsoleKey.Backspace)
                        {
                            deleteMode = !deleteMode;
                            needsRedraw = true;
                            continue;
                        }

                        // Cancel
                        if (key == ConsoleKey.Escape || key == ConsoleKey.D0 || key == ConsoleKey.NumPad0)
                        {
                            result = null;
                            return;
                        }

                        // Slot selection
                        int slot = KeyToSlot(key);
                        if (slot >= 1 && slot <= GameConfiguration.MAX_SAVE_SLOT)
                        {
                            if (deleteMode)
                            {
                                if (File.Exists(GetSavePath(slot)))
                                {
                                    ConsoleHelper.SafeClear();
                                    if (ConfirmDelete(slot))
                                    {
                                        Delete(slot);
                                        statusMessage = Loc.Get("load.slot_deleted").Replace("{0}", slot.ToString());
                                    }
                                    else
                                    {
                                        statusMessage = Loc.Get("load.cancelled");
                                    }
                                }
                                else
                                {
                                    statusMessage = Loc.Get("load.slot_empty").Replace("{0}", slot.ToString());
                                }
                                needsRedraw = true;
                            }
                            else
                            {
                                if (File.Exists(GetSavePath(slot)))
                                {
                                    result = slot;
                                    return;
                                }
                                else
                                {
                                    statusMessage = Loc.Get("load.slot_empty").Replace("{0}", slot.ToString());
                                    needsRedraw = true;
                                }
                            }
                        }
                    }
                    Thread.Sleep(16);
                }
            }
            finally
            {
                Console.Write(AnsiCodes.ShowCursor);
                ConsoleHelper.SetCursorVisible(true);

                // Resume timer if it was running
                if (timerWasRunning)
                    UIState.ResumeTimer();
            }
        });

        return result;
    }

    private static void RenderLoadScreen(bool deleteMode, string statusMessage)
    {
        Buffer.Clear();
        int windowWidth = ConsoleHelper.SafeWindowWidth;
        int windowHeight = ConsoleHelper.SafeWindowHeight;

        int totalLines = TitleScreen.LoadGameArt.Length + 2 + 1 + 9 + 1 + 3 + 1;
        int currentLine = 0;
        int startY = Math.Max(0, (windowHeight - totalLines) / 2);

        // Vertical centering
        for (int i = 0; i < startY; i++) Buffer.Append('\n');

        int titleWidth = TitleScreen.LoadGameArt[0].Length;
        int titlePadding = Math.Max(0, (windowWidth - titleWidth) / 2);

        // Title art
        for (int i = 0; i < TitleScreen.LoadGameArt.Length; i++)
        {
            currentLine++;
            Buffer.Append(new string(' ', titlePadding));
            string hex = TitleScreen.GetVerticalGradientColor(currentLine - 1, totalLines);
            Buffer.Append(AnsiCodes.SetFgColor(HexToRgb(hex)));
            Buffer.Append(AnsiCodes.Bold);
            Buffer.Append(TitleScreen.LoadGameArt[i]);
            Buffer.Append(AnsiCodes.Reset);
            Buffer.Append('\n');
        }

        Buffer.Append("\n\n");
        currentLine += 2;

        int frameWidth = 55;
        int framePadding = Math.Max(0, (windowWidth - frameWidth) / 2);

        // Top border
        Buffer.Append(new string(' ', framePadding));
        AppendBorder(frameWidth, true, TitleScreen.GetVerticalGradientColor(currentLine++, totalLines));
        Buffer.Append('\n');

        // Slots
        PrintSlotsWithThemeToBuffer();
        currentLine += 9;

        // Bottom border
        Buffer.Append(new string(' ', framePadding));
        string bottomColor = TitleScreen.GetVerticalGradientColor(currentLine++, totalLines);
        AppendBorder(frameWidth, false, bottomColor);
        Buffer.Append("\n\n");

        // Instructions based on mode
        if (deleteMode)
        {
            string modeText = Loc.Get("load.delete_mode");
            int modePad = Math.Max(0, (windowWidth - modeText.Length) / 2);
            Buffer.Append(new string(' ', modePad));
            Buffer.Append(AnsiCodes.SetFgColor(HexToRgb(Theme.RiviniteBright)));
            Buffer.Append(AnsiCodes.Bold);
            Buffer.Append(modeText);
            Buffer.Append(AnsiCodes.Reset);
            Buffer.Append('\n');

            string instructions = Loc.Get("load.delete_instructions");
            int instrPad = Math.Max(0, (windowWidth - instructions.Length) / 2);
            Buffer.Append(new string(' ', instrPad));
            Buffer.Append(AnsiCodes.SetFgColor(HexToRgb(Theme.RiviniteActive)));
            Buffer.Append(instructions);
            Buffer.Append(AnsiCodes.Reset);
            Buffer.Append('\n');
        }
        else
        {
            string instructions = Loc.Get("load.instructions");
            int instrPad = Math.Max(0, (windowWidth - instructions.Length) / 2);
            Buffer.Append(new string(' ', instrPad));
            string instrColor = TitleScreen.GetVerticalGradientColor(currentLine, totalLines);
            Buffer.Append(AnsiCodes.SetFgColor(HexToRgb(instrColor)));
            Buffer.Append(instructions);
            Buffer.Append(AnsiCodes.Reset);
            Buffer.Append('\n');
        }

        // Status message
        if (!string.IsNullOrEmpty(statusMessage))
        {
            Buffer.Append('\n');
        }

        Console.Write(Buffer.ToString());
        Console.Out.Flush();

        // Render status message separately using AnsiConsole (keeps markup support)
        if (!string.IsNullOrEmpty(statusMessage))
        {
            AnsiConsole.Write(Align.Center(new Markup(statusMessage)));
        }
    }

    private static bool ConfirmDelete(int slot)
    {
        Buffer.Clear();
        int windowWidth = ConsoleHelper.SafeWindowWidth;
        int windowHeight = ConsoleHelper.SafeWindowHeight;
        var (name, _, date, playtime, _) = GetSlotInfo(slot);
        int startY = Math.Max(0, (windowHeight - 10) / 2);

        for (int i = 0; i < startY; i++) Buffer.Append('\n');

        string warning = Loc.Get("load.confirm_delete");
        Buffer.Append(new string(' ', Math.Max(0, (windowWidth - warning.Length) / 2)));
        Buffer.Append(AnsiCodes.SetFgColor(255, 50, 50));
        Buffer.Append(AnsiCodes.Bold);
        Buffer.Append(warning);
        Buffer.Append(AnsiCodes.Reset);
        Buffer.Append('\n');

        string slotInfo = Loc.Get("save.slot_info").Replace("{0}", slot.ToString()).Replace("{1}", name);
        Buffer.Append(new string(' ', Math.Max(0, (windowWidth - slotInfo.Length) / 2)));
        AppendWithColor(slotInfo, Theme.EmberText);
        Buffer.Append('\n');

        if (!string.IsNullOrEmpty(date))
        {
            string dateInfo = $"Saved: {date}";
            Buffer.Append(new string(' ', Math.Max(0, (windowWidth - dateInfo.Length) / 2)));
            AppendWithColor(dateInfo, Theme.EmberMuted, dim: true);
            Buffer.Append('\n');
        }

        if (!string.IsNullOrEmpty(playtime))
        {
            string timeInfo = $"Playtime: {playtime}";
            Buffer.Append(new string(' ', Math.Max(0, (windowWidth - timeInfo.Length) / 2)));
            AppendWithColor(timeInfo, Theme.EmberMuted, dim: true);
            Buffer.Append('\n');
        }

        Buffer.Append("\n\n");

        string prompt = Loc.Get("load.delete_confirm_prompt");
        Buffer.Append(new string(' ', Math.Max(0, (windowWidth - prompt.Length) / 2)));
        AppendWithColor(prompt, Theme.VergiumPale, dim: true);
        Buffer.Append('\n');

        Console.Write(Buffer.ToString());
        Console.Out.Flush();

        var key = ConsoleHelper.SafeReadKey(true);
        return key.HasValue && key.Value.Key == ConsoleKey.Y;
    }

    // ─────────────────────────────────── Utilities ───────────────────────────────────────────

    public static bool HasSaveFiles()
    {
        if (!Directory.Exists(GameConfiguration.SAVE_FOLDER_PATH)) return false;
        try
        {
            var files = Directory.GetFiles(GameConfiguration.SAVE_FOLDER_PATH, "slot*.yaml");
            return files.Any(f =>
            {
                string num = Path.GetFileNameWithoutExtension(f).Replace("slot", "");
                return int.TryParse(num, out int s) && s >= 1 && s <= 9;
            });
        }
        catch { return false; }
    }

    public static int GetLatestSaveSlot()
    {
        if (!Directory.Exists(GameConfiguration.SAVE_FOLDER_PATH)) return -1;
        try
        {
            var files = Directory.GetFiles(GameConfiguration.SAVE_FOLDER_PATH, "slot*.yaml");
            if (files.Length == 0) return -1;
            var latest = files.OrderByDescending(File.GetLastWriteTime).FirstOrDefault();
            if (latest == null) return -1;
            string num = Path.GetFileNameWithoutExtension(latest).Replace("slot", "");
            return int.TryParse(num, out int s) && s >= 1 && s <= 9 ? s : -1;
        }
        catch { return -1; }
    }

    public static bool Save(int slot, string playerName = "Quick Save")
    {
        if (slot < 0 || slot > 9) return false;

        if (playerName == "Quick Save")
            playerName = Loc.Get("save.quick_save");
        playerName = SanitizeInput(playerName, GameConfiguration.MAX_PLAYER_NAME_LENGTH);

        try
        {
            var data = new SaveData
            {
                Version = 2,
                PlayerName = playerName,
                SavedAt = DateTime.Now,
                ElapsedSeconds = UIState.ElapsedSeconds,
                Language = Settings.Language.ToString(),
                StoryProgress = C__Programming_Project.Narrative.StoryProgress,
                QuestsVisible = QuestManager.IsVisible,
                TeamVisible = TeamManager.IsVisible,
                NotebookVisible = NotebookManager.IsVisible,
                Quests = [.. QuestManager.GetAll().Select(q => new Quest(q.Title, q.Description, q.XPReward) { IsComplete = q.IsComplete })],
                Team = [.. TeamManager.Members.Select(m => new TeamMember
                {
                    Name = m.Name, Sex = m.Sex, Age = m.Age, PlayableClass = m.PlayableClass,
                    Stats = m.Stats, EquippedItems = m.EquippedItems ?? [], IsDismissed = m.IsDismissed
                })],
                NotebookEntries = [.. NotebookManager.Notes.Select(n => new NotebookEntry(n.Title, n.Description))],
                PlayerNote = NotebookManager.LegacyPlayerNote ?? string.Empty,
                NotebookChapters = NotebookManager.GetChaptersForSave()
            };

            Directory.CreateDirectory(GameConfiguration.SAVE_FOLDER_PATH);
            string yaml = $"# Slot {slot} | {data.SavedAt:yyyy-MM-dd HH:mm}\n\n{Serializer.Serialize(data)}";
            string temp = GetSavePath(slot) + ".tmp";
            File.WriteAllText(temp, yaml);
            File.Move(temp, GetSavePath(slot), true);
            return true;
        }
        catch { return false; }
    }

    public static bool Load(int slot)
    {
        if (slot < 0 || slot > 9) return false;
        string path = GetSavePath(slot);
        if (!File.Exists(path)) return false;

        try
        {
            var data = Deserializer.Deserialize<SaveData>(File.ReadAllText(path));
            if (data == null) return false;

            if (Enum.TryParse<GameLanguage>(data.Language, true, out var lang))
            {
                Settings.Language = lang;
                Loc.Reload();
            }

            C__Programming_Project.Narrative.ApplyProgress(data.StoryProgress);
            QuestManager.SetVisibility(data.QuestsVisible);
            TeamManager.SetVisibility(data.TeamVisible);
            NotebookManager.SetVisibility(data.NotebookVisible);

            QuestManager.Clear();
            data.Quests?.Where(q => q != null).ToList().ForEach(q =>
                QuestManager.Add(new Quest(q.Title, q.Description, q.XPReward) { IsComplete = q.IsComplete }));

            TeamManager.Clear();
            data.Team?.Where(m => m != null).ToList().ForEach(m => TeamManager.Add(m));
            var player = data.Team?.FirstOrDefault(m => m.Name == data.PlayerName);
            PlayerCharacter.RestoreInstance(player);

            NotebookManager.Clear();
            data.NotebookEntries?.Where(n => n != null).ToList().ForEach(n =>
                NotebookManager.Add(new NotebookEntry(n.Title, n.Description)));

            NotebookManager.RestoreChaptersFromSave(data.NotebookChapters, data.PlayerNote);
            UIState.RestoreTimer(data.ElapsedSeconds);

            return true;
        }
        catch { return false; }
    }

    public static bool Delete(int slot)
    {
        if (slot < 1 || slot > 9) return false;
        try { File.Delete(GetSavePath(slot)); return true; }
        catch { return false; }
    }

    private static bool ValidateSaveData(SaveData data, out string error)
    {
        error = "";
        if (string.IsNullOrWhiteSpace(data.PlayerName)) { error = "No name"; return false; }
        return true;
    }

    private static string SanitizeInput(string input, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(input)) return "Unknown";
        return new string([.. input.Where(c => !char.IsControl(c)).Take(maxLength)]).Trim();
    }

    private static int KeyToSlot(ConsoleKey key) => key switch
    {
        ConsoleKey.D1 or ConsoleKey.NumPad1 => 1,
        ConsoleKey.D2 or ConsoleKey.NumPad2 => 2,
        ConsoleKey.D3 or ConsoleKey.NumPad3 => 3,
        ConsoleKey.D4 or ConsoleKey.NumPad4 => 4,
        ConsoleKey.D5 or ConsoleKey.NumPad5 => 5,
        ConsoleKey.D6 or ConsoleKey.NumPad6 => 6,
        ConsoleKey.D7 or ConsoleKey.NumPad7 => 7,
        ConsoleKey.D8 or ConsoleKey.NumPad8 => 8,
        ConsoleKey.D9 or ConsoleKey.NumPad9 => 9,
        ConsoleKey.D0 or ConsoleKey.NumPad0 => 0,
        _ => -1
    };

    private static void PrintSlotsWithGradient(int startLine, int totalLines)
    {
        for (int i = 1; i <= 9; i++)
        {
            var (name, progress, date, playtime, isEmpty) = GetSlotInfo(i);
            string color = TitleScreen.GetVerticalGradientColor(startLine + i, totalLines);

            string line = isEmpty
                ? $"  [{color}]{i}[/]     [dim {color}]── Empty ──[/]"
                : $"  [{color}]{i}[/]     [{color}]{name}[/] [dim {color}]│ Ch.{progress} │ {playtime} │ {date}[/]";

            AnsiConsole.Write(Align.Center(new Markup(line)));
            Console.WriteLine();
        }
    }

    private static void PrintSlotsWithTheme()
    {
        for (int i = 1; i <= 9; i++)
        {
            var (name, progress, date, playtime, isEmpty) = GetSlotInfo(i);

            string line = isEmpty
                ? $"  [{Theme.EmberMuted}]{i}[/]     [dim {Theme.VergiumPale}]{Loc.Get("save.slot_empty")}[/]"
                : $"  [{Theme.EmberGlow}]{i}[/]     [{Theme.EmberText}]{name}[/] [dim {Theme.EmberMuted}]│ Ch.{progress} │ {playtime} │ {date}[/]";

            AnsiConsole.Write(Align.Center(new Markup(line)));
            Console.WriteLine();
        }
    }

    private static string ReadSaveName()
    {
        var input = new System.Text.StringBuilder();

        while (true)
        {
            // Don't intercept - let character show on screen
            // Use ConsoleHelper for safety
            var keyInfo = ConsoleHelper.SafeReadKey(false);
            if (keyInfo == null)
            {
                // If console is effectively dead, break to avoid infinite loop
                return input.ToString();
            }
            var key = keyInfo.Value;

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine(); // Move to next line after Enter
                return input.ToString();
            }

            if (key.Key == ConsoleKey.Escape)
            {
                Console.WriteLine();
                return Loc.Get("save.quick_save");
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (input.Length > 0)
                {
                    input.Length--;
                    // Character already removed by console, just update buffer
                }
            }
            else if (!char.IsControl(key.KeyChar) && input.Length < GameConfiguration.MAX_PLAYER_NAME_LENGTH)
            {
                input.Append(key.KeyChar);
                // Character already displayed by console
            }
        }
    }

    private static (string name, int progress, string date, string playtime, bool isEmpty) GetSlotInfo(int slot)
    {
        string path = GetSavePath(slot);
        if (!File.Exists(path)) return ("", 0, "", "", true);
        try
        {
            var data = Deserializer.Deserialize<SaveData>(File.ReadAllText(path));
            if (data == null) return ("Corrupted", 0, "", "", false);

            // Format playtime as HH:MM:SS
            var elapsed = TimeSpan.FromSeconds(data.ElapsedSeconds);
            string playtime = $"{(int)elapsed.TotalHours:D2}:{elapsed.Minutes:D2}:{elapsed.Seconds:D2}";

            // Format date with relative time
            var ago = DateTime.Now - data.SavedAt;
            string relativeTime;
            if (ago.TotalMinutes < 60)
                relativeTime = $"{(int)ago.TotalMinutes}m ago";
            else if (ago.TotalHours < 24)
                relativeTime = $"{(int)ago.TotalHours}h ago";
            else if (ago.TotalDays < 7)
                relativeTime = $"{(int)ago.TotalDays}d ago";
            else
                relativeTime = data.SavedAt.ToString("MMM dd");

            return (data.PlayerName, data.StoryProgress, relativeTime, playtime, false);
        }
        catch { return ("Error", 0, "", "", false); }
    }

    private static string GetSavePath(int slot) => Path.Combine(GameConfiguration.SAVE_FOLDER_PATH, $"slot{slot}.yaml");

    // ────────────────────────────────────────────────────────────── Helper Methods ────────────────────────────────────────────────────────────

    private static void AppendWithColor(string text, string hexColor, bool bold = false, bool dim = false)
    {
        Buffer.Append(AnsiCodes.SetFgColor(HexToRgb(hexColor)));
        if (bold) Buffer.Append(AnsiCodes.Bold);
        if (dim) Buffer.Append(AnsiCodes.Dim);
        Buffer.Append(text);
        Buffer.Append(AnsiCodes.Reset);
    }

    private static void AppendBorder(int width, bool isTop, string hexColor)
    {
        char left = isTop ? '╔' : '╚';
        char right = isTop ? '╗' : '╝';
        Buffer.Append(AnsiCodes.SetFgColor(HexToRgb(hexColor)));
        Buffer.Append(left);
        Buffer.Append(new string('═', width - 2));
        Buffer.Append(right);
        Buffer.Append(AnsiCodes.Reset);
    }

    private static string HexToRgb(string hex)
    {
        hex = hex.TrimStart('#');
        if (hex.Length == 6)
        {
            int r = Convert.ToInt32(hex[0..2], 16);
            int g = Convert.ToInt32(hex[2..4], 16);
            int b = Convert.ToInt32(hex[4..6], 16);
            return $"{r};{g};{b}";
        }
        return "255;255;255"; // Fallback
    }
}

internal sealed class SaveData
{
    public int Version { get; set; } = 2;
    public string PlayerName { get; set; } = "Unknown";
    public DateTime SavedAt { get; set; } = DateTime.Now;
    public int StoryProgress { get; set; }
    public long ElapsedSeconds { get; set; } = 0;
    public string Language { get; set; } = "English";
    public bool QuestsVisible { get; set; } = true;
    public bool TeamVisible { get; set; } = true;
    public bool NotebookVisible { get; set; } = true;
    public List<Quest> Quests { get; set; } = [];
    public List<TeamMember> Team { get; set; } = [];
    public List<NotebookEntry> NotebookEntries { get; set; } = [];
    public string PlayerNote { get; set; } = "";
    public List<List<string>>? NotebookChapters { get; set; }
}
