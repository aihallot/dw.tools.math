using System;
using System.Collections.Generic;
using System.Linq;

namespace Dw.Tools.Math.Statistics;

/// <summary>Independent sample likelihood; zero mass and numerical underflow are distinct.</summary>
public sealed record LikelihoodResult64(int ObservationCount, double LogLikelihood, double Likelihood, bool HasZeroMass, bool Underflowed);

/// <summary>Bounded likelihood for explicitly selected existing distribution kernels.</summary>
public static class LikelihoodStatistics64
{
    public const int MaximumObservations = 4096;
    public static LikelihoodResult64 EvaluateBernoulli(BernoulliDistribution64 distribution, IEnumerable<int> observations)
    {
        ArgumentNullException.ThrowIfNull(distribution);
        return Evaluate(observations, x => x is 0 or 1 ? distribution.ProbabilityMass(x) : throw new ArgumentOutOfRangeException(nameof(observations)));
    }
    public static LikelihoodResult64 EvaluateNormal(NormalDistribution64 distribution, IEnumerable<double> observations)
    {
        ArgumentNullException.ThrowIfNull(distribution);
        return Evaluate(observations, distribution.ProbabilityDensity);
    }
    private static LikelihoodResult64 Evaluate<T>(IEnumerable<T> observations, Func<T,double> kernel)
    {
        ArgumentNullException.ThrowIfNull(observations);
        var input = observations.Take(MaximumObservations + 1).ToArray();
        if (input.Length == 0) throw new ArgumentException("At least one observation is required.", nameof(observations));
        if (input.Length > MaximumObservations) throw new ArgumentOutOfRangeException(nameof(observations));
        double sum=0d, correction=0d;
        bool zero=false;
        foreach(var x in input)
        {
            double value=kernel(x);
            if(value==0d){zero=true;continue;}
            DescriptiveStatistics64.Accumulate(DescriptiveStatistics64.RequireFinite(global::System.Math.Log(value)),ref sum,ref correction);
        }
        if(zero)return new(input.Length,double.NegativeInfinity,0d,true,false);
        double log=DescriptiveStatistics64.RequireFinite(sum+correction);
        double likelihood=DescriptiveStatistics64.RequireFinite(global::System.Math.Exp(log));
        return new(input.Length,log,likelihood,false,likelihood==0d);
    }
}
