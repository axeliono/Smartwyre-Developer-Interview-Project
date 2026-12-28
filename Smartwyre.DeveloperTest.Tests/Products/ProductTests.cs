using Smartwyre.DeveloperTest.Types;
using System;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.Products;
public class ProductTests
{
    [Fact]
    public void Product_SupportsWithValueInList_True()
    {
        var product = new Product(Guid.NewGuid(), 10m, "eaches") { SupportedIncentives = { new(IncentiveType.AmountPerUom), new(IncentiveType.FixedCashAmount) } };
        var type = IncentiveType.AmountPerUom;

        Assert.True(product.Supports(type));
    }

    [Fact]
    public void Product_SupportsWithValueMissing_False()
    {
        var product = new Product(Guid.NewGuid(), 10m, "eaches") { SupportedIncentives = { new(IncentiveType.AmountPerUom), new(IncentiveType.FixedCashAmount) } };
        var type = IncentiveType.FixedRateRebate;

        Assert.False(product.Supports(type));
    }

    [Fact]
    public void Product_SupportsWithEmptySupportedList_False()
    {
        var product = new Product(Guid.NewGuid(), 10m, "eaches");
        var type = IncentiveType.AmountPerUom;

        Assert.False(product.Supports(type));
    }
}
