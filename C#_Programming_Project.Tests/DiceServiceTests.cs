using C__Programming_Project.GameSystems.Mechanics;
using FluentAssertions;
using Xunit;

namespace C__Programming_Project.Tests;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                        DICE SERVICE TESTS                                                                                                                  ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

public class DiceServiceTests
{
    [Fact]
    public void RollResult_Natural1_IsCriticalFailure()
    {
        // Act
        var result = new RollResult(1, 100, 5); // Huge bonus, low DC

        // Assert
        result.Outcome.Should().Be(RollOutcome.CriticalFailure);
        result.IsSuccess.Should().BeFalse("Natural 1 should always fail");
    }

    [Fact]
    public void RollResult_Natural20_IsCriticalSuccess()
    {
        // Act
        var result = new RollResult(20, -100, 30); // Huge penalty, high DC

        // Assert
        result.Outcome.Should().Be(RollOutcome.CriticalSuccess);
        result.IsSuccess.Should().BeTrue("Natural 20 should always succeed");
    }

    [Theory]
    [InlineData(10, 5, 12, RollOutcome.Success)] // 15 >= 12 -> Success
    [InlineData(5, 5, 12, RollOutcome.Failure)]  // 10 < 12 -> Failure
    public void RollResult_CalculatesOutcomeCorrectly(int roll, int bonus, int dc, RollOutcome expected)
    {
        // Act
        var result = new RollResult(roll, bonus, dc);

        // Assert
        result.Outcome.Should().Be(expected);
    }

    [Fact]
    public void PerformCheck_ReturnsValidResult()
    {
        // Act
        var result = DiceService.PerformCheck(0, DifficultyClass.Confident);

        // Assert
        result.RawRoll.Should().BeInRange(1, 20);
        result.TargetDC.Should().Be(10);
    }
}
