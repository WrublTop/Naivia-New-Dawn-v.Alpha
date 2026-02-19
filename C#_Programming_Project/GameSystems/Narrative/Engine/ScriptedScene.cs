using C__Programming_Project.GameSystems.Mechanics;
using C__Programming_Project.GameSystems.Narrative.Engine.Actions;

namespace C__Programming_Project.GameSystems.Narrative.Engine;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                             SCRIPTED SCENE                                                                                                 ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Represents a single unit of narrative content.
/// Constructed using a Fluent API for readability.
/// </summary>
internal class ScriptedScene
{
    public string Id { get; }
    public string Location { get; }

    private readonly List<INarrativeAction> _actions = [];
    private int _executionIndex;

    // Builders for Fluent API syntax
    public EffectBuilder Effect { get; }
    public AudioBuilder Audio { get; }

    public ScriptedScene(string id, string location)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Location = location ?? "UNKNOWN";
        Effect = new EffectBuilder(this);
        Audio = new AudioBuilder(this);
    }

    // ────────────────────────────────────────────────────────── Fluent API ────────────────────────────────────────────────────────────

    /// <summary>Adds a line of narrator text.</summary>
    public ScriptedScene Narrator(string text)
    {
        _actions.Add(new NarratorAction(text));
        return this;
    }

    /// <summary>Alias for Narrator().</summary>
    public ScriptedScene Say(string text) => Narrator(text);

    /// <summary>Adds internal thoughts displayed in italic style.</summary>
    /// <param name="text">The thought text to display in italics.</param>
    public ScriptedScene Thought(string text)
    {
        _actions.Add(new ThoughtAction(text));
        return this;
    }

    /// <summary>Starts a dialogue line for a specific character.</summary>
    public CharacterBuilder Speaker(string name, string? color = null) => new(this, name, color);

    /// <summary>Adds a pause (blank lines).</summary>
    public ScriptedScene Pause(int lines = 1)
    {
        _actions.Add(new PauseAction(lines));
        return this;
    }

    /// <summary>Sets a story flag.</summary>
    public ScriptedScene SetFlag(string flag, bool value = true)
    {
        _actions.Add(new SetFlagAction(flag, value));
        return this;
    }

    /// <summary>Awards XP to the player.</summary>
    public ScriptedScene AwardXP(int amount)
    {
        _actions.Add(new AwardXPAction(amount));
        return this;
    }

    /// <summary>Starts building a choice menu.</summary>
    public ChoiceBuilder Choices() => new(this);

    /// <summary>Adds a single choice option.</summary>
    public ScriptedScene Choice(string text, string nextSceneId, string? requiresFlag = null)
    {
        var builder = new ChoiceBuilder(this);
        builder.Add(text, nextSceneId, requiresFlag);
        builder.Done();
        return this;
    }

    /// <summary>Adds a simplified single choice transition.</summary>
    public ScriptedScene Continue(string nextSceneId)
    {
        var builder = new ChoiceBuilder(this, isContinue: true);
        builder.Add("Continue", nextSceneId);
        return this;
    }

    /// <summary>
    /// Starts a dual-stream narrative moment where two text streams
    /// type simultaneously and player must choose which to focus on.
    /// </summary>
    /// <param name="primary">Text for the primary/narrator stream (hold ←)</param>
    /// <param name="secondary">Text for the secondary/internal stream (hold →)</param>
    public ScriptedScene DualStream(string primary, string secondary)
    {
        _actions.Add(new DualStreamAction(primary, secondary));
        return this;
    }

    /// <summary>Finalizes the scene construction.</summary>
    public ScriptedScene Build() => this;

    // ─────────────────────────────────────────────────────── Internal Logic ───────────────────────────────────────────────────────────

    internal void AddAction(INarrativeAction action) => _actions.Add(action);

    internal void ExecuteAll(NarrativeContext context)
    {
        for (; _executionIndex < _actions.Count; _executionIndex++)
        {
            try
            {
                bool shouldContinue = _actions[_executionIndex].Execute(context);
                if (!shouldContinue)
                {
                    // Pause execution — will resume from this index on next call
                    return;
                }
            }
            catch (Exception ex)
            {
                // Log but don't crash on action execution errors
                System.Diagnostics.Debug.WriteLine($"[ScriptedScene] Action error in '{Id}': {ex.Message}");
                context.DisplayLines.Add($"  [{C__Programming_Project.Theme.VergiumPale}][Scene error - continuing][/]");
            }
        }
    }

    /// <summary>
    /// Resumes execution from where it was paused (e.g., after dual stream completes).
    /// Advances past the blocking action and continues executing remaining actions.
    /// </summary>
    internal void ResumeExecution(NarrativeContext context)
    {
        // Skip past the action that returned false
        _executionIndex++;
        ExecuteAll(context);
    }

    internal void Reset()
    {
        _executionIndex = 0;
        foreach (var action in _actions)
            action.Reset();
    }

    internal IReadOnlyList<ChoiceOption>? GetCurrentChoices()
    {
        // Find the active choice action (usually the last one executed that waits for input)
        return _actions.OfType<ChoiceAction>().FirstOrDefault()?.Choices;
    }

    internal bool IsContinueScene =>
        _actions.OfType<ChoiceAction>().FirstOrDefault()?.IsContinue ?? false;

    /// <summary>
    /// Adds narrator text that is only shown if an invisible skill check succeeds.
    /// </summary>
    public ScriptedScene ConditionalNarrator(CheckType type, DifficultyClass dc, string text)
    {
        _actions.Add(new ConditionalTextAction(ConditionalTextKind.Narrator, text, type, dc));
        return this;
    }

    /// <summary>
    /// Adds a thought that is only shown if an invisible skill check succeeds.
    /// </summary>
    public ScriptedScene ConditionalThought(CheckType type, DifficultyClass dc, string text)
    {
        _actions.Add(new ConditionalTextAction(ConditionalTextKind.Thought, text, type, dc));
        return this;
    }

    /// <summary>Writer-friendly builder: <c>.ConditionalThought("Text").Vigor.DC6</c></summary>
    public ConditionalCheckBuilder ConditionalThought(string text) =>
        new(this, ConditionalTextKind.Thought, text);

    /// <summary>Writer-friendly builder: <c>.ConditionalNarrator("Text").Insight.Confident</c></summary>
    public ConditionalCheckBuilder ConditionalNarrator(string text) =>
        new(this, ConditionalTextKind.Narrator, text);
}
