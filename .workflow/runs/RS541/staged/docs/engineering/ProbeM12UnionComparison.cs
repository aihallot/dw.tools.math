#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;

if(args is not ["--check"])throw new ArgumentException("Expected --check.");
const string sdk="11.0.100";
var root=Path.GetFullPath("build/artifacts/m12-union-comparison-"+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(root);
void Write(string name,string value)=>File.WriteAllText(Path.Combine(root,name),value);
void Need(bool condition,string reason){if(!condition)throw new InvalidDataException("RS541: "+reason);}
Write("global.json",File.ReadAllText("global.json"));
Write("Directory.Build.props",File.ReadAllText("Directory.Build.props"));
Write("Directory.Build.targets","<Project />\n");
Write("NuGet.config","<configuration><packageSources><clear /></packageSources></configuration>\n");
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
const string retained="build/artifacts/m12-ir-canonical-red-6fdf158f6990";
const string reportHash="e6dee6e4ad5b7b995df16a0903f576dbbbc95137199436c57bb8003f936b6d6e";
const string fixture="docs/engineering/fixtures/M12UnionComparisonCorpus.cs";
const string corpus="docs/engineering/m12-ir-canonical-protocol-rs530.json";
string Hash(string path)=>Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path)));
var priorPath=Path.Combine(retained,"baseline-report.json");
Need(Hash(priorPath)==reportHash,"Retained IR report identity.");
using var prior=JsonDocument.Parse(File.ReadAllBytes(priorPath));
var binaryHashes=prior.RootElement.GetProperty("binaryHashes");
var identities=new Dictionary<string,string>(StringComparer.Ordinal);
Directory.CreateDirectory(Path.Combine(root,"qualified"));
foreach(var name in new[]{"dw.quantities","dw.tools.math.ir"})
{
    var original=Path.Combine(retained,"build/artifacts/bin",name,"Release/net11.0",name+".dll");
    var expected=binaryHashes.GetProperty(name).GetString()!;
    Need(Hash(original)==expected,"Qualified producer "+name);
    var copy=Path.Combine(root,"qualified",name+".dll");
    File.Copy(original,copy);
    Need(Hash(copy)==expected,"Qualified copy "+name);
    identities.Add(name,expected);
}
Write("probe.csproj","<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><OutputType>Exe</OutputType><IsPackable>false</IsPackable><NuGetAudit>true</NuGetAudit><NuGetAuditMode>all</NuGetAuditMode><RestorePackagesWithLockFile>true</RestorePackagesWithLockFile></PropertyGroup><ItemGroup><Reference Include=\"dw.quantities\"><HintPath>qualified/dw.quantities.dll</HintPath><Private>true</Private></Reference><Reference Include=\"dw.tools.math.ir\"><HintPath>qualified/dw.tools.math.ir.dll</HintPath><Private>true</Private></Reference></ItemGroup></Project>\n");
File.Copy(fixture,Path.Combine(root,"Program.cs"));
File.Copy(corpus,Path.Combine(root,"corpus.json"));
_=Require("restore","probe.csproj","--configfile","NuGet.config","--use-lock-file","-p:NuGetAudit=true","-warnaserror");
_=Require("restore","probe.csproj","--configfile","NuGet.config","--locked-mode","-p:NuGetAudit=true","-warnaserror");
_=Require("build","probe.csproj","-c","Release","--no-restore","-warnaserror");
foreach(var (name,digest) in identities)
    Need(Hash(Path.Combine(root,"build/artifacts/bin/probe/Release/net11.0",name+".dll"))==digest,"Consumer identity "+name);
var launches=new List<JsonElement>();
for(int launch=0;launch<3;launch++)
{
    var output=Require("run","--project","probe.csproj","-c","Release","--no-build","--no-restore","--",launch.ToString(System.Globalization.CultureInfo.InvariantCulture));
    var marker=output.Split('\n').Select(x=>x.TrimEnd('\r')).Single(x=>x.StartsWith("MATH-RS541-OBSERVATION|",StringComparison.Ordinal));
    using var parsed=JsonDocument.Parse(marker["MATH-RS541-OBSERVATION|".Length..]);
    Need(parsed.RootElement.GetProperty("launch").GetInt32()==launch &&
        parsed.RootElement.GetProperty("scalarCases").GetInt32()==10 &&
        parsed.RootElement.GetProperty("refusals").GetInt32()==4 &&
        parsed.RootElement.GetProperty("samples").GetArrayLength()==42,"Observation roster.");
    launches.Add(parsed.RootElement.Clone());
}
var report=JsonSerializer.SerializeToUtf8Bytes(new{schemaVersion=1,sdk,tfm="net11.0",language="15.0",sourceReferenceSha256=reportHash,
    fixtureSha256=Hash(fixture),corpusSha256=Hash(corpus),binaryHashes=identities,launches,
    lockedRestore=true,auditEnabled=true,productionChanged=false,publication=false},new JsonSerializerOptions{WriteIndented=true});
Need(report.Length<=1048576,"Report bound.");
File.WriteAllBytes(Path.Combine(root,"comparison-report.json"),report);
Console.WriteLine("MATH-RS541-UNION-COMPARISON|workspace="+Path.GetRelativePath(".",root).Replace('\\','/')+
    "|reportSha256="+Convert.ToHexStringLower(SHA256.HashData(report))+"|reportBytes="+report.Length+
    "|launches=3|scalarCasesPerLaunch=10|refusalsPerLaunch=4|samples=126|productionChanged=false|publication=false|PASS");
