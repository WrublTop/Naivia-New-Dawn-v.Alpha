using C__Programming_Project.GameSystems.Entities;

namespace C__Programming_Project.GameSystems.Managers;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                             NOTEBOOK MANAGER                                                                                               ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

internal static class NotebookManager
{
    private const int MaxChars = GameConfiguration.MAX_NOTEBOOK_CHARS;
    private static readonly List<NotebookEntry> Entries = [];

    private static string _playerNote = string.Empty;

    // Structured journal: acts[actIdx][chapterIdx]
    private static readonly string[][] _chapters =
        Enumerable.Range(0, GameConfiguration.NOTEBOOK_MAX_ACTS)
            .Select(_ => new string[GameConfiguration.NOTEBOOK_CHAPTERS_PER_ACT])
            .ToArray();

    private static int _currentActIndex = 0;
    private static int _currentChapterIndex = 0;
    private static bool _isEditing;
    private static bool _isVisible = true;
    private static int _scrollOffset = 0;
    private static bool _hasContentChanged = true;

    // ─────────────────────────────────────────────────────── Properties ───────────────────────────────────────────────────────

    public static IReadOnlyList<NotebookEntry> Notes => Entries.ToArray();
    public static string PlayerNote => GetCurrentChapterText();
    public static string LegacyPlayerNote => _playerNote;
    public static bool IsVisible => _isVisible;
    public static bool IsEditing => _isEditing;
    public static int ScrollOffset => _scrollOffset;
    public static int CurrentActIndex => _currentActIndex;
    public static int CurrentChapterIndex => _currentChapterIndex;
    public static bool HasContentChanged => _hasContentChanged;

    // ────────────────────────────────────────────────────── Visibility ─────────────────────────────────────────────────────

    public static void ToggleVisibility()
    {
        if (_isVisible) _isEditing = false;
        _isVisible = !_isVisible;
        MarkContentChanged();
    }

    public static void SetVisibility(bool visible)
    {
        if (!visible) _isEditing = false;
        _isVisible = visible;
        MarkContentChanged();
    }

    // ──────────────────────────────────────────────────────── Dirty Tracking ──────────────────────────────────────────────────

    public static void MarkContentChanged() => _hasContentChanged = true;
    public static void ClearContentChangedFlag() => _hasContentChanged = false;

    // ───────────────────────────────────────────────────────── Edit Mode ──────────────────────────────────────────────────────

    public static void ToggleEditing()
    {
        if (_isVisible)
        {
            _isEditing = !_isEditing;
            if (_isEditing)
                _scrollOffset = 0;
            MarkContentChanged();
        }
    }

    // ────────────────────────────────────────────────────── Chapter Navigation ──────────────────────────────────────────────────

    public static void SetCurrentChapter(int actIndex, int chapterIndex)
    {
        _currentActIndex = Math.Clamp(actIndex, 0, GameConfiguration.NOTEBOOK_MAX_ACTS - 1);
        _currentChapterIndex = Math.Clamp(chapterIndex, 0, GameConfiguration.NOTEBOOK_CHAPTERS_PER_ACT - 1);
        _scrollOffset = 0;
        MarkContentChanged();
    }

    // Only Act 1 exists in v0.x. Map ranges here when more acts are added.
    private static int GetActIndexFromStoryProgress(int storyProgress) => 0;

    public static void SyncActToStoryProgress(int storyProgress)
    {
        int actIdx = GetActIndexFromStoryProgress(storyProgress);
        if (actIdx != _currentActIndex)
        {
            _currentActIndex = Math.Clamp(actIdx, 0, GameConfiguration.NOTEBOOK_MAX_ACTS - 1);
            _currentChapterIndex = Math.Clamp(_currentChapterIndex, 0, GameConfiguration.NOTEBOOK_CHAPTERS_PER_ACT - 1);
            _scrollOffset = 0;
            MarkContentChanged();
        }
    }

    /// <summary>Selects chapter (1-based). Act derived from story progress.</summary>
    public static void SelectChapterFromHotkey(int storyProgress, int chapterNumber)
    {
        SyncActToStoryProgress(storyProgress);
        int chapterIdx = Math.Clamp(chapterNumber - 1, 0, GameConfiguration.NOTEBOOK_CHAPTERS_PER_ACT - 1);

        if (chapterIdx != _currentChapterIndex)
        {
            _currentChapterIndex = chapterIdx;
            _scrollOffset = 0;
            MarkContentChanged();
        }
    }

    // ────────────────────────────────────────────────────── Entries ──────────────────────────────────────────────────────────

    public static void Add(NotebookEntry entry)
    {
        if (entry == null) return;

        if (string.IsNullOrWhiteSpace(entry.Title))
        {
            Console.Error.WriteLine("[NotebookManager] Warning: Skipped entry with empty title.");
            return;
        }

        if (entry.Title.Length > GameConfiguration.MAX_QUEST_TITLE_LENGTH)
        {
            Console.Error.WriteLine($"[NotebookManager] Warning: Entry title too long, truncating.");
            var truncated = new NotebookEntry(
                entry.Title[..GameConfiguration.MAX_QUEST_TITLE_LENGTH],
                entry.Description);
            Entries.Add(truncated);
            MarkContentChanged();
            return;
        }

        if (Entries.Count >= GameConfiguration.MAX_NOTEBOOK_ENTRIES)
        {
            Console.Error.WriteLine($"[NotebookManager] Warning: Max entries reached. Skipping.");
            return;
        }

        Entries.Add(entry);
        MarkContentChanged();
    }

    public static void AddNote(string title, string description) =>
        Add(new NotebookEntry(title ?? string.Empty, description ?? string.Empty));

    public static void Clear()
    {
        Entries.Clear();
        _isEditing = false;
        _playerNote = string.Empty;

        for (int a = 0; a < _chapters.Length; a++)
            Array.Clear(_chapters[a], 0, _chapters[a].Length);

        _currentActIndex = 0;
        _currentChapterIndex = 0;
        MarkContentChanged();
    }

    public static void SetPlayerNote(string note)
    {
        note ??= string.Empty;
        note = ClampWords(note, GameConfiguration.NOTEBOOK_MAX_WORDS_PER_CHAPTER);
        if (note.Length > MaxChars) note = note[..MaxChars];

        _chapters[_currentActIndex][_currentChapterIndex] = note;
        MarkContentChanged();
    }

    private static string GetCurrentChapterText() =>
        _chapters[_currentActIndex][_currentChapterIndex] ?? string.Empty;

    private static void SetCurrentChapterText(string text) =>
        _chapters[_currentActIndex][_currentChapterIndex] = text ?? string.Empty;

    private static int CountWords(string text) =>
        string.IsNullOrWhiteSpace(text) ? 0 : text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;

    private static string ClampWords(string text, int maxWords)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;
        var parts = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return parts.Length <= maxWords ? text : string.Join(' ', parts.Take(maxWords));
    }

    // ──────────────────────────────────────────────────────── Init ─────────────────────────────────────────────────────────

    public static void InitializeDefaults()
    {
        Clear();
        Add(new NotebookEntry(Loc.Get("defaults.notebook_1_title"), Loc.Get("defaults.notebook_1_desc")));
        Add(new NotebookEntry(Loc.Get("defaults.notebook_2_title"), Loc.Get("defaults.notebook_2_desc")));
        _isVisible = true;
        MarkContentChanged();
    }

    // ────────────────────────────────────────────────────── Input Handling ────────────────────────────────────────────────────

    public static bool HandleNoteInput(ConsoleKeyInfo key)
    {
        if (!_isEditing) return false;

        // Scrolling
        if ((key.Modifiers & ConsoleModifiers.Control) == 0)
        {
            if (key.Key == ConsoleKey.UpArrow)
            {
                if (ScrollUp()) { MarkContentChanged(); return true; }
                return false;
            }
            if (key.Key == ConsoleKey.DownArrow)
            {
                if (ScrollDown()) { MarkContentChanged(); return true; }
                return false;
            }
            if (key.Key is ConsoleKey.PageUp or ConsoleKey.PageDown)
            {
                bool scrolled = false;
                for (int i = 0; i < 5; i++)
                {
                    if (key.Key == ConsoleKey.PageUp ? ScrollUp() : ScrollDown()) scrolled = true;
                    else break;
                }
                if (scrolled) MarkContentChanged();
                return scrolled;
            }
        }

        if ((key.Modifiers & ConsoleModifiers.Control) != 0) return false;

        var current = GetCurrentChapterText();

        if (key.Key == ConsoleKey.Backspace && current.Length > 0)
        {
            SetCurrentChapterText(current[..^1]);
            _scrollOffset = 0;
            MarkContentChanged();
            return true;
        }

        if (key.Key == ConsoleKey.Enter)
        {
            if (WouldExceedWordLimit(current, Environment.NewLine)) return true;
            if (current.Length < MaxChars)
            {
                SetCurrentChapterText(current + Environment.NewLine);
                _scrollOffset = 0;
                MarkContentChanged();
                return true;
            }
        }

        if (key.Key == ConsoleKey.Spacebar)
        {
            if (WouldExceedWordLimit(current, " ")) return true;
            if (current.Length < MaxChars)
            {
                SetCurrentChapterText(current + ' ');
                _scrollOffset = 0;
                MarkContentChanged();
                return true;
            }
        }

        if (!char.IsControl(key.KeyChar))
        {
            var ch = key.KeyChar.ToString();
            if (WouldExceedWordLimit(current, ch)) return true;
            if (current.Length < MaxChars)
            {
                SetCurrentChapterText(current + key.KeyChar);
                _scrollOffset = 0;
                MarkContentChanged();
                return true;
            }
        }

        return false;
    }

    private static bool WouldExceedWordLimit(string current, string append) =>
        CountWords(current + append) > GameConfiguration.NOTEBOOK_MAX_WORDS_PER_CHAPTER;

    public static bool ScrollUp()
    {
        if (!_isEditing || PlayerNote.Length == 0) return false;
        _scrollOffset++;
        return true;
    }

    public static bool ScrollDown()
    {
        if (!_isEditing || _scrollOffset == 0) return false;
        _scrollOffset--;
        return true;
    }

    public static void ClampScrollOffset(int totalWrappedLines, int maxVisibleLines)
    {
        int maxScroll = Math.Max(0, totalWrappedLines - maxVisibleLines);
        _scrollOffset = Math.Clamp(_scrollOffset, 0, maxScroll);
    }

    public static void ResetScroll() => _scrollOffset = 0;

    // ────────────────────────────────────────────────────── Save/Restore ──────────────────────────────────────────────────

    public static List<List<string>> GetChaptersForSave()
    {
        var acts = new List<List<string>>(_chapters.Length);
        for (int a = 0; a < _chapters.Length; a++)
        {
            var list = new List<string>(GameConfiguration.NOTEBOOK_CHAPTERS_PER_ACT);
            for (int c = 0; c < GameConfiguration.NOTEBOOK_CHAPTERS_PER_ACT; c++)
                list.Add(_chapters[a][c] ?? string.Empty);
            acts.Add(list);
        }
        return acts;
    }

    public static void RestoreChaptersFromSave(List<List<string>>? chapters, string? legacyNote)
    {
        for (int a = 0; a < _chapters.Length; a++)
            Array.Clear(_chapters[a], 0, _chapters[a].Length);

        if (chapters != null && chapters.Count > 0)
        {
            int maxActs = Math.Min(chapters.Count, _chapters.Length);
            for (int a = 0; a < maxActs; a++)
            {
                var srcAct = chapters[a];
                if (srcAct == null) continue;

                int maxCh = Math.Min(srcAct.Count, GameConfiguration.NOTEBOOK_CHAPTERS_PER_ACT);
                for (int c = 0; c < maxCh; c++)
                {
                    var txt = srcAct[c] ?? string.Empty;
                    txt = ClampWords(txt, GameConfiguration.NOTEBOOK_MAX_WORDS_PER_CHAPTER);
                    if (txt.Length > MaxChars) txt = txt[..MaxChars];
                    _chapters[a][c] = txt;
                }
            }
        }
        else
        {
            // Legacy migration: old single-note → Act 1 Chapter 1
            _playerNote = legacyNote ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(_playerNote))
            {
                var migrated = ClampWords(_playerNote, GameConfiguration.NOTEBOOK_MAX_WORDS_PER_CHAPTER);
                if (migrated.Length > MaxChars) migrated = migrated[..MaxChars];
                _chapters[0][0] = migrated;
            }
        }

        MarkContentChanged();
    }
}
