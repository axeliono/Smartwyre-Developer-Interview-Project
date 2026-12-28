using Smartwyre.DeveloperTest.Types;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Smartwyre.DeveloperTest.Data;

public class RebateDataStore : IRebateDataStore
{
    public Task<Rebate?> GetRebateAsync(Guid rebateIdentifier, CancellationToken cancellationToken)
    {
        // Access database to retrieve account, code removed for brevity 
        var rebate = new Rebate();
        return Task.FromResult<Rebate?>(rebate);
    }

    public async Task StoreCalculationResultAsync(RebateCalculation calculation, CancellationToken cancellationToken)
    {
        // dbContext.RebateCalculation.Add(calculation);
        // await dbContext.SaveChangesAsync(); --the method would need to be changed to async for this to work
    }
}
