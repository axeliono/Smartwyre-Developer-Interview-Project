namespace Smartwyre.DeveloperTest.Types;

public class RebateCalculation(string identifier, string rebateIdentifier, IncentiveType type, decimal amount)
{
    public int Id { get; set; } //ef autogenerates on insertion
    public string Identifier { get; set; } = identifier;
    public string RebateIdentifier { get; set; } = rebateIdentifier;
    public IncentiveType IncentiveType { get; set; } = type;
    public decimal Amount { get; set; } = amount;
}
