using System;
using Smartwyre.DeveloperTest.Incentives.IncentiveCalculators;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.IncentiveCalculators;

public class AmountPerUomCalculatorTests
{
    private readonly AmountPerUomCalculator _calculator = new();

    [Fact]
    public void IsSupportedBy_ProductSupportsAmountPerUom_True()
    {
        Product product = new(Guid.NewGuid().ToString(), 10m, "eaches", SupportedIncentiveType.AmountPerUom | SupportedIncentiveType.FixedCashAmount);

        var result = _calculator.IsSupportedBy(product);

        Assert.True(result);
    }

    [Fact]
    public void IsSupportedBy_ProductDoesNotSupportAmountPerUom_False()
    {
        Product product = new(Guid.NewGuid().ToString(), 10m, "eaches", SupportedIncentiveType.FixedRateRebate | SupportedIncentiveType.FixedCashAmount);

        var result = _calculator.IsSupportedBy(product);

        Assert.False(result);
    }

    [Fact]
    public void TryCalculate_ZeroRebateAmount_FalseAndZeroRebateAmount()
    {
        // AmountPerUom is valid when Rebate.Amount > 0 and Request.Volume > 0; this checks Rebate.Amount = 0
        Product product = new(Guid.NewGuid().ToString(), 10m, "eaches", SupportedIncentiveType.AmountPerUom);
        Rebate rebate = new(Guid.NewGuid().ToString(), IncentiveType.AmountPerUom, 0, 0.125m);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);
        var result = _calculator.TryCalculate(rebate, product, request, out var rebateAmount);

        Assert.False(result);
        Assert.Equal(0, rebateAmount);
    }

    [Fact]
    public void TryCalculate_ZeroVolume_FalseAndZeroRebateAmount()
    {
        // AmountPerUom is valid when Rebate.Amount > 0 and Request.Volume > 0; this checks Request.Volume = 0
        Product product = new(Guid.NewGuid().ToString(), 10m, "eaches", SupportedIncentiveType.AmountPerUom);
        Rebate rebate = new(Guid.NewGuid().ToString(), IncentiveType.AmountPerUom, 100m, 0.125m);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 0);
        var result = _calculator.TryCalculate(rebate, product, request, out var rebateAmount);

        Assert.False(result);
        Assert.Equal(0, rebateAmount);
    }

    [Fact]
    public void TryCalculate_ValidRebate_TrueAndAmountTimesVolume()
    {
        // Product.Price and Rebate.Percentage are 0 to show AmountPerUom ignores them
        Product product = new(Guid.NewGuid().ToString(), 0, "eaches", SupportedIncentiveType.AmountPerUom);
        Rebate rebate = new(Guid.NewGuid().ToString(), IncentiveType.AmountPerUom, 100m, 0);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);
        var result = _calculator.TryCalculate(rebate, product, request, out var rebateAmount);

        Assert.True(result);
        Assert.Equal(1500m, rebateAmount);
    }
}
