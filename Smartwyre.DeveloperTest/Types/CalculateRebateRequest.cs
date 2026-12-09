namespace Smartwyre.DeveloperTest.Types;

public class CalculateRebateRequest(string rebateIdentifier, string productIdentifier, decimal volume)
{
    public string RebateIdentifier { get; set; } = rebateIdentifier;

    public string ProductIdentifier { get; set; } = productIdentifier;

    public decimal Volume { get; set; } = volume;
}