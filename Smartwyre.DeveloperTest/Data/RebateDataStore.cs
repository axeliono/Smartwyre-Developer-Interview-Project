using Smartwyre.DeveloperTest.Types;
using System;

namespace Smartwyre.DeveloperTest.Data;

public class RebateDataStore : IRebateDataStore
{
    public Rebate GetRebate(string rebateIdentifier)
    {
        // Access database to retrieve account, code removed for brevity 
        return new Rebate();
    }

    public void StoreCalculationResult(Rebate account, decimal rebateAmount)
    {
        // Update account in database, code removed for brevity
        var calculationRebate = new RebateCalculation(Guid.NewGuid().ToString(), account.Identifier, account.Incentive, rebateAmount);
        // ef core .Add method would go here
        // ef core await SaveChangesAsync method would go here
    }
}
