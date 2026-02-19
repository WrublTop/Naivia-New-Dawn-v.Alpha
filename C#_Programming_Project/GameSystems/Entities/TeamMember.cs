using C__Programming_Project.GameSystems.Stats;
using C__Programming_Project.GameSystems.Equipment;

namespace C__Programming_Project.GameSystems.Entities;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                          TEAM MEMBER                                                                                                                       ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Represents a party member (player or NPC companion) with stats, equipment, and metadata.
/// </summary>
public class TeamMember
{
    // ──────────────────────────────────────────────────────── Basic Properties ───────────────────────────────────────────────────────

    /// <summary>Character name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Character sex/gender.</summary>
    public string Sex { get; set; } = string.Empty;

    /// <summary>Character age in years.</summary>
    public int Age { get; set; }

    /// <summary>
    /// Character class (e.g., "Warrior", "Mage", "Pacifist").
    /// Determines stat modifiers via ClassRegistry.
    /// </summary>
    public string PlayableClass { get; set; } = string.Empty;

    // ────────────────────────────────────────────────────────── Stats System ──────────────────────────────────────────────────────────

    /// <summary>
    /// Character stats (Level, XP, HP, Vigor, Insight, Resolve).
    /// Nullable for backward compatibility with v1 saves.
    /// </summary>
    public CharacterStats? Stats { get; set; }

    // ───────────────────────────────────────────────────────── Equipment System ───────────────────────────────────────────────────────

    /// <summary>
    /// List of currently equipped items.
    /// </summary>
    public List<Equipment.Equipment> EquippedItems { get; set; } = new();

    // ─────────────────────────────────────────────────────── Party Management ────────────────────────────────────────────────────────

    /// <summary>
    /// Marks if this character has been dismissed from the party.
    /// </summary>
    public bool IsDismissed { get; set; } = false;

    // ────────────────────────────────────────────────────────── Constructors ──────────────────────────────────────────────────────────

    /// <summary>
    /// Parameterless constructor for YAML deserialization.
    /// </summary>
    public TeamMember() { }

    /// <summary>
    /// Standard constructor with validation.
    /// </summary>
    public TeamMember(string name, string sex, int age, string playableClass, CharacterStats? stats = null)
    {
        Name = string.IsNullOrWhiteSpace(name) ? "Unknown" : name;
        Sex = string.IsNullOrWhiteSpace(sex) ? "Unknown" : sex;
        Age = age < 0 ? 0 : (age > GameConfiguration.MAX_TEAM_MEMBER_AGE ? GameConfiguration.MAX_TEAM_MEMBER_AGE : age);
        PlayableClass = string.IsNullOrWhiteSpace(playableClass) ? "Warrior" : playableClass;

        Stats = stats ?? CreateDefaultStats(PlayableClass, level: 1);
        EquippedItems = new List<Equipment.Equipment>();
        IsDismissed = false;
    }

    // ──────────────────────────────────────────────────────── Stats Initialization ───────────────────────────────────────────────────

    /// <summary>
    /// Creates default stats for a character at a given level.
    /// </summary>
    public static CharacterStats CreateDefaultStats(string playableClass, int level = 1)
    {
        var modifiers = ClassRegistry.GetClassModifiers(playableClass);
        
        // Base stats are 1 + Class Bonus
        var stats = new CharacterStats
        {
            Level = level,
            Experience = 0,
            Vigor = CharacterStats.BASE_VIGOR + modifiers.BonusVigor,
            Insight = CharacterStats.BASE_INSIGHT + modifiers.BonusInsight,
            Resolve = CharacterStats.BASE_RESOLVE + modifiers.BonusResolve
        };

        // Recalculate derived stats (MaxHP)
        stats.RecalculateStats();
        stats.FullHeal(); // Start at full HP

        return stats;
    }

    // ──────────────────────────────────────────────────────── Equipment Management ───────────────────────────────────────────────────

    /// <summary>
    /// Equips an item to the character.
    /// Returns error message if equipment is invalid, empty string if successful.
    /// </summary>
    public string Equip(Equipment.Equipment item)
    {
        if (item == null) return "Item cannot be null";

        // Validate equipment
        string validationError = item.Validate();
        if (!string.IsNullOrEmpty(validationError))
            return validationError;

        // Remove conflicting items
        EquippedItems.RemoveAll(e => item.ConflictsWith(e));

        // Add new item
        EquippedItems.Add(item);

        // Recalculate stats with new equipment
        Stats?.RecalculateStats(EquippedItems);

        return string.Empty;
    }

    /// <summary>
    /// Unequips an item from the specified slot.
    /// </summary>
    public bool Unequip(EquipmentSlot slot)
    {
        int removed = EquippedItems.RemoveAll(e => e.Slot == slot);

        if (removed > 0)
        {
            Stats?.RecalculateStats(EquippedItems);
            return true;
        }

        return false;
    }

    /// <summary>
    /// Gets the equipped item in the specified slot.
    /// </summary>
    public Equipment.Equipment? GetEquippedItem(EquipmentSlot slot)
    {
        return EquippedItems.FirstOrDefault(e => e.Slot == slot);
    }

    /// <summary>
    /// Checks if a specific slot is currently occupied.
    /// </summary>
    public bool IsSlotOccupied(EquipmentSlot slot)
    {
        return EquippedItems.Any(e => e.Slot == slot);
    }

    /// <summary>
    /// Checks if the shield slot is blocked by a 2H weapon.
    /// </summary>
    public bool IsShieldSlotBlocked()
    {
        var weapon = GetEquippedItem(EquipmentSlot.Weapon);
        return weapon?.Handed == HandedType.TwoHanded;
    }

    // ───────────────────────────────────────────────────────── Helper Methods ────────────────────────────────────────────────────────

    /// <summary>Returns true if the character is alive (HP > 0).</summary>
    public bool IsAlive()
    {
        return Stats?.IsAlive ?? false;
    }

    /// <summary>Returns true if the character is injured (HP &lt;= 50%).</summary>
    public bool IsInjured()
    {
        return Stats?.IsInjured ?? false;
    }

    /// <summary>Adds experience and handles level-up. Returns true if character leveled up.</summary>
    public bool AddExperience(int amount)
    {
        if (Stats == null) return false;

        bool leveledUp = Stats.AddExperience(amount);
        if (leveledUp)
            Stats.RecalculateStats(EquippedItems);

        return leveledUp;
    }

    /// <summary>Heals the character by the specified amount.</summary>
    public void Heal(int amount)
    {
        Stats?.Heal(amount);
    }

    /// <summary>Deals damage to the character.</summary>
    public void TakeDamage(int amount)
    {
        if (Stats == null) return;
        Stats.TakeDamage(amount);
    }
}
