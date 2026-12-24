using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using System.Numerics;
using Dw.Tools.Math.Scientific;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M17SignalApiDispositionTests
{
    private const string Ledger = "docs/discovery/qualification/m17-signal-api-disposition-rs1013.json";
    private static string Text(JsonElement node,string key) => node.GetProperty(key).GetString()!;
    private static string Root()
    {
        DirectoryInfo? d = new(AppContext.BaseDirectory);
        while(d is not null)
        {
            if(File.Exists(Path.Combine(d.FullName,"global.json")) && File.Exists(Path.Combine(d.FullName,Ledger))) return d.FullName;
            d=d.Parent;
        }
        throw new InvalidOperationException("The M17 signal disposition ledger is required.");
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

    [TestMethod] public void TwelveDocumentedTypesAndRetainedPins()
    {
        var root=Root();
        using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,Ledger)));
        var d=doc.RootElement;
        Type[] expected=[typeof(FiniteRadix2Fft64),typeof(FiniteFftStatus64),typeof(FiniteFftOutcome64),typeof(FiniteFir64),typeof(FiniteFirStatus64),typeof(FiniteFirOutcome64),typeof(FiniteRawSpectrum64),typeof(FiniteSpectrumStatus64),typeof(FiniteSpectrumOutcome64),typeof(FiniteRawAutocorrelation64),typeof(FiniteAutocorrelationStatus64),typeof(FiniteAutocorrelationOutcome64)];
        var entries=d.GetProperty("entries").EnumerateArray().ToArray();
        CollectionAssert.AreEqual(expected.Select(x=>x.FullName!).ToArray(),entries.Select(x=>Text(x,"type")).ToArray());
        var assembly=typeof(FiniteRadix2Fft64).Assembly;
        string commit=Text(d,"sourceResultCommit");
        for(int i=0;i<entries.Length;i++)
        {
            var e=entries[i];
            Assert.AreEqual(expected[i],assembly.GetType(Text(e,"type"),throwOnError:true));
            Assert.AreEqual("dw.tools.math.scientific",Text(e,"assembly"));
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
        Assert.AreEqual(typeof(FiniteFftOutcome64),typeof(FiniteRadix2Fft64).GetMethod("Transform",[typeof(Complex[]),typeof(bool),typeof(int),typeof(CancellationToken)])!.ReturnType);
        Assert.AreEqual(typeof(FiniteFirOutcome64),typeof(FiniteFir64).GetMethod("Filter",[typeof(double[]),typeof(double[]),typeof(int),typeof(CancellationToken)])!.ReturnType);
        Assert.AreEqual(typeof(FiniteSpectrumOutcome64),typeof(FiniteRawSpectrum64).GetMethod("Compute",[typeof(Complex[]),typeof(int),typeof(CancellationToken)])!.ReturnType);
        Assert.AreEqual(typeof(FiniteAutocorrelationOutcome64),typeof(FiniteRawAutocorrelation64).GetMethod("Compute",[typeof(double[]),typeof(int),typeof(CancellationToken)])!.ReturnType);
    }
}
