using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data;

public class RebateDataStore : IRebateDataStore
{
    public Rebate GetRebate(string rebateIdentifier)
    {
        // Access database to retrieve account, code removed for brevity 
        return new Rebate();
    }

    public void StoreCalculationResult(RebateCalculation calculation)
    {
        // dbContext.RebateCalculation.Add(calculation);
        // await dbContext.SaveChangesAsync(); --the method would need to be changed to async for this to work
    }
}
