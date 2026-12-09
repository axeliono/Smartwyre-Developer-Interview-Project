using System;
using Moq;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Incentives.IncentiveCalculators;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.Services;

// Tests the order RebateService runs its checks in and the result it returns for each.
// The rules for each incentive type are tested in the calculator test classes.
public class RebateServiceTests
{
    private readonly Mock<IRebateDataStore> _mockRebateDataStore = new();
    private readonly Mock<IProductDataStore> _mockProductDataStore = new();
    private readonly RebateService _service;

    public RebateServiceTests()
    {
        IIncentiveCalculator[] incentiveCalculators = [new FixedCashAmountCalculator(), new FixedRateRebateCalculator(), new AmountPerUomCalculator()];
        _service = new RebateService(_mockRebateDataStore.Object, _mockProductDataStore.Object, incentiveCalculators);
    }

    [Fact]
    public void CalculateRebateResult_NullRebate_RebateNotFoundErrorTypeResult()
    {
        var product = new Product(Guid.NewGuid().ToString(), 10m, "eaches", SupportedIncentiveType.AmountPerUom | SupportedIncentiveType.FixedCashAmount);
        _mockRebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns<Rebate>(null);
        _mockProductDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(product);

        var request = new CalculateRebateRequest(Guid.NewGuid().ToString(), product.Identifier, 10m);
        var result = _service.Calculate(request);

        Assert.False(result.IsSuccess);
        Assert.Equal(RebateResultErrorType.RebateNotFound, result.Error);
        Assert.Equal(0, result.RebateAmount);
    }

    [Fact]
    public void CalculateRebateResult_NullProduct_ProductNotFoundErrorTypeResult()
    {
        var rebate = new Rebate(Guid.NewGuid().ToString(), IncentiveType.AmountPerUom, 100m, 0.05m);
        _mockRebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(rebate);
        _mockProductDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns<Product>(null);

        var request = new CalculateRebateRequest(rebate.Identifier, Guid.NewGuid().ToString(), 12m);
        var result = _service.Calculate(request);

        Assert.False(result.IsSuccess);
        Assert.Equal(RebateResultErrorType.ProductNotFound, result.Error);
        Assert.Equal(0, result.RebateAmount);
    }

    [Fact]
    public void CalculateRebateResult_NoCalculatorForIncentiveType_ThrowsInvalidOperationException()
    {
        // a missing calculator is a registration mistake, not a business failure, so it throws instead of returning an error
        var service = new RebateService(_mockRebateDataStore.Object, _mockProductDataStore.Object, []);
        Product product = new(Guid.NewGuid().ToString(), 10m, "tons", SupportedIncentiveType.FixedCashAmount);
        Rebate rebate = new(Guid.NewGuid().ToString(), IncentiveType.FixedCashAmount, 100m, 0);
        _mockRebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(rebate);
        _mockProductDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(product);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);

        Assert.Throws<InvalidOperationException>(() => service.Calculate(request));
    }

    [Fact]
    public void CalculateRebateResult_ProductWithUnsupportedIncentive_IncentiveTypeNotSupportedErrorTypeResult()
    {
        Product product = new(Guid.NewGuid().ToString(), 10m, "tons", SupportedIncentiveType.AmountPerUom | SupportedIncentiveType.FixedCashAmount);
        Rebate rebate = new(Guid.NewGuid().ToString(), IncentiveType.FixedRateRebate, 100m, 0.125m);
        _mockRebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(rebate);
        _mockProductDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(product);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);
        var result = _service.Calculate(request);

        Assert.False(result.IsSuccess);
        Assert.Equal(RebateResultErrorType.IncentiveTypeNotSupported, result.Error);
        Assert.Equal(0, result.RebateAmount);
    }

    [Fact]
    public void CalculateRebateResult_UnsupportedIncentiveAndInvalidRebate_IncentiveTypeNotSupportedErrorTypeResult()
    {
        // both checks would fail; the support check runs first, so its error is the one returned
        Product product = new(Guid.NewGuid().ToString(), 10m, "tons", SupportedIncentiveType.AmountPerUom);
        Rebate rebate = new(Guid.NewGuid().ToString(), IncentiveType.FixedCashAmount, 0, 0);
        _mockRebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(rebate);
        _mockProductDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(product);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);
        var result = _service.Calculate(request);

        Assert.False(result.IsSuccess);
        Assert.Equal(RebateResultErrorType.IncentiveTypeNotSupported, result.Error);
        Assert.Equal(0, result.RebateAmount);
    }

    [Fact]
    public void CalculateRebateResult_InvalidRebate_InvalidRebateForIncentiveTypeResult()
    {
        // FixedCashAmount is valid when Rebate.Amount > 0; this checks Rebate.Amount = 0
        Product product = new(Guid.NewGuid().ToString(), 10m, "tons", SupportedIncentiveType.FixedCashAmount);
        Rebate rebate = new(Guid.NewGuid().ToString(), IncentiveType.FixedCashAmount, 0, 0.125m);
        _mockRebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(rebate);
        _mockProductDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(product);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);
        var result = _service.Calculate(request);

        Assert.False(result.IsSuccess);
        Assert.Equal(RebateResultErrorType.InvalidRebateForIncentiveType, result.Error);
        Assert.Equal(0, result.RebateAmount);
    }

    [Fact]
    public void CalculateRebateResult_ValidRebate_SuccessResult()
    {
        Product product = new(Guid.NewGuid().ToString(), 10m, "tons", SupportedIncentiveType.FixedRateRebate);
        Rebate rebate = new(Guid.NewGuid().ToString(), IncentiveType.FixedRateRebate, 0, 0.125m);
        _mockRebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(rebate);
        _mockProductDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(product);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);
        var result = _service.Calculate(request);

        Assert.True(result.IsSuccess);
        Assert.Null(result.Error);
        // 10 price * 0.125 percentage * 15 volume
        Assert.Equal(18.75m, result.RebateAmount);
        //This probably would just be covered by integration tests for the database rather than here.
        _mockRebateDataStore.Verify(x => x.StoreCalculationResult(It.Is<RebateCalculation>(c =>
            c.RebateIdentifier == rebate.Identifier &&
            c.IncentiveType == IncentiveType.FixedRateRebate &&
            c.Amount == 18.75m)), Times.Once);
    }
}
