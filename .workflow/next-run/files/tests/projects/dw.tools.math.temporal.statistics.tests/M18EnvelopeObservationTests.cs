using System.Diagnostics;
using dw.quantities;
using Dw.Tools.Math.Temporal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Statistics.Tests;

[TestClass]
public sealed class M18EnvelopeObservationTests
{
    private static TemporalInstant T(int n) => new(TemporalInstant.UniformUnixSecondsScaleId,new ExactRational(n,24000));
    private static SignedElapsedDuration Gap(int n) => new(new ExactRational(n,24000));
    private static WindowedSeriesSample64 S(int n,double v) => new(T(n),v);
    private static IReadOnlyList<ResampledSeriesPoint64> Run(WindowedSeriesSample64[] s,TemporalInstant[] t,int gap)
        => PointResampling64.Linear(s,t,256,4096,Gap(gap));

    [TestMethod]
    public void ObserveNominalAndMaximum()
    {
        Observe(160,[0,96,159],[96,63,1],96);
        Observe(4096,[..Enumerable.Range(0,255).Select(i=>16*i),4095],Enumerable.Repeat(256,16).ToArray(),31);
    }

    private static void Observe(int count,int[] knots,int[] blocks,int gap)
    {
        var source=knots.Select((n,i)=>S(n,i%2)).ToArray();
        var grid=Enumerable.Range(0,count).Select(T).ToArray();
        var grids=new List<TemporalInstant[]>();
        int offset=0;
        foreach(int length in blocks){grids.Add(grid.Skip(offset).Take(length).ToArray());offset+=length;}
        Assert.AreEqual(count,offset);
        IReadOnlyList<ResampledSeriesPoint64> Full()=>Run(source,grid,gap);
        IReadOnlyList<ResampledSeriesPoint64> Split()=>grids.SelectMany(g=>Run(source,g,gap)).ToArray();
        var full=Full();var split=Split();
        double maxCross=0;
        for(int n=0;n<count;n++)
        {
            int k=Array.BinarySearch(knots,n);
            bool observed=k>=0;
            int lo=observed?k:~k-1, hi=observed?k:~k;
            int denominator=observed?1:knots[hi]-knots[lo];
            int numerator=observed?k%2:(lo%2==0?n-knots[lo]:knots[hi]-n);
            // Small exact integers: independent hardware division of exactly represented operands.
            double expected=(double)numerator/denominator;
            double gain=full[n].Value!.Value;
            Assert.AreEqual(BitConverter.DoubleToInt64Bits(expected),BitConverter.DoubleToInt64Bits(gain));
            Assert.AreEqual(BitConverter.DoubleToInt64Bits(gain),BitConverter.DoubleToInt64Bits(split[n].Value!.Value));
            Assert.AreEqual(grid[n],full[n].Instant);
            Assert.AreEqual(full[n].Instant,split[n].Instant);
            Assert.AreEqual(observed?SeriesPointProvenance.Observed:SeriesPointProvenance.Interpolated,full[n].Provenance);
            Assert.AreEqual(full[n].Provenance,split[n].Provenance);
            Assert.AreEqual(T(knots[lo]),full[n].SourceStart);
            Assert.AreEqual(T(knots[hi]),full[n].SourceEnd);
            Assert.AreEqual(full[n].SourceStart,split[n].SourceStart);
            Assert.AreEqual(full[n].SourceEnd,split[n].SourceEnd);
            Assert.AreEqual((double)numerator/(2*denominator),gain*0.5);
            double cross=1-2*gain;
            double reference=(double)(denominator-2*numerator)/denominator;
            maxCross=global::System.Math.Max(maxCross,global::System.Math.Abs(cross-reference));
            Assert.IsTrue(double.IsFinite(cross));
            Assert.AreEqual(0d,0d*gain);
            Assert.AreEqual(0.5,(1-gain)*0.5+gain*0.5,1e-15);
        }
        Console.WriteLine($"ENVELOPE|frames={count}|knots={knots.Length}|maxCrossDifference={maxCross:R}|PASS");
        Measure(count,"full",Full);
        Measure(count,"split",Split);
    }

    private static void Measure(int count,string mode,Func<IReadOnlyList<ResampledSeriesPoint64>> call)
    {
        _=call();
        for(int i=0;i<3;i++)
        {
            long before=GC.GetAllocatedBytesForCurrentThread();
            long start=Stopwatch.GetTimestamp();
            var result=call();
            long end=Stopwatch.GetTimestamp();
            long bytes=GC.GetAllocatedBytesForCurrentThread()-before;
            Assert.AreEqual(count,result.Count);
            Console.WriteLine($"ENVELOPE-COST|frames={count}|mode={mode}|rep={i+1}|bytes={bytes}|ticks={end-start}|frequency={Stopwatch.Frequency}|runtime={Environment.Version}");
        }
    }

    [TestMethod]
    public void ExistingRefusalsAndCallerPolicyGaps()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>Run([S(0,0),S(4096,1)],Enumerable.Range(0,4097).Select(T).ToArray(),4096));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>Run(Enumerable.Range(0,257).Select(i=>S(i,i%2)).ToArray(),[T(0)],1));
        Assert.ThrowsExactly<ArgumentException>(()=>Run([S(0,0),S(0,1)],[T(0)],1));
        Assert.ThrowsExactly<ArgumentException>(()=>Run([S(1,0),S(0,1)],[T(0)],1));
        Assert.ThrowsExactly<ArithmeticException>(()=>Run([S(0,double.NaN)],[T(0)],1));
        Assert.ThrowsExactly<ArgumentException>(()=>Run([S(0,0)],[],1));
        var missing=Run([S(1,0),S(2,1)],[T(0),T(3)],1);
        Assert.IsTrue(missing.All(p=>p.Value is null && p.Provenance==SeriesPointProvenance.Missing));
        Assert.AreEqual(2d,Run([S(0,2)],[T(0)],1)[0].Value!.Value);
        Console.WriteLine("ENVELOPE-POLICY|missing=missing-provenance|out-of-range=accepted-by-generic-api|cancellation=not-covered");
    }
}
