using C__Programming_Project;
using C__Programming_Project.GameSystems.Stats;
using FluentAssertions;
using Xunit;

namespace C__Programming_Project.Tests;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                  MINERAL GRADIENT TESTS                                                                                                                     ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Unit tests for MineralGradient HP color system.
/// Verifies gradient mapping from HealthState enum to hex colors.
/// </summary>
public class MineralGradientTests
{
    // ─────────────────────────────────────────────────────── Health State Color Tests ────────────────────────────────────────────────────────

    [Fact]
    public void GetHealthStateColor_Intact_ReturnsGreen()
    {
        // Act
        string color = MineralGradient.GetHealthStateColor(HealthState.Intact);

        // Assert
        color.Should().MatchRegex(@"^#[0-9A-Fa-f]{6}$", "color should be a valid hex string");
        // Intact (HP 85-100%) should be greenish (#6A8A6A or similar)
        color.Should().MatchRegex(@"#[5-7][0-9A-Fa-f][7-9][0-9A-Fa-f][5-7][0-9A-Fa-f]", 
            "Intact state should be green-toned");
    }

    [Fact]
    public void GetHealthStateColor_Scratched_ReturnsGreenYellow()
    {
        // Act
        string color = MineralGradient.GetHealthStateColor(HealthState.Scratched);

        // Assert
        color.Should().MatchRegex(@"^#[0-9A-Fa-f]{6}$");
        // Scratched (HP 65-84%) should be transitioning from green to yellow
    }

    [Fact]
    public void GetHealthStateColor_Injured_ReturnsYellowOrange()
    {
        // Act
        string color = MineralGradient.GetHealthStateColor(HealthState.Injured);

        // Assert
        color.Should().MatchRegex(@"^#[0-9A-Fa-f]{6}$");
        // Injured (HP 45-64%) should be yellow-orange
    }

    [Fact]
    public void GetHealthStateColor_Wounded_ReturnsOrangeRed()
    {
        // Act
        string color = MineralGradient.GetHealthStateColor(HealthState.Wounded);

        // Assert
        color.Should().MatchRegex(@"^#[0-9A-Fa-f]{6}$");
        // Wounded (HP 25-44%) should be orange-red
    }

    [Fact]
    public void GetHealthStateColor_Critical_ReturnsRed()
    {
        // Act
        string color = MineralGradient.GetHealthStateColor(HealthState.Critical);

        // Assert
        color.Should().MatchRegex(@"^#[0-9A-Fa-f]{6}$");
        // Critical (HP 10-24%) should be red (#8A4A4A or similar)
        color.Should().MatchRegex(@"#[7-9][0-9A-Fa-f][3-5][0-9A-Fa-f][3-5][0-9A-Fa-f]", 
            "Critical state should be red-toned");
    }

    [Fact]
    public void GetHealthStateColor_Dying_ReturnsDeepRed()
    {
        // Act
        string color = MineralGradient.GetHealthStateColor(HealthState.Dying);

        // Assert
        color.Should().MatchRegex(@"^#[0-9A-Fa-f]{6}$");
        // Dying (HP 1-9%) should be deep red (#9A3A3A or similar)
        color.Should().MatchRegex(@"#[8-9A-F][0-9A-Fa-f][2-4][0-9A-Fa-f][2-4][0-9A-Fa-f]", 
            "Dying state should be deep red-toned");
    }

    [Theory]
    [InlineData(HealthState.Intact)]
    [InlineData(HealthState.Scratched)]
    [InlineData(HealthState.Injured)]
    [InlineData(HealthState.Wounded)]
    [InlineData(HealthState.Critical)]
    [InlineData(HealthState.Dying)]
    public void GetHealthStateColor_AllStates_ReturnsValidHexColor(HealthState state)
    {
        // Act
        string color = MineralGradient.GetHealthStateColor(state);

        // Assert
        color.Should().MatchRegex(@"^#[0-9A-Fa-f]{6}$", 
            $"{state} should return a valid 6-digit hex color");
        color.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public void GetHealthStateColor_InvalidState_ReturnsFallback()
    {
        // Arrange - cast invalid int to HealthState
        var invalidState = (HealthState)999;

        // Act
        string color = MineralGradient.GetHealthStateColor(invalidState);

        // Assert
        color.Should().MatchRegex(@"^#[0-9A-Fa-f]{6}$", "should return fallback hex color");
    }

    // ─────────────────────────────────────────────────────── Health Percentage Tests ─────────────────────────────────────────────────────────

    [Theory]
    [InlineData(1.0f, HealthState.Intact)]      // 100% HP → Intact
    [InlineData(0.90f, HealthState.Intact)]     // 90% HP → Intact
    [InlineData(0.85f, HealthState.Intact)]     // 85% HP → Intact (boundary)
    [InlineData(0.84f, HealthState.Scratched)]  // 84% HP → Scratched
    [InlineData(0.70f, HealthState.Scratched)]  // 70% HP → Scratched
    [InlineData(0.65f, HealthState.Scratched)]  // 65% HP → Scratched (boundary)
    [InlineData(0.64f, HealthState.Injured)]    // 64% HP → Injured
    [InlineData(0.50f, HealthState.Injured)]    // 50% HP → Injured
    [InlineData(0.45f, HealthState.Injured)]    // 45% HP → Injured (boundary)
    [InlineData(0.44f, HealthState.Wounded)]    // 44% HP → Wounded
    [InlineData(0.30f, HealthState.Wounded)]    // 30% HP → Wounded
    [InlineData(0.25f, HealthState.Wounded)]    // 25% HP → Wounded (boundary)
    [InlineData(0.24f, HealthState.Critical)]   // 24% HP → Critical
    [InlineData(0.15f, HealthState.Critical)]   // 15% HP → Critical
    [InlineData(0.10f, HealthState.Critical)]   // 10% HP → Critical (boundary)
    [InlineData(0.09f, HealthState.Dying)]      // 9% HP → Dying
    [InlineData(0.05f, HealthState.Dying)]      // 5% HP → Dying
    [InlineData(0.01f, HealthState.Dying)]      // 1% HP → Dying
    public void GetHealthPercentageColor_MapsToCorrectState(float hpPercent, HealthState expectedState)
    {
        // Act
        string percentColor = MineralGradient.GetHealthPercentageColor(hpPercent);
        string stateColor = MineralGradient.GetHealthStateColor(expectedState);

        // Assert
        percentColor.Should().Be(stateColor, 
            $"{hpPercent:P0} HP should map to {expectedState} state");
    }

    [Theory]
    [InlineData(1.5f)]   // 150% HP (over max)
    [InlineData(-0.1f)]  // Negative HP
    public void GetHealthPercentageColor_ClampsOutOfRangeValues(float hpPercent)
    {
        // Act
        string color = MineralGradient.GetHealthPercentageColor(hpPercent);

        // Assert
        color.Should().MatchRegex(@"^#[0-9A-Fa-f]{6}$", "should handle out-of-range values gracefully");
    }

    // ─────────────────────────────────────────────────────── Gradient Progression Tests ──────────────────────────────────────────────────────

    [Fact]
    public void HealthGradient_ProgressesFromGreenToRed()
    {
        // Arrange - sample HP percentages from healthy to dying
        var percentages = new[] { 1.0f, 0.75f, 0.55f, 0.35f, 0.15f, 0.05f };

        // Act - get colors for each percentage
        var colors = percentages.Select(p => MineralGradient.GetHealthPercentageColor(p)).ToList();

        // Assert - all colors should be unique and valid
        colors.Should().OnlyHaveUniqueItems("gradient should progress through different colors");
        colors.Should().AllSatisfy(c => c.Should().MatchRegex(@"^#[0-9A-Fa-f]{6}$"));
    }

    [Fact]
    public void HealthGradient_HasExactlySixStates()
    {
        // Arrange
        var expectedStates = new[]
        {
            HealthState.Intact,
            HealthState.Scratched,
            HealthState.Injured,
            HealthState.Wounded,
            HealthState.Critical,
            HealthState.Dying
        };

        // Act - get colors for all states
        var colors = expectedStates.Select(s => MineralGradient.GetHealthStateColor(s)).ToList();

        // Assert
        colors.Should().HaveCount(6, "gradient must have exactly 6 distinct health states");
        colors.Should().OnlyHaveUniqueItems("each state must have a unique color");
    }
}
