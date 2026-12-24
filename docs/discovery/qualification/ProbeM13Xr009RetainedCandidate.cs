#:property PublishAot=false
using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using System.Xml.Linq;

// Bounded intake of the exact unpublished candidate; acquisition pattern retained from RS620.
const string id = "dw.tools.nuget";
const string version = "20260.20261217.1001";
const string archiveSha = "153425b20e95fc5456e002c02daf617b4a1a3d7f1d6f0d87d259eb198d9367fc";
const string dllSha = "7223117f1582a81f87b8cfbca5c1974d125b996ecbaed1a7a5d8b853f8684db5";
const string binaryPath = "lib/net11.0/dw.tools.nuget.dll";
static void Need(bool condition, string message)
{
    if (!condition) throw new InvalidDataException("MATH-RS1031: " + message);
}
static string Hash(string path)
{
    using var stream = File.OpenRead(path);
    return Convert.ToHexStringLower(SHA256.HashData(stream));
}
static string Run(string directory, string? workspace, string? cache, params string[] arguments)
{
    var info = new ProcessStartInfo("dotnet")
    {
        WorkingDirectory = directory, UseShellExecute = false,
        RedirectStandardOutput = true, RedirectStandardError = true
    };
    if (workspace is not null && cache is not null)
    {
        info.Environment["NUGET_PACKAGES"] = cache;
        info.Environment["NUGET_HTTP_CACHE_PATH"] = Path.Combine(workspace,"http-cache");
        info.Environment["NUGET_PLUGINS_CACHE_PATH"] = Path.Combine(workspace,"plugins-cache");
    }
    foreach (var argument in arguments) info.ArgumentList.Add(argument);
    using var process = Process.Start(info) ?? throw new InvalidOperationException("dotnet unavailable.");
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    if (!process.WaitForExit(180000))
    {
        process.Kill(entireProcessTree:true);
        throw new TimeoutException("Bounded dotnet operation timed out: " + arguments[0]);
    }
    var output = stdout.GetAwaiter().GetResult();
    var errors = stderr.GetAwaiter().GetResult();
    Need(process.ExitCode == 0, "dotnet " + string.Join(" ", arguments) + "\n" + output + "\n" + errors);
    Console.Write(output);
    if (!string.IsNullOrWhiteSpace(errors)) Console.WriteLine(errors);
    return output;
}
Need(args is ["--observe"] or ["--semantic"], "Expected --observe or --semantic.");
var semantic=args is ["--semantic"];
var repo = Path.GetFullPath(".");
var sdk = Run(repo,null,null,"--version").Trim();
Need(Version.TryParse(sdk,out var parsedSdk) && parsedSdk.Major==11 && parsedSdk.Minor==0 && parsedSdk.Build>=100 && parsedSdk.Build<200, "SDK 11.0.1xx latest patch required.");
const string producerLockSha = "9f5a6af0f225c87c93cdacdc5a693bbfb62be8a5f2c7169a2616484d3fcd05fa";
var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
Need(Path.IsPathFullyQualified(local), "LocalApplicationData unavailable.");
var retained = Path.GetFullPath(Path.Combine(local,id,"release-candidates",version));
static bool Under(string path,string root) =>
    path.Equals(root,StringComparison.OrdinalIgnoreCase) ||
    path.StartsWith(root.TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase);
Need(!Under(retained,repo)&&!Under(repo,retained),"Candidate must be external to repository.");
foreach(var variable in new[]{"NUGET_LOCAL","NUGET_PACKAGES","NUGET_MANAGED"})
{
    var location=Environment.GetEnvironmentVariable(variable);
    if(!string.IsNullOrEmpty(location))
    {
        Need(Path.IsPathFullyQualified(location),"Nonabsolute "+variable);
        var full=Path.GetFullPath(location);
        Need(!Under(retained,full)&&!Under(full,retained),"Candidate overlaps "+variable);
    }
}
foreach(var root in new[]{@"I:\nuget.local",@"I:\nuget.managed",Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),".nuget","packages")})
    Need(!Under(retained,Path.GetFullPath(root))&&!Under(Path.GetFullPath(root),retained),"Candidate overlaps known feed/cache.");
for(DirectoryInfo? d=new(retained);d is not null;d=d.Parent)
    Need(d.Exists && !d.Attributes.HasFlag(FileAttributes.ReparsePoint),"Missing or linked retained directory: "+d.FullName);
var name=id+"."+version+".nupkg";
var original=Path.Combine(retained,name);
var producerLock=Path.Combine(retained,"producer.lock.json");
foreach(var file in new[]{original,producerLock})
    Need(File.Exists(file)&&!File.GetAttributes(file).HasFlag(FileAttributes.ReparsePoint),"Missing or linked candidate file.");
Need(new FileInfo(original).Length==349388 && Hash(original)==archiveSha,"Exact retained archive.");
Need(new FileInfo(producerLock).Length is >0 and <=1048576 && Hash(producerLock)==producerLockSha,"Exact producer lock.");
using(var zip=ZipFile.OpenRead(original))
{
    var descriptor=zip.Entries.Single(x=>x.FullName.Equals(id+".nuspec",StringComparison.OrdinalIgnoreCase));
    Need(descriptor.Length is >0 and <=262144,"Nuspec budget.");
    using var nuspecStream=descriptor.Open();
    var xml=XDocument.Load(nuspecStream).Root??throw new InvalidDataException("Missing nuspec.");
    var ns=xml.Name.Namespace;
    var metadata=xml.Element(ns+"metadata")??throw new InvalidDataException("Missing metadata.");
    Need(metadata.Element(ns+"id")?.Value==id&&metadata.Element(ns+"version")?.Value==version,"Exact package identity.");
    var binary=zip.Entries.Single(x=>x.FullName==binaryPath);
    Need(binary.Length is >0 and <=67108864,"DLL budget.");
    using var binaryStream=binary.Open();
    Need(Convert.ToHexStringLower(SHA256.HashData(binaryStream))==dllSha,"Exact archive DLL.");
}
var artifacts = Path.Combine(repo,"build","artifacts");
Directory.CreateDirectory(artifacts);
for(DirectoryInfo? d=new(artifacts);d is not null;d=d.Parent)
    Need(d.Exists&&!d.Attributes.HasFlag(FileAttributes.ReparsePoint),"Linked scratch ancestor.");
var workspace = Path.Combine(artifacts,"m13-rs1031-candidate-"+Guid.NewGuid().ToString("N"));
var feed = Path.Combine(workspace,"feed");
var firstCache = Path.Combine(workspace,"cache-discovery");
var lockedCache = Path.Combine(workspace,"cache-locked");
var consumer = Path.Combine(workspace,"consumer");
Need(!Directory.Exists(workspace),"Scratch collision.");
foreach (var directory in new[]{feed,firstCache,lockedCache,consumer}) Directory.CreateDirectory(directory);
Need(new DriveInfo(Path.GetPathRoot(retained)!).DriveType==DriveType.Fixed,"Retained candidate must reside on a fixed drive.");
var copy = Path.Combine(feed,name);
File.Copy(original,copy,overwrite:false);
Need(Hash(copy) == archiveSha, "Acquisition archive differs.");
File.Copy("global.json",Path.Combine(workspace,"global.json"));
File.WriteAllText(Path.Combine(workspace,"Directory.Build.props"),"""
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
File.WriteAllText(Path.Combine(workspace,"Directory.Build.targets"),"<Project />");
File.WriteAllText(Path.Combine(workspace,"Directory.Packages.props"),"""
<Project><PropertyGroup><ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally></PropertyGroup>
<ItemGroup><PackageVersion Include="dw.tools.nuget" Version="[20260.20261217.1001]" /></ItemGroup></Project>
""");
var config = Path.Combine(workspace,"NuGet.config");
const string official = "https://api.nuget.org/v3/index.json";
new XDocument(new XElement("configuration",
    new XElement("packageSources",new XElement("clear"),
        new XElement("add",new XAttribute("key","candidate"),new XAttribute("value",feed)),
        new XElement("add",new XAttribute("key","nuget.org"),new XAttribute("value",official),new XAttribute("protocolVersion","3"))),
    new XElement("packageSourceMapping",
        new XElement("packageSource",new XAttribute("key","candidate"),new XElement("package",new XAttribute("pattern",id))),
        new XElement("packageSource",new XAttribute("key","nuget.org"),new XElement("package",new XAttribute("pattern","*")))),
    new XElement("auditSources",new XElement("clear"),
        new XElement("add",new XAttribute("key","nuget.org"),new XAttribute("value",official),new XAttribute("protocolVersion","3"))))).Save(config);
var project = Path.Combine(consumer,"consumer.csproj");
File.WriteAllText(project,"""
<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><IsPackable>false</IsPackable>
<AssemblyName>recipient</AssemblyName><AssemblyVersion>1.0.0.0</AssemblyVersion></PropertyGroup>
<ItemGroup><PackageReference Include="dw.tools.nuget" /></ItemGroup></Project>
""");
string? fixture=null;
if(semantic)
{
    var before=Directory.EnumerateDirectories(artifacts,"m13-rs620-discovery-*").ToHashSet(StringComparer.OrdinalIgnoreCase);
    Run(repo,null,null,"run","--file","docs/discovery/qualification/ProbeM13CommonDiscoveryPackage.cs","--","--visibility");
    var fresh=Directory.EnumerateDirectories(artifacts,"m13-rs620-discovery-*").Where(x=>!before.Contains(x)).Single();
    fixture=Path.Combine(fresh,"out","bin","consumer","Release","net11.0","consumer.dll");
    Need(File.Exists(fixture),"Fresh RS620 fixture.");
}
File.Copy(semantic?"docs/discovery/qualification/fixtures/M13Xr009SemanticConsumer.cs":"docs/discovery/qualification/fixtures/M13Xr009CandidateSmokeConsumer.cs",Path.Combine(consumer,"Program.cs"));
string[] Restore(string cache) => ["restore",project,"--configfile",config,"--packages",cache,"--use-lock-file","--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-p:NuGetAuditLevel=low","-warnaserror"];
Run(consumer,workspace,firstCache,Restore(firstCache));
var lockPath = Path.Combine(consumer,"packages.lock.json");
var lockHash = Hash(lockPath);
var closure = JsonNode.Parse(File.ReadAllText(lockPath))!["dependencies"]!["net11.0"]!.AsObject();
Need(closure[id] is not null, "Direct candidate lock.");
var package = closure[id]!;
using (var stream = File.OpenRead(original))
    Need((string?)package["type"] == "Direct" && (string?)package["resolved"] == version &&
        (string?)package["contentHash"] == Convert.ToBase64String(SHA512.HashData(stream)), "Locked package identity.");
Need(!Directory.EnumerateFileSystemEntries(lockedCache).Any(), "Independent locked cache not empty.");
Run(consumer,workspace,lockedCache,[.. Restore(lockedCache),"--locked-mode","--force"]);
Need(Hash(lockPath) == lockHash, "Lock changed.");
var restored = Path.Combine(lockedCache,id,version);
Need(Hash(Path.Combine(restored,name)) == archiveSha && Hash(Path.Combine(restored,"lib","net11.0",id+".dll")) == dllSha,
    "Fresh locked package bytes.");
Run(consumer,workspace,lockedCache,"build",project,"-c","Release","--no-restore","-warnaserror");
var output = Path.Combine(workspace,"out","bin","consumer","Release","net11.0");
var consumerDll = Path.Combine(output,"recipient.dll");
Need(File.Exists(consumerDll) && Hash(Path.Combine(output,id+".dll")) == dllSha,"Built consumer package copy.");
var deps = JsonNode.Parse(File.ReadAllText(Path.Combine(output,"recipient.deps.json")))!["libraries"]!.AsObject();
Need(deps["recipient/1.0.0"] is not null && deps.Where(x=>x.Key!="recipient/1.0.0").All(x=>(string?)x.Value?["type"]=="package") &&
    (string?)deps[id+"/"+version]?["type"] == "package", "Actual consumer dependency closure.");
Need(lockHash=="b6f6054bde48c0f25b2e2cc98a28495e7e50077e51e6b8ec824e53d087dba6dd" && closure.Count==6,"RS1031 recipient lock identity.");
// Separate local synthetic projects: no candidate dependency or production project edge.
string? sideTarget=null;
string? negativeSentinel=null;
string? sideAttribute=null;
string? sideTargetHash=null;
string? sideAttributeHash=null;
if(semantic)
{
    var attrDir=Path.Combine(workspace,"sideeffect-attribute");
    var targetDir=Path.Combine(workspace,"sideeffect-target");
    var fixtureCache=Path.Combine(workspace,"cache-sideeffect");
    foreach(var directory in new[]{attrDir,targetDir,fixtureCache}) Directory.CreateDirectory(directory);
    var attrProject=Path.Combine(attrDir,"sideeffect-attribute.csproj");
    var targetProject=Path.Combine(targetDir,"sideeffect-target.csproj");
    File.WriteAllText(attrProject,"""
<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><IsPackable>false</IsPackable><AssemblyName>rs1040.attribute</AssemblyName><AssemblyVersion>1.0.0.0</AssemblyVersion></PropertyGroup></Project>
""");
    File.WriteAllText(targetProject,"""
<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><IsPackable>false</IsPackable><AssemblyName>rs1040.target</AssemblyName><AssemblyVersion>1.0.0.0</AssemblyVersion></PropertyGroup>
<ItemGroup><ProjectReference Include="../sideeffect-attribute/sideeffect-attribute.csproj" /></ItemGroup></Project>
""");
    File.Copy("docs/discovery/qualification/fixtures/M13Xr009SideEffectAttribute.cs",Path.Combine(attrDir,"ObservableAttribute.cs"));
    File.Copy("docs/discovery/qualification/fixtures/M13Xr009SideEffectTarget.cs",Path.Combine(targetDir,"Program.cs"));
    Run(targetDir,workspace,fixtureCache,"restore",targetProject,"--configfile",config,"--packages",fixtureCache,"--use-lock-file","--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-p:NuGetAuditLevel=low","-warnaserror");
    Run(targetDir,workspace,fixtureCache,"restore",targetProject,"--configfile",config,"--packages",fixtureCache,"--locked-mode","--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-p:NuGetAuditLevel=low","-warnaserror");
    Run(targetDir,workspace,fixtureCache,"build",targetProject,"-c","Release","--no-restore","-warnaserror");
    sideTarget=Path.Combine(workspace,"out","bin","sideeffect-target","Release","net11.0","rs1040.target.dll");
    sideAttribute=Path.Combine(Path.GetDirectoryName(sideTarget)!,"rs1040.attribute.dll");
    Need(File.Exists(sideTarget)&&File.Exists(sideAttribute),"Separate synthetic fixture binaries.");
    sideTargetHash=Hash(sideTarget);
    sideAttributeHash=Hash(sideAttribute);
    var positiveSentinel=Path.Combine(workspace,"positive-constructor.marker");
    negativeSentinel=Path.Combine(workspace,"negative-constructor.marker");
    Need(!File.Exists(positiveSentinel)&&!File.Exists(negativeSentinel),"Fresh sentinel paths.");
    // Only the separate synthetic executable deliberately instantiates the attribute;
    // no inspected production or candidate code is invoked.
    var positive=Run(targetDir,workspace,fixtureCache,sideTarget,positiveSentinel);
    Need(positive.Contains("MATH-RS1040-POSITIVE|constructorInvocations=1|sentinel=true|PASS",StringComparison.Ordinal) &&
        File.ReadAllText(positiveSentinel)=="math.rs1040.observable|arithmetic\n" && !File.Exists(negativeSentinel) &&
        Hash(sideTarget)==sideTargetHash && Hash(sideAttribute)==sideAttributeHash,"Positive sentinel and exact fixture custody.");
}
var result=Run(consumer,workspace,lockedCache,fixture is null?[consumerDll]:[consumerDll,fixture,sideTarget!,negativeSentinel!]);
if(semantic)
{
    foreach(var visibility in new[]{"PublicOnly","PublicAndProtected"})
        Need(result.Split('\n').Count(line=>line.TrimEnd()=="MATH-RS1040-MA20|visibility="+visibility+"|facts=1|loads=0|sentinel=false|PASS")==1,"Exact MA20 witness.");
    Need(!File.Exists(negativeSentinel!) && Hash(sideTarget!)==sideTargetHash && Hash(sideAttribute!)==sideAttributeHash,"No observable constructor side effect or fixture drift in recipient.");
}

Need(result.Contains(semantic?"MATH-RS1032-SEMANTIC|methods=8|attributes=5|policies=2|legacyParity=true|fixtureLoaded=false|PASS":"MATH-RS1031-API|legacy=true|selector=true|preCancelled=true|fixtureLoaded=false|PASS",StringComparison.Ordinal),"Exact consumer marker.");
if(semantic) Need(result.Contains("MATH-RS1038-OWNERS|variants=2|policies=2|PASS",StringComparison.Ordinal),"Unsupported owner marker.");
if(semantic) foreach(var visibility in new[]{"PublicOnly","PublicAndProtected"})
    Need(result.Split('\n').Count(line=>line.StartsWith("MATH-RS1038-PARAM-LEDGER|visibility="+visibility+"|physicalRow=",StringComparison.Ordinal) &&
        line.TrimEnd().EndsWith("|typed=Unsupported|ledger=Excluded|legacyParity=true|selection=false|PASS",StringComparison.Ordinal))==1,"Exact Param ledger precedence witness.");
if(semantic) Need(result.Contains("MATH-RS1038-LIMITS|refusals=6|boundary=1|policies=2|PASS",StringComparison.Ordinal),"Resource limits marker.");
if(semantic) Need(result.Contains("MATH-RS1037-DUPLICATES|variants=2|rows=2|policies=2|PASS",StringComparison.Ordinal),"Duplicate physical rows marker.");
if(semantic) Need(result.Contains("MATH-RS1036-CONSTRUCTOR|rows=8|policies=2|PASS",StringComparison.Ordinal),"Constructor marker.");
if(semantic) Need(result.Contains("MATH-RS1035-MALFORMED|variants=4|policies=2|PASS",StringComparison.Ordinal),"Malformed marker.");
if(semantic) Need(result.Contains("MATH-RS1034-VISIBILITY|overloads=2|protected=1|policies=2|PASS",StringComparison.Ordinal),"Visibility marker.");
if(semantic) Need(result.Contains("MATH-RS1033-NEGATIVE|wrongScope=10|absent=2|preCancelled=2|PASS",StringComparison.Ordinal),"Negative reference marker.");

if(semantic)
{
    const string oldVersion="20260.20261203.1001";
    const string oldArchive="fac0b73151e55cbd8fbdbaa72a2fef16fb189bf23fa18d553141b950540b3db7";
    const string oldDll="4050d684a8f3691af76c11da544bfbae7e83dfe54ac3e4a6dd72d61187b9fffe";
    var shared=Environment.GetEnvironmentVariable("NUGET_LOCAL");
    Need(!string.IsNullOrWhiteSpace(shared)&&Path.IsPathFullyQualified(shared),"Historical feed authority.");
    var oldName=id+"."+oldVersion+".nupkg";
    var oldPath=Path.Combine(shared!,id,oldVersion,oldName);
    Need(File.Exists(oldPath)&&Hash(oldPath)==oldArchive,"Exact historical archive unavailable or drifted.");
    File.Copy(oldPath,Path.Combine(feed,oldName),false);
    // Separate projects and caches, same source and exact same fixture bytes.
    var paritySource=Path.Combine(repo,"docs/discovery/qualification/fixtures/M13Xr009HistoricalParity.cs");
    string Observe(string label,string v,string dll)
    {
        var dir=Path.Combine(workspace,label);
        var cache=Path.Combine(workspace,label+"-cache");
        var fresh=Path.Combine(workspace,label+"-locked");
        Directory.CreateDirectory(dir);Directory.CreateDirectory(cache);Directory.CreateDirectory(fresh);
        var proj=Path.Combine(dir,label+".csproj");
        File.WriteAllText(proj,"<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><OutputType>Exe</OutputType><IsPackable>false</IsPackable><ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally></PropertyGroup><ItemGroup><PackageReference Include=\"dw.tools.nuget\" Version=\"["+v+"]\" /></ItemGroup></Project>");
        File.Copy(paritySource,Path.Combine(dir,"Program.cs"));
        string[] RestoreParity(string c)=>["restore",proj,"--configfile",config,"--packages",c,"--use-lock-file","--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror"];
        Run(dir,workspace,cache,RestoreParity(cache));
        var lockFile=Path.Combine(dir,"packages.lock.json");var lockDigest=Hash(lockFile);
        Run(dir,workspace,fresh,[..RestoreParity(fresh),"--locked-mode","--force"]);
        Need(Hash(lockFile)==lockDigest,"Parity lock drift.");
        Need(Hash(Path.Combine(fresh,id,v,id+"."+v+".nupkg"))==(v==oldVersion?oldArchive:archiveSha),"Parity package custody.");
        Run(dir,workspace,fresh,"build",proj,"-c","Release","--no-restore","-warnaserror");
        var bin=Path.Combine(workspace,"out","bin",label,"Release","net11.0",label+".dll");
        var observation=Path.Combine(dir,"inventory.json");
        Run(dir,workspace,fresh,bin,fixture!,dll,observation);
        return File.ReadAllText(observation);
    }
    var historical=Observe("historical",oldVersion,oldDll);
    var candidate=Observe("candidate-parity",version,dllSha);
    Need(JsonNode.DeepEquals(JsonNode.Parse(historical),JsonNode.Parse(candidate)),"Historical legacy inventory or canonical key drift.");
    Need(Hash(oldPath)==oldArchive,"Historical archive drift.");
    Console.WriteLine("MATH-RS1041-MA18|policies=2|legacyInventoryParity=true|canonicalKeys=true|PASS");
}


if(semantic)
{
    // Rebuild current production projects with the existing locked project graph.
    foreach(var assembly in new[]{"dw.quantities","dw.quantities.expression","dw.quantities.standard","dw.tools.math.analysis","dw.tools.math.codecs","dw.tools.math.composition","dw.tools.math.distribution","dw.tools.math.foundation","dw.tools.math.ir","dw.tools.math.numerics","dw.tools.math.scientific","dw.tools.math.statistics","dw.tools.math.symbolics","dw.tools.math.temporal","dw.tools.math.temporal.statistics","dw.tools.math.temporal.zones"})
        Run(repo,null,null,"build","src/projects/"+assembly+"/"+assembly+".csproj","-c","Release","-p:RestoreLockedMode=true","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-p:NuGetAuditLevel=low","-warnaserror");
    var dir=Path.Combine(workspace,"assembly-delta");
    Directory.CreateDirectory(dir);
    var proj=Path.Combine(dir,"assembly-delta.csproj");
    File.WriteAllText(proj,"<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><OutputType>Exe</OutputType><IsPackable>false</IsPackable></PropertyGroup><ItemGroup><PackageReference Include=\"dw.tools.nuget\" /></ItemGroup></Project>");
    File.Copy("docs/discovery/qualification/fixtures/M13Xr009AssemblyDelta.cs",Path.Combine(dir,"Program.cs"));
    Run(dir,workspace,lockedCache,"restore",proj,"--configfile",config,"--packages",lockedCache,"--use-lock-file","--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror");
    Run(dir,workspace,lockedCache,"restore",proj,"--configfile",config,"--packages",lockedCache,"--locked-mode","--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror");
    Run(dir,workspace,lockedCache,"build",proj,"-c","Release","--no-restore","-warnaserror");
    var delta=Run(dir,workspace,lockedCache,Path.Combine(workspace,"out","bin","assembly-delta","Release","net11.0","assembly-delta.dll"),repo,dllSha,Path.Combine(workspace,"assembly-observation"));
    Need(delta.Contains("MATH-RS1043-ASSEMBLY-DELTA|historical=13|current=16|policies=2|observations=32|new=3|complete=false|admission=false|PASS",StringComparison.Ordinal),"Assembly delta marker.");
}

Need(Hash(original)==archiveSha&&Hash(copy)==archiveSha&&Hash(producerLock)==producerLockSha&&Hash(lockPath)==lockHash,"Original archive or lock drift.");
Console.WriteLine("MATH-RS1031-CUSTODY|id="+id+"|version="+version+"|archiveSha256="+archiveSha+"|dllSha256="+dllSha+"|producerLockSha256="+producerLockSha+"|recipientLockSha256="+lockHash+"|sdk="+sdk+"|packages="+closure.Count+"|audit=true|freshLockedCache=true|semanticQualification=false|publication=false|PASS");
