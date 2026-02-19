namespace C__Programming_Project.GameSystems.Stats;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                          CLASS REGISTRY                                                                                                                    ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Centralized registry for all playable class stat modifiers.
/// </summary>
public static class ClassRegistry
{
    // ──────────────────────────────────────────────────────── Class Modifiers ─────────────────────────────────────────────────────────

    private static readonly Dictionary<string, ClassModifiers> Registry = new()
    {
        // Player Classes (available at character creation)
        ["Warrior"] = new ClassModifiers
        {
            ClassName = "Warrior",
            BonusVigor = 2,
            BonusInsight = 0,
            BonusResolve = 1,
            Description = "Frontline fighter. High Vigor, decent Resolve."
        },

        ["Mage"] = new ClassModifiers
        {
            ClassName = "Mage",
            BonusVigor = 0,
            BonusInsight = 2,
            BonusResolve = 1,
            Description = "Scholar of the arcane. High Insight, decent Resolve."
        },

        ["Ranger"] = new ClassModifiers
        {
            ClassName = "Ranger",
            BonusVigor = 1,
            BonusInsight = 2,
            BonusResolve = 0,
            Description = "Master of the wild. High Insight, decent Vigor."
        },

        ["Cleric"] = new ClassModifiers
        {
            ClassName = "Cleric",
            BonusVigor = 1,
            BonusInsight = 1,
            BonusResolve = 1,
            Description = "Balanced protector. Even stats."
        },

        ["Bard"] = new ClassModifiers
        {
            ClassName = "Bard",
            BonusVigor = 0,
            BonusInsight = 1,
            BonusResolve = 2,
            Description = "Performer and manipulator. High Resolve."
        },

        // NPC-Only Classes
        ["Pacifist"] = new ClassModifiers
        {
            ClassName = "Pacifist",
            BonusVigor = 0,   // Fragile
            BonusInsight = 2, // High empathy/understanding
            BonusResolve = 3, // Unbreakable will
            Description = "Non-combatant. Extreme Resolve, frail body."
        }
    };

    // ────────────────────────────────────────────────────────── Public API ────────────────────────────────────────────────────────────

    public static ClassModifiers GetClassModifiers(string className)
    {
        if (string.IsNullOrWhiteSpace(className))
            return GetDefaultModifiers();

        return Registry.TryGetValue(className, out var modifiers)
            ? modifiers : GetDefaultModifiers();
    }

    public static bool ClassExists(string className)
    {
        return !string.IsNullOrWhiteSpace(className) && Registry.ContainsKey(className);
    }

    public static IEnumerable<string> GetAllClassNames()
    {
        return Registry.Keys;
    }

    public static IEnumerable<string> GetPlayerClasses()
    {
        return new[] { "Warrior", "Mage", "Ranger", "Cleric", "Bard" };
    }

    public static bool IsPlayerClass(string className)
    {
        return GetPlayerClasses().Contains(className);
    }

    private static ClassModifiers GetDefaultModifiers()
    {
        return new ClassModifiers
        {
            ClassName = "Unknown",
            BonusVigor = 0,
            BonusInsight = 0,
            BonusResolve = 0,
            Description = "Unknown class"
        };
    }
}

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                        CLASS MODIFIERS DATA                                                                                                                ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Defines starting stat bonuses for character classes.
/// </summary>
public sealed class ClassModifiers
{
    public string ClassName { get; set; } = string.Empty;
    public int BonusVigor { get; set; } = 0;
    public int BonusInsight { get; set; } = 0;
    public int BonusResolve { get; set; } = 0;
    public string Description { get; set; } = string.Empty;
}