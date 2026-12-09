namespace Smartwyre.DeveloperTest.Types;

public sealed class CalculateRebateResult
{
    public bool Success { get; }
    public RebateResultErrorType? Error { get; }

    private CalculateRebateResult(bool success, RebateResultErrorType? error)
    {
        Success = success;
        Error = error;
    }

    public static CalculateRebateResult Complete() => new(true, null);

    public static CalculateRebateResult Fail(RebateResultErrorType error)
    {
        return new(false, error);
    }
}
