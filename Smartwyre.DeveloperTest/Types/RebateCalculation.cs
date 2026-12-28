using System;

namespace Smartwyre.DeveloperTest.Types;

public class RebateCalculation(Guid identifier, Guid rebateIdentifier, IncentiveType type, decimal amount)
{
    public int Id { get; set; } //ef autogenerates on insertion
    public Guid Identifier { get; set; } = identifier;
    public Guid RebateIdentifier { get; set; } = rebateIdentifier;
    public IncentiveType IncentiveType { get; set; } = type;
    public decimal Amount { get; set; } = amount;
}
