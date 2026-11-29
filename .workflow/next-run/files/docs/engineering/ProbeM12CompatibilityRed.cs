#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Xml.Linq;

if (args is not ["--check"]) throw new ArgumentException("Expected --check.");
var repo=Path.GetFullPath(".");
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
var root=Path.Combine(repo,"build","artifacts","m12-compatibility-red-"+Guid.NewGuid().ToString("N")[..12]);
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
const string fixturePath="docs/engineering/fixtures/M12CompatibilityOracleConsumer.cs";
var fixtureHash=Hash(fixturePath);
File.Copy(fixturePath,Path.Combine(consumerDir,"Program.cs"));
Need(Hash(Path.Combine(consumerDir,"Program.cs"))==fixtureHash,"Consumer source drift.");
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
Need(observed.Contains("MATH-RS454-MULTIPLY-RED|budget=5|maxMagnitude=31|numerator=49|denominator=49|expected=refusal|observed=accepted|gaps=2|PASS",StringComparison.Ordinal) &&
    observed.Contains("MATH-RS454-PRESERVED-CONTROLS|exactInBudget=3|strictRefusals=3|unbudgetedExact=2|typedScale=4|streamingOracle=1|atomicRefusals=2|PASS",StringComparison.Ordinal) &&
    observed.Contains("MATH-RS454-BINARY-ORACLE|quantitiesSha256="+qSha+"|statisticsSha256="+sSha,StringComparison.Ordinal),"Missing compatibility witness.");
CheckInputs();
Need(hashes.All(x=>Hash(x.Key)==x.Value) && Hash(fixturePath)==fixtureHash && Hash(lockPath)==lockHash,"Retained input drift.");
Console.WriteLine("MATH-RS454-COMPATIBILITY-RED|workspace="+Path.GetRelativePath(repo,root).Replace('\\','/')+
    "|sdk="+sdk+"|pinnedInputs=294|gaps=2|consumerLockSha256="+lockHash+"|sourceMutation=false|publication=false|PASS");

static string Text(JsonElement node,string property) => node.GetProperty(property).GetString() ?? throw new InvalidDataException("Missing "+property);
static void Need(bool condition,string reason)
{
    if(!condition) throw new InvalidDataException("M12 compatibility RED: "+reason);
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
