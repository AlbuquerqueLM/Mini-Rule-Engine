# Mini Rule Engine


Já precisei avaliar regras condicionais complexas em vários projetos, e sempre acabava com código cheio de `if-else` aninhados que ficava difícil de manter. Quando uma nova regra aparecia, tinha que mexer em vários lugares do código, e isso sempre gerava bugs.

Criei um motor de regras simples que permite encadear condições de forma elegante. Cada regra é independente e pode ser combinada com outras usando padrões de design como Strategy e Chain of Responsibility. Isso torna o código muito mais limpo e fácil de estender.

## O Conceito Técnico

O projeto demonstra dois padrões de design clássicos:

- **Strategy Pattern**: Cada regra é uma estratégia independente que pode ser trocada sem afetar o resto do sistema
- **Chain of Responsibility**: As regras são encadeadas, e cada uma decide se processa a requisição ou passa para a próxima

Isso permite criar fluxos de validação complexos de forma declarativa e testável.

## O Uso:

```csharp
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

var result = engine.Evaluate(context);
Console.WriteLine($"Aprovado: {result.IsValid}");
```

## Estrutura

- `IRule`: Interface que define o contrato de uma regra
- `RuleEngine`: Motor principal que gerencia e avalia as regras
- `RuleContext`: Contexto com os dados a serem avaliados
- `RuleResult`: Resultado da avaliação


