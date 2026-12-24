using System.Diagnostics;
using System.Text.Json;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17StreamingStochasticObservationTests
{
    private const string Ledger="docs/planning/evidence/m17-streaming-stochastic-oracles-rs984.json";
    private static string Root()
    {
        DirectoryInfo? d=new(AppContext.BaseDirectory);
        while(d is not null)
        {
            if(File.Exists(Path.Combine(d.FullName,"global.json")) && File.Exists(Path.Combine(d.FullName,Ledger)))return d.FullName;
            d=d.Parent;
        }
        throw new InvalidOperationException("The C04 RED oracle ledger is required.");
    }
    private static JsonDocument Read()=>JsonDocument.Parse(File.ReadAllText(Path.Combine(Root(),Ledger)));
    private static double[] Values(JsonElement e)=>e.EnumerateArray().Select(x=>x.GetDouble()).ToArray();
    private static int[] Integers(JsonElement e)=>e.EnumerateArray().Select(x=>x.GetInt32()).ToArray();
    private static string Git(string root,params string[] args)
    {
        using var process=new Process{StartInfo=new ProcessStartInfo{FileName="git",WorkingDirectory=root,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true}};
        foreach(var arg in args)process.StartInfo.ArgumentList.Add(arg);
        Assert.IsTrue(process.Start());
        var output=process.StandardOutput.ReadToEndAsync();var errors=process.StandardError.ReadToEndAsync();
        if(!process.WaitForExit(30000)){process.Kill(entireProcessTree:true);throw new TimeoutException("Read-only Git inspection timed out.");}
        Assert.AreEqual(0,process.ExitCode,errors.GetAwaiter().GetResult());
        return output.GetAwaiter().GetResult().Trim();
    }

    [TestMethod]
    public void RetainedSourcePinsResolveAtObservationCommit()
    {
        using var doc=Read();
        var e=doc.RootElement;
        string commit=e.GetProperty("sourceResultCommit").GetString()!;
        foreach(var pin in e.GetProperty("sourcePins").EnumerateArray())
            Assert.AreEqual(pin.GetProperty("blob").GetString(),Git(Root(),"rev-parse",commit+":"+pin.GetProperty("path").GetString()));
    }

    [TestMethod]
    public void ExactRankBracketsAndExistingBatchQuantileConventions()
    {
        using var doc=Read();
        var e=doc.RootElement.GetProperty("rank");
        var sample=Values(e.GetProperty("sample"));
        var ranks=Values(e.GetProperty("rankValues"));
        CollectionAssert.AreEqual(Values(e.GetProperty("sorted")),sample.OrderBy(x=>x).ToArray());
        CollectionAssert.AreEqual(Integers(e.GetProperty("strict")),ranks.Select(v=>sample.Count(x=>x<v)).ToArray());
        CollectionAssert.AreEqual(Integers(e.GetProperty("inclusive")),ranks.Select(v=>sample.Count(x=>x<=v)).ToArray());
        Assert.AreEqual(e.GetProperty("nearestRankMedian").GetDouble(),QuantileStatistics64.Evaluate(sample,0.5,QuantileConvention64.NearestRank,6));
        Assert.AreEqual(e.GetProperty("type7Median").GetDouble(),QuantileStatistics64.Evaluate(sample,0.5,QuantileConvention64.Type7,6));
    }

    [TestMethod]
    public void CandidateHalfOpenHistogramReferenceConservesMass()
    {
        using var doc=Read();
        var e=doc.RootElement.GetProperty("histogram");
        var sample=Values(e.GetProperty("sample"));
        var edges=Values(e.GetProperty("edges"));
        var counts=Enumerable.Range(0,edges.Length-1).Select(i=>sample.Count(x=>x>=edges[i]&&x<edges[i+1])).ToArray();
        CollectionAssert.AreEqual(Integers(e.GetProperty("bins")),counts);
        int under=sample.Count(x=>x<edges[0]),over=sample.Count(x=>x>=edges[^1]);
        Assert.AreEqual(e.GetProperty("underflow").GetInt32(),under);
        Assert.AreEqual(e.GetProperty("overflow").GetInt32(),over);
        Assert.AreEqual(sample.Length,counts.Sum()+under+over);
    }

    [TestMethod]
    public void CandidateFullSlidingWindowReferencesUseIndependentRecomputation()
    {
        using var doc=Read();
        var e=doc.RootElement.GetProperty("window");
        var sample=Values(e.GetProperty("sample"));
        int length=e.GetProperty("length").GetInt32();
        var windows=Enumerable.Range(0,sample.Length-length+1).Select(i=>sample.Skip(i).Take(length).ToArray()).ToArray();
        CollectionAssert.AreEqual(Values(e.GetProperty("sums")),windows.Select(w=>w.Sum()).ToArray());
        CollectionAssert.AreEqual(Values(e.GetProperty("means")),windows.Select(w=>w.Average()).ToArray());
        CollectionAssert.AreEqual(Values(e.GetProperty("sampleVariances")),windows.Select(w=>w.Sum(v=>(v-w.Average())*(v-w.Average()))/(w.Length-1)).ToArray());
    }

    [TestMethod]
    public void PartitionReferenceDoesNotAssumeMergeApiAndOrderedCheckpointReplays()
    {
        using var doc=Read();
        var e=doc.RootElement.GetProperty("merge");
        var left=Values(e.GetProperty("left"));
        var right=Values(e.GetProperty("right"));
        var sample=left.Concat(right).ToArray();
        double mean=sample.Average(), m2=sample.Sum(x=>(x-mean)*(x-mean));
        Assert.AreEqual(e.GetProperty("count").GetInt32(),sample.Length);
        Assert.AreEqual(e.GetProperty("mean").GetDouble(),mean);
        Assert.AreEqual(e.GetProperty("m2").GetDouble(),m2);
        var stream=new StreamingMoments64(sample.Length);
        foreach(var x in left)stream.Add(x);
        var resumed=StreamingMoments64.FromSnapshot(stream.Snapshot());
        foreach(var x in right){stream.Add(x);resumed.Add(x);}
        Assert.AreEqual(stream.Snapshot(),resumed.Snapshot());
        var result=stream.GetResult();
        Assert.AreEqual(sample.Length,result.Count);
        Assert.AreEqual(mean,result.Mean!.Value,1e-12);
        Assert.AreEqual(e.GetProperty("populationVariance").GetDouble(),result.PopulationVariance!.Value,1e-12);
        Assert.AreEqual(e.GetProperty("sampleVarianceNumerator").GetDouble()/e.GetProperty("sampleVarianceDenominator").GetDouble(),result.SampleVariance!.Value,1e-12);
    }

    [TestMethod]
    public void FiniteMarkovReferenceEnumeratesPathsAndExistingRandomReplays()
    {
        using var doc=Read();
        var e=doc.RootElement.GetProperty("markov");
        var weights=e.GetProperty("weights").EnumerateArray().Select(Integers).ToArray();
        int denominator=e.GetProperty("denominator").GetInt32(),start=e.GetProperty("start").GetInt32();
        foreach(var row in weights)Assert.AreEqual(denominator,row.Sum());
        foreach(var step in e.GetProperty("steps").EnumerateArray())
        {
            int n=step.GetProperty("n").GetInt32();
            var counts=new int[weights.Length];
            void Walk(int state,int depth,int product)
            {
                if(depth==n){counts[state]+=product;return;}
                for(int j=0;j<weights.Length;j++)Walk(j,depth+1,product*weights[state][j]);
            }
            Walk(start,0,1);
            CollectionAssert.AreEqual(Integers(step.GetProperty("numerators")),counts);
            Assert.AreEqual(step.GetProperty("denominator").GetInt32(),counts.Sum());
        }
        var random=new SplitMix64Random(0);
        _=random.NextBoundedUInt64(4,4);
        var resumed=SplitMix64Random.FromSnapshot(SplitMix64PositionCodec.Parse(SplitMix64PositionCodec.Format(random.Snapshot())));
        Assert.AreEqual(random.NextBoundedUInt64(4,4),resumed.NextBoundedUInt64(4,4));
        Assert.AreEqual(random.Snapshot(),resumed.Snapshot());
    }
}
