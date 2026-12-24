#:property PublishAot=false
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
if(args is not ["--check"])throw new ArgumentException("Expected --check.");
var root=Path.GetFullPath("build/artifacts/m12-aot-analyzers-"+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(root);
string Hash(string path)=>Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path)));
void Need(bool condition,string message){if(!condition)throw new InvalidDataException("RS567: "+message);}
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
string[] names=["dw.quantities","dw.tools.math.ir","dw.tools.math.codecs","dw.tools.math.statistics"];
string[] flags=["-p:EnableTrimAnalyzer=true","-p:EnableAotAnalyzer=true","-p:EnableSingleFileAnalyzer=true","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror"];
foreach(var name in names)
{
    var project="src/projects/"+name+"/"+name+".csproj";
    var restore=Run("dotnet",new[]{"restore",project,"--configfile","NuGet.config","--use-lock-file"}.Concat(flags).ToArray());
    if(restore.Exit!=0){results.Add(new{name,stage="restore",exit=restore.Exit});continue;}
    var locked=Run("dotnet",new[]{"restore",project,"--configfile","NuGet.config","--locked-mode"}.Concat(flags).ToArray());
    if(locked.Exit!=0){results.Add(new{name,stage="locked-restore",exit=locked.Exit});continue;}
    var lockHashes=Directory.GetFiles(Path.Combine(root,"src"),"packages.lock.json",SearchOption.AllDirectories)
        .ToDictionary(x=>Path.GetRelativePath(root,x).Replace('\\','/'),Hash,StringComparer.Ordinal);
    foreach(var (path,digest) in lockHashes)
    {
        var retained=Path.Combine(root,"retained-locks",name,path);
        Directory.CreateDirectory(Path.GetDirectoryName(retained)!);
        File.Copy(Path.Combine(root,path),retained);
        Need(Hash(retained)==digest,"Retained lock identity "+path);
    }
    var build=Run("dotnet",new[]{"build",project,"-c","Release","--no-restore","--no-incremental"}.Concat(flags).ToArray());
    var codes=System.Text.RegularExpressions.Regex.Matches(build.Output,@"\b(?:IL|NU|MSB|NETSDK|CS)\d{4,5}\b").Select(x=>x.Value).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
    results.Add(new{name,stage="build",exit=build.Exit,diagnostics=codes,lockHashes});
    Console.WriteLine("MATH-RS567-ANALYZER|assembly="+name+"|exit="+build.Exit+"|codes="+(codes.Length==0?"none":string.Join(",",codes))+"|OBSERVED");
}
foreach(var (path,digest) in inputs)Need(Hash(path)==digest,"Source drift "+path);
var report=JsonSerializer.SerializeToUtf8Bytes(new{schemaVersion=1,sdk="11.0.100",rid,inputs,commands=observations,results,publication=false,productionChanged=false},new JsonSerializerOptions{WriteIndented=true});
var reportPath=Path.Combine(root,"observation.json");File.WriteAllBytes(reportPath,report);
Console.WriteLine("MATH-RS567-AOT-ANALYZER-OBSERVATION|workspace="+Path.GetRelativePath(".",root).Replace('\\','/')+"|reportSha256="+Hash(reportPath)+"|reportBytes="+report.Length+"|rid="+rid+"|projects=4|productionChanged=false|publication=false|PASS");
