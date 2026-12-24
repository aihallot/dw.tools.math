#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

if(args is not ["--check"])throw new ArgumentException("Expected --check.");
const string sdk="11.0.100";
var root=Path.GetFullPath("build/artifacts/m12-sdk-feature-red-"+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(root);
void Write(string name,string value)=>File.WriteAllText(Path.Combine(root,name),value);
void Need(bool condition,string reason){if(!condition)throw new InvalidDataException("RS536: "+reason);}
Write("global.json",File.ReadAllText("global.json"));
Write("Directory.Build.props",File.ReadAllText("Directory.Build.props"));
Write("Directory.Build.targets","<Project />\n");
Write("NuGet.config","<configuration><packageSources><clear /></packageSources></configuration>\n");
Write("probe.csproj","<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><OutputType>Exe</OutputType><IsPackable>false</IsPackable><NuGetAudit>true</NuGetAudit><NuGetAuditMode>all</NuGetAuditMode><RestorePackagesWithLockFile>true</RestorePackagesWithLockFile></PropertyGroup></Project>\n");
(int Exit,string Output) Run(params string[] arguments)
{
    var info=new ProcessStartInfo("dotnet"){WorkingDirectory=root,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};
    info.Environment["NUGET_PACKAGES"]=Path.Combine(root,"packages");
    info.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"]="1";
    foreach(var a in arguments)info.ArgumentList.Add(a);
    using var p=Process.Start(info)??throw new InvalidOperationException("dotnet unavailable.");
    var stdout=p.StandardOutput.ReadToEndAsync();var stderr=p.StandardError.ReadToEndAsync();
    if(!p.WaitForExit(120000)){p.Kill(entireProcessTree:true);throw new TimeoutException(string.Join(" ",arguments));}
    var output=stdout.GetAwaiter().GetResult()+"\n"+stderr.GetAwaiter().GetResult();
    Need(output.Length<=1048576,"Process output bound.");
    return (p.ExitCode,output);
}
string Require(params string[] arguments)
{
    var result=Run(arguments);
    Need(result.Exit==0,string.Join(" ",arguments)+"\n"+result.Output);
    return result.Output;
}
Need(Require("--version").Trim()==sdk,"Exact stable SDK.");
Write("Program.cs","Console.WriteLine(\"BOOTSTRAP\");\n");
_=Require("restore","probe.csproj","--configfile","NuGet.config","--use-lock-file","-p:NuGetAudit=true","-warnaserror");
_=Require("restore","probe.csproj","--configfile","NuGet.config","--locked-mode","-p:NuGetAudit=true","-warnaserror");
var lockPath=Path.Combine(root,"packages.lock.json");
Need(File.Exists(lockPath),"Lock file absent.");
var cases=new (string Id,bool Required,string Source)[]
{
    ("control",true,"if(Environment.Version.Major!=11)throw new Exception(); Console.WriteLine(\"FEATURE-PASS\");"),
    ("union-syntax-candidate",false,"Console.WriteLine(\"FEATURE-PASS\"); union Probe(int, string);"),
    ("closed-hierarchy-candidate",false,"Console.WriteLine(\"FEATURE-PASS\"); closed abstract record Probe; sealed record Leaf : Probe;"),
    ("decimal-complex",true,"using System.Numerics; decimal d=0.1m+0.2m; Complex z=new(3,4); if(d!=0.3m||z.Magnitude!=5)throw new Exception(); Console.WriteLine(\"FEATURE-PASS\");"),
    ("source-generated-json",true,"using System.Text.Json; using System.Text.Json.Serialization; var json=JsonSerializer.Serialize(new Probe(7),ProbeContext.Default.Probe); if(json!=\"{\\\"Value\\\":7}\")throw new Exception(json); Console.WriteLine(\"FEATURE-PASS\"); public sealed record Probe(int Value); [JsonSerializable(typeof(Probe))] public partial class ProbeContext : JsonSerializerContext {}"),
    ("ieee-representation",true,"if(BitConverter.DoubleToInt64Bits(-0.0)!=long.MinValue||double.BitIncrement(0)!=double.Epsilon||!double.IsFinite(double.MaxValue))throw new Exception(); Console.WriteLine(\"FEATURE-PASS\");"),
    ("random-api-inventory",true,"using System.Reflection; var names=typeof(Random).GetMethods(BindingFlags.Public|BindingFlags.Instance|BindingFlags.Static|BindingFlags.DeclaredOnly).Select(m=>m.ToString()).Order(StringComparer.Ordinal); foreach(var n in names)Console.WriteLine(\"RANDOM-API|\"+n); var a=new[]{1,2,3}; Random.Shared.Shuffle(a); if(!a.Order().SequenceEqual(new[]{1,2,3}))throw new Exception(); Console.WriteLine(\"FEATURE-PASS\");"),
    ("negative-control",false,"#error RS536_EXPECTED_NEGATIVE\nConsole.WriteLine(\"FEATURE-PASS\");")
};
var rows=new List<object>();
foreach(var item in cases)
{
    Write("Program.cs",item.Source+"\n");
    var build=Run("build","probe.csproj","-c","Release","--no-restore","--no-incremental","-warnaserror");
    var codes=Regex.Matches(build.Output,@"\berror (CS\d{4})\b").Select(m=>m.Groups[1].Value).Distinct().Order(StringComparer.Ordinal).ToArray();
    string status;string runtime="";
    if(build.Exit==0)
    {
        Need(item.Id!="negative-control","Negative control compiled.");
        runtime=Require("run","--project","probe.csproj","-c","Release","--no-build","--no-restore");
        Need(runtime.Split('\n').Count(x=>x.Trim()=="FEATURE-PASS")==1,"Runtime marker "+item.Id);
        status="compiled-and-ran";
    }
    else
    {
        Need(!item.Required && codes.Length>0 && !Regex.IsMatch(build.Output,@"\berror (?:MSB|NETSDK|NU)\d+"),"Unexpected compilation failure "+item.Id+"\n"+build.Output);
        if(item.Id=="negative-control")Need(codes.Contains("CS1029",StringComparer.Ordinal),"Negative diagnostic.");
        status=item.Id=="negative-control"?"negative-rejected":"candidate-syntax-rejected";
    }
    rows.Add(new{item.Id,item.Required,item.Source,status,codes,buildOutput=build.Output,runtimeOutput=runtime});
    Console.WriteLine("MATH-RS536-SDK-FEATURE|case="+item.Id+"|status="+status+"|diagnostics="+string.Join(",",codes)+"|PASS");
}
var report=JsonSerializer.SerializeToUtf8Bytes(new{schemaVersion=1,sdk,tfm="net11.0",language="15.0",lockedRestore=true,auditEnabled=true,
    packageSources="empty-no-external-dependencies",cases=rows,productionChanged=false,publication=false},new JsonSerializerOptions{WriteIndented=true});
Need(report.Length<=1048576,"Report bound.");
File.WriteAllBytes(Path.Combine(root,"feature-report.json"),report);
Console.WriteLine("MATH-RS536-SDK-FEATURE-BASELINE|workspace="+Path.GetRelativePath(".",root).Replace('\\','/')+
    "|reportSha256="+Convert.ToHexStringLower(SHA256.HashData(report))+"|reportBytes="+report.Length+
    "|cases=8|required=5|syntaxCandidates=2|negativeControls=1|preview=false|productionChanged=false|publication=false|PASS");
