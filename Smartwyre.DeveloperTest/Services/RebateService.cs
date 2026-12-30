using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Incentives.IncentiveCalculators;
using Smartwyre.DeveloperTest.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Smartwyre.DeveloperTest.Services;

public class RebateService(IRebateDataStore rebateDataStore, IProductDataStore productDataStore, IEnumerable<IIncentiveCalculator> incentiveCalculators) : IRebateService
{
    private readonly IRebateDataStore _rebateDataStore = rebateDataStore;
    private readonly IProductDataStore _productDataStore = productDataStore;
    // dictionary built once and readonly because incentive types are set for service lifetime
    private readonly IReadOnlyDictionary<IncentiveType, IIncentiveCalculator> _incentiveCalculators = incentiveCalculators.ToDictionary(c => c.Type);
    /*
     * I would probably have made a IIncentiveCalculatorProvider interface/class instead of passing an IEnumerable<IIncentiveCalculator>
     * which would then have moved the dictionary to that class out of dependent classes
     */
    public async Task<CalculateRebateResult> CalculateAsync(CalculateRebateRequest request, CancellationToken cancellationToken)
    {
        Rebate? rebate = await _rebateDataStore.GetRebateAsync(request.RebateIdentifier, cancellationToken);
        if (rebate == null)
            return CalculateRebateResult.Failure(RebateResultErrorType.RebateNotFound);

        Product? product = await _productDataStore.GetProductAsync(request.ProductIdentifier, cancellationToken);
        if (product == null)
            return CalculateRebateResult.Failure(RebateResultErrorType.ProductNotFound);

        if (!_incentiveCalculators.TryGetValue(rebate.IncentiveType, out var incentiveCalculator))
            throw new InvalidOperationException($"No IIncentiveCalculator registered in DI for Incentive: {rebate.IncentiveType}");

        if (!product.Supports(rebate.IncentiveType))
            return CalculateRebateResult.Failure(RebateResultErrorType.IncentiveTypeNotSupported);

        if (!incentiveCalculator.TryCalculate(rebate, product, request, out var rebateAmount))
            return CalculateRebateResult.Failure(RebateResultErrorType.InvalidRebateForIncentiveType);

        var calculation = new RebateCalculation(Guid.NewGuid(), rebate.Identifier, product.Identifier, rebate.IncentiveType, rebateAmount);
        await _rebateDataStore.StoreCalculationResultAsync(calculation, cancellationToken);

        return CalculateRebateResult.Success(calculation.Amount); //I suppose it would be likely the caller would want the model but since that's not currently the case I didn't add it.
    }
}
