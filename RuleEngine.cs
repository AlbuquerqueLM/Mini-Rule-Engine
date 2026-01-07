namespace MiniRuleEngine;

/// <summary>
/// Motor de regras que gerencia e avalia uma cadeia de regras usando o padrão Chain of Responsibility.
/// </summary>
public class RuleEngine
{
    private readonly List<IRule> _rules = new();

    /// <summary>
    /// Adiciona uma regra à cadeia de avaliação.
    /// </summary>
    public RuleEngine AddRule(IRule rule)
    {
        _rules.Add(rule);
        return this;
    }

    /// <summary>
    /// Avalia todas as regras em sequência. Retorna o primeiro resultado de falha encontrado.
    /// </summary>
    public RuleResult Evaluate(RuleContext context)
    {
        foreach (var rule in _rules)
        {
            var result = rule.Evaluate(context);
            if (!result.IsValid)
            {
                return result;
            }
        }

        return RuleResult.Success("AllRules", "Todas as regras foram aprovadas");
    }

    /// <summary>
    /// Avalia todas as regras e retorna uma lista com todos os resultados.
    /// </summary>
    public List<RuleResult> EvaluateAll(RuleContext context)
    {
        return _rules.Select(rule => rule.Evaluate(context)).ToList();
    }
}

