using C__Programming_Project.GameSystems.Entities;
using C__Programming_Project.GameSystems.Managers;
using C__Programming_Project.GameSystems.Mechanics;
using C__Programming_Project.GameSystems.Narrative;
using C__Programming_Project.GameSystems.Narrative.Engine;
using Spectre.Console;

namespace C__Programming_Project;

internal static class UIManager
{
    private static (int Width, int Height) _lastScreenSize = (0, 0);
    private static string _lastSceneId = "";
    private static readonly ScrollManager _narrativeScroll = new();

    public static bool ScrollNarrativeUp(int lines = 1) => _narrativeScroll.ScrollUp(lines);
    public static bool ScrollNarrativeDown(int lines = 1) => _narrativeScroll.ScrollDown(lines);
    public static void ResetNarrativeScroll() => _narrativeScroll.Reset();

    public static void FullRedraw(GameActions actions)
    {
        lock (ScreenLayout.GlobalRenderLock)
        {
            try
            {
                ConsoleHelper.SetCursorVisible(false);

                bool resized = HandleResize();
                if (resized)
                    ScreenLayout.DrawLayout();

                string currentSceneId = Narrative.CurrentScene?.Id ?? "";
                if (_lastSceneId != currentSceneId)
                {
                    _lastSceneId = currentSceneId;
                    _narrativeScroll.Reset();
                }

                RenderNarrative();
                RenderUnifiedSidebar();
                RenderPrompt(actions);

                ConsoleHelper.SetCursorVisible(false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[UIManager] Render error: {ex.Message}");
            }
        }
    }

    private static bool HandleResize()
    {
        var currentSize = (ConsoleHelper.SafeWindowWidth, ConsoleHelper.SafeWindowHeight);

        if (_lastScreenSize == currentSize && _lastScreenSize.Width != 0)
            return false;

        try { Console.Write(AnsiCodes.Clear); }
        catch { ConsoleHelper.SafeClear(); }

        _lastScreenSize = currentSize;
        return true;
    }

    private static void RenderNarrative()
    {
        if (StoryEngine.IsDualStreamActive)
        {
            RenderDualStream();
            return;
        }

        var bounds = ScreenLayout.GetRegion(Region.Narrative);
        if (!bounds.IsValid) return;

        int contentW = Math.Max(20, bounds.Width - 2);
        var lines = BuildNarrativeContent(contentW);
        var displayLines = ApplyScrollToContent(lines, 3, bounds.Height - 3);

        ScreenLayout.WriteToNarrative([.. displayLines]);
    }

    private static void RenderDualStream()
    {
        var context = StoryEngine.GetDualStreamContext();
        float opacity = context.Opacity;

        if (opacity <= 0.05f)
        {
            ScreenLayout.WriteToLeftPanel([]);
            ScreenLayout.WriteToRightPanel([]);
            return;
        }

        int panelH = ScreenLayout.GetRegion(Region.LeftPanel).Height;
        int panelW = Math.Max(10, ScreenLayout.GetRegion(Region.LeftPanel).Width - 2);
        int maxLines = Math.Max(1, panelH - 5);

        string styleMod = opacity < 0.8f ? "dim " : "";

        bool isInstructionPhase = context.IsFrozen &&
                                  context.PrimaryCharIndex == 0 &&
                                  context.SecondaryCharIndex == 0 &&
                                  context.AnimationState == DualStreamAnimationState.Active;

        bool isPostStream = context.IsFrozen &&
                            context.AnimationState == DualStreamAnimationState.Active &&
                            !isInstructionPhase &&
                            context.Choices.Count == 0;

        // Progress
        int pTotal = context.PrimaryLines.Sum(l => TextWrapper.GetVisibleLength(l)) + Math.Max(0, context.PrimaryLines.Count - 1);
        int sTotal = context.SecondaryLines.Sum(l => TextWrapper.GetVisibleLength(l)) + Math.Max(0, context.SecondaryLines.Count - 1);
        float pProgress = pTotal > 0 ? Math.Clamp((float)context.PrimaryCharIndex / pTotal, 0f, 1f) : 0f;
        float sProgress = sTotal > 0 ? Math.Clamp((float)context.SecondaryCharIndex / sTotal, 0f, 1f) : 0f;

        // LEFT PANEL (Primary - The World)
        var leftLines = new List<string>();
        bool pFocus = context.CurrentFocus == StreamFocus.Primary;

        string leftHeaderColor = pFocus ? Theme.AetheriteBright
            : (context.IsCooldownComplete() ? Theme.AetheriteMuted : Theme.VergiumMid);
        string leftHeaderStyle = pFocus ? $"bold {styleMod}" : $"italic dim {styleMod}";
        leftLines.Add($"[{leftHeaderStyle}{leftHeaderColor}]{Loc.Get("dual_stream.the_world")}[/]");

        int barW = Math.Min(38, panelW);
        leftLines.Add(BuildProgressBar(pProgress, barW, pFocus ? Theme.AetheriteMuted : Theme.VergiumDark));

        if (isInstructionPhase)
        {
            leftLines.Add("");
            bool pulse = (DateTime.Now.Millisecond % 1600) < 800;
            string hintColor = pulse ? Theme.AetheriteMuted : Theme.VergiumMid;
            leftLines.Add($"[{hintColor}]{Loc.Get("dual_stream.hold_left")}[/]");
        }
        else
        {
            leftLines.Add("");
            var pContent = GetDualStreamVisibleLines(
                context.PrimaryLines, context.PrimaryCharIndex, context.PrimaryVisibleFromChar,
                pFocus, maxLines, Theme.AetheriteActive, styleMod);
            leftLines.AddRange(pContent);
        }

        ScreenLayout.WriteToLeftPanel([.. leftLines]);

        // RIGHT PANEL (Secondary - Inner Voice)
        var rightLines = new List<string>();
        bool sFocus = context.CurrentFocus == StreamFocus.Secondary;

        string rightHeaderColor = sFocus ? Theme.SoliumBright
            : (context.IsCooldownComplete() ? Theme.SoliumMuted : Theme.VergiumMid);
        string rightHeaderStyle = sFocus ? $"bold {styleMod}" : $"italic dim {styleMod}";
        rightLines.Add($"[{rightHeaderStyle}{rightHeaderColor}]{Loc.Get("dual_stream.inner_voice")}[/]");

        rightLines.Add(BuildProgressBar(sProgress, barW, sFocus ? Theme.SoliumMuted : Theme.VergiumDark));

        if (isInstructionPhase)
        {
            rightLines.Add("");
            bool pulse = (DateTime.Now.Millisecond % 1600) >= 800;
            string hintColor = pulse ? Theme.SoliumMuted : Theme.VergiumMid;
            rightLines.Add($"[{hintColor}]{Loc.Get("dual_stream.hold_right")}[/]");
        }
        else
        {
            rightLines.Add("");
            var sContent = GetDualStreamVisibleLines(
                context.SecondaryLines, context.SecondaryCharIndex, context.SecondaryVisibleFromChar,
                sFocus, maxLines, Theme.SoliumActive, styleMod);
            rightLines.AddRange(sContent);
        }

        ScreenLayout.WriteToRightPanel([.. rightLines]);

        // Choices (after both streams complete)
        if (context.IsFrozen && context.Choices.Count > 0 && !isInstructionPhase)
            RenderDualStreamChoices(context);
    }

    private static string BuildProgressBar(float progress, int width, string color)
    {
        int filled = (int)(progress * width);
        int empty = width - filled;
        string filledStr = filled > 0 ? new string('─', filled) : "";
        string emptyStr = empty > 0 ? new string('·', empty) : "";
        return $"[{color}]{filledStr}[/][{Theme.VergiumAbyss}]{emptyStr}[/]";
    }

    private static void RenderDualStreamChoices(DualStreamContext context)
    {
        int width = 60;
        int screenW = ConsoleHelper.SafeWindowWidth;
        int screenH = ConsoleHelper.SafeWindowHeight;
        int startX = Math.Max(0, (screenW - width) / 2);
        int startY = Math.Max(8, screenH - ScreenLayout.GetRegion(Region.Prompt).Height - context.Choices.Count - 5);

        for (int i = 0; i < context.Choices.Count; i++)
        {
            var choice = context.Choices[i];
            bool selected = i == context.SelectedChoiceIndex;

            string prefix = selected ? $"[bold {Theme.AetheriteBright}]▸[/]" : $"[{Theme.VergiumMid}] [/]";
            string color = selected ? Theme.AetheriteActive : Theme.VergiumPale;
            string text = choice.Text.Length > width - 8 ? choice.Text[..(width - 8)] + "..." : choice.Text;

            try
            {
                ConsoleHelper.SafeSetCursor(startX, startY + i);
                AnsiConsole.Markup($"  {prefix} [{color}]{text}[/]{new string(' ', Math.Max(0, width - 6 - text.Length))}");
            }
            catch { }
        }
    }

    private static List<string> GetDualStreamVisibleLines(
        List<string> lines, int charIndex, int visibleFromChar,
        bool isFocused, int maxLines, string color, string styleMod)
    {
        var result = new List<string>();
        if (lines.Count == 0) return result;

        var processedLines = new List<string>();
        int accumulated = 0;

        for (int i = 0; i < lines.Count; i++)
        {
            string line = lines[i];
            int len = TextWrapper.GetVisibleLength(line);
            int lineEnd = accumulated + len;

            if (accumulated > charIndex) break;

            // Skip lines before visible window (missed by player)
            if (lineEnd <= visibleFromChar)
            {
                accumulated += len + 1;
                continue;
            }

            string content;
            bool isPartialLine = charIndex < lineEnd;

            if (isPartialLine)
            {
                int localPos = charIndex - accumulated;
                bool cursorVisible = (DateTime.Now.Millisecond % 700) < 400;
                string cursor = cursorVisible ? $"[{color}]▎[/]" : " ";

                content = localPos > 0 ? line[..localPos] : "";

                // Trim off the missed portion at start of line
                if (accumulated < visibleFromChar)
                {
                    int skipChars = Math.Min(visibleFromChar - accumulated, content.Length);
                    content = skipChars < content.Length ? content[skipChars..] : "";
                }

                if (isFocused)
                    processedLines.Add($"[{styleMod}{color}]{content}[/]{cursor}");
                else
                    processedLines.Add($"[dim {Theme.VergiumPale}]{content}[/]{cursor}");

                accumulated += len + 1;
                break;
            }
            else
            {
                content = line;

                // Trim off missed portion at start of line
                if (accumulated < visibleFromChar)
                {
                    int skipChars = Math.Min(visibleFromChar - accumulated, content.Length);
                    content = skipChars < content.Length ? content[skipChars..] : "";
                }

                if (isFocused)
                    processedLines.Add($"[{styleMod}{color}]{content}[/]");
                else
                    processedLines.Add($"[dim {Theme.VergiumPale}]{content}[/]");
            }

            accumulated += len + 1;
        }

        int count = processedLines.Count;
        int take = Math.Min(count, maxLines);
        int start = Math.Max(0, count - take);

        return processedLines.Skip(start).Take(take).ToList();
    }

    private static List<string> BuildNarrativeContent(int contentW)
    {
        var lines = new List<string>
        {
            $"[bold {Theme.EmberGlow}]◆ {Narrative.CurrentLocation ?? "UNKNOWN"}[/]",
            $"[{Theme.VergiumLight}]{new string('─', Math.Min(40, contentW))}[/]",
            ""
        };

        lines.AddRange(Narrative.GetNarrativeText(contentW));
        AppendChoicesToContent(lines);
        return lines;
    }

    private static void AppendChoicesToContent(List<string> lines)
    {
        var choices = Narrative.GetCurrentChoices();
        bool isContinue = Narrative.CurrentScene?.IsContinueScene ?? false;

        if (choices == null || choices.Count <= 1 || Narrative.IsTypewriting || isContinue) return;

        lines.Add("");
        lines.Add($"  [{Theme.VergiumPale}]━━━━━━━━━━━━━━━━━━━━━━━━━━━━[/]");
        lines.Add("");

        int selected = InputHandler.SelectedChoiceIndex;
        var player = PlayerCharacter.GetInstance();
        
        var bounds = ScreenLayout.GetRegion(Region.Narrative);
        int contentW = Math.Max(20, bounds.Width - 2);
        int choiceIndent = 4;
        int prefixSpace = 2;
        int availableWidth = Math.Max(20, contentW - choiceIndent - prefixSpace);

        for (int i = 0; i < choices.Count; i++)
        {
            bool isSelected = (i == selected);
            var choice = choices[i];
            bool locked = !string.IsNullOrEmpty(choice.RequiresFlag) && !StoryFlags.Has(choice.RequiresFlag);

            string checkInfo = "";
            if (choice.SkillCheck != null && player?.Stats != null)
            {
                var check = choice.SkillCheck;
                int statVal = check.Type switch
                {
                    CheckType.Vigor => player.Stats.Vigor,
                    CheckType.Insight => player.Stats.Insight,
                    CheckType.Resolve => player.Stats.Resolve,
                    _ => 10
                };
                int mod = check.Type == CheckType.Flat ? 0 : player.Stats.GetModifier(statVal);
                int chance = DiceService.CalculateSuccessChance(mod, (int)check.DC);

                string label = chance switch
                {
                    >= 90 => Loc.Get("checks.trivial"),
                    >= 70 => Loc.Get("checks.unwavering"),
                    >= 50 => Loc.Get("checks.hesitant"),
                    >= 30 => Loc.Get("checks.against_reason"),
                    >= 10 => Loc.Get("checks.in_desperation"),
                    _ => Loc.Get("checks.beyond_possible")
                };

                string clr = chance >= 70 ? Theme.VeylithActive : (chance >= 40 ? Theme.SoliumActive : Theme.RiviniteActive);
                checkInfo = $"[{clr}][[{check.Type.ToString().ToUpper()} - {label}]][/] ";
            }

            string prefix = isSelected ? $"[bold {Theme.AetheriteBright}]▸[/]"
                          : locked ? $"[{Theme.VergiumMid}] [/]"
                          : $"[{Theme.EmberDim}] [/]";

            string textColor = isSelected ? Theme.EmberGlow : (locked ? Theme.VergiumPale : Theme.EmberText);
            string fullText = choice.Text;
            if (!string.IsNullOrEmpty(choice.Description))
                fullText += $" [{Theme.VergiumPale}]({choice.Description})[/]";
            if (locked)
                fullText += $" [{Theme.RiviniteMuted}]{Loc.Get("ui.locked")}[/]";

            int checkInfoLen = TextWrapper.GetVisibleLength(checkInfo);
            int wrapWidth = Math.Max(20, availableWidth - checkInfoLen);
            var wrappedLines = TextWrapper.Wrap(fullText, wrapWidth);

            if (wrappedLines.Count > 0)
            {
                string firstLine = $"[{textColor}]{wrappedLines[0]}[/]";
                lines.Add($"    {prefix} {checkInfo}{firstLine}");
                
                string continuationIndent = new string(' ', choiceIndent + prefixSpace + checkInfoLen);
                for (int j = 1; j < wrappedLines.Count; j++)
                    lines.Add($"{continuationIndent}[{textColor}]{wrappedLines[j]}[/]");
            }
        }

        lines.Add("");
        lines.Add($"  [{Theme.VergiumPale}]{Loc.Get("ui.scroll_hint")}[/]");
    }

    private static List<string> ApplyScrollToContent(List<string> lines, int headerLines, int availableHeight)
    {
        int totalContentLines = lines.Count - headerLines;
        _narrativeScroll.Update(totalContentLines, availableHeight, Narrative.IsTypewriting);

        var result = new List<string>();

        for (int i = 0; i < headerLines && i < lines.Count; i++)
            result.Add(lines[i]);

        int scrollOffset = _narrativeScroll.ScrollOffset;
        int maxScroll = Math.Max(0, totalContentLines - availableHeight);
        int effectiveScroll = Math.Clamp(scrollOffset, 0, maxScroll);

        int contentStart = headerLines + effectiveScroll;
        int contentEnd = Math.Min(lines.Count, contentStart + availableHeight);

        bool hasContentAbove = effectiveScroll > 0;
        bool hasContentBelow = contentEnd < lines.Count;

        int reservedLines = (hasContentAbove ? 1 : 0) + (hasContentBelow ? 1 : 0);
        contentEnd = Math.Min(lines.Count, contentStart + availableHeight - reservedLines);
        hasContentBelow = contentEnd < lines.Count;

        if (hasContentAbove)
            result.Add($"  [{Theme.VergiumPale}]{Loc.Get("ui.more_above").Replace("{0}", effectiveScroll.ToString())}[/]");

        for (int i = contentStart; i < contentEnd; i++)
            result.Add(lines[i]);

        if (hasContentBelow)
        {
            int linesBelow = lines.Count - contentEnd;
            result.Add($"  [{Theme.VergiumPale}]{Loc.Get("ui.more_below").Replace("{0}", linesBelow.ToString())}[/]");
        }

        while (result.Count < availableHeight + headerLines)
            result.Add("");

        return result;
    }

    private static void RenderUnifiedSidebar()
    {
        var bounds = ScreenLayout.GetRegion(Region.Sidebar);
        if (!bounds.IsValid) return;

        var lines = new List<string>();
        RenderPartySection(lines);
        RenderJournalSection(lines, bounds.Width - 1);
        RenderQuestsSection(lines);
        ScreenLayout.WriteToSidebar([.. lines]);
    }

    private static void RenderPartySection(List<string> lines)
    {
        int sidebarWidth = ScreenLayout.GetRegion(Region.Sidebar).Width - 1;
        string header = Loc.Get("ui.party_header");
        int pad = Math.Max(0, (sidebarWidth - header.Length) / 2);
        lines.Add(new string(' ', pad) + $"[bold {Theme.EmberGlow}]{header}[/]");
        if (!TeamManager.IsVisible) { lines.Add($"[{Theme.VergiumPale}]{Loc.Get("ui.hidden")}[/]"); lines.Add(""); return; }

        var members = TeamManager.GetActiveMembers();
        if (members.Count == 0) { lines.Add($"[{Theme.VergiumPale}]{Loc.Get("ui.no_companions")}[/]"); lines.Add(""); return; }

        int show = Math.Min(2, members.Count);
        for (int i = 0; i < show; i++)
        {
            var m = members[i];
            if (m?.Stats == null) continue;

            var s = m.Stats;
            string healthName = UIComponents.GetHealthStateName(s.GetHealthState());
            string levelStr = $"Lv.{s.Level,2}";

            string safeName = Markup.Escape(m.Name);

            int healthLen = ScreenLayout.GetVisibleLength(healthName);
            int fixedLen = levelStr.Length + 2 + healthLen;
            int nameWidth = Math.Max(4, sidebarWidth - fixedLen - 1);

            string displayName = m.Name.Length > nameWidth ? Markup.Escape(m.Name[..nameWidth]) : safeName;
            int visibleNameLen = Math.Min(m.Name.Length, nameWidth);
            int namePad = Math.Max(0, nameWidth - visibleNameLen);

            lines.Add($"[{Theme.EmberText}]{displayName}{new string(' ', namePad)}[/] [{Theme.VergiumPale}]{levelStr}[/] {healthName}");
            lines.Add("");
        }

        if (members.Count > show) { lines.Add($"[{Theme.VergiumPale}]+{members.Count - show} more...[/]"); lines.Add(""); }
    }

    private static void RenderJournalSection(List<string> lines, int width)
    {
        string header = Loc.Get("ui.journal_header");
        int pad = Math.Max(0, ((ScreenLayout.GetRegion(Region.Sidebar).Width - 1) - header.Length) / 2);
        lines.Add(new string(' ', pad) + $"[bold {Theme.EmberGlow}]{header}[/]");
        if (!NotebookManager.IsVisible) { lines.Add($"[{Theme.VergiumPale}]{Loc.Get("ui.hidden")}[/]"); lines.Add(""); return; }

        NotebookManager.SyncActToStoryProgress(Narrative.StoryProgress);

        string[] full = [Loc.Get("ui.chapter").Replace("{0}", "1"), Loc.Get("ui.chapter").Replace("{0}", "2"), Loc.Get("ui.chapter").Replace("{0}", "3")];
        string[] compact = [Loc.Get("ui.chapter_short").Replace("{0}", "1"), Loc.Get("ui.chapter_short").Replace("{0}", "2"), Loc.Get("ui.chapter_short").Replace("{0}", "3")];
        int current = Math.Clamp(NotebookManager.CurrentChapterIndex, 0, 2);

        string BuildSelector(string[] labels, string sep)
        {
            var parts = labels.Select((t, i) =>
                i == current
                    ? $"[bold {Theme.AetheriteBright}]{t}[/]"
                    : $"[{Theme.VergiumPale}]{t}[/]");
            return string.Join(sep, parts);
        }

        string selector = BuildSelector(full, "   ");
        if (ScreenLayout.GetVisibleLength(selector) > width)
            selector = BuildSelector(compact, "  ");
        if (ScreenLayout.GetVisibleLength(selector) > width)
            selector = $"[bold {Theme.AetheriteBright}]{full[current]}[/]";

        int selLen = ScreenLayout.GetVisibleLength(selector);
        int leftPad = Math.Max(0, (width - selLen) / 2);
        lines.Add(new string(' ', leftPad) + selector);
        lines.Add("");

        if (NotebookManager.Notes.Count > 0)
        {
            lines.Add($"[{Theme.AetheriteActive}]{Loc.Get("ui.lore")}[/]");
            int noteWrapW = Math.Max(10, width - 2);
            foreach (var n in NotebookManager.Notes.Take(2))
            {
                var wrapped = TextWrapper.Wrap(Markup.Escape(n.Title), noteWrapW);
                for (int i = 0; i < wrapped.Count; i++)
                {
                    string prefix = i == 0 ? "- " : "  ";
                    lines.Add($"[{Theme.EmberText}]{prefix}{wrapped[i]}[/]");
                }
            }
            if (NotebookManager.Notes.Count > 2)
                lines.Add($"[{Theme.VergiumPale}]...[/]");
            lines.Add("");
        }

        string note = NotebookManager.PlayerNote;
        if (NotebookManager.IsEditing)
        {
            RenderNotebookEditor(lines, note, width);
        }
        else if (note.Length > 0)
        {
            var preview = TextWrapper.Wrap(note, Math.Max(10, width)).Take(3);
            foreach (var l in preview)
                lines.Add($"[{Theme.EmberDim}]{l}[/]");
            lines.Add($"[{Theme.VergiumPale}]{Loc.Get("ui.ctrl_n_edit")}[/]");
        }
        else
        {
            lines.Add($"[{Theme.VergiumPale}]{Loc.Get("ui.empty_notebook")}[/]");
        }

        lines.Add("");
        foreach (var helpLine in TextWrapper.Wrap(Loc.Get("ui.chapter_switch"), Math.Max(10, width)))
            lines.Add($"[{Theme.VergiumPale}]{helpLine}[/]");

        lines.Add("");
    }

    private static void RenderNotebookEditor(List<string> lines, string note, int width)
    {
        lines.Add($"[bold {Theme.AetheriteBright}]{Loc.Get("ui.editing")}[/]");

        int wrapWidth = Math.Max(10, width - 4);
        string safeNote = note ?? string.Empty;

        var wrapped = TextWrapper.WrapPreserveWhitespace(safeNote, wrapWidth);
        if (wrapped.Count == 0) wrapped = [""];

        if (safeNote.EndsWith("\r\n", StringComparison.Ordinal) || safeNote.EndsWith('\n'))
            wrapped.Add("");

        int total = wrapped.Count;
        const int maxVis = 6;

        NotebookManager.ClampScrollOffset(total, maxVis);
        int offset = NotebookManager.ScrollOffset;

        int end = Math.Max(0, total - offset);
        int start = Math.Max(0, end - maxVis);

        for (int i = start; i < end; i++)
        {
            string line = wrapped[i];
            bool isLastVisible = (i == end - 1);

            if (isLastVisible && offset == 0 && (DateTime.Now.Millisecond % 1000 < 500))
                line += "[blink]_[/]";

            lines.Add($"[{Theme.VergiumPale}]{line}[/]");
        }

        if (start > 0)
            lines.Insert(lines.Count - (end - start), $"[{Theme.VergiumPale}]... ({start} more)[/]");

        int wordsUsed = string.IsNullOrWhiteSpace(safeNote)
            ? 0
            : safeNote.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
        int wordsLeft = Math.Max(0, GameConfiguration.NOTEBOOK_MAX_WORDS_PER_CHAPTER - wordsUsed);

        lines.Add($"[{Theme.VergiumPale}]{Loc.Get("ui.words_left").Replace("{0}", wordsLeft.ToString())}[/]");
    }

    private static void RenderQuestsSection(List<string> lines)
    {
        int sidebarWidth = ScreenLayout.GetRegion(Region.Sidebar).Width - 1;
        string header = Loc.Get("ui.quests_header");
        int pad = Math.Max(0, (sidebarWidth - header.Length) / 2);
        lines.Add(new string(' ', pad) + $"[bold {Theme.SoliumActive}]{header}[/]");
        if (!QuestManager.IsVisible) { lines.Add($"[{Theme.VergiumPale}]{Loc.Get("ui.hidden")}[/]"); return; }

        var quests = QuestManager.GetActive();
        if (quests.Count == 0) { lines.Add($"[{Theme.VergiumPale}]{Loc.Get("ui.none_active")}[/]"); return; }

        int wrapWidth = Math.Max(10, sidebarWidth - 2);
        foreach (var q in quests.Take(3))
        {
            var wrapped = TextWrapper.Wrap(Markup.Escape(q.Title), wrapWidth);
            for (int i = 0; i < wrapped.Count; i++)
            {
                string prefix = i == 0 ? "- " : "  ";
                lines.Add($"[{Theme.SoliumMuted}]{prefix}{wrapped[i]}[/]");
            }
        }
        if (quests.Count > 3)
            lines.Add($"[{Theme.VergiumPale}]...[/]");
    }

    private static void RenderPrompt(GameActions actions)
    {
        var bounds = ScreenLayout.GetRegion(Region.Prompt);
        if (!bounds.IsValid) return;

        var parts1 = new List<string>();
        var parts2 = new List<string>();

        if (StoryEngine.IsDualStreamActive)
        {
            var dsCtx = StoryEngine.GetDualStreamContext();

            bool isPostStream = dsCtx.IsFrozen &&
                                dsCtx.AnimationState == DualStreamAnimationState.Active &&
                                dsCtx.PrimaryCharIndex > 0 &&
                                dsCtx.Choices.Count == 0;

            if (dsCtx.IsFrozen && dsCtx.Choices.Count > 0)
            {
                parts1.Add(Loc.Get("prompt.navigate"));
                parts1.Add(Loc.Get("prompt.select"));
                parts1.Add($"[{Theme.RiviniteMuted}]Esc[/] Menu");
            }
            else if (isPostStream)
            {
                parts1.Add(Loc.Get("dual_stream.both_fade"));
            }
            else
            {
                parts1.Add(Loc.Get("dual_stream.hold_world"));
                parts1.Add(Loc.Get("dual_stream.hold_inner"));
            }

            DrawPromptLine(bounds.X, bounds.Y, bounds.Width, string.Join(" | ", parts1));
            DrawPromptLine(bounds.X, bounds.Y + 1, bounds.Width, "");
            return;
        }

        var choices = Narrative.GetCurrentChoices();
        bool multi = choices != null && choices.Count > 1 && !Narrative.IsTypewriting;

        // Line 1: Primary navigation and core actions
        if (multi)
        {
            parts1.Add(Loc.Get("prompt.navigate"));
            parts1.Add(Loc.Get("prompt.select"));
        }
        else if (choices?.Count >= 1 && !Narrative.IsTypewriting)
        {
            parts1.Add(Loc.Get("prompt.continue"));
        }
        else if (Narrative.IsTypewriting && Settings.SkipTypewriterEnabled)
        {
            parts1.Add(Loc.Get("prompt.skip"));
        }

        parts1.Add(Loc.Get("prompt.scroll"));

        // Panels visibility toggles
        if (actions.HasFlag(GameActions.Q)) parts1.Add(Loc.Get("prompt.quests"));
        if (actions.HasFlag(GameActions.T)) parts1.Add(Loc.Get("prompt.party"));
        if (actions.HasFlag(GameActions.N)) parts1.Add(Loc.Get("prompt.journal"));
        parts1.Add("Esc Menu");

        // Line 2: System functions - Save/Load group + Notebook editing
        if (actions.HasFlag(GameActions.F5)) parts2.Add(Loc.Get("prompt.quick_save"));
        if (actions.HasFlag(GameActions.F6)) parts2.Add(Loc.Get("prompt.save"));
        if (actions.HasFlag(GameActions.F9)) parts2.Add(Loc.Get("prompt.load"));

        if (NotebookManager.IsVisible)
        {
            parts2.Add(Loc.Get("prompt.note"));
            parts2.Add(Loc.Get("prompt.chapter_keys"));
        }

        DrawPromptLine(bounds.X, bounds.Y, bounds.Width, string.Join(" | ", parts1));
        DrawPromptLine(bounds.X, bounds.Y + 1, bounds.Width, string.Join(" | ", parts2));
    }

    private static void DrawPromptLine(int x, int y, int width, string text)
    {
        try
        {
            ConsoleHelper.SafeSetCursor(x, y);

            if (string.IsNullOrEmpty(text))
            {
                Console.Write(new string(' ', width));
                return;
            }

            int visibleLen = ScreenLayout.GetVisibleLength(text);
            int leftPad = Math.Max(0, (width - visibleLen) / 2);
            int rightPad = Math.Max(0, width - leftPad - visibleLen);

            Console.Write(new string(' ', leftPad));
            AnsiConsole.Markup($"[{Theme.VergiumPale}]{text}[/]");
            Console.Write(new string(' ', rightPad));

            ConsoleHelper.SetCursorVisible(false);
        }
        catch { }
    }
}
