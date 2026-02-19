namespace C__Programming_Project.GameSystems.Narrative.Engine;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                                DUAL STREAM CONTEXT                                                                                         ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Manages the state of a dual-stream narrative moment where two text streams
/// type simultaneously and the player must choose which to focus on.
/// </summary>
internal class DualStreamContext
{
    // ────────────────────────────────────────────────────────── State ──────────────────────────────────────────────────────────────

    public bool IsActive { get; set; }
    public float Opacity { get; set; } = 1.0f;
    public DualStreamAnimationState AnimationState { get; set; } = DualStreamAnimationState.Active;
    public float OpeningProgress { get; set; }
    public int DividerPosition { get; set; }
    public StreamFocus CurrentFocus { get; set; } = StreamFocus.None;
    public DateTime FocusStartTime { get; set; } = DateTime.MinValue;
    public DateTime LastSwitchTime { get; set; } = DateTime.MinValue;
    public bool IsFrozen { get; set; }

    // ────────────────────────────────────────────────────────── Timing Constants ──────────────────────────────────────────────────────────────

    public const int CooldownMs = 1000;

    public const int MomentumTier2ThresholdMs = 5000;
    public const int MomentumTier3ThresholdMs = 10000;

    public const int Tier1SpeedMs = 20;
    public const int Tier2SpeedMs = 30;
    public const int Tier3SpeedMs = 40;

    // ────────────────────────────────────────────────────────── Choices ──────────────────────────────────────────────────────────────

    public List<ChoiceOption> Choices { get; } = [];
    public int SelectedChoiceIndex { get; set; }

    // ────────────────────────────────────────────────────────── Stream Content ──────────────────────────────────────────────────────────────

    /// <summary>Primary stream (Narrator/External) lines.</summary>
    public List<string> PrimaryLines { get; } = [];

    /// <summary>Secondary stream (Matron/Internal) lines.</summary>
    public List<string> SecondaryLines { get; } = [];

    public int PrimaryCharIndex { get; set; }
    public int SecondaryCharIndex { get; set; }

    /// <summary>Character index where Primary stream became visible (mid-sentence join).</summary>
    public int PrimaryVisibleFromChar { get; set; }

    /// <summary>Character index where Secondary stream became visible (mid-sentence join).</summary>
    public int SecondaryVisibleFromChar { get; set; }

    // ────────────────────────────────────────────────────────── Tracking ──────────────────────────────────────────────────────────────

    public HashSet<int> PrimaryLinesRead { get; } = [];
    public HashSet<int> SecondaryLinesRead { get; } = [];

    // ────────────────────────────────────────────────────────── Methods ──────────────────────────────────────────────────────────────

    /// <summary>
    /// Gets the current momentum tier based on how long player has been focused.
    /// </summary>
    public int GetCurrentMomentumTier()
    {
        if (CurrentFocus == StreamFocus.None)
            return 1;

        var focusDuration = (DateTime.Now - FocusStartTime).TotalMilliseconds;

        if (focusDuration >= MomentumTier3ThresholdMs)
            return 3;
        if (focusDuration >= MomentumTier2ThresholdMs)
            return 2;
        return 1;
    }

    /// <summary>
    /// Gets typewriter speed based on current momentum tier.
    /// </summary>
    public int GetCurrentTypewriterSpeedMs()
    {
        return GetCurrentMomentumTier() switch
        {
            3 => Tier3SpeedMs,
            2 => Tier2SpeedMs,
            _ => Tier1SpeedMs
        };
    }

    /// <summary>
    /// Checks if cooldown period has passed since last switch.
    /// </summary>
    public bool IsCooldownComplete()
    {
        return (DateTime.Now - LastSwitchTime).TotalMilliseconds >= CooldownMs;
    }

    /// <summary>
    /// Switches focus to a new stream, resetting momentum.
    /// Sets VisibleFromChar so player joins mid-sentence.
    /// </summary>
    public void SwitchFocus(StreamFocus newFocus)
    {
        if (newFocus == CurrentFocus)
            return;

        if (newFocus == StreamFocus.Primary)
        {
            PrimaryVisibleFromChar = PrimaryCharIndex;
        }
        else if (newFocus == StreamFocus.Secondary)
        {
            SecondaryVisibleFromChar = SecondaryCharIndex;
        }

        CurrentFocus = newFocus;
        FocusStartTime = DateTime.Now;
        LastSwitchTime = DateTime.Now;
    }

    /// <summary>
    /// Resets the context for a new dual stream moment.
    /// </summary>
    public void Reset()
    {
        IsActive = false;
        AnimationState = DualStreamAnimationState.None;
        OpeningProgress = 0f;
        DividerPosition = 0;
        IsFrozen = false;
        Opacity = 1.0f;

        CurrentFocus = StreamFocus.None;
        FocusStartTime = DateTime.MinValue;
        LastSwitchTime = DateTime.MinValue;

        PrimaryLines.Clear();
        SecondaryLines.Clear();
        PrimaryCharIndex = 0;
        SecondaryCharIndex = 0;
        PrimaryVisibleFromChar = 0;
        SecondaryVisibleFromChar = 0;

        PrimaryLinesRead.Clear();
        SecondaryLinesRead.Clear();
    }
}

/// <summary>
/// Which stream the player is currently focusing on.
/// </summary>
internal enum StreamFocus
{
    None,
    Primary,
    Secondary
}

/// <summary>
/// Lifecycle state of the dual stream animation.
/// </summary>
internal enum DualStreamAnimationState
{
    None,
    Opening,
    Active,
    Closing
}
