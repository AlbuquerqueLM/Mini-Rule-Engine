namespace MiniRuleEngine.Rules;

/// <summary>
/// Regra que valida se o score de crédito atende ao requisito mínimo.
/// </summary>
public class CreditScoreRule : IRule
{
    private readonly int _minimumCreditScore;

    public CreditScoreRule(int minimumCreditScore)
    {
        _minimumCreditScore = minimumCreditScore;
    }

    public RuleResult Evaluate(RuleContext context)
    {
        if (context.CreditScore >= _minimumCreditScore)
        {
            return RuleResult.Success(nameof(CreditScoreRule), $"Score de crédito {context.CreditScore} atende ao requisito mínimo de {_minimumCreditScore}");
        }

        return RuleResult.Failure(nameof(CreditScoreRule), $"Score de crédito {context.CreditScore} não atende ao requisito mínimo de {_minimumCreditScore}");
    }
}

