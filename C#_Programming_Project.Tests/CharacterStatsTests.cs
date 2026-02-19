using C__Programming_Project.GameSystems.Stats;
using FluentAssertions;
using Xunit;

namespace C__Programming_Project.Tests;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                   CHARACTER STATS TESTS                                                                                                                     ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Unit tests for CharacterStats class (v0.4 update).
/// Covers XP formulas, property validation, level-up logic, and modifier calculations.
/// </summary>
public class CharacterStatsTests
{
    // ─────────────────────────────────────────────────────── XP Formula Tests ────────────────────────────────────────────────────────

    [Theory]
    [InlineData(1, 100)]       // Level 1 = 100 XP
    [InlineData(10, 3162)]     // Level 10 = 3,162 XP
    [InlineData(50, 35355)]    // Level 50 = 35,355 XP
    [InlineData(25, 12500)]    // Level 25 = 12,500 XP (midpoint)
    public void CalculateXPRequired_ReturnsCorrectValue(int level, int expectedXP)
    {
        // Act
        int xp = CharacterStats.CalculateXPRequired(level);

        // Assert
        xp.Should().Be(expectedXP, $"Level {level} should require {expectedXP} XP");
    }

    // ────────────────────────────────────────────────────── Property Validation Tests ─────────────────────────────────────────────────

    [Fact]
    public void Vigor_CannotBeNegativeOrZero()
    {
        // Arrange
        var stats = new CharacterStats();

        // Act
        stats.Vigor = -5;

        // Assert
        stats.Vigor.Should().Be(1, "Vigor should clamp to minimum of 1");
    }

    [Fact]
    public void Insight_CannotBeNegativeOrZero()
    {
        // Arrange
        var stats = new CharacterStats();

        // Act
        stats.Insight = 0;

        // Assert
        stats.Insight.Should().Be(1, "Insight should clamp to minimum of 1");
    }

    [Fact]
    public void Resolve_CannotBeNegativeOrZero()
    {
        // Arrange
        var stats = new CharacterStats();

        // Act
        stats.Resolve = -1;

        // Assert
        stats.Resolve.Should().Be(1, "Resolve should clamp to minimum of 1");
    }

    [Fact]
    public void MaxHP_CalculatedFromVigor()
    {
        // Arrange
        var stats = new CharacterStats();
        
        // Act - Set Vigor to 1 (Base HP 40 + 12 = 52)
        stats.Vigor = 1;
        int hp1 = stats.MaxHP;
        
        // Act - Set Vigor to 5 (Base HP 40 + 60 = 100)
        stats.Vigor = 5;
        int hp5 = stats.MaxHP;

        // Assert
        hp1.Should().Be(52, "MaxHP for Vigor 1 should be 52");
        hp5.Should().Be(100, "MaxHP for Vigor 5 should be 100");
    }

    // ──────────────────────────────────────────────────────── Modifier Tests ──────────────────────────────────────────────────────────

    [Theory]
    [InlineData(1, -2)]
    [InlineData(2, -2)]
    [InlineData(3, -1)]
    [InlineData(4, -1)]
    [InlineData(5, 0)]
    [InlineData(6, 0)]
    [InlineData(7, 1)]
    [InlineData(8, 1)]
    [InlineData(9, 2)]
    [InlineData(10, 2)]
    [InlineData(11, 3)]
    [InlineData(12, 3)]
    [InlineData(13, 4)]
    [InlineData(20, 4)]
    public void GetModifier_ReturnsCorrectValue(int statValue, int expectedModifier)
    {
        // Arrange
        var stats = new CharacterStats();

        // Act
        int modifier = stats.GetModifier(statValue);

        // Assert
        modifier.Should().Be(expectedModifier, $"Stat {statValue} should have modifier {expectedModifier}");
    }

    // ───────────────────────────────────────────────────────── Helper Method Tests ────────────────────────────────────────────────────

    [Fact]
    public void Heal_IncreasesCurrentHP()
    {
        // Arrange
        var stats = new CharacterStats(); // Vigor 1 -> MaxHP 52
        stats.CurrentHP = 10;

        // Act
        stats.Heal(20);

        // Assert
        stats.CurrentHP.Should().Be(30, "Healing should increase CurrentHP");
    }

    [Fact]
    public void Heal_CannotExceedMaxHP()
    {
        // Arrange
        var stats = new CharacterStats(); // Vigor 1 -> MaxHP 52
        stats.CurrentHP = 50;

        // Act
        stats.Heal(50);

        // Assert
        stats.CurrentHP.Should().Be(52, "Healing should not exceed MaxHP");
    }

    [Fact]
    public void TakeDamage_DecreasesCurrentHP()
    {
        // Arrange
        var stats = new CharacterStats(); // Vigor 1 -> MaxHP 52
        stats.CurrentHP = 50;

        // Act
        stats.TakeDamage(20);

        // Assert
        stats.CurrentHP.Should().Be(30, "Damage should decrease CurrentHP");
    }
}