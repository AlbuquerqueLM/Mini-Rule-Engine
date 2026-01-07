namespace MiniRuleEngine.Rules;

/// <summary>
/// Regra que valida se o salário atende ao requisito mínimo.
/// </summary>
public class SalaryRule : IRule
{
    private readonly decimal _minimumSalary;

    public SalaryRule(decimal minimumSalary)
    {
        _minimumSalary = minimumSalary;
    }

    public RuleResult Evaluate(RuleContext context)
    {
        if (context.Salary >= _minimumSalary)
        {
            return RuleResult.Success(nameof(SalaryRule), $"Salário {context.Salary:C} atende ao requisito mínimo de {_minimumSalary:C}");
        }

        return RuleResult.Failure(nameof(SalaryRule), $"Salário {context.Salary:C} não atende ao requisito mínimo de {_minimumSalary:C}");
    }
}

