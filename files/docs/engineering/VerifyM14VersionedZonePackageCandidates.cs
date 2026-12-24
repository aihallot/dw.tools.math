#:property PublishAot=false
using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Xml.Linq;

if (args is not ["--check"]) throw new ArgumentException("Expected --check.");
const string originalRoot = "build/artifacts/m14-rs855-e380129a28014f2f86740a89ff041c37";
const string fixturePath = "docs/engineering/fixtures/M14VersionedZonePackageConsumer.cs";
const string oraclePath = "docs/planning/evidence/m14-versioned-zone-oracles.json";
const string oracleGitBlob = "86d63124837daa00c047680810535877b335b29e";
const string contractOraclePath = "docs/planning/evidence/m14-versioned-zone-contract-limits-rs837.json";
const string contractOracleGitBlob = "f8fc205c81abd5d5da57366e966bdf0a23a70d56";
const string producerSdk = "11.0.101";
const string manifestHash = "dd6019c33b5afda08bf9b83d1928a59f27e09b8002a8ed625673baba671b94f6";
const string lockHash = "ac86ceefeae3cf07e812aef12eaa751ebd4212da6402ed20008cdba49c859192";
const string core = "dw.quantities";
const string temporal = "dw.tools.math.temporal";
const string zones = "dw.tools.math.temporal.zones";
const string provider = "NodaTime";
const string providerContentHash = "4Rc3zup1sZqtlcgkWZOsjoVbhm+RkDvxrFDJfIxi7nr32ZgzVW+zCTBr827+KG/4r5owpchUjqx8tO4K2ZtpOw==";
string[] direct = [zones];
var packages = new (string Id, string Version, int Bytes, string ArchiveSha, string DllSha, string[] Dependencies)[]
{
    (core, "20260.20261213.1001-rs855", 32985, "426b7427d361a63e98ca09a94a744698ff775ac8b81b16ced882f843d614a415", "a1380868b2ce162e13f9d5d20dcc77c372df0835a0d7bef846018277a7cf0b45", []),
    (temporal, "20260.20261213.1002-rs855", 16567, "d61fdfe92a292f734797010f5c5bdb86b9d6c2b0549f875da65adebf3d28d543", "d9a7bcadbddc7a2d6d98b98fdf19f6aa0a396f7a6276dfe6b27a9e9f8af0f8ed", [core]),
    (zones, "20260.20261213.1003-rs855", 15757, "5cd182c376937b05b9956ba6150acb9239a429cc9ef499f93cd32f031b79abc0", "86bb4d59bee327fb4433c23c5f6bd4635da4e3a42c64c34feb43f5159b69291b", [core, temporal, provider]),
    (provider, "3.3.7", 810390, "19a0721939061e86911c01efb044a148d5ad40558fe46fe5fd02bf5baf81d243", "65ac20e37ed7c2dcd058588ffa36d50ad26ea22a25eb46c416f7b7a6021867ac", [])
};
var lockHashes = new Dictionary<string, string>(StringComparer.Ordinal)
{
    [core] = "cede08d375a6b412b026cd3a06c711daa6808045098246abac7657674971ecb9",
    [temporal] = "4253ac71b4bc64e0384b2cbf3b85ad8562b29209d72e815abf9e8812e43b66f7",
    [zones] = "83885aa05286bd6229b12f6def0919e323778bdc10b93087f28f01f0e596d74c",
    ["consumer"] = "ac86ceefeae3cf07e812aef12eaa751ebd4212da6402ed20008cdba49c859192"
};
static bool Exact(string? range, string version) => range == "[" + version + "]" || range == "[" + version + ", " + version + "]";
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS856: " + detail);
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
static string Leaf(string id, string version) => id.ToLowerInvariant() + "." + version + ".nupkg";
var original = Path.GetFullPath(originalRoot);
OrdinaryDirectory(original);
var originalFeed = Path.Combine(original, "feed");
OrdinaryDirectory(originalFeed);
var manifestPath = Path.Combine(original, "candidate-identities.json");
OrdinaryFile(manifestPath);
var manifestBytes = File.ReadAllBytes(manifestPath);
Need(manifestBytes.Length == 20339 && Hash(manifestBytes) == manifestHash, "original manifest identity");
using var document = JsonDocument.Parse(manifestBytes);
var authority = document.RootElement;
Need(Text(authority, "runId") == "RS855" && Text(authority, "sdk") == producerSdk && Text(authority, "tfm") == "net11.0" &&
    authority.GetProperty("audit").GetBoolean() && !authority.GetProperty("publication").GetBoolean() &&
    !authority.GetProperty("reservation").GetBoolean() && Text(authority, "oracleGitBlob") == oracleGitBlob && Text(authority, "contractOracleGitBlob") == contractOracleGitBlob, "manifest identity");
var fixtureHash = Text(authority, "fixtureSha256");
var oracleHash = Text(authority, "oracleSha256");
var contractOracleHash = Text(authority, "contractOracleSha256");
Need(fixtureHash.Length == 64 && oracleHash.Length == 64 && contractOracleHash.Length == 64 &&
    Sha(fixturePath) == fixtureHash && Sha(oraclePath) == oracleHash && Sha(contractOraclePath) == contractOracleHash,
    "frozen fixture and two oracle identities");
Need(Sha(Path.Combine(original, "consumer", "Program.cs")) == fixtureHash &&
    Sha(Path.Combine(original, "consumer", "zone-oracle.json")) == oracleHash &&
    Sha(Path.Combine(original, "consumer", "zone-contract-limits.json")) == contractOracleHash,
    "retained original consumer inputs");
string[] ids = packages.Select(x => x.Id).ToArray();
var versions = authority.GetProperty("versions");
var graph = authority.GetProperty("graph");
var contentHashes = authority.GetProperty("contentHashes");
foreach (var key in new[] { "versions", "graph", "archiveHashes", "dllHashes", "archiveBytes", "contentHashes" })
    Need(authority.GetProperty(key).EnumerateObject().Select(x => x.Name).ToHashSet(StringComparer.Ordinal).SetEquals(ids), "manifest roster: " + key);
Need(authority.GetProperty("ordered").EnumerateArray().Select(x => x.GetString()).SequenceEqual(new[]{core, temporal, zones}), "manifest dependency order");
Need(authority.GetProperty("external").EnumerateArray().Select(x => x.GetString()).SequenceEqual(new[]{provider}) && Text(contentHashes, provider) == providerContentHash, "external provider authority");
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
    var projectFile = Path.Combine(folder, item.Key == "consumer" ? "zone-consumer.csproj" : item.Key + ".csproj");
    var lockFile = Path.Combine(folder, "packages.lock.json");
    OrdinaryFile(projectFile); OrdinaryFile(lockFile);
    Need(Text(retainedLocks, item.Key) == item.Value && Sha(lockFile) == item.Value &&
        Sha(projectFile) == Text(projectHashes, item.Key), "retained project/lock: " + item.Key);
}
var sourceRows = authority.GetProperty("sourceIdentities").EnumerateObject().ToArray();
Need(sourceRows.Any(x => x.Name == fixturePath && x.Value.GetString() == fixtureHash) &&
    sourceRows.Any(x => x.Name == oraclePath && x.Value.GetString() == oracleHash) &&
    sourceRows.Any(x => x.Name == contractOraclePath && x.Value.GetString() == contractOracleHash), "fixture/oracle source identity roster");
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
var retainedConsumerProject = XDocument.Load(Path.Combine(original, "consumer", "zone-consumer.csproj"));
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
        deps.All(x => Exact(x.Value.GetString(), Text(versions, x.Name))), "exact lock dependencies: " + pkg.Id);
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
    Need(packages.Where(pkg => pkg.Id != provider).All(pkg => !names.Contains(Leaf(pkg.Id, pkg.Version))), "unexpected diagnostic candidate publication");
    return archives.Where(path => ids.Any(id => Path.GetFileName(path).StartsWith(id + ".", StringComparison.OrdinalIgnoreCase)))
        .ToDictionary(path => path, Sha, StringComparer.OrdinalIgnoreCase);
}
var sharedBefore = SharedSnapshot();
var root = Path.GetFullPath(Path.Combine("build", "artifacts", "m14-rs856-" + Guid.NewGuid().ToString("N")));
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
    if (pkg.Id == provider)
    {
        var group = meta.Descendants(ns + "group").Single(x => (string?)x.Attribute("targetFramework") == "net8.0");
        Need(!group.Elements(ns + "dependency").Any(), "selected provider net8 dependency group");
        Need(archive.Entries.Any(e => e.FullName == ".signature.p7s"), "retained provider signature entry");
    }
    else
    {
        var deps = meta.Descendants(ns + "dependency").ToArray();
        Need(deps.Length == pkg.Dependencies.Length && deps.Select(x => (string?)x.Attribute("id") ?? "").ToHashSet(StringComparer.Ordinal).SetEquals(pkg.Dependencies) &&
            deps.All(x => Exact((string?)x.Attribute("version"), Text(versions, (string)x.Attribute("id")!))), "nuspec dependencies: " + pkg.Id);
    }
    var tfm = pkg.Id == provider ? "net8.0" : "net11.0";
    var binary = archive.Entries.Single(e => e.FullName == "lib/" + tfm + "/" + pkg.Id + ".dll");
    using var dll = binary.Open();
    Need(Convert.ToHexStringLower(SHA256.HashData(dll)) == pkg.DllSha, "embedded DLL identity");
    File.WriteAllBytes(Path.Combine(complete, Leaf(pkg.Id, pkg.Version)), bytes);
    if (pkg.Id != provider) File.WriteAllBytes(Path.Combine(missing, Leaf(pkg.Id, pkg.Version)), bytes);
    Console.WriteLine("MATH-RS856-READBACK|id=" + pkg.Id + "|version=" + pkg.Version + "|archiveSha256=" + pkg.ArchiveSha + "|dllSha256=" + pkg.DllSha + "|PASS");
}
Need(Directory.GetFiles(complete, "*.nupkg").Length == packages.Length && Directory.GetFiles(missing, "*.nupkg").Length == packages.Length - 1, "isolated snapshots");
Console.WriteLine("MATH-RS856-MANIFEST|sha256=" + manifestHash + "|sourceInputs=" + sourceRows.Length + "|retainedProjects=4|retainedLocks=4|PASS");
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
(string Dir, string Project, string Config, string Cache, string Lock) Workspace(string name, string feed, byte[] initialLock)
{
    var dir = Path.Combine(root, name);
    Directory.CreateDirectory(dir);
    var project = Path.Combine(dir, "consumer.csproj");
    File.Copy(Path.Combine(original, "consumer", "zone-consumer.csproj"), project);
    Need(Sha(project) == Text(projectHashes, "consumer"), "exact retained consumer project copy");
    var config = Path.Combine(dir, "NuGet.config");
    new XDocument(new XElement("configuration",
        new XElement("packageSources", new XElement("clear"), new XElement("add", new XAttribute("key", "snapshot"), new XAttribute("value", feed))),
        new XElement("fallbackPackageFolders", new XElement("clear")),
        new XElement("auditSources", new XElement("clear"), new XElement("add", new XAttribute("key", "nuget.org"), new XAttribute("value", "https://api.nuget.org/v3/index.json"), new XAttribute("protocolVersion", "3"))))).Save(config);
    var lockPath = Path.Combine(dir, "packages.lock.json");
    File.WriteAllBytes(lockPath, initialLock);
    File.Copy(fixturePath, Path.Combine(dir, "Program.cs"));
    File.Copy(oraclePath, Path.Combine(dir, "zone-oracle.json"));
    File.Copy(contractOraclePath, Path.Combine(dir, "zone-contract-limits.json"));
    Need(Sha(Path.Combine(dir, "Program.cs")) == fixtureHash && Sha(Path.Combine(dir, "zone-oracle.json")) == oracleHash &&
        Sha(Path.Combine(dir, "zone-contract-limits.json")) == contractOracleHash, "frozen consumer copies");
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
        var folder = Path.Combine(w.Cache, pkg.Id.ToLowerInvariant(), pkg.Version);
        var cached = Path.Combine(folder, Leaf(pkg.Id, pkg.Version));
        Need(Sha(cached) == pkg.ArchiveSha && Sha(Path.Combine(folder, "lib", pkg.Id == provider ? "net8.0" : "net11.0", pkg.Id + ".dll")) == pkg.DllSha &&
            Text(JsonDocument.Parse(File.ReadAllBytes(Path.Combine(folder, ".nupkg.metadata"))).RootElement, "contentHash") == Text(contentHashes, pkg.Id), "restored exact archive/DLL/content hash: " + pkg.Id);
    }
    Console.WriteLine("MATH-RS856-LOCK|phase=" + phase + "|packages=4|sha256=" + lockHash + "|PASS");
}
void Replay((string Dir, string Project, string Config, string Cache, string Lock) w, string phase)
{
    var binary = Run(w.Dir, w.Cache, "run", "--project", w.Project, "-c", "Release", "--no-restore", "--", "en-US");
    Need(binary.Exit == 0, "package replay: " + binary.Output);
    var lines = binary.Output.Split('\n').Select(x => x.TrimEnd('\r')).ToArray();
    string[] expected = [
        "MATH-RS855-SEMANTIC|id=E01|zone=Europe/Brussels|count=2|first=1729989000/1|firstOffset=7200|second=1729992600/1|secondOffset=3600|strictRefusal=true|PASS",
        "MATH-RS855-SEMANTIC|id=E02|rules=iana-tzdb-nzd:2026f:b17c31650e9163761b50645b4ab3806649deb24be55c790857fdd004b5611be3|mapping=49:2021a:03428be03201686ee7fceb73a8eda7c68f1dec81325ab53176fbf6d1c602bb76|raw=Europe/Madrid,Africa/Ceuta|alias=Asia/Katmandu|offset=20476|exact=1/1000000000|gap=0|refusals=InvalidOperationException,ArithmeticException,NotSupportedException,KeyNotFoundException|PASS",
        "MATH-RS855-SEMANTIC|id=E03|missingAuthorityRefused=true|unknownAuthorityRefused=true|PASS",
        "MATH-RS855-SEMANTIC|id=E04|namedZoneRequired=true|fixedOffsetDistinct=true|PASS"];
    Need(lines.Where(x => x.StartsWith("MATH-RS855-SEMANTIC|", StringComparison.Ordinal)).SequenceEqual(expected, StringComparer.Ordinal), "literal semantic markers");
    foreach (var pkg in packages)
        Need(lines.Count(x => x == "MATH-RS855-LOADED|id=" + pkg.Id + "|sha256=" + pkg.DllSha + "|PASS") == 1, "loaded DLL marker");
    Console.WriteLine(binary.Output);
    Need(Sha(w.Lock) == lockHash, "lock drift after replay");
    Console.WriteLine("MATH-RS856-REPLAY|phase=" + phase + "|semanticRows=4|loadedDlls=4|PASS");
}
static string[] Errors(string output) => Regex.Matches(output, @"\berror\s+((?:NU|CS|MSB|NETSDK)\d+)\b", RegexOptions.CultureInvariant)
    .Select(match => match.Groups[1].Value).Distinct(StringComparer.Ordinal).ToArray();
var baseline = Workspace("candidate", complete, lockBytes);
var restored = Restore(baseline, complete);
Need(restored.Exit == 0, "candidate locked restore: " + restored.Output);
VerifyRecovered(baseline, "candidate");
Replay(baseline, "candidate");
var missingCase = Workspace("missing-provider", missing, lockBytes);
var missingResult = Restore(missingCase, missing);
var missingCodes = Errors(missingResult.Output);
Need(missingResult.Exit != 0 && missingCodes.Length > 0 && missingCodes.All(x => x is "NU1101" or "NU1102") &&
    missingResult.Output.Contains(provider, StringComparison.OrdinalIgnoreCase) && Sha(missingCase.Lock) == lockHash,
    "missing exact provider refusal: " + missingResult.Output);
Console.WriteLine("MATH-RS856-REFUSAL|case=missing-exact-transitive|codes=" + string.Join(",", missingCodes) + "|exit=" + missingResult.Exit + "|lockUnchanged=true|PASS");
var altered = JsonNode.Parse(lockBytes) ?? throw new InvalidDataException("missing lock");
altered["dependencies"]!["net11.0"]![provider]!["contentHash"] = Convert.ToBase64String(new byte[64]);
var alteredBytes = System.Text.Encoding.UTF8.GetBytes(altered.ToJsonString());
var alteredCase = Workspace("changed-hash", complete, alteredBytes);
var alteredResult = Restore(alteredCase, complete);
var alteredCodes = Errors(alteredResult.Output);
Need(alteredResult.Exit != 0 && alteredCodes.SequenceEqual(new[] { "NU1403" }, StringComparer.Ordinal) &&
    alteredResult.Output.Contains(provider, StringComparison.OrdinalIgnoreCase) && Sha(alteredCase.Lock) == Hash(alteredBytes),
    "altered content hash refusal: " + alteredResult.Output);
Console.WriteLine("MATH-RS856-REFUSAL|case=changed-content-hash|code=NU1403|exit=" + alteredResult.Exit + "|lockUnchanged=true|PASS");
var recovery = Workspace("recovery", complete, lockBytes);
var recovered = Restore(recovery, complete);
Need(recovered.Exit == 0, "same exact lock recovery: " + recovered.Output);
VerifyRecovered(recovery, "recovery");
Replay(recovery, "recovery");
foreach (var pkg in packages)
{
    var leaf = Leaf(pkg.Id, pkg.Version);
    Need(Sha(Path.Combine(originalFeed, leaf)) == pkg.ArchiveSha && Sha(Path.Combine(complete, leaf)) == pkg.ArchiveSha, "candidate preservation");
    if (pkg.Id != provider) Need(Sha(Path.Combine(missing, leaf)) == pkg.ArchiveSha, "missing snapshot preservation");
}
foreach (var item in lockHashes)
{
    var retainedFolder = item.Key == "consumer" ? Path.Combine(original, "consumer") : Path.Combine(original, "producer", "src", "projects", item.Key);
    var retainedProject = Path.Combine(retainedFolder, item.Key == "consumer" ? "zone-consumer.csproj" : item.Key + ".csproj");
    Need(Sha(Path.Combine(retainedFolder, "packages.lock.json")) == item.Value &&
        Sha(retainedProject) == Text(projectHashes, item.Key), "final retained project/lock preservation: " + item.Key);
}
foreach (var input in sourceRows)
    Need(Sha(Path.Combine(repository, input.Name)) == input.Value.GetString(), "final protected source identity: " + input.Name);
var sharedAfter = SharedSnapshot();
Need(sharedBefore.Count == sharedAfter.Count && sharedBefore.All(x => sharedAfter.TryGetValue(x.Key, out var actual) && actual == x.Value),
    "selected shared archive preservation");
Need(Sha(manifestPath) == manifestHash && Sha(Path.Combine(original, "consumer", "packages.lock.json")) == lockHash &&
    Sha(fixturePath) == fixtureHash && Sha(oraclePath) == oracleHash && Sha(contractOraclePath) == contractOracleHash &&
    Sha(Path.Combine(original, "consumer", "Program.cs")) == fixtureHash &&
    Sha(Path.Combine(original, "consumer", "zone-oracle.json")) == oracleHash &&
    Sha(Path.Combine(original, "consumer", "zone-contract-limits.json")) == contractOracleHash, "original manifest/lock/fixture/oracle preservation");
Console.WriteLine("MATH-RS856-VERIFY|sdk=" + replaySdk + "|producerSdk=" + producerSdk + "|mathPackages=3|providerPackages=1|edges=4|binaryReplays=2|refusals=2|recoveries=1|freshCaches=4|audit=true|originalsUnchanged=true|sharedFeedUnchanged=true|rebuild=false|publication=false|reservation=false|PASS");
