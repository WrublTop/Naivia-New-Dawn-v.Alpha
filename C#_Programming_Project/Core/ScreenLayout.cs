using Spectre.Console;

namespace C__Programming_Project;

public enum Region { TitleBanner, Narrative, Sidebar, Prompt, LeftPanel, RightPanel }

public readonly struct RegionBounds(int x, int y, int width, int height)
{
    public int X { get; } = Math.Max(0, x);
    public int Y { get; } = Math.Max(0, y);
    public int Width { get; } = Math.Max(1, width);
    public int Height { get; } = Math.Max(1, height);
    public int Bottom => Y + Height;
    public bool IsValid => Width > 2 && Height > 2;
}

internal static class ScreenLayout
{
    private const char HeavyH = '═', HeavyV = '║';
    private const char HeavyTL = '╔', HeavyTR = '╗', HeavyBL = '╚', HeavyBR = '╝';
    private const char LightV = '│';

    private const int MinContentWidth = 80;
    private const int MaxContentWidth = 100;
    private const int TitleBannerHeight = 5;
    private const int PromptHeight = 3;

    private static int _cachedWidth, _cachedHeight;
    private static int _leftMargin, _contentWidth;
    private static readonly Dictionary<Region, RegionBounds> _regions = [];

    // GLOBAL RENDER LOCK - shared with UIManager to prevent race conditions
    internal static readonly object GlobalRenderLock = new();

    private static (int X, int Y, int Width) _timerArea = (0, 0, 0);
    private static bool _timerAreaValid;

    public static bool IsDualStreamMode { get; set; }
    public static int DividerX { get; set; } = -1;

    /// <summary>
    /// Override for animated divider position. -1 = use default 50/50 split.
    /// </summary>
    public static int DividerXOverride { get; set; } = -1;

    // ────────────────────────────────────────────────────── Properties ──────────────────────────────────────────────────────

    private static int ScreenWidth => Math.Max(MinContentWidth, ConsoleHelper.SafeWindowWidth);
    private static int ScreenHeight => Math.Max(24, ConsoleHelper.SafeWindowHeight);
    private static int BufferWidth => Math.Max(80, ConsoleHelper.SafeWindowWidth);
    private static int BufferHeight => Math.Max(24, ConsoleHelper.SafeWindowHeight);

    // ────────────────────────────────────────────────────── Public ──────────────────────────────────────────────────────

    public static RegionBounds GetRegion(Region region)
    {
        if (_cachedWidth != ScreenWidth || _cachedHeight != ScreenHeight)
            RecalculateRegions();
        return _regions.TryGetValue(region, out var bounds) ? bounds : new RegionBounds(0, 0, ScreenWidth, ScreenHeight);
    }

    public static void InitializeTimerDisplay()
    {
        UIState.OnTimerTick -= OnTimerTick;
        UIState.OnTimerTick += OnTimerTick;
    }

    public static void CleanupTimerDisplay()
    {
        UIState.OnTimerTick -= OnTimerTick;
        _timerAreaValid = false;
    }

    public static void DrawLayout()
    {
        lock (GlobalRenderLock)
        {
            try
            {
                RecalculateRegions();
                ConsoleHelper.SetCursorVisible(false);

                var title = _regions[Region.TitleBanner];
                var narrative = _regions[Region.Narrative];
                int containerH = _cachedHeight - PromptHeight;

                DrawGradientBox(_leftMargin, 0, _contentWidth, containerH);
                RenderTitleBanner();
                WriteGradientDivider(_leftMargin, title.Bottom, _contentWidth, containerH);

                if (IsDualStreamMode && DividerX > 0)
                {
                    int bannerBottom = title.Bottom;
                    int fillHeight = containerH - (bannerBottom + 1);

                    // Subtle pulse on the dual stream divider
                    float pulse = (float)(Math.Sin(DateTime.Now.Ticks / (double)TimeSpan.TicksPerSecond * 2.0) * 0.5 + 0.5);
                    string divColor = pulse > 0.5f ? Theme.VergiumLight : Theme.VergiumMid;

                    for (int y = bannerBottom + 1; y < bannerBottom + 1 + fillHeight; y++)
                        WriteChar(DividerX, y, LightV, divColor);
                }
                else if (!IsDualStreamMode)
                {
                    int divX = narrative.X + narrative.Width;
                    for (int y = narrative.Y; y < narrative.Y + narrative.Height; y++)
                        WriteChar(divX, y, LightV, GetGradientColor(y, containerH));
                }

                ConsoleHelper.SetCursorVisible(false);
            }
            catch { }
        }
    }

    public static void WriteToNarrative(string[] lines) =>
        RenderLinesToRegion(Region.Narrative, lines, paddingX: 1, widthAdjustment: -2);

    public static void WriteToSidebar(string[] lines) =>
        RenderLinesToRegion(Region.Sidebar, lines, paddingX: 0, widthAdjustment: 0);

    public static void WriteToLeftPanel(string[] lines) =>
        RenderLinesToRegion(Region.LeftPanel, lines, paddingX: 1, widthAdjustment: -2);

    public static void WriteToRightPanel(string[] lines) =>
        RenderLinesToRegion(Region.RightPanel, lines, paddingX: 1, widthAdjustment: -2);

    public static int GetVisibleLength(string markup)
    {
        if (string.IsNullOrEmpty(markup)) return 0;
        int len = 0;
        bool tag = false;

        for (int i = 0; i < markup.Length; i++)
        {
            char c = markup[i];

            // Spectre escaped brackets
            if (c == '[' && i + 1 < markup.Length && markup[i + 1] == '[') { len++; i++; continue; }
            if (c == ']' && i + 1 < markup.Length && markup[i + 1] == ']') { len++; i++; continue; }

            if (c == '[') tag = true;
            else if (c == ']') tag = false;
            else if (!tag) len++;
        }
        return len;
    }

    // ────────────────────────────────────────────────────── Timer ──────────────────────────────────────────────────────

    private static void OnTimerTick()
    {
        if (!_timerAreaValid) return;

        lock (GlobalRenderLock)
        {
            try
            {
                if (_timerArea.X < 0 || _timerArea.Y < 0 ||
                    _timerArea.X >= BufferWidth || _timerArea.Y >= BufferHeight)
                {
                    _timerAreaValid = false;
                    return;
                }

                string text = $"Time: {UIState.FormattedElapsedTime}";
                string paddedText = text.PadRight(_timerArea.Width);
                SafeSetCursor(_timerArea.X, _timerArea.Y);
                AnsiConsole.Markup($"[dim]{paddedText}[/]");
                ConsoleHelper.SetCursorVisible(false);
            }
            catch
            {
                _timerAreaValid = false;
            }
        }
    }

    // ────────────────────────────────────────────────────── Rendering ──────────────────────────────────────────────────────

    private static void RenderLinesToRegion(Region region, string[] lines, int paddingX, int widthAdjustment)
    {
        lock (GlobalRenderLock)
        {
            var bounds = GetRegion(region);
            if (!bounds.IsValid) return;

            int drawWidth = Math.Max(1, bounds.Width + widthAdjustment);

            try
            {
                for (int i = 0; i < bounds.Height; i++)
                {
                    int targetY = bounds.Y + i;
                    int targetX = bounds.X + paddingX;

                    if (targetY < 0 || targetY >= BufferHeight || targetX < 0 || targetX >= BufferWidth)
                        continue;

                    SafeSetCursor(targetX, targetY);

                    if (i < lines.Length)
                        DrawLineClipped(lines[i], drawWidth);
                    else
                        Console.Write(new string(' ', drawWidth));
                }

                ConsoleHelper.SetCursorVisible(false);
            }
            catch { }
        }
    }

    private static void DrawLineClipped(string line, int maxWidth)
    {
        try
        {
            if (maxWidth <= 0) return;

            int visibleLen = GetVisibleLength(line);
            string clippedLine = visibleLen <= maxWidth ? line : ClipMarkupText(line, maxWidth);
            int clippedVisibleLen = GetVisibleLength(clippedLine);
            int padding = Math.Max(0, maxWidth - clippedVisibleLen);

            AnsiConsole.Markup(clippedLine);
            if (padding > 0 && padding < 500)
                Console.Write(new string(' ', padding));
        }
        catch
        {
            try
            {
                string plain = StripMarkup(line);
                Console.Write(plain.Length >= maxWidth ? plain[..maxWidth] : plain.PadRight(maxWidth));
            }
            catch
            {
                try { Console.Write(new string(' ', Math.Min(maxWidth, 200))); } catch { }
            }
        }
    }

    /// <summary>Clips to maxChars visible characters while preserving Spectre markup.</summary>
    private static string ClipMarkupText(string line, int maxChars)
    {
        if (maxChars <= 0) return "";
        if (GetVisibleLength(line) <= maxChars) return line;

        var sb = new System.Text.StringBuilder();
        var openTags = new Stack<string>();
        int visibleCount = 0;
        int i = 0;

        while (i < line.Length && visibleCount < maxChars)
        {
            if (line[i] == '[' && i + 1 < line.Length && line[i + 1] == '[')
            {
                sb.Append("[["); visibleCount++; i += 2; continue;
            }
            if (line[i] == ']' && i + 1 < line.Length && line[i + 1] == ']')
            {
                sb.Append("]]"); visibleCount++; i += 2; continue;
            }

            if (line[i] == '[')
            {
                int tagEnd = line.IndexOf(']', i);
                if (tagEnd == -1) break;

                string tag = line.Substring(i, tagEnd - i + 1);
                sb.Append(tag);

                if (tag == "[/]") { if (openTags.Count > 0) openTags.Pop(); }
                else if (!tag.StartsWith("[/")) openTags.Push(tag);

                i = tagEnd + 1;
            }
            else
            {
                sb.Append(line[i]);
                visibleCount++;
                i++;
            }
        }

        // Close unclosed tags
        while (openTags.Count > 0) { openTags.Pop(); sb.Append("[/]"); }

        return sb.ToString();
    }

    private static void RecalculateRegions()
    {
        _timerAreaValid = false;

        _cachedWidth = ScreenWidth;
        _cachedHeight = ScreenHeight;
        _contentWidth = Math.Clamp(_cachedWidth - 4, MinContentWidth, MaxContentWidth);
        _leftMargin = (_cachedWidth - _contentWidth) / 2;

        int containerH = _cachedHeight - PromptHeight;
        int availableW = _contentWidth - 2;

        _regions[Region.TitleBanner] = new RegionBounds(_leftMargin + 1, 1, _contentWidth - 2, TitleBannerHeight);

        int contentY = TitleBannerHeight + 2;
        int contentH = containerH - contentY - 1;

        if (IsDualStreamMode)
        {
            int splitX = DividerX > 0 ? DividerX : _leftMargin + 1 + (availableW - 1) / 2;

            int leftW = Math.Max(0, splitX - (_leftMargin + 1));
            int rightW = Math.Max(0, (_leftMargin + 1 + availableW) - (splitX + 1));

            _regions[Region.LeftPanel] = new RegionBounds(_leftMargin + 1, contentY, leftW, contentH);
            _regions[Region.RightPanel] = new RegionBounds(splitX + 1, contentY, rightW, contentH);
            _regions[Region.Narrative] = new RegionBounds(0, 0, 0, 0);
            _regions[Region.Sidebar] = new RegionBounds(0, 0, 0, 0);
        }
        else
        {
            int sidebarW = 30;
            int narrativeW = availableW - sidebarW - 1;
            _regions[Region.Narrative] = new RegionBounds(_leftMargin + 1, contentY, narrativeW, contentH);
            _regions[Region.Sidebar] = new RegionBounds(_leftMargin + 1 + narrativeW + 1, contentY, sidebarW, contentH);
            _regions[Region.LeftPanel] = new RegionBounds(0, 0, 0, 0);
            _regions[Region.RightPanel] = new RegionBounds(0, 0, 0, 0);
        }

        _regions[Region.Prompt] = new RegionBounds(_leftMargin, containerH, _contentWidth, PromptHeight);
    }

    private static void RenderTitleBanner()
    {
        var bounds = _regions[Region.TitleBanner];
        string[] art = [
            @"███╗   ██╗ █████╗ ██╗██╗   ██╗██╗ █████╗ ",
            @"████╗  ██║██╔══██╗██║██║   ██║██║██╔══██╗",
            @"██╔██╗ ██║███████║██║██║   ██║██║███████║",
            @"██║╚██╗██║██╔══██║██║╚██╗ ██╔╝██║██╔══██║",
            @"██║ ╚████║██║  ██║██║ ╚████╔╝ ██║██║  ██║"
        ];

        int artW = art[0].Length;
        int startX = bounds.X + Math.Max(0, (bounds.Width - artW) / 2);
        int totalH = _cachedHeight - PromptHeight;

        for (int i = 0; i < Math.Min(art.Length, bounds.Height); i++)
        {
            SafeSetCursor(startX, bounds.Y + i);
            AnsiConsole.Markup($"[bold {GetGradientColor(bounds.Y + i, totalH)}]{TitleScreen.EscapeMarkup(art[i])}[/]");
        }

        const int timerWidth = 16;
        int timerX = bounds.X + bounds.Width - timerWidth;

        if (timerX > startX + artW + 2)
        {
            _timerArea = (timerX, bounds.Y, timerWidth);
            _timerAreaValid = true;

            string text = $"Time: {UIState.FormattedElapsedTime}";
            SafeSetCursor(timerX, bounds.Y);
            AnsiConsole.Markup($"[dim]{text.PadRight(timerWidth)}[/]");
        }
        else
        {
            _timerAreaValid = false;
        }
    }

    // ────────────────────────────────────────────────────── Drawing Primitives ──────────────────────────────────────────────────────

    private static void DrawGradientBox(int x, int y, int w, int h)
    {
        WriteChar(x, y, HeavyTL, GetGradientColor(y, h));
        WriteChar(x + w - 1, y, HeavyTR, GetGradientColor(y, h));
        WriteChar(x, y + h - 1, HeavyBL, GetGradientColor(y + h - 1, h));
        WriteChar(x + w - 1, y + h - 1, HeavyBR, GetGradientColor(y + h - 1, h));

        string topC = GetGradientColor(y, h), botC = GetGradientColor(y + h - 1, h);
        for (int i = 1; i < w - 1; i++)
        {
            WriteChar(x + i, y, HeavyH, topC);
            WriteChar(x + i, y + h - 1, HeavyH, botC);
        }

        for (int i = 1; i < h - 1; i++)
        {
            string c = GetGradientColor(y + i, h);
            WriteChar(x, y + i, HeavyV, c);
            WriteChar(x + w - 1, y + i, HeavyV, c);
        }
    }

    private static void WriteGradientDivider(int x, int y, int width, int totalH)
    {
        string c = GetGradientColor(y, totalH);
        WriteChar(x, y, '╠', c);
        for (int i = 1; i < width - 1; i++) WriteChar(x + i, y, HeavyH, c);
        WriteChar(x + width - 1, y, '╣', c);
    }

    private static void WriteChar(int x, int y, char c, string color)
    {
        SafeSetCursor(x, y);
        AnsiConsole.Markup($"[{color}]{c}[/]");
    }

    private static void SafeSetCursor(int x, int y)
    {
        try
        {
            int bw = BufferWidth;
            int bh = BufferHeight;
            if (x >= 0 && y >= 0 && x < bw && y < bh)
                Console.SetCursorPosition(x, y);
        }
        catch { }
    }

    private static string GetGradientColor(int y, int h) => MineralGradient.GetHex(y, h, compressed: true);

    private static string StripMarkup(string markup)
    {
        var sb = new System.Text.StringBuilder();
        bool tag = false;
        for (int i = 0; i < markup.Length; i++)
        {
            char c = markup[i];

            if (c == '[' && i + 1 < markup.Length && markup[i + 1] == '[') { sb.Append('['); i++; continue; }
            if (c == ']' && i + 1 < markup.Length && markup[i + 1] == ']') { sb.Append(']'); i++; continue; }

            if (c == '[') tag = true;
            else if (c == ']') tag = false;
            else if (!tag) sb.Append(c);
        }
        return sb.ToString();
    }
}