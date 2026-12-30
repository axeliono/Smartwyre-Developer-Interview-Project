using System;

namespace Smartwyre.DeveloperTest.Types;

public class Rebate(Guid identifier, IncentiveType incentiveType, decimal amount, decimal percentage)
{
    public long Id { get; set; }
    public Guid Identifier { get; set; } = identifier;
    public IncentiveType IncentiveType { get; set; } = incentiveType;
    public decimal Amount { get; set; } = amount;
    public decimal Percentage { get; set; } = percentage;
}
