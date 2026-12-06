#:property PublishAot=false
using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Xml.Linq;

if (args is not ["--check"]) throw new ArgumentException("Expected --check.");
const string originalRoot = "build/artifacts/m15-rs651-21aeb616a0314c63bdf17949f57b91ee";
const string fixturePath = "docs/engineering/fixtures/M15WireBinaryConsumer.cs";
const string oraclePath = "docs/planning/evidence/m15-minimal-wire-oracles-rs640.json";
const string fixtureHash = "b115cc2e31ed35b4acb894e8e68bfbdf2c041f7307621a8f63eaaab86404e031";
const string oracleHash = "bf9b116203dad23c82b63e09f270c7a0640a166df9d1d9a748dc93144e5bce47";
const string manifestHash = "3ff1e9ddb70e574ab00e333e792e6bd0681a06864632bd4def7027d2ecf40d42";
const string lockHash = "f71fd48ede30d02e85ff6a54a1b55d71baa2fb44f70f918e0c2680004ca57f01";
const string core = "dw.quantities";
const string standard = "dw.quantities.standard";
var packages = new (string Id, string Version, int Bytes, string ArchiveSha, string DllSha, string[] Dependencies)[]
{
    ("dw.quantities", "20260.20261206.1001", 16602, "fd4cda9b1f2e1672ad19cb3858c0597857ef83a38ef1773a144e14b080ca6003", "9862a7adec2837e25b3041384cb1a96eee84e3eafcdf9e5668570cac73ecb33e", []),
    ("dw.quantities.expression", "20260.20261206.1002", 13943, "f3e15eca5e1de2cb869f2bb6fb6bbef4ba0c810deefc231b9b5b5c8c05cd12ab", "71a2de6a98a000935d73d235e6c451ad138088a67073d911465b37dc914b18e5", ["dw.quantities"]),
    ("dw.quantities.standard", "20260.20261206.1003", 18869, "c0445cb2ef831602c49ea91d865f7805bcb8120ef80c7ae5ca9029cbbcd7562c", "a76fca5ed159282e6a17d198656c180a55bb6d466768e5b12dc324f2566bac29", ["dw.quantities","dw.quantities.expression"])
};
var lockHashes = new Dictionary<string, string>(StringComparer.Ordinal)
{
    ["dw.quantities"] = "cede08d375a6b412b026cd3a06c711daa6808045098246abac7657674971ecb9",
    ["dw.quantities.expression"] = "9d56dc3d4f276ba949d049ca6a36f51b8fb1a57cbbb54c9764a167aadb478f1b",
    ["dw.quantities.standard"] = "933633793fe29135197655f5486beafa1a45680abae176f75d2484f0513b7a26",
    ["consumer"] = "f71fd48ede30d02e85ff6a54a1b55d71baa2fb44f70f918e0c2680004ca57f01"
};
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS653: " + detail);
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
Need(manifestBytes.Length == 8389 && Hash(manifestBytes) == manifestHash, "original manifest identity");
using var document = JsonDocument.Parse(manifestBytes);
var authority = document.RootElement;
Need(Text(authority, "runId") == "RS651" && Text(authority, "sdk") == "11.0.100" && Text(authority, "tfm") == "net11.0" &&
    authority.GetProperty("audit").GetBoolean() && !authority.GetProperty("publication").GetBoolean(), "manifest identity");
Need(Text(authority, "fixtureSha256") == fixtureHash && Text(authority, "oracleSha256") == oracleHash &&
    Sha(fixturePath) == fixtureHash && Sha(oraclePath) == oracleHash, "frozen fixture/oracle identity");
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
    var projectFile = Path.Combine(folder, item.Key == "consumer" ? "wire-consumer.csproj" : item.Key + ".csproj");
    var lockFile = Path.Combine(folder, "packages.lock.json");
    OrdinaryFile(projectFile); OrdinaryFile(lockFile);
    Need(Text(retainedLocks, item.Key) == item.Value && Sha(lockFile) == item.Value &&
        Sha(projectFile) == Text(projectHashes, item.Key), "retained project/lock: " + item.Key);
}
var sourceRows = authority.GetProperty("sourceIdentities").EnumerateObject().ToArray();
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
    Need(Text(row, "resolved") == pkg.Version && Text(row, "type") == (pkg.Id == standard ? "Direct" : "Transitive") &&
        Text(row, "contentHash") == Text(contentHashes, pkg.Id), "lock identity: " + pkg.Id);
    var deps = row.TryGetProperty("dependencies", out var obj) ? obj.EnumerateObject().ToArray() : [];
    Need(deps.Select(x => x.Name).ToHashSet(StringComparer.Ordinal).SetEquals(pkg.Dependencies) &&
        deps.All(x => x.Value.GetString() == "[" + Text(versions, x.Name) + "]"), "exact lock dependencies: " + pkg.Id);
    if (pkg.Id == standard) Need((Text(row, "requested") == "[" + pkg.Version + ", " + pkg.Version + "]" || Text(row, "requested") == "[" + pkg.Version + "]"), "exact direct requested range");
}
var shared = Environment.GetEnvironmentVariable("NUGET_LOCAL");
Need(!string.IsNullOrWhiteSpace(shared) && Path.IsPathFullyQualified(shared) && Directory.Exists(shared), "existing absolute NUGET_LOCAL required");
OrdinaryDirectory(shared!);
var historical = new (string Leaf, string Sha)[]
{
    ("dw.quantities.20260.20261102.1001.nupkg", "e8ab26619c72e0f683088ca5e3af1b5c02a01e5ad0793b0bde620ec6eafcf81d"),
    ("dw.quantities.expression.20260.20261102.1001.nupkg", "d4eda8b7704093cc908056c3d998662931060e7ebf8e4a98b8057e6dab2cecae"),
    ("dw.quantities.standard.20260.20261103.1001.nupkg", "c600644b960b164f0f48c4088924d9d31b9b73c9e3d973e86d088c080a809b75")
};
void CheckShared()
{
    foreach (var item in historical)
    {
        var path = Path.Combine(shared!, item.Leaf);
        OrdinaryFile(path);
        Need(Sha(path) == item.Sha, "historical shared archive drift");
    }
    var options = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = false, AttributesToSkip = FileAttributes.ReparsePoint };
    var names = Directory.EnumerateFiles(shared!, "*.nupkg", options).Select(Path.GetFileName).ToHashSet(StringComparer.OrdinalIgnoreCase);
    Need(packages.All(pkg => !names.Contains(Leaf(pkg.Id, pkg.Version))), "unexpected candidate publication");
}
CheckShared();
var root = Path.GetFullPath(Path.Combine("build", "artifacts", "m15-rs653-" + Guid.NewGuid().ToString("N")));
var complete = Path.Combine(root, "feed-complete");
var missing = Path.Combine(root, "feed-missing");
Directory.CreateDirectory(complete);
Directory.CreateDirectory(missing);
Need(Directory.GetFiles(originalFeed, "*.nupkg").Length == 3, "original archive roster");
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
    Console.WriteLine("MATH-RS653-READBACK|id=" + pkg.Id + "|version=" + pkg.Version + "|archiveSha256=" + pkg.ArchiveSha + "|dllSha256=" + pkg.DllSha + "|PASS");
}
Need(Directory.GetFiles(complete, "*.nupkg").Length == 3 && Directory.GetFiles(missing, "*.nupkg").Length == 2, "isolated snapshots");
Console.WriteLine("MATH-RS653-MANIFEST|sha256=" + manifestHash + "|sourceInputs=" + sourceRows.Length + "|retainedProjects=4|retainedLocks=4|PASS");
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
var standardVersion = packages.Single(x => x.Id == standard).Version;
(string Dir, string Project, string Config, string Cache, string Lock) Workspace(string name, string feed, byte[] initialLock)
{
    var dir = Path.Combine(root, name);
    Directory.CreateDirectory(dir);
    var project = Path.Combine(dir, "consumer.csproj");
    new XDocument(new XElement("Project", new XAttribute("Sdk", "Microsoft.NET.Sdk"),
        new XElement("PropertyGroup", new XElement("OutputType", "Exe"), new XElement("IsPackable", "false"),
            new XElement("ManagePackageVersionsCentrally", "false"), new XElement("RestorePackagesWithLockFile", "true"),
            new XElement("NuGetAudit", "true"), new XElement("NuGetAuditMode", "all"), new XElement("NuGetAuditLevel", "low")),
        new XElement("ItemGroup", new XElement("PackageReference", new XAttribute("Include", standard), new XAttribute("Version", "[" + standardVersion + "]"))))).Save(project);
    var config = Path.Combine(dir, "NuGet.config");
    new XDocument(new XElement("configuration",
        new XElement("packageSources", new XElement("clear"), new XElement("add", new XAttribute("key", "snapshot"), new XAttribute("value", feed))),
        new XElement("fallbackPackageFolders", new XElement("clear")),
        new XElement("auditSources", new XElement("clear"), new XElement("add", new XAttribute("key", "nuget.org"), new XAttribute("value", "https://api.nuget.org/v3/index.json"), new XAttribute("protocolVersion", "3"))))).Save(config);
    var lockPath = Path.Combine(dir, "packages.lock.json");
    File.WriteAllBytes(lockPath, initialLock);
    File.Copy(fixturePath, Path.Combine(dir, "Program.cs"));
    File.Copy(oraclePath, Path.Combine(dir, "wire-oracle.json"));
    Need(Sha(Path.Combine(dir, "Program.cs")) == fixtureHash && Sha(Path.Combine(dir, "wire-oracle.json")) == oracleHash, "frozen consumer copy");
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
    Console.WriteLine("MATH-RS653-LOCK|phase=" + phase + "|packages=3|sha256=" + lockHash + "|PASS");
}
void Replay((string Dir, string Project, string Config, string Cache, string Lock) w, string phase)
{
    var binary = Run(w.Dir, w.Cache, ["run", "--project", w.Project, "-c", "Release", "--no-restore", "--",
        Path.Combine(w.Dir, "wire-oracle.json"), ..packages.Select(pkg => pkg.DllSha)]);
    Need(binary.Exit == 0, "binary replay: " + binary.Output);
    var lines = binary.Output.Split('\n').Select(x => x.TrimEnd('\r')).ToArray();
    const string expected = "M15-WIRE-BINARY|assemblies=3|positiveVectors=12|cultures=3|positiveExecutions=36|decodeRefusals=43|encodeRefusals=6|expression=1/2|PASS";
    Need(lines.Count(x => x == expected) == 1, "binary aggregate marker");
    foreach (var pkg in packages)
        Need(lines.Count(x => x == "M15-WIRE-BINARY-LOADED|id=" + pkg.Id + "|sha256=" + pkg.DllSha + "|PASS") == 1, "loaded DLL marker");
    Console.WriteLine(binary.Output);
    Need(Sha(w.Lock) == lockHash, "lock drift after replay");
    Console.WriteLine("MATH-RS653-REPLAY|phase=" + phase + "|positiveExecutions=36|decodeRefusals=43|encodeRefusals=6|loadedDlls=3|PASS");
}
static string[] Errors(string output) => Regex.Matches(output, @"\berror\s+((?:NU|CS|MSB|NETSDK)\d+)\b", RegexOptions.CultureInvariant)
    .Select(match => match.Groups[1].Value).Distinct(StringComparer.Ordinal).ToArray();
var baseline = Workspace("candidate", complete, lockBytes);
var sdk = Run(baseline.Dir, baseline.Cache, "--version");
Need(sdk.Exit == 0 && sdk.Output.Trim() == "11.0.100", "SDK identity: " + sdk.Output);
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
Console.WriteLine("MATH-RS653-REFUSAL|case=missing-exact-transitive|codes=" + string.Join(",", missingCodes) + "|exit=" + missingResult.Exit + "|lockUnchanged=true|PASS");
var altered = JsonNode.Parse(lockBytes) ?? throw new InvalidDataException("missing lock");
altered["dependencies"]!["net11.0"]![core]!["contentHash"] = Convert.ToBase64String(new byte[64]);
var alteredBytes = System.Text.Encoding.UTF8.GetBytes(altered.ToJsonString());
var alteredCase = Workspace("changed-hash", complete, alteredBytes);
var alteredResult = Restore(alteredCase, complete);
var alteredCodes = Errors(alteredResult.Output);
Need(alteredResult.Exit != 0 && alteredCodes.SequenceEqual(new[] { "NU1403" }, StringComparer.Ordinal) &&
    alteredResult.Output.Contains(core, StringComparison.OrdinalIgnoreCase) && Sha(alteredCase.Lock) == Hash(alteredBytes),
    "altered content hash refusal: " + alteredResult.Output);
Console.WriteLine("MATH-RS653-REFUSAL|case=changed-content-hash|code=NU1403|exit=" + alteredResult.Exit + "|lockUnchanged=true|PASS");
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
CheckShared();
Need(Sha(manifestPath) == manifestHash && Sha(Path.Combine(original, "consumer", "packages.lock.json")) == lockHash &&
    Sha(fixturePath) == fixtureHash && Sha(oraclePath) == oracleHash, "original manifest/lock/fixture/oracle preservation");
Console.WriteLine("MATH-RS653-VERIFY|sdk=11.0.100|packages=3|edges=3|binaryReplays=2|refusals=2|recoveries=1|freshCaches=4|audit=true|originalsUnchanged=true|sharedHistoricalUnchanged=true|rebuild=false|publication=false|PASS");
