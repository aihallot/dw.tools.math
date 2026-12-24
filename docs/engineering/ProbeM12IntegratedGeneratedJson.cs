#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;

if(args is not ["--check"])throw new ArgumentException("Expected --check.");
const string sdk="11.0.100";
var root=Path.GetFullPath("build/artifacts/m12-integrated-generated-json-"+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(root);
void Write(string name,string value)=>File.WriteAllText(Path.Combine(root,name),value);
void Need(bool condition,string reason){if(!condition)throw new InvalidDataException("RS552: "+reason);}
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
const string fixture="docs/engineering/fixtures/M12DirectGeneratedJsonBoundaries.cs";
const string corpus="docs/engineering/m12-ir-canonical-protocol-rs530.json";
string Hash(string path)=>Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path)));
const string qualifiedReport="build/artifacts/m12-direct-generated-json-62485f3cc8e6/json-report.json";
Need(Hash(qualifiedReport)=="09816139b8be4a4a787c91739da23c31f8dd618606988c5099499fe1ceed82c9","Qualified projection report identity.");
using var qualified=JsonDocument.Parse(File.ReadAllBytes(qualifiedReport));
Need(Hash("docs/engineering/fixtures/M12DirectGeneratedJsonCorpus.cs")==qualified.RootElement.GetProperty("fixtureSha256").GetString(),"Qualified source identity.");
var priorPath=Path.Combine(retained,"baseline-report.json");
Need(Hash(priorPath)==reportHash,"Retained IR report identity.");
using var prior=JsonDocument.Parse(File.ReadAllBytes(priorPath));
var binaryHashes=prior.RootElement.GetProperty("binaryHashes");
const string boundaryReport="build/artifacts/m12-direct-generated-json-boundaries-178c0a17490c/json-report.json";
const string boundaryHash="3c253649bcc1abbac35d3beb3ec06b579c602f7108617166182883a8dc02ec00";
Need(Hash(boundaryReport)==boundaryHash,"Independently verified boundary report identity.");
using var historical=JsonDocument.Parse(File.ReadAllBytes(boundaryReport));
Need(Hash(fixture)==historical.RootElement.GetProperty("fixtureSha256").GetString(),"Exact boundary fixture identity.");
var sourcePaths=new[]{"src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonWire.cs","tests/projects/dw.tools.math.ir.tests/M12DirectGeneratedJsonTests.cs"};
var sourceHashes=sourcePaths.ToDictionary(x=>x,Hash,StringComparer.Ordinal);
var identities=new Dictionary<string,string>(StringComparer.Ordinal);
Directory.CreateDirectory(Path.Combine(root,"qualified"));
foreach(var name in new[]{"dw.quantities","dw.tools.math.ir"})
{
    var baseline=Path.Combine(retained,"build/artifacts/bin",name,"Release/net11.0",name+".dll");
    Need(Hash(baseline)==binaryHashes.GetProperty(name).GetString(),"Historical producer identity "+name);
    var original=Path.Combine("build/artifacts/bin",name,"Release/net11.0",name+".dll");
    var expected=Hash(original);
    if(name=="dw.tools.math.ir")Need(expected!=binaryHashes.GetProperty(name).GetString(),"Integrated assembly differs from historical baseline.");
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
var output=Require("run","--project","probe.csproj","-c","Release","--no-build","--no-restore");
var marker=output.Split('\n').Select(x=>x.TrimEnd('\r')).Single(x=>x.StartsWith("MATH-RS549-OBSERVATION|",StringComparison.Ordinal));
using var parsed=JsonDocument.Parse(marker["MATH-RS549-OBSERVATION|".Length..]);
var observed=parsed.RootElement;
Need(observed.GetProperty("goldens").GetArrayLength()==15 &&
    observed.GetProperty("refusals").GetArrayLength()==14 &&
    observed.GetProperty("negativeControls").GetInt32()==3,"Observation roster.");
Need(observed.GetProperty("boundaries").GetArrayLength()==15,"Boundary observation roster.");
foreach(var key in new[]{"goldens","refusals"})
    Need(System.Text.Json.Nodes.JsonNode.DeepEquals(System.Text.Json.Nodes.JsonNode.Parse(observed.GetProperty(key).GetRawText()),System.Text.Json.Nodes.JsonNode.Parse(qualified.RootElement.GetProperty("observation").GetProperty(key).GetRawText())),"Historical observation equality "+key);
Need(System.Text.Json.Nodes.JsonNode.DeepEquals(System.Text.Json.Nodes.JsonNode.Parse(observed.GetRawText()),System.Text.Json.Nodes.JsonNode.Parse(historical.RootElement.GetProperty("observation").GetRawText())),"Integrated observation exactly matches qualified historical boundary report.");
foreach(var (name,digest) in identities)
    Need(Hash(Path.Combine("build/artifacts/bin",name,"Release/net11.0",name+".dll"))==digest,"Integrated producer drift "+name);
foreach(var (path,digest) in sourceHashes)Need(Hash(path)==digest,"Integrated source drift "+path);
var report=JsonSerializer.SerializeToUtf8Bytes(new{schemaVersion=1,sdk,tfm="net11.0",language="15.0",sourceReferenceSha256=reportHash,
    fixtureSha256=Hash(fixture),corpusSha256=Hash(corpus),binaryHashes=identities,historicalBinaryHashes=binaryHashes,sourceHashes,boundaryReferenceSha256=boundaryHash,observation=observed,
    lockedRestore=true,auditEnabled=true,productionChanged=true,measurements=false,publication=false,directProjection=true},new JsonSerializerOptions{WriteIndented=true});
Need(report.Length<=1048576,"Report bound.");
File.WriteAllBytes(Path.Combine(root,"json-report.json"),report);
Console.WriteLine("MATH-RS552-INTEGRATED-JSON|workspace="+Path.GetRelativePath(".",root).Replace('\\','/')+
    "|reportSha256="+Convert.ToHexStringLower(SHA256.HashData(report))+"|reportBytes="+report.Length+
    "|goldens=15|refusals=14|negativeControls=3|candidateUsesGeneratedMetadata=true|directProjection=true|boundaryCases=15|boundaryEquivalent="+observed.GetProperty("boundaryEquivalent").GetBoolean().ToString().ToLowerInvariant()+"|measurements=false|productionChanged=true|publication=false|PASS");
