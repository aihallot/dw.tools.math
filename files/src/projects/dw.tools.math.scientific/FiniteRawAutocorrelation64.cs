namespace Dw.Tools.Math.Scientific;

public enum FiniteAutocorrelationStatus64
{
    Success, InvalidLength, InvalidInput, OutsideQualifiedRange,
    InvalidBudget, BudgetExceeded, NonFiniteResult, Cancelled
}

/// <summary>Raw nonnegative-lag autocorrelation, without a certified error bound.</summary>
public sealed record FiniteAutocorrelationOutcome64(FiniteAutocorrelationStatus64 Status,
    double[]? Lags, int ProductsPerformed, string RuleId, bool ErrorBoundGuaranteed)
{
    public bool Succeeded => Status == FiniteAutocorrelationStatus64.Success && !ErrorBoundGuaranteed &&
        Lags is { Length: >= 1 and <= FiniteSignal64.MaxSamplesPerInput } &&
        ProductsPerformed == Lags.Length * (Lags.Length + 1) / 2 &&
        Lags[0] >= 0 &&
        Lags.All(x => double.IsFinite(x) && global::System.Math.Abs(x) <= FiniteSignal64.MaxAbsResultComponent);
}

/// <summary>Raw real linear autocorrelation; no centering, normalization or circular wrap.</summary>
public static class FiniteRawAutocorrelation64
{
    public const string RuleId = "dw-math-finite-raw-autocorrelation-1";
    public const int MaxProducts = 528;

    public static FiniteAutocorrelationOutcome64 Compute(double[]? samples,
        int productBudget = MaxProducts, CancellationToken cancellationToken = default)
    {
        int work = 0;
        FiniteAutocorrelationOutcome64 Refuse(FiniteAutocorrelationStatus64 status) =>
            new(status, null, work, RuleId, false);
        if (cancellationToken.IsCancellationRequested) return Refuse(FiniteAutocorrelationStatus64.Cancelled);
        if (samples is null || samples.Length is < 1 or > FiniteSignal64.MaxSamplesPerInput)
            return Refuse(FiniteAutocorrelationStatus64.InvalidLength);
        foreach (var value in samples)
        {
            if (cancellationToken.IsCancellationRequested) return Refuse(FiniteAutocorrelationStatus64.Cancelled);
            if (!double.IsFinite(value)) return Refuse(FiniteAutocorrelationStatus64.InvalidInput);
            if (global::System.Math.Abs(value) > FiniteSignal64.MaxAbsInputComponent)
                return Refuse(FiniteAutocorrelationStatus64.OutsideQualifiedRange);
        }
        int n = samples.Length;
        if (cancellationToken.IsCancellationRequested) return Refuse(FiniteAutocorrelationStatus64.Cancelled);
        if (productBudget < 0) return Refuse(FiniteAutocorrelationStatus64.InvalidBudget);
        if (productBudget < n*(n+1)/2) return Refuse(FiniteAutocorrelationStatus64.BudgetExceeded);
        var lags = new double[n];
        for (int lag=0;lag<n;lag++)
        {
            double sum=0;
            for (int i=0;i<n-lag;i++)
            {
                if (cancellationToken.IsCancellationRequested) return Refuse(FiniteAutocorrelationStatus64.Cancelled);
                sum += samples[i]*samples[i+lag];
                work++;
                if (!double.IsFinite(sum)) return Refuse(FiniteAutocorrelationStatus64.NonFiniteResult);
                if (global::System.Math.Abs(sum) > FiniteSignal64.MaxAbsResultComponent)
                    return Refuse(FiniteAutocorrelationStatus64.OutsideQualifiedRange);
            }
            lags[lag]=sum;
        }
        if (cancellationToken.IsCancellationRequested) return Refuse(FiniteAutocorrelationStatus64.Cancelled);
        return new(FiniteAutocorrelationStatus64.Success,lags,work,RuleId,false);
    }
}
