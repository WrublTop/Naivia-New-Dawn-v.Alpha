namespace C__Programming_Project.GameSystems.Equipment;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                            EQUIPMENT                                                                                                                       ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Represents an equippable item that modifies character stats.
/// </summary>
public class Equipment
{
    // ────────────────────────────────────────────────────────── Properties ────────────────────────────────────────────────────────────

    /// <summary>Display name of the equipment (e.g., "Iron Sword").</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Flavor text or mechanical description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Which equipment slot this item occupies.</summary>
    public EquipmentSlot Slot { get; set; } = EquipmentSlot.None;

    /// <summary>Bonus HP granted by this equipment.</summary>
    public int HPBonus { get; set; } = 0;

    /// <summary>Bonus Vigor granted by this equipment.</summary>
    public int VigorBonus { get; set; } = 0;

    /// <summary>Bonus Insight granted by this equipment.</summary>
    public int InsightBonus { get; set; } = 0;

    /// <summary>Bonus Resolve granted by this equipment.</summary>
    public int ResolveBonus { get; set; } = 0;

    /// <summary>
    /// How many hands this weapon requires.
    /// Only relevant for Weapon slot (2H weapons block Shield slot).
    /// </summary>
    public HandedType Handed { get; set; } = HandedType.None;

    // ────────────────────────────────────────────────────────── Constructors ──────────────────────────────────────────────────────────

    /// <summary>
    /// Parameterless constructor for YAML deserialization.
    /// </summary>
    public Equipment() { }

    /// <summary>
    /// Standard constructor with validation.
    /// </summary>
    public Equipment(string name, string description, EquipmentSlot slot, HandedType handed = HandedType.None)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description ?? string.Empty;
        Slot = slot;
        Handed = handed;
    }

    // ───────────────────────────────────────────────────────── Helper Methods ─────────────────────────────────────────────────────────

    /// <summary>
    /// Returns the total stat bonus value for this equipment.
    /// Used for UI display (e.g., "Iron Sword [+3]").
    /// </summary>
    public int GetTotalBonus()
    {
        return HPBonus + VigorBonus + InsightBonus + ResolveBonus;
    }

    /// <summary>
    /// Returns the primary stat bonus for this equipment (highest value).
    /// Used for UI display when showing simplified info.
    /// </summary>
    public (string statName, int value) GetPrimaryBonus()
    {
        var bonuses = new[]
        {
            ("HP", HPBonus),
            ("VIG", VigorBonus),
            ("INS", InsightBonus),
            ("RES", ResolveBonus)
        };

        var primary = bonuses.OrderByDescending(b => b.Item2).First();
        return (primary.Item1, primary.Item2);
    }

    /// <summary>
    /// Returns display string for UI (e.g., "Iron Sword [+3]").
    /// Only shows bonus if > 0.
    /// </summary>
    public string GetDisplayName()
    {
        int totalBonus = GetTotalBonus();
        return totalBonus > 0 ? $"{Name} [+{totalBonus}]" : Name;
    }

    /// <summary>
    /// Validates equipment constraints.
    /// Returns error message if invalid, empty string if valid.
    /// </summary>
    public string Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
            return "Equipment must have a name";

        if (Slot == EquipmentSlot.None)
            return "Equipment must have a valid slot";

        // 2H weapons must be in Weapon slot
        if (Handed == HandedType.TwoHanded && Slot != EquipmentSlot.Weapon)
            return "Two-handed items can only be weapons";

        // Shield cannot be 2H
        if (Slot == EquipmentSlot.Shield && Handed == HandedType.TwoHanded)
            return "Shields cannot be two-handed";

        return string.Empty;
    }

    /// <summary>
    /// Checks if this equipment conflicts with another item.
    /// Returns true if both cannot be equipped simultaneously.
    /// </summary>
    public bool ConflictsWith(Equipment other)
    {
        if (other == null) return false;

        // Same slot = conflict
        if (Slot == other.Slot) return true;

        // 2H weapon blocks shield
        if (Slot == EquipmentSlot.Weapon && Handed == HandedType.TwoHanded && other.Slot == EquipmentSlot.Shield)
            return true;

        // Shield blocked by 2H weapon
        if (Slot == EquipmentSlot.Shield && other.Slot == EquipmentSlot.Weapon && other.Handed == HandedType.TwoHanded)
            return true;

        return false;
    }
}
