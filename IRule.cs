namespace MiniRuleEngine;

/// <summary>
/// Interface que define o contrato para uma regra de validação.
/// </summary>
public interface IRule
{
    /// <summary>
    /// Avalia a regra com base no contexto fornecido.
    /// </summary>
    /// <param name="context">Contexto contendo os dados a serem avaliados</param>
    /// <returns>Resultado da avaliação da regra</returns>
    RuleResult Evaluate(RuleContext context);
}

