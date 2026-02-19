using C__Programming_Project.GameSystems.Narrative.Engine.Actions;

namespace C__Programming_Project.GameSystems.Narrative.Engine;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                                  FLUENT BUILDERS                                                                                           ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

internal class CharacterBuilder(ScriptedScene scene, string name, string? nameColor = null)
{
    public ScriptedScene Say(string text, string? textColor = null)
    {
        scene.AddAction(new CharacterAction(name, text, nameColor, textColor));
        return scene;
    }
}

internal class EffectBuilder(ScriptedScene scene)
{
    public ScriptedScene Shake(int intensity = 15, int durationMs = 500)
    {
        scene.AddAction(new ShakeAction(intensity, durationMs));
        return scene;
    }
}

internal class AudioBuilder(ScriptedScene scene)
{
    public ScriptedScene Sfx(string filePath)
    {
        scene.AddAction(new SfxAction(filePath));
        return scene;
    }

    public ScriptedScene Music(string filePath)
    {
        scene.AddAction(new MusicAction(filePath));
        return scene;
    }
}

internal class ChoiceBuilder
{
    private readonly ScriptedScene _scene;
    private readonly List<ChoiceOption> _choices = new();
    private readonly bool _isContinue;
    private bool _built = false;

    public ChoiceBuilder(ScriptedScene scene, bool isContinue = false)
    {
        _scene = scene;
        _isContinue = isContinue;
    }

    public ChoiceBuilder Add(string text, string nextSceneId, string? requiresFlag = null, string? description = null, NarrativeCheck? check = null)
    {
        _choices.Add(new ChoiceOption(text, nextSceneId, requiresFlag, description, check));

        // If this is a simple "Continue" shortcut, build immediately
        if (_isContinue) Done();

        return this;
    }

    public ScriptedScene Done()
    {
        if (!_built)
        {
            _scene.AddAction(new ChoiceAction(_choices, _isContinue));
            _built = true;
        }
        return _scene;
    }
}
