using C__Programming_Project.GameSystems.Stats;

namespace C__Programming_Project;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                         UI COMPONENTS                                                                                                      ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Reusable visual components for terminal UI.
/// Provides HP bars, stat displays, and other visual elements.
/// </summary>
internal static class UIComponents
{
    /// <summary>
    /// Creates a segmented HP bar with gradient color coding based on health percentage.
    /// Uses ♠ for filled segments, ░ for empty segments.
    /// Color transitions: Green (healthy) → Yellow → Orange → Red (critical).
    /// </summary>
    /// <param name="current">Current HP value</param>
    /// <param name="max">Maximum HP value</param>
    /// <param name="segments">Number of segments in the bar (default 10)</param>
    /// <returns>Formatted HP bar string with Spectre.Console markup</returns>
    public static string CreateSegmentedHPBar(int current, int max, int segments = 10)
    {
        if (max == 0) return new string('░', segments);

        int filled = (int)((current / (float)max) * segments);
        filled = Math.Clamp(filled, 0, segments);

        // Use gradient color based on HP percentage
        float percent = current / (float)max;
        string color = MineralGradient.GetHealthPercentageColor(percent);

        // Use spades (♠) for filled, light shade for empty
        return $"[{color}]{new string('♠', filled)}{new string('░', segments - filled)}[/]";
    }

    /// <summary>
    /// Creates a detailed HP bar with percentage and filled blocks using health state gradient.
    /// Example: "HP: ████████░░ 85%" (color varies from green to red)
    /// </summary>
    /// <param name="current">Current HP value</param>
    /// <param name="max">Maximum HP value</param>
    /// <param name="maxWidth">Maximum width for the bar portion (default 10)</param>
    /// <returns>Formatted detailed HP bar with percentage</returns>
    public static string CreateDetailedHPBar(int current, int max, int maxWidth = 10)
    {
        if (max == 0) return $"HP: {new string('░', maxWidth)} 0%";

        float percent = (float)current / max;
        string color = MineralGradient.GetHealthPercentageColor(percent);

        int filled = (int)(percent * maxWidth);
        filled = Math.Clamp(filled, 0, maxWidth);

        string bar = new string('█', filled) + new string('░', maxWidth - filled);
        return $"HP: [{color}]{bar}[/] {percent:P0}";
    }

    /// <summary>
    /// Gets health indicator symbol with gradient color based on HP percentage.
    /// ● (healthy, HP > 70%), ◐ (injured, HP 30-70%), ○ (critical, HP less than 30%)
    /// </summary>
    /// <param name="current">Current HP</param>
    /// <param name="max">Maximum HP</param>
    /// <returns>Colored health indicator symbol with markup</returns>
    public static string GetHealthIndicator(int current, int max)
    {
        if (max == 0) return $"[{Theme.VergiumMid}]○[/]";

        float percent = (float)current / max;
        string color = MineralGradient.GetHealthPercentageColor(percent);
        string symbol = percent > 0.7f ? "●" : percent > 0.3f ? "◐" : "○";

        return $"[{color}]{symbol}[/]";
    }

    /// <summary>
    /// Gets the full health state name with gradient color for display.
    /// Example: "INTACT" (green), "WOUNDED" (orange), "DYING" (red)
    /// </summary>
    /// <param name="state">Current HealthState enum value</param>
    /// <returns>Colored health state name</returns>
    public static string GetHealthStateName(HealthState state)
    {
        string color = MineralGradient.GetHealthStateColor(state);
        string name = state switch
        {
            HealthState.Intact => Loc.Get("health.intact"),
            HealthState.Scratched => Loc.Get("health.scratched"),
            HealthState.Injured => Loc.Get("health.injured"),
            HealthState.Wounded => Loc.Get("health.wounded"),
            HealthState.Critical => Loc.Get("health.critical"),
            HealthState.Dying => Loc.Get("health.dying"),
            HealthState.Dead => Loc.Get("health.dead"),
            _ => Loc.Get("health.unknown")
        };

        return $"[{color}]{name}[/]";
    }
}
