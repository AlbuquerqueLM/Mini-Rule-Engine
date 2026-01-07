namespace MiniRuleEngine.Rules;

/// <summary>
/// Regra que valida se a idade atende ao requisito mínimo.
/// </summary>
public class AgeRule : IRule
{
    private readonly int _minimumAge;

    public AgeRule(int minimumAge)
    {
        _minimumAge = minimumAge;
    }

    public RuleResult Evaluate(RuleContext context)
    {
        if (context.Age >= _minimumAge)
        {
            return RuleResult.Success(nameof(AgeRule), $"Idade {context.Age} atende ao requisito mínimo de {_minimumAge}");
        }

        return RuleResult.Failure(nameof(AgeRule), $"Idade {context.Age} não atende ao requisito mínimo de {_minimumAge}");
    }
}

