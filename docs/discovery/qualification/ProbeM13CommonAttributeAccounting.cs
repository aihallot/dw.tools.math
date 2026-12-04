#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json.Nodes;

// Compose the two previously qualified isolated acquisition probes instead of
// adding another NuGet acquisition implementation or general metadata reader.
static void Need(bool condition,string message)
{
    if(!condition)throw new InvalidDataException("MATH-RS621: "+message);
}
static string Hash(string path)
{
    using var stream=File.OpenRead(path);
    return Convert.ToHexStringLower(SHA256.HashData(stream));
}
static string Run(string cwd,int timeout,string? workspace,params string[] args)
{
    var info=new ProcessStartInfo("dotnet"){WorkingDirectory=cwd,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};
    if(workspace is not null)
    {
        info.Environment["NUGET_PACKAGES"]=Path.Combine(workspace,"cache");
        info.Environment["NUGET_HTTP_CACHE_PATH"]=Path.Combine(workspace,"http-cache");
        info.Environment["NUGET_PLUGINS_CACHE_PATH"]=Path.Combine(workspace,"plugins-cache");
    }
    foreach(var arg in args)info.ArgumentList.Add(arg);
    using var p=Process.Start(info)??throw new InvalidOperationException("dotnet unavailable.");
    var stdout=p.StandardOutput.ReadToEndAsync();var stderr=p.StandardError.ReadToEndAsync();
    if(!p.WaitForExit(timeout)){p.Kill(entireProcessTree:true);throw new TimeoutException("Bounded child timed out: "+args[0]);}
    var output=stdout.GetAwaiter().GetResult();var errors=stderr.GetAwaiter().GetResult();
    Need(p.ExitCode==0,"Child failed: "+string.Join(" ",args)+"\n"+output+"\n"+errors);
    Console.Write(output);if(!string.IsNullOrWhiteSpace(errors))Console.WriteLine(errors);
    return output;
}
Need(args is ["--observe"],"Expected --observe.");
var repo=Path.GetFullPath(".");
Need(Run(repo,30000,null,"--version").Trim()=="11.0.100","SDK pin.");
var artifacts=Path.Combine(repo,"build","artifacts");
Directory.CreateDirectory(artifacts);
HashSet<string> Roster(string pattern)=>Directory.EnumerateDirectories(artifacts,pattern,SearchOption.TopDirectoryOnly).ToHashSet(StringComparer.OrdinalIgnoreCase);
string NewWorkspace(string pattern,HashSet<string> before)
{
    var added=Roster(pattern).Except(before,StringComparer.OrdinalIgnoreCase).ToArray();
    Need(added.Length==1,"Exactly one fresh isolated workspace: "+pattern);
    return added.Single();
}
const string discoveryProbe="docs/discovery/qualification/ProbeM13CommonDiscoveryPackage.cs";
const string providerProbe="docs/engineering/ProbeM12NuGetMetadataProvider.cs";
const string discoveryDllHash="70d38e80963378d8df5ea76fcb59a14e79d0c169c8f5926f4018628370b15064";
const string providerHash="4050d684a8f3691af76c11da544bfbae7e83dfe54ac3e4a6dd72d61187b9fffe";
const string providerVersion="20260.20261203.1001";
const string providerArchiveHash="fac0b73151e55cbd8fbdbaa72a2fef16fb189bf23fa18d553141b950540b3db7";
const string providerLockHash="84f0b577fee5292626e61ff5f800d986747bb1a919a36bb16ac7c788edd4be81";
var beforeDiscovery=Roster("m13-rs620-discovery-*");
var discovery=Run(repo,600000,null,"run","--file",discoveryProbe,"--","--observe");
Need(discovery.Contains("MATH-RS620-SYNTHETIC|controls=12|annotated=2|providerInvocations=0|agentCallable=false|brokerReady=false|runtimeAdmission=false|metadataOnlyExtractionQualified=false|PASS",StringComparison.Ordinal),"Fresh RS620 synthetic evidence.");
var discoveryWorkspace=NewWorkspace("m13-rs620-discovery-*",beforeDiscovery);
var fixtureDir=Path.Combine(discoveryWorkspace,"out","bin","consumer","Release","net11.0");
var fixture=Path.Combine(fixtureDir,"consumer.dll");
Need(File.Exists(fixture)&&Hash(Path.Combine(fixtureDir,"dw.discovery.dll"))==discoveryDllHash,"Fresh exact Discovery fixture and dependency.");
var fixtureHash=Hash(fixture);
var beforeProvider=Roster("m13-rs595-provider-*");
var provider=Run(repo,900000,null,"run","--file",providerProbe,"--","--m13-delivered-accounting");
Need(provider.Contains("MATH-RS595-PROVIDER|id=dw.tools.nuget|version="+providerVersion+"|archiveSha256="+providerArchiveHash+
    "|dllSha256="+providerHash+"|sdk=11.0.100|tfm=net11.0|audit=true|publication=false|completeInventory=false",StringComparison.Ordinal),
    "Fresh exact shared provider acquisition.");
var workspace=NewWorkspace("m13-rs595-provider-*",beforeProvider);
var cache=Path.Combine(workspace,"cache");
var originalLock=Path.Combine(workspace,"consumer","packages.lock.json");
Need(Hash(originalLock)==providerLockHash,"Retained RS595 exact dependency lock.");
var versionDir=Path.Combine(cache,"dw.tools.nuget",providerVersion);
Need(Hash(Path.Combine(versionDir,"dw.tools.nuget."+providerVersion+".nupkg"))==providerArchiveHash &&
    Hash(Path.Combine(versionDir,"lib","net10.0","dw.tools.nuget.dll"))==providerHash,"Exact verified cache.");
var dir=Path.Combine(workspace,"attribute-consumer");
Directory.CreateDirectory(dir);
var project=Path.Combine(dir,"attribute-consumer.csproj");
File.Copy(Path.Combine(workspace,"consumer","consumer.csproj"),project);
var lockPath=Path.Combine(dir,"packages.lock.json");
File.Copy(originalLock,lockPath);
File.Copy("docs/discovery/qualification/fixtures/M13CommonAttributeAccountingConsumer.cs",Path.Combine(dir,"Program.cs"));
var config=Path.Combine(workspace,"NuGet.config");
Run(dir,180000,workspace,"restore",project,"--configfile",config,"--packages",cache,"--locked-mode","--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all");
Need(Hash(lockPath)==providerLockHash && Hash(originalLock)==providerLockHash,"Locked restore identity.");
Run(dir,180000,workspace,"build",project,"-c","Release","--no-restore","-warnaserror");
var outputDir=Path.Combine(workspace,"out","bin","attribute-consumer","Release","net11.0");
var dll=Path.Combine(outputDir,"attribute-consumer.dll");
Need(File.Exists(dll)&&Hash(Path.Combine(outputDir,"dw.tools.nuget.dll"))==providerHash &&
    !File.Exists(Path.Combine(outputDir,"consumer.dll"))&&!File.Exists(Path.Combine(outputDir,"dw.discovery.dll")),
    "Metadata-only isolated consumer dependency boundary.");
var libs=JsonNode.Parse(File.ReadAllText(Path.Combine(outputDir,"attribute-consumer.deps.json")))!["libraries"]!.AsObject();
Need(libs.Count==7 && (string?)libs["dw.tools.nuget/"+providerVersion]?["type"]=="package" &&
    libs.All(x=>!x.Key.StartsWith("dw.discovery/",StringComparison.OrdinalIgnoreCase)),"Exact six-package closure plus consumer.");
var result=Run(dir,180000,workspace,dll,fixture);
Need(result.Split('\n').Count(l=>l.StartsWith("MATH-RS621-ATTRIBUTE-GAP|",StringComparison.Ordinal))==10 &&
    result.Contains("MATH-RS621-COMMON-ATTRIBUTE-ACCOUNTING|methods=8|attributes=5|unselected=3|policies=2|physicalGapWitnesses=10|ownerTokenParity=true|canonicalKeysStable=true|typedMethodAttributes=absent|fixtureLoaded=false|completeInventory=false|metadataOnlyExtractionQualified=false|runtimeAdmission=false|PASS",StringComparison.Ordinal),
    "Exact common attribute gap oracle.");
Need(Hash(fixture)==fixtureHash&&Hash(lockPath)==providerLockHash&&Hash(originalLock)==providerLockHash&&
    Hash(Path.Combine(versionDir,"dw.tools.nuget."+providerVersion+".nupkg"))==providerArchiveHash,"Post-probe fixture/cache identity.");
Console.WriteLine("MATH-RS621-SHARED-ROUTE|fixtureSha256="+fixtureHash+"|providerSha256="+providerHash+"|lockSha256="+providerLockHash+
    "|reusedAcquisitionProbes=2|audit=true|commonAttributeExtractionQualified=false|fullRegistry=false|publication=false|PASS");
