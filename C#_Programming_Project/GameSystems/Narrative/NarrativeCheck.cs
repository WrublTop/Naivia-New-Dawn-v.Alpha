using C__Programming_Project.GameSystems.Mechanics;

namespace C__Programming_Project.GameSystems.Narrative;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                             NARRATIVE CHECK                                                                                                ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

public enum CheckType
{
    Vigor,
    Insight,
    Resolve,
    Flat // E.g. luck check without modifiers
}

/// <summary>
/// Defines a skill check attached to a dialogue choice.
/// </summary>
public sealed class NarrativeCheck
{
    public CheckType Type { get; set; }
    public DifficultyClass DC { get; set; }

    /// <summary>If true, player doesn't see DC.</summary>
    public bool IsHidden { get; set; }

    /// <summary>If true, performed automatically (no roll UI).</summary>
    public bool IsPassive { get; set; }

    /// <summary>
    /// Optional label/tag included in feedback messages (e.g. "Insight").
    /// If null/empty, no label is shown.
    /// </summary>
    public string? FeedbackLabel { get; set; }

    /// <summary>Optional message shown when the check succeeds.</summary>
    public string? SuccessMessage { get; set; }

    /// <summary>Optional message shown when the check fails.</summary>
    public string? FailureMessage { get; set; }

    /// <summary>ID of the scene to jump to on Success.</summary>
    public string SuccessSceneId { get; set; } = string.Empty;

    /// <summary>ID of the scene to jump to on Failure.</summary>
    public string FailureSceneId { get; set; } = string.Empty;

    public NarrativeCheck(CheckType type, DifficultyClass dc, string successId, string failId)
    {
        Type = type;
        DC = dc;
        SuccessSceneId = successId;
        FailureSceneId = failId;
    }
}
