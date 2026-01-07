namespace MiniRuleEngine.Rules;

/// <summary>
/// Regra que valida se a pessoa possui emprego.
/// </summary>
public class EmploymentRule : IRule
{
    public RuleResult Evaluate(RuleContext context)
    {
        if (context.HasEmployment)
        {
            return RuleResult.Success(nameof(EmploymentRule), "Possui emprego");
        }

        return RuleResult.Failure(nameof(EmploymentRule), "Não possui emprego");
    }
}

