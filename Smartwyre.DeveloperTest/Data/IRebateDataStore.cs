using Smartwyre.DeveloperTest.Types;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Smartwyre.DeveloperTest.Data;

public interface IRebateDataStore
{
    Task<Rebate?> GetRebateAsync(Guid rebateIdentifier, CancellationToken cancellationToken);
    Task StoreCalculationResultAsync(RebateCalculation calculation, CancellationToken cancellationToken);
}