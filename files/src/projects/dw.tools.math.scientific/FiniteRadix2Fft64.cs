using System.Numerics;

namespace Dw.Tools.Math.Scientific;

/// <summary>Nonpartial outcomes of the bounded radix-2 transform.</summary>
public enum FiniteFftStatus64
{
    Success, InvalidLength, InvalidInput, OutsideQualifiedRange,
    InvalidBudget, BudgetExceeded, NonFiniteResult, Cancelled
}

/// <summary>Approximate unshifted complex bins and observed butterfly work.</summary>
public sealed record FiniteFftOutcome64(
    FiniteFftStatus64 Status, Complex[]? Bins, bool Inverse,
    int ButterfliesPerformed, string RuleId, bool ErrorBoundGuaranteed)
{
    public bool Succeeded
    {
        get
        {
            if (Status != FiniteFftStatus64.Success || ErrorBoundGuaranteed ||
                Bins is null || Bins.Length is < 1 or > FiniteRadix2Fft64.MaxSamples ||
                (Bins.Length & (Bins.Length - 1)) != 0)
                return false;
            int required = 0;
            for (int width = 2; width <= Bins.Length; width *= 2) required += Bins.Length / 2;
            if (ButterfliesPerformed != required) return false;
            foreach (var bin in Bins)
                if (!double.IsFinite(bin.Real) || !double.IsFinite(bin.Imaginary) ||
                    global::System.Math.Abs(bin.Real) > FiniteSignal64.MaxAbsResultComponent ||
                    global::System.Math.Abs(bin.Imaginary) > FiniteSignal64.MaxAbsResultComponent)
                    return false;
            return true;
        }
    }
}

/// <summary>
/// Iterative radix-2 FFT for lengths 1, 2, 4, 8, 16 and 32 only.
/// Forward uses the negative exponent; inverse uses the positive exponent
/// and divides by length once. No padding, fallback or certified error bound.
/// </summary>
public static class FiniteRadix2Fft64
{
    public const string RuleId = "dw-math-finite-radix2-fft-1";
    public const int MaxSamples = FiniteSignal64.MaxSamplesPerInput;
    public const int MaxButterflies = 80;

    /// <summary>
    /// Both directions require finite input components within the historical
    /// direct-signal bound. Forward output is not necessarily admissible as
    /// inverse input. Budget counts butterflies, not total runtime or allocation.
    /// </summary>
    public static FiniteFftOutcome64 Transform(
        Complex[]? samples, bool inverse = false, int butterflyBudget = MaxButterflies,
        CancellationToken cancellationToken = default)
    {
        int work = 0;
        FiniteFftOutcome64 Refuse(FiniteFftStatus64 status) =>
            new(status, null, inverse, work, RuleId, false);

        if (cancellationToken.IsCancellationRequested)
            return Refuse(FiniteFftStatus64.Cancelled);
        if (samples is null || samples.Length is < 1 or > MaxSamples ||
            (samples.Length & (samples.Length - 1)) != 0)
            return Refuse(FiniteFftStatus64.InvalidLength);

        int n = samples.Length;
        foreach (var value in samples)
        {
            if (cancellationToken.IsCancellationRequested)
                return Refuse(FiniteFftStatus64.Cancelled);
            if (!IsFinite(value)) return Refuse(FiniteFftStatus64.InvalidInput);
            if (!Within(value, FiniteSignal64.MaxAbsInputComponent))
                return Refuse(FiniteFftStatus64.OutsideQualifiedRange);
        }

        int required = 0;
        for (int width = 2; width <= n; width *= 2) required += n / 2;
        if (cancellationToken.IsCancellationRequested)
            return Refuse(FiniteFftStatus64.Cancelled);
        if (butterflyBudget < 0) return Refuse(FiniteFftStatus64.InvalidBudget);
        if (butterflyBudget < required) return Refuse(FiniteFftStatus64.BudgetExceeded);

        var bins = new Complex[n];
        for (int i = 0, j = 0; i < n; i++)
        {
            if (cancellationToken.IsCancellationRequested)
                return Refuse(FiniteFftStatus64.Cancelled);
            bins[j] = samples[i];
            int bit = n >> 1;
            while (bit != 0 && (j & bit) != 0) { j ^= bit; bit >>= 1; }
            j ^= bit;
        }

        double sign = inverse ? 1d : -1d;
        for (int width = 2; width <= n; width *= 2)
        {
            int half = width / 2;
            for (int offset = 0; offset < half; offset++)
            {
                double angle = sign * 2d * global::System.Math.PI * offset / width;
                var twiddle = new Complex(global::System.Math.Cos(angle), global::System.Math.Sin(angle));
                for (int left = offset; left < n; left += width)
                {
                    if (cancellationToken.IsCancellationRequested)
                        return Refuse(FiniteFftStatus64.Cancelled);
                    int right = left + half;
                    var even = bins[left];
                    var odd = bins[right] * twiddle;
                    var sum = even + odd;
                    var difference = even - odd;
                    work++;
                    if (!IsFinite(sum) || !IsFinite(difference))
                        return Refuse(FiniteFftStatus64.NonFiniteResult);
                    bins[left] = sum;
                    bins[right] = difference;
                }
            }
        }

        for (int i = 0; i < n; i++)
        {
            if (cancellationToken.IsCancellationRequested)
                return Refuse(FiniteFftStatus64.Cancelled);
            if (inverse) bins[i] /= n;
            if (!IsFinite(bins[i])) return Refuse(FiniteFftStatus64.NonFiniteResult);
            if (!Within(bins[i], FiniteSignal64.MaxAbsResultComponent))
                return Refuse(FiniteFftStatus64.OutsideQualifiedRange);
        }

        if (cancellationToken.IsCancellationRequested)
            return Refuse(FiniteFftStatus64.Cancelled);
        return new(FiniteFftStatus64.Success, bins, inverse, work, RuleId, false);
    }

    private static bool IsFinite(Complex value) =>
        double.IsFinite(value.Real) && double.IsFinite(value.Imaginary);

    private static bool Within(Complex value, double maximum) =>
        global::System.Math.Abs(value.Real) <= maximum &&
        global::System.Math.Abs(value.Imaginary) <= maximum;
}
