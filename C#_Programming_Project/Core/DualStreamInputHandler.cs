using C__Programming_Project.GameSystems.Narrative.Engine;

namespace C__Programming_Project;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                        DUAL STREAM INPUT HANDLER                                                                                           ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Handles input for dual-stream narrative moments.
/// Uses key-repeat detection to simulate "hold" behavior in console.
/// </summary>
internal static class DualStreamInputHandler
{
    // ────────────────────────────────────────────────────────── State ──────────────────────────────────────────────────────────────

    private static DateTime _leftLastPressed = DateTime.MinValue;
    private static DateTime _rightLastPressed = DateTime.MinValue;
    private static DateTime _lastRenderUpdate = DateTime.Now;
    private static DateTime _lastTypewriterUpdate = DateTime.Now;
    private static DateTime _lastSoundTime = DateTime.MinValue;
    private static readonly Random _soundRng = new();

    // How long a key is considered "held" after last press (with auto-repeat)
    private const int KeyHoldTimeoutMs = 250;
    private const int RenderIntervalMs = 30;

    // Brief pause before streams start typing, letting the player read the instructions
    private const int PreStreamDelayMs = 2500;

    // ────────────────────────────────────────────────────────── Public API ──────────────────────────────────────────────────────────────

    /// <summary>
    /// Runs the dual stream input loop until both streams complete.
    /// </summary>
    public static DualStreamResult RunDualStream(DualStreamContext context)
    {
        // Reset input state
        _leftLastPressed = DateTime.MinValue;
        _rightLastPressed = DateTime.MinValue;
        _lastTypewriterUpdate = DateTime.Now;
        _lastSoundTime = DateTime.MinValue;
        context.CurrentFocus = StreamFocus.None;

        // SUBTLE SCREEN SHAKE — the mind cracks open
        try { ScreenEffects.Shake(intensity: 4, durationMs: 200); } catch { }

        // ENABLE DUAL STREAM LAYOUT
        ScreenLayout.IsDualStreamMode = true;
        ScreenLayout.DividerX = -1;
        ScreenLayout.DrawLayout();

        // 1. OPENING ANIMATION — slide divider from edge to center
        RunOpeningAnimation(context);

        // 2. INSTRUCTION PAUSE — "Hold ◀ / Hold ▶" hints visible, streams frozen
        context.AnimationState = DualStreamAnimationState.Active;
        context.IsFrozen = true;
        RenderFrame();

        DateTime instructionStart = DateTime.Now;
        bool playerReady = false;
        while (!playerReady)
        {
            if (ConsoleHelper.IsKeyAvailable())
            {
                var keyInfo = ConsoleHelper.SafeReadKey(true);
                if (keyInfo != null)
                {
                    var key = keyInfo.Value.Key;
                    if (key == ConsoleKey.LeftArrow || key == ConsoleKey.RightArrow)
                    {
                        if (key == ConsoleKey.LeftArrow) _leftLastPressed = DateTime.Now;
                        else _rightLastPressed = DateTime.Now;
                        playerReady = true;
                    }
                }
            }

            if ((DateTime.Now - instructionStart).TotalMilliseconds >= PreStreamDelayMs)
                playerReady = true;

            RenderFrame();
            Thread.Sleep(16);
        }

        // 3. MAIN LOOP — both streams type, player holds arrow to focus
        context.IsFrozen = false;
        context.FocusStartTime = DateTime.Now;

        while (!AreBothStreamsComplete(context))
        {
            ProcessAllPendingInput(context);
            UpdateFocus(context);
            AdvanceTypewriters(context);
            RenderFrame();
            Thread.Sleep(5);
        }

        // 4. POST-STREAM PAUSE — let player re-read with focus switching
        context.IsFrozen = true;
        DateTime postPause = DateTime.Now;
        while ((DateTime.Now - postPause).TotalMilliseconds < 1500)
        {
            ProcessAllPendingInput(context);
            UpdateFocus(context);
            RenderFrame();
            Thread.Sleep(16);
        }

        // 5. CLOSING SEQUENCE
        return RunClosingSequence(context);
    }

    // ────────────────────────────────────────────────────────── Phases ──────────────────────────────────────────────────────────────

    private static void RunOpeningAnimation(DualStreamContext context)
    {
        context.AnimationState = DualStreamAnimationState.Opening;
        context.OpeningProgress = 0f;
        context.Opacity = 0f;

        // After enabling IsDualStreamMode with DividerX=-1, RecalculateRegions
        // sets a default center split. Get that center X as our target.
        ScreenLayout.DrawLayout();
        var leftPanel = ScreenLayout.GetRegion(Region.LeftPanel);
        int targetDividerX = leftPanel.X + leftPanel.Width;

        // Start the divider from the right edge of the content area
        int screenW = ConsoleHelper.SafeWindowWidth;
        int startDividerX = Math.Min(screenW - 2, targetDividerX + leftPanel.Width);

        const float DurationMs = 700f;
        DateTime start = DateTime.Now;

        while (context.OpeningProgress < 1.0f)
        {
            float elapsed = (float)(DateTime.Now - start).TotalMilliseconds;
            context.OpeningProgress = Math.Clamp(elapsed / DurationMs, 0f, 1f);

            // SmoothStep easing
            float t = context.OpeningProgress;
            t = t * t * (3f - 2f * t);

            int currentX = (int)(startDividerX + (targetDividerX - startDividerX) * t);
            ScreenLayout.DividerX = currentX;
            context.DividerPosition = currentX;
            context.Opacity = context.OpeningProgress;

            ScreenLayout.DrawLayout();
            RenderFrame();
            Thread.Sleep(16);
        }

        context.OpeningProgress = 1.0f;
        context.Opacity = 1.0f;
        ScreenLayout.DividerX = targetDividerX;
        ScreenLayout.DrawLayout();
        RenderFrame();
    }

    private static DualStreamResult RunClosingSequence(DualStreamContext context)
    {
        context.IsFrozen = true;

        // CHOICE PHASE (if choices exist)
        if (context.Choices.Count > 0)
        {
            context.SelectedChoiceIndex = 0;
            bool decided = false;

            while (ConsoleHelper.IsKeyAvailable()) ConsoleHelper.SafeReadKey(true);

            while (!decided)
            {
                if (ConsoleHelper.IsKeyAvailable())
                {
                    var key = ConsoleHelper.SafeReadKey(true)?.Key;
                    int count = context.Choices.Count;

                    if (key == ConsoleKey.UpArrow || key == ConsoleKey.W)
                        context.SelectedChoiceIndex = (context.SelectedChoiceIndex - 1 + count) % count;
                    else if (key == ConsoleKey.DownArrow || key == ConsoleKey.S)
                        context.SelectedChoiceIndex = (context.SelectedChoiceIndex + 1) % count;
                    else if (key == ConsoleKey.Enter || key == ConsoleKey.Spacebar)
                        decided = true;
                }

                RenderFrame();
                Thread.Sleep(16);
            }
        }

        // CLOSING ANIMATION — fade out
        context.AnimationState = DualStreamAnimationState.Closing;
        const float CloseDurationMs = 600f;
        DateTime closeStart = DateTime.Now;
        while (context.Opacity > 0f)
        {
            float elapsed = (float)(DateTime.Now - closeStart).TotalMilliseconds;
            float t = Math.Clamp(elapsed / CloseDurationMs, 0f, 1f);
            context.Opacity = 1f - (t * t);
            RenderFrame();
            Thread.Sleep(16);
        }

        // SILENCE MOMENT — empty screen with just borders, "returning to yourself"
        ScreenLayout.IsDualStreamMode = false;
        ScreenLayout.DividerX = -1;
        ScreenLayout.DrawLayout();

        // Brief empty pause before narrative resumes
        Thread.Sleep(400);

        UIManager.FullRedraw(GameActions.All);

        return BuildResult(context);
    }

    // ────────────────────────────────────────────────────────── Rendering ──────────────────────────────────────────────────────────────

    private static void RenderFrame()
    {
        if ((DateTime.Now - _lastRenderUpdate).TotalMilliseconds >= RenderIntervalMs)
        {
            _lastRenderUpdate = DateTime.Now;
            UIManager.FullRedraw(GameActions.All);
        }
    }

    // ────────────────────────────────────────────────────────── Input ──────────────────────────────────────────────────────────────

    private static void ProcessAllPendingInput(DualStreamContext context)
    {
        while (ConsoleHelper.IsKeyAvailable())
        {
            var keyInfo = ConsoleHelper.SafeReadKey(true);
            if (keyInfo == null) continue;

            var key = keyInfo.Value.Key;
            var now = DateTime.Now;

            if (key == ConsoleKey.LeftArrow) _leftLastPressed = now;
            else if (key == ConsoleKey.RightArrow) _rightLastPressed = now;
        }
    }

    private static void UpdateFocus(DualStreamContext context)
    {
        bool leftHeld = (DateTime.Now - _leftLastPressed).TotalMilliseconds < KeyHoldTimeoutMs;
        bool rightHeld = (DateTime.Now - _rightLastPressed).TotalMilliseconds < KeyHoldTimeoutMs;

        var newFocus = (leftHeld, rightHeld) switch
        {
            (true, false) => StreamFocus.Primary,
            (false, true) => StreamFocus.Secondary,
            _ => StreamFocus.None
        };

        // Focus change logic
        if (newFocus != context.CurrentFocus && newFocus != StreamFocus.None)
        {
            if (context.IsCooldownComplete())
            {
                context.SwitchFocus(newFocus);
            }
        }
        else if (newFocus == StreamFocus.None)
        {
            context.CurrentFocus = StreamFocus.None;
        }

        // CRITICAL: visibleFromChar tracks where player CAN START reading
        // If NOT focused → visibleFromChar keeps advancing (player misses everything)
        // If focused → visibleFromChar stays put (player can read from entry point)

        if (context.CurrentFocus != StreamFocus.Primary)
        {
            // Not focusing primary → mark everything as missed
            context.PrimaryVisibleFromChar = context.PrimaryCharIndex;
        }

        if (context.CurrentFocus != StreamFocus.Secondary)
        {
            // Not focusing secondary → mark everything as missed
            context.SecondaryVisibleFromChar = context.SecondaryCharIndex;
        }
    }

    // ────────────────────────────────────────────────────────── Typewriter ──────────────────────────────────────────────────────────────

    private static void AdvanceTypewriters(DualStreamContext context)
    {
        if (context.IsFrozen) return;

        int insight = C__Programming_Project.GameSystems.Entities.PlayerCharacter.GetInstance()?.Stats?.Insight ?? 0;
        int baseSpeed = context.GetCurrentTypewriterSpeedMs();
        int adjustedSpeed = Math.Max(5, baseSpeed - (insight * 2));

        if ((DateTime.Now - _lastTypewriterUpdate).TotalMilliseconds < adjustedSpeed)
            return;

        _lastTypewriterUpdate = DateTime.Now;

        int primaryTotal = GetTotalChars(context.PrimaryLines);
        int secondaryTotal = GetTotalChars(context.SecondaryLines);

        bool advancePrimary = context.PrimaryCharIndex < primaryTotal;
        bool advanceSecondary = context.SecondaryCharIndex < secondaryTotal;

        // Both streams ALWAYS advance at full speed (race against time)
        if (advancePrimary)
        {
            context.PrimaryCharIndex++;
            if (context.CurrentFocus == StreamFocus.Primary)
            {
                context.PrimaryLinesRead.Add(GetCurrentLineIndex(context.PrimaryLines, context.PrimaryCharIndex));
            }
        }

        if (advanceSecondary)
        {
            context.SecondaryCharIndex++;
            if (context.CurrentFocus == StreamFocus.Secondary)
            {
                context.SecondaryLinesRead.Add(GetCurrentLineIndex(context.SecondaryLines, context.SecondaryCharIndex));
            }
        }

        // Play audio for BOTH streams (creates overlapping cacophony)
        // Focused stream = louder/clearer, unfocused = quieter/deeper
        if (advancePrimary)
        {
            bool isPrimaryFocused = context.CurrentFocus == StreamFocus.Primary;
            PlayDualStreamTypewriterSound(isPrimaryFocused, streamOffset: 0);
        }

        if (advanceSecondary)
        {
            bool isSecondaryFocused = context.CurrentFocus == StreamFocus.Secondary;
            PlayDualStreamTypewriterSound(isSecondaryFocused, streamOffset: 10);
        }
    }

    /// <summary>
    /// Plays typewriter click sound for dual stream.
    /// Both streams play simultaneously — focused is louder/clearer, unfocused is quieter/deeper.
    /// </summary>
    private static void PlayDualStreamTypewriterSound(bool isFocused, int streamOffset = 0)
    {
        if (!Settings.TypewriterSoundEnabled) return;

        try
        {
            string soundPath = GameConfiguration.TYPEWRITER_SOUND_PATHS[
                _soundRng.Next(GameConfiguration.TYPEWRITER_SOUND_PATHS.Length)];

            if (isFocused)
            {
                // Focused stream: normal pitch, audible volume
                int pitch = GameConfiguration.TYPEWRITER_PITCH_SHIFT_SEMITONES +
                    _soundRng.Next(-GameConfiguration.TYPEWRITER_PITCH_VARIATION,
                                    GameConfiguration.TYPEWRITER_PITCH_VARIATION + 1);
                AudioManager.PlaySfxWithPitchShift(soundPath, Math.Max(0, pitch), 0.8f);
            }
            else
            {
                // Unfocused stream: deeper pitch, much quieter (background noise)
                int pitch = GameConfiguration.TYPEWRITER_PITCH_SHIFT_SEMITONES + 8 + streamOffset +
                    _soundRng.Next(0, 4);
                AudioManager.PlaySfxWithPitchShift(soundPath, Math.Max(0, pitch), 0.15f);
            }
        }
        catch { }
    }

    // ────────────────────────────────────────────────────────── Helpers ──────────────────────────────────────────────────────────────

    private static int GetTotalChars(List<string> lines)
    {
        if (lines.Count == 0) return 0;
        return lines.Sum(l => TextWrapper.GetVisibleLength(l)) + lines.Count - 1;
    }

    private static int GetCurrentLineIndex(List<string> lines, int charIndex)
    {
        int accumulated = 0;
        for (int i = 0; i < lines.Count; i++)
        {
            int lineLen = TextWrapper.GetVisibleLength(lines[i]) + 1;
            if (charIndex < accumulated + lineLen)
                return i;
            accumulated += lineLen;
        }
        return lines.Count - 1;
    }

    // ────────────────────────────────────────────────────────── Completion ──────────────────────────────────────────────────────────────

    private static bool AreBothStreamsComplete(DualStreamContext context)
    {
        int primaryTotal = GetTotalChars(context.PrimaryLines);
        int secondaryTotal = GetTotalChars(context.SecondaryLines);

        return context.PrimaryCharIndex >= primaryTotal &&
               context.SecondaryCharIndex >= secondaryTotal;
    }

    private static DualStreamResult BuildResult(DualStreamContext context)
    {
        return new DualStreamResult
        {
            PrimaryLinesRead = [.. context.PrimaryLinesRead.Distinct()],
            SecondaryLinesRead = [.. context.SecondaryLinesRead.Distinct()],
            TotalPrimaryLines = context.PrimaryLines.Count,
            TotalSecondaryLines = context.SecondaryLines.Count
        };
    }
}

/// <summary>
/// Result of a dual stream moment.
/// </summary>
internal class DualStreamResult
{
    public List<int> PrimaryLinesRead { get; init; } = [];
    public List<int> SecondaryLinesRead { get; init; } = [];
    public int TotalPrimaryLines { get; init; }
    public int TotalSecondaryLines { get; init; }

    public float PrimaryReadPercentage =>
        TotalPrimaryLines > 0 ? (float)PrimaryLinesRead.Count / TotalPrimaryLines : 0;

    public float SecondaryReadPercentage =>
        TotalSecondaryLines > 0 ? (float)SecondaryLinesRead.Count / TotalSecondaryLines : 0;
}
