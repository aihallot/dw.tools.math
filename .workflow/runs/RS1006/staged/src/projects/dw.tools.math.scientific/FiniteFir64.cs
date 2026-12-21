namespace Dw.Tools.Math.Scientific;

/// <summary>Nonpartial outcomes of a bounded causal real FIR.</summary>
public enum FiniteFirStatus64
{
    Success, InvalidLength, InvalidInput, OutsideQualifiedRange,
    InvalidBudget, BudgetExceeded, NonFiniteResult, Cancelled
}

/// <summary>Input-length output and observed product count, without a certified error bound.</summary>
public sealed record FiniteFirOutcome64(FiniteFirStatus64 Status, double[]? Samples,
    int ProductsPerformed, string RuleId, bool ErrorBoundGuaranteed)
{
    public bool Succeeded => Status == FiniteFirStatus64.Success && !ErrorBoundGuaranteed &&
        Samples is { Length: >= 1 and <= FiniteSignal64.MaxSamplesPerInput } &&
        ProductsPerformed >= Samples.Length && ProductsPerformed <= FiniteFir64.MaxProducts &&
        Samples.All(x => double.IsFinite(x) && global::System.Math.Abs(x) <= FiniteSignal64.MaxAbsResultComponent);
}

/// <summary>Causal zero-initial-state FIR, with no tail or streaming state.</summary>
public static class FiniteFir64
{
    public const string RuleId = "dw-math-finite-fir-1";
    public const int MaxProducts = 528;

    public static FiniteFirOutcome64 Filter(double[]? samples, double[]? taps,
        int productBudget = MaxProducts, CancellationToken cancellationToken = default)
    {
        int work = 0;
        FiniteFirOutcome64 Refuse(FiniteFirStatus64 status) => new(status, null, work, RuleId, false);
        if (cancellationToken.IsCancellationRequested) return Refuse(FiniteFirStatus64.Cancelled);
        if (samples is null || taps is null ||
            samples.Length is < 1 or > FiniteSignal64.MaxSamplesPerInput ||
            taps.Length is < 1 or > FiniteSignal64.MaxSamplesPerInput)
            return Refuse(FiniteFirStatus64.InvalidLength);
        foreach (var values in new[] { samples, taps })
            foreach (var value in values)
            {
                if (cancellationToken.IsCancellationRequested) return Refuse(FiniteFirStatus64.Cancelled);
                if (!double.IsFinite(value)) return Refuse(FiniteFirStatus64.InvalidInput);
                if (global::System.Math.Abs(value) > FiniteSignal64.MaxAbsInputComponent)
                    return Refuse(FiniteFirStatus64.OutsideQualifiedRange);
            }
        int required = 0;
        for (int n = 0; n < samples.Length; n++)
            required += global::System.Math.Min(n + 1, taps.Length);
        if (cancellationToken.IsCancellationRequested) return Refuse(FiniteFirStatus64.Cancelled);
        if (productBudget < 0) return Refuse(FiniteFirStatus64.InvalidBudget);
        if (productBudget < required) return Refuse(FiniteFirStatus64.BudgetExceeded);
        var output = new double[samples.Length];
        for (int n = 0; n < output.Length; n++)
        {
            double sum = 0;
            int count = global::System.Math.Min(n + 1, taps.Length);
            for (int k = 0; k < count; k++)
            {
                if (cancellationToken.IsCancellationRequested) return Refuse(FiniteFirStatus64.Cancelled);
                sum += taps[k] * samples[n-k];
                work++;
                if (!double.IsFinite(sum)) return Refuse(FiniteFirStatus64.NonFiniteResult);
                if (global::System.Math.Abs(sum) > FiniteSignal64.MaxAbsResultComponent)
                    return Refuse(FiniteFirStatus64.OutsideQualifiedRange);
            }
            output[n] = sum;
        }
        if (cancellationToken.IsCancellationRequested) return Refuse(FiniteFirStatus64.Cancelled);
        return new(FiniteFirStatus64.Success, output, work, RuleId, false);
    }
}
