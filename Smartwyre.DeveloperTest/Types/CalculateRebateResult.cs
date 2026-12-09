namespace Smartwyre.DeveloperTest.Types;

public sealed class CalculateRebateResult
{
    public bool IsSuccess { get; }
    public RebateResultErrorType? Error { get; }
    public decimal RebateAmount { get; }

    private CalculateRebateResult(bool success, decimal rebateAmount, RebateResultErrorType? error)
    {
        IsSuccess = success;
        RebateAmount = rebateAmount;
        Error = error;
    }

    public static CalculateRebateResult Success(decimal rebateAmount) => new(true, rebateAmount, null);

    public static CalculateRebateResult Failure(RebateResultErrorType error)
    {
        return new(false, 0,error);
    }
}
