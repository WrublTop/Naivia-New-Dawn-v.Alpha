using C__Programming_Project.GameSystems.Entities;
using C__Programming_Project.GameSystems.Mechanics;

namespace C__Programming_Project.GameSystems.Narrative.Engine;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                                     STORY ENGINE                                                                                           ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

internal static class StoryEngine
{
    // ────────────────────────────────────────────────────────── State ──────────────────────────────────────────────────────────────

    private static ScriptedScene? _currentScene;
    private static readonly NarrativeContext _context = new();
    private static DateTime _lastTypewriterUpdate = DateTime.Now;
    private static DateTime _lastTypewriterSound = DateTime.MinValue;
    private static int _storyProgress = 0;
    private static readonly Random _typewriterRng = new();

    // Dynamic throttle for natural rhythm variation
    private static int _currentSoundThrottle = GameConfiguration.TYPEWRITER_SOUND_THROTTLE_MS;
    private static char _lastTypedChar = '\0';

    // Public state
    public static string CurrentLocation { get; private set; } = "UNKNOWN";
    public static int StoryProgress => _storyProgress;
    public static ScriptedScene? CurrentScene => _currentScene;

    public static bool IsTypewriting =>
        _context.TypewriterCharIndex < TextWrapper.GetTotalVisibleChars([.. _context.DisplayLines]);

    public static bool IsAwaitingChoice => _context.AwaitingInput;

    public static bool IsDualStreamActive => _context.DualStream.IsActive;

    public static DualStreamContext GetDualStreamContext() => _context.DualStream;

    /// <summary>
    /// Called after a dual stream completes to resume executing
    /// any remaining actions in the current scene (e.g., post-stream narration, Continue).
    /// </summary>
    public static void ResumeDualStreamScene()
    {
        if (_currentScene == null) return;
        _context.DualStream.IsActive = false;
        _context.TypewriterCharIndex = TextWrapper.GetTotalVisibleChars([.. _context.DisplayLines]);
        _currentScene.ResumeExecution(_context);
    }

    // Use Settings value for dynamic text speed control
    public static int TypewriterDelayMs => Settings.TypewriterDelayMs;

    // ──────────────────────────────────────────────────────── Scene Management ─────────────────────────────────────────────────────

    public static bool LoadScene(string sceneId)
    {
        var scene = SceneRegistry.GetScene(sceneId);
        if (scene == null) return false;

        // Capture pending feedback from previous scene (skill results, etc.)
        var carryOverFeedback = _context.PendingFeedback.ToArray();

        _currentScene = scene;
        CurrentLocation = scene.Location;

        // Reset context for new scene
        _context.ClearDisplay();
        _context.SelectedChoice = null;
        _context.AwaitingInput = false;
        _context.TypewriterCharIndex = 0;
        _lastTypewriterUpdate = DateTime.Now;
        _lastTypewriterSound = DateTime.Now; // Prevent leftover sounds from firing on scene load

        // Fix: Set ContentWidth before executing scene to ensure proper text wrapping
        var narrativeBounds = ScreenLayout.GetRegion(Region.Narrative);
        _context.ContentWidth = Math.Max(20, narrativeBounds.Width - 2);

        // Re-apply carry-over feedback at the top of the scene output
        if (carryOverFeedback.Length > 0)
        {
            _context.DisplayLines.AddRange(carryOverFeedback);
            _context.DisplayLines.Add("");
        }

        scene.Reset();
        scene.ExecuteAll(_context);
        return true;
    }

    // ──────────────────────────────────────────────────────── Text Generation ──────────────────────────────────────────────────────

    public static string[] GetNarrativeText(int contentWidth)
    {
        if (_currentScene == null) return ["[dim]No active scene.[/]"];

        if (_context.ContentWidth != contentWidth)
            _context.ContentWidth = contentWidth;

        UpdateTypewriter();

        return TextWrapper.GetPartialText([.. _context.DisplayLines], _context.TypewriterCharIndex);
    }

    private static void UpdateTypewriter()
    {
        var now = DateTime.Now;
        if ((now - _lastTypewriterUpdate).TotalMilliseconds >= TypewriterDelayMs && IsTypewriting)
        {
            int totalChars = TextWrapper.GetTotalVisibleChars([.. _context.DisplayLines]);
            int previousIndex = _context.TypewriterCharIndex;
            _context.TypewriterCharIndex = Math.Min(_context.TypewriterCharIndex + 1, totalChars);
            _lastTypewriterUpdate = now;

            // Get the character that was just revealed
            _lastTypedChar = GetCharAtIndex(previousIndex);

            // Natural typewriter sound with variations
            PlayNaturalTypewriterSound(now, _lastTypedChar);
        }
    }

    private static char GetCharAtIndex(int index)
    {
        int count = 0;
        foreach (var line in _context.DisplayLines)
        {
            int lineVisibleLen = TextWrapper.GetVisibleLength(line);
            if (count + lineVisibleLen > index)
            {
                // Character is in this line - extract visible chars only
                int localIndex = index - count;
                int visibleCount = 0;
                bool inTag = false;
                for (int i = 0; i < line.Length; i++)
                {
                    char c = line[i];

                    // Handle escaped brackets: [[ → visible [, ]] → visible ]
                    if (c == '[' && i + 1 < line.Length && line[i + 1] == '[')
                    {
                        if (visibleCount == localIndex) return '[';
                        visibleCount++;
                        i++;
                        continue;
                    }
                    if (c == ']' && i + 1 < line.Length && line[i + 1] == ']')
                    {
                        if (visibleCount == localIndex) return ']';
                        visibleCount++;
                        i++;
                        continue;
                    }

                    if (c == '[') inTag = true;
                    else if (c == ']') inTag = false;
                    else if (!inTag)
                    {
                        if (visibleCount == localIndex) return c;
                        visibleCount++;
                    }
                }
            }
            count += lineVisibleLen;
        }
        return ' ';
    }

    private static void PlayNaturalTypewriterSound(DateTime now, char currentChar)
    {
        // Check if typewriter sound is enabled in Settings
        if (!Settings.TypewriterSoundEnabled) return;

        // Check if enough time has passed (with dynamic throttle)
        if ((now - _lastTypewriterSound).TotalMilliseconds < _currentSoundThrottle) return;

        // Skip sounds on whitespace with configurable probability
        if (char.IsWhiteSpace(currentChar) &&
            _typewriterRng.NextDouble() < GameConfiguration.TYPEWRITER_SPACE_SKIP_CHANCE)
        {
            // Still update throttle for natural pause
            _currentSoundThrottle = GameConfiguration.TYPEWRITER_SOUND_THROTTLE_MS +
                _typewriterRng.Next(-GameConfiguration.TYPEWRITER_TIMING_VARIATION_MS,
                                    GameConfiguration.TYPEWRITER_TIMING_VARIATION_MS + 1);
            return;
        }

        try
        {
            // Pick random sound variation
            string soundPath = GameConfiguration.TYPEWRITER_SOUND_PATHS[
                _typewriterRng.Next(GameConfiguration.TYPEWRITER_SOUND_PATHS.Length)
            ];

            // Calculate pitch with variation
            int basePitch = GameConfiguration.TYPEWRITER_PITCH_SHIFT_SEMITONES;
            int pitchVariation = _typewriterRng.Next(-GameConfiguration.TYPEWRITER_PITCH_VARIATION,
                                                      GameConfiguration.TYPEWRITER_PITCH_VARIATION + 1);
            int finalPitch = Math.Max(0, basePitch + pitchVariation);

            // Calculate volume with variation
            float volumeVariation = 1.0f + (float)(_typewriterRng.NextDouble() * 2 - 1) *
                                    GameConfiguration.TYPEWRITER_VOLUME_VARIATION;

            // Check for emphasis (louder click)
            if (_typewriterRng.NextDouble() < GameConfiguration.TYPEWRITER_EMPHASIS_CHANCE)
            {
                volumeVariation *= GameConfiguration.TYPEWRITER_EMPHASIS_MULTIPLIER;
            }

            // Punctuation gets slightly louder clicks (natural emphasis)
            if (char.IsPunctuation(currentChar) && !char.IsWhiteSpace(currentChar))
            {
                volumeVariation *= 1.2f;
            }

            // Play the sound with variations
            AudioManager.PlaySfxWithPitchShift(soundPath, finalPitch, volumeVariation);
            _lastTypewriterSound = now;

            // Set next throttle with random variation for natural rhythm
            _currentSoundThrottle = GameConfiguration.TYPEWRITER_SOUND_THROTTLE_MS +
                _typewriterRng.Next(-GameConfiguration.TYPEWRITER_TIMING_VARIATION_MS,
                                    GameConfiguration.TYPEWRITER_TIMING_VARIATION_MS + 1);
        }
        catch
        {
            // Silent fail - audio is not critical for gameplay
        }
    }

    public static void SkipTypewriter()
    {
        int totalChars = TextWrapper.GetTotalVisibleChars([.. _context.DisplayLines]);
        _context.TypewriterCharIndex = totalChars;
        _lastTypewriterUpdate = DateTime.Now;
    }

    // ──────────────────────────────────────────────────────── Choice Handling ──────────────────────────────────────────────────────

    public static IReadOnlyList<ChoiceOption>? GetCurrentChoices()
    {
        if (_currentScene == null || !_context.AwaitingInput) return null;
        return _currentScene.GetCurrentChoices();
    }

    public static bool SelectChoice(int choiceIndex)
    {
        var choices = GetCurrentChoices();
        if (choices == null || choiceIndex < 0 || choiceIndex >= choices.Count) return false;

        var selected = choices[choiceIndex];

        // Handle Skill Check Logic
        if (selected.SkillCheck != null)
        {
            var player = PlayerCharacter.GetInstance();
            if (player?.Stats != null)
            {
                var check = selected.SkillCheck;
                int statValue = check.Type switch
                {
                    CheckType.Vigor => player.Stats.Vigor,
                    CheckType.Insight => player.Stats.Insight,
                    CheckType.Resolve => player.Stats.Resolve,
                    _ => 10
                };

                int modifier = check.Type == CheckType.Flat ? 0 : player.Stats.GetModifier(statValue);
                var result = DiceService.PerformCheck(modifier, check.DC);

                // Optional feedback (primarily for hidden/passive rolls)
                if (!string.IsNullOrWhiteSpace(check.SuccessMessage) || !string.IsNullOrWhiteSpace(check.FailureMessage))
                {
                    string? msg = result.IsSuccess ? check.SuccessMessage : check.FailureMessage;
                    if (!string.IsNullOrWhiteSpace(msg))
                    {
                        string label = string.IsNullOrWhiteSpace(check.FeedbackLabel)
                            ? string.Empty
                            : $"[bold {Theme.AetheriteActive}][{check.FeedbackLabel}[/]: ";

                        _context.PendingFeedback.Add($"{label}[{Theme.VergiumPale}]{msg}[/]");
                    }
                }
                else if (check.IsHidden || check.IsPassive)
                {
                    // Default lightweight feedback when the player couldn't see the roll
                    string labelText = !string.IsNullOrWhiteSpace(check.FeedbackLabel)
                        ? check.FeedbackLabel!
                        : check.Type.ToString();

                    string outcomeText = result.IsSuccess ? Loc.Get("checks.passed") : Loc.Get("checks.failed");
                    _context.PendingFeedback.Add($"[bold {Theme.AetheriteActive}][{labelText}][/]: [{Theme.VergiumPale}]{outcomeText}[/]");
                }

                // Transition based on result
                string nextId = result.IsSuccess ? check.SuccessSceneId : check.FailureSceneId;

                // Apply selection state
                _context.SelectedChoice = choiceIndex;
                _context.AwaitingInput = false;

                return LoadScene(nextId);
            }
        }

        // Standard transition
        _context.SelectedChoice = choiceIndex;
        _context.AwaitingInput = false;

        if (selected.NextSceneId == "return_to_menu") return false;
        return LoadScene(selected.NextSceneId);
    }

    // ────────────────────────────────────────────────────────── Persistence ────────────────────────────────────────────────────────

    public static void ApplyProgress(int progress)
    {
        _storyProgress = Math.Clamp(progress, 0, 10000);
        // Start from Act 1 Scene 001
        string sceneId = SceneIds.Act1_001;
        LoadScene(sceneId);
    }

    public static void AdvanceProgress() =>
        _storyProgress = Math.Min(_storyProgress + 1, 10000);

    public static void Reset()
    {
        _currentScene = null;
        CurrentLocation = "UNKNOWN";
        _storyProgress = 0;
        _context.ClearDisplay();
        _context.SelectedChoice = null;
        _context.AwaitingInput = false;
        StoryFlags.Clear();
    }

    public static void SetCurrentLocation(string loc) => CurrentLocation = loc;
}
