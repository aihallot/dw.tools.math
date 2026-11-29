#:property PublishAot=false
using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Xml.Linq;

if (args is not ["--check"]) throw new ArgumentException("Expected --check.");
var repo=Path.GetFullPath(".");
Need(!Directory.Exists("tools/dw.tools.math.benchmarks"),"Persistent harness already exists; review reuse.");
const string expectedSource="155d0d9aa2c3b2237c5a2b30e44a504a710cc366";
using var pinned=JsonDocument.Parse(File.ReadAllText("docs/engineering/m12-pinned-assembly-evidence-rs440.json"));
var pin=pinned.RootElement;
Need(Text(pin,"sourceCommit")==expectedSource && Text(pin,"sourceResultCommit")=="5231f20c8157615fe306b53910706e810dba6a18" &&
    Text(pin,"workspace")=="build/artifacts/m12-rs440-f592afe88f61","Pinned evidence identity.");
var retained=Path.Combine(repo,Text(pin,"workspace"));
var snapshotPath=Path.Combine(retained,"source-snapshot.json");
var identityPath=Path.Combine(retained,"assembly-identities.json");
Need(Hash(snapshotPath)==Text(pin,"sourceSnapshotSha256") && Hash(identityPath)==Text(pin,"identityReportSha256"),"Retained evidence drift.");
using var snapshot=JsonDocument.Parse(File.ReadAllText(snapshotPath));
Need(Text(snapshot.RootElement,"sourceCommit")==expectedSource,"Snapshot source pin.");
var inputs=snapshot.RootElement.GetProperty("inputs").EnumerateObject().ToDictionary(x=>x.Name,x=>x.Value.GetString()!,StringComparer.Ordinal);
Need(inputs.Count==294 && inputs.Keys.All(x=>!Path.IsPathRooted(x) && !x.Split('/').Any(p=>p is "" or "." or "..")),"Input roster or path differs.");
void CheckInputs()
{
    Need(inputs.All(x=>Hash(Path.Combine(repo,x.Key))==x.Value && Hash(Path.Combine(retained,x.Key))==x.Value),
        "Current or retained source/lock drift.");
    Need(Hash(snapshotPath)==Text(pin,"sourceSnapshotSha256") && Hash(identityPath)==Text(pin,"identityReportSha256"),"Snapshot evidence drift.");
}
CheckInputs();
string[] names=["dw.quantities","dw.tools.math.statistics"];
var witnesses=pin.GetProperty("assemblies").EnumerateArray().Where(x=>names.Contains(Text(x,"assemblyName"),StringComparer.Ordinal))
    .ToDictionary(x=>Text(x,"assemblyName"),StringComparer.Ordinal);
Need(witnesses.Count==2 && names.All(witnesses.ContainsKey),"Selected assembly roster.");
var root=Path.Combine(repo,"build","artifacts","m12-benchmark-red-"+Guid.NewGuid().ToString("N")[..12]);
var lib=Path.Combine(root,"lib");
Directory.CreateDirectory(lib);
var hashes=new Dictionary<string,string>(StringComparer.Ordinal);
foreach(var name in names)
{
    var row=witnesses[name];
    var relative=Text(row,"targetPath");
    Need(relative=="build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll" && Text(row,"targetFramework")=="net11.0","Selected path differs.");
    var original=Path.Combine(retained,relative);
    var asset=Path.Combine(retained,"build","artifacts","obj",name,"project.assets.json");
    var expected=Text(row,"sha256");
    Need(new FileInfo(original).Length==row.GetProperty("byteCount").GetInt64() &&
        Hash(original)==expected && Hash(asset)==Text(row,"assetsSha256"),"Retained assembly or asset drift: "+name);
    var copy=Path.Combine(lib,name+".dll");
    File.Copy(original,copy,overwrite:false);
    Need(Hash(copy)==expected,"Copied DLL drift.");
    hashes.Add(original,expected);
    hashes.Add(copy,expected);
    hashes.Add(asset,Text(row,"assetsSha256"));
}
File.Copy("global.json",Path.Combine(root,"global.json"));
File.Copy("NuGet.config",Path.Combine(root,"NuGet.config"));
File.WriteAllText(Path.Combine(root,"Directory.Build.targets"),"<Project />\n");
File.WriteAllText(Path.Combine(root,"Directory.Packages.props"),"<Project><PropertyGroup><ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally></PropertyGroup></Project>");
File.WriteAllText(Path.Combine(root,"Directory.Build.props"),"""
<Project><PropertyGroup>
<TargetFramework>net11.0</TargetFramework><LangVersion>15.0</LangVersion>
<ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable>
<TreatWarningsAsErrors>true</TreatWarningsAsErrors><EnableNETAnalyzers>true</EnableNETAnalyzers>
<AnalysisLevel>latest</AnalysisLevel><Deterministic>true</Deterministic>
<NuGetAudit>true</NuGetAudit><NuGetAuditMode>all</NuGetAuditMode>
<BaseOutputPath>$(MSBuildThisFileDirectory)out/bin/$(MSBuildProjectName)/</BaseOutputPath>
<BaseIntermediateOutputPath>$(MSBuildThisFileDirectory)out/obj/$(MSBuildProjectName)/</BaseIntermediateOutputPath>
<RestorePackagesWithLockFile>true</RestorePackagesWithLockFile>
</PropertyGroup></Project>
""");
var consumerDir=Path.Combine(root,"consumer");
Directory.CreateDirectory(consumerDir);
var project=Path.Combine(consumerDir,"consumer.csproj");
new XDocument(new XElement("Project",new XAttribute("Sdk","Microsoft.NET.Sdk"),
    new XElement("PropertyGroup",new XElement("OutputType","Exe"),new XElement("IsPackable","false")),
    new XElement("ItemGroup",names.Select(name=>new XElement("Reference",new XAttribute("Include",name),
        new XElement("HintPath",Path.Combine(lib,name+".dll")),new XElement("Private","true")))))).Save(project);
File.Copy("docs/engineering/fixtures/M12BenchmarkOracleConsumer.cs",Path.Combine(consumerDir,"Program.cs"));
var sdk=Run(root,root,30000,true,"--version").Output.Trim();
Need(sdk=="11.0.100","SDK pin differs.");
var cache=Path.Combine(root,"packages");
var config=Path.Combine(root,"NuGet.config");
string[] restore=["restore",project,"--configfile",config,"--packages",cache,"--use-lock-file","--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror"];
_ = Run(consumerDir,root,90000,true,restore);
var lockPath=Path.Combine(consumerDir,"packages.lock.json");
var lockHash=Hash(lockPath);
using(var locked=JsonDocument.Parse(File.ReadAllText(lockPath)))
{
    var targets=locked.RootElement.GetProperty("dependencies").EnumerateObject().ToArray();
    Need(targets.Length==1 && targets[0].Name=="net11.0" && !targets[0].Value.EnumerateObject().Any(),"Consumer dependency lock is not empty.");
}
_ = Run(consumerDir,root,90000,true,[..restore,"--locked-mode"]);
Need(Hash(lockPath)==lockHash,"Consumer lock drift.");
using(var assets=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"out","obj","consumer","project.assets.json"))))
    Need(!assets.RootElement.GetProperty("libraries").EnumerateObject().Any(),"Unexpected restored library.");
_ = Run(consumerDir,root,180000,true,"build",project,"-c","Release","--no-restore","-warnaserror");
var dll=Path.Combine(root,"out","bin","consumer","Release","net11.0","consumer.dll");
Need(File.Exists(dll),"Consumer assembly missing.");
var qSha=Text(witnesses[names[0]],"sha256");
var sSha=Text(witnesses[names[1]],"sha256");
var observed=Run(consumerDir,root,90000,true,dll,qSha,sSha).Output;
Need(observed.Contains("MATH-RS447-ORACLES|rational=1/1|median=5.5|count=4096|",StringComparison.Ordinal) &&
    observed.Contains("MATH-RS447-NEGATIVES|wrongRational=PASS|wrongMedian=PASS|wrongMoments=PASS|quantileBudget=PASS|streamBudgetAtomic=PASS",StringComparison.Ordinal) &&
    observed.Contains("MATH-RS447-CONSUMER|quantitiesSha256="+qSha+"|statisticsSha256="+sSha,StringComparison.Ordinal),"Oracle witness missing.");
const string coverageId="Microsoft.CodeCoverage";
const string coverageVersion="18.10.1";
var coverageHashes=new List<string>();
foreach(var name in names)
{
    var lockFile=Path.Combine(repo,"tests","projects",name+".tests","packages.lock.json");
    using var testLock=JsonDocument.Parse(File.ReadAllText(lockFile));
    var dep=testLock.RootElement.GetProperty("dependencies").GetProperty("net11.0").GetProperty(coverageId);
    Need(Text(dep,"type")=="Transitive" && Text(dep,"resolved")==coverageVersion,"Coverage lock identity drift.");
    coverageHashes.Add(Text(dep,"contentHash"));
}
Need(coverageHashes.Distinct(StringComparer.Ordinal).Count()==1,"Coverage lock digests differ.");
var archive=Path.Combine(retained,"packages","microsoft.codecoverage",coverageVersion,"microsoft.codecoverage."+coverageVersion+".nupkg");
var archiveStatus="not-observed";
var collectorNamedDlls=0;
if(File.Exists(archive))
{
    Need(new FileInfo(archive).Length is >0 and <=134_217_728,"Coverage archive budget.");
    // NuGet lock contentHash is not the raw archive hash for a signed nupkg.
    // Reuse the SDK's NuGet restore/content-hash implementation, never strip or
    // reconstruct a signature. Keep physical identity checks separate.
    var coverageArchiveSha=Hash(archive);
    string coverageRawSha512;
    using(var coverageArchiveStream=File.OpenRead(archive))
        coverageRawSha512=Convert.ToBase64String(SHA512.HashData(coverageArchiveStream));
    var coverageSidecar=archive+".sha512";
    if(File.Exists(coverageSidecar))
        Need(File.ReadAllText(coverageSidecar).Trim()==coverageRawSha512,"Retained coverage physical SHA512 sidecar differs.");
    var coverageRoot=Path.Combine(root,"coverage-intake");
    var coverageFeed=Path.Combine(coverageRoot,"feed");
    var coverageCache=Path.Combine(coverageRoot,"packages");
    var coverageProjectDir=Path.Combine(coverageRoot,"probe");
    Directory.CreateDirectory(coverageFeed);
    Directory.CreateDirectory(coverageProjectDir);
    var coverageCopy=Path.Combine(coverageFeed,Path.GetFileName(archive));
    File.Copy(archive,coverageCopy,overwrite:false);
    Need(Hash(coverageCopy)==coverageArchiveSha,"Coverage archive copy differs.");
    var coverageConfig=Path.Combine(coverageRoot,"NuGet.config");
    new XDocument(new XElement("configuration",
        new XElement("packageSources",new XElement("clear"),
            new XElement("add",new XAttribute("key","retained"),new XAttribute("value",coverageFeed))),
        new XElement("packageSourceMapping",
            new XElement("packageSource",new XAttribute("key","retained"),
                new XElement("package",new XAttribute("pattern",coverageId)))),
        new XElement("auditSources",new XElement("clear"),
            new XElement("add",new XAttribute("key","nuget.org"),
                new XAttribute("value","https://api.nuget.org/v3/index.json"),new XAttribute("protocolVersion","3"))))).Save(coverageConfig);
    var coverageProject=Path.Combine(coverageProjectDir,"coverage-intake.csproj");
    new XDocument(new XElement("Project",new XAttribute("Sdk","Microsoft.NET.Sdk"),
        new XElement("PropertyGroup",new XElement("IsPackable","false")),
        new XElement("ItemGroup",new XElement("PackageReference",new XAttribute("Include",coverageId),
            new XAttribute("Version","["+coverageVersion+"]"))))).Save(coverageProject);
    string[] coverageRestore=["restore",coverageProject,"--configfile",coverageConfig,"--packages",coverageCache,
        "--use-lock-file","--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror"];
    _=Run(coverageProjectDir,coverageRoot,60000,true,coverageRestore);
    var coverageLock=Path.Combine(coverageProjectDir,"packages.lock.json");
    var coverageLockSha=Hash(coverageLock);
    using(var coverageLocked=JsonDocument.Parse(File.ReadAllText(coverageLock)))
    {
        var coverageTargets=coverageLocked.RootElement.GetProperty("dependencies").EnumerateObject().ToArray();
        Need(coverageTargets.Length==1 && coverageTargets[0].Name=="net11.0","Coverage intake target differs.");
        var coverageEntries=coverageTargets[0].Value.EnumerateObject().ToArray();
        Need(coverageEntries.Length==1 && coverageEntries[0].Name==coverageId,"Coverage intake dependency roster differs.");
        var coverageEntry=coverageEntries[0].Value;
        Need(Text(coverageEntry,"type")=="Direct" && Text(coverageEntry,"resolved")==coverageVersion &&
            Text(coverageEntry,"contentHash")==coverageHashes[0],"NuGet-computed coverage content hash differs from test locks.");
    }
    var coverageRestored=Path.Combine(coverageCache,coverageId.ToLowerInvariant(),coverageVersion,
        coverageId.ToLowerInvariant()+"."+coverageVersion+".nupkg");
    Need(Hash(coverageRestored)==coverageArchiveSha,"Restored coverage archive differs from retained bytes.");
    _=Run(coverageProjectDir,coverageRoot,60000,true,[..coverageRestore,"--locked-mode"]);
    Need(Hash(coverageLock)==coverageLockSha && Hash(coverageRestored)==coverageArchiveSha &&
        Hash(coverageCopy)==coverageArchiveSha && Hash(archive)==coverageArchiveSha,"Coverage intake lock/archive drift.");
    using var coverageZip=ZipFile.OpenRead(archive);
    Need(coverageZip.Entries.Count<=4096,"Coverage archive entry budget.");
    collectorNamedDlls=coverageZip.Entries.Count(x=>x.Name.EndsWith(".dll",StringComparison.OrdinalIgnoreCase) &&
        x.Name.Contains("collector",StringComparison.OrdinalIgnoreCase));
    archiveStatus="nuget-content-hash-matched";
    Console.WriteLine("MATH-RS447-COVERAGE-IDENTITY|archiveSha256="+coverageArchiveSha+
        "|rawSha512="+coverageRawSha512+"|nugetContentHash="+coverageHashes[0]+
        "|rawEqualsContent="+(coverageRawSha512==coverageHashes[0]?"true":"false")+
        "|signatureEntry="+(coverageZip.Entries.Any(x=>x.FullName==".signature.p7s")?"present":"absent")+
        "|lockSha256="+coverageLockSha+"|restoredBytes=PASS|lockedRestore=PASS|audit=true|PASS");
}
var help=Run(repo,root,30000,false,"test","--help");
Console.WriteLine("MATH-RS447-COVERAGE-INTAKE|provider="+coverageId+"|version="+coverageVersion+
    "|archive="+archiveStatus+"|collectorNamedDlls="+collectorNamedDlls+"|helpExit="+help.ExitCode+
    "|collectOption="+(help.Output.Contains("--collect",StringComparison.Ordinal)?"observed":"not-observed")+
    "|settingsOption="+(help.Output.Contains("--settings",StringComparison.Ordinal)?"observed":"not-observed")+
    "|collectorExecuted=false|coverageQualified=false|PASS");
CheckInputs();
Need(hashes.All(x=>Hash(x.Key)==x.Value) && Hash(lockPath)==lockHash,"Retained/copy or consumer lock drift.");
Console.WriteLine("MATH-RS447-BENCHMARK-RED|workspace="+Path.GetRelativePath(repo,root).Replace('\\','/')+
    "|sdk="+sdk+"|inputs=294|assemblies=2|lockSha256="+lockHash+"|consumerSha256="+Hash(dll)+
    "|audit=true|mathRebuilt=false|benchmarksExecuted=false|coverageQualified=false|publication=false|PASS");

static string Text(JsonElement node,string property) => node.GetProperty(property).GetString() ?? throw new InvalidDataException("Missing "+property);
static void Need(bool condition,string reason)
{
    if(!condition) throw new InvalidDataException("M12 benchmark RED: "+reason);
}
static string Hash(string path)
{
    using var stream=File.OpenRead(path);
    return Convert.ToHexStringLower(SHA256.HashData(stream));
}
static (int ExitCode,string Output) Run(string directory,string isolated,int timeout,bool required,params string[] arguments)
{
    var info=new ProcessStartInfo("dotnet")
    {
        WorkingDirectory=directory,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true
    };
    info.Environment["NUGET_PACKAGES"]=Path.Combine(isolated,"packages");
    info.Environment["NUGET_HTTP_CACHE_PATH"]=Path.Combine(isolated,"http-cache");
    info.Environment["NUGET_PLUGINS_CACHE_PATH"]=Path.Combine(isolated,"plugins-cache");
    foreach(var arg in arguments) info.ArgumentList.Add(arg);
    using var process=Process.Start(info) ?? throw new InvalidOperationException("dotnet unavailable.");
    var stdout=process.StandardOutput.ReadToEndAsync();
    var stderr=process.StandardError.ReadToEndAsync();
    if(!process.WaitForExit(timeout))
    {
        process.Kill(entireProcessTree:true);
        throw new TimeoutException("dotnet "+arguments[0]);
    }
    var output=stdout.GetAwaiter().GetResult();
    var errors=stderr.GetAwaiter().GetResult();
    if(required && process.ExitCode!=0) throw new InvalidDataException("dotnet failed: "+arguments[0]+"\n"+output+"\n"+errors);
    if(arguments[0]!="--version") Console.WriteLine(output);
    if(!string.IsNullOrWhiteSpace(errors)) Console.WriteLine(errors);
    return (process.ExitCode,output);
}
