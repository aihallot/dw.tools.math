#:property PublishAot=false
using System.Diagnostics;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;

var refresh = args is ["--m13-refresh"];
if (!refresh && args is not ["--check"]) throw new ArgumentException("Expected --check or --m13-refresh.");
var pin = refresh ? "38636fae61098a32e1862995615dc3b8b4aca561" : "155d0d9aa2c3b2237c5a2b30e44a504a710cc366";
var prefix = refresh ? "MATH-RS596" : "MATH-RS440";
var inputCount = refresh ? 304 : 294;
var repo = Path.GetFullPath(".");
using var evidence = JsonDocument.Parse(File.ReadAllText("docs/engineering/m12-evaluated-project-evidence-rs439.json"));
var root = evidence.RootElement;
JsonElement[] projects;
Dictionary<string,string> inputs;
string? projectRows = null;
string? projectRowsSha = null;
if (refresh)
{
    var output = Run(repo,"dotnet",900000,null,"run","--file","docs/engineering/InspectM12EvaluatedProjects.cs","--","--m13-refresh");
    var lines = output.Split('\n').Select(x => x.TrimEnd('\r')).ToArray();
    const string rowPrefix = "MATH-RS596-PROJECT|";
    var rows = lines.Where(x => x.StartsWith(rowPrefix,StringComparison.Ordinal)).Select(x => x[rowPrefix.Length..]).ToArray();
    projectRows = string.Join("\n",rows);
    projectRowsSha = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(projectRows)));
    var summary = "MATH-RS596-EVALUATED|sourceCommit=" + pin +
        "|sdk=11.0.100|tfm=net11.0|configuration=Release|projects=24|production=13|tests=11|compile=249|productionEdges=16|testEdges=23|directPackageReferences=33|locks=24|sha256=" +
        projectRowsSha + "|restore=false|build=false|apiComplete=false|PASS";
    Need(lines.Count(x => x == summary) == 1, "Fresh independent evaluated project evidence differs.");
    projects = rows.Select(x => JsonSerializer.Deserialize<JsonElement>(x)).ToArray();
    inputs = new Dictionary<string,string>(StringComparer.Ordinal);
    Console.WriteLine(output);
}
else
{
    Need(root.GetProperty("sourceCommit").GetString() == pin &&
        root.GetProperty("sourceResultCommit").GetString() == "e43293e1668be44c2a1c89dbb73cce6f68e5fc65" &&
        root.GetProperty("projectRowsSha256").GetString() == "ecfe678307f7cd3a2a10154dce37865dd9165c183fcde4ac7f47f0b00afcb4bc", "Evaluated evidence identity differs.");
    projects = root.GetProperty("projects").EnumerateArray().ToArray();
    inputs = root.GetProperty("buildInputs").EnumerateArray()
        .ToDictionary(x => Text(x,"path"), x => Text(x,"blob"), StringComparer.Ordinal);
}
Need(projects.Length == 24 && projects.Select(x => Text(x,"path")).Distinct(StringComparer.Ordinal).Count() == 24 &&
    projects.Count(x => Text(x,"kind") == "production") == 13 && (refresh || inputs.Count == inputCount), "Snapshot roster differs.");
static bool Selected(string path) => path.StartsWith("src/projects/",StringComparison.Ordinal) ||
    path.StartsWith("tests/projects/",StringComparison.Ordinal) ||
    path is "Directory.Build.props" or "Directory.Packages.props" or "NuGet.config" or "dw.tools.math.slnx" or "global.json" or
    "docs/distribution/m5-package-readme.md" or "docs/distribution/m5-package-notices.md";
var tree = new Dictionary<string,string>(StringComparer.Ordinal);
foreach (var line in Run(repo,"git",30000,null,"ls-tree","-rz","--full-tree",pin).Split('\0',StringSplitOptions.RemoveEmptyEntries))
{
    var separator = line.IndexOf('\t');
    Need(separator > 0,"Malformed Git tree entry.");
    var path = line[(separator+1)..];
    if (!Selected(path)) continue;
    var header = line[..separator].Split(' ');
    Need(header.Length == 3 && header[1] == "blob" && header[0] is "100644" or "100755" &&
        tree.TryAdd(path,header[2]),"Unsupported or duplicate source input.");
}
Need(tree.Count == inputCount, "Pinned build input count differs.");
if (refresh) inputs = tree;
else Need(tree.All(x => inputs.TryGetValue(x.Key,out var blob) && blob == x.Value), "Pinned build inputs differ.");
Need(!Run(repo,"git",30000,null,"diff","--name-only","-z",pin,"--").Split('\0',StringSplitOptions.RemoveEmptyEntries).Any(Selected),
    "Current build source differs from pin.");
Need(!Run(repo,"git",30000,null,"ls-files","--others","--exclude-standard","-z").Split('\0',StringSplitOptions.RemoveEmptyEntries).Any(Selected),
    "Unexpected untracked selected input.");
var solution = XDocument.Load("dw.tools.math.slnx").Descendants("Project").Select(x => (string)x.Attribute("Path")!).ToArray();
Need(solution.Length == 24 && solution.ToHashSet(StringComparer.Ordinal).SetEquals(projects.Select(x => Text(x,"path"))),
    "Actual solution differs from evaluated roster.");
var workRelative = (refresh ? "build/artifacts/m13-rs596-" : "build/artifacts/m12-rs440-") + Guid.NewGuid().ToString("N")[..12];
var work = Path.Combine(repo,workRelative);
Directory.CreateDirectory(work);
var evaluatedRowsPath = Path.Combine(work,"evaluated-project-rows.jsonl");
if (refresh)
{
    File.WriteAllText(evaluatedRowsPath, projectRows ?? throw new InvalidDataException("Missing evaluated rows."), new UTF8Encoding(false));
    Need(Hash(evaluatedRowsPath) == projectRowsSha, "Evaluated rows retention differs.");
}
var sourceHashes = new SortedDictionary<string,string>(StringComparer.Ordinal);
foreach (var relative in inputs.Keys.Order(StringComparer.Ordinal))
{
    Need(!relative.Split('/').Any(x => x is "" or "." or ".." or "bin" or "obj"), "Unsafe input path.");
    var source = Path.Combine(repo,relative);
    Need(File.Exists(source), "Missing source input: " + relative);
    var destination = Path.Combine(work,relative);
    Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
    var hash = Hash(source);
    File.Copy(source,destination,overwrite:false);
    Need(Hash(destination) == hash,"Source copy differs: " + relative);
    sourceHashes.Add(relative,hash);
}
var isolationTargets = Path.Combine(work,"Directory.Build.targets");
File.WriteAllText(isolationTargets,"<Project />\n",new UTF8Encoding(false));
var isolationTargetsSha = Hash(isolationTargets);
foreach (var project in projects)
{
    var path = Text(project,"path");
    var lockRelative = path[..path.LastIndexOf('/')] + "/packages.lock.json";
    Need(sourceHashes[lockRelative] == Text(project,"lockSha256"), "Lock differs from RS439: " + path);
}
var snapshotPath = Path.Combine(work,"source-snapshot.json");
File.WriteAllText(snapshotPath,JsonSerializer.Serialize(new { sourceCommit = pin, inputs = sourceHashes, isolationTargetsSha256 = isolationTargetsSha }) + "\n");
var snapshotSha = Hash(snapshotPath);
var sdk = Run(work,"dotnet",30000,work,"--version").Trim();
Need(sdk == "11.0.100","Actual SDK differs.");
var rid = RuntimeInformation.RuntimeIdentifier;
Need(!string.IsNullOrWhiteSpace(rid),"Missing runtime identity.");
Console.WriteLine(prefix + "-SOURCE-SNAPSHOT|sourceCommit=" + pin + "|inputs=" + inputCount + "|sha256=" + snapshotSha + "|workspace=" + workRelative + "|sdk=" + sdk + "|rid=" + rid + "|PASS");
var cache = Path.Combine(work,"packages");
Console.WriteLine(Run(work,"dotnet",180000,work,"restore","dw.tools.math.slnx","--locked-mode","--configfile","NuGet.config","--packages",cache,
    "-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror"));
Need(sourceHashes.All(x => Hash(Path.Combine(work,x.Key)) == x.Value), "Restore changed pinned inputs or locks.");
Console.WriteLine(Run(work,"dotnet",300000,work,"build","dw.tools.math.slnx","-c","Release","--no-restore","--no-incremental","-warnaserror",
    "-p:NuGetAudit=true","-p:NuGetAuditMode=all"));
var assemblies = new List<AssemblyWitness>();
var primaryPaths = new HashSet<string>(StringComparer.Ordinal);
var dependencyEvidence = new List<string>();
foreach (var project in projects)
{
    var projectPath = Text(project,"path");
    var name = Text(project,"assemblyName");
    var relative = Text(project,"targetPath");
    Need(relative.StartsWith("build/artifacts/bin/",StringComparison.Ordinal) &&
        relative.EndsWith("/" + name + ".dll",StringComparison.Ordinal) &&
        !relative.Split('/').Any(x => x is "" or "." or "..") &&
        primaryPaths.Add(relative), "Unexpected or duplicate evaluated target path.");
    var binary = Path.Combine(work,relative);
    Need(File.Exists(binary) && new FileInfo(binary).Length is > 0 and <= 67_108_864, "Primary assembly missing or exceeds budget: " + name);
    var assets = Path.Combine(work,"build","artifacts","obj",name,"project.assets.json");
    using var resolved = JsonDocument.Parse(File.ReadAllText(assets));
    var targets = resolved.RootElement.GetProperty("targets").EnumerateObject().ToArray();
    Need(targets.Length > 0 && targets.All(x => x.Name == "net11.0" || x.Name.StartsWith("net11.0/",StringComparison.Ordinal)),
        "Actual restored target differs: " + name);
    if (Text(project,"kind") != "production") continue;
    using var input = File.OpenRead(binary);
    using var pe = new PEReader(input,PEStreamOptions.PrefetchMetadata);
    Need(pe.HasMetadata,"Primary assembly lacks metadata: " + name);
    var metadata = pe.GetMetadataReader();
    Need(metadata.IsAssembly,"Primary output is not an assembly.");
    var assembly = metadata.GetAssemblyDefinition();
    var actualName = metadata.GetString(assembly.Name);
    var mvid = metadata.GetGuid(metadata.GetModuleDefinition().Mvid);
    var tfm = TargetFramework(metadata,assembly);
    Need(actualName == name && mvid != Guid.Empty && tfm == ".NETCoreApp,Version=v11.0", "Assembly metadata identity differs: " + name);
    assemblies.Add(new(projectPath,actualName,assembly.Version.ToString(),"net11.0",Hash(binary),new FileInfo(binary).Length,mvid.ToString("D"),relative,Hash(assets)));
    if (refresh)
    {
        var libraries = resolved.RootElement.GetProperty("libraries").EnumerateObject().OrderBy(x => x.Name,StringComparer.Ordinal)
            .Select(x => new { identity = x.Name, kind = Text(x.Value,"type"),
                sha512 = x.Value.TryGetProperty("sha512",out var sha) ? sha.GetString() : null }).ToArray();
        Need(libraries.Select(x => x.identity).Distinct(StringComparer.Ordinal).Count() == libraries.Length &&
            libraries.All(x => x.kind is "package" or "project"), "Unexpected or duplicate resolved library kind: " + name);
        dependencyEvidence.Add(JsonSerializer.Serialize(new { projectPath, assemblyName = actualName,
            assetsSha256 = Hash(assets), targets = targets.Select(x => x.Name).Order(StringComparer.Ordinal).ToArray(), libraries }));
    }
}
Need(primaryPaths.Count == 24 && assemblies.Count == 13 && assemblies.Select(x => x.assemblyName).Distinct(StringComparer.Ordinal).Count() == 13,
    "Primary assembly roster differs.");
Need(sourceHashes.All(x => Hash(Path.Combine(repo,x.Key)) == x.Value && Hash(Path.Combine(work,x.Key)) == x.Value) &&
    Hash(snapshotPath) == snapshotSha && Hash(isolationTargets) == isolationTargetsSha &&
    assemblies.All(x => Hash(Path.Combine(work,x.targetPath)) == x.sha256), "Original input, snapshot, lock or binary drift.");
if (refresh)
    Need(Hash(evaluatedRowsPath) == projectRowsSha && dependencyEvidence.Count == 13 &&
        assemblies.All(x => Hash(Path.Combine(work,"build","artifacts","obj",x.assemblyName,"project.assets.json")) == x.assetsSha256),
        "Refreshed evaluated rows, dependency roster or assets drift.");
var observationPath = Path.Combine(work,"assembly-identities.json");
object observation;
if (refresh)
{
    var dependenciesPath = Path.Combine(work,"resolved-production-dependencies.jsonl");
    File.WriteAllText(dependenciesPath,string.Join("\n",dependencyEvidence),new UTF8Encoding(false));
    var dependenciesSha = Hash(dependenciesPath);
    foreach (var row in dependencyEvidence) Console.WriteLine(prefix + "-DEPENDENCIES|" + row);
    Console.WriteLine(prefix + "-DEPENDENCY-ROSTER|assemblies=13|sha256=" + dependenciesSha + "|PASS");
    observation = new { schemaVersion = 1, sourceCommit = pin, evaluatedProjectRowsSha256 = projectRowsSha,
        resolvedDependencyRowsSha256 = dependenciesSha, sdk, rid, configuration = "Release",
        sourceSnapshotSha256 = snapshotSha, workspace = workRelative, assemblies,
        auditEnabled = true, build = true, publication = false, apiComplete = false };
}
else observation = new { schemaVersion = 1, sourceCommit = pin, evaluatedEvidenceCommit = "e43293e1668be44c2a1c89dbb73cce6f68e5fc65", sdk, rid,
    configuration = "Release", sourceSnapshotSha256 = snapshotSha, workspace = workRelative, assemblies,
    auditEnabled = true, build = true, publication = false, apiComplete = false };
File.WriteAllText(observationPath,JsonSerializer.Serialize(observation) + "\n");
foreach (var assembly in assemblies) Console.WriteLine(prefix + "-ASSEMBLY|" + JsonSerializer.Serialize(assembly));
Console.WriteLine(prefix + "-ASSEMBLY-OBSERVATION|workspace=" + workRelative + "|sourceSnapshotSha256=" + snapshotSha +
    "|identityReportSha256=" + Hash(observationPath) + "|sdk=" + sdk + "|rid=" + rid +
    "|projects=24|assemblies=13|inputs=" + inputCount + "|lockedRestore=PASS|build=PASS|audit=true|apiComplete=false|publication=false|PASS");

static string TargetFramework(MetadataReader metadata,AssemblyDefinition assembly)
{
    var values = new List<string>();
    foreach (var handle in assembly.GetCustomAttributes())
    {
        var attribute = metadata.GetCustomAttribute(handle);
        if (attribute.Constructor.Kind != HandleKind.MemberReference) continue;
        var constructor = metadata.GetMemberReference((MemberReferenceHandle)attribute.Constructor);
        if (constructor.Parent.Kind != HandleKind.TypeReference) continue;
        var type = metadata.GetTypeReference((TypeReferenceHandle)constructor.Parent);
        if (metadata.GetString(type.Namespace) != "System.Runtime.Versioning" ||
            metadata.GetString(type.Name) != "TargetFrameworkAttribute" || metadata.GetString(constructor.Name) != ".ctor") continue;
        var blob = metadata.GetBlobReader(attribute.Value);
        Need(blob.ReadUInt16() == 1,"Target framework attribute prolog differs.");
        values.Add(blob.ReadSerializedString() ?? throw new InvalidDataException("Missing target framework string."));
    }
    Need(values.Count == 1,"Target framework attribute missing or ambiguous.");
    return values.Single();
}
static string Text(JsonElement value,string name) => value.GetProperty(name).GetString() ??
    throw new InvalidDataException("Missing text " + name);
static string Hash(string path)
{
    using var stream = File.OpenRead(path);
    return Convert.ToHexStringLower(SHA256.HashData(stream));
}
static void Need(bool ok,string reason)
{
    if (!ok) throw new InvalidDataException("M12 pinned assemblies: " + reason);
}
static string Run(string cwd,string executable,int timeout,string? isolatedRoot,params string[] arguments)
{
    var info = new ProcessStartInfo(executable)
    {
        WorkingDirectory = cwd, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true,
        StandardOutputEncoding = Encoding.UTF8
    };
    if (isolatedRoot is not null)
    {
        info.Environment["NUGET_PACKAGES"] = Path.Combine(isolatedRoot,"packages");
        info.Environment["NUGET_HTTP_CACHE_PATH"] = Path.Combine(isolatedRoot,"http-cache");
        info.Environment["NUGET_PLUGINS_CACHE_PATH"] = Path.Combine(isolatedRoot,"plugins-cache");
    }
    foreach (var argument in arguments) info.ArgumentList.Add(argument);
    using var process = Process.Start(info) ?? throw new InvalidOperationException("Cannot start " + executable);
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    if (!process.WaitForExit(timeout)) { process.Kill(entireProcessTree:true); throw new TimeoutException(executable + " " + arguments[0]); }
    var output = stdout.GetAwaiter().GetResult();
    var errors = stderr.GetAwaiter().GetResult();
    if (process.ExitCode != 0) throw new InvalidDataException(executable + " " + arguments[0] + " failed:\n" + output + "\n" + errors);
    if (!string.IsNullOrWhiteSpace(errors)) Console.WriteLine(errors);
    return output;
}
sealed record AssemblyWitness(string projectPath,string assemblyName,string assemblyVersion,string targetFramework,
    string sha256,long byteCount,string mvid,string targetPath,string assetsSha256);
