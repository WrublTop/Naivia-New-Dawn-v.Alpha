using C__Programming_Project.GameSystems.Entities;

namespace C__Programming_Project.GameSystems.Narrative.Engine.Actions;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                             STANDARD ACTIONS                                                                                               ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

internal class NarratorAction(string text, string? color = null) : INarrativeAction
{
    private bool _executed;

    public bool Execute(NarrativeContext context)
    {
        if (!_executed)
        {
            _executed = true;
            context.CurrentSpeaker = null;
            // Wrap text and add to context
            foreach (var line in TextWrapper.Wrap(text, context.ContentWidth - 4))
            {
                // USE THEME: Narrator text = warm Ember (salmon)
                string c = color ?? Theme.EmberText;
                context.DisplayLines.Add($"  [{c}]{line}[/]");
            }
        }
        return true;
    }

    public void Reset() => _executed = false;
}

/// <summary>
/// Represents internal thoughts - displayed in italic style.
/// </summary>
internal class ThoughtAction(string text, string? color = null) : INarrativeAction
{
    private bool _executed;

    public bool Execute(NarrativeContext context)
    {
        if (!_executed)
        {
            _executed = true;
            context.CurrentSpeaker = null;
            // Wrap text and add to context with italic formatting
            foreach (var line in TextWrapper.Wrap(text, context.ContentWidth - 6))
            {
                // USE THEME: Thoughts = dim Ember with italic, slightly indented
                string c = color ?? Theme.EmberMuted;
                context.DisplayLines.Add($"    [italic {c}]{line}[/]");
            }
        }
        return true;
    }

    public void Reset() => _executed = false;
}

internal class CharacterAction(string speaker, string text, string? speakerColor = null, string? textColor = null) : INarrativeAction
{
    private bool _executed;

    public bool Execute(NarrativeContext context)
    {
        if (!_executed)
        {
            _executed = true;
            context.CurrentSpeaker = speaker;
            // USE THEME: Speaker name = bright Ember (cream), dialogue = warm Ember
            context.DisplayLines.Add($"  [{speakerColor ?? Theme.EmberGlow}]{speaker}:[/]");

            var lines = TextWrapper.Wrap(text, context.ContentWidth - 6);
            for (int i = 0; i < lines.Count; i++)
            {
                bool isFirst = i == 0;
                bool isLast = i == lines.Count - 1;

                string line = lines[i];
                string prefix = isFirst ? "\"" : "";
                string suffix = isLast ? "\"" : "";

                context.DisplayLines.Add($"    [{textColor ?? Theme.EmberText}]{prefix}{line}{suffix}[/]");
            }
        }
        return true;
    }

    public void Reset() => _executed = false;
}

internal class PauseAction(int lines = 1) : INarrativeAction
{
    public bool Execute(NarrativeContext context)
    {
        for (int i = 0; i < lines; i++) context.DisplayLines.Add("");
        return true;
    }
    public void Reset() { }
}

internal class ShakeAction(int intensity, int durationMs) : INarrativeAction
{
    private bool _executed;
    public bool Execute(NarrativeContext context)
    {
        if (!_executed) { _executed = true; ScreenEffects.Shake(intensity, durationMs); }
        return true;
    }
    public void Reset() => _executed = false;
}

internal class AudioAction(string path, bool isMusic) : INarrativeAction
{
    private bool _executed;
    public bool Execute(NarrativeContext context)
    {
        if (!_executed)
        {
            _executed = true;
            if (isMusic) AudioManager.StartPlaylist(Path.GetDirectoryName(path) ?? ""); // Simplified
            else AudioManager.PlaySfx(path);
        }
        return true;
    }
    public void Reset() => _executed = false;
}

// Wrapper aliases for builders
internal class SfxAction(string path) : AudioAction(path, false) { }
internal class MusicAction(string path) : AudioAction(path, true) { }

internal class SetFlagAction(string flag, bool value) : INarrativeAction
{
    private bool _executed;
    public bool Execute(NarrativeContext context)
    {
        if (!_executed) { _executed = true; StoryFlags.Set(flag, value); }
        return true;
    }
    public void Reset() => _executed = false;
}

internal class AwardXPAction(int amount) : INarrativeAction
{
    private bool _executed;
    public bool Execute(NarrativeContext context)
    {
        if (!_executed)
        {
            _executed = true;
            PlayerCharacter.GetInstance()?.AddExperience(amount);
        }
        return true;
    }
    public void Reset() => _executed = false;
}
