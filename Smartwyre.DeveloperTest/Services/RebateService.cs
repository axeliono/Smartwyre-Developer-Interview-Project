using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Incentives.IncentiveCalculators;
using Smartwyre.DeveloperTest.Types;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Smartwyre.DeveloperTest.Services;

public class RebateService(IRebateDataStore rebateDataStore, IProductDataStore productDataStore, IEnumerable<IIncentiveCalculator> incentiveCalculators) : IRebateService
{
    private readonly IRebateDataStore _rebateDataStore = rebateDataStore;
    private readonly IProductDataStore _productDataStore = productDataStore;
    // dictionary built once and readonly because incentive types are set for service lifetime
    private readonly IReadOnlyDictionary<IncentiveType, IIncentiveCalculator> _incentiveCalculators = incentiveCalculators.ToDictionary(c => c.Type);

    public CalculateRebateResult Calculate(CalculateRebateRequest request)
    {
        Rebate rebate = _rebateDataStore.GetRebate(request.RebateIdentifier);
        Product product = _productDataStore.GetProduct(request.ProductIdentifier);

        if (rebate == null)
            return CalculateRebateResult.Failure(RebateResultErrorType.RebateNotFound);

        if (product == null)
            return CalculateRebateResult.Failure(RebateResultErrorType.ProductNotFound);

        if (!_incentiveCalculators.TryGetValue(rebate.Incentive, out var incentiveCalculator))
            throw new InvalidOperationException($"No IIncentiveCalculator registered in DI for Incentive: {rebate.Incentive}");

        if (!incentiveCalculator.IsSupportedBy(product))
            return CalculateRebateResult.Failure(RebateResultErrorType.IncentiveTypeNotSupported);

        if (!incentiveCalculator.TryCalculate(rebate, product, request, out var rebateAmount))
            return CalculateRebateResult.Failure(RebateResultErrorType.InvalidRebateForIncentiveType);

        var calculation = new RebateCalculation(Guid.NewGuid().ToString(), rebate.Identifier, rebate.Incentive, rebateAmount);
        _rebateDataStore.StoreCalculationResult(calculation);

        return CalculateRebateResult.Success(calculation.Amount); //I suppose it would be likely the caller would want the model but since that's not currently the case I didn't add it.
    }
}
