using System;

namespace Smartwyre.DeveloperTest.Types;

public class CalculateRebateRequest(Guid rebateIdentifier, Guid productIdentifier, decimal volume)
{
    public Guid RebateIdentifier { get; set; } = rebateIdentifier;

    public Guid ProductIdentifier { get; set; } = productIdentifier;

    public decimal Volume { get; set; } = volume;
}