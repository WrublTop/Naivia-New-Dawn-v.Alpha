using C__Programming_Project.GameSystems.Stats;
using FluentAssertions;
using Xunit;

namespace C__Programming_Project.Tests;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                  CLASS REGISTRY TESTS                                                                                                                       ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Unit tests for ClassRegistry class (v0.4 update).
/// Verifies class bonuses for Vigor/Insight/Resolve match specification.
/// </summary>
public class ClassRegistryTests
{
    // ───────────────────────────────────────────────────── Class Modifier Tests ───────────────────────────────────────────────────────

    [Theory]
    [InlineData("Warrior", 2, 0, 1)]
    [InlineData("Mage", 0, 2, 1)]
    [InlineData("Ranger", 1, 2, 0)]
    [InlineData("Cleric", 1, 1, 1)]
    [InlineData("Bard", 0, 1, 2)]
    [InlineData("Pacifist", 0, 2, 3)]
    public void GetClassModifiers_ReturnsCorrectBonuses(
        string className, int expectedVigor, int expectedInsight, int expectedResolve)
    {
        // Act
        var modifiers = ClassRegistry.GetClassModifiers(className);

        // Assert
        modifiers.ClassName.Should().Be(className, "ClassName should match input");
        modifiers.BonusVigor.Should().Be(expectedVigor, $"{className} Vigor bonus should be {expectedVigor}");
        modifiers.BonusInsight.Should().Be(expectedInsight, $"{className} Insight bonus should be {expectedInsight}");
        modifiers.BonusResolve.Should().Be(expectedResolve, $"{className} Resolve bonus should be {expectedResolve}");
    }

    [Fact]
    public void GetClassModifiers_Warrior_HasCorrectDescription()
    {
        // Act
        var modifiers = ClassRegistry.GetClassModifiers("Warrior");

        // Assert
        modifiers.Description.Should().NotBeNullOrWhiteSpace("Warrior should have a description");
    }

    // ──────────────────────────────────────────────────────── Unknown Class Handling ──────────────────────────────────────────────────

    [Fact]
    public void GetClassModifiers_UnknownClass_ReturnsDefaults()
    {
        // Act
        var modifiers = ClassRegistry.GetClassModifiers("InvalidClass123");

        // Assert
        modifiers.ClassName.Should().Be("Unknown");
        modifiers.BonusVigor.Should().Be(0);
        modifiers.BonusInsight.Should().Be(0);
        modifiers.BonusResolve.Should().Be(0);
    }

    // ───────────────────────────────────────────────────── Player Class List Tests ────────────────────────────────────────────────────

    [Fact]
    public void GetPlayerClasses_ReturnsCorrectCount()
    {
        // Act
        var playerClasses = ClassRegistry.GetPlayerClasses();

        // Assert
        playerClasses.Should().HaveCount(5, "Should have 5 player-selectable classes");
    }

    [Fact]
    public void GetPlayerClasses_ExcludesPacifist()
    {
        // Act
        var playerClasses = ClassRegistry.GetPlayerClasses();

        // Assert
        playerClasses.Should().NotContain("Pacifist", "Pacifist should be NPC-only");
    }
}