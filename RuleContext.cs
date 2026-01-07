namespace MiniRuleEngine;

/// <summary>
/// Contexto que contém os dados a serem avaliados pelas regras.
/// </summary>
public class RuleContext
{
    public int Age { get; set; }
    public decimal Salary { get; set; }
    public int CreditScore { get; set; }
    public bool HasEmployment { get; set; }
    public Dictionary<string, object> CustomData { get; set; } = new();
}

