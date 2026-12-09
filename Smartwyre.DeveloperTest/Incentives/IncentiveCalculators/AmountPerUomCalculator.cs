using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Incentives.IncentiveCalculators;

public class AmountPerUomCalculator : IIncentiveCalculator
{
    public IncentiveType Type => IncentiveType.AmountPerUom;

    public bool TryCalculate(Rebate rebate, Product product, CalculateRebateRequest request, out decimal rebateAmount)
    {
        rebateAmount = 0;
        if (rebate.Amount > 0 && request.Volume > 0)
        {
            rebateAmount = rebate.Amount * request.Volume;
            return true;
        }

        return false;
    }

    public bool IsSupportedBy(Product product)
    {
        return product.SupportedIncentives.HasFlag(SupportedIncentiveType.AmountPerUom);
    }
}
