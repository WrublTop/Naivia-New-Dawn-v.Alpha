using C__Programming_Project.GameSystems.Mechanics;
using C__Programming_Project.GameSystems.Narrative.Engine.Actions;

namespace C__Programming_Project.GameSystems.Narrative.Engine;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                          CONDITIONAL CHECK BUILDER                                                                                         ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

internal sealed class ConditionalCheckBuilder
{
    private readonly ScriptedScene _scene;
    private readonly ConditionalTextKind _kind;
    private readonly string _text;

    private CheckType? _type;

    internal ConditionalCheckBuilder(ScriptedScene scene, ConditionalTextKind kind, string text)
    {
        _scene = scene;
        _kind = kind;
        _text = text;
    }

    // Stat selectors
    public ConditionalCheckBuilder Vigor { get { _type = CheckType.Vigor; return this; } }
    public ConditionalCheckBuilder Insight { get { _type = CheckType.Insight; return this; } }
    public ConditionalCheckBuilder Resolve { get { _type = CheckType.Resolve; return this; } }

    // DC selectors (writer-friendly aliases)
    public ScriptedScene DC2 => Add(DifficultyClass.Routine);
    public ScriptedScene DC4 => Add(DifficultyClass.Effortless);
    public ScriptedScene DC6 => Add(DifficultyClass.Trivial);
    public ScriptedScene DC8 => Add(DifficultyClass.Unwavering);
    public ScriptedScene DC10 => Add(DifficultyClass.Confident);
    public ScriptedScene DC12 => Add(DifficultyClass.Hesitant);
    public ScriptedScene DC14 => Add(DifficultyClass.AgainstReason);
    public ScriptedScene DC16 => Add(DifficultyClass.Desperate);
    public ScriptedScene DC18 => Add(DifficultyClass.MadnessEdge);
    public ScriptedScene DC20 => Add(DifficultyClass.BeyondPossible);

    // DC name aliases (optional, but keeps this discoverable)
    public ScriptedScene Routine => Add(DifficultyClass.Routine);
    public ScriptedScene Effortless => Add(DifficultyClass.Effortless);
    public ScriptedScene Trivial => Add(DifficultyClass.Trivial);
    public ScriptedScene Unwavering => Add(DifficultyClass.Unwavering);
    public ScriptedScene Confident => Add(DifficultyClass.Confident);
    public ScriptedScene Hesitant => Add(DifficultyClass.Hesitant);
    public ScriptedScene AgainstReason => Add(DifficultyClass.AgainstReason);
    public ScriptedScene Desperate => Add(DifficultyClass.Desperate);
    public ScriptedScene MadnessEdge => Add(DifficultyClass.MadnessEdge);
    public ScriptedScene BeyondPossible => Add(DifficultyClass.BeyondPossible);

    private ScriptedScene Add(DifficultyClass dc)
    {
        var type = _type ?? CheckType.Insight;
        _scene.AddAction(new ConditionalTextAction(_kind, _text, type, dc));
        return _scene;
    }
}
