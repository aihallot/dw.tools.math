using System.Diagnostics;
using System.Text.Json;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17RegressionResamplingObservationTests
{
    private const string Ledger="docs/planning/evidence/m17-regression-resampling-oracles-rs967.json";
    private static string Root()
    {
        DirectoryInfo? d=new(AppContext.BaseDirectory);
        while(d is not null)
        {
            if(File.Exists(Path.Combine(d.FullName,"global.json")) && File.Exists(Path.Combine(d.FullName,Ledger)))return d.FullName;
            d=d.Parent;
        }
        throw new InvalidOperationException("The C03 RED oracle ledger is required.");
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

    [TestMethod] public void ObservePinnedReuseAndCompiledRandomSurface()
    {
        using var doc=Read();var d=doc.RootElement;
        string root=Root(),commit=d.GetProperty("sourceCommit").GetString()!;
        var pins=d.GetProperty("sourcePins").EnumerateArray().ToArray();
        Assert.AreEqual(8,pins.Length);
        Assert.AreEqual(8,pins.Select(e=>e.GetProperty("path").GetString()).Distinct(StringComparer.Ordinal).Count());
        foreach(var pin in pins)
        {
            string path=pin.GetProperty("path").GetString()!,sha=pin.GetProperty("gitBlobSha").GetString()!;
            Assert.AreEqual(sha,Git(root,"rev-parse",commit+":"+path),path);
        }
        var assembly=typeof(SplitMix64Random).Assembly;
        CollectionAssert.Contains(assembly.GetExportedTypes(),typeof(SplitMix64PositionCodec));
        Assert.IsNotNull(typeof(SplitMix64Random).GetMethod("NextBoundedUInt64",[typeof(ulong),typeof(int)]));
        foreach(var t in assembly.GetExportedTypes().OrderBy(t=>t.FullName,StringComparer.Ordinal))Console.WriteLine(t.FullName);
    }

    [TestMethod] public void IndependentMultipleAndPolynomialReferences()
    {
        using var doc=Read();
        var m=doc.RootElement.GetProperty("multiple");
        var rows=m.GetProperty("design").EnumerateArray().Select(Values).ToArray();
        var response=Values(m.GetProperty("response"));var coefficients=Values(m.GetProperty("coefficients"));
        Assert.AreEqual(4,rows.Length);
        for(int i=0;i<rows.Length;i++)Assert.AreEqual(response[i],rows[i].Zip(coefficients,(x,b)=>x*b).Sum());
        for(int i=0;i<coefficients.Length;i++)
            for(int k=0;k<coefficients.Length;k++)Assert.AreEqual(i==k?4d:0d,rows.Sum(r=>r[i]*r[k]));
        var p=doc.RootElement.GetProperty("polynomial");var x=Values(p.GetProperty("x"));
        var y=Values(p.GetProperty("response"));var b=Values(p.GetProperty("coefficients"));
        for(int i=0;i<x.Length;i++)Assert.AreEqual(y[i],b[0]+b[1]*x[i]+b[2]*x[i]*x[i]);
        Assert.AreEqual(5,x.Distinct().Count());
    }

    [TestMethod] public void IndependentGroupedLogisticScoreReference()
    {
        using var doc=Read();var l=doc.RootElement.GetProperty("logistic");
        var x=Integers(l.GetProperty("x"));var y=Integers(l.GetProperty("response"));
        var p=Values(l.GetProperty("probabilities"));var b=Values(l.GetProperty("coefficients"));
        for(int k=0;k<p.Length;k++)Assert.AreEqual(p[k],1d/(1d+global::System.Math.Exp(-(b[0]+b[1]*k))),1e-14);
        Assert.AreEqual(0d,x.Select((v,i)=>y[i]-p[v]).Sum(),1e-14);
        Assert.AreEqual(0d,x.Select((v,i)=>v*(y[i]-p[v])).Sum(),1e-14);
    }

    [TestMethod] public void ExhaustiveSmallBootstrapAndPermutationReferences()
    {
        using var doc=Read();var d=doc.RootElement;
        var b=d.GetProperty("bootstrap");var values=Values(b.GetProperty("input"));
        var means=(from first in values from second in values select (first+second)/2d).GroupBy(x=>x).OrderBy(g=>g.Key).ToArray();
        CollectionAssert.AreEqual(Values(b.GetProperty("meanSupport")),means.Select(g=>g.Key).ToArray());
        CollectionAssert.AreEqual(Integers(b.GetProperty("multiplicities")),means.Select(g=>g.Count()).ToArray());
        var perm=d.GetProperty("permutation");var indexes=Integers(perm.GetProperty("input"));
        string[] actual=(from a in indexes from c in indexes from e in indexes where a!=c && a!=e && c!=e select $"{a}{c}{e}").OrderBy(s=>s,StringComparer.Ordinal).ToArray();
        CollectionAssert.AreEqual(perm.GetProperty("ordered").EnumerateArray().Select(e=>e.GetString()).ToArray(),actual);
        Assert.AreEqual(perm.GetProperty("outcomes").GetInt32(),actual.Length);
    }

    [TestMethod] public void ExistingBoundedDrawMatchesFrozenTwoPositionReplay()
    {
        using var doc=Read();var r=doc.RootElement.GetProperty("replay");
        var g=new SplitMix64Random(r.GetProperty("seed").GetUInt64());
        var expected=Integers(r.GetProperty("indices"));
        var words=r.GetProperty("rawWordsHex").EnumerateArray().Select(e=>Convert.ToUInt64(e.GetString(),16)).ToArray();
        ulong bound=r.GetProperty("bound").GetUInt64();
        Assert.AreEqual(expected[0],(int)(words[0]%bound));
        Assert.AreEqual(expected[1],(int)(words[1]%bound));
        Assert.AreEqual((ulong)expected[0],g.NextBoundedUInt64(bound,1));
        var continued=SplitMix64Random.FromSnapshot(SplitMix64PositionCodec.Parse(SplitMix64PositionCodec.Format(g.Snapshot())));
        Assert.AreEqual((ulong)expected[1],g.NextBoundedUInt64(bound,1));
        Assert.AreEqual((ulong)expected[1],continued.NextBoundedUInt64(bound,1));
        Assert.AreEqual(r.GetProperty("counter").GetUInt64(),g.Counter);
        Assert.AreEqual(g.Snapshot(),continued.Snapshot());
    }
    [TestMethod] public void ExistingBoundedDrawsSupportFrozenDescendingPermutationChoices()
    {
        var g=new SplitMix64Random(0UL);
        Assert.AreEqual(1UL,g.NextBoundedUInt64(3UL,1));
        var continued=SplitMix64Random.FromSnapshot(SplitMix64PositionCodec.Parse(SplitMix64PositionCodec.Format(g.Snapshot())));
        Assert.AreEqual(0UL,g.NextBoundedUInt64(2UL,1));
        Assert.AreEqual(0UL,continued.NextBoundedUInt64(2UL,1));
        Assert.AreEqual(2UL,g.Counter);
        Assert.AreEqual(g.Snapshot(),continued.Snapshot());
    }

    [TestMethod] public void ExhaustiveDescendingSwapChoicesMapBijectivelyToThreePositionPermutations()
    {
        var outcomes=new HashSet<string>(StringComparer.Ordinal);
        for(int j2=0;j2<3;j2++)
            for(int j1=0;j1<2;j1++)
            {
                int[] indexes=[0,1,2];
                (indexes[2],indexes[j2])=(indexes[j2],indexes[2]);
                (indexes[1],indexes[j1])=(indexes[j1],indexes[1]);
                Assert.IsTrue(outcomes.Add(string.Concat(indexes.Select(i=>i.ToString(global::System.Globalization.CultureInfo.InvariantCulture)))));
                if(j2==1 && j1==0)CollectionAssert.AreEqual(new[]{2,0,1},indexes);
            }
        CollectionAssert.AreEquivalent(new[]{"012","021","102","120","201","210"},outcomes.ToArray());
    }

    [TestMethod] public void SmallBoundRejectedWordCountsAgainstPrivateReplayBudget()
    {
        const ulong seed=0x61c8864680b583ebUL;
        var start=new SplitMix64Random(seed).Snapshot();
        var raw=SplitMix64Random.FromSnapshot(start);
        Assert.AreEqual(0UL,raw.NextUInt64());
        Assert.AreEqual(0xe220a8397b1dcdafUL,raw.NextUInt64());
        var shortBudget=SplitMix64Random.FromSnapshot(start);
        Assert.ThrowsExactly<InvalidOperationException>(()=>shortBudget.NextBoundedUInt64(3UL,1));
        Assert.AreEqual(1UL,shortBudget.Counter);
        var replay=SplitMix64Random.FromSnapshot(start);
        Assert.AreEqual(1UL,replay.NextBoundedUInt64(3UL,2));
        Assert.AreEqual(2UL,replay.Counter);
        Assert.AreEqual(0UL,start.Counter);
    }
}
