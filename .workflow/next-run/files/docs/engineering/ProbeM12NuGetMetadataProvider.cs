#:property PublishAot=false
using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Xml.Linq;

var fixtureProjection = args is ["--m13-green-fixture-accounting"] or ["--m13-green-fixture-signatures"];
var deliveredAccounting = args is ["--m13-delivered-accounting"] or ["--m13-green-fixture-accounting"];
var deliveredSignatures = args is ["--m13-delivered-signatures"] or ["--m13-green-fixture-signatures"];
var currentGreenProjection = args is ["--m13-current-green-projection"];
var greenProjection = currentGreenProjection || args is ["--m13-green-projection"];
var deliveredMath = greenProjection || args is ["--m13-delivered-math"];
var delivered = deliveredAccounting || deliveredSignatures || deliveredMath;
var signatures = deliveredSignatures || args is ["--m13-signature-provider"];
var extended = deliveredAccounting || args is ["--m13-extended-provider"];
var current = deliveredMath || signatures || extended || args is ["--m13-current-provider"];
if (!current && args is not ["--check"]) throw new ArgumentException("Expected --check, --m13-current-provider, --m13-extended-provider, --m13-signature-provider, --m13-delivered-accounting --m13-delivered-signatures or --m13-delivered-math or --m13-green-projection, --m13-green-fixture-accounting or --m13-green-fixture-signatures or --m13-current-green-projection.");
const string id = "dw.tools.nuget";
var version = delivered ? "20260.20261203.1001" : current ? "20260.20261202.1001" : "20260.20261026.1010";
var archiveSha = delivered ? "fac0b73151e55cbd8fbdbaa72a2fef16fb189bf23fa18d553141b950540b3db7" : current ? "a42c1f654bb34c4a1978312a1fd746120668c3e1f8be722d09bec3d86d52d2b6" : "60836cc1feb3b468f8e9c991059458d79f3f575789da5a7a81042327427972bf";
var currentDllSha = delivered ? "4050d684a8f3691af76c11da544bfbae7e83dfe54ac3e4a6dd72d61187b9fffe" : "9d88ba82326dc891e5fb51d577b4bc45b33f044e6795392f26b6b4493aa4cbef";
var currentDependencies = new Dictionary<string, (string Version, string Sha)>(StringComparer.OrdinalIgnoreCase)
{
    ["NuGet.Common"] = ("6.14.0", "8c33b0b77bde2351921bc09f0677f6f9d2710f713f36695cfaf1ed0f827be8cb"),
    ["NuGet.Configuration"] = ("6.14.0", "d4f37db3a7e10b0df0776dbad14ea1438bc6de322f706f06227d68420c4c5c0d"),
    ["NuGet.Frameworks"] = ("6.14.0", "dd588cdd1d6e7103042f685062c8af4fcea423abde3102b6c43b2201c15c5509"),
    ["NuGet.Versioning"] = ("6.13.2", "826a720692a7b7e187aa0c7fdae14aa7e27672c6f1100cb513b59d553d75eecc"),
    ["System.Security.Cryptography.ProtectedData"] = ("4.4.0", "462e77426157f08f141f4c783e2910d59034ed94a70545d2b5de6b05f19614e1")
};
const string binaryPath = "lib/net10.0/dw.tools.nuget.dll";
var repo = Path.GetFullPath(".");
Need(Run(repo, null, "--version").Trim() == "11.0.100", "SDK pin differs.");
var shared = Environment.GetEnvironmentVariable("NUGET_LOCAL");
Need(!string.IsNullOrWhiteSpace(shared) && Path.IsPathFullyQualified(shared) && Directory.Exists(shared),
    "Explicit NUGET_LOCAL directory missing.");
var archiveName = id + "." + version + ".nupkg";
var candidatePaths = current
    ? new[] { Path.Combine(shared!, id, version, archiveName) }
    : new[] { Path.Combine(shared!, archiveName), Path.Combine(shared!, id, version, archiveName) };
var candidates = candidatePaths.Where(File.Exists).ToArray();
Need(candidates.Length == 1, "Exact package is missing or has ambiguous layout; no rebuild or fallback.");
var original = candidates.Single();
Need(new FileInfo(original).Length is > 0 and <= 67_108_864 && Hash(original) == archiveSha, "Owner-recorded archive identity differs.");
if (current) Need(new FileInfo(original).Length == (delivered ? 292605 : 213854), "Current owner archive length differs.");
if (delivered) Need(string.Equals(Path.GetFullPath(original), Path.GetFullPath(Path.Combine("I:/nuget.local", id, version, archiveName)), StringComparison.OrdinalIgnoreCase), "Delivered physical source differs from the qualified owner directory.");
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
if (current) Need(dllSha == currentDllSha, "Current owner provider DLL identity differs.");
var prefix = currentGreenProjection ? "MATH-RS605" : deliveredMath ? "MATH-RS597" : delivered ? "MATH-RS595" : signatures ? "MATH-RS592" : extended ? "MATH-RS591" : current ? "MATH-RS590" : "MATH-RS438";
var root = Path.Combine(repo, "build", "artifacts", (currentGreenProjection ? "m13-rs605-provider-" : fixtureProjection ? "m13-rs603-fixture-" : deliveredMath ? "m13-rs597-provider-" : delivered ? "m13-rs595-provider-" : signatures ? "m13-rs592-provider-" : extended ? "m13-rs591-provider-" : current ? "m13-rs590-provider-" : "m12-rs438-provider-") + Guid.NewGuid().ToString("N")[..12]);
var feed = current ? Path.GetDirectoryName(original)! : Path.Combine(root, "feed");
var cache = Path.Combine(root, "cache");
var fixtureDir = Path.Combine(root, "fixture");
var consumerDir = Path.Combine(root, "consumer");
foreach (var directory in new[] { cache, fixtureDir, consumerDir }) Directory.CreateDirectory(directory);
var copy = current ? original : Path.Combine(feed, archiveName);
if (!current)
{
    Directory.CreateDirectory(feed);
    File.Copy(original, copy, overwrite: false);
}
Need(Hash(copy) == archiveSha, "Acquisition archive bytes differ.");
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
if (!deliveredMath)
{
if (signatures)
{
    var targetDir = Path.Combine(root, "forwardtarget");
    Directory.CreateDirectory(targetDir);
    var targetProject = Path.Combine(targetDir, "forwardtarget.csproj");
    File.WriteAllText(targetProject, "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>false</IsPackable></PropertyGroup></Project>");
    File.Copy("docs/engineering/fixtures/M13MetadataForwardTarget.cs", Path.Combine(targetDir, "Target.cs"));
    new XDocument(new XElement("Project", new XAttribute("Sdk", "Microsoft.NET.Sdk"),
        new XElement("PropertyGroup", new XElement("IsPackable", "false")),
        new XElement("ItemGroup", new XElement("ProjectReference", new XAttribute("Include", targetProject))))).Save(fixtureProject);
}
else
    File.WriteAllText(fixtureProject, "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>false</IsPackable></PropertyGroup></Project>");
File.Copy(signatures ? "docs/engineering/fixtures/M13MetadataSignatureFixture.cs" : extended ? "docs/engineering/fixtures/M13MetadataAccountingFixture.cs" : "docs/engineering/fixtures/M12MetadataProviderFixture.cs", Path.Combine(fixtureDir, "Fixture.cs"));
}
var consumerProject = Path.Combine(consumerDir, "consumer.csproj");
new XDocument(new XElement("Project", new XAttribute("Sdk", "Microsoft.NET.Sdk"),
    new XElement("PropertyGroup", new XElement("OutputType", "Exe"), new XElement("IsPackable", "false")),
    new XElement("ItemGroup", new XElement("PackageReference", new XAttribute("Include", id), new XAttribute("Version", "[" + version + "]"))))).Save(consumerProject);
if (deliveredMath)
{
    File.Copy("docs/engineering/fixtures/M13RetainedMathAccountingConsumer.cs", Path.Combine(consumerDir, "Program.cs"));
    File.Copy("docs/engineering/M13BuildTimeInventoryProjection.cs", Path.Combine(consumerDir, "M13BuildTimeInventoryProjection.cs"));
}
else
    File.Copy(signatures ? "docs/engineering/fixtures/M13MetadataSignatureConsumer.cs" : extended ? "docs/engineering/fixtures/M13MetadataAccountingConsumer.cs" : "docs/engineering/fixtures/M12MetadataProviderConsumer.cs", Path.Combine(consumerDir, "Program.cs"));
if (delivered)
{
    // Run the unchanged historical oracle against the legacy entry point first.
    // Only the disposable project for the new version compiles the additive oracle.
    if (!deliveredMath) File.AppendAllText(Path.Combine(consumerDir, "Program.cs"), "\nDeliveredMetadataOracle.Verify(args);\n");
    File.Copy("docs/engineering/fixtures/M13DeliveredMetadataOracle.cs", Path.Combine(consumerDir, "DeliveredMetadataOracle.cs"));
    if(fixtureProjection)
    {
        const string fixtureSourcePin="4413ce61816f21fecf7a303f5d690a1a84cc7d57";
        var sourcePaths=signatures ? new[]{"docs/engineering/fixtures/M13MetadataSignatureFixture.cs","docs/engineering/fixtures/M13MetadataForwardTarget.cs"} :
            new[]{"docs/engineering/fixtures/M13MetadataAccountingFixture.cs"};
        using var git=new Process{StartInfo=new ProcessStartInfo("git")
        {
            WorkingDirectory=repo,UseShellExecute=false,RedirectStandardError=true,RedirectStandardOutput=true
        }};
        foreach(var arg in new[]{"diff","--quiet",fixtureSourcePin,"--"}.Concat(sourcePaths))git.StartInfo.ArgumentList.Add(arg);
        Need(git.Start(),"Fixture source authority unavailable.");
        var gitOut=git.StandardOutput.ReadToEndAsync();var gitErr=git.StandardError.ReadToEndAsync();
        if(!git.WaitForExit(30000)){git.Kill(entireProcessTree:true);throw new TimeoutException("Fixture source verification timed out.");}
        Need(git.ExitCode==0,"Fixture source differs from pinned result: "+gitOut.GetAwaiter().GetResult()+gitErr.GetAwaiter().GetResult());
        Need(Hash(sourcePaths[0])==Hash(Path.Combine(fixtureDir,"Fixture.cs"))&&
            (!signatures||Hash(sourcePaths[1])==Hash(Path.Combine(root,"forwardtarget","Target.cs"))),"Fixture source copy differs.");
        File.Copy("docs/engineering/M13BuildTimeInventoryProjection.cs",Path.Combine(consumerDir,"M13BuildTimeInventoryProjection.cs"));
        File.Copy("docs/engineering/fixtures/M13FixtureInventoryProjection.cs",Path.Combine(consumerDir,"M13FixtureInventoryProjection.cs"));
        File.AppendAllText(Path.Combine(consumerDir,"Program.cs"),"\nM13FixtureInventoryProjection.Verify(args);\n");
    }
}
var stopwatch = Stopwatch.StartNew();
string[] Restore(string project) => ["restore", project, "--configfile", config, "--packages", cache, "--use-lock-file", "--no-http-cache", "-p:NuGetAudit=true", "-p:NuGetAuditMode=all"];
void BoundedRun(string directory, params string[] arguments)
{
    Need(stopwatch.Elapsed < TimeSpan.FromSeconds(900), "Provider qualification total budget exhausted.");
    _ = Run(directory, root, arguments);
}
var fixtureDll = Path.Combine(root, "out", "bin", "fixture", "Release", "net11.0", "fixture.dll");
if (!deliveredMath)
{
    BoundedRun(fixtureDir, Restore(fixtureProject));
    BoundedRun(fixtureDir, "build", fixtureProject, "-c", "Release", "--no-restore", "-warnaserror");
    Need(File.Exists(fixtureDll), "Independent fixture assembly absent.");
}
BoundedRun(consumerDir, Restore(consumerProject));
var lockPath = Path.Combine(consumerDir, "packages.lock.json");
var lockHash = Hash(lockPath);
if (deliveredMath || fixtureProjection) Need(lockHash == "84f0b577fee5292626e61ff5f800d986747bb1a919a36bb16ac7c788edd4be81", "Exact RS595 consumer lock differs.");
using (var locked = JsonDocument.Parse(File.ReadAllText(lockPath)))
{
    var entries = locked.RootElement.GetProperty("dependencies").GetProperty("net11.0");
    var provider = entries.GetProperty(id);
    Need(provider.GetProperty("type").GetString() == "Direct" && provider.GetProperty("resolved").GetString() == version, "Exact locked provider identity differs.");
    var contentHash = provider.GetProperty("contentHash").GetString();
    using var originalStream = File.OpenRead(copy);
    Need(contentHash == Convert.ToBase64String(SHA512.HashData(originalStream)), "Locked provider content hash differs from original archive.");
    if (current)
    {
        Need(entries.EnumerateObject().Count() == currentDependencies.Count + 1, "Current owner dependency closure size differs.");
        foreach (var entry in entries.EnumerateObject())
        {
            if (entry.Name.Equals(id, StringComparison.OrdinalIgnoreCase)) continue;
            Need(currentDependencies.TryGetValue(entry.Name, out var expected) &&
                entry.Value.GetProperty("resolved").GetString() == expected.Version, "Current owner dependency version differs: " + entry.Name);
        }
    }
    Console.WriteLine(prefix + "-PROVIDER-LOCK|packages=" + entries.EnumerateObject().Count() + "|lockSha256=" + lockHash + "|PASS");
    foreach (var entry in entries.EnumerateObject().OrderBy(x => x.Name, StringComparer.Ordinal))
        Console.WriteLine(prefix + "-PROVIDER-DEPENDENCY|id=" + entry.Name + "|version=" + entry.Value.GetProperty("resolved").GetString());
}
if (delivered)
{
    // Lock discovery and the exact locked restore have distinct empty caches.
    // The deleted directory is exclusively the newly created isolated run cache.
    Directory.Delete(cache, recursive: true);
    Directory.CreateDirectory(cache);
    BoundedRun(consumerDir, [.. Restore(consumerProject), "--locked-mode", "--force"]);
}
else BoundedRun(consumerDir, [.. Restore(consumerProject), "--locked-mode"]);
Need(Hash(lockPath) == lockHash, "Locked restore changed package lock.");
Need(Hash(Path.Combine(cache, id, version, "lib", "net10.0", id + ".dll")) == dllSha, "Restored provider DLL differs.");
if (current)
{
    var providerArchive = Path.Combine(cache, id, version, archiveName);
    Need(File.Exists(providerArchive) && Hash(providerArchive) == archiveSha, "Restored current provider archive differs.");
    foreach (var dependency in currentDependencies.OrderBy(x => x.Key, StringComparer.Ordinal))
    {
        var normalized = dependency.Key.ToLowerInvariant();
        var package = Path.Combine(cache, normalized, dependency.Value.Version, normalized + "." + dependency.Value.Version + ".nupkg");
        Need(File.Exists(package) && Hash(package) == dependency.Value.Sha, "Restored dependency archive differs: " + dependency.Key);
        Console.WriteLine(prefix + "-PROVIDER-ARCHIVE|id=" + dependency.Key + "|version=" + dependency.Value.Version + "|sha256=" + dependency.Value.Sha + "|PASS");
    }
}
BoundedRun(consumerDir, "build", consumerProject, "-c", "Release", "--no-restore", "-warnaserror");
var targetDll = Path.Combine(root, "out", "bin", "forwardtarget", "Release", "net11.0", "forwardtarget.dll");
if (signatures) Need(File.Exists(targetDll), "Forward target assembly absent.");
var result = deliveredMath
    ? Run(consumerDir, root, ["run", "--project", consumerProject, "-c", "Release", "--no-build", "--no-restore", "--", repo, dllSha, Path.Combine(root,"observation"), .. (currentGreenProjection ? new[]{"--current-roster"} : greenProjection ? new[]{"--project-inventory"} : Array.Empty<string>())])
    : signatures
    ? Run(consumerDir, root, "run", "--project", consumerProject, "-c", "Release", "--no-build", "--no-restore", "--", fixtureDll, dllSha, targetDll)
    : Run(consumerDir, root, "run", "--project", consumerProject, "-c", "Release", "--no-build", "--no-restore", "--", fixtureDll, dllSha);
if (deliveredMath)
{
    Need(result.Split('\n').Count(l=>l.StartsWith(prefix + "-ASSEMBLY|",StringComparison.Ordinal)) == 26 &&
        result.Contains(prefix + "-REHASH|assemblies=13|assets=13|inputs=304|snapshot=PASS|dependencies=PASS|PASS",StringComparison.Ordinal) &&
        result.Contains(prefix + "-MATH-ACCOUNTING|assemblies=13|policies=2|",StringComparison.Ordinal) &&
        result.Contains("|mathRebuilt=false|completeInventory=false|publication=false|PASS",StringComparison.Ordinal),
        "Retained Math accounting evidence missing.");
}
else if (signatures)
{
    foreach (var marker in new[]
    {
        "MATH-RS592-SIGNATURES|methods=10|rawSignatureParity=true|generic=true|vector=true|matrix=true|byref=true|PASS",
        "MATH-RS592-SEMANTIC-GAPS|optionalDefault=absent|nullableAnnotations=absent|outDirection=absent|PASS",
        "MATH-RS592-FORWARDER|exported=1|targetIdentity=match|providerReference=present|providerForwarder=absent|PASS",
        "MATH-RS592-FIXTURE|dllSha256=" + dllSha
    }) Need(result.Contains(marker, StringComparison.Ordinal), "Signature and forwarder evidence missing: " + marker);
}
else if (extended)
{
    foreach (var marker in new[]
    {
        "MATH-RS591-ROSTER|methods=23|properties=1|missing=refused|duplicate=refused|drift=refused|repeat=identical|PASS",
        "MATH-RS591-GAPS|event=absent|accessors=2|constraints=absent|protected=excluded|nestedTypeIdentity=ambiguous|baseInterfaceOverride=absent|forwarders=not-tested|PASS",
        "MATH-RS591-REFUSALS|malformed=PASS|sourceBudget=PASS|methodBudget=PASS|outputBudget=PASS|cancellation=PASS",
        "MATH-RS591-FIXTURE|dllSha256=" + dllSha
    }) Need(result.Contains(marker, StringComparison.Ordinal), "Expanded fixture evidence missing: " + marker);
}
else
{
    Need(result.Contains("MATH-RS438-PROVIDER-CONTROLS|identity=PASS|overloads=PASS|visibility=PASS|nested=PASS|generics=PASS|fieldsProperties=PASS|malformed=PASS|budget=PASS|cancellation=PASS", StringComparison.Ordinal) &&
        result.Contains("MATH-RS438-PROVIDER-GAPS|", StringComparison.Ordinal) &&
        result.Contains("MATH-RS438-PROVIDER-BINARY|dllSha256=" + dllSha, StringComparison.Ordinal),
        "Independent consumer did not provide expected control evidence.");
    if (current)
        Need(result.Contains("MATH-RS438-PROVIDER-GAPS|eventDeclaration=not-represented|eventAccessors=2|genericConstraints=not-exposed-by-reviewed-contract|protectedMembers=excluded|forwarders=not-tested|completeInventory=false", StringComparison.Ordinal),
            "Current provider disposition differs from the retained oracle; review rather than silently relabeling.");
}
if (greenProjection)
{
    Need(result.Contains("MATH-RS601-PROJECTION-CONTROLS|missing=refused|duplicate=refused|scopeDrift=refused|completeness=refused|rows=refused|declarations=refused|malformed=refused|reverseOrder=identical|PASS",StringComparison.Ordinal) &&
        result.Contains("MATH-RS601-PROJECTION|assemblies=13|observations=26|",StringComparison.Ordinal) &&
        result.Contains("|isComplete=false|semanticUseAuthorized=false|runtimeAdmission=false|PASS",StringComparison.Ordinal), "Projection evidence missing.");
    var projection=Path.Combine(root,"observation","math-inventory-projection.json");
    Need(File.Exists(projection) && result.Contains("|sha256="+Hash(projection)+"|isComplete=false",StringComparison.Ordinal),"Projection output identity differs.");
}
if(currentGreenProjection)
{
    var projection=Path.Combine(root,"observation","math-inventory-projection.json");
    Need(result.Contains("MATH-RS605-CURRENT-COMPARISON|assemblies=13|observations=26|normalizedExact=26|physicalIdentityDifferent=26|negative=refused|normalizedFields=SourceSha256,ModuleVersionId|isComplete=false|PASS",StringComparison.Ordinal) &&
        result.Contains("MATH-RS605-MATH-ACCOUNTING|assemblies=13|policies=2|success=26|refused=0|",StringComparison.Ordinal) &&
        File.Exists(projection) && result.Contains("MATH-RS605-CURRENT-PROJECTION|sourceCommit=6a7b3251e3b22eee00008ff6f633daab5cca6c31|assemblies=13|observations=26|sha256="+Hash(projection)+"|isComplete=false|semanticUseAuthorized=false|runtimeAdmission=false|PASS",StringComparison.Ordinal),
        "Current roster projection evidence missing.");
}
if (fixtureProjection)
{
    var expectedFixture=signatures?"signatures":"accounting";
    var projection=Path.Combine(root,"fixture-projection","inventory.json");
    Need(File.Exists(projection) && result.Contains("MATH-RS603-FIXTURE-PROJECTION|fixture="+expectedFixture+"|assemblies="+(signatures?"2":"1")+"|observations="+(signatures?"4":"2")+"|",StringComparison.Ordinal) &&
        result.Contains("|sha256="+Hash(projection)+"|",StringComparison.Ordinal) &&
        result.Contains("|exactInventories=true|isComplete=false|semanticUseAuthorized=false|runtimeAdmission=false|PASS",StringComparison.Ordinal) &&
        result.Contains("MATH-RS603-FIXTURE-CONTROLS|missing=refused|duplicate=refused|scopeDrift=refused|hardRefusal=refused|budgetRefusal=refused|reversed=identical|culture=identical|PASS",StringComparison.Ordinal),
        "Fixture projection qualification evidence missing.");
    Console.WriteLine("MATH-RS603-FIXTURE-ARTIFACT|fixture="+expectedFixture+"|workspace="+Path.GetRelativePath(repo,Path.GetDirectoryName(projection)!).Replace('\\','/')+"|sha256="+Hash(projection)+"|PASS");
}
if (delivered && !deliveredMath)
{
    var marker = signatures ? "MATH-RS595-SIGNATURE-CATEGORIES|optionalDefault=PASS|nullableAnnotations=PASS|outDirection=PASS|forwarders=PASS" : "MATH-RS595-ACCOUNTING-CATEGORIES|eventDeclaration=PASS|genericConstraints=PASS|protectedVisibility=PASS|nestedTypeIdentity=PASS|baseInterfaceOverride=PASS";
    foreach (var expected in new[] { marker, "MATH-RS595-ROWS|public=PASS|protected=PASS|missing=refused|duplicate=refused|drift=refused|repeat=identical|isComplete=false", "MATH-RS595-REFUSALS|malformed=PASS|limits=PASS|cancellation=PASS", "MATH-RS595-EXACT-DLL|sha256=" + dllSha })
        Need(result.Contains(expected, StringComparison.Ordinal), "Delivered consumer evidence missing: " + expected);
}
Need(Hash(original) == archiveSha && Hash(copy) == archiveSha && Hash(lockPath) == lockHash,
    "Original archive, acquisition archive or lock changed.");
Console.WriteLine(prefix + "-PROVIDER|id=" + id + "|version=" + version + "|archiveSha256=" + archiveSha +
    "|dllSha256=" + dllSha + "|sdk=11.0.100|tfm=net11.0|audit=true|publication=false|completeInventory=false" +
    (deliveredMath ? "|acquisition=physical-version-directory|roster="+(currentGreenProjection?"RS604":"RS596")+"|freshLockedCache=true|PASS" : delivered ? "|acquisition=physical-version-directory|fixture=" + (signatures ? "RS592" : "RS591") + "|legacyAndAdditive=true|freshLockedCache=true|PASS" : signatures ? "|acquisition=physical-version-directory|fixture=RS592|gap=signature-forwarder-oracle|PASS" : extended ? "|acquisition=physical-version-directory|fixture=RS591|gap=expanded-oracle|PASS" : current ? "|acquisition=physical-version-directory|fixture=RS438|gap=retained-oracle|PASS" : "|PASS"));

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
