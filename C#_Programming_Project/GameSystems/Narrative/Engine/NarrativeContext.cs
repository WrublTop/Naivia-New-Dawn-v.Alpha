namespace C__Programming_Project.GameSystems.Narrative.Engine;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                             NARRATIVE CONTEXT                                                                                              ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Runtime context for narrative execution.
/// Holds the state of the current "frame" of the story (text buffer, input state).
/// </summary>
internal class NarrativeContext
{
    public int ContentWidth { get; set; } = 60;
    public List<string> DisplayLines { get; } = [];
    public int TypewriterCharIndex { get; set; }
    public bool AwaitingInput { get; set; }
    public int? SelectedChoice { get; set; }
    public string? CurrentSpeaker { get; set; }

    /// <summary>
    /// Context for dual stream narrative moments.
    /// </summary>
    public DualStreamContext DualStream { get; } = new();

    /// <summary>
    /// Feedback lines (e.g., passive check results) that should be shown at the top of the next scene.
    /// </summary>
    public List<string> PendingFeedback { get; } = [];

    public void ClearDisplay()
    {
        DisplayLines.Clear();
        TypewriterCharIndex = 0;
        CurrentSpeaker = null;
        PendingFeedback.Clear();
    }
}
