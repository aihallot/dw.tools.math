using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using System.Collections.Immutable;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17RegressionResamplingApiDispositionTests
{
    private const string Ledger = "docs/discovery/qualification/m17-regression-resampling-api-disposition-rs981.json";
    private const BindingFlags Declared = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
    private static string Text(JsonElement node,string key) => node.GetProperty(key).GetString()!;
    private static string Root()
    {
        DirectoryInfo? d = new(AppContext.BaseDirectory);
        while(d is not null)
        {
            if(File.Exists(Path.Combine(d.FullName,"global.json")) && File.Exists(Path.Combine(d.FullName,Ledger))) return d.FullName;
            d=d.Parent;
        }
        throw new InvalidOperationException("The M17 C03 disposition ledger is required.");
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

    [TestMethod] public void FiveDocumentedTypesAndRetainedDiscoveryPins()
    {
        var root=Root();
        using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,Ledger)));
        var d=doc.RootElement;
        var entries=d.GetProperty("entries").EnumerateArray().ToArray();
        Type[] expected=[typeof(RegressionStatistics64),typeof(RegressionFitResult64),typeof(LogisticRegressionFitResult64),typeof(ResamplingStatistics64),typeof(ResamplingIndexBatch64)];
        CollectionAssert.AreEqual(expected.Select(t=>t.FullName!).ToArray(),entries.Select(e=>Text(e,"type")).ToArray());
        var assembly=typeof(RegressionStatistics64).Assembly;
        Assert.AreEqual(49,assembly.GetExportedTypes().Length);
        Assert.AreEqual(44,d.GetProperty("compiledRosters").GetProperty("dw.tools.math.statistics").GetInt32());
        string commit=Text(d,"sourceResultCommit");
        for(int i=0;i<entries.Length;i++)
        {
            var e=entries[i];
            Assert.AreEqual(expected[i],assembly.GetType(Text(e,"type"),throwOnError:true));
            Assert.AreEqual("dw.tools.math.statistics",Text(e,"assembly"));
            Assert.AreEqual("Documented",Text(e,"exposure"));
            Assert.IsFalse(e.GetProperty("agentCallable").GetBoolean());
            Assert.IsFalse(e.GetProperty("brokerReady").GetBoolean());
            Assert.AreEqual("src/projects/dw.tools.math.statistics/"+(i<3?"RegressionStatistics64":"ResamplingStatistics64")+".cs",Text(e,"source"));
            Pin(root,commit,Text(e,"source"),Text(e,"sourceGitBlob"));
        }
        var retained=d.GetProperty("retainedAuthority").EnumerateArray().ToArray();
        string[] paths=["docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json","docs/discovery/qualification/m8-selected-clr-bindings.json","docs/discovery/qualification/m17-distribution-api-disposition-rs948.json",".aura/workflow/reports/RS962/attempt-001.json",".aura/workflow/reports/RS963/attempt-001.json",".workflow/runs/RS963/preparation-proof.json","docs/discovery/qualification/m17-estimation-api-disposition-rs964.json",".aura/workflow/reports/RS979/attempt-001.json",".workflow/runs/RS979/preparation-proof.json",".aura/workflow/reports/RS980/attempt-001.json",".workflow/runs/RS980/preparation-proof.json"];
        CollectionAssert.AreEqual(paths,retained.Select(e=>Text(e,"path")).ToArray());
        foreach(var e in retained)Pin(root,commit,Text(e,"path"),Text(e,"gitBlob"));
        Assert.AreEqual(0,d.GetProperty("addedAgentCallable").GetArrayLength());
        Assert.AreEqual(0,d.GetProperty("addedBrokerReady").GetArrayLength());
        Assert.IsFalse(d.GetProperty("completeApiAccounting").GetBoolean());
        Assert.IsFalse(d.GetProperty("publication").GetBoolean());
        Console.WriteLine("MATH-RS981-API|documented=5|publicTypes=49|newAgentCallable=0|newBrokerReady=0|PASS");
    }

    private static string Signature(MethodInfo m)=>m.Name+":"+m.ReturnType.FullName+"("+string.Join(",",m.GetParameters().Select(x=>x.ParameterType.FullName))+")";
    private static string Expected(string name,Type result,params Type[] args)=>name+":"+result.FullName+"("+string.Join(",",args.Select(x=>x.FullName))+")";
    private static void StaticShape(Type t,string[] methods,params (string Name,object Value)[] constants)
    {
        Assert.IsTrue(t.IsAbstract && t.IsSealed);
        Assert.AreEqual(0,t.GetConstructors(Declared).Length);
        Assert.AreEqual(0,t.GetProperties(Declared).Length);
        var actual=t.GetMethods(Declared);
        Assert.IsTrue(actual.All(m=>m.IsStatic && m.GetParameters().All(p=>!p.IsOptional && !p.HasDefaultValue)));
        CollectionAssert.AreEquivalent(methods,actual.Select(Signature).ToArray());
        var fields=t.GetFields(Declared);
        CollectionAssert.AreEquivalent(constants.Select(c=>c.Name).ToArray(),fields.Select(f=>f.Name).ToArray());
        foreach(var c in constants)
        {
            var f=fields.Single(f=>f.Name==c.Name);
            Assert.IsTrue(f.IsLiteral && f.IsStatic);
            Assert.AreEqual(c.Value.GetType(),f.FieldType);
            Assert.AreEqual(c.Value,f.GetRawConstantValue());
        }
        Assert.AreEqual(0,t.GetEvents(Declared).Length);
        Assert.AreEqual(0,t.GetNestedTypes(BindingFlags.Public).Length);
    }

    [TestMethod] public void ExactRegressionServiceSignatures()
    {
        StaticShape(typeof(RegressionStatistics64),[
            Expected("FitMultiple",typeof(RegressionFitResult64),typeof(double[,]),typeof(double[]),typeof(bool),typeof(double)),
            Expected("FitPolynomial",typeof(RegressionFitResult64),typeof(double[]),typeof(double[]),typeof(int),typeof(double)),
            Expected("FitLogistic",typeof(LogisticRegressionFitResult64),typeof(double[,]),typeof(int[]),typeof(bool),typeof(double),typeof(double),typeof(int))]);
    }

    [TestMethod] public void ExactResamplingServiceSignaturesAndConstants()
    {
        StaticShape(typeof(ResamplingStatistics64),[
            Expected("BootstrapIndices",typeof(ResamplingIndexBatch64),typeof(int),typeof(int),typeof(int),typeof(SplitMix64Position),typeof(int)),
            Expected("PermutationIndices",typeof(ResamplingIndexBatch64),typeof(int),typeof(int),typeof(SplitMix64Position),typeof(int))],
            ("MaximumSize",64),("MaximumReturnedIndices",4096),("MaximumRawDraws",65536),
            ("BootstrapAlgorithmId","bootstrap-indices/v1"),("PermutationAlgorithmId","fisher-yates-indices/v1"));
    }

    private static void ResultShape(Type t,string[] methods,params (string Name,Type Type)[] expected)
    {
        Assert.IsTrue(t.IsSealed && !t.IsAbstract);
        Assert.AreEqual(0,t.GetConstructors(Declared).Length);
        var properties=t.GetProperties(Declared);
        CollectionAssert.AreEquivalent(expected.Select(x=>x.Name+":"+x.Type.FullName).ToArray(),properties.Select(p=>p.Name+":"+p.PropertyType.FullName).ToArray());
        foreach(var p in properties)
        {
            Assert.IsTrue(p.GetMethod is {IsPublic:true,IsStatic:false});
            Assert.IsNull(p.SetMethod);
            Assert.AreEqual(0,p.GetIndexParameters().Length);
        }
        var actual=t.GetMethods(Declared).Where(m=>!m.IsSpecialName).ToArray();
        Assert.IsTrue(actual.All(m=>!m.IsStatic && m.GetParameters().All(p=>!p.IsOptional && !p.HasDefaultValue)));
        CollectionAssert.AreEquivalent(methods,actual.Select(Signature).ToArray());
        Assert.AreEqual(0,t.GetFields(Declared).Length);
        Assert.AreEqual(0,t.GetEvents(Declared).Length);
        Assert.AreEqual(0,t.GetNestedTypes(BindingFlags.Public).Length);
    }

    [TestMethod] public void ExactImmutableRegressionResultShapes()
    {
        ResultShape(typeof(RegressionFitResult64),[],("ObservationCount",typeof(int)),("Coefficients",typeof(ImmutableArray<double>)),("ResidualSumOfSquares",typeof(double)),("RelativeRankThreshold",typeof(double)),("ObservedQrThreshold",typeof(double)));
        ResultShape(typeof(LogisticRegressionFitResult64),[],("ObservationCount",typeof(int)),("Coefficients",typeof(ImmutableArray<double>)),("LogLikelihood",typeof(double)),("ScoreInfinityNorm",typeof(double)),("RelativeRankThreshold",typeof(double)),("ScoreTolerance",typeof(double)),("Iterations",typeof(int)));
    }

    [TestMethod] public void ExactImmutableResamplingResultShape()
    {
        ResultShape(typeof(ResamplingIndexBatch64),[Expected("At",typeof(int),typeof(int),typeof(int))],("PopulationSize",typeof(int)),("SampleSize",typeof(int)),("ReplicateCount",typeof(int)),("Indices",typeof(ImmutableArray<int>)),("Start",typeof(SplitMix64Position)),("End",typeof(SplitMix64Position)),("RawDrawCount",typeof(int)),("Algorithm",typeof(string)));
    }
}
