using C__Programming_Project.GameSystems.Stats;

namespace C__Programming_Project.GameSystems.Entities;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                        PLAYER CHARACTER                                                                                                                    ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Represents the player-controlled character.
/// Inherits all TeamMember functionality (stats, equipment, etc.).
/// </summary>
public sealed class PlayerCharacter : TeamMember
{
    // ──────────────────────────────────────────────────────── Class Options ──────────────────────────────────────────────────────────

    /// <summary>
    /// Available classes for player character creation.
    /// </summary>
    private static readonly string[] ClassOptions = ["Warrior", "Mage", "Ranger", "Cleric", "Bard"];

    /// <summary>
    /// Gets the list of player-selectable classes.
    /// </summary>
    public static IReadOnlyList<string> AvailableClasses => ClassOptions;

    // ───────────────────────────────────────────────────────── Singleton Pattern ──────────────────────────────────────────────────────

    private static PlayerCharacter? _instance;

    // ────────────────────────────────────────────────────────── Constructors ──────────────────────────────────────────────────────────

    /// <summary>
    /// Parameterless constructor for YAML deserialization.
    /// </summary>
    public PlayerCharacter() : base() { }

    private PlayerCharacter(string name, string playableClass, string sex = "Male", int age = 25)
        : base(name, sex, age, playableClass, stats: CreateDefaultStats(playableClass, level: 1))
    {
    }

    // ──────────────────────────────────────────────────────── Factory Method ──────────────────────────────────────────────────────────

    /// <summary>
    /// Creates a new player character instance with specified attributes.
    /// </summary>
    public static PlayerCharacter Create(string name, string playableClass, string sex = "Male", int age = 25)
    {
        var player = new PlayerCharacter(name, playableClass, sex, age);
        _instance = player;
        return player;
    }

    /// <summary>
    /// Gets the current player character instance.
    /// Returns null if player hasn't been created yet.
    /// </summary>
    public static PlayerCharacter? GetInstance() => _instance;

    /// <summary>
    /// Restores the singleton instance from loaded save data.
    /// </summary>
    public static void RestoreInstance(TeamMember? playerData)
    {
        if (playerData is null)
        {
            _instance = null;
            return;
        }

        string name = string.IsNullOrWhiteSpace(playerData.Name) ? "Adventurer" : playerData.Name;
        string playableClass = string.IsNullOrWhiteSpace(playerData.PlayableClass) ? "Warrior" : playerData.PlayableClass;
        string sex = string.IsNullOrWhiteSpace(playerData.Sex) ? "Male" : playerData.Sex;
        int age = playerData.Age > 0 ? playerData.Age : 25;

        _instance = new PlayerCharacter(name, playableClass, sex, age);

        _instance.Stats = playerData.Stats;
        _instance.EquippedItems = playerData.EquippedItems ?? new List<Equipment.Equipment>();
        _instance.IsDismissed = playerData.IsDismissed;

        if (_instance.Stats == null)
        {
            _instance.Stats = CreateDefaultStats(_instance.PlayableClass, level: 1);
        }

        _instance.Stats.RecalculateStats(_instance.EquippedItems);
    }

    /// <summary>
    /// Clears the singleton instance.
    /// </summary>
    public static void ClearInstance()
    {
        _instance = null;
    }
}
