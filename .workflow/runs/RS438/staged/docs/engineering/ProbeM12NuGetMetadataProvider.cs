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
var shared = Environment.GetEnvironmentVariable("NUGET_LOCAL");
Need(!string.IsNullOrWhiteSpace(shared) && Path.IsPathFullyQualified(shared) && Directory.Exists(shared),
    "Explicit NUGET_LOCAL directory missing.");
var archiveName = id + "." + version + ".nupkg";
var candidates = new[] { Path.Combine(shared!, archiveName), Path.Combine(shared!, id, version, archiveName) }
    .Where(File.Exists).ToArray();
Need(candidates.Length == 1, "Exact package is missing or has ambiguous layout; no rebuild or fallback.");
var original = candidates.Single();
Need(new FileInfo(original).Length is > 0 and <= 67_108_864 && Hash(original) == archiveSha, "Owner-recorded archive identity differs.");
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
var root = Path.Combine(repo, "build", "artifacts", "m12-rs438-provider-" + Guid.NewGuid().ToString("N")[..12]);
var feed = Path.Combine(root, "feed");
var cache = Path.Combine(root, "cache");
var fixtureDir = Path.Combine(root, "fixture");
var consumerDir = Path.Combine(root, "consumer");
foreach (var directory in new[] { feed, cache, fixtureDir, consumerDir }) Directory.CreateDirectory(directory);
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
var fixtureProject = Path.Combine(fixtureDir, "fixture.csproj");
File.WriteAllText(fixtureProject, "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>false</IsPackable></PropertyGroup></Project>");
File.Copy("docs/engineering/fixtures/M12MetadataProviderFixture.cs", Path.Combine(fixtureDir, "Fixture.cs"));
var consumerProject = Path.Combine(consumerDir, "consumer.csproj");
new XDocument(new XElement("Project", new XAttribute("Sdk", "Microsoft.NET.Sdk"),
    new XElement("PropertyGroup", new XElement("OutputType", "Exe"), new XElement("IsPackable", "false")),
    new XElement("ItemGroup", new XElement("PackageReference", new XAttribute("Include", id), new XAttribute("Version", "[" + version + "]"))))).Save(consumerProject);
File.Copy("docs/engineering/fixtures/M12MetadataProviderConsumer.cs", Path.Combine(consumerDir, "Program.cs"));
var stopwatch = Stopwatch.StartNew();
string[] Restore(string project) => ["restore", project, "--configfile", config, "--packages", cache, "--use-lock-file", "--no-http-cache", "-p:NuGetAudit=true", "-p:NuGetAuditMode=all"];
void BoundedRun(string directory, params string[] arguments)
{
    Need(stopwatch.Elapsed < TimeSpan.FromSeconds(900), "Provider qualification total budget exhausted.");
    _ = Run(directory, root, arguments);
}
BoundedRun(fixtureDir, Restore(fixtureProject));
BoundedRun(fixtureDir, "build", fixtureProject, "-c", "Release", "--no-restore", "-warnaserror");
var fixtureDll = Path.Combine(root, "out", "bin", "fixture", "Release", "net11.0", "fixture.dll");
Need(File.Exists(fixtureDll), "Independent fixture assembly absent.");
BoundedRun(consumerDir, Restore(consumerProject));
var lockPath = Path.Combine(consumerDir, "packages.lock.json");
var lockHash = Hash(lockPath);
using (var locked = JsonDocument.Parse(File.ReadAllText(lockPath)))
{
    var entries = locked.RootElement.GetProperty("dependencies").GetProperty("net11.0");
    var provider = entries.GetProperty(id);
    Need(provider.GetProperty("type").GetString() == "Direct" && provider.GetProperty("resolved").GetString() == version, "Exact locked provider identity differs.");
    var contentHash = provider.GetProperty("contentHash").GetString();
    using var originalStream = File.OpenRead(copy);
    Need(contentHash == Convert.ToBase64String(SHA512.HashData(originalStream)), "Locked provider content hash differs from original archive.");
    Console.WriteLine("MATH-RS438-PROVIDER-LOCK|packages=" + entries.EnumerateObject().Count() + "|lockSha256=" + lockHash + "|PASS");
    foreach (var entry in entries.EnumerateObject().OrderBy(x => x.Name, StringComparer.Ordinal))
        Console.WriteLine("MATH-RS438-PROVIDER-DEPENDENCY|id=" + entry.Name + "|version=" + entry.Value.GetProperty("resolved").GetString());
}
BoundedRun(consumerDir, [.. Restore(consumerProject), "--locked-mode"]);
Need(Hash(lockPath) == lockHash, "Locked restore changed package lock.");
Need(Hash(Path.Combine(cache, id, version, "lib", "net10.0", id + ".dll")) == dllSha, "Restored provider DLL differs.");
BoundedRun(consumerDir, "build", consumerProject, "-c", "Release", "--no-restore", "-warnaserror");
var result = Run(consumerDir, root, "run", "--project", consumerProject, "-c", "Release", "--no-build", "--no-restore", "--", fixtureDll, dllSha);
Need(result.Contains("MATH-RS438-PROVIDER-CONTROLS|identity=PASS|overloads=PASS|visibility=PASS|nested=PASS|generics=PASS|fieldsProperties=PASS|malformed=PASS|budget=PASS|cancellation=PASS", StringComparison.Ordinal) &&
    result.Contains("MATH-RS438-PROVIDER-GAPS|", StringComparison.Ordinal) &&
    result.Contains("MATH-RS438-PROVIDER-BINARY|dllSha256=" + dllSha, StringComparison.Ordinal),
    "Independent consumer did not provide expected control evidence.");
Need(Hash(original) == archiveSha && Hash(copy) == archiveSha && Hash(lockPath) == lockHash,
    "Original archive, snapshot or lock changed.");
Console.WriteLine("MATH-RS438-PROVIDER|id=" + id + "|version=" + version + "|archiveSha256=" + archiveSha +
    "|dllSha256=" + dllSha + "|sdk=11.0.100|tfm=net11.0|audit=true|publication=false|completeInventory=false|PASS");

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
