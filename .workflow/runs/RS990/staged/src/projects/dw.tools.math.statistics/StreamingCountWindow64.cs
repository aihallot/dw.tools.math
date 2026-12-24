namespace Dw.Tools.Math.Statistics;

/// <summary>Bounded arrival-order count window; mutable and not thread-safe.</summary>
public sealed class StreamingCountWindow64
{
    private readonly double[] ring;
    private readonly int budget;
    private int count, next;
    private FiniteDescriptiveStatistics64? result;

    public StreamingCountWindow64(int width,int maxObservations)
    {
        if(width is <1 or >DescriptiveStatistics64.MaximumObservations)
            throw new ArgumentOutOfRangeException(nameof(width));
        if(maxObservations<width || maxObservations>StreamingMoments64.MaximumObservations)
            throw new ArgumentOutOfRangeException(nameof(maxObservations));
        ring=new double[width];
        budget=maxObservations;
    }

    public int Count=>count;
    public int Width=>ring.Length;
    public FiniteDescriptiveStatistics64? GetResult()=>result;

    public void Add(double value)
    {
        if(!double.IsFinite(value))throw new ArgumentOutOfRangeException(nameof(value));
        if(count==budget)throw new InvalidOperationException("Observation budget exhausted.");
        FiniteDescriptiveStatistics64? candidate=null;
        if(count+1>=ring.Length)
        {
            var ordered=new double[ring.Length];
            for(int i=0;i<ordered.Length-1;i++)
                ordered[i]=ring[(next+1+i)%ring.Length];
            ordered[^1]=value;
            candidate=DescriptiveStatistics64.Analyze(ordered);
        }
        ring[next]=value;
        next=(next+1)%ring.Length;
        count++;
        result=candidate;
    }
}
