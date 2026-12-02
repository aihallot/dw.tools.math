#:property PublishAot=false
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
if(args is not ["--check"])throw new ArgumentException("Expected --check.");
const string fixture="docs/engineering/fixtures/M12AotCodecsRandomConsumer.cs";
var root=Path.GetFullPath("build/artifacts/m12-aot-codecs-random-red-"+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(root);
string Hash(string path)=>Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path)));
void Need(bool condition,string message){if(!condition)throw new InvalidDataException("RS564: "+message);}
var inputs=new Dictionary<string,string>(StringComparer.Ordinal);
void Copy(string path)
{
    var dest=Path.Combine(root,path);
    Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
    File.Copy(path,dest);
    inputs.Add(path,Hash(path));
    Need(Hash(dest)==inputs[path],"Input copy "+path);
}
foreach(var path in new[]{"global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"})Copy(path);
foreach(var dir in new[]{"src/projects/dw.quantities","src/projects/dw.tools.math.ir","src/projects/dw.tools.math.codecs","src/projects/dw.tools.math.statistics"})
    foreach(var path in Directory.GetFiles(dir,"*",SearchOption.TopDirectoryOnly).Order(StringComparer.Ordinal))
        if(path.EndsWith(".cs",StringComparison.Ordinal)||path.EndsWith(".csproj",StringComparison.Ordinal)||Path.GetFileName(path)=="packages.lock.json")Copy(path.Replace('\\','/'));
var observations=new List<object>();
int sequence=0;
(int Exit,string Output) Run(string executable,params string[] arguments)
{
    var info=new ProcessStartInfo(executable){WorkingDirectory=root,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};
    info.Environment["NUGET_PACKAGES"]=Path.Combine(root,"packages");
    foreach(var argument in arguments)info.ArgumentList.Add(argument);
    using var process=Process.Start(info)??throw new InvalidOperationException("Cannot start "+executable);
    var stdout=process.StandardOutput.ReadToEndAsync();var stderr=process.StandardError.ReadToEndAsync();
    if(!process.WaitForExit(240000)){process.Kill(entireProcessTree:true);throw new TimeoutException(executable);}
    var output=stdout.GetAwaiter().GetResult()+"\n"+stderr.GetAwaiter().GetResult();
    Need(output.Length<=2097152,"Diagnostic bound.");
    var log="command-"+(++sequence).ToString("000",System.Globalization.CultureInfo.InvariantCulture)+".txt";
    File.WriteAllText(Path.Combine(root,log),output);
    observations.Add(new{executable,arguments,exit=process.ExitCode,log,sha256=Hash(Path.Combine(root,log))});
    return(process.ExitCode,output);
}
var sdk=Run("dotnet","--version");
Need(sdk.Exit==0&&sdk.Output.Trim()=="11.0.100","Exact SDK.");
var host=Run("dotnet","--info");Need(host.Exit==0,"Host observation.");
string rid=RuntimeInformation.RuntimeIdentifier;
Need(!string.IsNullOrWhiteSpace(rid)&&rid.All(c=>char.IsAsciiLetterOrDigit(c)||c is '-' or '.'),"RID.");
var results=new List<object>();
var locks=new Dictionary<string,Dictionary<string,string>>(StringComparer.Ordinal);
foreach(var mode in new[]{"managed","trimmed","aot"})
{
    var dir=Path.Combine(root,"consumers",mode);Directory.CreateDirectory(dir);
    var project="consumers/"+mode+"/"+mode+".csproj";
    var properties=mode=="managed"?"<SelfContained>false</SelfContained>":mode=="trimmed"?
        "<SelfContained>true</SelfContained><PublishTrimmed>true</PublishTrimmed>":
        "<SelfContained>true</SelfContained><PublishAot>true</PublishAot>";
    File.WriteAllText(Path.Combine(root,project),"<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><OutputType>Exe</OutputType><IsPackable>false</IsPackable><RestorePackagesWithLockFile>true</RestorePackagesWithLockFile><NuGetAudit>true</NuGetAudit><NuGetAuditMode>all</NuGetAuditMode>"+properties+"</PropertyGroup><ItemGroup><ProjectReference Include=\"../../src/projects/dw.tools.math.codecs/dw.tools.math.codecs.csproj\" /><ProjectReference Include=\"../../src/projects/dw.tools.math.statistics/dw.tools.math.statistics.csproj\" /></ItemGroup></Project>");
    File.Copy(fixture,Path.Combine(dir,"Program.cs"));
    string[] common=["-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror"];
    string[] ridArgs=mode=="managed"?[]:["-r",rid];
    var restore=Run("dotnet",new[]{"restore",project,"--configfile","NuGet.config","--use-lock-file"}.Concat(ridArgs).Concat(common).ToArray());
    if(restore.Exit!=0)
    {
        Need(mode!="managed","Managed restore failed.");
        results.Add(new{mode,stage="restore",outcome="not-qualified",exit=restore.Exit});continue;
    }
    var locked=Run("dotnet",new[]{"restore",project,"--configfile","NuGet.config","--locked-mode"}.Concat(ridArgs).Concat(common).ToArray());
    if(locked.Exit!=0)
    {
        Need(mode!="managed","Managed locked restore failed.");
        results.Add(new{mode,stage="locked-restore",outcome="not-qualified",exit=locked.Exit});continue;
    }
    locks.Add(mode,Directory.GetFiles(Path.Combine(root,"src"),"packages.lock.json",SearchOption.AllDirectories)
        .Append(Path.Combine(dir,"packages.lock.json")).ToDictionary(x=>Path.GetRelativePath(root,x).Replace('\\','/'),Hash,StringComparer.Ordinal));
    foreach(var (path,digest) in locks[mode])
    {
        var retained=Path.Combine(root,"retained-locks",mode,path);
        Directory.CreateDirectory(Path.GetDirectoryName(retained)!);
        File.Copy(Path.Combine(root,path),retained);
        Need(Hash(retained)==digest,"Retained lock identity "+path);
    }
    var output=Path.Combine(root,"published",mode);
    var publish=Run("dotnet",new[]{"publish",project,"-c","Release","--no-restore","-o",output}.Concat(ridArgs).Concat(common).ToArray());
    if(publish.Exit!=0)
    {
        Need(mode!="managed","Managed publish failed.");
        results.Add(new{mode,stage="publish",outcome="not-qualified",exit=publish.Exit});continue;
    }
    string entry=Path.Combine(output,mode+(mode=="managed"?".dll":OperatingSystem.IsWindows()?".exe":""));
    Need(File.Exists(entry),"Published entry missing "+mode);
    var execution=mode=="managed"?Run("dotnet",entry):Run(entry);
    bool passed=execution.Exit==0&&execution.Output.Contains("MATH-RS564-CONSUMER|codecGoldens=8|codecRefusals=5|rawWords=15|checkpoints=3|boundedResidues=5|rejectionBudget=true|signedRange=true|PASS",StringComparison.Ordinal)&&
        execution.Output.Contains("MATH-RS564-RUNTIME|dynamicCode="+(mode=="aot"?"false":"true"),StringComparison.Ordinal);
    Need(mode!="managed"||passed,"Managed oracle failed.");
    results.Add(new{mode,stage="execution",outcome=passed?"qualified-observation":"not-qualified",exit=execution.Exit,entrySha256=Hash(entry),
        outputHashes=Directory.GetFiles(output,"*",SearchOption.AllDirectories).Order(StringComparer.Ordinal).ToDictionary(x=>Path.GetRelativePath(output,x).Replace('\\','/'),Hash,StringComparer.Ordinal)});
}
foreach(var (path,digest) in inputs)Need(Hash(path)==digest,"Source drift "+path);
var report=JsonSerializer.SerializeToUtf8Bytes(new{schemaVersion=1,sdk="11.0.100",rid,os=RuntimeInformation.OSDescription,
    architecture=RuntimeInformation.ProcessArchitecture.ToString(),inputs,fixtureSha256=Hash(fixture),commands=observations,results,lockHashesAfterLockedRestore=locks,publication=false,productionChanged=false},new JsonSerializerOptions{WriteIndented=true});
var reportPath=Path.Combine(root,"observation.json");File.WriteAllBytes(reportPath,report);
Console.WriteLine("MATH-RS564-AOT-CODECS-RANDOM-OBSERVATION|workspace="+Path.GetRelativePath(".",root).Replace('\\','/')+"|reportSha256="+Hash(reportPath)+"|reportBytes="+report.Length+"|rid="+rid+"|modes=3|managedOracle=true|productionChanged=false|publication=false|PASS");
