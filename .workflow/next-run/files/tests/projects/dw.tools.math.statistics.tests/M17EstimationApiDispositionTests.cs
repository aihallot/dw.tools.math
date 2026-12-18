using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using System.Runtime.CompilerServices;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17EstimationApiDispositionTests
{
    private const string Ledger = "docs/discovery/qualification/m17-estimation-api-disposition-rs964.json";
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
        throw new InvalidOperationException("The M17 C02 disposition ledger is required.");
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

    [TestMethod] public void TenDocumentedTypesAndRetainedDiscoveryPins()
    {
        var root=Root();
        using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,Ledger)));
        var d=doc.RootElement;
        var entries=d.GetProperty("entries").EnumerateArray().ToArray();
        Type[] expected=[typeof(RobustStatistics64),typeof(RobustDescriptiveResult64),typeof(LikelihoodStatistics64),typeof(LikelihoodResult64),typeof(ConfidenceIntervalStatistics64),typeof(NormalMeanConfidenceInterval64),typeof(ComparisonStatistics64),typeof(NormalMeanComparisonResult64),typeof(PearsonStatistics64),typeof(PearsonTestResult64)];
        CollectionAssert.AreEqual(expected.Select(t=>t.FullName!).ToArray(),entries.Select(e=>Text(e,"type")).ToArray());
        var assembly=typeof(RobustStatistics64).Assembly;
        // The C02 ledger remains the historical 39-type snapshot. C03 has added exactly five types at GREEN.
        Assert.AreEqual(44,assembly.GetExportedTypes().Length);
        CollectionAssert.Contains(assembly.GetExportedTypes(),typeof(RegressionStatistics64));
        CollectionAssert.Contains(assembly.GetExportedTypes(),typeof(RegressionFitResult64));
        CollectionAssert.Contains(assembly.GetExportedTypes(),typeof(LogisticRegressionFitResult64));
        CollectionAssert.Contains(assembly.GetExportedTypes(),typeof(ResamplingStatistics64));
        CollectionAssert.Contains(assembly.GetExportedTypes(),typeof(ResamplingIndexBatch64));
        Assert.AreEqual(39,d.GetProperty("compiledRosters").GetProperty("dw.tools.math.statistics").GetInt32());
        string commit=Text(d,"sourceResultCommit");
        for(int i=0;i<entries.Length;i++)
        {
            var e=entries[i];
            Assert.AreEqual(expected[i],assembly.GetType(Text(e,"type"),throwOnError:true));
            Assert.AreEqual("dw.tools.math.statistics",Text(e,"assembly"));
            Assert.AreEqual("Documented",Text(e,"exposure"));
            Assert.IsFalse(e.GetProperty("agentCallable").GetBoolean());
            Assert.IsFalse(e.GetProperty("brokerReady").GetBoolean());
            Assert.AreEqual("src/projects/dw.tools.math.statistics/"+expected[i/2*2].Name+".cs",Text(e,"source"));
            Pin(root,commit,Text(e,"source"),Text(e,"sourceGitBlob"));
        }
        var retained=d.GetProperty("retainedAuthority").EnumerateArray().ToArray();
        Assert.AreEqual(7,retained.Length);
        Assert.AreEqual(7,retained.Select(e=>Text(e,"path")).Distinct(StringComparer.Ordinal).Count());
        foreach(var e in retained)Pin(root,commit,Text(e,"path"),Text(e,"gitBlob"));
        Assert.AreEqual(0,d.GetProperty("addedAgentCallable").GetArrayLength());
        Assert.AreEqual(0,d.GetProperty("addedBrokerReady").GetArrayLength());
        Assert.IsFalse(d.GetProperty("completeApiAccounting").GetBoolean());
        Assert.IsFalse(d.GetProperty("publication").GetBoolean());
        Console.WriteLine("MATH-RS964-API|documented=10|historicalPublicTypes=39|currentPublicTypes=44|newAgentCallable=0|newBrokerReady=0|PASS");
    }

    private static string Signature(MethodInfo m)=>m.Name+":"+m.ReturnType.FullName+"("+string.Join(",",m.GetParameters().Select(x=>x.ParameterType.FullName))+")";
    private static void StaticShape(Type t,string[] methods,string? constant)
    {
        Assert.IsTrue(t.IsAbstract && t.IsSealed);
        Assert.AreEqual(0,t.GetConstructors(Declared).Length);
        Assert.AreEqual(0,t.GetProperties(Declared).Length);
        var actual=t.GetMethods(Declared);
        Assert.IsTrue(actual.All(m=>m.IsStatic && m.GetParameters().All(p=>!p.IsOptional && !p.HasDefaultValue)));
        CollectionAssert.AreEquivalent(methods,actual.Select(Signature).ToArray());
        var fields=t.GetFields(Declared);
        Assert.AreEqual(constant is null?0:1,fields.Length);
        if(constant is not null)
        {
            Assert.AreEqual(constant,fields[0].Name);
            Assert.AreEqual(typeof(int),fields[0].FieldType);
            Assert.IsTrue(fields[0].IsLiteral && fields[0].IsStatic);
            Assert.AreEqual(4096,fields[0].GetRawConstantValue());
        }
        Assert.AreEqual(0,t.GetEvents(Declared).Length);
        Assert.AreEqual(0,t.GetNestedTypes(BindingFlags.Public).Length);
    }
    private static string Expected(string name,Type result,params Type[] args)=>name+":"+result.FullName+"("+string.Join(",",args.Select(x=>x.FullName))+")";

    [TestMethod] public void ExactStaticEstimationOperationSignatures()
    {
        StaticShape(typeof(RobustStatistics64),[Expected("Analyze",typeof(RobustDescriptiveResult64),typeof(IEnumerable<double?>),typeof(MissingObservationPolicy64))],"MaximumRows");
        StaticShape(typeof(LikelihoodStatistics64),[Expected("EvaluateBernoulli",typeof(LikelihoodResult64),typeof(BernoulliDistribution64),typeof(IEnumerable<int>)),Expected("EvaluateNormal",typeof(LikelihoodResult64),typeof(NormalDistribution64),typeof(IEnumerable<double>))],"MaximumObservations");
        StaticShape(typeof(ConfidenceIntervalStatistics64),[Expected("NormalMeanKnownVariance",typeof(NormalMeanConfidenceInterval64),typeof(double),typeof(double),typeof(int),typeof(double),typeof(int),typeof(int))],"MaximumObservations");
        StaticShape(typeof(ComparisonStatistics64),[Expected("NormalMeansKnownVariance",typeof(NormalMeanComparisonResult64),typeof(double),typeof(double),typeof(double),typeof(double),typeof(int),typeof(int),typeof(int))],null);
        StaticShape(typeof(PearsonStatistics64),[Expected("GoodnessOfFit",typeof(PearsonTestResult64),typeof(ReadOnlySpan<int>),typeof(ReadOnlySpan<double>),typeof(int)),Expected("Independence",typeof(PearsonTestResult64),typeof(int[][]),typeof(int))],null);
    }

    private static void RecordShape(Type t,params (string Name,Type Type)[] expected)
    {
        Assert.IsTrue(t.IsSealed && !t.IsAbstract);
        var constructors=t.GetConstructors(Declared);
        Assert.AreEqual(1,constructors.Length);
        CollectionAssert.AreEqual(expected.Select(x=>x.Name+":"+x.Type.FullName).ToArray(),constructors[0].GetParameters().Select(x=>x.Name+":"+x.ParameterType.FullName).ToArray());
        var properties=t.GetProperties(Declared);
        CollectionAssert.AreEquivalent(expected.Select(x=>x.Name+":"+x.Type.FullName).ToArray(),properties.Select(p=>p.Name+":"+p.PropertyType.FullName).ToArray());
        foreach(var p in properties)
        {
            Assert.IsTrue(p.GetMethod is {IsPublic:true,IsStatic:false});
            Assert.IsTrue(p.SetMethod is {IsPublic:true,IsStatic:false});
            CollectionAssert.Contains(p.SetMethod!.ReturnParameter.GetRequiredCustomModifiers(),typeof(IsExternalInit));
        }
        var methods=t.GetMethods(Declared).Where(m=>!m.Name.StartsWith("get_",StringComparison.Ordinal) && !m.Name.StartsWith("set_",StringComparison.Ordinal)).ToArray();
        CollectionAssert.AreEquivalent(new[]{"ToString","GetHashCode","Equals","Equals","<Clone>$","Deconstruct","op_Equality","op_Inequality"},methods.Select(m=>m.Name).ToArray());
        var deconstruct=methods.Single(m=>m.Name=="Deconstruct");
        Assert.AreEqual(typeof(void),deconstruct.ReturnType);
        CollectionAssert.AreEqual(expected.Select(x=>x.Type.MakeByRefType()).ToArray(),deconstruct.GetParameters().Select(p=>p.ParameterType).ToArray());
        Assert.IsTrue(deconstruct.GetParameters().All(p=>p.IsOut));
        Assert.AreEqual(0,t.GetFields(Declared).Length);
        Assert.AreEqual(0,t.GetEvents(Declared).Length);
        Assert.AreEqual(0,t.GetNestedTypes(BindingFlags.Public).Length);
    }

    [TestMethod] public void PositionalResultRecordShapes()
    {
        RecordShape(typeof(RobustDescriptiveResult64),("ProvidedCount",typeof(int)),("IncludedCount",typeof(int)),("MissingCount",typeof(int)),("Median",typeof(double)),("MedianAbsoluteDeviation",typeof(double)));
        RecordShape(typeof(LikelihoodResult64),("ObservationCount",typeof(int)),("LogLikelihood",typeof(double)),("Likelihood",typeof(double)),("HasZeroMass",typeof(bool)),("Underflowed",typeof(bool)));
        RecordShape(typeof(NormalMeanConfidenceInterval64),("SampleMean",typeof(double)),("PopulationStandardDeviation",typeof(double)),("SampleCount",typeof(int)),("ConfidenceLevel",typeof(double)),("Lower",typeof(double)),("Upper",typeof(double)));
        RecordShape(typeof(NormalMeanComparisonResult64),("ZStatistic",typeof(double)),("TwoSidedPValue",typeof(double)));
        RecordShape(typeof(PearsonTestResult64),("Statistic",typeof(double)),("DegreesOfFreedom",typeof(int)),("AsymptoticPValue",typeof(double)));
    }
}
