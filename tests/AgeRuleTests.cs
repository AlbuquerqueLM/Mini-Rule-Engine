using MiniRuleEngine;
using MiniRuleEngine.Rules;
using Xunit;

namespace MiniRuleEngine.Tests;

public class AgeRuleTests
{
    [Fact]
    public void Evaluate_WhenAgeIsAboveMinimum_ShouldReturnSuccess()
    {
        // Arrange
        var rule = new AgeRule(18);
        var context = new RuleContext { Age = 25 };

        // Act
        var result = rule.Evaluate(context);

        // Assert
        Assert.True(result.IsValid);
        Assert.Contains("atende ao requisito", result.Message);
    }

    [Fact]
    public void Evaluate_WhenAgeIsBelowMinimum_ShouldReturnFailure()
    {
        // Arrange
        var rule = new AgeRule(18);
        var context = new RuleContext { Age = 17 };

        // Act
        var result = rule.Evaluate(context);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("não atende ao requisito", result.Message);
    }

    [Fact]
    public void Evaluate_WhenAgeIsExactlyMinimum_ShouldReturnSuccess()
    {
        // Arrange
        var rule = new AgeRule(18);
        var context = new RuleContext { Age = 18 };

        // Act
        var result = rule.Evaluate(context);

        // Assert
        Assert.True(result.IsValid);
    }
}

