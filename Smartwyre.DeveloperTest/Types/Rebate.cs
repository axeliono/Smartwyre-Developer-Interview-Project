using System;

namespace Smartwyre.DeveloperTest.Types;

public class Rebate
{
    public Guid Identifier { get; set; }
    public IncentiveType Incentive { get; set; }
    public decimal Amount { get; set; }
    public decimal Percentage { get; set; }

    public Rebate(Guid identifier, IncentiveType incentive, decimal amount, decimal percentage)//should be in primary constructor but this allows existing default constructor in datastore classes
    {
        Identifier = identifier;
        Incentive = incentive;
        Amount = amount;
        Percentage = percentage;
    }
    public Rebate() { } //purely to prevent the need to use parameterized constructor in datastore classes, would not normally use along with parameterized
}
