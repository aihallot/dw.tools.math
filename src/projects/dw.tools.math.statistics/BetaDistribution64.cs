using System;
namespace Dw.Tools.Math.Statistics;

/// <summary>Bounded beta density and direct regularized tails; empirical accuracy.</summary>
public sealed class BetaDistribution64
{
    public const int MaximumNumericalSteps = 65536;
    public double Alpha { get; }
    public double Beta { get; }
    private readonly int _budget;
    public BetaDistribution64(double alpha, double beta, int maxNumericalSteps)
    {
        if (!double.IsFinite(alpha) || alpha < 1d || alpha > 32d) throw new ArgumentOutOfRangeException(nameof(alpha));
        if (!double.IsFinite(beta) || beta < 1d || beta > 32d) throw new ArgumentOutOfRangeException(nameof(beta));
        if (maxNumericalSteps is < 1 or > MaximumNumericalSteps) throw new ArgumentOutOfRangeException(nameof(maxNumericalSteps));
        Alpha=alpha; Beta=beta; _budget=maxNumericalSteps;
    }
    private void Step(ref int steps)
    {
        if (steps >= _budget) throw new ArithmeticException("Beta work budget exhausted.");
        steps++;
    }
    private double LogGamma(double x, ref int steps)
    {
        double shift=0d;
        while(x<16d){Step(ref steps);shift+=global::System.Math.Log(x);x+=1d;}
        Step(ref steps);
        double t=1d/x, t2=t*t;
        return (x-0.5d)*global::System.Math.Log(x)-x+0.5d*global::System.Math.Log(2d*global::System.Math.PI)+t*(1d/12d+t2*(-1d/360d+t2*(1d/1260d+t2*(-1d/1680d+t2/1188d))))-shift;
    }
    private double LogNorm(ref int steps) => LogGamma(Alpha+Beta,ref steps)-LogGamma(Alpha,ref steps)-LogGamma(Beta,ref steps);
    private static double Positive(double x)
    {
        if(!double.IsFinite(x)||x<=0d||double.IsSubnormal(x))throw new ArithmeticException("Beta result outside normal binary64 profile.");
        return x;
    }
    private static void Check(double x){if(!double.IsFinite(x))throw new ArgumentOutOfRangeException(nameof(x));}
    public double ProbabilityDensity(double value)
    {
        Check(value);
        if(value<0d||value>1d)return 0d;
        if(value==0d)return Alpha==1d?Beta:0d;
        if(value==1d)return Beta==1d?Alpha:0d;
        int steps=0;
        return Positive(global::System.Math.Exp(LogNorm(ref steps)+(Alpha-1d)*global::System.Math.Log(value)+(Beta-1d)*double.LogP1(-value)));
    }
    public double CumulativeProbability(double value)=>Tail(value,false);
    public double SurvivalProbability(double value)=>Tail(value,true);
    private double Tail(double x,bool upper)
    {
        Check(x);
        if(x<=0d)return upper?1d:0d;
        if(x>=1d)return upper?0d:1d;
        int steps=0;
        bool directUpper=x>(Alpha+1d)/(Alpha+Beta+2d);
        double a=directUpper?Beta:Alpha,b=directUpper?Alpha:Beta,z=directUpper?1d-x:x;
        double log=LogNorm(ref steps)+Alpha*global::System.Math.Log(x)+Beta*double.LogP1(-x);
        double direct=Positive(global::System.Math.Exp(log+global::System.Math.Log(Fraction(a,b,z,ref steps))-global::System.Math.Log(a)));
        if(direct>=1d)throw new ArithmeticException("Invalid direct beta tail.");
        return upper==directUpper?direct:1d-direct;
    }
    private double Fraction(double a,double b,double x,ref int steps)
    {
        const double tiny=1e-300;
        double c=1d,d=1d-(a+b)*x/(a+1d);
        if(global::System.Math.Abs(d)<tiny)throw new ArithmeticException("Beta fraction breakdown.");
        d=1d/d;double h=d;int stable=0;
        for(int m=1;;m++)
        {
            Step(ref steps);
            double m2=2d*m;
            double k=m*(b-m)*x/((a+m2-1d)*(a+m2));
            d=1d+k*d;c=1d+k/c;
            if(global::System.Math.Abs(d)<tiny||global::System.Math.Abs(c)<tiny)throw new ArithmeticException("Beta fraction breakdown.");
            d=1d/d;h*=d*c;
            k=-(a+m)*(a+b+m)*x/((a+m2)*(a+m2+1d));
            d=1d+k*d;c=1d+k/c;
            if(global::System.Math.Abs(d)<tiny||global::System.Math.Abs(c)<tiny)throw new ArithmeticException("Beta fraction breakdown.");
            d=1d/d;double delta=d*c;h*=delta;
            if(!double.IsFinite(h)||h<=0d)throw new ArithmeticException("Invalid beta fraction.");
            stable=global::System.Math.Abs(delta-1d)<=1e-14?stable+1:0;
            if(stable==3)return h;
        }
    }
}
