using C__Programming_Project.GameSystems.Entities;
using C__Programming_Project.GameSystems.Mechanics;

namespace C__Programming_Project.GameSystems.Narrative.Engine.Actions;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                      CONDITIONAL TEXT ACTION                                                                                               ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

internal enum ConditionalTextKind
{
    Narrator,
    Thought
}

internal sealed class ConditionalTextAction(
    ConditionalTextKind kind,
    string text,
    CheckType type,
    DifficultyClass dc) : INarrativeAction
{
    private bool _executed;

    public bool Execute(NarrativeContext context)
    {
        if (_executed) return true;
        _executed = true;

        if (!TryGetPlayerCheckResult(out var result))
            return true;

        if (!result.IsSuccess)
            return true;

        // Auto-prefix with colored skill label
        string skillColor = type switch
        {
            CheckType.Resolve => Theme.SkillResolve,
            CheckType.Insight => Theme.SkillInsight,
            CheckType.Vigor => Theme.SkillVigor,
            _ => Theme.EmberMuted
        };

        // Strip manual skill labels like "[INSIGHT]", "[VIGOR]", "[RESOLVE]" from text
        // since we auto-prefix with a properly formatted label
        string cleanText = StripManualSkillLabel(text);

        string labeledText = $"[bold {skillColor}][[{type}]][/] {cleanText}";

        switch (kind)
        {
            case ConditionalTextKind.Narrator:
                new NarratorAction(labeledText).Execute(context);
                break;
            case ConditionalTextKind.Thought:
                new ThoughtAction(labeledText).Execute(context);
                break;
        }

        return true;
    }

    /// <summary>
    /// Strips manual skill labels like "[INSIGHT]", "[VIGOR]", "[RESOLVE]" from the start of text.
    /// </summary>
    private static string StripManualSkillLabel(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;

        // Match patterns like "[INSIGHT] ", "[VIGOR] ", "[RESOLVE] " at the start
        string[] labels = ["[INSIGHT]", "[VIGOR]", "[RESOLVE]", "[Insight]", "[Vigor]", "[Resolve]"];
        foreach (var label in labels)
        {
            if (input.StartsWith(label, StringComparison.OrdinalIgnoreCase))
            {
                input = input[label.Length..].TrimStart();
                break;
            }
        }
        return input;
    }

    private bool TryGetPlayerCheckResult(out RollResult result)
    {
        result = default!;

        var player = PlayerCharacter.GetInstance();
        if (player?.Stats == null) return false;

        int statValue = type switch
        {
            CheckType.Vigor => player.Stats.Vigor,
            CheckType.Insight => player.Stats.Insight,
            CheckType.Resolve => player.Stats.Resolve,
            _ => 10
        };

        int modifier = type == CheckType.Flat ? 0 : player.Stats.GetModifier(statValue);
        result = DiceService.PerformCheck(modifier, dc);
        return true;
    }

    public void Reset() => _executed = false;
}
