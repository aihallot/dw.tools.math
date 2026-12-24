using dw.quantities;
using Dw.Tools.Math.Numerics;

namespace Dw.Tools.Math.Temporal.Statistics;

/// <summary>Unweighted distances on complete, exactly aligned series in a caller-declared common unit.</summary>
public static class AlignedSeriesDistance64
{
    public static double L1(IReadOnlyList<ResampledSeriesPoint64> left,
        IReadOnlyList<ResampledSeriesPoint64> right, int maxCount, string leftUnit, string rightUnit)
        => Compute(left,right,maxCount,leftUnit,rightUnit,false);

    public static double L2(IReadOnlyList<ResampledSeriesPoint64> left,
        IReadOnlyList<ResampledSeriesPoint64> right, int maxCount, string leftUnit, string rightUnit)
        => Compute(left,right,maxCount,leftUnit,rightUnit,true);

    private static double Compute(IReadOnlyList<ResampledSeriesPoint64> left,
        IReadOnlyList<ResampledSeriesPoint64> right, int maxCount, string leftUnit, string rightUnit, bool euclidean)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        if (maxCount is < 1 or > 4096) throw new ArgumentOutOfRangeException(nameof(maxCount));
        if (string.IsNullOrWhiteSpace(leftUnit) || !string.Equals(leftUnit,rightUnit,StringComparison.Ordinal))
            throw new ArgumentException("Both series must declare the same nonblank unit.");
        int n=left.Count;
        if (n==0 || n!=right.Count) throw new ArgumentException("Equal nonempty counts required.");
        if (n>maxCount) throw new ArgumentOutOfRangeException(nameof(left));
        var differences=new double[n];
        ResampledSeriesPoint64? previous=null;
        for(int i=0;i<n;i++)
        {
            var a=left[i]; var b=right[i];
            ArgumentNullException.ThrowIfNull(a); ArgumentNullException.ThrowIfNull(b);
            if(a.Instant.CompareTo(b.Instant)!=0 || (previous is not null && previous.Instant.CompareTo(a.Instant)>=0))
                throw new ArgumentException("Identical strictly increasing timestamps required.");
            if(a.Value is not double av || b.Value is not double bv ||
                a.Provenance==SeriesPointProvenance.Missing || b.Provenance==SeriesPointProvenance.Missing ||
                !double.IsFinite(av) || !double.IsFinite(bv))
                throw new ArgumentException("Complete finite values required.");
            double d=global::System.Math.Abs(av-bv);
            if(!double.IsFinite(d)) throw new ArithmeticException("Unrepresentable difference.");
            differences[i]=d; previous=a;
        }
        if(!euclidean)
        {
            var sum=ExactRational.Zero;
            foreach(double d in differences)
                sum=ExactRationalBudget.Add(sum,ExactBinaryNumber.FromDouble(d),RationalBinary64Conversion.MaximumOperandBits);
            var result=RationalBinary64Conversion.TryConvert(sum);
            if(!result.IsFiniteResult) throw new ArithmeticException("Unrepresentable L1 distance.");
            return result.Value!.Value;
        }
        double scale=differences.Max();
        if(scale==0) return 0;
        double squares=0;
        foreach(double d in differences)
        {
            double ratio=d/scale;
            squares+=ratio*ratio;
        }
        double norm=scale*global::System.Math.Sqrt(squares);
        if(!double.IsFinite(norm)) throw new ArithmeticException("Unrepresentable L2 distance.");
        return norm;
    }
}
