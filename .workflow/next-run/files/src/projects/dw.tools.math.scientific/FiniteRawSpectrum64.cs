using System.Numerics;

namespace Dw.Tools.Math.Scientific;

public enum FiniteSpectrumStatus64
{
    Success, InvalidLength, InvalidInput, OutsideQualifiedRange,
    InvalidBudget, BudgetExceeded, NonFiniteResult, Cancelled
}

/// <summary>Raw unshifted squared magnitudes, not PSD or normalized power.</summary>
public sealed record FiniteSpectrumOutcome64(FiniteSpectrumStatus64 Status, double[]? Bins,
    int CompletedDftTerms, int ProjectionsPerformed, string RuleId, bool ErrorBoundGuaranteed)
{
    public bool Succeeded => Status == FiniteSpectrumStatus64.Success && !ErrorBoundGuaranteed &&
        Bins is { Length: >= 1 and <= FiniteSignal64.MaxSamplesPerInput } &&
        CompletedDftTerms == Bins.Length * Bins.Length && ProjectionsPerformed == Bins.Length &&
        Bins.All(x => double.IsFinite(x) && x >= 0 && x <= FiniteRawSpectrum64.MaxSquaredMagnitude);
}

/// <summary>Bounded two-sided raw squared-magnitude spectrum using the retained direct DFT.</summary>
public static class FiniteRawSpectrum64
{
    public const string RuleId = "dw-math-finite-raw-spectrum-1";
    public const int MaxWork = 1056;
    public const double MaxSquaredMagnitude = 2.05e15;

    public static FiniteSpectrumOutcome64 Compute(Complex[]? samples, int workBudget = MaxWork,
        CancellationToken cancellationToken = default)
    {
        int terms = 0, projections = 0;
        FiniteSpectrumOutcome64 Refuse(FiniteSpectrumStatus64 status) =>
            new(status, null, terms, projections, RuleId, false);
        if (cancellationToken.IsCancellationRequested) return Refuse(FiniteSpectrumStatus64.Cancelled);
        if (samples is null || samples.Length is < 1 or > FiniteSignal64.MaxSamplesPerInput)
            return Refuse(FiniteSpectrumStatus64.InvalidLength);
        foreach (var value in samples)
        {
            if (cancellationToken.IsCancellationRequested) return Refuse(FiniteSpectrumStatus64.Cancelled);
            if (!double.IsFinite(value.Real) || !double.IsFinite(value.Imaginary))
                return Refuse(FiniteSpectrumStatus64.InvalidInput);
            if (global::System.Math.Abs(value.Real) > FiniteSignal64.MaxAbsInputComponent ||
                global::System.Math.Abs(value.Imaginary) > FiniteSignal64.MaxAbsInputComponent)
                return Refuse(FiniteSpectrumStatus64.OutsideQualifiedRange);
        }
        int n = samples.Length;
        if (cancellationToken.IsCancellationRequested) return Refuse(FiniteSpectrumStatus64.Cancelled);
        if (workBudget < 0) return Refuse(FiniteSpectrumStatus64.InvalidBudget);
        if (workBudget < n*n+n) return Refuse(FiniteSpectrumStatus64.BudgetExceeded);
        var dft = FiniteSignal64.DirectDft(samples, cancellationToken: cancellationToken);
        if (!dft.Succeeded)
            return Refuse(dft.Status switch
            {
                FiniteSignalStatus64.InvalidLength => FiniteSpectrumStatus64.InvalidLength,
                FiniteSignalStatus64.InvalidInput => FiniteSpectrumStatus64.InvalidInput,
                FiniteSignalStatus64.OutsideQualifiedRange => FiniteSpectrumStatus64.OutsideQualifiedRange,
                FiniteSignalStatus64.Cancelled => FiniteSpectrumStatus64.Cancelled,
                _ => FiniteSpectrumStatus64.NonFiniteResult
            });
        terms = n*n;
        var result = new double[n];
        for (int k=0;k<n;k++)
        {
            if (cancellationToken.IsCancellationRequested) return Refuse(FiniteSpectrumStatus64.Cancelled);
            var bin = dft.Bins![k];
            double value = bin.Real*bin.Real + bin.Imaginary*bin.Imaginary;
            projections++;
            if (!double.IsFinite(value)) return Refuse(FiniteSpectrumStatus64.NonFiniteResult);
            if (value > MaxSquaredMagnitude) return Refuse(FiniteSpectrumStatus64.OutsideQualifiedRange);
            result[k]=value;
        }
        if (cancellationToken.IsCancellationRequested) return Refuse(FiniteSpectrumStatus64.Cancelled);
        return new(FiniteSpectrumStatus64.Success,result,terms,projections,RuleId,false);
    }
}
