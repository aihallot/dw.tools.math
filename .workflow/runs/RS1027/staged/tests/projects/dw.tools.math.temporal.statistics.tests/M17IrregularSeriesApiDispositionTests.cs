using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using Dw.Tools.Math.Temporal;
using Dw.Tools.Math.Temporal.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Statistics.Tests;

[TestClass]
public sealed class M17IrregularSeriesApiDispositionTests
{
    private const string Ledger = "docs/discovery/qualification/m17-irregular-series-api-disposition-rs1027.json";
    private static string Text(JsonElement node,string key) => node.GetProperty(key).GetString()!;
    private static string Root()
    {
        DirectoryInfo? d = new(AppContext.BaseDirectory);
        while(d is not null)
        {
            if(File.Exists(Path.Combine(d.FullName,"global.json")) && File.Exists(Path.Combine(d.FullName,Ledger))) return d.FullName;
            d=d.Parent;
        }
        throw new InvalidOperationException("The M17 irregular series disposition ledger is required.");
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

    [TestMethod] public void SixDocumentedTypesAndRetainedPins()
    {
        var root=Root();
        using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,Ledger)));
        var d=doc.RootElement;
        Type[] expected=[typeof(PointResampling64),typeof(ResampledSeriesPoint64),typeof(SeriesPointProvenance),typeof(AlignedSeriesDistance64),typeof(SeasonalDecomposition64),typeof(SeasonalSeriesPoint64)];
        var entries=d.GetProperty("entries").EnumerateArray().ToArray();
        CollectionAssert.AreEqual(expected.Select(x=>x.FullName!).ToArray(),entries.Select(x=>Text(x,"type")).ToArray());
        var assembly=typeof(PointResampling64).Assembly;
        string commit=Text(d,"sourceResultCommit");
        for(int i=0;i<entries.Length;i++)
        {
            var e=entries[i];
            Assert.AreEqual(expected[i],assembly.GetType(Text(e,"type"),throwOnError:true));
            Assert.AreEqual("dw.tools.math.temporal.statistics",Text(e,"assembly"));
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
        static void Check(Type type,string name,Type result,Type[] parameters)
        {
            var method=type.GetMethod(name,parameters);
            Assert.IsNotNull(method);
            Assert.IsTrue(method.IsStatic);
            Assert.AreEqual(result,method.ReturnType);
        }
        var samples=typeof(IReadOnlyList<WindowedSeriesSample64>);
        var targets=typeof(IReadOnlyList<TemporalInstant>);
        var points=typeof(IReadOnlyList<ResampledSeriesPoint64>);
        Check(typeof(PointResampling64),"Exact",points,[samples,targets,typeof(int),typeof(int)]);
        Check(typeof(PointResampling64),"Linear",points,[samples,targets,typeof(int),typeof(int),typeof(SignedElapsedDuration)]);
        Check(typeof(AlignedSeriesDistance64),"L1",typeof(double),[points,points,typeof(int),typeof(string),typeof(string)]);
        Check(typeof(AlignedSeriesDistance64),"L2",typeof(double),[points,points,typeof(int),typeof(string),typeof(string)]);
        Check(typeof(SeasonalDecomposition64),"Additive",typeof(IReadOnlyList<SeasonalSeriesPoint64>),[points,typeof(SignedElapsedDuration),typeof(int),typeof(int)]);
        CollectionAssert.AreEqual(new[]{"Missing","Observed","Interpolated"},Enum.GetNames<SeriesPointProvenance>());
        Assert.AreEqual(10,typeof(PointResampling64).Assembly.GetExportedTypes().Length);
    }

    [TestMethod] public void ResultPropertiesAreImmutableAndExplicit()
    {
        static void Check(Type type, (string Name,Type Type)[] expected)
        {
            var properties=type.GetProperties(BindingFlags.Public|BindingFlags.Instance|BindingFlags.DeclaredOnly);
            CollectionAssert.AreEquivalent(expected.Select(x=>x.Name).ToArray(),properties.Select(x=>x.Name).ToArray());
            foreach(var item in expected)
            {
                var property=type.GetProperty(item.Name)!;
                Assert.AreEqual(item.Type,property.PropertyType);
                Assert.IsFalse(property.CanWrite);
            }
            Assert.AreEqual(0,type.GetConstructors().Length);
        }
        Check(typeof(ResampledSeriesPoint64),[("Instant",typeof(TemporalInstant)),("Value",typeof(double?)),("Provenance",typeof(SeriesPointProvenance)),("SourceStart",typeof(TemporalInstant)),("SourceEnd",typeof(TemporalInstant))]);
        Check(typeof(SeasonalSeriesPoint64),[("Instant",typeof(TemporalInstant)),("Trend",typeof(double?)),("Seasonal",typeof(double)),("Residual",typeof(double?))]);
    }
}
