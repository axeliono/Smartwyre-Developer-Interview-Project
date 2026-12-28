using System;
using Smartwyre.DeveloperTest.Incentives.IncentiveCalculators;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.IncentiveCalculators;

public class FixedRateRebateCalculatorTests
{
    private readonly FixedRateRebateCalculator _calculator = new();

    [Fact]
    public void IsSupportedBy_ProductSupportsFixedRateRebate_True()
    {
        Product product = new(Guid.NewGuid(), 10m, "tons") { SupportedIncentives = { new(IncentiveType.FixedRateRebate), new(IncentiveType.AmountPerUom) } };

        var result = product.Supports(_calculator.Type);

        Assert.True(result);
    }

    [Fact]
    public void IsSupportedBy_ProductDoesNotSupportFixedRateRebate_False()
    {
        Product product = new(Guid.NewGuid(), 10m, "tons") { SupportedIncentives = { new(IncentiveType.AmountPerUom), new(IncentiveType.FixedCashAmount) } };

        var result = product.Supports(_calculator.Type);

        Assert.False(result);
    }

    [Fact]
    public void TryCalculate_ZeroPercentage_FalseAndZeroRebateAmount()
    {
        // FixedRateRebate is valid when Rebate.Percentage > 0, Product.Price > 0 and Request.Volume > 0; this checks Rebate.Percentage = 0
        Product product = new(Guid.NewGuid(), 10m, "tons") { SupportedIncentives = { new(IncentiveType.FixedRateRebate) } };
        Rebate rebate = new(Guid.NewGuid(), IncentiveType.FixedRateRebate, 100m, 0);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);
        var result = _calculator.TryCalculate(rebate, product, request, out var rebateAmount);

        Assert.False(result);
        Assert.Equal(0, rebateAmount);
    }

    [Fact]
    public void TryCalculate_ZeroProductPrice_FalseAndZeroRebateAmount()
    {
        // FixedRateRebate is valid when Rebate.Percentage > 0, Product.Price > 0 and Request.Volume > 0; this checks Product.Price = 0
        Product product = new(Guid.NewGuid(), 0, "tons") { SupportedIncentives = { new(IncentiveType.FixedRateRebate) } };
        Rebate rebate = new(Guid.NewGuid(), IncentiveType.FixedRateRebate, 100m, 0.125m);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);
        var result = _calculator.TryCalculate(rebate, product, request, out var rebateAmount);

        Assert.False(result);
        Assert.Equal(0, rebateAmount);
    }

    [Fact]
    public void TryCalculate_ZeroVolume_FalseAndZeroRebateAmount()
    {
        // FixedRateRebate is valid when Rebate.Percentage > 0, Product.Price > 0 and Request.Volume > 0; this checks Request.Volume = 0
        Product product = new(Guid.NewGuid(), 10m, "tons") { SupportedIncentives = { new(IncentiveType.FixedRateRebate) } };
        Rebate rebate = new(Guid.NewGuid(), IncentiveType.FixedRateRebate, 100m, 0.125m);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 0);
        var result = _calculator.TryCalculate(rebate, product, request, out var rebateAmount);

        Assert.False(result);
        Assert.Equal(0, rebateAmount);
    }

    [Fact]
    public void TryCalculate_ValidRebate_TrueAndPriceTimesPercentageTimesVolume()
    {
        // Rebate.Amount is 0 to show FixedRateRebate ignores it
        Product product = new(Guid.NewGuid(), 10m, "tons") { SupportedIncentives = { new(IncentiveType.FixedRateRebate) } };
        Rebate rebate = new(Guid.NewGuid(), IncentiveType.FixedRateRebate, 0, 0.125m);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);
        var result = _calculator.TryCalculate(rebate, product, request, out var rebateAmount);

        Assert.True(result);
        Assert.Equal(18.75m, rebateAmount);
    }
}
