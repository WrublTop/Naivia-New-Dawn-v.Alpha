namespace C__Programming_Project.GameSystems.Narrative.Engine.Actions;

using C__Programming_Project.GameSystems.Narrative.Engine;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                          DUAL STREAM ACTION                                                                                                ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Action that initiates a dual-stream narrative moment.
/// </summary>
internal class DualStreamAction(string primaryText, string secondaryText, List<ChoiceOption>? choices = null) : INarrativeAction
{
    private bool _executed;
    private readonly List<ChoiceOption> _choices = choices ?? [];

    // ────────────────────────────────────────────────────────── Stream Content ──────────────────────────────────────────────────────────────

    /// <summary>Primary stream (Narrator/External) lines.</summary>
    public List<string> PrimaryLines { get; } = [];

    /// <summary>Secondary stream (Internal/Thought) lines.</summary>
    public List<string> SecondaryLines { get; } = [];

    public bool Execute(NarrativeContext context)
    {
        if (_executed) return true;

        context.DualStream.Reset();
        context.DualStream.IsActive = true;
        context.DualStream.AnimationState = DualStreamAnimationState.Opening;
        context.DualStream.OpeningProgress = 0f;

        context.DualStream.Choices.Clear();
        context.DualStream.Choices.AddRange(_choices);

        const int fixedPanelWidth = 46;

        context.DualStream.PrimaryLines.AddRange(
            TextWrapper.Wrap(primaryText, fixedPanelWidth));
        context.DualStream.SecondaryLines.AddRange(
            TextWrapper.Wrap(secondaryText, fixedPanelWidth));

        _executed = true;
        return false;
    }

    public void Reset()
    {
        _executed = false;
    }
}
