using Smartwyre.DeveloperTest.Types;
using System.Threading;
using System.Threading.Tasks;

namespace Smartwyre.DeveloperTest.Data;

public interface IRebateDataStore
{
    Task<Rebate?> GetRebateAsync(string rebateIdentifier, CancellationToken cancellationToken);
    Task StoreCalculationResultAsync(RebateCalculation calculation, CancellationToken cancellationToken);
}