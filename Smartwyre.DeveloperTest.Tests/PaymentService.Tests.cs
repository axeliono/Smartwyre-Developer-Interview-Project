using System;
using Moq;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests;

public class RebateServiceTests
{
    private readonly Mock<IRebateDataStore> _mockRebateDataStore = new();
    private readonly Mock<IProductDataStore> _mockProductDataStore = new();
    private readonly RebateService _service;

    public RebateServiceTests()
    {
        _service = new RebateService(_mockRebateDataStore.Object, _mockProductDataStore.Object);
    }

    [Fact]
    public void CalculateRebateResult_NullRebate_RebateNotFoundErrorTypeResult()
    {
        var product = new Product(Guid.NewGuid().ToString(), 10m, "eaches", SupportedIncentiveType.AmountPerUom | SupportedIncentiveType.FixedCashAmount);
        _mockRebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns<Rebate>(null);
        _mockProductDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(product);

        var request = new CalculateRebateRequest(Guid.NewGuid().ToString(), product.Identifier, 10m);
        var result = _service.Calculate(request);

        Assert.False(result.Success);
        Assert.Equal(RebateResultErrorType.RebateNotFound, result.Error);
    }

    [Fact]
    public void CalculateRebateResult_NullProduct_ProductNotFoundErrorTypeResult()
    {
        var rebate = new Rebate(Guid.NewGuid().ToString(), IncentiveType.AmountPerUom, 100m, 5m);
        _mockRebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(rebate);
        _mockProductDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns<Product>(null);

        var request = new CalculateRebateRequest(rebate.Identifier, Guid.NewGuid().ToString(), 12m);
        var result = _service.Calculate(request);

        Assert.False(result.Success);
        Assert.Equal(RebateResultErrorType.ProductNotFound, result.Error);
    }

    [Fact]
    public void CalculateRebateResult_ProductWithUnsupportedIncentive_IncentiveTypeNotSupportedErrorTypeResult()
    {
        Product product = new(Guid.NewGuid().ToString(), 10m, "tons", SupportedIncentiveType.AmountPerUom | SupportedIncentiveType.FixedCashAmount);
        Rebate rebate = new(Guid.NewGuid().ToString(), IncentiveType.FixedRateRebate, 100m, 12.5m);
        _mockRebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(rebate);
        _mockProductDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(product);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);
        var result = _service.Calculate(request);

        Assert.False(result.Success);
        Assert.Equal(RebateResultErrorType.IncentiveTypeNotSupported, result.Error);
    }

    [Fact]
    public void CalculateRebateResult_InvalidFixedCashAmount_InvalidRebateForIncentiveTypeResult()
    {
        // FixedCashAmount is valid when Rebate.Amount > 0; this checks Rebate.Amount = 0
        Product product = new(Guid.NewGuid().ToString(), 10m, "tons", SupportedIncentiveType.FixedCashAmount);
        Rebate rebate = new(Guid.NewGuid().ToString(), IncentiveType.FixedCashAmount, 0, 12.5m);
        _mockRebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(rebate);
        _mockProductDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(product);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);
        var result = _service.Calculate(request);

        Assert.False(result.Success);
        Assert.Equal(RebateResultErrorType.InvalidRebateForIncentiveType, result.Error);
    }

    [Fact]
    public void CalculateRebateResult_InvalidFixedRateRebatePercentage_InvalidRebateForIncentiveTypeResult()
    {
        // FixedRateRebate is valid when Rebate.Percentage > 0, Product.Price > 0 and Request.Volume > 0; this checks Rebate.Percentage = 0
        Product product = new(Guid.NewGuid().ToString(), 10m, "tons", SupportedIncentiveType.FixedRateRebate);
        Rebate rebate = new(Guid.NewGuid().ToString(), IncentiveType.FixedRateRebate, 100m, 0);
        _mockRebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(rebate);
        _mockProductDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(product);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);
        var result = _service.Calculate(request);

        Assert.False(result.Success);
        Assert.Equal(RebateResultErrorType.InvalidRebateForIncentiveType, result.Error);
    }

    [Fact]
    public void CalculateRebateResult_InvalidFixedRateRebateProductPrice_InvalidRebateForIncentiveTypeResult()
    {
        // FixedRateRebate is valid when Rebate.Percentage > 0, Product.Price > 0 and Request.Volume > 0; this checks Product.Price = 0
        Product product = new(Guid.NewGuid().ToString(), 0, "tons", SupportedIncentiveType.FixedRateRebate);
        Rebate rebate = new(Guid.NewGuid().ToString(), IncentiveType.FixedRateRebate, 100m, 12.5m);
        _mockRebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(rebate);
        _mockProductDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(product);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);
        var result = _service.Calculate(request);

        Assert.False(result.Success);
        Assert.Equal(RebateResultErrorType.InvalidRebateForIncentiveType, result.Error);
    }

    [Fact]
    public void CalculateRebateResult_InvalidFixedRateRebateVolume_InvalidRebateForIncentiveTypeResult()
    {
        // FixedRateRebate is valid when Rebate.Percentage > 0, Product.Price > 0 and Request.Volume > 0; this checks Request.Volume = 0
        Product product = new(Guid.NewGuid().ToString(), 10m, "tons", SupportedIncentiveType.FixedRateRebate);
        Rebate rebate = new(Guid.NewGuid().ToString(), IncentiveType.FixedRateRebate, 100m, 12.5m);
        _mockRebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(rebate);
        _mockProductDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(product);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 0);
        var result = _service.Calculate(request);

        Assert.False(result.Success);
        Assert.Equal(RebateResultErrorType.InvalidRebateForIncentiveType, result.Error);
    }

    [Fact]
    public void CalculateRebateResult_InvalidAmountPerUomAmount_InvalidRebateForIncentiveTypeResult()
    {
        // AmountPerUom is valid when Rebate.Amount > 0 and Request.Volume > 0; this checks Rebate.Amount = 0
        Product product = new(Guid.NewGuid().ToString(), 10m, "eaches", SupportedIncentiveType.AmountPerUom);
        Rebate rebate = new(Guid.NewGuid().ToString(), IncentiveType.AmountPerUom, 0, 12.5m);
        _mockRebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(rebate);
        _mockProductDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(product);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);
        var result = _service.Calculate(request);

        Assert.False(result.Success);
        Assert.Equal(RebateResultErrorType.InvalidRebateForIncentiveType, result.Error);
    }

    [Fact]
    public void CalculateRebateResult_InvalidAmountPerUomVolume_InvalidRebateForIncentiveTypeResult()
    {
        // AmountPerUom is valid when Rebate.Amount > 0 and Request.Volume > 0; this checks Request.Volume = 0
        Product product = new(Guid.NewGuid().ToString(), 10m, "eaches", SupportedIncentiveType.AmountPerUom);
        Rebate rebate = new(Guid.NewGuid().ToString(), IncentiveType.AmountPerUom, 100m, 12.5m);
        _mockRebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(rebate);
        _mockProductDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(product);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 0);
        var result = _service.Calculate(request);

        Assert.False(result.Success);
        Assert.Equal(RebateResultErrorType.InvalidRebateForIncentiveType, result.Error);
    }

    [Fact]
    public void CalculateRebateResult_NegativeFixedCashAmount_InvalidRebateForIncentiveTypeResult()
    {
        // FixedCashAmount is valid when Rebate.Amount > 0; this checks a negative Rebate.Amount (-50)
        Product product = new(Guid.NewGuid().ToString(), 10m, "tons", SupportedIncentiveType.FixedCashAmount);
        Rebate rebate = new(Guid.NewGuid().ToString(), IncentiveType.FixedCashAmount, -50m, 12.5m);
        _mockRebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(rebate);
        _mockProductDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(product);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);
        var result = _service.Calculate(request);

        Assert.False(result.Success);
        Assert.Equal(RebateResultErrorType.InvalidRebateForIncentiveType, result.Error);
    }

    [Fact]
    public void CalculateRebateResult_ValidFixedCashAmount_SuccessResult()
    {
        Product product = new(Guid.NewGuid().ToString(), 10m, "tons", SupportedIncentiveType.FixedCashAmount);
        Rebate rebate = new(Guid.NewGuid().ToString(), IncentiveType.FixedCashAmount, 100m, 0);
        _mockRebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(rebate);
        _mockProductDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(product);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 0);
        var result = _service.Calculate(request);

        Assert.True(result.Success);
        Assert.Null(result.Error);
    }

    [Fact]
    public void CalculateRebateResult_ValidFixedRateRebate_SuccessResult()
    {
        Product product = new(Guid.NewGuid().ToString(), 10m, "tons", SupportedIncentiveType.FixedRateRebate);
        Rebate rebate = new(Guid.NewGuid().ToString(), IncentiveType.FixedRateRebate, 0, 12.5m);
        _mockRebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(rebate);
        _mockProductDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(product);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);
        var result = _service.Calculate(request);

        Assert.True(result.Success);
        Assert.Null(result.Error);
    }

    [Fact]
    public void CalculateRebateResult_ValidAmountPerUom_SuccessResult()
    {
        Product product = new(Guid.NewGuid().ToString(), 0, "eaches", SupportedIncentiveType.AmountPerUom);
        Rebate rebate = new(Guid.NewGuid().ToString(), IncentiveType.AmountPerUom, 100m, 0);
        _mockRebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(rebate);
        _mockProductDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(product);

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);
        var result = _service.Calculate(request);

        Assert.True(result.Success);
        Assert.Null(result.Error);
    }
}
