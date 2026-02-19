using System.Text;

namespace C__Programming_Project;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                              MIRHA BLOSSOM ANIMATION V3 (FINAL PRODUCTION)                                                                                                   ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Final production-quality Mirha Blossom loading animation.
/// </summary>
internal static class MirhaBlossomAnimation
{
    // ────────────────────────────────────────────────────────────── Constants ─────────────────────────────────────────────────────────

    private const string CLEAR = AnsiCodes.Clear;
    private const string HIDE_CURSOR = AnsiCodes.HideCursor;
    private const string SHOW_CURSOR = AnsiCodes.ShowCursor;
    private const string RESET = AnsiCodes.Reset;
    private const int TerminalBgMin = 12; // Windows Terminal background minimum RGB

    // ────────────────────────────────────────────────────────────── Flower Art ────────────────────────────────────────

    private static readonly string[] BlossomArt =
    [
        "                                       ....                                     ",
        "                                    ,;;'''';;,                    ,;;;;,        ",
        "                          ,        ;;'      `;;,               .,;;;'   ;       ",
        "                       ,;;;       ;;          `;;,';;;,.     ,%;;'     '        ",
        "                     ,;;,;;       ;;         ,;`;;;, `;::.  %%;'                ",
        "                    ;;;,;;;       `'       ,;;; ;;,;;, `::,%%;'                 ",
        "                    ;;;,;;;,          .,%%%%%'% ;;;;,;;   %;;;                  ",
        "          ,%,.      `;;;,;;;,    .,%%%%%%%%%'%; ;;;;;,;;  %;;;                  ",
        "        ;,`%%%%%%%%%%`;;,;;'%%%%%%%%%%%%%'%%'  `;;;;;,;, %;;;                   ",
        "        ;;;,`%%%%%%%%%%%,; ..`%%%%%%%%;'%%%'    `;;;;,;; %%;;                   ",
        "         `;;;;;,`%%%%%,;;/, ..  ''',%%%%%       `;;;;;; %%;;,                   ",
        "            `;;;;;;;,;;/////,.    ,;%%%%%%%        `;;;;,`%%;;                  ",
        "                   ;;;/%%%%,%///;;;';%%%%%%,          `;;;%%;;,                 ",
        "                  ;;;/%%%,%%%%%/;;;';;'%%%%%,             `%%;;                 ",
        "                 .;;/%%,%%%%%//;;'  ;;;'%%%%%,             %%;;,                ",
        "                 ;;//%,%%%%//;;;'   `;;;;'%%%%             `%;;;                ",
        "                 ;;//%,%//;;;;'      `;;;;'%%%              %;;;,               ",
        "                 `;;//,/;;;'          `;;;'%%'              `%;;;               ",
        "                   `;;;;'               `;'%'                `;;;;              ",
        "                                          '      .,,,.        `;;;;             ",
        "                                              ,;;;;;;;;;;,     `;;;;            ",
        "                                             ;;;'    ;;;,;;,    `;;;;           ",
        "                                             ;;;      ;;;;,;;.   `;;;;          ",
        "                                              `;;      ;;;;;,;;   ;;;;          ",
        "                                                `'      `;;;;,;;  ;;;;          ",
        "                                                           `;;,;, ;;;;          ",
        "                                                              ;;, ;;;;          ",
        "                                                                ';;;;;          ",
        "                                                                 ;;;;;          ",
        "                                                                .;;;;'          ",
        "                                                               .;;;;'           ",
        "                                                              ;;;;;'            ",
        "                                                            ,;;;;'             "
    ];

    private static readonly string[] FlowerGradient =
    [
        "240;208;184", "232;196;172", "224;184;160", "216;172;148", "200;160;144",
        "184;148;132", "168;136;120", "152;124;112", "136;112;104", "120;100;96",
        "108;92;88", "96;84;82", "86;78;78", "78;72;76", "70;68;76",
        "64;64;78", "60;60;80", "56;56;78", "52;52;74", "48;48;70",
        "44;44;66", "40;40;62", "38;38;58", "36;36;54", "34;34;50",
        "32;32;48", "30;30;46", "28;28;44",
    ];

    private static readonly string[] LoadingMessages =
    [
        "Please wait, eating humans...",
        "Photosynthesis optional. Flesh preferred.",
        "Convincing pixels to cooperate... unsuccessfully.",
        "Preparing Aelin's sacrifice... I mean, 'arrival'...",
        "Installing your father's disappointment... 94% complete.",
        "Preparing protagonist's internal monologue... this may take a while.",
        "Recycling corpses into fertilizer... Virtians call this 'tradition'.",
        "Loading your journal entries... 80% horny, 15% philosophy, 5% useful."
    ];

    private static string[] _selectedMessages = [];

    private const string BarFilledColor = "193;91;77";
    private const string BarEmptyColor = "30;30;44";
    private const string BarBracketColor = "74;74;96";

    private static readonly StringBuilder Buffer = new(32768);
    private static int _prevWidth, _prevHeight;
    private static float _prevProgress = -1f;

    // ────────────────────────────────────────────────────────────── Public API ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Plays the Mirha Blossom loading animation.
    /// TIMING: Fade-in 3.5s → Hold 1s → Fade-out 3.5s = 8 seconds total
    /// 87.5% of animation is fade (7s fades / 8s total)
    /// </summary>
    public static void Play()
    {
        try
        {
            ConsoleHelper.SetCursorVisible(false);
            Console.Write(HIDE_CURSOR + CLEAR);
            Console.Out.Flush();

            // Reset cache
            _prevProgress = -1f;

            // Select 3 random loading messages for this session
            SelectRandomMessages();

            // Read initial size ONCE for perfect layout
            _prevWidth = ConsoleHelper.SafeWindowWidth;
            _prevHeight = ConsoleHelper.SafeWindowHeight;

            // Calculate OPTIMAL layout for initial size
            var layout = CalculateLayout(_prevWidth, _prevHeight);

            // Phase 1: Fade-in (210 frames = 3.5 seconds @ 60 FPS)
            PlayPhase(0, 210, layout, PhaseType.FadeIn);

            // Phase 2: Hold (60 frames = 1 second) - SKRÓCONE z 2s!
            PlayPhase(210, 270, layout, PhaseType.Hold);

            // Phase 3: Fade-out (210 frames = 3.5 seconds)
            PlayPhase(270, 480, layout, PhaseType.FadeOut);

            Thread.Sleep(300);
        }
        finally
        {
            Console.Write(CLEAR + SHOW_CURSOR);
            ConsoleHelper.SetCursorVisible(true);
            _prevWidth = _prevHeight = 0;
            _prevProgress = -1f;
        }
    }

    // ────────────────────────────────────────────────────────────── Message Selection ─────────────────────────────────────────────────

    /// <summary>
    /// Randomly selects 3 loading messages from the pool of 8.
    /// Called once per animation session for variety.
    /// </summary>
    private static void SelectRandomMessages()
    {
        var random = new Random();
        _selectedMessages = LoadingMessages
            .OrderBy(_ => random.Next())
            .Take(3)
            .ToArray();
    }

    /// <summary>
    /// Gets the current loading message based on animation phase.
    /// Cycles through the 3 selected messages with smooth transitions.
    /// </summary>
    private static string GetCurrentMessage(float progress)
    {
        if (_selectedMessages.Length == 0) return "Loading...";
        return progress < 0.333f ? _selectedMessages[0]
             : progress < 0.667f ? _selectedMessages[1]
             : _selectedMessages[2];
    }

    /// <summary>
    /// Calculates message-specific opacity with smooth fade in/out.
    /// Each message fades in during first 15% of its time, fades out during last 15%.
    /// </summary>
    private static float GetMessageOpacity(float progress, float baseOpacity)
    {
        // Determine which message phase we're in
        float msgProgress;

        if (progress < 0.333f)
            msgProgress = progress / 0.333f; // 0.0 - 1.0 for message 1
        else if (progress < 0.667f)
            msgProgress = (progress - 0.333f) / 0.334f; // 0.0 - 1.0 for message 2
        else
            msgProgress = (progress - 0.667f) / 0.333f; // 0.0 - 1.0 for message 3

        // Fade in first 15%, fade out last 15%
        float fade = 1.0f;

        if (msgProgress < 0.15f)
        {
            // Fade in (0 → 1)
            fade = SmoothStep(msgProgress / 0.15f);
        }
        else if (msgProgress > 0.85f)
        {
            // Fade out (1 → 0)
            fade = SmoothStep((1.0f - msgProgress) / 0.15f);
        }

        // Combine base opacity (flower fade) with message fade
        return baseOpacity * fade;
    }

    // ────────────────────────────────────────────────────────────── Layout ─────────────────────────────────────────────────────────

    private record struct Layout(int Width, int Height, int FlowerStartX, int FlowerStartY, int MessageY, int BarY);

    private static Layout CalculateLayout(int width, int height)
    {
        const int artWidth = 80, artHeight = 33, uiSpacing = 6;

        int flowerStartX = Math.Max(1, (width - artWidth) / 2);
        int totalNeeded = artHeight + uiSpacing;
        int flowerStartY = height >= totalNeeded + 2 ? (height - totalNeeded) / 2 : Math.Max(1, height - totalNeeded - 1);

        int messageY = Math.Min(flowerStartY + artHeight + 3, height - 3);
        int barY = Math.Min(messageY + 2, height - 1);

        return new Layout(width, height, flowerStartX, flowerStartY, messageY, barY);
    }

    // ────────────────────────────────────────────────────────────── Animation ─────────────────────────────────────────────────────────

    private enum PhaseType { FadeIn, Hold, FadeOut }

    private static void PlayPhase(int frameStart, int frameEnd, Layout layout, PhaseType phase)
    {
        const int targetFrameMs = 16;
        var timer = System.Diagnostics.Stopwatch.StartNew();
        int totalFrames = frameEnd - frameStart;

        for (int f = 0; f < totalFrames; f++)
        {
            long frameStartTime = timer.ElapsedMilliseconds;

            // Check for resize (causes ghosting)
            int curW = ConsoleHelper.SafeWindowWidth, curH = ConsoleHelper.SafeWindowHeight;
            if (curW != _prevWidth || curH != _prevHeight)
            {
                // Full clear to avoid leaving artifacts when the buffer shrinks/expands aggressively
                Console.Write(CLEAR);
                Console.Out.Flush();

                (_prevWidth, _prevHeight) = (curW, curH);
                layout = CalculateLayout(curW, curH);

                // Force UI to re-render even if progress hasn't changed
                _prevProgress = -1f;
            }

            // Smooth interpolation
            float t = totalFrames > 1 ? (float)f / (totalFrames - 1) : 1f;

            float opacity = phase switch
            {
                PhaseType.FadeIn => SmoothStep(t),
                PhaseType.Hold => 1.0f,
                PhaseType.FadeOut => 1.0f - SmoothStep(t),
                _ => 1.0f
            };

            // Global progress (for bar)
            float globalProgress = (frameStart + f) / 479.0f;

            RenderFrame(layout, opacity, globalProgress);

            // Frame pacing
            long frameEndTime = timer.ElapsedMilliseconds;
            int elapsed = (int)(frameEndTime - frameStartTime);
            int sleep = Math.Max(1, targetFrameMs - elapsed);

            Thread.Sleep(sleep);
        }
    }

    // ────────────────────────────────────────────────────────────── Rendering ─────────────────────────────────────────────────────────

    private static void RenderFrame(Layout layout, float opacity, float progress)
    {
        Buffer.Clear();

        int h = Math.Max(1, ConsoleHelper.SafeWindowHeight);
        int w = Math.Max(1, ConsoleHelper.SafeWindowWidth);

        // Clamp Y positions to current height (resizing up/down can desync layout.Height)
        int safeMessageY = Math.Clamp(layout.MessageY, 1, h);
        int safeBarY = Math.Clamp(layout.BarY, 1, h);
        int firstUILine = Math.Max(1, Math.Min(safeMessageY, safeBarY) - 1);

        // Max art lines that fit before UI and within the screen
        int maxByUi = Math.Max(0, firstUILine - layout.FlowerStartY);
        int maxByScreen = Math.Max(0, h - layout.FlowerStartY + 1);

        // Compute desired line count, then clamp to safe bounds for both arrays
        int desiredLines = Math.Min(BlossomArt.Length, Math.Min(maxByUi, maxByScreen));
        int safeMaxLines = Math.Min(BlossomArt.Length, FlowerGradient.Length);
        int lineCount = Math.Clamp(desiredLines, 0, safeMaxLines);

        if (lineCount == 0)
        {
            RenderUI(new Layout(w, h, layout.FlowerStartX, layout.FlowerStartY, safeMessageY, safeBarY), opacity, progress);
            Console.Write(Buffer.ToString());
            Console.Out.Flush();
            return;
        }

        for (int i = 0; i < lineCount; i++)
        {
            int screenY = layout.FlowerStartY + i;
            if (screenY < 1 || screenY > h || screenY >= firstUILine) break;

            int artIndex = Math.Clamp(i, 0, BlossomArt.Length - 1);
            int gradientIndex = Math.Clamp(i, 0, FlowerGradient.Length - 1);

            int screenX = Math.Clamp(layout.FlowerStartX, 1, w);
            string color = ApplyOpacity(FlowerGradient[gradientIndex], opacity);
            Buffer.Append($"\x1b[{screenY};{screenX}H\x1b[38;2;{color}m{BlossomArt[artIndex]}{RESET}");
        }

        RenderUI(new Layout(w, h, layout.FlowerStartX, layout.FlowerStartY, safeMessageY, safeBarY), opacity, progress);
        Console.Write(Buffer.ToString());
        Console.Out.Flush();
    }

    private static void RenderUI(Layout layout, float opacity, float progress)
    {
        if (layout.MessageY < 1 || layout.MessageY >= layout.Height || layout.BarY < 1 || layout.BarY >= layout.Height)
            return;

        const int barWidth = 60;

        float tapeWobble = MathF.Sin(progress * 120f) * 0.02f;
        float wobbledProgress = Math.Clamp(progress + tapeWobble, 0f, 1f);

        const int tapeSteps = 20;
        float tapeProgress = MathF.Round(wobbledProgress * tapeSteps) / tapeSteps;

        int filledBlocks = (int)(tapeProgress * barWidth);

        bool progressChanged = Math.Abs(progress - _prevProgress) > 0.001f;

        if (!progressChanged && _prevProgress >= 0)
            return;

        _prevProgress = progress;

        string currentMessage = GetCurrentMessage(progress);
        float messageOpacity = GetMessageOpacity(progress, opacity);
        string msgColor = ApplyOpacity("200;192;176", messageOpacity);

        int msgPadding = Math.Max(0, (layout.Width - currentMessage.Length) / 2);

        Buffer.Append($"\x1b[{layout.MessageY};1H");
        Buffer.Append(new string(' ', msgPadding));
        Buffer.Append($"\x1b[38;2;{msgColor}m{currentMessage}{RESET}");

        int remaining = layout.Width - msgPadding - currentMessage.Length;
        if (remaining > 0)
            Buffer.Append(new string(' ', remaining));

        int barPadding = Math.Max(0, (layout.Width - barWidth - 8) / 2);

        int displayPercent = Math.Min(100, (int)(tapeProgress * 100));
        string percent = $"{displayPercent,3}%";

        string filledColor = ApplyOpacity(BarFilledColor, opacity);
        string emptyColor = ApplyOpacity(BarEmptyColor, opacity);
        string bracketColor = ApplyOpacity(BarBracketColor, opacity);

        Buffer.Append($"\x1b[{layout.BarY};1H");
        Buffer.Append(new string(' ', barPadding));
        Buffer.Append($"\x1b[38;2;{bracketColor}m[{RESET}");

        if (filledBlocks > 0)
            Buffer.Append($"\x1b[38;2;{filledColor}m{new string('▌', filledBlocks)}{RESET}");

        int emptyBlocks = barWidth - filledBlocks;
        if (emptyBlocks > 0)
            Buffer.Append($"\x1b[38;2;{emptyColor}m{new string('▌', emptyBlocks)}{RESET}");

        Buffer.Append($"\x1b[38;2;{bracketColor}m] {percent}{RESET}");

        int barTotal = barPadding + barWidth + 8;
        if (barTotal < layout.Width)
            Buffer.Append(new string(' ', layout.Width - barTotal));
    }

    // ────────────────────────────────────────────────────────────── Helpers ─────────────────────────────────────────────────────────

    private static float SmoothStep(float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return t * t * (3f - 2f * t);
    }

    private static string ApplyOpacity(string rgb, float opacity)
    {
        var parts = rgb.Split(';');
        float op = Math.Clamp(opacity, 0f, 1f);

        int r = Math.Max(TerminalBgMin, (int)(int.Parse(parts[0]) * op));
        int g = Math.Max(TerminalBgMin, (int)(int.Parse(parts[1]) * op));
        int b = Math.Max(TerminalBgMin, (int)(int.Parse(parts[2]) * op));

        return $"{r};{g};{b}";
    }
}
