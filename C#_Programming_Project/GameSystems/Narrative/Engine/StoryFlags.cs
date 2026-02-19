namespace C__Programming_Project.GameSystems.Narrative.Engine;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                            STORY FLAGS                                                                                                     ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>Manages story state flags for conditional branching.</summary>
internal static class StoryFlags
{
    private static readonly Dictionary<string, bool> _flags = new(StringComparer.OrdinalIgnoreCase);

    public static void Set(string flag, bool value = true)
    {
        if (!string.IsNullOrWhiteSpace(flag)) _flags[flag.Trim()] = value;
    }

    public static bool Get(string flag) =>
        !string.IsNullOrWhiteSpace(flag) && _flags.TryGetValue(flag.Trim(), out var v) && v;

    public static bool Has(string flag) => Get(flag);
    public static void Clear() => _flags.Clear();
    public static Dictionary<string, bool> GetAllFlags() => new(_flags);

    public static void LoadFlags(Dictionary<string, bool>? flags)
    {
        _flags.Clear();
        if (flags is null) return;
        foreach (var kvp in flags.Where(k => !string.IsNullOrWhiteSpace(k.Key)))
            _flags[kvp.Key.Trim()] = kvp.Value;
    }
}
