using Spectre.Console;
using C__Programming_Project.GameSystems.Entities;
using C__Programming_Project.GameSystems.Managers;
using C__Programming_Project.GameSystems.Events;

namespace C__Programming_Project;

internal static class GameFlow
{
    public static void ContinueLastGame()
    {
        int slot = TitleScreen.GetLatestSaveSlot();
        if (slot < 1) ShowError("No save files found. Start a New Game first!");
        else StartSession(slot);
    }

    public static void LoadGameFromMenu()
    {
        ConsoleHelper.SafeClear();
        int? slot = SaveManager.ShowLoadMenuAndGetSlot();
        if (slot.HasValue && slot > 0) StartSession(slot);
    }

    public static void StartNewGame() => StartSession(null);

    private static void StartSession(int? saveSlot)
    {
        AlternateBuffer.Enter();
        ScreenLayout.InitializeTimerDisplay();
        ConsoleHelper.SafeClear();

        try
        {
            if (saveSlot == null)
            {
                InitializeNewGameState();
            }
            else
            {
                if (!LoadGameState(saveSlot.Value))
                {
                    AnsiConsole.MarkupLine($"[dim {Theme.StoneGray}]Save corrupted. Starting new game...[/]");
                    Thread.Sleep(1000);
                    InitializeNewGameState();
                }
            }

            RunGameLoop();
        }
        catch (Exception ex)
        {
            try
            {
                AlternateBuffer.Exit();
                ConsoleHelper.SafeClear();
                AnsiConsole.Write(new Rule($"[bold {Theme.ForestGreen}]✦ ERROR ✦[/]").RuleStyle(Theme.DeepGreen));
                Console.WriteLine();
                AnsiConsole.MarkupLine($"[{Theme.MossGreen}]An unexpected error occurred:[/]");
                AnsiConsole.MarkupLine($"[dim {Theme.StoneGray}]{Markup.Escape(ex.Message)}[/]");
                Console.WriteLine();
                AnsiConsole.MarkupLine($"[dim {Theme.StoneGray}]Press any key to return to main menu...[/]");
                Console.ReadKey(intercept: true);
            }
            catch
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine($"Error: {ex.Message}");
                    Console.WriteLine("Press any key to return to main menu...");
                    Console.ReadKey(intercept: true);
                }
                catch { }
            }
        }
        finally
        {
            CleanupSession();
        }
    }

    private static void RunGameLoop()
    {
        ScreenLayout.DrawLayout();
        UIManager.FullRedraw(GameActions.All);
        InputHandler.ChooseNextAction(GameActions.All);
    }

    private static void CleanupSession()
    {
        ScreenLayout.CleanupTimerDisplay();
        UIState.StopTimer();

        ScreenLayout.IsDualStreamMode = false;
        ScreenLayout.DividerX = -1;
        ScreenLayout.DividerXOverride = -1;

        AlternateBuffer.Exit();
    }

    private static void InitializeNewGameState()
    {
        PlayerCharacter.ClearInstance();
        UIState.Reset();
        GameEvents.ClearAllSubscriptions();
        Narrative.Reset();

        ScreenLayout.IsDualStreamMode = false;
        ScreenLayout.DividerX = -1;
        ScreenLayout.DividerXOverride = -1;

        QuestManager.InitializeDefaults();
        TeamManager.InitializeDefaults();
        NotebookManager.InitializeDefaults();

        var player = PlayerCharacter.Create(Loc.Get("defaults.player_name"), "Warrior", "Male", 25);
        TeamManager.Add(player);

#if DEBUG
        if (!string.IsNullOrEmpty(GameConfiguration.DEBUG_START_SCENE))
        {
            Console.WriteLine($"[DEBUG] Starting from scene: {GameConfiguration.DEBUG_START_SCENE}");
            Thread.Sleep(1000);
            Narrative.LoadScene(GameConfiguration.DEBUG_START_SCENE);
            return;
        }
#endif

        Narrative.ApplyProgress(0);
    }

    private static bool LoadGameState(int slot)
    {
        if (SaveManager.Load(slot))
        {
            UIState.StartTimer();
            return true;
        }
        return false;
    }

    private static void ShowError(string message)
    {
        ConsoleHelper.SafeClear();
        AnsiConsole.Write(new Rule($"[bold {Theme.ForestGreen}]✦ NOTICE ✦[/]").RuleStyle(Theme.DeepGreen));
        Console.WriteLine();
        AnsiConsole.MarkupLine($"[{Theme.MossGreen}]{message}[/]");
        Console.WriteLine();
        AnsiConsole.MarkupLine($"[dim {Theme.StoneGray}]Press any key...[/]");
        Console.ReadKey(intercept: true);
    }
}