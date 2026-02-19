namespace C__Programming_Project.GameSystems.Mechanics;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                            ROLL RESULT                                                                                                                     ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

public enum RollOutcome
{
    CriticalFailure, // Natural 1
    Failure,         // Total < DC
    Success,         // Total >= DC
    CriticalSuccess  // Natural 20
}

/// <summary>
/// Encapsulates the result of a d20 skill check.
/// Contains all data needed for narrative resolution and UI display.
/// </summary>
public sealed class RollResult
{
    /// <summary>The raw value rolled on the d20 (1-20).</summary>
    public int RawRoll { get; }

    /// <summary>Total modifiers applied (Stat + Equip + Knowledge).</summary>
    public int TotalModifiers { get; }

    /// <summary>The target difficulty class.</summary>
    public int TargetDC { get; }

    /// <summary>Final calculated value (Raw + Modifiers).</summary>
    public int FinalValue => RawRoll + TotalModifiers;

    /// <summary>The outcome of the roll (Success/Fail/Crit).</summary>
    public RollOutcome Outcome { get; }

    /// <summary>Is this a successful result?</summary>
    public bool IsSuccess => Outcome == RollOutcome.Success || Outcome == RollOutcome.CriticalSuccess;

    public RollResult(int rawRoll, int modifiers, int dc)
    {
        RawRoll = rawRoll;
        TotalModifiers = modifiers;
        TargetDC = dc;

        if (rawRoll == 1)
        {
            Outcome = RollOutcome.CriticalFailure;
        }
        else if (rawRoll == 20)
        {
            Outcome = RollOutcome.CriticalSuccess;
        }
        else
        {
            Outcome = (RawRoll + modifiers) >= dc ? RollOutcome.Success : RollOutcome.Failure;
        }
    }

    public override string ToString()
    {
        string sign = TotalModifiers >= 0 ? "+" : "";
        return $"[{Outcome}] Rolled {RawRoll} {sign}{TotalModifiers} = {FinalValue} vs DC {TargetDC}";
    }
}
