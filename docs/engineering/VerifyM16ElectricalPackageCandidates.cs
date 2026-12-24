#:property PublishAot=false
using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Xml.Linq;

if (args is not ["--check"]) throw new ArgumentException("Expected --check.");
const string originalRoot = "build/artifacts/m16-rs717-4cc4bcdf85054425b397699bdf51eac4";
const string fixturePath = "docs/engineering/fixtures/M16ElectricalBinaryConsumer.cs";
const string oraclePath = "docs/planning/evidence/m16-electrical-reference-oracles-rs702.json";
const string oracleGitBlob = "88559ef801c1ae0c5b46a39598b245a03b9d1eb5";
const string remainingOraclePath = "docs/planning/evidence/m16-critical-overdamped-rlc-oracles-rs710.json";
const string remainingOracleGitBlob = "10e77a869da78ea5d12acebd71c96b569924e0b4";
const string producerSdk = "11.0.101";
const string manifestHash = "4df25c522add3573636ac71bf1329435e8722b874eed788bb89cdc21f86e4b71";
const string lockHash = "e131a0feeda5cda6077ea44a7e158f284bf89630d74e59db3db43ed7cbee4302";
const string core = "dw.quantities";
const string scientific = "dw.tools.math.scientific";
string[] direct = [scientific];
var packages = new (string Id, string Version, int Bytes, string ArchiveSha, string DllSha, string[] Dependencies)[]
{
    ("dw.quantities", "20260.20261208.1001-rs717", 27903, "43f83c3ca4e36491c7c6ae2bb99d64663e0fb2c1ccc2cc44c2c29a7308c0d153", "1cd5db389aecc9ad21b63b5bc6752d997aea2bca4eed0b7f625f38ddd0c60e5d", []),
    ("dw.tools.math.scientific", "20260.20261208.1002-rs717", 55332, "e8fbedacb8f6a553abe3287d8050838d3683ee61069899e260222d749a6d6469", "b0ddb5c3579bdf0fa28a2e83906c3cc2bebc28a776f6b03aba1873745fa5b0bf", ["dw.quantities"])
};
var lockHashes = new Dictionary<string, string>(StringComparer.Ordinal)
{
    ["dw.quantities"] = "cede08d375a6b412b026cd3a06c711daa6808045098246abac7657674971ecb9",
    ["dw.tools.math.scientific"] = "bb4734ae1dc09e5002f41756045bac246b822d90f666449155fb1a4b2c27121c",
    ["consumer"] = "e131a0feeda5cda6077ea44a7e158f284bf89630d74e59db3db43ed7cbee4302"
};
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS718: " + detail);
}
static string Text(JsonElement row, string key) => row.GetProperty(key).GetString() ?? throw new InvalidDataException("Missing " + key);
static string Hash(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));
static string Sha(string file)
{
    using var stream = File.OpenRead(file);
    return Convert.ToHexStringLower(SHA256.HashData(stream));
}
static void OrdinaryFile(string path)
{
    var info = new FileInfo(path);
    Need(info.Exists && (info.Attributes & (FileAttributes.Directory | FileAttributes.ReparsePoint)) == 0, "missing or redirected file: " + path);
}
static void OrdinaryDirectory(string path)
{
    var info = new DirectoryInfo(path);
    Need(info.Exists && (info.Attributes & FileAttributes.ReparsePoint) == 0, "missing or redirected directory: " + path);
}
static string Leaf(string id, string version) => id + "." + version + ".nupkg";
var original = Path.GetFullPath(originalRoot);
OrdinaryDirectory(original);
var originalFeed = Path.Combine(original, "feed");
OrdinaryDirectory(originalFeed);
var manifestPath = Path.Combine(original, "candidate-identities.json");
OrdinaryFile(manifestPath);
var manifestBytes = File.ReadAllBytes(manifestPath);
Need(manifestBytes.Length == 15948 && Hash(manifestBytes) == manifestHash, "original manifest identity");
using var document = JsonDocument.Parse(manifestBytes);
var authority = document.RootElement;
Need(Text(authority, "runId") == "RS717" && Text(authority, "sdk") == producerSdk && Text(authority, "tfm") == "net11.0" &&
    authority.GetProperty("audit").GetBoolean() && !authority.GetProperty("publication").GetBoolean() &&
    !authority.GetProperty("reservation").GetBoolean() && Text(authority, "oracleGitBlob") == oracleGitBlob && Text(authority, "remainingOracleGitBlob") == remainingOracleGitBlob, "manifest identity");
var fixtureHash = Text(authority, "fixtureSha256");
var oracleHash = Text(authority, "oracleSha256");
var remainingOracleHash = Text(authority, "remainingOracleSha256");
Need(fixtureHash.Length == 64 && oracleHash.Length == 64 && remainingOracleHash.Length == 64 &&
    Sha(fixturePath) == fixtureHash && Sha(oraclePath) == oracleHash && Sha(remainingOraclePath) == remainingOracleHash,
    "frozen fixture and both oracle identities");
Need(Sha(Path.Combine(original, "consumer", "Program.cs")) == fixtureHash &&
    Sha(Path.Combine(original, "consumer", "electrical-oracle.json")) == oracleHash &&
    Sha(Path.Combine(original, "consumer", "electrical-remaining-oracle.json")) == remainingOracleHash,
    "retained original consumer inputs");
string[] ids = packages.Select(x => x.Id).ToArray();
var versions = authority.GetProperty("versions");
var graph = authority.GetProperty("graph");
var contentHashes = authority.GetProperty("contentHashes");
foreach (var key in new[] { "versions", "graph", "archiveHashes", "dllHashes", "archiveBytes", "contentHashes" })
    Need(authority.GetProperty(key).EnumerateObject().Select(x => x.Name).ToHashSet(StringComparer.Ordinal).SetEquals(ids), "manifest roster: " + key);
Need(authority.GetProperty("ordered").EnumerateArray().Select(x => x.GetString()).SequenceEqual(ids), "manifest dependency order");
foreach (var pkg in packages)
{
    Need(Text(versions, pkg.Id) == pkg.Version && Text(authority.GetProperty("archiveHashes"), pkg.Id) == pkg.ArchiveSha &&
        Text(authority.GetProperty("dllHashes"), pkg.Id) == pkg.DllSha && authority.GetProperty("archiveBytes").GetProperty(pkg.Id).GetInt32() == pkg.Bytes &&
        graph.GetProperty(pkg.Id).EnumerateArray().Select(x => x.GetString()).SequenceEqual(pkg.Dependencies), "manifest package identity: " + pkg.Id);
}
var projectHashes = authority.GetProperty("projectHashes");
var retainedLocks = authority.GetProperty("lockHashes");
foreach (var item in lockHashes)
{
    var folder = item.Key == "consumer" ? Path.Combine(original, "consumer") : Path.Combine(original, "producer", "src", "projects", item.Key);
    OrdinaryDirectory(folder);
    var projectFile = Path.Combine(folder, item.Key == "consumer" ? "electrical-consumer.csproj" : item.Key + ".csproj");
    var lockFile = Path.Combine(folder, "packages.lock.json");
    OrdinaryFile(projectFile); OrdinaryFile(lockFile);
    Need(Text(retainedLocks, item.Key) == item.Value && Sha(lockFile) == item.Value &&
        Sha(projectFile) == Text(projectHashes, item.Key), "retained project/lock: " + item.Key);
}
var sourceRows = authority.GetProperty("sourceIdentities").EnumerateObject().ToArray();
Need(sourceRows.Any(x => x.Name == fixturePath && x.Value.GetString() == fixtureHash) &&
    sourceRows.Any(x => x.Name == oraclePath && x.Value.GetString() == oracleHash) &&
    sourceRows.Any(x => x.Name == remainingOraclePath && x.Value.GetString() == remainingOracleHash), "fixture/oracle source identity roster");
Need(sourceRows.Length > 0 && sourceRows.Length <= 256, "source roster budget");
var repository = Path.GetFullPath(".");
foreach (var input in sourceRows)
{
    Need(!Path.IsPathRooted(input.Name), "source input must be relative");
    var path = Path.GetFullPath(Path.Combine(repository, input.Name));
    Need(path.StartsWith(repository + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase), "source input escaped repository");
    OrdinaryFile(path);
    Need(Sha(path) == input.Value.GetString(), "source identity: " + input.Name);
}
var retainedConsumerProject = XDocument.Load(Path.Combine(original, "consumer", "electrical-consumer.csproj"));
var retainedDirect = retainedConsumerProject.Descendants("PackageReference").ToArray();
Need(!retainedConsumerProject.Descendants("ProjectReference").Any() && retainedDirect.Length == direct.Length &&
    retainedDirect.Select(x => (string?)x.Attribute("Include") ?? "").ToHashSet(StringComparer.Ordinal).SetEquals(direct) &&
    retainedDirect.All(x => (string?)x.Attribute("Version") == "[" + Text(versions, (string)x.Attribute("Include")!) + "]"),
    "retained package-only project exact direct references");
var lockBytes = Convert.FromBase64String(Text(authority, "consumerLockBase64"));
Need(Hash(lockBytes) == lockHash && File.ReadAllBytes(Path.Combine(original, "consumer", "packages.lock.json")).AsSpan().SequenceEqual(lockBytes), "original consumer lock bytes");
using var lockDocument = JsonDocument.Parse(lockBytes);
var lockTargets = lockDocument.RootElement.GetProperty("dependencies");
Need(lockTargets.EnumerateObject().Count() == 1, "lock targets");
var lockRows = lockTargets.GetProperty("net11.0");
Need(lockRows.EnumerateObject().Select(x => x.Name).ToHashSet(StringComparer.Ordinal).SetEquals(ids), "closed lock graph");
foreach (var pkg in packages)
{
    var row = lockRows.GetProperty(pkg.Id);
    Need(Text(row, "resolved") == pkg.Version && Text(row, "type") == (direct.Contains(pkg.Id, StringComparer.Ordinal) ? "Direct" : "Transitive") &&
        Text(row, "contentHash") == Text(contentHashes, pkg.Id), "lock identity: " + pkg.Id);
    var deps = row.TryGetProperty("dependencies", out var obj) ? obj.EnumerateObject().ToArray() : [];
    Need(deps.Select(x => x.Name).ToHashSet(StringComparer.Ordinal).SetEquals(pkg.Dependencies) &&
        deps.All(x => x.Value.GetString() == "[" + Text(versions, x.Name) + "]"), "exact lock dependencies: " + pkg.Id);
    if (direct.Contains(pkg.Id, StringComparer.Ordinal)) Need((Text(row, "requested") == "[" + pkg.Version + ", " + pkg.Version + "]" || Text(row, "requested") == "[" + pkg.Version + "]"), "exact direct requested range");
}
var shared = Environment.GetEnvironmentVariable("NUGET_LOCAL");
Need(!string.IsNullOrWhiteSpace(shared) && Path.IsPathFullyQualified(shared) && Directory.Exists(shared), "existing absolute NUGET_LOCAL required");
OrdinaryDirectory(shared!);
var options = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = false, AttributesToSkip = FileAttributes.ReparsePoint };
Dictionary<string, string> SharedSnapshot()
{
    var archives = Directory.EnumerateFiles(shared!, "*.nupkg", options).ToArray();
    var names = archives.Select(Path.GetFileName).ToHashSet(StringComparer.OrdinalIgnoreCase);
    Need(packages.All(pkg => !names.Contains(Leaf(pkg.Id, pkg.Version))), "unexpected diagnostic candidate publication");
    return archives.Where(path => ids.Any(id => Path.GetFileName(path).StartsWith(id + ".", StringComparison.OrdinalIgnoreCase)))
        .ToDictionary(path => path, Sha, StringComparer.OrdinalIgnoreCase);
}
var sharedBefore = SharedSnapshot();
var root = Path.GetFullPath(Path.Combine("build", "artifacts", "m16-rs718-" + Guid.NewGuid().ToString("N")));
var complete = Path.Combine(root, "feed-complete");
var missing = Path.Combine(root, "feed-missing");
Directory.CreateDirectory(complete);
Directory.CreateDirectory(missing);
Need(Directory.GetFiles(originalFeed, "*.nupkg").Length == packages.Length, "original archive roster");
foreach (var pkg in packages)
{
    var path = Path.Combine(originalFeed, Leaf(pkg.Id, pkg.Version));
    OrdinaryFile(path);
    var bytes = File.ReadAllBytes(path);
    Need(bytes.Length == pkg.Bytes && Hash(bytes) == pkg.ArchiveSha, "original archive identity: " + pkg.Id);
    using var archive = new ZipArchive(new MemoryStream(bytes, writable: false), ZipArchiveMode.Read);
    using var descriptor = archive.Entries.Single(e => e.FullName == pkg.Id + ".nuspec").Open();
    var xml = XDocument.Load(descriptor).Root ?? throw new InvalidDataException("missing nuspec");
    var ns = xml.Name.Namespace;
    var meta = xml.Element(ns + "metadata") ?? throw new InvalidDataException("missing metadata");
    Need(meta.Element(ns + "id")?.Value == pkg.Id && meta.Element(ns + "version")?.Value == pkg.Version, "nuspec identity");
    var deps = meta.Descendants(ns + "dependency").ToArray();
    Need(deps.Length == pkg.Dependencies.Length && deps.Select(x => (string?)x.Attribute("id") ?? "").ToHashSet(StringComparer.Ordinal).SetEquals(pkg.Dependencies) &&
        deps.All(x => (string?)x.Attribute("version") == "[" + Text(versions, (string)x.Attribute("id")!) + "]"), "nuspec dependencies: " + pkg.Id);
    var binary = archive.Entries.Single(e => e.FullName.StartsWith("lib/", StringComparison.Ordinal) && e.FullName.EndsWith(".dll", StringComparison.Ordinal));
    Need(binary.FullName == "lib/net11.0/" + pkg.Id + ".dll", "packed TFM");
    using var dll = binary.Open();
    Need(Convert.ToHexStringLower(SHA256.HashData(dll)) == pkg.DllSha, "embedded DLL identity");
    File.WriteAllBytes(Path.Combine(complete, Leaf(pkg.Id, pkg.Version)), bytes);
    if (pkg.Id != core) File.WriteAllBytes(Path.Combine(missing, Leaf(pkg.Id, pkg.Version)), bytes);
    Console.WriteLine("MATH-RS718-READBACK|id=" + pkg.Id + "|version=" + pkg.Version + "|archiveSha256=" + pkg.ArchiveSha + "|dllSha256=" + pkg.DllSha + "|PASS");
}
Need(Directory.GetFiles(complete, "*.nupkg").Length == packages.Length && Directory.GetFiles(missing, "*.nupkg").Length == packages.Length - 1, "isolated snapshots");
Console.WriteLine("MATH-RS718-MANIFEST|sha256=" + manifestHash + "|sourceInputs=" + sourceRows.Length + "|retainedProjects=3|retainedLocks=3|PASS");
File.Copy("global.json", Path.Combine(root, "global.json"));
File.WriteAllText(Path.Combine(root, "Directory.Build.props"), """
<Project><PropertyGroup><TargetFramework>net11.0</TargetFramework><LangVersion>15.0</LangVersion>
<Nullable>enable</Nullable><ImplicitUsings>enable</ImplicitUsings><TreatWarningsAsErrors>true</TreatWarningsAsErrors>
<BaseOutputPath>$(MSBuildProjectDirectory)/out/bin/</BaseOutputPath>
<BaseIntermediateOutputPath>$(MSBuildProjectDirectory)/out/obj/</BaseIntermediateOutputPath>
</PropertyGroup></Project>
""");
File.WriteAllText(Path.Combine(root, "Directory.Build.targets"), "<Project />");
File.WriteAllText(Path.Combine(root, "Directory.Packages.props"), "<Project><PropertyGroup><ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally></PropertyGroup></Project>");
var resolvedSdk = Run(repository, Path.Combine(root, "sdk-cache"), "--version");
var replaySdk = resolvedSdk.Output.Trim();
Need(resolvedSdk.Exit == 0 && Regex.IsMatch(replaySdk, @"^11\.0\.1[0-9]{2}$", RegexOptions.CultureInvariant),
    "SDK outside stable 11.0.1xx feature band: " + resolvedSdk.Output);
var directVersions = packages.Where(pkg => direct.Contains(pkg.Id, StringComparer.Ordinal))
    .ToDictionary(pkg => pkg.Id, pkg => pkg.Version, StringComparer.Ordinal);
(string Dir, string Project, string Config, string Cache, string Lock) Workspace(string name, string feed, byte[] initialLock)
{
    var dir = Path.Combine(root, name);
    Directory.CreateDirectory(dir);
    var project = Path.Combine(dir, "consumer.csproj");
    new XDocument(new XElement("Project", new XAttribute("Sdk", "Microsoft.NET.Sdk"),
        new XElement("PropertyGroup", new XElement("OutputType", "Exe"), new XElement("IsPackable", "false"),
            new XElement("ManagePackageVersionsCentrally", "false"), new XElement("RestorePackagesWithLockFile", "true"),
            new XElement("NuGetAudit", "true"), new XElement("NuGetAuditMode", "all"), new XElement("NuGetAuditLevel", "low")),
        new XElement("ItemGroup", direct.Select(id =>
            new XElement("PackageReference", new XAttribute("Include", id),
                new XAttribute("Version", "[" + directVersions[id] + "]")))))).Save(project);
    var config = Path.Combine(dir, "NuGet.config");
    new XDocument(new XElement("configuration",
        new XElement("packageSources", new XElement("clear"), new XElement("add", new XAttribute("key", "snapshot"), new XAttribute("value", feed))),
        new XElement("fallbackPackageFolders", new XElement("clear")),
        new XElement("auditSources", new XElement("clear"), new XElement("add", new XAttribute("key", "nuget.org"), new XAttribute("value", "https://api.nuget.org/v3/index.json"), new XAttribute("protocolVersion", "3"))))).Save(config);
    var lockPath = Path.Combine(dir, "packages.lock.json");
    File.WriteAllBytes(lockPath, initialLock);
    File.Copy(fixturePath, Path.Combine(dir, "Program.cs"));
    File.Copy(oraclePath, Path.Combine(dir, "electrical-oracle.json"));
    File.Copy(remainingOraclePath, Path.Combine(dir, "electrical-remaining-oracle.json"));
    Need(Sha(Path.Combine(dir, "Program.cs")) == fixtureHash && Sha(Path.Combine(dir, "electrical-oracle.json")) == oracleHash &&
        Sha(Path.Combine(dir, "electrical-remaining-oracle.json")) == remainingOracleHash, "frozen consumer copies");
    var workspaceSdk = Run(dir, Path.Combine(dir, "cache"), "--version");
    Need(workspaceSdk.Exit == 0 && workspaceSdk.Output.Trim() == replaySdk, "isolated SDK differs: " + name);
    return (dir, project, config, Path.Combine(dir, "cache"), lockPath);
}
(int Exit, string Output) Run(string dir, string cache, params string[] arguments)
{
    var info = new ProcessStartInfo("dotnet") { WorkingDirectory = dir, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true };
    info.Environment["NUGET_PACKAGES"] = cache;
    info.Environment["NUGET_HTTP_CACHE_PATH"] = Path.Combine(dir, "http-cache");
    foreach (var argument in arguments) info.ArgumentList.Add(argument);
    using var process = Process.Start(info) ?? throw new InvalidOperationException("dotnet unavailable");
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    if (!process.WaitForExit(120000)) { process.Kill(entireProcessTree: true); throw new TimeoutException("dotnet " + arguments[0]); }
    return (process.ExitCode, stdout.GetAwaiter().GetResult() + "\n" + stderr.GetAwaiter().GetResult());
}
(int Exit, string Output) Restore((string Dir, string Project, string Config, string Cache, string Lock) w, string feed) =>
    Run(w.Dir, w.Cache, "restore", w.Project, "--configfile", w.Config, "--source", feed, "--packages", w.Cache, "--locked-mode", "--use-lock-file", "--no-http-cache", "-p:NuGetAudit=true", "-p:NuGetAuditMode=all", "-p:NuGetAuditLevel=low", "-warnaserror");
void VerifyRecovered((string Dir, string Project, string Config, string Cache, string Lock) w, string phase)
{
    Need(Sha(w.Lock) == lockHash, "unchanged original lock: " + phase);
    foreach (var pkg in packages)
    {
        var folder = Path.Combine(w.Cache, pkg.Id, pkg.Version);
        var cached = Path.Combine(folder, Leaf(pkg.Id, pkg.Version));
        Need(Sha(cached) == pkg.ArchiveSha && Sha(Path.Combine(folder, "lib", "net11.0", pkg.Id + ".dll")) == pkg.DllSha &&
            File.ReadAllText(cached + ".sha512").Trim() == Text(contentHashes, pkg.Id), "restored exact archive/DLL/content hash: " + pkg.Id);
    }
    Console.WriteLine("MATH-RS718-LOCK|phase=" + phase + "|packages=2|sha256=" + lockHash + "|PASS");
}
void Replay((string Dir, string Project, string Config, string Cache, string Lock) w, string phase)
{
    var binary = Run(w.Dir, w.Cache, ["run", "--project", w.Project, "-c", "Release", "--no-restore", "--",
        Path.Combine(w.Dir, "electrical-oracle.json"), Path.Combine(w.Dir, "electrical-remaining-oracle.json"), ..packages.Select(pkg => pkg.DllSha)]);
    Need(binary.Exit == 0, "binary replay: " + binary.Output);
    var lines = binary.Output.Split('\n').Select(x => x.TrimEnd('\r')).ToArray();
    const string expected = "M16-ELECTRICAL-BINARY|assemblies=2|relations=26|additionalExact=13|ac=4|finite=18|refusals=33|contrastKinds=4|historical=3|budget=true|PASS";
    Need(lines.Count(x => x == expected) == 1, "binary aggregate marker");
    foreach (var pkg in packages)
        Need(lines.Count(x => x == "M16-ELECTRICAL-BINARY-LOADED|id=" + pkg.Id + "|sha256=" + pkg.DllSha + "|PASS") == 1, "loaded DLL marker");
    Console.WriteLine(binary.Output);
    Need(Sha(w.Lock) == lockHash, "lock drift after replay");
    Console.WriteLine("MATH-RS718-REPLAY|phase=" + phase + "|relations=26|additionalExact=13|ac=4|finite=18|refusals=33|contrastKinds=4|historical=3|budget=true|loadedDlls=2|PASS");
}
static string[] Errors(string output) => Regex.Matches(output, @"\berror\s+((?:NU|CS|MSB|NETSDK)\d+)\b", RegexOptions.CultureInvariant)
    .Select(match => match.Groups[1].Value).Distinct(StringComparer.Ordinal).ToArray();
var baseline = Workspace("candidate", complete, lockBytes);
var restored = Restore(baseline, complete);
Need(restored.Exit == 0, "candidate locked restore: " + restored.Output);
VerifyRecovered(baseline, "candidate");
Replay(baseline, "candidate");
var missingCase = Workspace("missing-core", missing, lockBytes);
var missingResult = Restore(missingCase, missing);
var missingCodes = Errors(missingResult.Output);
Need(missingResult.Exit != 0 && missingCodes.Length > 0 && missingCodes.All(x => x is "NU1101" or "NU1102") &&
    missingResult.Output.Contains(core, StringComparison.OrdinalIgnoreCase) && Sha(missingCase.Lock) == lockHash,
    "missing exact core refusal: " + missingResult.Output);
Console.WriteLine("MATH-RS718-REFUSAL|case=missing-exact-transitive|codes=" + string.Join(",", missingCodes) + "|exit=" + missingResult.Exit + "|lockUnchanged=true|PASS");
var altered = JsonNode.Parse(lockBytes) ?? throw new InvalidDataException("missing lock");
altered["dependencies"]!["net11.0"]![core]!["contentHash"] = Convert.ToBase64String(new byte[64]);
var alteredBytes = System.Text.Encoding.UTF8.GetBytes(altered.ToJsonString());
var alteredCase = Workspace("changed-hash", complete, alteredBytes);
var alteredResult = Restore(alteredCase, complete);
var alteredCodes = Errors(alteredResult.Output);
Need(alteredResult.Exit != 0 && alteredCodes.SequenceEqual(new[] { "NU1403" }, StringComparer.Ordinal) &&
    alteredResult.Output.Contains(core, StringComparison.OrdinalIgnoreCase) && Sha(alteredCase.Lock) == Hash(alteredBytes),
    "altered content hash refusal: " + alteredResult.Output);
Console.WriteLine("MATH-RS718-REFUSAL|case=changed-content-hash|code=NU1403|exit=" + alteredResult.Exit + "|lockUnchanged=true|PASS");
var recovery = Workspace("recovery", complete, lockBytes);
var recovered = Restore(recovery, complete);
Need(recovered.Exit == 0, "same exact lock recovery: " + recovered.Output);
VerifyRecovered(recovery, "recovery");
Replay(recovery, "recovery");
foreach (var pkg in packages)
{
    var leaf = Leaf(pkg.Id, pkg.Version);
    Need(Sha(Path.Combine(originalFeed, leaf)) == pkg.ArchiveSha && Sha(Path.Combine(complete, leaf)) == pkg.ArchiveSha, "candidate preservation");
    if (pkg.Id != core) Need(Sha(Path.Combine(missing, leaf)) == pkg.ArchiveSha, "missing snapshot preservation");
}
foreach (var item in lockHashes)
{
    var retainedFolder = item.Key == "consumer" ? Path.Combine(original, "consumer") : Path.Combine(original, "producer", "src", "projects", item.Key);
    var retainedProject = Path.Combine(retainedFolder, item.Key == "consumer" ? "electrical-consumer.csproj" : item.Key + ".csproj");
    Need(Sha(Path.Combine(retainedFolder, "packages.lock.json")) == item.Value &&
        Sha(retainedProject) == Text(projectHashes, item.Key), "final retained project/lock preservation: " + item.Key);
}
var sharedAfter = SharedSnapshot();
Need(sharedBefore.Count == sharedAfter.Count && sharedBefore.All(x => sharedAfter.TryGetValue(x.Key, out var actual) && actual == x.Value),
    "selected shared archive preservation");
Need(Sha(manifestPath) == manifestHash && Sha(Path.Combine(original, "consumer", "packages.lock.json")) == lockHash &&
    Sha(fixturePath) == fixtureHash && Sha(oraclePath) == oracleHash && Sha(remainingOraclePath) == remainingOracleHash &&
    Sha(Path.Combine(original, "consumer", "Program.cs")) == fixtureHash &&
    Sha(Path.Combine(original, "consumer", "electrical-oracle.json")) == oracleHash &&
    Sha(Path.Combine(original, "consumer", "electrical-remaining-oracle.json")) == remainingOracleHash, "original manifest/lock/fixture/oracle preservation");
Console.WriteLine("MATH-RS718-VERIFY|sdk=" + replaySdk + "|producerSdk=" + producerSdk + "|packages=2|edges=1|binaryReplays=2|refusals=2|recoveries=1|freshCaches=4|audit=true|originalsUnchanged=true|sharedFeedUnchanged=true|rebuild=false|publication=false|reservation=false|PASS");
