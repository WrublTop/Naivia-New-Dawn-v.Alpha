namespace C__Programming_Project.GameSystems.Equipment;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                          HANDED TYPE                                                                                                                       ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Defines how many hands are required to wield a weapon.
/// Used to enforce equipment slot validation rules (2H weapons block shield slot).
/// </summary>
public enum HandedType
{
    /// <summary>Not a weapon or doesn't require hands (armor, accessories).</summary>
    None = 0,

    /// <summary>
    /// One-handed weapon.
    /// Allows shield to be equipped in Shield slot.
    /// Examples: Daggers, short swords, wands.
    /// </summary>
    OneHanded = 1,

    /// <summary>
    /// Two-handed weapon.
    /// Blocks Shield slot when equipped.
    /// Examples: Greatswords, bows, staves.
    /// </summary>
    TwoHanded = 2
}
