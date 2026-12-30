using Microsoft.EntityFrameworkCore;
using Smartwyre.DeveloperTest.Types;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Smartwyre.DeveloperTest.Data;

public class RebateDataStore(AppDbContext dbContext) : IRebateDataStore
{
    public async Task<Rebate?> GetRebateAsync(Guid rebateIdentifier, CancellationToken cancellationToken)
    {
        return await dbContext.Rebates
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Identifier == rebateIdentifier, cancellationToken);
        
    }

    public async Task StoreCalculationResultAsync(RebateCalculation calculation, CancellationToken cancellationToken)
    {
        // dbContext.RebateCalculation.Add(calculation);
        // await dbContext.SaveChangesAsync(); --the method would need to be changed to async for this to work
    }
}
