using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Incentives.IncentiveCalculators;

public interface IIncentiveCalculator
{
    IncentiveType Type { get; }
    bool TryCalculate(Rebate rebate, Product product, CalculateRebateRequest request, out decimal rebateAmount);
}
