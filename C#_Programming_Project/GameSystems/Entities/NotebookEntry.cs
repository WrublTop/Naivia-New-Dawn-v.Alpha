namespace C__Programming_Project.GameSystems.Entities;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                         NOTEBOOK ENTRY                                                                                                                     ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Represents a lore entry or note in the player's notebook.
/// Used for tracking story clues, monster weaknesses, and world-building information.
/// </summary>
public sealed class NotebookEntry
{
    // ────────────────────────────────────────────────────────── Properties ────────────────────────────────────────────────────────────

    /// <summary>Entry title (e.g., "Forest Wolves", "Cathedral City").</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Entry content or description.</summary>
    public string Description { get; set; } = string.Empty;

    // ────────────────────────────────────────────────────────── Constructors ──────────────────────────────────────────────────────────

    /// <summary>
    /// Parameterless constructor for YAML deserialization.
    /// </summary>
    public NotebookEntry() { }

    /// <summary>
    /// Standard constructor.
    /// </summary>
    public NotebookEntry(string title, string description)
    {
        Title = title ?? string.Empty;
        Description = description ?? string.Empty;
    }
}
