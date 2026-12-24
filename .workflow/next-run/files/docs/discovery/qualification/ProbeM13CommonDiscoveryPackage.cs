#:property PublishAot=false
using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using System.Xml.Linq;

// Package-specific isolated probe. Reuses the acquisition, audit, and fresh
// locked-cache pattern of ProbeM12NuGetMetadataProvider; no generic reader.
const string id = "dw.discovery";
const string version = "20260.20261027.1001";
const string archiveSha = "fff0cd1aa9cf81528030f52de012e1aac1fa7a1b98da11b764096bf926f433ec";
const string dllSha = "70d38e80963378d8df5ea76fcb59a14e79d0c169c8f5926f4018628370b15064";
const string binaryPath = "lib/net10.0/dw.discovery.dll";
static void Need(bool condition, string message)
{
    if (!condition) throw new InvalidDataException("MATH-RS620: " + message);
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
Need(args is ["--observe"] or ["--visibility"], "Expected --observe or --visibility.");
var visibilityFixture=args is ["--visibility"];
var repo = Path.GetFullPath(".");
Need(Version.TryParse(Run(repo,null,null,"--version").Trim(),out var sdk) && sdk.Major==11 && sdk.Minor==0 && sdk.Build>=100 && sdk.Build<200, "SDK feature band.");
var authority = JsonNode.Parse(File.ReadAllText("docs/discovery/qualification/m13-common-attribute-authority-rs619.json"))!["releaseRecord"]!;
Need((string?)authority["package"] == id && (string?)authority["version"] == version &&
    (string?)authority["archiveSha256"] == archiveSha && (string?)authority["dllSha256"] == dllSha, "RS619 package authority.");
var feedRoot = Environment.GetEnvironmentVariable("NUGET_LOCAL");
Need(!string.IsNullOrWhiteSpace(feedRoot) && Path.IsPathFullyQualified(feedRoot) && Directory.Exists(feedRoot),
    "Explicit NUGET_LOCAL directory missing.");
var name = id + "." + version + ".nupkg";
var candidates = new[]{Path.Combine(feedRoot!,name), Path.Combine(feedRoot!,id,version,name)}.Where(File.Exists).ToArray();
Need(candidates.Length == 1, "Exact archive missing or ambiguous flat/version layout; no fallback or rebuild.");
var original = candidates.Single();
Need(new FileInfo(original).Length is > 0 and <= 67108864 && Hash(original) == archiveSha, "Owner archive identity.");
using (var zip = ZipFile.OpenRead(original))
{
    var descriptor = zip.Entries.Single(x => x.FullName.Equals(id + ".nuspec",StringComparison.OrdinalIgnoreCase));
    Need(descriptor.Length <= 262144, "Nuspec budget.");
    using var nuspecStream = descriptor.Open();
    var xml = XDocument.Load(nuspecStream).Root ?? throw new InvalidDataException("Missing nuspec.");
    var ns = xml.Name.Namespace;
    var metadata = xml.Element(ns + "metadata") ?? throw new InvalidDataException("Missing metadata.");
    Need(metadata.Element(ns+"id")?.Value == id && metadata.Element(ns+"version")?.Value == version &&
        !metadata.Descendants(ns+"dependency").Any(), "Exact package identity and dependency-free closure.");
    var binary = zip.Entries.Single(x => x.FullName == binaryPath);
    Need(binary.Length is > 0 and <= 67108864, "DLL budget.");
    using var binaryStream = binary.Open();
    Need(Convert.ToHexStringLower(SHA256.HashData(binaryStream)) == dllSha, "Archive DLL hash.");
}
var workspace = Path.Combine(repo,"build","artifacts","m13-rs620-discovery-"+Guid.NewGuid().ToString("N"));
var feed = Path.Combine(workspace,"feed");
var firstCache = Path.Combine(workspace,"cache-discovery");
var lockedCache = Path.Combine(workspace,"cache-locked");
var consumer = Path.Combine(workspace,"consumer");
foreach (var directory in new[]{feed,firstCache,lockedCache,consumer}) Directory.CreateDirectory(directory);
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
<ItemGroup><PackageVersion Include="dw.discovery" Version="[20260.20261027.1001]" /></ItemGroup></Project>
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
<AssemblyName>consumer</AssemblyName><AssemblyVersion>1.0.0.0</AssemblyVersion></PropertyGroup>
<ItemGroup><PackageReference Include="dw.discovery" /></ItemGroup></Project>
""");
File.Copy("docs/discovery/qualification/fixtures/M13CommonDiscoveryAttributeConsumer.cs",Path.Combine(consumer,"Program.cs"));
if(visibilityFixture) File.Copy("docs/discovery/qualification/fixtures/M13Xr009VisibilityFixture.cs",Path.Combine(consumer,"Visibility.cs"));
string[] Restore(string cache) => ["restore",project,"--configfile",config,"--packages",cache,"--use-lock-file","--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all"];
Run(consumer,workspace,firstCache,Restore(firstCache));
var lockPath = Path.Combine(consumer,"packages.lock.json");
var lockHash = Hash(lockPath);
var closure = JsonNode.Parse(File.ReadAllText(lockPath))!["dependencies"]!["net11.0"]!.AsObject();
Need(closure.Count == 1 && closure[id] is not null, "Exact one-package lock.");
var package = closure[id]!;
using (var stream = File.OpenRead(original))
    Need((string?)package["type"] == "Direct" && (string?)package["resolved"] == version &&
        (string?)package["contentHash"] == Convert.ToBase64String(SHA512.HashData(stream)), "Locked package identity.");
Need(!Directory.EnumerateFileSystemEntries(lockedCache).Any(), "Independent locked cache not empty.");
Run(consumer,workspace,lockedCache,[.. Restore(lockedCache),"--locked-mode","--force"]);
Need(Hash(lockPath) == lockHash, "Lock changed.");
var restored = Path.Combine(lockedCache,id,version);
Need(Hash(Path.Combine(restored,name)) == archiveSha && Hash(Path.Combine(restored,"lib","net10.0",id+".dll")) == dllSha,
    "Fresh locked package bytes.");
Run(consumer,workspace,lockedCache,"build",project,"-c","Release","--no-restore","-warnaserror");
var output = Path.Combine(workspace,"out","bin","consumer","Release","net11.0");
var consumerDll = Path.Combine(output,"consumer.dll");
Need(File.Exists(consumerDll) && Hash(Path.Combine(output,id+".dll")) == dllSha,"Built consumer package copy.");
var deps = JsonNode.Parse(File.ReadAllText(Path.Combine(output,"consumer.deps.json")))!["libraries"]!.AsObject();
Need(deps.Count == 2 && deps["consumer/1.0.0"] is not null &&
    (string?)deps[id+"/"+version]?["type"] == "package", "Actual consumer dependency closure.");
var result = Run(consumer,workspace,lockedCache,consumerDll);
var caseIds = new[]{"exact-loaded-binary","annotation-selection","annotated-overload-identity","repeat-order","equivalent-sidecar","ambiguous-sidecar","conflicting-sidecar-id","conflicting-sidecar-family","duplicate-id","optional-unsupported","no-opt-in","non-escalation"};
var actual = result.Split('\n').Select(x=>x.TrimEnd('\r')).Where(x=>x.StartsWith("MATH-RS620-CASE|",StringComparison.Ordinal)).ToArray();
Need(actual.SequenceEqual(caseIds.Select(x=>"MATH-RS620-CASE|id="+x+"|PASS"),StringComparer.Ordinal) &&
    result.Contains("MATH-RS620-SYNTHETIC|controls=12|annotated=2|providerInvocations=0|agentCallable=false|brokerReady=false|runtimeAdmission=false|metadataOnlyExtractionQualified=false|PASS",StringComparison.Ordinal),
    "Exact independent fixture output.");
Need(Hash(original)==archiveSha && Hash(copy)==archiveSha && Hash(lockPath)==lockHash,"Original archive or lock drift.");
Console.WriteLine("MATH-RS620-PACKAGE|id="+id+"|version="+version+"|archiveSha256="+archiveSha+"|dllSha256="+dllSha+
    "|lockSha256="+lockHash+"|sdk=11.0.100|tfm=net11.0|packages=1|audit=true|freshLockedCache=true|controls=12|providerInvocations=0|metadataOnlyExtractionQualified=false|mathMigration=false|runtimeAdmission=false|publication=false|PASS");
