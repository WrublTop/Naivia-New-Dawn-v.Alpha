using C__Programming_Project.GameSystems.Narrative;
using C__Programming_Project.GameSystems.Narrative.Engine;

namespace C__Programming_Project;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                              NARRATIVE                                                                                                                       ║
// ║  The "Easy Slate" — write story content here using the fluent API.                                                                                                                                           ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

internal static class Narrative
{
    // ─────────────────────────────────── Public API (delegates to StoryEngine) ─────────────────────────────────────

    public static int StoryProgress => StoryEngine.StoryProgress;
    public static string CurrentLocation => StoryEngine.CurrentLocation;
    public static bool IsTypewriting => StoryEngine.IsTypewriting;
    public static ScriptedScene? CurrentScene => StoryEngine.CurrentScene;
    public static bool IsAwaitingChoice => StoryEngine.IsAwaitingChoice;
    public static int TypewriterDelayMs => StoryEngine.TypewriterDelayMs;

    public static bool LoadScene(string sceneId) { EnsureScenesRegistered(); return StoryEngine.LoadScene(sceneId); }
    public static string[] GetNarrativeText(int contentWidth) => StoryEngine.GetNarrativeText(contentWidth);
    public static IReadOnlyList<ChoiceOption>? GetCurrentChoices() => StoryEngine.GetCurrentChoices();
    public static bool SelectChoice(int choiceIndex) => StoryEngine.SelectChoice(choiceIndex);
    public static void SkipTypewriter() => StoryEngine.SkipTypewriter();
    public static void ApplyProgress(int progress) { EnsureScenesRegistered(); StoryEngine.ApplyProgress(progress); }
    public static void AdvanceProgress() => StoryEngine.AdvanceProgress();
    public static void Reset() => StoryEngine.Reset();

    // ─────────────────────────────────── Scene Registration ───────────────────────────────────────────

    private static bool _scenesRegistered;
    private static GameLanguage _registeredLanguage = GameLanguage.English;

    private static void EnsureScenesRegistered()
    {
        if (_scenesRegistered && _registeredLanguage == Settings.Language) return;

        if (_scenesRegistered)
            SceneRegistry.Clear();

        _scenesRegistered = true;
        _registeredLanguage = Settings.Language;
        RegisterAllScenes();
    }

    private static void RegisterAllScenes()
    {
        switch (Settings.Language)
        {
            case GameLanguage.Polish:
                GameSystems.Narrative.Scenes.ACT_1_Scenes_PL.Register();
                break;
            default:
                GameSystems.Narrative.Scenes.ACT_1_Scenes.Register();
                break;
        }

        // System scenes (always the same regardless of language)
        SceneRegistry.Register(new ScriptedScene(SceneIds.DemoEnd, "END OF DEMO")
            .Narrator(Loc.Get("system.demo_thanks"))
            .Pause()
            .Narrator($"[dim]{Loc.Get("system.demo_end")}[/]")
            .Choice(Loc.Get("system.return_to_menu"), SceneIds.ReturnToMenu)
            .Build());
    }
}