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
const string scientific = "dw.tools.math.scientific";
const string fixture = "docs/engineering/fixtures/M16ThermalOpticalAcousticBinaryConsumer.cs";
const string oracle = "docs/planning/evidence/m16-thermal-optical-acoustic-reference-oracles-rs721.json";
const string oracleGitBlob = "87ef6edfd281fc62f4efa9d6dabfbe6505513ae3";
const string remainingOracle = "docs/planning/evidence/m16-snell-numerical-contract-oracles-rs728.json";
const string remainingOracleGitBlob = "431d3b29e6db424e1c210c1450a5e381c2b39d3e";
const string levelOracle = "docs/planning/evidence/m16-sound-intensity-level-contract-oracles-rs730.json";
const string levelOracleGitBlob = "cbf563873a48eff763c1377dd5ed7729303fd0f2";
string[] order = [core, scientific];
var graph = new Dictionary<string, string[]>(StringComparer.Ordinal)
{
    [core] = [], [scientific] = [core]
};
var sourceVersions = new Dictionary<string, string>(StringComparer.Ordinal)
{
    [core] = "0.2.0-preview.1", [scientific] = "1.1.0-preview.14"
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
    return order.Where(closure.Contains).ToArray();
}
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS738: " + detail);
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
Need(Run(repository, null, "git", "rev-parse", "HEAD:" + remainingOracle).Trim() == remainingOracleGitBlob,
    "Snell frozen oracle Git identity mismatch");
var remainingOracleSha = Hash(remainingOracle);
Need(Run(repository, null, "git", "rev-parse", "HEAD:" + levelOracle).Trim() == levelOracleGitBlob,
    "sound-level frozen oracle Git identity mismatch");
var levelOracleSha = Hash(levelOracle);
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
        !project.Descendants("PackageReference").Any() && !project.Descendants("PackageVersion").Any(), "source identity: " + id);
    var refs = project.Descendants("ProjectReference").Select(x => Path.GetFullPath(Path.Combine(Path.GetDirectoryName(path)!,
        (string?)x.Attribute("Include") ?? throw new InvalidDataException("Missing reference")))).Order(StringComparer.Ordinal).ToArray();
    Need(refs.SequenceEqual(graph[id].Select(x => Path.GetFullPath(ProjectPath(x))).Order(StringComparer.Ordinal), StringComparer.Ordinal), "source graph: " + id);
}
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
    var match = Regex.Match(Path.GetFileName(path), @"\.(20260\.\d{8}\.\d{4}-rs738)\.nupkg$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    if (match.Success) occupied.Add(match.Groups[1].Value);
}
var versions = new Dictionary<string, string>(StringComparer.Ordinal);
foreach (var id in order)
{
    var version = Enumerable.Range(1001, 999).Select(n => datePrefix + n.ToString(CultureInfo.InvariantCulture) + "-rs738").FirstOrDefault(v => !occupied.Contains(v))
        ?? throw new InvalidDataException("No available calendar ordinal.");
    occupied.Add(version);
    versions.Add(id, version);
}
var root = Path.GetFullPath(Path.Combine("build", "artifacts", "m16-rs738-" + Guid.NewGuid().ToString("N")));
var producer = Path.Combine(root, "producer");
var feed = Path.Combine(root, "feed");
var consumer = Path.Combine(root, "consumer");
Directory.CreateDirectory(producer);
Directory.CreateDirectory(feed);
Directory.CreateDirectory(consumer);
string Archive(string directory, string id) => Path.Combine(directory, id + "." + versions[id] + ".nupkg");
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
    .Concat(new[] { "global.json", "Directory.Build.props", "Directory.Packages.props", "NuGet.config", fixture, oracle, remainingOracle, levelOracle })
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
            deps.All(x => x.Value.GetString() == "[" + versions[x.Name] + "]"), "locked dependency pins: " + id);
        var folder = Path.Combine(cache, id, version);
        var cached = Archive(folder, id);
        Need(Hash(cached) == archiveHashes[id] && Hash(Path.Combine(folder, "lib", "net11.0", id + ".dll")) == dllHashes[id], "cached archive/DLL: " + id);
        var content = File.ReadAllText(cached + ".sha512").Trim();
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
    Console.WriteLine("MATH-RS738-LOCK|id=" + name + "|packages=" + closure.Length + "|sha256=" + lockSha + "|freshCaches=2|audit=true|PASS");
    return secondCache;
}
foreach (var id in order)
{
    var original = ProjectPath(id);
    var project = Path.Combine(producer, original);
    var doc = XDocument.Load(project);
    doc.Descendants("Version").Single().AddAfterSelf(new XElement("PackageVersion", versions[id]));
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
        deps.Length == graph[id].Length && deps.All(x => (string?)x.Attribute("version") == "[" + versions[(string)x.Attribute("id")!] + "]"), "nuspec exact graph");
    var binary = zip.Entries.Single(e => e.FullName.StartsWith("lib/", StringComparison.Ordinal) && e.FullName.EndsWith(".dll", StringComparison.Ordinal));
    Need(binary.FullName == "lib/net11.0/" + id + ".dll", "packed TFM");
    using var dll = binary.Open();
    var dllHash = Convert.ToHexStringLower(SHA256.HashData(dll));
    Need(dllHash == Hash(Path.Combine(producer, "build", "artifacts", "bin", id, "Release", "net11.0", id + ".dll")), "producer DLL differs");
    dllHashes.Add(id, dllHash);
    archiveHashes.Add(id, Hash(archive));
    Console.WriteLine("MATH-RS738-ARCHIVE|id=" + id + "|version=" + versions[id] + "|bytes=" + new FileInfo(archive).Length +
        "|tfm=net11.0|archiveSha256=" + archiveHashes[id] + "|dllSha256=" + dllHash + "|deps=" +
        string.Join(",", graph[id].Select(dep => dep + "@" + versions[dep])) + "|PASS");
}
var consumerProject = Path.Combine(consumer, "thermal-optical-acoustic-consumer.csproj");
new XDocument(new XElement("Project", new XAttribute("Sdk", "Microsoft.NET.Sdk"),
    new XElement("PropertyGroup", new XElement("OutputType", "Exe"), new XElement("IsPackable", "false"),
        new XElement("ManagePackageVersionsCentrally", "false"), new XElement("RestorePackagesWithLockFile", "true"),
        new XElement("NuGetAudit", "true"), new XElement("NuGetAuditMode", "all")),
    new XElement("ItemGroup", new[] { scientific }.Select(id =>
        new XElement("PackageReference", new XAttribute("Include", id),
            new XAttribute("Version", "[" + versions[id] + "]")))))).Save(consumerProject);
File.Copy(fixture, Path.Combine(consumer, "Program.cs"));
var oracleCopy = Path.Combine(consumer, "thermal-optical-acoustic-oracle.json");
File.Copy(oracle, oracleCopy);
var remainingOracleCopy = Path.Combine(consumer, "snell-oracle.json");
File.Copy(remainingOracle, remainingOracleCopy);
var levelOracleCopy = Path.Combine(consumer, "sound-level-oracle.json");
File.Copy(levelOracle, levelOracleCopy);
Need(Hash(Path.Combine(consumer, "Program.cs")) == fixtureSha && Hash(oracleCopy) == oracleSha && Hash(remainingOracleCopy) == remainingOracleSha && Hash(levelOracleCopy) == levelOracleSha, "consumer copy differs");
projectHashes.Add("consumer", Hash(consumerProject));
var consumerCache = LockedRestore(consumer, consumerProject, consumerConfig, "consumer", order, [scientific]);
var output = Run(consumer, consumerCache, "dotnet", ["run", "--project", consumerProject, "-c", "Release", "--no-restore", "--", oracleCopy, remainingOracleCopy, levelOracleCopy, ..order.Select(id => dllHashes[id])]);
Console.WriteLine(output);
const string expected = "M16-C04-BINARY|assemblies=2|exact=28|finite=10|refusals=27|conditioning=10|levelForward=10|levelInverse=9|rows=94|nominalBridges=22|historical=3|budget=true|PASS";
Need(output.Split('\n').Count(line => line.TrimEnd('\r') == expected) == 1, "frozen binary aggregate marker absent");
foreach (var id in order)
    Need(output.Split('\n').Count(line => line.TrimEnd('\r') == "M16-C04-BINARY-LOADED|id=" + id + "|sha256=" + dllHashes[id] + "|PASS") == 1, "loaded DLL marker absent: " + id);
Need(Directory.GetFiles(feed, "*.nupkg").Length == order.Length && order.All(id => Hash(Archive(feed, id)) == archiveHashes[id]), "candidate archive drift");
Need(protectedFiles.All(x => Hash(x.Key) == x.Value), "protected source changed");
NoSharedCollision();
var sharedAfter = SharedSnapshot();
Need(sharedBefore.Count == sharedAfter.Count && sharedBefore.All(x => sharedAfter.TryGetValue(x.Key, out var actual) && actual == x.Value), "shared feed archive drift");
var consumerLock = Path.Combine(consumer, "packages.lock.json");
Need(Hash(consumerLock) == lockHashes["consumer"], "consumer lock drift");
var manifest = Path.Combine(root, "candidate-identities.json");
var identities = new
{
    schemaVersion = 1, runId = "RS738", sdk = selectedSdk, tfm = "net11.0", creationDate = day,
    versions, graph, ordered = order, archiveHashes, dllHashes, contentHashes, lockHashes, projectHashes,
    archiveBytes = order.ToDictionary(id => id, id => new FileInfo(Archive(feed, id)).Length, StringComparer.Ordinal),
    sourceIdentities = protectedFiles, fixtureSha256 = fixtureSha, oracleSha256 = oracleSha, oracleGitBlob, remainingOracleSha256 = remainingOracleSha, remainingOracleGitBlob, levelOracleSha256 = levelOracleSha, levelOracleGitBlob, sourceVersions,
    consumerLockBase64 = Convert.ToBase64String(File.ReadAllBytes(consumerLock)), audit = true, publication = false, reservation = false
};
File.WriteAllText(manifest, JsonSerializer.Serialize(identities, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine("MATH-RS738-IDENTITIES|path=" + manifest + "|sha256=" + Hash(manifest) + "|bytes=" + new FileInfo(manifest).Length + "|PASS");
Console.WriteLine("MATH-RS738-CANDIDATES|root=" + root + "|sdk=" + selectedSdk + "|tfm=net11.0|packages=2|edges=1|lockedRestore=PASS|audit=true|consumer=PASS|sharedFeedUnchanged=true|publication=false|reservation=false|PASS");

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
