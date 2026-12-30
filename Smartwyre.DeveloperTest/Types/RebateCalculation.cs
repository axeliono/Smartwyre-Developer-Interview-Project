using System;

namespace Smartwyre.DeveloperTest.Types;

public class RebateCalculation(Guid identifier, Guid rebateIdentifier, Guid productIdentifier, IncentiveType type, decimal amount)
{
    public long Id { get; set; }
    public Guid Identifier { get; set; } = identifier;
    public Guid RebateIdentifier { get; set; } = rebateIdentifier;
    public Guid ProductIdentifier { get; set; } = productIdentifier;
    public IncentiveType IncentiveType { get; set; } = type;
    public decimal Amount { get; set; } = amount;
}
