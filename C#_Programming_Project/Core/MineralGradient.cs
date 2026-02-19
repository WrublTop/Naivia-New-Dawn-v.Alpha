using Spectre.Console;

namespace C__Programming_Project;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                        VERGIUM GRADIENT - Pure Cold Indigo                                                                                 ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝
public static class MineralGradient
{
    /// <summary>
    /// Pure cold indigo gradient - NO warm tones.
    /// Lines 0-9: Light indigo (for top of title art)
    /// Lines 10-19: Medium indigo (middle sections)
    /// Lines 20-34: Deep indigo → near-black (bottom sections)
    /// </summary>
    public static readonly (int R, int G, int B)[] MineralColors =
    [
        // Light Indigo (0-4) - brightest cold tones
        (106, 106, 130), (98, 98, 122), (90, 90, 114), (82, 82, 106), (74, 74, 96),
        
        // Medium Indigo (5-9)
        (70, 70, 90), (66, 66, 84), (62, 62, 80), (58, 58, 76), (54, 54, 72),
        
        // Medium-Dark Indigo (10-14)
        (52, 52, 70), (50, 50, 68), (48, 48, 66), (46, 46, 64), (44, 44, 62),
        
        // Dark Indigo (15-19)
        (42, 42, 60), (40, 40, 58), (38, 38, 56), (36, 36, 54), (34, 34, 52),
        
        // Deep Indigo (20-24)
        (32, 32, 50), (30, 30, 48), (28, 28, 46), (26, 26, 44), (24, 24, 42),
        
        // Very Deep Indigo (25-29)
        (22, 22, 40), (20, 20, 38), (18, 18, 36), (16, 16, 32), (14, 14, 28),
        
        // Near-Black Indigo (30-34)
        (12, 12, 24), (11, 11, 22), (10, 10, 20), (10, 10, 18), (10, 10, 16)
    ];

    // ──────────────────────────────────────────────────────── Health Gradient ───────────────────────────────────────────────────────────

    /// <summary>
    /// Health gradient: Warm orange (healthy) → Blood red (dying)
    /// Based on EmberText (#C15B4D = 193,91,77) progressing to dark blood red
    /// </summary>
    public static readonly (int R, int G, int B)[] HealthGradient =
    [
        (232, 128, 112),  // Intact (100-85%) - bright burnt orange (EmberBright)
        (216, 112, 96),   // Scratched (84-65%) - warm orange (EmberGlow)
        (193, 91, 77),    // Injured (64-45%) - THE base color (EmberText #C15B4D)
        (168, 72, 64),    // Wounded (44-25%) - darker, more red
        (144, 56, 52),    // Critical (24-10%) - deep red
        (120, 40, 40)     // Dying (9-1%) - blood red, nearly brown
    ];

    // ──────────────────────────────────────────────────────── Crystal Dust ───────────────────────────────────────────────────────────

    public static readonly (int R, int G, int B)[] CrystalDustColors =
    [
        (232, 128, 112),  // EmberBright
        (216, 112, 96),   // EmberGlow
        (193, 91, 77),    // EmberText (THE color)
        (168, 122, 104),  // EmberMuted
        (138, 106, 90)    // EmberDim
    ];

    // ──────────────────────────────────────────────────────── Accent ───────────────────────────────────────────────────────────

    public static readonly (int R, int G, int B)[] AccentColors =
    [
        (96, 152, 120),
        (128, 184, 152),
        (160, 96, 104),
        (192, 128, 136)
    ];

    // ──────────────────────────────────────────────────────── Interpolation methods ───────────────────────────────────────────────────────────

    public static (int R, int G, int B) Interpolate(float t, bool compressed = false)
    {
        t = Math.Clamp(t, 0f, 1f);
        t = t < 0.5f ? 4f * t * t * t : 1f - MathF.Pow(-2f * t + 2f, 3f) / 2f;

        if (compressed)
            t = 0.1f + (t * 0.6f); // Map to 10%-70% of gradient (stay in medium tones)

        float palettePos = t * (MineralColors.Length - 1);
        int idx1 = Math.Clamp((int)palettePos, 0, MineralColors.Length - 1);
        int idx2 = Math.Clamp(idx1 + 1, 0, MineralColors.Length - 1);
        float blend = palettePos - idx1;

        var c1 = MineralColors[idx1];
        var c2 = MineralColors[idx2];

        return (
            Math.Clamp((int)(c1.R + (c2.R - c1.R) * blend), 0, 255),
            Math.Clamp((int)(c1.G + (c2.G - c1.G) * blend), 0, 255),
            Math.Clamp((int)(c1.B + (c2.B - c1.B) * blend), 0, 255)
        );
    }

    public static string GetHex(int index, int total, bool compressed = false)
    {
        if (total < 1) throw new ArgumentException("Total must be at least 1", nameof(total));
        index = Math.Clamp(index, 0, total - 1);
        float t = (float)index / Math.Max(1, total - 1);
        var (r, g, b) = Interpolate(t, compressed);
        return $"#{r:X2}{g:X2}{b:X2}";
    }

    public static Color GetColor(int index, int total, bool compressed = false)
    {
        if (total < 1) throw new ArgumentException("Total must be at least 1", nameof(total));
        index = Math.Clamp(index, 0, total - 1);
        float t = (float)index / Math.Max(1, total - 1);
        var (r, g, b) = Interpolate(t, compressed);
        return new Color((byte)r, (byte)g, (byte)b);
    }

    public static Style GetStyle(int index, int total, bool compressed = false)
    {
        return new Style(foreground: GetColor(index, total, compressed));
    }

    public static (int R, int G, int B) GetFaded(int lineIndex, float fadeProgress)
    {
        lineIndex = Math.Clamp(lineIndex, 0, MineralColors.Length - 1);
        fadeProgress = Math.Clamp(fadeProgress, 0f, 1f);
        var c = MineralColors[lineIndex];
        float f = fadeProgress * fadeProgress;
        return (
            Math.Clamp((int)(c.R * f), 0, 255),
            Math.Clamp((int)(c.G * f), 0, 255),
            Math.Clamp((int)(c.B * f), 0, 255)
        );
    }

    // ──────────────────────────────────────────────────────── Health State Colors ───────────────────────────────────────────────────────────

    public static string GetHealthStateColor(GameSystems.Stats.HealthState state)
    {
        int index = (int)state;
        if (index < 0 || index >= HealthGradient.Length)
            return "#5A5A72";
        var (r, g, b) = HealthGradient[index];
        return $"#{r:X2}{g:X2}{b:X2}";
    }

    public static Color GetHealthStateColorObj(GameSystems.Stats.HealthState state)
    {
        int index = (int)state;
        if (index < 0 || index >= HealthGradient.Length)
            return Color.Grey;
        var (r, g, b) = HealthGradient[index];
        return new Color((byte)r, (byte)g, (byte)b);
    }

    public static string GetHealthPercentageColor(float hpPercent)
    {
        hpPercent = Math.Clamp(hpPercent, 0f, 1f);
        if (hpPercent >= 0.85f) return GetHealthStateColor(GameSystems.Stats.HealthState.Intact);
        if (hpPercent >= 0.65f) return GetHealthStateColor(GameSystems.Stats.HealthState.Scratched);
        if (hpPercent >= 0.45f) return GetHealthStateColor(GameSystems.Stats.HealthState.Injured);
        if (hpPercent >= 0.25f) return GetHealthStateColor(GameSystems.Stats.HealthState.Wounded);
        if (hpPercent >= 0.10f) return GetHealthStateColor(GameSystems.Stats.HealthState.Critical);
        return GetHealthStateColor(GameSystems.Stats.HealthState.Dying);
    }
}
