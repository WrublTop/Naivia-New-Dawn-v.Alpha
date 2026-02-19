namespace C__Programming_Project.GameSystems.Entities;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                              QUEST                                                                                                                         ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Represents a quest or objective in the game.
/// Quests can grant XP rewards when completed (v0.3b feature).
/// </summary>
public sealed class Quest
{
    // ────────────────────────────────────────────────────────── Properties ────────────────────────────────────────────────────────────

    /// <summary>Quest title displayed in the UI.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Quest description or objective details.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Whether the quest has been completed.</summary>
    public bool IsComplete { get; set; }

    /// <summary>
    /// XP reward granted to each party member upon quest completion.
    /// Per DEVELOPMENT_PLAN v0.3b Section 4.2, default is 50 XP.
    /// </summary>
    public int XPReward { get; set; } = 50;

    // ────────────────────────────────────────────────────────── Constructors ──────────────────────────────────────────────────────────

    /// <summary>
    /// Parameterless constructor for YAML deserialization.
    /// </summary>
    public Quest() { }

    /// <summary>
    /// Standard constructor with validation.
    /// </summary>
    public Quest(string title, string description, int xpReward = 50)
    {
        Title = title ?? throw new ArgumentNullException(nameof(title));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        XPReward = Math.Max(0, xpReward);
        IsComplete = false;
    }

    // ───────────────────────────────────────────────────────── Quest Methods ──────────────────────────────────────────────────────────

    /// <summary>
    /// Marks the quest as complete.
    /// </summary>
    public void MarkComplete()
    {
        IsComplete = true;
    }
}
