#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Xml.Linq;

const string runner="docs/engineering/VerifyM14VersionedZoneEnvironment.cs";
const string fixture="docs/engineering/fixtures/M14VersionedZoneEnvironment.cs";
const string zoneProject="src/projects/dw.tools.math.temporal.zones/dw.tools.math.temporal.zones.csproj";
const string providerHash="65ac20e37ed7c2dcd058588ffa36d50ad26ea22a25eb46c416f7b7a6021867ac";
const string archiveHash="19a0721939061e86911c01efb044a148d5ad40558fe46fe5fd02bf5baf81d243";
string[] assemblies=["dw.quantities","dw.tools.math.temporal","dw.tools.math.temporal.zones"];
string[] policy=["global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"];
string repo=Path.GetFullPath(".");
static void Need(bool condition,string message)
{
    if(!condition)throw new InvalidDataException("MATH-RS854: "+message);
}
static string Hash(string path)=>Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path)));
static (int Exit,string Output) Run(string executable,string cwd,int seconds,string? cache,string? tz,params string[] arguments)
{
    var info=new ProcessStartInfo(executable){WorkingDirectory=cwd,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};
    info.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"]="1";
    info.Environment["DOTNET_CLI_UI_LANGUAGE"]="en-US";
    info.Environment["VSLANG"]="1033";
    if(cache is not null)info.Environment["NUGET_PACKAGES"]=cache;
    if(tz is not null)info.Environment["TZ"]=tz;
    foreach(var argument in arguments)info.ArgumentList.Add(argument);
    using var process=Process.Start(info)??throw new InvalidOperationException("Process unavailable: "+executable);
    var stdout=process.StandardOutput.ReadToEndAsync();
    var stderr=process.StandardError.ReadToEndAsync();
    if(!process.WaitForExit(checked(seconds*1000)))
    {
        process.Kill(entireProcessTree:true);
        throw new TimeoutException(executable+" "+string.Join(" ",arguments));
    }
    var output=stdout.GetAwaiter().GetResult()+"\n"+stderr.GetAwaiter().GetResult();
    Need(output.Length<=2097152,"bounded process output");
    return (process.ExitCode,output);
}
static string Require(string executable,string cwd,int seconds,string? cache,string? tz,params string[] arguments)
{
    var result=Run(executable,cwd,seconds,cache,tz,arguments);
    Need(result.Exit==0,executable+" "+string.Join(" ",arguments)+" exit="+result.Exit+"\n"+result.Output);
    return result.Output;
}
static string[] Lines(string output)=>output.Split('\n').Select(x=>x.Trim()).Where(x=>x.Length>0).ToArray();
string[] Inputs(string root)=>assemblies.SelectMany(name=>Directory.EnumerateFiles(Path.Combine(root,"src","projects",name),"*",SearchOption.AllDirectories)
    .Select(path=>Path.GetRelativePath(root,path))).Concat(policy).Append(runner).Append(fixture).Order(StringComparer.Ordinal).ToArray();
void CopyInputs(string target,string[] inputs,Dictionary<string,string> hashes)
{
    foreach(var path in inputs)
    {
        var destination=Path.Combine(target,path);
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        File.Copy(Path.Combine(repo,path),destination);
        Need(Hash(destination)==hashes[path],"copied source identity "+path);
    }
    File.WriteAllText(Path.Combine(target,"Directory.Build.targets"),"<Project />\n");
}

void Child()
{
    Need(OperatingSystem.IsWindows()||OperatingSystem.IsLinux(),"actual Windows or Linux required");
    var root=Path.Combine(repo,"build","artifacts","environment-consumer");
    Directory.CreateDirectory(root);
    var cache=Path.Combine(root,"packages");
    string Dotnet(params string[] args)=>Require("dotnet",repo,240,cache,null,args);
    var sdk=Dotnet("--version").Trim();
    Need(Version.TryParse(sdk,out var version)&&version.Major==11&&version.Minor==0&&version.Build>=100&&version.Build<200,"stable SDK feature band");
    var inputs=Inputs(repo);
    var hashes=inputs.ToDictionary(x=>x,x=>Hash(Path.Combine(repo,x)),StringComparer.Ordinal);
    var lockPaths=assemblies.Select(name=>Path.Combine("src","projects",name,"packages.lock.json")).ToArray();
    var lockBytes=lockPaths.ToDictionary(x=>x,x=>File.ReadAllBytes(Path.Combine(repo,x)),StringComparer.Ordinal);
    Need(Hash(Path.Combine(repo,lockPaths[2]))=="78b00651f21caf16f8dc4c4e9b1495661d6391331d0db163ef11047274071a88","exact zone lock");
    string[] restore=["restore",zoneProject,"--configfile","NuGet.config","--locked-mode","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-p:NuGetAuditLevel=low","-warnaserror"];
    _=Dotnet(restore);
    // Cold restore can normalize lock formatting. Only the isolated copy may be
    // normalized, and only after checking the exact unchanged dependency graph.
    foreach(var pair in lockBytes)
    {
        var path=Path.Combine(repo,pair.Key);
        var actual=File.ReadAllBytes(path);
        if(!actual.AsSpan().SequenceEqual(pair.Value))
        {
            Need(JsonNode.DeepEquals(JsonNode.Parse(actual),JsonNode.Parse(pair.Value)),"lock graph changed "+pair.Key);
            File.WriteAllBytes(path,pair.Value);
        }
    }
    _=Dotnet(restore);
    Need(hashes.All(p=>Hash(Path.Combine(repo,p.Key))==p.Value),"source/lock changed during locked replay");
    _=Dotnet("build",zoneProject,"-c","Release","--no-restore","--no-incremental","-warnaserror");
    var provider=Path.Combine(cache,"nodatime","3.3.7","lib","net8.0","NodaTime.dll");
    var archive=Path.Combine(cache,"nodatime","3.3.7","nodatime.3.3.7.nupkg");
    Need(File.Exists(provider)&&Hash(provider)==providerHash,"exact provider DLL");
    Need(File.Exists(archive)&&new FileInfo(archive).Length==810390&&Hash(archive)==archiveHash,"exact restored provider archive");

    var refs=Path.Combine(root,"references");
    Directory.CreateDirectory(refs);
    var binaryHashes=new Dictionary<string,string>(StringComparer.Ordinal);
    foreach(var name in assemblies)
    {
        var original=Path.Combine(repo,"build","artifacts","bin",name,"Release","net11.0",name+".dll");
        var target=Path.Combine(refs,name+".dll");
        File.Copy(original,target);
        binaryHashes.Add(name,Hash(original));
        Need(Hash(target)==binaryHashes[name],"consumer assembly copy "+name);
    }
    File.Copy(provider,Path.Combine(refs,"NodaTime.dll"));
    binaryHashes.Add("NodaTime",providerHash);
    File.Copy(Path.Combine(repo,"global.json"),Path.Combine(root,"global.json"));
    File.Copy(Path.Combine(repo,"Directory.Build.props"),Path.Combine(root,"Directory.Build.props"));
    File.WriteAllText(Path.Combine(root,"Directory.Build.targets"),"<Project />\n");
    File.WriteAllText(Path.Combine(root,"Directory.Packages.props"),"<Project />\n");
    File.WriteAllText(Path.Combine(root,"NuGet.config"),"<configuration><packageSources><clear /></packageSources></configuration>\n");
    var project=new XElement("Project",new XAttribute("Sdk","Microsoft.NET.Sdk"),
        new XElement("PropertyGroup",new XElement("OutputType","Exe"),new XElement("IsPackable","false"),
            new XElement("EnableDefaultCompileItems","false"),new XElement("NuGetAudit","true"),new XElement("NuGetAuditMode","all"),
            new XElement("RestorePackagesWithLockFile","true"),new XElement("ManagePackageVersionsCentrally","false")),
        new XElement("ItemGroup",new XElement("Compile",new XAttribute("Include","Program.cs")),
            binaryHashes.Keys.Select(name=>new XElement("Reference",new XAttribute("Include",name),
                new XElement("HintPath",Path.Combine(refs,name+".dll")),new XElement("Private","true")))));
    File.WriteAllText(Path.Combine(root,"probe.csproj"),project.ToString()+"\n");
    var program=Path.Combine(root,"Program.cs");
    File.Copy(Path.Combine(repo,fixture),program);
    string Consumer(string? tz,params string[] args)=>Require("dotnet",root,240,cache,tz,args);
    _=Consumer(null,"restore","probe.csproj","--configfile","NuGet.config","--use-lock-file","-p:NuGetAudit=true","-warnaserror");
    _=Consumer(null,"restore","probe.csproj","--configfile","NuGet.config","--locked-mode","-p:NuGetAudit=true","-warnaserror");
    var consumerLock=Path.Combine(root,"packages.lock.json");
    string consumerHash=Hash(consumerLock);
    _=Consumer(null,"build","probe.csproj","-c","Release","--no-restore","--no-incremental","-warnaserror");
    var bin=Path.Combine(root,"build","artifacts","bin","probe","Release","net11.0");
    foreach(var pair in binaryHashes)Need(Hash(Path.Combine(bin,pair.Key+".dll"))==pair.Value,"actual consumer DLL "+pair.Key);
    (string Culture,string? Zone)[] modes=OperatingSystem.IsLinux()?[("en-US","Etc/UTC"),("tr-TR","Pacific/Auckland")]:[("en-US",null)];
    foreach(var mode in modes)
    {
        var output=Consumer(mode.Zone,Path.Combine(bin,"probe.dll"),mode.Culture);
        foreach(var line in Lines(output))Console.WriteLine(line);
    }
    // E04: actual compiler refusal at a consumer line, not merely reflection.
    File.WriteAllText(program,"using Dw.Tools.Math.Temporal;\nusing Dw.Tools.Math.Temporal.Zones;\nusing System;\nVersionedZoneSource source=null!; TemporalInstant point=null!; GC.KeepAlive(source.AtInstant(new FixedUtcOffset(0),point));\n");
    var negative=Run("dotnet",root,240,cache,null,"build","probe.csproj","-c","Release","--no-restore","--no-incremental","-warnaserror");
    var codes=Regex.Matches(negative.Output,@"\berror\s+([A-Z]+\d+)\b").Select(m=>m.Groups[1].Value).Distinct().ToArray();
    const string diagnostic=@"(?m)^.*Program\.cs\(4,\d+\):\s*error\s+CS1503\s*:";
    var errorLines=Lines(negative.Output).Where(line=>Regex.IsMatch(line,@"(?:^|\s|:)error\s*(?:[A-Z]+\d+\s*:|:)")).ToArray();
    Need(negative.Exit!=0&&codes.SequenceEqual(new[]{"CS1503"})&&errorLines.Length>0&&errorLines.All(line=>Regex.IsMatch(line,diagnostic)),
        "E04 compiler refusal differs\n"+negative.Output);
    Console.WriteLine("MATH-RS854-COMPILER|id=E04|diagnostic=CS1503|line=4|PASS");
    Need(Hash(consumerLock)==consumerHash&&hashes.All(p=>Hash(Path.Combine(repo,p.Key))==p.Value),"source and locks unchanged");
    foreach(var name in assemblies)
        Need(Hash(Path.Combine(repo,"build","artifacts","bin",name,"Release","net11.0",name+".dll"))==binaryHashes[name]&&
            Hash(Path.Combine(refs,name+".dll"))==binaryHashes[name],"reference unchanged "+name);
    Need(Hash(provider)==providerHash&&Hash(archive)==archiveHash&&Hash(Path.Combine(refs,"NodaTime.dll"))==providerHash,"provider unchanged");
    Console.WriteLine("MATH-RS854-CHILD|sdk="+sdk+"|archive="+archiveHash+"|dll="+providerHash+"|lockedAudit=true|sourceUnchanged=true|PASS");
}

if(args is ["--child"]){Child();return;}
if(args is not ["--check"]||!OperatingSystem.IsWindows())throw new ArgumentException("Expected --check on established Windows/WSL operator.");
var inputs=Inputs(repo);
var hashes=inputs.ToDictionary(x=>x,x=>Hash(Path.Combine(repo,x)),StringComparer.Ordinal);
var outer=Path.Combine(repo,"build","artifacts","m14-rs854-zone-environment-"+Guid.NewGuid().ToString("N"));
var windows=Path.Combine(outer,"windows");
var linux=Path.Combine(outer,"linux");
CopyInputs(windows,inputs,hashes);
CopyInputs(linux,inputs,hashes);
var windowsOutput=Require("dotnet",windows,900,Path.Combine(windows,"build","file-app-cache"),null,"run","--file",runner,"--","--child");
var linuxRoot=Require("wsl.exe",repo,60,null,null,"--exec","wslpath","-a","-u",linux).Trim();
Need(linuxRoot.StartsWith("/",StringComparison.Ordinal)&&!linuxRoot.Contains('\r')&&!linuxRoot.Contains('\n'),"WSL path mapping");
Need(Require("wsl.exe",repo,60,null,null,"--exec","uname","-s").Trim()=="Linux","actual Linux kernel");
var distro=Require("wsl.exe",repo,60,null,null,"--exec","cat","/etc/os-release");
Need(Lines(distro).Any(x=>x.StartsWith("PRETTY_NAME=",StringComparison.Ordinal)),"Linux distribution evidence");
var linuxOutput=Require("wsl.exe",repo,900,null,null,"--exec","bash","-lc",
    "cd \"$1\" && shift && export NUGET_PACKAGES=\"$PWD/build/file-app-cache\" && dotnet \"$@\"",
    "bash",linuxRoot,"run","--file",runner,"--","--child");
string[] Select(string output,string prefix)=>Lines(output).Where(x=>x.StartsWith(prefix,StringComparison.Ordinal)).ToArray();
var winEnv=Select(windowsOutput,"MATH-RS854-ENV|");
var linEnv=Select(linuxOutput,"MATH-RS854-ENV|");
Need(winEnv.Length==1&&winEnv[0].StartsWith("MATH-RS854-ENV|platform=Windows|culture=en-US|",StringComparison.Ordinal),"Windows runtime evidence");
Need(linEnv.Length==2&&linEnv[0].StartsWith("MATH-RS854-ENV|platform=Linux|culture=en-US|",StringComparison.Ordinal)&&
    linEnv[0].Contains("|offset=0|",StringComparison.Ordinal)&&
    linEnv[1].StartsWith("MATH-RS854-ENV|platform=Linux|culture=tr-TR|",StringComparison.Ordinal)&&
    linEnv[1].Contains("|offset=46800|",StringComparison.Ordinal),"actual distinct Linux host timezone and culture");
Need(linEnv[0].Contains("|zone=Etc/UTC|",StringComparison.Ordinal)&&linEnv[1].Contains("|zone=Pacific/Auckland|",StringComparison.Ordinal),"actual distinct local zone IDs");
var win=Select(windowsOutput,"MATH-RS854-SEMANTIC|");
var lin=Select(linuxOutput,"MATH-RS854-SEMANTIC|");
Need(win.Length==4&&win.Select(x=>x.Split('|')[1]).SequenceEqual(new[]{"id=E01","id=E02","id=E03","id=E04"})&&
    lin.SequenceEqual(win.Concat(win),StringComparer.Ordinal),"cross-platform/culture/zone semantic parity");
string[] compiler=["MATH-RS854-COMPILER|id=E04|diagnostic=CS1503|line=4|PASS"];
Need(Select(windowsOutput,"MATH-RS854-COMPILER|").SequenceEqual(compiler)&&
    Select(linuxOutput,"MATH-RS854-COMPILER|").SequenceEqual(compiler),"cross-platform actual compiler refusal");
Need(Select(windowsOutput,"MATH-RS854-CHILD|").Length==1&&Select(linuxOutput,"MATH-RS854-CHILD|").Length==1,"locked child evidence");
Need(hashes.All(p=>Hash(Path.Combine(repo,p.Key))==p.Value&&Hash(Path.Combine(windows,p.Key))==p.Value&&
    Hash(Path.Combine(linux,p.Key))==p.Value),"original and copied input bytes preserved");
File.WriteAllText(Path.Combine(outer,"windows-report.txt"),windowsOutput);
File.WriteAllText(Path.Combine(outer,"linux-report.txt"),linuxOutput);
foreach(var line in winEnv.Concat(linEnv).Concat(win).Concat(compiler))Console.WriteLine(line);
foreach(var line in Select(windowsOutput,"MATH-RS854-CHILD|").Concat(Select(linuxOutput,"MATH-RS854-CHILD|")))Console.WriteLine(line);
Console.WriteLine("MATH-RS854-ENVIRONMENT-PARITY|references=4|runtimeContexts=3|platforms=2|lockedAudit=true|exactProvider=true|semanticParity=true|originalUnchanged=true|artifact="+Path.GetRelativePath(repo,outer).Replace('\\','/')+"|PASS");
