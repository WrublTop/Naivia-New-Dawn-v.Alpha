namespace C__Programming_Project;

/// <summary>
/// Scroll state for a text region with auto-follow during typewriter.
/// </summary>
internal class ScrollManager
{
    private int _scrollOffset;
    private int _totalLines;
    private int _visibleLines;
    private bool _userScrolled;

    public int ScrollOffset => _scrollOffset;

    public void Update(int totalLines, int visibleLines, bool isTypewriting)
    {
        _totalLines = totalLines;
        _visibleLines = visibleLines;

        int maxScroll = Math.Max(0, totalLines - visibleLines);

        if (isTypewriting && !_userScrolled)
            _scrollOffset = maxScroll;

        _scrollOffset = Math.Clamp(_scrollOffset, 0, maxScroll);
    }

    public bool ScrollUp(int lines = 1)
    {
        if (_scrollOffset <= 0) return false;
        int old = _scrollOffset;
        _scrollOffset = Math.Max(0, _scrollOffset - lines);
        _userScrolled = true;
        return old != _scrollOffset;
    }

    public bool ScrollDown(int lines = 1)
    {
        int maxScroll = Math.Max(0, _totalLines - _visibleLines);
        if (_scrollOffset >= maxScroll) return false;
        int old = _scrollOffset;
        _scrollOffset = Math.Min(maxScroll, _scrollOffset + lines);
        _userScrolled = true;
        return old != _scrollOffset;
    }

    public void Reset()
    {
        _scrollOffset = 0;
        _userScrolled = false;
    }

    public void ScrollToBottom()
    {
        _scrollOffset = Math.Max(0, _totalLines - _visibleLines);
        _userScrolled = true;
    }
}
