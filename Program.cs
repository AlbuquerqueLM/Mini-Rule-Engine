using MiniRuleEngine;
using MiniRuleEngine.Rules;

// Exemplo de uso do Rule Engine
var engine = new RuleEngine();

engine.AddRule(new AgeRule(18))
      .AddRule(new SalaryRule(5000))
      .AddRule(new CreditScoreRule(700))
      .AddRule(new EmploymentRule());

// Caso 1: Aprovado
var context1 = new RuleContext
{
    Age = 25,
    Salary = 6000,
    CreditScore = 750,
    HasEmployment = true
};

Console.WriteLine("=== Caso 1: Candidato Aprovado ===");
var result1 = engine.Evaluate(context1);
Console.WriteLine($"Resultado: {(result1.IsValid ? "APROVADO" : "REPROVADO")}");
Console.WriteLine($"Mensagem: {result1.Message}\n");

// Caso 2: Reprovado (idade insuficiente)
var context2 = new RuleContext
{
    Age = 17,
    Salary = 6000,
    CreditScore = 750,
    HasEmployment = true
};

Console.WriteLine("=== Caso 2: Candidato Reprovado (Idade) ===");
var result2 = engine.Evaluate(context2);
Console.WriteLine($"Resultado: {(result2.IsValid ? "APROVADO" : "REPROVADO")}");
Console.WriteLine($"Mensagem: {result2.Message}\n");

// Caso 3: Avaliar todas as regras
var context3 = new RuleContext
{
    Age = 20,
    Salary = 3000,
    CreditScore = 650,
    HasEmployment = false
};

Console.WriteLine("=== Caso 3: Avaliação Completa ===");
var allResults = engine.EvaluateAll(context3);
foreach (var result in allResults)
{
    Console.WriteLine($"{result.RuleName}: {(result.IsValid ? "✓" : "✗")} - {result.Message}");
}

