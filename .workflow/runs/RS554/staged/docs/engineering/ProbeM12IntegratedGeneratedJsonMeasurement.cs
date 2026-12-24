#:property PublishAot=false
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;

if(args is not ["--check"])throw new ArgumentException("Expected --check.");
const string baselineRoot="build/artifacts/m12-ir-canonical-red-6fdf158f6990";
const string integratedRoot="build/artifacts/m12-integrated-generated-json-9c2734522601";
const string baselineHash="e6dee6e4ad5b7b995df16a0903f576dbbbc95137199436c57bb8003f936b6d6e";
const string integratedHash="a2a29e8dbb06c025d0cf0d86480354127b0416903c9ca0f004535ccfa0dea0f0";
const string corpus="docs/engineering/m12-ir-canonical-protocol-rs530.json";
static string Hash(string path)=>Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path)));
static void Need(bool condition,string message){if(!condition)throw new InvalidDataException("RS554: "+message);}
static JsonNode Read(string path)=>JsonNode.Parse(File.ReadAllBytes(path))!;
static string S(JsonNode node,string name)=>node[name]!.GetValue<string>();
var info=new ProcessStartInfo("dotnet","--version"){UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};
using(var sdkProcess=Process.Start(info)??throw new InvalidOperationException("dotnet unavailable."))
{
    var version=sdkProcess.StandardOutput.ReadToEndAsync();
    var error=sdkProcess.StandardError.ReadToEndAsync();
    if(!sdkProcess.WaitForExit(30000)){sdkProcess.Kill(true);throw new TimeoutException("SDK version.");}
    Need(sdkProcess.ExitCode==0 && version.GetAwaiter().GetResult().Trim()=="11.0.100","Exact SDK.");
    _=error.GetAwaiter().GetResult();
}
Need(Hash(Path.Combine(baselineRoot,"baseline-report.json"))==baselineHash,"Historical report identity.");
Need(Hash(Path.Combine(integratedRoot,"json-report.json"))==integratedHash,"Integrated report identity.");
var baselineReport=Read(Path.Combine(baselineRoot,"baseline-report.json"));
var integratedReport=Read(Path.Combine(integratedRoot,"json-report.json"));
Need(Hash(corpus)==S(integratedReport,"corpusSha256"),"Historical corpus identity.");
var goldens=integratedReport["observation"]!["goldens"]!.AsArray();
Need(goldens.Count==15,"Historical corpus roster.");
var literals=goldens.Select(x=>S(x!,"json")).ToArray();
const string scalar="{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"exact\",\"numerator\":\"1\",\"denominator\":\"1\"}}";
var root=Path.GetFullPath("build/artifacts/m12-integrated-generated-json-measurement-"+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(root);
var identities=new Dictionary<string,Dictionary<string,string>>(StringComparer.Ordinal);
foreach(var (role,report) in new[]{("baseline",baselineReport),("integrated",integratedReport)})
{
    Directory.CreateDirectory(Path.Combine(root,role));
    var hashes=new Dictionary<string,string>(StringComparer.Ordinal);
    foreach(var name in new[]{"dw.quantities","dw.tools.math.ir"})
    {
        string original=role=="baseline"?Path.Combine(baselineRoot,"build/artifacts/bin",name,"Release/net11.0",name+".dll"):
            Path.Combine(integratedRoot,"qualified",name+".dll");
        string expected=S(report["binaryHashes"]!,name);
        Need(Hash(original)==expected,"Producer identity "+role+"/"+name);
        string copy=Path.Combine(root,role,name+".dll");
        File.Copy(original,copy);
        Need(Hash(copy)==expected,"Consumer copy "+role+"/"+name);
        hashes.Add(name,expected);
    }
    identities.Add(role,hashes);
}
Need(identities["baseline"]["dw.tools.math.ir"]!=identities["integrated"]["dw.tools.math.ir"],"Distinct IR implementations.");
using var baseline=new LoadedCodec(Path.Combine(root,"baseline"));
using var integrated=new LoadedCodec(Path.Combine(root,"integrated"));
var samples=new List<object>();
const int batches=9,rounds=128;
long sink=0;
foreach(var (name,inputs) in new[]{("scalar",new[]{scalar}),("historical-corpus",literals)})
{
    var control=baseline.Prepare(inputs);
    var trial=integrated.Prepare(inputs);
    for(int warm=0;warm<256;warm++){sink+=control(1);sink+=trial(1);}
    for(int batch=0;batch<batches;batch++)
    {
        (long Ticks,long Bytes) Measure(Func<int,long> encode)
        {
            long before=GC.GetAllocatedBytesForCurrentThread(),start=Stopwatch.GetTimestamp();
            sink+=encode(rounds);
            long elapsed=Stopwatch.GetTimestamp()-start,bytes=GC.GetAllocatedBytesForCurrentThread()-before;
            Need(elapsed>0 && bytes>=0,"Measurement bounds.");
            return(elapsed,bytes);
        }
        bool baselineFirst=batch%2==0;
        var a=baselineFirst?Measure(control):Measure(trial);
        var b=baselineFirst?Measure(trial):Measure(control);
        var left=baselineFirst?a:b;var right=baselineFirst?b:a;
        samples.Add(new{workload=name,batch,baselineFirst,operations=rounds*inputs.Length,baselineTicks=left.Ticks,candidateTicks=right.Ticks,baselineBytes=left.Bytes,candidateBytes=right.Bytes});
    }
}
Need(samples.Count==18 && sink>0,"Measurement roster.");
foreach(var (role,hashes) in identities)
    foreach(var (name,digest) in hashes)Need(Hash(Path.Combine(root,role,name+".dll"))==digest,"Binary drift.");
var receipt=JsonSerializer.SerializeToUtf8Bytes(new{schemaVersion=1,sdk="11.0.100",tfm="net11.0",baselineHash,integratedHash,corpusSha256=Hash(corpus),binaryHashes=identities,
    goldens=15,frequency=Stopwatch.Frequency,samples,sink,productionChanged=false,publication=false,diagnosticOnly=true},new JsonSerializerOptions{WriteIndented=true});
File.WriteAllBytes(Path.Combine(root,"measurement-report.json"),receipt);
Console.WriteLine("MATH-RS554-INTEGRATED-JSON-MEASUREMENT|workspace="+Path.GetRelativePath(".",root).Replace('\\','/')+
    "|reportSha256="+Convert.ToHexStringLower(SHA256.HashData(receipt))+"|reportBytes="+receipt.Length+
    "|goldens=15|pairs=18|typedDelegates=true|productionChanged=false|publication=false|PASS");

sealed class CodecContext(string directory):AssemblyLoadContext(isCollectible:true)
{
    protected override Assembly? Load(AssemblyName name)
    {
        if(name.Name is not ("dw.quantities" or "dw.tools.math.ir"))return null;
        return LoadFromAssemblyPath(Path.Combine(directory,name.Name+".dll"));
    }
}
sealed class LoadedCodec:IDisposable
{
    private readonly CodecContext context;
    private readonly Assembly assembly;
    public LoadedCodec(string directory)
    {
        context=new CodecContext(directory);
        assembly=context.LoadFromAssemblyPath(Path.Combine(directory,"dw.tools.math.ir.dll"));
    }
    public Func<int,long> Prepare(string[] inputs)
    {
        Type node=assembly.GetType("Dw.Tools.Math.Ir.IrNode",true)!;
        Type codec=assembly.GetType("Dw.Tools.Math.Ir.IrCanonicalJsonCodec",true)!;
        return (Func<int,long>)typeof(LoadedCodec).GetMethod(nameof(PrepareTyped),BindingFlags.Static|BindingFlags.NonPublic)!
            .MakeGenericMethod(node).Invoke(null,[codec,inputs])!;
    }
    private static Func<int,long> PrepareTyped<T>(Type codec,string[] inputs)
    {
        var decode=codec.GetMethod("Decode",[typeof(string)])!.CreateDelegate<Func<string,T>>();
        var encode=codec.GetMethod("Encode",[typeof(T)])!.CreateDelegate<Func<T,string>>();
        var models=inputs.Select(decode).ToArray();
        for(int i=0;i<models.Length;i++)
            if(!string.Equals(encode(models[i]),inputs[i],StringComparison.Ordinal))throw new InvalidDataException("Canonical input mismatch.");
        return rounds=>
        {
            long sum=0;
            for(int r=0;r<rounds;r++)foreach(var model in models)sum+=encode(model).Length;
            return sum;
        };
    }
    public void Dispose()=>context.Unload();
}
