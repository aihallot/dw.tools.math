#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;

if(args is not ["--check"])throw new ArgumentException("Expected --check.");
const string baseline="94601e0c93c790501d1ef2f871a533828060fa05";
const string adapterName="dw.tools.math.temporal.statistics";
const string consumerName="m14-rs907-bridge-consumer";
var repo=Path.GetFullPath(".");
var scratch=Path.Combine(repo,"build","artifacts","m14-rs907-bridge-topology-"+Guid.NewGuid().ToString("N"));
static void Need(bool condition,string message)
{
    if(!condition)throw new InvalidDataException("MATH-RS907: "+message);
}
static string Hash(string path)
{
    using var stream=File.OpenRead(path);
    return Convert.ToHexStringLower(SHA256.HashData(stream));
}
string Run(string cwd,string executable,params string[] arguments)
{
    var info=new ProcessStartInfo(executable){WorkingDirectory=cwd,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};
    info.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"]="1";
    info.Environment["DOTNET_CLI_UI_LANGUAGE"]="en-US";
    foreach(var argument in arguments)info.ArgumentList.Add(argument);
    using var process=Process.Start(info)??throw new InvalidOperationException(executable+" unavailable.");
    var stdout=process.StandardOutput.ReadToEndAsync();
    var stderr=process.StandardError.ReadToEndAsync();
    if(!process.WaitForExit(240000)){process.Kill(entireProcessTree:true);throw new TimeoutException(executable+" "+string.Join(" ",arguments));}
    var output=stdout.GetAwaiter().GetResult();
    var errors=stderr.GetAwaiter().GetResult();
    Need(process.ExitCode==0,executable+" "+string.Join(" ",arguments)+"\n"+output+"\n"+errors);
    return output;
}
void Emit(string kind,object row)=>Console.WriteLine("MATH-RS907-"+kind+"|"+JsonSerializer.Serialize(row));
Need(Run(repo,"git","rev-parse","--show-prefix").Trim().Length==0,"repository root required");
var sdk=Run(repo,"dotnet","--version").Trim();
Need(Version.TryParse(sdk,out var v)&&v.Major==11&&v.Minor==0&&v.Build>=100&&v.Build<200,"11.0.1xx latestPatch SDK required");
string[] productScope=["src","tests","tools","samples","docs/discovery/qualification","Directory.Build.props","Directory.Build.targets","Directory.Packages.props","NuGet.config","global.json","dw.tools.math.slnx"];
_=Run(repo,"git",["diff","--exit-code",baseline,"--",..productScope]);
string[] names=["dw.quantities","dw.tools.math.temporal","dw.tools.math.statistics"];
string[] sourceDirs=names.Select(n=>"src/projects/"+n).ToArray();
string[] policyFiles=["global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"];
var paths=Run(repo,"git",["ls-files","-z","--",..sourceDirs,..policyFiles])
    .Split('\0',StringSplitOptions.RemoveEmptyEntries).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
Need(paths.Length>0&&policyFiles.All(p=>paths.Contains(p,StringComparer.Ordinal)),"missing tracked input");
Need(names.All(n=>paths.Contains("src/projects/"+n+"/"+n+".csproj",StringComparer.Ordinal)&&paths.Contains("src/projects/"+n+"/packages.lock.json",StringComparer.Ordinal)),"missing project or lock");
Need(!Directory.Exists(Path.Combine(repo,"src","projects",adapterName)),"proposed product project already exists");
Need(!Directory.Exists(Path.Combine(repo,"tests","projects",adapterName+".tests")),"proposed test project already exists");
var originalHashes=paths.ToDictionary(p=>p,p=>Hash(Path.Combine(repo,p)),StringComparer.Ordinal);
Directory.CreateDirectory(scratch);
foreach(var path in paths)
{
    var destination=Path.Combine(scratch,path);
    Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
    File.Copy(Path.Combine(repo,path),destination);
    Need(Hash(destination)==originalHashes[path],"copied source mismatch "+path);
}
string Write(string relative,string text)
{
    var path=Path.Combine(scratch,relative);
    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
    File.WriteAllText(path,text,new System.Text.UTF8Encoding(false));
    return path;
}
string adapterDir="src/projects/"+adapterName;
string consumerDir="tests/"+consumerName;
string adapterProject=adapterDir+"/"+adapterName+".csproj";
string consumerProject=consumerDir+"/"+consumerName+".csproj";
Write(adapterProject,
    """
    <Project Sdk="Microsoft.NET.Sdk">
      <PropertyGroup>
        <AssemblyName>dw.tools.math.temporal.statistics</AssemblyName>
        <RootNamespace>Dw.Tools.Math.Temporal.Statistics</RootNamespace>
        <PackageId>dw.tools.math.temporal.statistics</PackageId>
        <Version>0.1.0-preview.1</Version>
        <IsPackable>true</IsPackable>
        <RestorePackagesWithLockFile>true</RestorePackagesWithLockFile>
      </PropertyGroup>
      <ItemGroup>
        <ProjectReference Include="../dw.tools.math.temporal/dw.tools.math.temporal.csproj" />
        <ProjectReference Include="../dw.tools.math.statistics/dw.tools.math.statistics.csproj" />
      </ItemGroup>
    </Project>
    """);
Write(adapterDir+"/CompositionWitness.cs",
    """
    using Dw.Tools.Math.Statistics;
    using Dw.Tools.Math.Temporal;

    namespace Dw.Tools.Math.Temporal.Statistics;

    // Disposable composition witness, not a series aggregation implementation.
    public static class CompositionWitness
    {
        public static (bool Contains, FiniteDescriptiveStatistics64 Statistics) Probe(
            InstantInterval interval, TemporalInstant instant)
            => (interval.Contains(instant), DescriptiveStatistics64.Analyze(new double[] { 2, 4 }));
    }
    """.Replace("using Dw.Tools.Math.Statistics;","using global::Dw.Tools.Math.Statistics;"));
Write(consumerProject,
    """
    <Project Sdk="Microsoft.NET.Sdk">
      <PropertyGroup>
        <OutputType>Exe</OutputType>
        <IsPackable>false</IsPackable>
        <RestorePackagesWithLockFile>true</RestorePackagesWithLockFile>
      </PropertyGroup>
      <ItemGroup>
        <ProjectReference Include="../../src/projects/dw.tools.math.temporal.statistics/dw.tools.math.temporal.statistics.csproj" />
      </ItemGroup>
    </Project>
    """);
Write(consumerDir+"/Program.cs",
    """
    using dw.quantities;
    using Dw.Tools.Math.Temporal;
    using Dw.Tools.Math.Temporal.Statistics;

    var a=new TemporalInstant(TemporalInstant.UniformUnixSecondsScaleId,ExactRational.Zero);
    var b=new TemporalInstant(TemporalInstant.UniformUnixSecondsScaleId,new ExactRational(1,1));
    var window=new InstantInterval(a,b);
    var left=CompositionWitness.Probe(window,a);
    var right=CompositionWitness.Probe(window,b);
    if(!left.Contains||right.Contains||left.Statistics.Count!=2||left.Statistics.Sum!=6||left.Statistics.Mean!=3)
        throw new InvalidOperationException("Composition witness failed.");
    Console.WriteLine("MATH-RS907-DISPOSABLE-COMPOSITION|PASS");
    """);
string[] restorePolicy=["-p:NuGetAudit=true","-p:NuGetAuditMode=all","-p:NuGetAuditLevel=low","-warnaserror"];
Console.WriteLine(Run(scratch,"dotnet",["restore",consumerProject,"--configfile","NuGet.config","--use-lock-file",..restorePolicy]));
Need(originalHashes.All(pair=>Hash(Path.Combine(scratch,pair.Key))==pair.Value),"existing copied source/lock changed during new graph restore");
string[] expectedAdapter=["dw.quantities","dw.tools.math.statistics","dw.tools.math.temporal"];
string[] expectedConsumer=[..expectedAdapter,adapterName];
void InspectLock(string relative,string[] expected)
{
    using var document=JsonDocument.Parse(File.ReadAllText(Path.Combine(scratch,relative)));
    var targets=document.RootElement.GetProperty("dependencies");
    Need(targets.EnumerateObject().Count()==1,"unexpected lock framework "+relative);
    var entries=targets.GetProperty("net11.0").EnumerateObject().ToArray();
    Need(entries.All(e=>e.Value.GetProperty("type").GetString()=="Project"),"non-project dependency "+relative);
    Need(entries.Select(e=>e.Name).ToHashSet(StringComparer.OrdinalIgnoreCase).SetEquals(expected),"unexpected project closure "+relative);
    Emit("LOCK",new{relative,sha256=Hash(Path.Combine(scratch,relative)),entries=entries.Select(e=>e.Name).Order(StringComparer.OrdinalIgnoreCase).ToArray()});
}
string adapterLock=adapterDir+"/packages.lock.json";
string consumerLock=consumerDir+"/packages.lock.json";
InspectLock(adapterLock,expectedAdapter);
InspectLock(consumerLock,expectedConsumer);
var newLocks=new[]{adapterLock,consumerLock}.ToDictionary(p=>p,p=>Hash(Path.Combine(scratch,p)),StringComparer.Ordinal);
Console.WriteLine(Run(scratch,"dotnet",["restore",consumerProject,"--configfile","NuGet.config","--locked-mode",..restorePolicy]));
Console.WriteLine(Run(scratch,"dotnet",["build",consumerProject,"-c","Release","--no-restore","--no-incremental",..restorePolicy]));
var runtime=Run(scratch,"dotnet","run","--project",consumerProject,"-c","Release","--no-build","--no-restore");
Console.WriteLine(runtime);
Need(runtime.Split('\n').Count(l=>l.Trim()=="MATH-RS907-DISPOSABLE-COMPOSITION|PASS")==1,"missing composition marker");
Need(originalHashes.All(pair=>Hash(Path.Combine(scratch,pair.Key))==pair.Value&&Hash(Path.Combine(repo,pair.Key))==pair.Value),"existing source or lock changed");
Need(newLocks.All(pair=>Hash(Path.Combine(scratch,pair.Key))==pair.Value),"new lock changed on locked replay");
_=Run(repo,"git",["diff","--exit-code",baseline,"--",..productScope]);
Emit("SUMMARY",new{baseline,sdk,copiedFiles=paths.Length,existingProjectLocks=3,newDisposableLocks=2,adapterProjectReferences=2,adapterProjectClosure=3,consumerProjectClosure=4,compositionWitnesses=1,existingLocksUnchanged=true,sourceUnchanged=true,lockedRestore=true,thirdPartyPackageReferences=0,productImplementation=false,pack=false,publication=false,artifact=Path.GetRelativePath(repo,scratch).Replace('\\','/'),outcome="PASS"});
