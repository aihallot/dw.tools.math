namespace Dw.Tools.Math.Statistics;

/// <summary>Pure bounded combination of finite moment results for caller-asserted disjoint partitions.</summary>
public static class StreamingMomentCombination64
{
    public static StreamingMomentsResult64 Combine(StreamingMomentsResult64 left,StreamingMomentsResult64 right,int maxObservations)
    {
        if(maxObservations is <1 or >StreamingMoments64.MaximumObservations)
            throw new ArgumentOutOfRangeException(nameof(maxObservations));
        Validate(left);Validate(right);
        if(left.Count>maxObservations-right.Count)throw new InvalidOperationException("Combined budget exhausted.");
        if(left.Count==0)return right;
        if(right.Count==0)return left;
        int n=left.Count+right.Count;
        double delta=Finite(right.Mean!.Value-left.Mean!.Value);
        double mean=Finite(left.Mean.Value+Finite(delta*((double)right.Count/n)));
        double cross=Finite(Finite(delta*delta)*((double)left.Count*right.Count/n));
        double m2=Finite(Finite(Finite(left.PopulationVariance!.Value*left.Count)+Finite(right.PopulationVariance!.Value*right.Count))+cross);
        return new(n,mean,Finite(m2/n),Finite(m2/(n-1)));
    }

    private static double Finite(double value)=>DescriptiveStatistics64.RequireFinite(value);

    private static void Validate(StreamingMomentsResult64 value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if(value.Count<0 || value.Count>StreamingMoments64.MaximumObservations)
            throw new ArgumentException("Invalid count.",nameof(value));
        if(value.Count==0)
        {
            if(value.Mean.HasValue || value.PopulationVariance.HasValue || value.SampleVariance.HasValue)
                throw new ArgumentException("Invalid empty shape.",nameof(value));
            return;
        }
        if(value.Mean is not double mean || !double.IsFinite(mean) ||
            value.PopulationVariance is not double pop || !double.IsFinite(pop) || pop<0)
            throw new ArgumentException("Invalid moments.",nameof(value));
        if(value.Count==1)
        {
            if(pop!=0 || value.SampleVariance.HasValue)throw new ArgumentException("Invalid singleton.",nameof(value));
            return;
        }
        if(value.SampleVariance is not double sample || !double.IsFinite(sample) || sample<0)
            throw new ArgumentException("Invalid sample variance.",nameof(value));
        double expected=Finite(pop*((double)value.Count/(value.Count-1)));
        double tolerance=global::System.Math.Max(4*double.Epsilon,1e-12*global::System.Math.Max(expected,sample));
        if(global::System.Math.Abs(expected-sample)>tolerance)
            throw new ArgumentException("Inconsistent variances.",nameof(value));
    }
}
