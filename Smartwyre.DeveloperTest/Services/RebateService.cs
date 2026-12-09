using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Types;
using System;

namespace Smartwyre.DeveloperTest.Services;

public class RebateService(IRebateDataStore rebateDataStore, IProductDataStore productDataStore) : IRebateService
{
    private IRebateDataStore _rebateDataStore = rebateDataStore;
    private IProductDataStore _productDataStore = productDataStore;

    public CalculateRebateResult `Calculate(CalculateRebateRequest request)
    {
        Rebate rebate = _rebateDataStore.GetRebate(request.RebateIdentifier);
        Product product = _productDataStore.GetProduct(request.ProductIdentifier);

        if (rebate == null)
            return CalculateRebateResult.Fail(RebateResultErrorType.RebateNotFound);

        if (product == null)
            return CalculateRebateResult.Fail(RebateResultErrorType.ProductNotFound);

        if (!product.SupportedIncentives.HasFlag(ToSupportedFlag(rebate.Incentive)))
            return CalculateRebateResult.Fail(RebateResultErrorType.IncentiveTypeNotSupported);

        if (!IsValidRebateForIncentiveType(rebate, product, request))
            return CalculateRebateResult.Fail(RebateResultErrorType.InvalidRebateForIncentiveType);

        var rebateAmount = CalculateRebateAmountForIncentiveType(rebate, product, request);
        var storeRebateDataStore = new RebateDataStore();
        storeRebateDataStore.StoreCalculationResult(rebate, rebateAmount);

        return CalculateRebateResult.Complete();
    }

    private static decimal CalculateRebateAmountForIncentiveType(Rebate rebate, Product product, CalculateRebateRequest request) =>
        rebate.Incentive switch
        {
            IncentiveType.FixedCashAmount => rebate.Amount,
            IncentiveType.FixedRateRebate => product.Price * rebate.Percentage * request.Volume,
            IncentiveType.AmountPerUom => rebate.Amount * request.Volume,
            _ => throw new ArgumentOutOfRangeException(nameof(rebate), rebate.Incentive, "Unhandled incentive type")
        };

    private static bool IsValidRebateForIncentiveType(Rebate rebate, Product product, CalculateRebateRequest request) =>
        rebate.Incentive switch
        {
            IncentiveType.FixedCashAmount => rebate.Amount > 0,
            IncentiveType.FixedRateRebate => rebate.Percentage > 0 && product.Price > 0 && request.Volume > 0,
            IncentiveType.AmountPerUom => rebate.Amount > 0 && request.Volume > 0,
            _ => false
        };

    public static SupportedIncentiveType ToSupportedFlag(IncentiveType type) => type switch
    {
        IncentiveType.FixedRateRebate => SupportedIncentiveType.FixedRateRebate,
        IncentiveType.AmountPerUom => SupportedIncentiveType.AmountPerUom,
        IncentiveType.FixedCashAmount => SupportedIncentiveType.FixedCashAmount,
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
}
