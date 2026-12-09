using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Incentives.IncentiveCalculators;

public class FixedRateRebateCalculator : IIncentiveCalculator
{
    public IncentiveType Type => IncentiveType.FixedRateRebate;

    public bool TryCalculate(Rebate rebate, Product product, CalculateRebateRequest request, out decimal rebateAmount)
    {
        rebateAmount = 0;
        if (rebate.Percentage > 0 && product.Price > 0 && request.Volume > 0)
        {
            rebateAmount = product.Price * rebate.Percentage * request.Volume;
            return true;
        }

        return false;
    }

    public bool IsSupportedBy(Product product)
    {
        return product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedRateRebate);
    }
}
