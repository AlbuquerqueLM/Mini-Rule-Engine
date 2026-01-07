using MiniRuleEngine;
using MiniRuleEngine.Rules;
using Xunit;

namespace MiniRuleEngine.Tests;

public class RuleEngineTests
{
    [Fact]
    public void Evaluate_WhenAllRulesPass_ShouldReturnSuccess()
    {
        // Arrange
        var engine = new RuleEngine();
        engine.AddRule(new AgeRule(18))
              .AddRule(new SalaryRule(5000))
              .AddRule(new CreditScoreRule(700));

        var context = new RuleContext
        {
            Age = 25,
            Salary = 6000,
            CreditScore = 750
        };

        // Act
        var result = engine.Evaluate(context);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Evaluate_WhenFirstRuleFails_ShouldReturnFailure()
    {
        // Arrange
        var engine = new RuleEngine();
        engine.AddRule(new AgeRule(18))
              .AddRule(new SalaryRule(5000));

        var context = new RuleContext
        {
            Age = 17,
            Salary = 6000
        };

        // Act
        var result = engine.Evaluate(context);

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal("AgeRule", result.RuleName);
    }

    [Fact]
    public void Evaluate_WhenMiddleRuleFails_ShouldReturnFailure()
    {
        // Arrange
        var engine = new RuleEngine();
        engine.AddRule(new AgeRule(18))
              .AddRule(new SalaryRule(5000))
              .AddRule(new CreditScoreRule(700));

        var context = new RuleContext
        {
            Age = 25,
            Salary = 3000,
            CreditScore = 750
        };

        // Act
        var result = engine.Evaluate(context);

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal("SalaryRule", result.RuleName);
    }

    [Fact]
    public void EvaluateAll_ShouldReturnAllResults()
    {
        // Arrange
        var engine = new RuleEngine();
        engine.AddRule(new AgeRule(18))
              .AddRule(new SalaryRule(5000));

        var context = new RuleContext
        {
            Age = 20,
            Salary = 3000
        };

        // Act
        var results = engine.EvaluateAll(context);

        // Assert
        Assert.Equal(2, results.Count);
        Assert.True(results[0].IsValid); // AgeRule passa
        Assert.False(results[1].IsValid); // SalaryRule falha
    }
}

