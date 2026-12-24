using System.Collections.Immutable;

namespace Dw.Tools.Math.Statistics;

/// <summary>Exact counts in underflow, interior bins and overflow, in that order.</summary>
public sealed record StreamingHistogramResult64(ImmutableArray<double> Edges, ImmutableArray<int> Counts, int Count);

/// <summary>Observed representative and exact strict/inclusive ranks, with distance to the requested one-based rank.</summary>
public sealed record StreamingRankCertificate64(int TargetRank, double Representative, int StrictRank, int InclusiveRank, int RankError);

/// <summary>Bounded fixed-edge histogram and deterministic data-dependent rank certificate. Not thread-safe.</summary>
public sealed class StreamingHistogram64
{
    private readonly double[] edges;
    private readonly int[] counts, multiplicities;
    private readonly double[] minima;
    private readonly int budget;
    private int count, maxMultiplicity;
    private double maximum;

    public StreamingHistogram64(IEnumerable<double> edges, int maxObservations)
    {
        ArgumentNullException.ThrowIfNull(edges);
        if(maxObservations is <1 or >1_000_000) throw new ArgumentOutOfRangeException(nameof(maxObservations));
        this.edges=edges.Take(4098).Select(x=>x==0d?0d:x).ToArray();
        if(this.edges.Length is <2 or >4097) throw new ArgumentException("Invalid edge count.",nameof(edges));
        for(int i=0;i<this.edges.Length;i++)
            if(!double.IsFinite(this.edges[i]) || (i>0 && this.edges[i]<=this.edges[i-1]))
                throw new ArgumentException("Edges must be finite and strictly increasing.",nameof(edges));
        budget=maxObservations;
        counts=new int[this.edges.Length+1];
        multiplicities=new int[counts.Length];
        minima=new double[counts.Length];
    }

    public void Add(double value)
    {
        if(!double.IsFinite(value)) throw new ArgumentOutOfRangeException(nameof(value));
        if(count==budget) throw new InvalidOperationException("Observation budget exhausted.");
        if(value==0d)value=0d;
        int i=Array.BinarySearch(edges,value);
        int bucket=i>=0?i+1:~i;
        if(counts[bucket]==0 || value<minima[bucket]) {minima[bucket]=value;multiplicities[bucket]=1;}
        else if(value==minima[bucket]) multiplicities[bucket]++;
        if(count==0 || value>maximum){maximum=value;maxMultiplicity=1;}
        else if(value==maximum)maxMultiplicity++;
        counts[bucket]++;count++;
    }

    public StreamingHistogramResult64 GetResult()=>new(ImmutableArray.CreateRange(edges),ImmutableArray.CreateRange(counts),count);

    public StreamingRankCertificate64 QueryRank(int targetRank,int maxRankError)
    {
        if(maxRankError<0 || maxRankError>=budget)throw new ArgumentOutOfRangeException(nameof(maxRankError));
        if(count==0)throw new InvalidOperationException("Empty stream.");
        if(targetRank<1 || targetRank>count)throw new ArgumentOutOfRangeException(nameof(targetRank));
        if(targetRank==count)return new(targetRank,maximum,count-maxMultiplicity,count,0);
        int earlier=0;
        for(int i=0;i<counts.Length;i++)
        {
            if(targetRank<=earlier+counts[i])
            {
                int inclusive=earlier+multiplicities[i];
                int error=global::System.Math.Max(0,targetRank-inclusive);
                if(error>maxRankError)throw new InvalidOperationException("Requested rank accuracy unavailable.");
                return new(targetRank,minima[i],earlier,inclusive,error);
            }
            earlier+=counts[i];
        }
        throw new InvalidOperationException("Invalid histogram state.");
    }
}
