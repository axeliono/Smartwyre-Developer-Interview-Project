using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Runner.Data;

// Runner-only store: holds the rebate entered at the prompts and returns it for any identifier
public class PromptedRebateDataStore : IRebateDataStore
{
    public Rebate Rebate { get; set; }

    public Rebate GetRebate(string rebateIdentifier) => Rebate;

    public void StoreCalculationResult(Rebate account, decimal rebateAmount)
    {
        // nothing to persist in the runner; the amount is shown from the result instead
    }
}
