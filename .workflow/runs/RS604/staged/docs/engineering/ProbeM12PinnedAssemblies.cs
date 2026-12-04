#:property PublishAot=false
using System.Diagnostics;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;

var currentGreen = args is ["--m13-current-green"];
var refresh = currentGreen || args is ["--m13-refresh"];
if (!refresh && args is not ["--check"]) throw new ArgumentException("Expected --check, --m13-refresh or --m13-current-green.");
var pin = currentGreen ? "6a7b3251e3b22eee00008ff6f633daab5cca6c31" : refresh ? "38636fae61098a32e1862995615dc3b8b4aca561" : "155d0d9aa2c3b2237c5a2b30e44a504a710cc366";
var prefix = currentGreen ? "MATH-RS604" : refresh ? "MATH-RS596" : "MATH-RS440";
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
    var output = Run(repo,"dotnet",900000,null,"run","--file","docs/engineering/InspectM12EvaluatedProjects.cs","--",currentGreen?"--m13-current-green":"--m13-refresh");
    var lines = output.Split('\n').Select(x => x.TrimEnd('\r')).ToArray();
    var rowPrefix = prefix + "-PROJECT|";
    var rows = lines.Where(x => x.StartsWith(rowPrefix,StringComparison.Ordinal)).Select(x => x[rowPrefix.Length..]).ToArray();
    projectRows = string.Join("\n",rows);
    projectRowsSha = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(projectRows)));
    var summary = prefix + "-EVALUATED|sourceCommit=" + pin +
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
var workRelative = (currentGreen ? "build/artifacts/m13-rs604-" : refresh ? "build/artifacts/m13-rs596-" : "build/artifacts/m12-rs440-") + Guid.NewGuid().ToString("N")[..12];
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
// Compare the current selected scope to the exact retained RS596 witness;
// a change requires a new roster decision rather than hidden pin substitution.
const string retainedWork="build/artifacts/m13-rs596-c1f26b4a0bf0";
const string retainedSnapshotSha="2b04a15adb459b1524e822259ddef5e7515840784fea787381f91c237449861c";
const string retainedIdentitySha="b7998ed8992b97d99db11785baab8116fc84c4260221d45f7d1463e5e28e2401";
const string retainedProjectSha="6f51ea9d28fe073d6ce4ae7429c6176881584f006e53a40fad25d6746feb4da0";
const string retainedDependencySha="a4c8554dc2022c119a8c9ce52cc89068c83d2fd39ba63aadf468b250a9183de0";
var retainedHashes=new Dictionary<string,string>(StringComparer.Ordinal);
void PinRetained(string relative,string digest)
{
    var path=Path.Combine(repo,retainedWork,relative);
    Need(File.Exists(path)&&Hash(path)==digest&&retainedHashes.TryAdd(path,digest),"Retained RS596 identity: "+relative);
}
if(currentGreen)
{
    Need(!Run(repo,"git",30000,null,"diff","--name-only","-z","38636fae61098a32e1862995615dc3b8b4aca561",pin,"--")
        .Split('\0',StringSplitOptions.RemoveEmptyEntries).Any(Selected),"Selected source changed since retained RS596 pin.");
    PinRetained("source-snapshot.json",retainedSnapshotSha);
    PinRetained("assembly-identities.json",retainedIdentitySha);
    PinRetained("evaluated-project-rows.jsonl",retainedProjectSha);
    PinRetained("resolved-production-dependencies.jsonl",retainedDependencySha);
    using var priorSnapshot=JsonDocument.Parse(File.ReadAllText(Path.Combine(retainedWork,"source-snapshot.json")));
    var priorInputs=priorSnapshot.RootElement.GetProperty("inputs").EnumerateObject().ToDictionary(x=>x.Name,x=>x.Value.GetString()!,StringComparer.Ordinal);
    Need(Text(priorSnapshot.RootElement,"sourceCommit")=="38636fae61098a32e1862995615dc3b8b4aca561"&&
        priorInputs.Count==inputCount&&sourceHashes.Count==inputCount&&
        priorInputs.All(x=>sourceHashes.TryGetValue(x.Key,out var actual)&&actual==x.Value&&
            Hash(Path.Combine(retainedWork,x.Key))==x.Value)&&
        Text(priorSnapshot.RootElement,"isolationTargetsSha256")==isolationTargetsSha&&projectRowsSha==retainedProjectSha,
        "Current selected inputs or evaluated project rows differ from retained RS596.");
    PinRetained("Directory.Build.targets",isolationTargetsSha);
    Console.WriteLine(prefix+"-CURRENT-SOURCE-PARITY|retainedPin=38636fae61098a32e1862995615dc3b8b4aca561|currentPin="+pin+
        "|selectedInputs=304|evaluatedProjects=24|compileInputs=249|evaluatedSha256="+projectRowsSha+"|selectedDrift=false|PASS");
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
if(currentGreen)
{
    using var prior=JsonDocument.Parse(File.ReadAllText(Path.Combine(retainedWork,"assembly-identities.json")));
    var old=prior.RootElement;
    Need(Text(old,"sourceCommit")=="38636fae61098a32e1862995615dc3b8b4aca561"&&
        Text(old,"sourceSnapshotSha256")==retainedSnapshotSha&&Text(old,"evaluatedProjectRowsSha256")==retainedProjectSha&&
        Text(old,"resolvedDependencyRowsSha256")==retainedDependencySha&&Text(old,"sdk")==sdk&&Text(old,"rid")==rid&&
        Text(old,"configuration")=="Release"&&old.GetProperty("auditEnabled").GetBoolean()&&old.GetProperty("build").GetBoolean()&&
        !old.GetProperty("apiComplete").GetBoolean()&&!old.GetProperty("publication").GetBoolean(),"Retained RS596 identity boundary.");
    var oldAssemblies=old.GetProperty("assemblies").EnumerateArray().ToDictionary(x=>Text(x,"assemblyName"),StringComparer.Ordinal);
    var oldDependencyRows=File.ReadAllLines(Path.Combine(retainedWork,"resolved-production-dependencies.jsonl"))
        .Select(x=>JsonSerializer.Deserialize<JsonElement>(x)).ToDictionary(x=>Text(x,"assemblyName"),StringComparer.Ordinal);
    var currentDependencyRows=dependencyEvidence.Select(x=>JsonSerializer.Deserialize<JsonElement>(x))
        .ToDictionary(x=>Text(x,"assemblyName"),StringComparer.Ordinal);
    Need(oldAssemblies.Count==13&&oldDependencyRows.Count==13&&currentDependencyRows.Count==13&&
        oldAssemblies.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(assemblies.Select(x=>x.assemblyName))&&
        oldAssemblies.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(oldDependencyRows.Keys)&&
        oldAssemblies.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(currentDependencyRows.Keys),"Current dependency/assembly roster differs.");
    int exactBytes=0,exactMvids=0,exactAssets=0,exactSizes=0;
    foreach(var item in assemblies.OrderBy(x=>x.assemblyName,StringComparer.Ordinal))
    {
        var name=item.assemblyName;var former=oldAssemblies[name];
        Need(Text(former,"projectPath")==item.projectPath&&Text(former,"assemblyVersion")==item.assemblyVersion&&
            Text(former,"targetFramework")==item.targetFramework&&Text(former,"targetPath")==item.targetPath,"Primary identity drift: "+name);
        PinRetained(Text(former,"targetPath"),Text(former,"sha256"));
        PinRetained("build/artifacts/obj/"+name+"/project.assets.json",Text(former,"assetsSha256"));
        var oldDependency=oldDependencyRows[name];var newDependency=currentDependencyRows[name];
        Need(Text(oldDependency,"assetsSha256")==Text(former,"assetsSha256")&&Text(newDependency,"assetsSha256")==item.assetsSha256&&
            Text(oldDependency,"projectPath")==item.projectPath&&Text(newDependency,"projectPath")==item.projectPath&&
            oldDependency.GetProperty("targets").GetRawText()==newDependency.GetProperty("targets").GetRawText()&&
            oldDependency.GetProperty("libraries").GetRawText()==newDependency.GetProperty("libraries").GetRawText(),
            "Normalized resolved dependency identity drift: "+name);
        bool sameBytes=Text(former,"sha256")==item.sha256;
        bool sameMvid=Text(former,"mvid")==item.mvid;
        bool sameAssets=Text(former,"assetsSha256")==item.assetsSha256;
        bool sameSize=former.GetProperty("byteCount").GetInt64()==item.byteCount;
        if(sameBytes)exactBytes++;if(sameMvid)exactMvids++;if(sameAssets)exactAssets++;if(sameSize)exactSizes++;
        Console.WriteLine(prefix+"-CURRENT-BINARY-COMPARISON|"+JsonSerializer.Serialize(new{assemblyName=name,
            retainedSha256=Text(former,"sha256"),currentSha256=item.sha256,retainedMvid=Text(former,"mvid"),currentMvid=item.mvid,
            retainedAssetsSha256=Text(former,"assetsSha256"),currentAssetsSha256=item.assetsSha256,
            sameBytes,sameMvid,sameAssets,sameSize,normalizedDependenciesMatch=true}));
    }
    Need(retainedHashes.All(x=>Hash(x.Key)==x.Value),"Retained RS596 evidence changed during current observation.");
    Console.WriteLine(prefix+"-CURRENT-ROSTER-PARITY|assemblies=13|normalizedDependenciesExact=13|sameBinaryBytes="+exactBytes+
        "|sameMvid="+exactMvids+"|sameAssetsBytes="+exactAssets+"|sameSize="+exactSizes+
        "|apiReobserved=false|apiComplete=false|publication=false|PASS");
}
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
