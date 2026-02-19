namespace C__Programming_Project.GameSystems.Mechanics;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                            DICE SERVICE                                                                                                                    ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Static service for handling d20 skill checks and randomization.
/// Implements the core resolution mechanic: d20 + Modifiers vs DC.
/// </summary>
public static class DiceService
{
    // Use Shared instance to avoid seeding issues and overhead
    private static readonly Random _rng = Random.Shared;

    /// <summary>
    /// Performs a skill check against a Difficulty Class.
    /// </summary>
    /// <param name="totalBonus">Sum of all bonuses (Stat + Equip + Knowledge).</param>
    /// <param name="dc">Target Difficulty Class.</param>
    /// <returns>RollResult object with outcome details.</returns>
    public static RollResult PerformCheck(int totalBonus, DifficultyClass dc)
    {
        return PerformCheck(totalBonus, (int)dc);
    }

    /// <summary>
    /// Performs a skill check against a raw integer DC.
    /// </summary>
    public static RollResult PerformCheck(int totalBonus, int dc)
    {
        int roll = RollD20();
        return new RollResult(roll, totalBonus, dc);
    }

    /// <summary>
    /// Rolls a single d20 (1-20).
    /// </summary>
    public static int RollD20()
    {
        return _rng.Next(1, 21); // 1 to 20 inclusive
    }

    /// <summary>
    /// Rolls a d20 with Advantage (roll 2, take higher).
    /// </summary>
    public static int RollAdvantage()
    {
        int r1 = RollD20();
        int r2 = RollD20();
        return Math.Max(r1, r2);
    }

    /// <summary>
    /// Rolls a d20 with Disadvantage (roll 2, take lower).
    /// </summary>
    public static int RollDisadvantage()
    {
        int r1 = RollD20();
        int r2 = RollD20();
        return Math.Min(r1, r2);
    }

    /// <summary>
    /// Calculates the percentage chance of success for a check.
    /// Formula: (21 - (DC - Modifier)) * 5.
    /// Clamped between 5% (Nat 20 only) and 95% (Nat 1 fail).
    /// </summary>
    public static int CalculateSuccessChance(int totalBonus, int dc)
    {
        int targetRoll = dc - totalBonus;
        int chance = (21 - targetRoll) * 5;
        return Math.Clamp(chance, 5, 95);
    }
}
