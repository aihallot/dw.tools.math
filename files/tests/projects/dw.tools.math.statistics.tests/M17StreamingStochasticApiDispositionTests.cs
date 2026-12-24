using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using System.Collections.Immutable;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17StreamingStochasticApiDispositionTests
{
    private const string Ledger = "docs/discovery/qualification/m17-streaming-stochastic-api-disposition-rs997.json";
    private static string Text(JsonElement node,string key) => node.GetProperty(key).GetString()!;
    private static string Root()
    {
        DirectoryInfo? d = new(AppContext.BaseDirectory);
        while(d is not null)
        {
            if(File.Exists(Path.Combine(d.FullName,"global.json")) && File.Exists(Path.Combine(d.FullName,Ledger))) return d.FullName;
            d=d.Parent;
        }
        throw new InvalidOperationException("The M17 C04 disposition ledger is required.");
    }
    private static string Git(string root,params string[] args)
    {
        using var process=new Process {StartInfo=new ProcessStartInfo {FileName="git",WorkingDirectory=root,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true}};
        foreach(var arg in args)process.StartInfo.ArgumentList.Add(arg);
        Assert.IsTrue(process.Start());
        var output=process.StandardOutput.ReadToEndAsync();var errors=process.StandardError.ReadToEndAsync();
        if(!process.WaitForExit(30000)){process.Kill(entireProcessTree:true);throw new TimeoutException("Read-only Git inspection timed out.");}
        Assert.AreEqual(0,process.ExitCode,errors.GetAwaiter().GetResult());
        return output.GetAwaiter().GetResult().Trim();
    }
    private static void Pin(string root,string commit,string path,string sha)
    {
        Assert.AreEqual(sha,Git(root,"rev-parse",commit+":"+path),path);
        Assert.AreEqual(sha,Git(root,"rev-parse","HEAD:"+path),path);
        Assert.AreEqual("",Git(root,"diff","--exit-code","HEAD","--",path));
    }

    [TestMethod] public void SevenDocumentedTypesAndRetainedPins()
    {
        var root=Root();
        using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,Ledger)));
        var d=doc.RootElement;
        Type[] expected=[typeof(StreamingHistogram64),typeof(StreamingHistogramResult64),typeof(StreamingRankCertificate64),typeof(StreamingCountWindow64),typeof(StreamingMomentCombination64),typeof(FiniteMarkovChain64),typeof(FiniteMarkovPath64)];
        var entries=d.GetProperty("entries").EnumerateArray().ToArray();
        CollectionAssert.AreEqual(expected.Select(x=>x.FullName!).ToArray(),entries.Select(x=>Text(x,"type")).ToArray());
        var assembly=typeof(StreamingHistogram64).Assembly;
        Assert.AreEqual(51,assembly.GetExportedTypes().Length);
        Assert.AreEqual(51,d.GetProperty("compiledRosters").GetProperty("dw.tools.math.statistics").GetInt32());
        string commit=Text(d,"sourceResultCommit");
        for(int i=0;i<entries.Length;i++)
        {
            var e=entries[i];
            Assert.AreEqual(expected[i],assembly.GetType(Text(e,"type"),throwOnError:true));
            Assert.AreEqual("dw.tools.math.statistics",Text(e,"assembly"));
            Assert.AreEqual("Documented",Text(e,"exposure"));
            Assert.IsFalse(e.GetProperty("agentCallable").GetBoolean());
            Assert.IsFalse(e.GetProperty("brokerReady").GetBoolean());
            Pin(root,commit,Text(e,"source"),Text(e,"sourceGitBlob"));
        }
        foreach(var e in d.GetProperty("retainedAuthority").EnumerateArray())Pin(root,commit,Text(e,"path"),Text(e,"gitBlob"));
        Assert.AreEqual(0,d.GetProperty("addedAgentCallable").GetArrayLength());
        Assert.AreEqual(0,d.GetProperty("addedBrokerReady").GetArrayLength());
        Assert.IsFalse(d.GetProperty("completeApiAccounting").GetBoolean());
        Assert.IsFalse(d.GetProperty("publication").GetBoolean());
    }

    [TestMethod] public void CompiledOperationsHaveExplicitBoundedSignatures()
    {
        Assert.IsNotNull(typeof(StreamingHistogram64).GetConstructor([typeof(IEnumerable<double>),typeof(int)]));
        Assert.AreEqual(typeof(void),typeof(StreamingHistogram64).GetMethod("Add",[typeof(double)])!.ReturnType);
        Assert.AreEqual(typeof(StreamingHistogramResult64),typeof(StreamingHistogram64).GetMethod("GetResult",Type.EmptyTypes)!.ReturnType);
        Assert.AreEqual(typeof(StreamingRankCertificate64),typeof(StreamingHistogram64).GetMethod("QueryRank",[typeof(int),typeof(int)])!.ReturnType);
        Assert.IsNotNull(typeof(StreamingCountWindow64).GetConstructor([typeof(int),typeof(int)]));
        Assert.AreEqual(typeof(FiniteDescriptiveStatistics64),typeof(StreamingCountWindow64).GetMethod("GetResult",Type.EmptyTypes)!.ReturnType);
        Assert.AreEqual(typeof(StreamingMomentsResult64),typeof(StreamingMomentCombination64).GetMethod("Combine",[typeof(StreamingMomentsResult64),typeof(StreamingMomentsResult64),typeof(int)])!.ReturnType);
        Assert.IsNotNull(typeof(FiniteMarkovChain64).GetConstructor([typeof(int[,]),typeof(int)]));
        Assert.AreEqual(typeof(ImmutableArray<dw.quantities.ExactRational>),typeof(FiniteMarkovChain64).GetMethod("Propagate",[typeof(int),typeof(int)])!.ReturnType);
        Assert.AreEqual(typeof(FiniteMarkovPath64),typeof(FiniteMarkovChain64).GetMethod("Sample",[typeof(int),typeof(int),typeof(SplitMix64Position),typeof(int)])!.ReturnType);
        Assert.AreEqual(typeof(ImmutableArray<int>),typeof(FiniteMarkovPath64).GetProperty("States")!.PropertyType);
        Assert.AreEqual(typeof(ImmutableArray<int>),typeof(StreamingHistogramResult64).GetProperty("Counts")!.PropertyType);
    }
}
