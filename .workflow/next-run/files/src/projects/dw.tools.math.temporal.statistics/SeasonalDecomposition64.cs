using Dw.Tools.Math.Temporal;

namespace Dw.Tools.Math.Temporal.Statistics;

/// <summary>Bounded classical additive decomposition on an explicit elapsed-uniform grid.</summary>
public static class SeasonalDecomposition64
{
    public static IReadOnlyList<SeasonalSeriesPoint64> Additive(
        IReadOnlyList<ResampledSeriesPoint64> series, SignedElapsedDuration step,
        int period, int maxCount)
    {
        ArgumentNullException.ThrowIfNull(series);
        if(step.CompareTo(default)<=0) throw new ArgumentOutOfRangeException(nameof(step));
        if(period is < 2 or > 64) throw new ArgumentOutOfRangeException(nameof(period));
        if(maxCount is < 1 or > 4096) throw new ArgumentOutOfRangeException(nameof(maxCount));
        int n=series.Count;
        if(n>maxCount) throw new ArgumentOutOfRangeException(nameof(series));
        if(n<3*period) throw new ArgumentException("At least three periods required.",nameof(series));
        var grid=new TemporalInstant[n];
        var values=new double[n];
        for(int i=0;i<n;i++)
        {
            var point=series[i];
            ArgumentNullException.ThrowIfNull(point);
            if(point.Value is not double v || point.Provenance==SeriesPointProvenance.Missing ||
                !double.IsFinite(v) || global::System.Math.Abs(v)>1e6)
                throw new ArgumentException("Complete bounded finite values required.",nameof(series));
            grid[i]=point.Instant;
            if(i>0 && grid[i].DifferenceFrom(grid[i-1]).CompareTo(step)!=0)
                throw new ArgumentException("Exact elapsed-uniform grid required.",nameof(series));
            values[i]=v;
        }
        int half=period/2;
        bool even=period%2==0;
        var trend=new double?[n];
        var sums=new double[period];
        var counts=new int[period];
        for(int i=half;i<n-half;i++)
        {
            double total=0;
            for(int j=-half;j<=half;j++)
                total+=values[i+j]*(even && (j==-half || j==half)?0.5:1);
            double mean=total/period;
            trend[i]=mean;
            sums[i%period]+=values[i]-mean;
            counts[i%period]++;
        }
        for(int p=0;p<period;p++)
        {
            if(counts[p]==0) throw new ArithmeticException("Unsupported seasonal phase.");
            sums[p]/=counts[p];
        }
        double center=sums.Average();
        var result=new SeasonalSeriesPoint64[n];
        for(int i=0;i<n;i++)
        {
            double seasonal=sums[i%period]-center;
            double? residual=trend[i] is double t?values[i]-t-seasonal:null;
            if(!double.IsFinite(seasonal) || (residual is double rr && !double.IsFinite(rr)))
                throw new ArithmeticException("Nonfinite decomposition.");
            result[i]=new(grid[i],trend[i],seasonal,residual);
        }
        return Array.AsReadOnly(result);
    }
}
