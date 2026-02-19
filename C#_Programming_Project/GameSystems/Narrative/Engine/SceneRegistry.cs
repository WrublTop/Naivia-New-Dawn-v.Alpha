namespace C__Programming_Project.GameSystems.Narrative.Engine;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                              SCENE REGISTRY                                                                                                ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>Central registry for scene lookup.</summary>
internal static class SceneRegistry
{
    private static readonly Dictionary<string, ScriptedScene> _scenes = new(StringComparer.OrdinalIgnoreCase);

    public static ScriptedScene? GetScene(string sceneId) =>
        !string.IsNullOrWhiteSpace(sceneId) && _scenes.TryGetValue(sceneId.Trim(), out var s) ? s : null;

    public static bool HasScene(string sceneId) =>
        !string.IsNullOrWhiteSpace(sceneId) && _scenes.ContainsKey(sceneId.Trim());

    public static IEnumerable<string> GetAllSceneIds() => _scenes.Keys;

    /// <summary>Removes all registered scenes. Used when reloading for language change.</summary>
    public static void Clear() => _scenes.Clear();

    public static void Register(ScriptedScene scene)
    {
        ArgumentNullException.ThrowIfNull(scene);
        if (string.IsNullOrWhiteSpace(scene.Id))
            throw new ArgumentException("Scene must have a valid ID", nameof(scene));
        if (_scenes.ContainsKey(scene.Id))
            throw new InvalidOperationException($"Duplicate scene ID: {scene.Id}");
        _scenes[scene.Id] = scene;
    }
}
