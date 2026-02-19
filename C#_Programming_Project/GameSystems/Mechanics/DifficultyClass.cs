namespace C__Programming_Project.GameSystems.Mechanics;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                         DIFFICULTY CLASS                                                                                                                   ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Represents the target number (DC) required to succeed in a skill check.
/// Based on the "Atmospheric" naming from documentation.
/// </summary>
public enum DifficultyClass
{
    /// <summary>DC 2: Essentially guaranteed unless a natural 1 occurs.</summary>
    Routine = 2,

    /// <summary>DC 4: Almost impossible to fail unless a natural 1 occurs.</summary>
    Effortless = 4,

    /// <summary>DC 6: Trivial task, almost impossible to fail.</summary>
    Trivial = 6,

    /// <summary>DC 8: Unwavering - Basic task.</summary>
    Unwavering = 8,

    /// <summary>DC 10: Confident - Standard difficulty.</summary>
    Confident = 10,

    /// <summary>DC 12: Hesitant - Challenging.</summary>
    Hesitant = 12,

    /// <summary>DC 14: Against Reason - Difficult.</summary>
    AgainstReason = 14,

    /// <summary>DC 16: Desperate - Very difficult.</summary>
    Desperate = 16,

    /// <summary>DC 18: Madness Edge - Extremely difficult.</summary>
    MadnessEdge = 18,

    /// <summary>DC 20: Beyond Possible - Legendary difficulty.</summary>
    BeyondPossible = 20
}
