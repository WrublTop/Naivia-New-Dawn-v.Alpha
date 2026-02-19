namespace C__Programming_Project.GameSystems.Stats;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                        STATS PROVIDER INTERFACE                                                                                                             ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Defines a contract for objects that provide character statistics.
/// This interface enables polymorphism, mocking for tests, and decoupling stat consumers from CharacterStats.
/// </summary>
public interface IStatsProvider
{
    /// <summary>Character level (1-50).</summary>
    int Level { get; }

    /// <summary>Current experience points.</summary>
    int Experience { get; }

    /// <summary>Maximum HP.</summary>
    int MaxHP { get; }

    /// <summary>Current HP (0 to MaxHP).</summary>
    int CurrentHP { get; }

    /// <summary>Physical health, strength, endurance, reflexes.</summary>
    int Vigor { get; }

    /// <summary>Knowledge, analysis, perception, pattern recognition.</summary>
    int Insight { get; }

    /// <summary>Mental resistance, willpower, composure.</summary>
    int Resolve { get; }

    /// <summary>Returns true if character is alive (CurrentHP > 0).</summary>
    bool IsAlive { get; }

    /// <summary>Returns true if character is injured (CurrentHP <= 50% of MaxHP).</summary>
    bool IsInjured { get; }

    /// <summary>XP required to reach next level.</summary>
    int XPToNextLevel { get; }

    /// <summary>
    /// Calculates the d20 modifier for a given stat value based on the fixed progression table.
    /// 1-2: -2, 3-4: -1, 5-6: 0, 7-8: +1, 9-10: +2, 11-12: +3, 13-14: +4.
    /// </summary>
    int GetModifier(int statValue);

    /// <summary>
    /// Gets the current narrative health state.
    /// </summary>
    HealthState GetHealthState();
}

public enum HealthState
{
    Intact,      // 100-85%
    Scratched,   // 84-65%
    Injured,     // 64-45%
    Wounded,     // 44-25%
    Critical,    // 24-10%
    Dying,       // 9-1%
    Dead         // 0%
}
