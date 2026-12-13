#:property PublishAot=false
using System.Diagnostics;
using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;

if (args is not ["--check"]) throw new ArgumentException("Expected --check.");
const string core = "dw.quantities";
const string temporal = "dw.tools.math.temporal";
const string zones = "dw.tools.math.temporal.zones";
const string provider = "NodaTime";
const string providerVersion = "3.3.7";
const string providerArchiveHash = "19a0721939061e86911c01efb044a148d5ad40558fe46fe5fd02bf5baf81d243";
const string providerDllHash = "65ac20e37ed7c2dcd058588ffa36d50ad26ea22a25eb46c416f7b7a6021867ac";
const string providerContentHash = "4Rc3zup1sZqtlcgkWZOsjoVbhm+RkDvxrFDJfIxi7nr32ZgzVW+zCTBr827+KG/4r5owpchUjqx8tO4K2ZtpOw==";
const string retainedProvider = "build/artifacts/m14-rs854-zone-environment-e71148fd09e94ea485dd2d5584ab1063/windows/build/artifacts/environment-consumer/packages/nodatime/3.3.7/nodatime.3.3.7.nupkg";
const string fixture = "docs/engineering/fixtures/M14VersionedZonePackageConsumer.cs";
const string oracle = "docs/planning/evidence/m14-versioned-zone-oracles.json";
const string oracleGitBlob = "86d63124837daa00c047680810535877b335b29e";
const string contractOracle = "docs/planning/evidence/m14-versioned-zone-contract-limits-rs837.json";
const string contractOracleGitBlob = "f8fc205c81abd5d5da57366e966bdf0a23a70d56";
string[] order = [core, temporal, zones];
string[] all = [core, temporal, zones, provider];
var graph = new Dictionary<string, string[]>(StringComparer.Ordinal)
{
    [core] = [], [temporal] = [core], [zones] = [core, temporal, provider], [provider] = []
};
var sourceVersions = new Dictionary<string, string>(StringComparer.Ordinal)
{
    [core] = "0.2.0-preview.1", [temporal] = "0.1.0-preview.1", [zones] = "0.1.0-preview.1"
};
string[] Closure(string id)
{
    var closure = new HashSet<string>(StringComparer.Ordinal);
    void Visit(string node)
    {
        foreach (var dependency in graph[node])
            if (closure.Add(dependency)) Visit(dependency);
    }
    Visit(id);
    return all.Where(closure.Contains).ToArray();
}
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS855: " + detail);
}
static string Hash(string path)
{
    using var stream = File.OpenRead(path);
    return Convert.ToHexStringLower(SHA256.HashData(stream));
}
static string Field(XDocument doc, string key) => doc.Descendants(key).Single().Value;
static string ProjectPath(string id) => "src/projects/" + id + "/" + id + ".csproj";
static string Text(JsonElement row, string key) => row.GetProperty(key).GetString() ?? throw new InvalidDataException("Missing " + key);
var repository = Path.GetFullPath(".");
Need(Run(repository, null, "git", "rev-parse", "HEAD:" + oracle).Trim() == oracleGitBlob,
    "frozen oracle Git identity mismatch");
var fixtureSha = Hash(fixture);
var oracleSha = Hash(oracle);
Need(Run(repository, null, "git", "rev-parse", "HEAD:" + contractOracle).Trim() == contractOracleGitBlob,
    "frozen disposition Git identity mismatch");
var contractOracleSha = Hash(contractOracle);
var selectedSdk = Run(repository, null, "dotnet", "--version").Trim();
Need(Regex.IsMatch(selectedSdk, @"^11\.0\.1[0-9]{2}$", RegexOptions.CultureInvariant),
    "SDK outside the admitted stable 11.0.1xx feature band: " + selectedSdk);
var props = XDocument.Load("Directory.Build.props");
Need(Field(props, "TargetFramework") == "net11.0" && Field(props, "LangVersion") == "15.0", "source framework/language");
foreach (var id in order)
{
    var path = ProjectPath(id);
    var project = XDocument.Load(path);
    Need(Field(project, "PackageId") == id && Field(project, "AssemblyName") == id &&
        Field(project, "Version") == sourceVersions[id] && Field(project, "IsPackable") == "true" &&
        !project.Descendants("PackageVersion").Any(), "source identity: " + id);
    var packageRefs = project.Descendants("PackageReference").Select(x => (string?)x.Attribute("Include")).ToArray();
    Need(packageRefs.SequenceEqual(id == zones ? new string?[]{provider} : Array.Empty<string?>()), "source package graph: " + id);
    var refs = project.Descendants("ProjectReference").Select(x => Path.GetFullPath(Path.Combine(Path.GetDirectoryName(path)!,
        (string?)x.Attribute("Include") ?? throw new InvalidDataException("Missing reference")))).Order(StringComparer.Ordinal).ToArray();
    Need(refs.SequenceEqual(graph[id].Where(x => x != provider).Select(x => Path.GetFullPath(ProjectPath(x))).Order(StringComparer.Ordinal), StringComparer.Ordinal), "source graph: " + id);
}
Need(File.Exists(retainedProvider) && new FileInfo(retainedProvider).Length == 810390 && Hash(retainedProvider) == providerArchiveHash,
    "missing or altered RS854 retained provider archive");
var central = XDocument.Load("Directory.Packages.props").Descendants("PackageVersion").Single(x => (string?)x.Attribute("Include") == provider);
Need((string?)central.Attribute("Version") == "[3.3.7]", "source provider pin differs");
var shared = Environment.GetEnvironmentVariable("NUGET_LOCAL");
Need(!string.IsNullOrWhiteSpace(shared) && Path.IsPathFullyQualified(shared) && Directory.Exists(shared), "existing absolute NUGET_LOCAL required");
Need((File.GetAttributes(shared!) & FileAttributes.ReparsePoint) == 0, "redirected shared feed");
var scan = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = false, AttributesToSkip = FileAttributes.ReparsePoint };
string[] Archives(string dir) => Directory.Exists(dir) ? Directory.EnumerateFiles(dir, "*.nupkg", scan).ToArray() : [];
Dictionary<string, string> SharedSnapshot() => Archives(shared!).Where(path => order.Any(id =>
    Path.GetFileName(path).StartsWith(id + ".", StringComparison.OrdinalIgnoreCase))).ToDictionary(path => path, Hash, StringComparer.OrdinalIgnoreCase);
var sharedBefore = SharedSnapshot();
var day = DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
var datePrefix = "20260." + day + ".";
var occupied = new HashSet<string>(StringComparer.Ordinal);
foreach (var path in Archives(shared!).Concat(Archives("build/artifacts")).Concat(Archives("publish")))
{
    var match = Regex.Match(Path.GetFileName(path), @"\.(20260\.\d{8}\.\d{4}-rs855)\.nupkg$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    if (match.Success) occupied.Add(match.Groups[1].Value);
}
var versions = new Dictionary<string, string>(StringComparer.Ordinal);
foreach (var id in order)
{
    var version = Enumerable.Range(1001, 999).Select(n => datePrefix + n.ToString(CultureInfo.InvariantCulture) + "-rs855").FirstOrDefault(v => !occupied.Contains(v))
        ?? throw new InvalidDataException("No available calendar ordinal.");
    occupied.Add(version);
    versions.Add(id, version);
}
versions.Add(provider, providerVersion);
var root = Path.GetFullPath(Path.Combine("build", "artifacts", "m14-rs855-" + Guid.NewGuid().ToString("N")));
var producer = Path.Combine(root, "producer");
var feed = Path.Combine(root, "feed");
var consumer = Path.Combine(root, "consumer");
Directory.CreateDirectory(producer);
Directory.CreateDirectory(feed);
Directory.CreateDirectory(consumer);
string Archive(string directory, string id) => Path.Combine(directory, id.ToLowerInvariant() + "." + versions[id] + ".nupkg");
File.Copy(retainedProvider, Archive(feed, provider));
Need(Hash(Archive(feed, provider)) == providerArchiveHash, "provider feed copy differs");
void NoSharedCollision()
{
    var names = Archives(shared!).Select(Path.GetFileName).ToHashSet(StringComparer.OrdinalIgnoreCase);
    Need(order.All(id => !names.Contains(Path.GetFileName(Archive(feed, id)))), "candidate identity already exists in shared feed");
}
NoSharedCollision();
var tracked = Run(repository, null, "git", ["ls-files", "--", ..order.Select(id => "src/projects/" + id)])
    .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
    .Where(x => !x.EndsWith("/packages.lock.json", StringComparison.Ordinal)).ToArray();
Need(order.All(id => tracked.Contains(ProjectPath(id), StringComparer.Ordinal)), "incomplete tracked source");
var protectedFiles = tracked.Concat(order.Select(id => "src/projects/" + id + "/packages.lock.json"))
    .Concat(new[] { "global.json", "Directory.Build.props", "Directory.Packages.props", "NuGet.config", fixture, oracle, contractOracle })
    .Distinct(StringComparer.Ordinal).ToDictionary(x => x, Hash, StringComparer.Ordinal);
foreach (var path in tracked)
{
    var dest = Path.Combine(producer, path);
    Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
    File.Copy(path, dest);
    Need(Hash(dest) == protectedFiles[path], "source copy mismatch: " + path);
}
string Configure(string dir)
{
    File.Copy("global.json", Path.Combine(dir, "global.json"));
    File.Copy("Directory.Build.props", Path.Combine(dir, "Directory.Build.props"));
    File.WriteAllText(Path.Combine(dir, "Directory.Build.targets"), "<Project />");
    File.WriteAllText(Path.Combine(dir, "Directory.Packages.props"), "<Project><PropertyGroup><ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally></PropertyGroup></Project>");
    var configPath = Path.Combine(dir, "NuGet.config");
    new XDocument(new XElement("configuration",
        new XElement("packageSources", new XElement("clear"), new XElement("add", new XAttribute("key", "candidate"), new XAttribute("value", feed))),
        new XElement("fallbackPackageFolders", new XElement("clear")),
        new XElement("auditSources", new XElement("clear"), new XElement("add", new XAttribute("key", "nuget.org"), new XAttribute("value", "https://api.nuget.org/v3/index.json"), new XAttribute("protocolVersion", "3"))))).Save(configPath);
    Need(Run(dir, null, "dotnet", "--version").Trim() == selectedSdk, "isolated SDK differs from selected " + selectedSdk);
    return configPath;
}
var config = Configure(producer);
var consumerConfig = Configure(consumer);
var archiveHashes = new Dictionary<string, string>(StringComparer.Ordinal);
var dllHashes = new Dictionary<string, string>(StringComparer.Ordinal);
var lockHashes = new Dictionary<string, string>(StringComparer.Ordinal);
var projectHashes = new Dictionary<string, string>(StringComparer.Ordinal);
var contentHashes = new Dictionary<string, string>(StringComparer.Ordinal);
archiveHashes.Add(provider, providerArchiveHash);
dllHashes.Add(provider, providerDllHash);
contentHashes.Add(provider, providerContentHash);
static bool Exact(string? range, string version) => range == "[" + version + "]" || range == "[" + version + ", " + version + "]";
string[] RestoreArgs(string project, string configPath, string cache) =>
    ["restore", project, "--configfile", configPath, "--source", feed, "--packages", cache, "--use-lock-file", "--no-http-cache",
     "-p:NuGetAudit=true", "-p:NuGetAuditMode=all", "-p:NuGetAuditLevel=low", "-warnaserror"];
void VerifyLock(string path, string cache, string[] closure, string[] direct)
{
    using var doc = JsonDocument.Parse(File.ReadAllBytes(path));
    var targets = doc.RootElement.GetProperty("dependencies");
    Need(targets.EnumerateObject().Count() == 1, "unexpected lock targets");
    var rows = targets.GetProperty("net11.0").EnumerateObject().ToArray();
    Need(closure.ToHashSet(StringComparer.Ordinal).SetEquals(rows.Select(x => x.Name)), "exact locked closure differs");
    foreach (var row in rows)
    {
        var id = row.Name;
        var version = versions[id];
        Need(Text(row.Value, "resolved") == version && Text(row.Value, "type") == (direct.Contains(id, StringComparer.Ordinal) ? "Direct" : "Transitive"),
            "locked identity: " + id);
        var deps = row.Value.TryGetProperty("dependencies", out var depObject) ? depObject.EnumerateObject().ToArray() : [];
        Need(graph[id].ToHashSet(StringComparer.Ordinal).SetEquals(deps.Select(x => x.Name)) &&
            deps.All(x => Exact(x.Value.GetString(), versions[x.Name])), "locked dependency pins: " + id);
        var folder = Path.Combine(cache, id.ToLowerInvariant(), version);
        var cached = Archive(folder, id);
        Need(Hash(cached) == archiveHashes[id] && Hash(Path.Combine(folder, "lib", id == provider ? "net8.0" : "net11.0", id + ".dll")) == dllHashes[id], "cached archive/DLL: " + id);
        using var cacheMetadata = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(folder, ".nupkg.metadata")));
        var content = Text(cacheMetadata.RootElement, "contentHash");
        if (id == provider) Need(content == providerContentHash, "exact signed provider content hash");
        Need(content == Text(row.Value, "contentHash"), "NuGet content hash: " + id);
        if (contentHashes.TryGetValue(id, out var previous)) Need(previous == content, "content hash replay: " + id);
        else contentHashes.Add(id, content);
    }
}
string LockedRestore(string dir, string project, string configPath, string name, string[] closure, string[] direct)
{
    var firstCache = Path.Combine(root, "cache", name, "initial");
    var secondCache = Path.Combine(root, "cache", name, "locked");
    var lockPath = Path.Combine(dir, "packages.lock.json");
    Run(dir, firstCache, "dotnet", RestoreArgs(project, configPath, firstCache));
    var lockSha = Hash(lockPath);
    VerifyLock(lockPath, firstCache, closure, direct);
    Run(dir, secondCache, "dotnet", [.. RestoreArgs(project, configPath, secondCache), "--locked-mode", "--force"]);
    Need(Hash(lockPath) == lockSha, "lock changed: " + name);
    VerifyLock(lockPath, secondCache, closure, direct);
    lockHashes.Add(name, lockSha);
    Console.WriteLine("MATH-RS855-LOCK|id=" + name + "|packages=" + closure.Length + "|sha256=" + lockSha + "|freshCaches=2|audit=true|PASS");
    return secondCache;
}
foreach (var id in order)
{
    var original = ProjectPath(id);
    var project = Path.Combine(producer, original);
    var doc = XDocument.Load(project);
    doc.Descendants("Version").Single().AddAfterSelf(new XElement("PackageVersion", versions[id]));
    foreach(var reference in doc.Descendants("PackageReference"))
    {
        Need(id == zones && (string?)reference.Attribute("Include") == provider, "unexpected external dependency");
        reference.SetAttributeValue("Version", "[" + providerVersion + "]");
    }
    foreach (var reference in doc.Descendants("ProjectReference").ToArray())
    {
        var dependency = order.Single(candidate => Path.GetFullPath(ProjectPath(candidate)) ==
            Path.GetFullPath(Path.Combine(Path.GetDirectoryName(original)!, (string?)reference.Attribute("Include") ?? throw new InvalidDataException("Missing reference"))));
        reference.ReplaceWith(new XElement("PackageReference", new XAttribute("Include", dependency), new XAttribute("Version", "[" + versions[dependency] + "]")));
    }
    Need(!doc.Descendants("ProjectReference").Any(), "unconverted reference");
    doc.Save(project);
    projectHashes.Add(id, Hash(project));
    var dir = Path.GetDirectoryName(project)!;
    var cache = LockedRestore(dir, project, config, id, Closure(id), graph[id]);
    var archive = Archive(feed, id);
    Need(!File.Exists(archive), "candidate overwrite refused");
    NoSharedCollision();
    Run(dir, cache, "dotnet", "pack", project, "-c", "Release", "--no-restore", "--output", feed, "-warnaserror");
    using var zip = ZipFile.OpenRead(archive);
    using var descriptor = zip.Entries.Single(e => e.FullName == id + ".nuspec").Open();
    var xml = XDocument.Load(descriptor).Root ?? throw new InvalidDataException("missing nuspec");
    var ns = xml.Name.Namespace;
    var meta = xml.Element(ns + "metadata") ?? throw new InvalidDataException("missing metadata");
    Need(meta.Element(ns + "id")?.Value == id && meta.Element(ns + "version")?.Value == versions[id], "nuspec identity");
    var deps = meta.Descendants(ns + "dependency").ToArray();
    Need(graph[id].ToHashSet(StringComparer.Ordinal).SetEquals(deps.Select(x => (string?)x.Attribute("id") ?? "")) &&
        deps.Length == graph[id].Length && deps.All(x => Exact((string?)x.Attribute("version"), versions[(string)x.Attribute("id")!])), "nuspec exact graph");
    var binary = zip.Entries.Single(e => e.FullName.StartsWith("lib/", StringComparison.Ordinal) && e.FullName.EndsWith(".dll", StringComparison.Ordinal));
    Need(binary.FullName == "lib/net11.0/" + id + ".dll", "packed TFM");
    using var dll = binary.Open();
    var dllHash = Convert.ToHexStringLower(SHA256.HashData(dll));
    Need(dllHash == Hash(Path.Combine(producer, "build", "artifacts", "bin", id, "Release", "net11.0", id + ".dll")), "producer DLL differs");
    dllHashes.Add(id, dllHash);
    archiveHashes.Add(id, Hash(archive));
    Console.WriteLine("MATH-RS855-ARCHIVE|id=" + id + "|version=" + versions[id] + "|bytes=" + new FileInfo(archive).Length +
        "|tfm=net11.0|archiveSha256=" + archiveHashes[id] + "|dllSha256=" + dllHash + "|deps=" +
        string.Join(",", graph[id].Select(dep => dep + "@" + versions[dep])) + "|PASS");
}
var consumerProject = Path.Combine(consumer, "zone-consumer.csproj");
new XDocument(new XElement("Project", new XAttribute("Sdk", "Microsoft.NET.Sdk"),
    new XElement("PropertyGroup", new XElement("OutputType", "Exe"), new XElement("IsPackable", "false"),
        new XElement("ManagePackageVersionsCentrally", "false"), new XElement("RestorePackagesWithLockFile", "true"),
        new XElement("NuGetAudit", "true"), new XElement("NuGetAuditMode", "all")),
    new XElement("ItemGroup", new[] { zones }.Select(id =>
        new XElement("PackageReference", new XAttribute("Include", id),
            new XAttribute("Version", "[" + versions[id] + "]")))))).Save(consumerProject);
File.Copy(fixture, Path.Combine(consumer, "Program.cs"));
var oracleCopy = Path.Combine(consumer, "zone-oracle.json");
File.Copy(oracle, oracleCopy);
var contractOracleCopy = Path.Combine(consumer, "zone-contract-limits.json");
File.Copy(contractOracle, contractOracleCopy);
Need(Hash(Path.Combine(consumer, "Program.cs")) == fixtureSha && Hash(oracleCopy) == oracleSha && Hash(contractOracleCopy) == contractOracleSha, "consumer copy differs");
projectHashes.Add("consumer", Hash(consumerProject));
var consumerCache = LockedRestore(consumer, consumerProject, consumerConfig, "consumer", all, [zones]);
var output = Run(consumer, consumerCache, "dotnet", "run", "--project", consumerProject, "-c", "Release", "--no-restore", "--", "en-US");
Console.WriteLine(output);
var semantic = output.Split('\n').Select(x => x.Trim()).Where(x => x.StartsWith("MATH-RS855-SEMANTIC|", StringComparison.Ordinal)).ToArray();
string[] expected = [
    "MATH-RS855-SEMANTIC|id=E01|zone=Europe/Brussels|count=2|first=1729989000/1|firstOffset=7200|second=1729992600/1|secondOffset=3600|strictRefusal=true|PASS",
    "MATH-RS855-SEMANTIC|id=E02|rules=iana-tzdb-nzd:2026f:b17c31650e9163761b50645b4ab3806649deb24be55c790857fdd004b5611be3|mapping=49:2021a:03428be03201686ee7fceb73a8eda7c68f1dec81325ab53176fbf6d1c602bb76|raw=Europe/Madrid,Africa/Ceuta|alias=Asia/Katmandu|offset=20476|exact=1/1000000000|gap=0|refusals=InvalidOperationException,ArithmeticException,NotSupportedException,KeyNotFoundException|PASS",
    "MATH-RS855-SEMANTIC|id=E03|missingAuthorityRefused=true|unknownAuthorityRefused=true|PASS",
    "MATH-RS855-SEMANTIC|id=E04|namedZoneRequired=true|fixedOffsetDistinct=true|PASS"];
Need(semantic.SequenceEqual(expected, StringComparer.Ordinal), "package consumer literal semantic markers differ");
foreach (var id in all)
    Need(output.Split('\n').Count(line => line.TrimEnd('\r') == "MATH-RS855-LOADED|id=" + id + "|sha256=" + dllHashes[id] + "|PASS") == 1, "loaded DLL marker absent: " + id);
Need(Directory.GetFiles(feed, "*.nupkg").Length == all.Length && all.All(id => Hash(Archive(feed, id)) == archiveHashes[id]), "candidate archive drift");
Need(Hash(retainedProvider) == providerArchiveHash, "retained provider archive drift");
Need(protectedFiles.All(x => Hash(x.Key) == x.Value), "protected source changed");
NoSharedCollision();
var sharedAfter = SharedSnapshot();
Need(sharedBefore.Count == sharedAfter.Count && sharedBefore.All(x => sharedAfter.TryGetValue(x.Key, out var actual) && actual == x.Value), "shared feed archive drift");
var consumerLock = Path.Combine(consumer, "packages.lock.json");
Need(Hash(consumerLock) == lockHashes["consumer"], "consumer lock drift");
var manifest = Path.Combine(root, "candidate-identities.json");
var identities = new
{
    schemaVersion = 1, runId = "RS855", sdk = selectedSdk, tfm = "net11.0", creationDate = day,
    versions, graph, ordered = order, external = new[]{provider}, archiveHashes, dllHashes, contentHashes, lockHashes, projectHashes,
    archiveBytes = all.ToDictionary(id => id, id => new FileInfo(Archive(feed, id)).Length, StringComparer.Ordinal),
    sourceIdentities = protectedFiles, fixtureSha256 = fixtureSha, oracleSha256 = oracleSha, oracleGitBlob, contractOracleSha256 = contractOracleSha, contractOracleGitBlob, sourceVersions,
    consumerLockBase64 = Convert.ToBase64String(File.ReadAllBytes(consumerLock)), audit = true, publication = false, reservation = false
};
File.WriteAllText(manifest, JsonSerializer.Serialize(identities, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine("MATH-RS855-IDENTITIES|path=" + manifest + "|sha256=" + Hash(manifest) + "|bytes=" + new FileInfo(manifest).Length + "|PASS");
Console.WriteLine("MATH-RS855-CANDIDATES|root=" + root + "|sdk=" + selectedSdk + "|tfm=net11.0|mathPackages=3|providerPackages=1|edges=4|lockedRestore=PASS|audit=true|consumer=PASS|sharedFeedUnchanged=true|publication=false|reservation=false|PASS");

static string Run(string dir, string? cache, string command, params string[] arguments)
{
    var info = new ProcessStartInfo(command) { WorkingDirectory = dir, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true };
    if (cache is not null)
    {
        info.Environment["NUGET_PACKAGES"] = cache;
        info.Environment["NUGET_HTTP_CACHE_PATH"] = Path.Combine(cache, "http-cache");
    }
    foreach (var argument in arguments) info.ArgumentList.Add(argument);
    using var process = Process.Start(info) ?? throw new InvalidOperationException(command + " unavailable");
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    if (!process.WaitForExit(240000)) { process.Kill(entireProcessTree: true); throw new TimeoutException(command + " " + arguments[0]); }
    var result = stdout.GetAwaiter().GetResult();
    var errors = stderr.GetAwaiter().GetResult();
    if (process.ExitCode != 0) throw new InvalidDataException(command + " failed: " + string.Join(" ", arguments) + "\n" + result + "\n" + errors);
    if (!string.IsNullOrWhiteSpace(errors)) Console.WriteLine(errors);
    return result;
}
