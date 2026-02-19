namespace C__Programming_Project.GameSystems.Equipment;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                         EQUIPMENT SLOT                                                                                                                     ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Defines the 7 equipment slots available for character customization.
/// Each character can equip one item per slot (except Weapon/Shield which have special rules).
/// </summary>
public enum EquipmentSlot
{
    /// <summary>No slot assigned (invalid/placeholder).</summary>
    None = 0,

    /// <summary>
    /// Primary weapon slot.
    /// Can hold 1-handed or 2-handed weapons.
    /// If 2-handed weapon equipped, Shield slot is blocked.
    /// </summary>
    Weapon = 1,

    /// <summary>
    /// Shield slot (defensive item).
    /// Blocked if a 2-handed weapon is equipped.
    /// </summary>
    Shield = 2,

    /// <summary>Head protection (helmets, hats, circlets).</summary>
    Helmet = 3,

    /// <summary>Hand protection (gloves, gauntlets).</summary>
    Gloves = 4,

    /// <summary>Chest protection (armor, robes, tunics).</summary>
    Armor = 5,

    /// <summary>Leg protection (pants, greaves).</summary>
    Pants = 6,

    /// <summary>Foot protection (boots, shoes).</summary>
    Boots = 7,

    /// <summary>
    /// Magical monster core slot.
    /// Provides passive bonuses and active abilities (Use/Consume).
    /// </summary>
    Core = 8
}
