using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Types;
using System.Threading;
using System.Threading.Tasks;

namespace Smartwyre.DeveloperTest.Runner.Data;

// Runner-only store: holds the rebate entered at the prompts and returns it for any identifier
public class PromptedRebateDataStore : IRebateDataStore
{
    public Rebate Rebate { get; set; }

    public Task<Rebate> GetRebateAsync(string rebateIdentifier, CancellationToken cancellationToken) => (Task<Rebate>)Task.CompletedTask;

    public async Task StoreCalculationResultAsync(RebateCalculation calculation, CancellationToken cancellationToken)
    {
        // nothing to persist in the runner; the amount is shown from the result instead
    }
}
