using C__Programming_Project.GameSystems.Equipment;
using C__Programming_Project.GameSystems.Stats;
using Spectre.Console;

namespace C__Programming_Project;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                                  LOADING SCREEN                                                                                            ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Loading screen that preloads game systems while displaying the Mirha Blossom animation.
/// </summary>
internal static class LoadingScreen
{
    /// <summary>
    /// Plays the Mirha Blossom loading animation with background preloading (~8 seconds).
    /// </summary>
    public static void Play()
    {
        var preloadTask = Task.Run(PreloadAllSystems);
        MirhaBlossomAnimation.Play();
        preloadTask.Wait(TimeSpan.FromSeconds(2));
    }

    private static void PreloadAllSystems()
    {
        try
        {
            PreloadStatsAndEquipment();
            PreloadThemeAndConfig();
            PreloadManagersAndLayout();
            PreloadUIAndNarrative();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[LoadingScreen] Preload failed: {ex.Message}");
        }
    }

    private static void PreloadStatsAndEquipment()
    {
        foreach (var name in ClassRegistry.GetAllClassNames())
            _ = ClassRegistry.GetClassModifiers(name);

        for (int level = 1; level <= 50; level += 5)
            _ = CharacterStats.CalculateXPRequired(level);

        try { _ = EquipmentSlot.Weapon; _ = HandedType.OneHanded; }
        catch { /* Equipment enum preload optional */ }
    }

    private static void PreloadThemeAndConfig()
    {
        _ = Theme.ForestColor; _ = Theme.MossColor; _ = Theme.DeepColor;
        _ = Theme.BarkColor; _ = Theme.StoneColor; _ = Theme.ForestGreen;
        _ = Theme.MossGreen; _ = Theme.DeepGreen; _ = Theme.BarkBrown; _ = Theme.StoneGray;
        _ = GameConfiguration.MENU_PANEL_WIDTH; _ = GameConfiguration.MAX_NOTEBOOK_CHARS;
        _ = GameConfiguration.BASE_XP; _ = GameConfiguration.MAX_SAVE_SLOT;
    }

    private static void PreloadManagersAndLayout()
    {
        GameSystems.Managers.QuestManager.InitializeDefaults();
        _ = GameSystems.Managers.QuestManager.GetAll();
        _ = GameSystems.Managers.TeamManager.Members;
        _ = GameSystems.Managers.NotebookManager.Notes;

        _ = ScreenLayout.GetRegion(Region.Narrative);
        _ = ScreenLayout.GetRegion(Region.Sidebar);
        _ = ScreenLayout.GetRegion(Region.TitleBanner);
        _ = ScreenLayout.GetRegion(Region.Prompt);

        if (Directory.Exists(GameConfiguration.AUDIO_FOLDER_PATH))
        {
            try
            {
                AudioManager.Initialize();
                _ = Directory.GetFiles(GameConfiguration.AUDIO_FOLDER_PATH, "*.mp3").Length;
            }
            catch { /* Audio preload optional */ }
        }
    }

    private static void PreloadUIAndNarrative()
    {
        _ = typeof(UIManager).Name;
        _ = typeof(InputHandler).Name;
        _ = Narrative.StoryProgress;

        try { _ = Narrative.GetNarrativeText(80); }
        catch { /* Narrative preload optional */ }

        _ = ConsoleHelper.SafeWindowHeight;
        _ = ConsoleHelper.SafeWindowWidth;
        _ = ConsoleHelper.SafeBufferHeight;

        try { AnsiConsole.Write(""); }
        catch { /* AnsiConsole warmup optional */ }
    }
}
