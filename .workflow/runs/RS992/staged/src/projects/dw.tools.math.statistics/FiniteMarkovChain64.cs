using System.Collections.Immutable;
using System.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Statistics;

public sealed record FiniteMarkovPath64(ImmutableArray<int> States, SplitMix64Position FinalPosition);

/// <summary>Bounded homogeneous integer-weight discrete-time chain.</summary>
public sealed class FiniteMarkovChain64
{
    private readonly int[,] weights;
    public int StateCount { get; }
    public int Denominator { get; }

    public FiniteMarkovChain64(int[,] weights,int denominator)
    {
        ArgumentNullException.ThrowIfNull(weights);
        if(denominator is <1 or >65536)throw new ArgumentOutOfRangeException(nameof(denominator));
        int n=weights.GetLength(0);
        if(n is <1 or >16 || weights.GetLength(1)!=n)throw new ArgumentException("Invalid dimensions.",nameof(weights));
        this.weights=(int[,])weights.Clone();
        for(int i=0;i<n;i++)
        {
            long sum=0;
            for(int j=0;j<n;j++)
            {
                int w=this.weights[i,j];
                if(w<0)throw new ArgumentException("Negative weight.",nameof(weights));
                sum+=w;
            }
            if(sum!=denominator)throw new ArgumentException("Invalid row mass.",nameof(weights));
        }
        StateCount=n;Denominator=denominator;
    }

    private void ValidateState(int initialState)
    {
        if(initialState<0 || initialState>=StateCount)throw new ArgumentOutOfRangeException(nameof(initialState));
    }

    public ImmutableArray<ExactRational> Propagate(int initialState,int steps)
    {
        ValidateState(initialState);
        if(steps is <0 or >128)throw new ArgumentOutOfRangeException(nameof(steps));
        var current=new BigInteger[StateCount];current[initialState]=BigInteger.One;
        for(int k=0;k<steps;k++)
        {
            var next=new BigInteger[StateCount];
            for(int i=0;i<StateCount;i++)
                for(int j=0;j<StateCount;j++)next[j]+=current[i]*weights[i,j];
            current=next;
        }
        var denominator=BigInteger.Pow(Denominator,steps);
        return current.Select(x=>new ExactRational(x,denominator)).ToImmutableArray();
    }

    public FiniteMarkovPath64 Sample(int initialState,int steps,SplitMix64Position position,int maxRawDraws)
    {
        ValidateState(initialState);
        if(steps is <0 or >4096)throw new ArgumentOutOfRangeException(nameof(steps));
        if(maxRawDraws is <1 or >65536)throw new ArgumentOutOfRangeException(nameof(maxRawDraws));
        var random=SplitMix64Random.FromSnapshot(position);
        var path=ImmutableArray.CreateBuilder<int>(steps+1);
        int state=initialState;path.Add(state);
        for(int k=0;k<steps;k++)
        {
            int remaining=maxRawDraws-(int)(random.Counter-position.Counter);
            if(remaining<=0)throw new InvalidOperationException("Raw draw budget exhausted.");
            ulong draw=random.NextBoundedUInt64((ulong)Denominator,remaining);
            int cumulative=0;
            for(int j=0;j<StateCount;j++)
            {
                cumulative+=weights[state,j];
                if(draw<(ulong)cumulative){state=j;break;}
            }
            path.Add(state);
        }
        return new(path.MoveToImmutable(),random.Snapshot());
    }
}
