namespace MiniRuleEngine;

/// <summary>
/// Resultado da avaliação de uma regra.
/// </summary>
public class RuleResult
{
    public bool IsValid { get; set; }
    public string Message { get; set; } = string.Empty;
    public string RuleName { get; set; } = string.Empty;

    public static RuleResult Success(string ruleName, string message = "")
    {
        return new RuleResult
        {
            IsValid = true,
            Message = message,
            RuleName = ruleName
        };
    }

    public static RuleResult Failure(string ruleName, string message)
    {
        return new RuleResult
        {
            IsValid = false,
            Message = message,
            RuleName = ruleName
        };
    }
}

