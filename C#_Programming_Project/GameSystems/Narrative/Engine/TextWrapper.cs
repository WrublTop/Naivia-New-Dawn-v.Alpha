namespace C__Programming_Project.GameSystems.Narrative.Engine;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                            TEXT WRAPPER                                                                                                    ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Intelligent text wrapping that respects Spectre.Console markup tags.
/// Calculates visible length correctly to avoid breaking tags mid-line.
/// </summary>
internal static class TextWrapper
{
    private static readonly string[] NewLineSeparators = ["\r\n", "\r", "\n"];
    public static List<string> Wrap(string text, int maxWidth)
    {
        var result = new List<string>();
        if (string.IsNullOrEmpty(text)) return result;
        maxWidth = Math.Max(20, maxWidth);

        foreach (var paragraph in text.Split(NewLineSeparators, StringSplitOptions.None))
        {
            if (string.IsNullOrWhiteSpace(paragraph)) { result.Add(""); continue; }
            result.AddRange(WrapParagraph(paragraph, maxWidth));
        }
        return result;
    }

    /// <summary>
    /// Wraps text while preserving all whitespace exactly as typed (including multiple and trailing spaces).
    /// Intended for notebook editor rendering.
    /// </summary>
    public static List<string> WrapPreserveWhitespace(string text, int maxWidth)
    {
        var result = new List<string>();
        maxWidth = Math.Max(20, maxWidth);

        if (text is null)
            return result;

        foreach (var paragraph in text.Split(NewLineSeparators, StringSplitOptions.None))
        {
            if (paragraph.Length == 0)
            {
                result.Add(string.Empty);
                continue;
            }

            result.AddRange(WrapParagraphPreserveWhitespace(paragraph, maxWidth));
        }

        return result;
    }

    private static List<string> WrapParagraph(string paragraph, int maxWidth)
    {
        var lines = new List<string>();
        var words = SplitPreservingMarkup(paragraph);
        var currentLine = new System.Text.StringBuilder();
        int currentVisibleLength = 0;

        foreach (var word in words)
        {
            int wordLen = GetVisibleLength(word);
            int projected = currentVisibleLength + (currentVisibleLength > 0 ? 1 : 0) + wordLen;

            if (projected > maxWidth && currentLine.Length > 0)
            {
                lines.Add(currentLine.ToString());
                currentLine.Clear();
                currentVisibleLength = 0;
            }

            if (wordLen > maxWidth)
            {
                if (currentLine.Length > 0) { lines.Add(currentLine.ToString()); currentLine.Clear(); currentVisibleLength = 0; }
                // For simplicity, we don't break long words with tags perfectly yet
                // Fallback to simple split or just overflow slightly
                lines.Add(word);
                continue;
            }

            if (currentLine.Length > 0) { currentLine.Append(' '); currentVisibleLength++; }
            currentLine.Append(word);
            currentVisibleLength += wordLen;
        }

        if (currentLine.Length > 0) lines.Add(currentLine.ToString());
        return lines;
    }

    private static List<string> WrapParagraphPreserveWhitespace(string paragraph, int maxWidth)
    {
        var lines = new List<string>();
        var current = new System.Text.StringBuilder();
        int visible = 0;
        bool inTag = false;

        for (int i = 0; i < paragraph.Length; i++)
        {
            char c = paragraph[i];

            // Handle escaped brackets: [[ → visible [, ]] → visible ]
            if (c == '[' && i + 1 < paragraph.Length && paragraph[i + 1] == '[')
            {
                if (visible >= maxWidth)
                {
                    lines.Add(current.ToString());
                    current.Clear();
                    visible = 0;
                }
                current.Append("[[");
                visible++;
                i++;
                continue;
            }
            if (c == ']' && i + 1 < paragraph.Length && paragraph[i + 1] == ']')
            {
                if (visible >= maxWidth)
                {
                    lines.Add(current.ToString());
                    current.Clear();
                    visible = 0;
                }
                current.Append("]]");
                visible++;
                i++;
                continue;
            }

            if (c == '[') inTag = true;
            if (!inTag)
            {
                // Count each visible char, including spaces.
                if (visible >= maxWidth)
                {
                    lines.Add(current.ToString());
                    current.Clear();
                    visible = 0;
                }
                current.Append(c);
                visible++;
            }
            else
            {
                // Inside markup tag: append but do not count towards visible length.
                current.Append(c);
                if (c == ']') inTag = false;
            }
        }

        lines.Add(current.ToString());
        return lines;
    }

    private static List<string> SplitPreservingMarkup(string text)
    {
        var words = new List<string>();
        var current = new System.Text.StringBuilder();
        bool inTag = false;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            // Handle escaped brackets: [[ and ]] are literal characters, not tags
            if (c == '[' && i + 1 < text.Length && text[i + 1] == '[')
            {
                current.Append("[[");
                i++;
                continue;
            }
            if (c == ']' && i + 1 < text.Length && text[i + 1] == ']')
            {
                current.Append("]]");
                i++;
                continue;
            }

            if (c == '[') { inTag = true; current.Append(c); }
            else if (c == ']') { inTag = false; current.Append(c); }
            else if (c == ' ' && !inTag)
            {
                if (current.Length > 0) { words.Add(current.ToString()); current.Clear(); }
            }
            else current.Append(c);
        }
        if (current.Length > 0) words.Add(current.ToString());
        return words;
    }

    public static int GetVisibleLength(string text)
    {
        if (string.IsNullOrEmpty(text)) return 0;
        int len = 0;
        bool inTag = false;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            // Handle Spectre.Console escaped brackets: [[ displays as [ and ]] displays as ]
            if (c == '[' && i + 1 < text.Length && text[i + 1] == '[')
            {
                // [[ is an escaped literal bracket, counts as 1 visible char
                len++;
                i++; // Skip the next [
                continue;
            }
            if (c == ']' && i + 1 < text.Length && text[i + 1] == ']')
            {
                // ]] is an escaped literal bracket, counts as 1 visible char
                len++;
                i++; // Skip the next ]
                continue;
            }

            if (c == '[') inTag = true;
            else if (c == ']') inTag = false;
            else if (!inTag) len++;
        }
        return len;
    }

    /// <summary>
    /// Returns partial text for typewriter effect, preserving markup.
    /// </summary>
    public static string[] GetPartialText(string[] lines, int charLimit)
    {
        var result = new List<string>();
        int remaining = charLimit;

        foreach (var line in lines)
        {
            if (remaining <= 0) { result.Add(""); continue; }
            int lineLen = GetVisibleLength(line);

            if (lineLen <= remaining)
            {
                result.Add(line);
                remaining -= lineLen;
            }
            else
            {
                result.Add(GetPartialLine(line, remaining));
                remaining = 0;
            }
        }
        return [.. result];
    }

    public static int GetTotalVisibleChars(string[] lines) => lines.Sum(GetVisibleLength);

    private static string GetPartialLine(string line, int maxChars)
    {
        if (maxChars <= 0) return "";
        if (GetVisibleLength(line) <= maxChars) return line;

        var sb = new System.Text.StringBuilder();
        var openTags = new Stack<string>();
        int visibleCount = 0;
        int i = 0;

        while (i < line.Length && visibleCount < maxChars)
        {
            // Handle Spectre.Console escaped brackets: [[ displays as [ and ]] displays as ]
            if (line[i] == '[' && i + 1 < line.Length && line[i + 1] == '[')
            {
                sb.Append("[[");
                visibleCount++;
                i += 2;
                continue;
            }
            if (line[i] == ']' && i + 1 < line.Length && line[i + 1] == ']')
            {
                sb.Append("]]");
                visibleCount++;
                i += 2;
                continue;
            }

            if (line[i] == '[')
            {
                // Found tag start - extract full tag
                int tagEnd = line.IndexOf(']', i);
                if (tagEnd == -1) break; // Malformed tag, stop

                string tag = line.Substring(i, tagEnd - i + 1);
                sb.Append(tag);

                // Track open/close tags
                if (tag == "[/]")
                {
                    if (openTags.Count > 0) openTags.Pop();
                }
                else if (!tag.StartsWith("[/"))
                {
                    openTags.Push(tag);
                }

                i = tagEnd + 1;
            }
            else
            {
                // Regular character
                sb.Append(line[i]);
                visibleCount++;
                i++;
            }
        }

        // Close all open tags to prevent broken markup
        while (openTags.Count > 0)
        {
            openTags.Pop();
            sb.Append("[/]");
        }

        return sb.ToString();
    }
}
