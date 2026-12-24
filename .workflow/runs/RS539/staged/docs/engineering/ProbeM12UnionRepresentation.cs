#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;

if(args is not ["--check"])throw new ArgumentException("Expected --check.");
const string sdk="11.0.100";
var root=Path.GetFullPath("build/artifacts/m12-union-green-"+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(root);
void Write(string name,string value)=>File.WriteAllText(Path.Combine(root,name),value);
void Need(bool condition,string reason){if(!condition)throw new InvalidDataException("RS539: "+reason);}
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
var fixture="docs/engineering/fixtures/M12UnionRepresentationCorpus.cs";
var corpus="docs/engineering/m12-ir-canonical-protocol-rs530.json";
File.Copy(fixture,Path.Combine(root,"Program.cs"),true);
File.Copy(corpus,Path.Combine(root,"corpus.json"),true);
var build=Run("build","probe.csproj","-c","Release","--no-restore","--no-incremental","-warnaserror");
string runtime="";
string disposition;
if(build.Exit==0)
{
    runtime=Require("run","--project","probe.csproj","-c","Release","--no-build","--no-restore");
    Need(runtime.Split('\n').Count(x=>x.Trim()=="MATH-RS539-UNION-CORPUS|scalarCases=10|negativeControls=3|PASS")==1,"Union runtime corpus.");
    disposition="feasible-subset";
}
else
{
    var diagnostics=System.Text.RegularExpressions.Regex.Matches(build.Output,@"\berror (CS\d{4})\b").Select(x=>x.Groups[1].Value).Distinct().ToArray();
    Need(diagnostics.Length>0 && !System.Text.RegularExpressions.Regex.IsMatch(build.Output,@"\berror (?:MSB|NETSDK|NU)\d+"),"Unexpected build failure.");
    disposition="candidate-compile-rejected";
}
string Hash(string path)=>Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path)));
var report=JsonSerializer.SerializeToUtf8Bytes(new{schemaVersion=1,sdk,tfm="net11.0",language="15.0",fixtureSha256=Hash(fixture),
    corpusSha256=Hash(corpus),disposition,buildExit=build.Exit,buildOutput=build.Output,runtimeOutput=runtime,
    productionChanged=false,measurements=false,publication=false},new JsonSerializerOptions{WriteIndented=true});
Need(report.Length<=1048576,"Report bound.");
File.WriteAllBytes(Path.Combine(root,"union-report.json"),report);
Console.WriteLine("MATH-RS539-UNION-EXPERIMENT|workspace="+Path.GetRelativePath(".",root).Replace('\\','/')+
    "|reportSha256="+Convert.ToHexStringLower(SHA256.HashData(report))+"|disposition="+disposition+"|measurements=false|productionChanged=false|publication=false|PASS");
