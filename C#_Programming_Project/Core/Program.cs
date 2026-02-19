namespace C__Programming_Project;

internal static class Program
{
    private static void Main()
    {
        ConsoleHelper.EnableAnsiSupport();
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        try { Console.CursorVisible = false; } catch { }

        // Load user settings from disk
        SettingsPersistence.Load();

        AudioManager.StartPlaylist(GameConfiguration.AUDIO_FOLDER_PATH);

        TitleScreen.ShowLoadingAnimation();

        while (true)
        {
            switch (TitleScreen.ShowMainMenu())
            {
                case TitleScreen.MenuResult.NewGame:
                    GameFlow.StartNewGame();
                    break;
                case TitleScreen.MenuResult.Continue:
                    GameFlow.ContinueLastGame();
                    break;
                case TitleScreen.MenuResult.LoadGame:
                    GameFlow.LoadGameFromMenu();
                    break;
                case TitleScreen.MenuResult.Options:
                    TitleScreen.ShowOptions();
                    // Save settings after exiting options menu
                    SettingsPersistence.Save();
                    break;
                case TitleScreen.MenuResult.Credits:
                    TitleScreen.ShowCredits();
                    break;
                case TitleScreen.MenuResult.Exit:
                    // Save settings before exit
                    SettingsPersistence.Save();
                    AudioManager.Shutdown();
                    ConsoleHelper.SafeClear();
                    return;
            }
        }
    }
}
