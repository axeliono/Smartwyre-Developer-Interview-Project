using System;
using System.Threading;
using System.Threading.Tasks;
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
    public async Task CalculateRebateResult_NullRebate_RebateNotFoundErrorTypeResult()
    {
        var cancellationToken = new CancellationToken();
        var product = new Product(Guid.NewGuid(), 10m, "eaches") { SupportedIncentives = { new(IncentiveType.AmountPerUom), new(IncentiveType.FixedCashAmount) } };
        _mockRebateDataStore.Setup(x => x.GetRebateAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).Returns(Task.FromResult<Rebate>(null));
        _mockProductDataStore.Setup(x => x.GetProductAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).Returns(Task.FromResult<Product>(product));

        var request = new CalculateRebateRequest(Guid.NewGuid(), product.Identifier, 10m);
        var result = await _service.CalculateAsync(request, cancellationToken);

        Assert.False(result.IsSuccess);
        Assert.Equal(RebateResultErrorType.RebateNotFound, result.Error);
        Assert.Equal(0, result.RebateAmount);
    }

    [Fact]
    public async Task CalculateRebateResult_NullProduct_ProductNotFoundErrorTypeResult()
    {
        var cancellationToken = new CancellationToken();
        var rebate = new Rebate(Guid.NewGuid(), IncentiveType.AmountPerUom, 100m, 0.05m);
        _mockRebateDataStore.Setup(x => x.GetRebateAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).Returns(Task.FromResult<Rebate>(rebate));
        _mockProductDataStore.Setup(x => x.GetProductAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).Returns(Task.FromResult<Product>(null));

        var request = new CalculateRebateRequest(rebate.Identifier, Guid.NewGuid(), 12m);
        var result = await _service.CalculateAsync(request, cancellationToken);

        Assert.False(result.IsSuccess);
        Assert.Equal(RebateResultErrorType.ProductNotFound, result.Error);
        Assert.Equal(0, result.RebateAmount);
    }

    [Fact]
    public async Task CalculateRebateResult_NoCalculatorForIncentiveType_ThrowsInvalidOperationException()
    {
        var cancellationToken = new CancellationToken();
        // a missing calculator is a registration mistake, not a business failure, so it throws instead of returning an error
        var service = new RebateService(_mockRebateDataStore.Object, _mockProductDataStore.Object, []);
        Product product = new(Guid.NewGuid(), 10m, "tons") { SupportedIncentives = { new(IncentiveType.FixedCashAmount) } };
        Rebate rebate = new(Guid.NewGuid(), IncentiveType.FixedCashAmount, 100m, 0);
        _mockRebateDataStore.Setup(x => x.GetRebateAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).Returns(Task.FromResult<Rebate>(rebate));
        _mockProductDataStore.Setup(x => x.GetProductAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).Returns(Task.FromResult<Product>(product));

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CalculateAsync(request, cancellationToken));
    }

    [Fact]
    public async Task CalculateRebateResult_ProductWithUnsupportedIncentive_IncentiveTypeNotSupportedErrorTypeResult()
    {
        var cancellationToken = new CancellationToken();
        Product product = new(Guid.NewGuid(), 10m, "tons") { SupportedIncentives = { new(IncentiveType.AmountPerUom), new(IncentiveType.FixedCashAmount) } };
        Rebate rebate = new(Guid.NewGuid(), IncentiveType.FixedRateRebate, 100m, 0.125m);
        _mockRebateDataStore.Setup(x => x.GetRebateAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).Returns(Task.FromResult<Rebate>(rebate));
        _mockProductDataStore.Setup(x => x.GetProductAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).Returns(Task.FromResult<Product>(product));

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);
        var result = await _service.CalculateAsync(request, cancellationToken);

        Assert.False(result.IsSuccess);
        Assert.Equal(RebateResultErrorType.IncentiveTypeNotSupported, result.Error);
        Assert.Equal(0, result.RebateAmount);
    }

    [Fact]
    public async Task CalculateRebateResult_UnsupportedIncentiveAndInvalidRebate_IncentiveTypeNotSupportedErrorTypeResult()
    {
        var cancellationToken = new CancellationToken();
        // both checks would fail; the support check runs first, so its error is the one returned
        Product product = new(Guid.NewGuid(), 10m, "tons") { SupportedIncentives = { new(IncentiveType.AmountPerUom) } };
        Rebate rebate = new(Guid.NewGuid(), IncentiveType.FixedCashAmount, 0, 0);
        _mockRebateDataStore.Setup(x => x.GetRebateAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).Returns(Task.FromResult<Rebate>(rebate));
        _mockProductDataStore.Setup(x => x.GetProductAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).Returns(Task.FromResult<Product>(product));

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);
        var result = await _service.CalculateAsync(request, cancellationToken);

        Assert.False(result.IsSuccess);
        Assert.Equal(RebateResultErrorType.IncentiveTypeNotSupported, result.Error);
        Assert.Equal(0, result.RebateAmount);
    }

    [Fact]
    public async Task CalculateRebateResult_InvalidRebate_InvalidRebateForIncentiveTypeResult()
    {
        var cancellationToken = new CancellationToken();
        // FixedCashAmount is valid when Rebate.Amount > 0; this checks Rebate.Amount = 0
        Product product = new(Guid.NewGuid(), 10m, "tons") { SupportedIncentives = { new(IncentiveType.FixedCashAmount) } };
        Rebate rebate = new(Guid.NewGuid(), IncentiveType.FixedCashAmount, 0, 0.125m);
        _mockRebateDataStore.Setup(x => x.GetRebateAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).Returns(Task.FromResult<Rebate>(rebate));
        _mockProductDataStore.Setup(x => x.GetProductAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).Returns(Task.FromResult<Product>(product));

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);
        var result = await _service.CalculateAsync(request, cancellationToken);

        Assert.False(result.IsSuccess);
        Assert.Equal(RebateResultErrorType.InvalidRebateForIncentiveType, result.Error);
        Assert.Equal(0, result.RebateAmount);
    }

    [Fact]
    public async Task CalculateRebateResult_ValidRebate_SuccessResult()
    {
        var cancellationToken = new CancellationToken();
        Product product = new(Guid.NewGuid(), 10m, "tons") { SupportedIncentives = { new(IncentiveType.FixedRateRebate) } };
        Rebate rebate = new(Guid.NewGuid(), IncentiveType.FixedRateRebate, 0, 0.125m);
        _mockRebateDataStore.Setup(x => x.GetRebateAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).Returns(Task.FromResult<Rebate>(rebate));
        _mockProductDataStore.Setup(x => x.GetProductAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).Returns(Task.FromResult<Product>(product));

        var request = new CalculateRebateRequest(rebate.Identifier, product.Identifier, 15m);
        var result = await _service.CalculateAsync(request, cancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Null(result.Error);
        // 10 price * 0.125 percentage * 15 volume
        Assert.Equal(18.75m, result.RebateAmount);
        //This probably would just be covered by integration tests for the database rather than here.
        _mockRebateDataStore.Verify(x => x.StoreCalculationResultAsync(It.Is<RebateCalculation>(c =>
            c.RebateIdentifier == rebate.Identifier &&
            c.ProductIdentifier == product.Identifier &&
            c.IncentiveType == IncentiveType.FixedRateRebate &&
            c.Amount == 18.75m), It.IsAny<CancellationToken>()), Times.Once);
    }
}
