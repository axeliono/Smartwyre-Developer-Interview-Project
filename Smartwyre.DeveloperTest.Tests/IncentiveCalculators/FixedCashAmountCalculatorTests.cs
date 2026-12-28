using System;
using Smartwyre.DeveloperTest.Incentives.IncentiveCalculators;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.IncentiveCalculators;

public class FixedCashAmountCalculatorTests
{
    private readonly FixedCashAmountCalculator _calculator = new();

    [Fact]
    public void IsSupportedBy_ProductSupportsFixedCashAmount_True()
    {
        Product product = new(Guid.NewGuid(), 10m, "tons") { SupportedIncentives = { new(IncentiveType.FixedCashAmount), new(IncentiveType.AmountPerUom) } };

        var result = product.Supports(_calculator.Type);

        Assert.True(result);
    }

    [Fact]
    public void IsSupportedBy_ProductDoesNotSupportFixedCashAmount_False()
    {
        Product product = new(Guid.NewGuid(), 10m, "tons") { SupportedIncentives = { new(IncentiveType.FixedRateRebate), new(IncentiveType.AmountPerUom) } };

        var result = product.Supports(_calculator.Type);

        Assert.False(result);
    }

    [Fact]
    public void TryCalculate_ZeroRebateAmount_FalseAndZeroRebateAmount()
    {
        // FixedCashAmount is valid when Rebate.Amount > 0; this checks Rebate.Amount = 0
        Product product = new(Guid.NewGuid(), 10m, "tons") { SupportedIncentives = { new(IncentiveType.FixedCashAmount) } };
        Rebate rebate = new(Guid.NewGuid(), IncentiveType.FixedCashAmount, 0, 0.125m);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);
        var result = _calculator.TryCalculate(rebate, product, request, out var rebateAmount);

        Assert.False(result);
        Assert.Equal(0, rebateAmount);
    }

    [Fact]
    public void TryCalculate_NegativeRebateAmount_FalseAndZeroRebateAmount()
    {
        // FixedCashAmount is valid when Rebate.Amount > 0; this checks a negative Rebate.Amount (-50)
        Product product = new(Guid.NewGuid(), 10m, "tons") { SupportedIncentives = { new(IncentiveType.FixedCashAmount) } };
        Rebate rebate = new(Guid.NewGuid(), IncentiveType.FixedCashAmount, -50m, 0.125m);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);
        var result = _calculator.TryCalculate(rebate, product, request, out var rebateAmount);

        Assert.False(result);
        Assert.Equal(0, rebateAmount);
    }

    [Fact]
    public void TryCalculate_ValidRebate_TrueAndRebateAmount()
    {
        // Rebate.Percentage and Request.Volume are 0 to show FixedCashAmount ignores them
        Product product = new(Guid.NewGuid(), 10m, "tons") { SupportedIncentives = { new(IncentiveType.FixedCashAmount) } };
        Rebate rebate = new(Guid.NewGuid(), IncentiveType.FixedCashAmount, 100m, 0);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 0);
        var result = _calculator.TryCalculate(rebate, product, request, out var rebateAmount);

        Assert.True(result);
        Assert.Equal(100m, rebateAmount);
    }
}
