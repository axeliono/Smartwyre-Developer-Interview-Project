using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Incentives.IncentiveCalculators;

public class FixedCashAmountCalculator : IIncentiveCalculator
{
    public IncentiveType Type => IncentiveType.FixedCashAmount;

    public bool TryCalculate(Rebate rebate, Product product, CalculateRebateRequest request, out decimal rebateAmount)
    {
        rebateAmount = 0;
        if(rebate.Amount > 0)
        {
            rebateAmount = rebate.Amount;
            return true;
        }

        return false;
    }

    public bool IsSupportedBy(Product product)
    {
        return product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedCashAmount);
    }
}
