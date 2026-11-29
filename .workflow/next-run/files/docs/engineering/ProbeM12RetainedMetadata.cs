#:property PublishAot=false
using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Xml.Linq;

if (args is not ["--check"]) throw new ArgumentException("Expected --check.");
const string id = "dw.tools.nuget";
const string version = "20260.20261026.1010";
const string archiveSha = "60836cc1feb3b468f8e9c991059458d79f3f575789da5a7a81042327427972bf";
const string binaryPath = "lib/net10.0/dw.tools.nuget.dll";
var repo = Path.GetFullPath(".");
Need(Run(repo, null, "--version").Trim() == "11.0.100", "SDK pin differs.");
var retained = Path.Combine(repo,"build","artifacts","m12-rs438-provider-e62808323c49");
var archiveName = id + "." + version + ".nupkg";
var original = Path.Combine(retained,"feed",archiveName);
var retainedLock = Path.Combine(retained,"consumer","packages.lock.json");
const string expectedLockSha = "8946584bdc58718aaea22302dacf953db61928f5469daad76eaba3b3e9699e49";
Need(File.Exists(original) && new FileInfo(original).Length is > 0 and <= 67_108_864 && Hash(original) == archiveSha &&
    Hash(retainedLock) == expectedLockSha,"Retained exact RS438 archive or lock missing or changed.");
string dllSha;
using (var zip = ZipFile.OpenRead(original))
{
    var descriptor = zip.Entries.Single(x => x.FullName.Equals(id + ".nuspec", StringComparison.OrdinalIgnoreCase));
    Need(descriptor.Length <= 262144, "Nuspec exceeds budget.");
    using var nuspecStream = descriptor.Open();
    var xml = XDocument.Load(nuspecStream).Root ?? throw new InvalidDataException("Nuspec missing.");
    var ns = xml.Name.Namespace;
    var meta = xml.Element(ns + "metadata") ?? throw new InvalidDataException("Metadata missing.");
    Need(meta.Element(ns + "id")?.Value == id && meta.Element(ns + "version")?.Value == version, "Exact nuspec identity differs.");
    var binary = zip.Entries.Single(x => x.FullName == binaryPath);
    Need(binary.Length is > 0 and <= 67_108_864, "Provider DLL exceeds budget.");
    using var input = binary.Open();
    dllSha = Convert.ToHexStringLower(SHA256.HashData(input));
}
var root = Path.Combine(repo, "build", "artifacts", "m12-rs441-metadata-" + Guid.NewGuid().ToString("N")[..12]);
var feed = Path.Combine(root, "feed");
var cache = Path.Combine(root, "cache");
var consumerDir = Path.Combine(root, "consumer");
foreach (var directory in new[] { feed, cache, consumerDir }) Directory.CreateDirectory(directory);
var copy = Path.Combine(feed, archiveName);
File.Copy(original, copy, overwrite: false);
Need(Hash(copy) == archiveSha, "Snapshot bytes differ.");
File.Copy("global.json", Path.Combine(root, "global.json"));
File.WriteAllText(Path.Combine(root, "Directory.Build.props"), """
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
File.WriteAllText(Path.Combine(root, "Directory.Build.targets"), "<Project />");
File.WriteAllText(Path.Combine(root, "Directory.Packages.props"), "<Project><PropertyGroup><ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally></PropertyGroup></Project>");
var config = Path.Combine(root, "NuGet.config");
const string official = "https://api.nuget.org/v3/index.json";
new XDocument(new XElement("configuration",
    new XElement("packageSources", new XElement("clear"),
        new XElement("add", new XAttribute("key", "candidate"), new XAttribute("value", feed)),
        new XElement("add", new XAttribute("key", "nuget.org"), new XAttribute("value", official), new XAttribute("protocolVersion", "3"))),
    new XElement("packageSourceMapping",
        new XElement("packageSource", new XAttribute("key", "candidate"), new XElement("package", new XAttribute("pattern", id))),
        new XElement("packageSource", new XAttribute("key", "nuget.org"), new XElement("package", new XAttribute("pattern", "*")))),
    new XElement("auditSources", new XElement("clear"),
        new XElement("add", new XAttribute("key", "nuget.org"), new XAttribute("value", official), new XAttribute("protocolVersion", "3"))))).Save(config);
var consumerProject = Path.Combine(consumerDir, "consumer.csproj");
new XDocument(new XElement("Project", new XAttribute("Sdk", "Microsoft.NET.Sdk"),
    new XElement("PropertyGroup", new XElement("OutputType", "Exe"), new XElement("IsPackable", "false")),
    new XElement("ItemGroup", new XElement("PackageReference", new XAttribute("Include", id), new XAttribute("Version", "[" + version + "]"))))).Save(consumerProject);
File.Copy("docs/engineering/fixtures/M12RetainedMetadataConsumer.cs", Path.Combine(consumerDir,"Program.cs"));
var lockPath = Path.Combine(consumerDir,"packages.lock.json");
File.Copy(retainedLock,lockPath);
Need(Hash(lockPath) == expectedLockSha && dllSha == "b16d2e96f45862fbb0feb11d85b58d4a3a452555cd06444e3d6d53285de9bb61","Qualified provider witness differs.");
_ = Run(consumerDir,root,"restore",consumerProject,"--configfile",config,"--packages",cache,"--locked-mode","--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror");
Need(Hash(lockPath) == expectedLockSha && Hash(Path.Combine(cache,id,version,"lib","net10.0",id+".dll")) == dllSha,"Locked restore or restored binary differs.");
_ = Run(consumerDir,root,"build",consumerProject,"-c","Release","--no-restore","-warnaserror");
var resultsDir = Path.Combine(root,"observation");
var evidence = Path.Combine(repo,"docs","engineering","m12-pinned-assembly-evidence-rs440.json");
var result = Run(consumerDir,root,"run","--project",consumerProject,"-c","Release","--no-build","--no-restore","--",evidence,dllSha,resultsDir);
Need(result.Contains("MATH-RS441-REHASH|assemblies=13|assets=13|snapshot=PASS|identityReport=PASS|PASS",StringComparison.Ordinal) &&
    result.Split('\n').Count(x=>x.StartsWith("MATH-RS441-DECLARATIONS|",StringComparison.Ordinal)) == 13 &&
    result.Contains("MATH-RS441-BOUNDED-METADATA|assemblies=13|",StringComparison.Ordinal),"Bounded observation evidence missing.");
Need(Hash(original) == archiveSha && Hash(copy) == archiveSha && Hash(retainedLock) == expectedLockSha && Hash(lockPath) == expectedLockSha,
    "Provider archive or lock drift.");
Console.WriteLine("MATH-RS441-PROVIDER|workspace=" + Path.GetRelativePath(repo,root).Replace('\\','/') +
    "|archiveSha256=" + archiveSha + "|dllSha256=" + dllSha + "|lockSha256=" + expectedLockSha +
    "|audit=true|mathRebuilt=false|completeInventory=false|publication=false|PASS");

static string Hash(string path)
{
    using var stream = File.OpenRead(path);
    return Convert.ToHexStringLower(SHA256.HashData(stream));
}
static void Need(bool condition, string message)
{
    if (!condition) throw new InvalidDataException("M12 NuGet provider: " + message);
}
static string Run(string dir, string? isolatedRoot, params string[] arguments)
{
    var info = new ProcessStartInfo("dotnet")
    {
        WorkingDirectory = dir, UseShellExecute = false,
        RedirectStandardOutput = true, RedirectStandardError = true
    };
    if (isolatedRoot is not null)
    {
        info.Environment["NUGET_PACKAGES"] = Path.Combine(isolatedRoot, "cache");
        info.Environment["NUGET_HTTP_CACHE_PATH"] = Path.Combine(isolatedRoot, "http-cache");
        info.Environment["NUGET_PLUGINS_CACHE_PATH"] = Path.Combine(isolatedRoot, "plugins-cache");
    }
    foreach (var argument in arguments) info.ArgumentList.Add(argument);
    using var process = Process.Start(info) ?? throw new InvalidOperationException("dotnet unavailable.");
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    if (!process.WaitForExit(180000))
    {
        process.Kill(entireProcessTree: true);
        throw new TimeoutException("Bounded dotnet operation timed out: " + arguments[0]);
    }
    var output = stdout.GetAwaiter().GetResult();
    var errors = stderr.GetAwaiter().GetResult();
    if (process.ExitCode != 0) throw new InvalidDataException("dotnet failed: " + string.Join(" ", arguments) + "\n" + output + "\n" + errors);
    if (arguments[0] != "--version") Console.WriteLine(output);
    if (!string.IsNullOrWhiteSpace(errors)) Console.WriteLine(errors);
    return output;
}
