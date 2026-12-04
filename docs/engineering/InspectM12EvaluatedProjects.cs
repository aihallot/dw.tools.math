#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;

var currentGreen = args is ["--m13-current-green"];
var refresh = currentGreen || args is ["--m13-refresh"];
if (!refresh && args is not ["--check"]) throw new ArgumentException("Expected --check, --m13-refresh or --m13-current-green.");
var repo = Path.GetFullPath(".");
var pin = currentGreen ? "6a7b3251e3b22eee00008ff6f633daab5cca6c31" : refresh ? "38636fae61098a32e1862995615dc3b8b4aca561" : "155d0d9aa2c3b2237c5a2b30e44a504a710cc366";
using var roster = JsonDocument.Parse(File.ReadAllText("docs/engineering/m12-tracked-source-inventory-rs437.json"));
HashSet<string> paths;
if (refresh)
{
    paths = new HashSet<string>(StringComparer.Ordinal);
    foreach (var line in Run("git", ["ls-tree","-rz","--full-tree",pin]).Split('\0', StringSplitOptions.RemoveEmptyEntries))
    {
        var separator = line.IndexOf('\t');
        Need(separator > 0, "Malformed pinned Git tree.");
        var header = line[..separator].Split(' ');
        Need(header.Length == 3 && header[1] == "blob" && header[0] is "100644" or "100755" &&
            paths.Add(line[(separator+1)..]), "Unsupported or duplicate pinned tree entry.");
    }
    Need(paths.Count(x => x.StartsWith("src/projects/", StringComparison.Ordinal) && x.EndsWith(".cs", StringComparison.Ordinal)) == 91 &&
        paths.Count(x => x.StartsWith("tests/projects/", StringComparison.Ordinal) && x.EndsWith(".cs", StringComparison.Ordinal)) == 158,
        "Pinned M13 tracked C# roster differs.");
}
else
{
    Need(roster.RootElement.GetProperty("sourceCommit").GetString() == pin, "Tracked source pin differs.");
    paths = roster.RootElement.GetProperty("entries").EnumerateArray()
        .Select(x => x.GetProperty("path").GetString()!).ToHashSet(StringComparer.Ordinal);
    Need(paths.Count == 391, "Tracked source roster differs.");
}
bool Selected(string path)
{
    if (path.StartsWith(".workflow/", StringComparison.Ordinal) || path.StartsWith(".aura/", StringComparison.Ordinal)) return false;
    if (path.EndsWith(".csproj", StringComparison.Ordinal)) return true;
    return ((path.StartsWith("src/projects/", StringComparison.Ordinal) || path.StartsWith("tests/projects/", StringComparison.Ordinal)) &&
        (path.EndsWith(".cs", StringComparison.Ordinal) || path.EndsWith("/packages.lock.json", StringComparison.Ordinal))) ||
        path is "Directory.Build.props" or "Directory.Packages.props" or "NuGet.config" or "dw.tools.math.slnx" or "global.json";
}
Need(!Run("git", ["diff","--name-only","-z",pin,"--"]).Split('\0', StringSplitOptions.RemoveEmptyEntries).Any(Selected),
    "Tracked source drift.");
Need(!Run("git", ["ls-files","--others","--exclude-standard","-z"]).Split('\0', StringSplitOptions.RemoveEmptyEntries).Any(Selected),
    "Untracked selected input.");
Need(Run("dotnet", ["--version"]).Trim() == "11.0.100", "SDK differs.");
var projects = XDocument.Load("dw.tools.math.slnx").Descendants("Project")
    .Select(x => (string)x.Attribute("Path")!).Order(StringComparer.Ordinal).ToArray();
bool Maintained(string path) => path.EndsWith(".csproj", StringComparison.Ordinal) &&
    (path.StartsWith("src/projects/", StringComparison.Ordinal) || path.StartsWith("tests/projects/", StringComparison.Ordinal));
var expectedProjects = paths.Where(Maintained).ToHashSet(StringComparer.Ordinal);
Need(projects.Length == 24 && projects.Distinct(StringComparer.Ordinal).Count() == 24 &&
    expectedProjects.SetEquals(projects), "Missing or duplicate maintained project.");
var central = XDocument.Load("Directory.Packages.props").Descendants("PackageVersion")
    .ToDictionary(x => (string)x.Attribute("Include")!, x => (string)x.Attribute("Version")!, StringComparer.OrdinalIgnoreCase);
string Relative(string path, string basePath)
{
    var full = Path.GetFullPath(path, basePath);
    var relative = Path.GetRelativePath(repo, full).Replace('\\', '/');
    Need(!Path.IsPathRooted(relative) && relative != ".." && !relative.StartsWith("../", StringComparison.Ordinal),
        "Evaluated path escapes repository.");
    return relative;
}
string[] UniqueSorted(IEnumerable<string> values, string label)
{
    var array = values.Order(StringComparer.Ordinal).ToArray();
    Need(array.Distinct(StringComparer.Ordinal).Count() == array.Length, "Duplicate " + label);
    return array;
}
static string Property(JsonElement properties, string name)
    => properties.GetProperty(name).GetString() ?? throw new InvalidDataException("Null evaluated property " + name);
static JsonElement[] Items(JsonElement items, string name) => items.GetProperty(name).EnumerateArray().ToArray();
static string Identity(JsonElement item) => item.GetProperty("Identity").GetString() ?? throw new InvalidDataException("Missing item identity.");
static string Hash(string path)
{
    using var stream = File.OpenRead(path);
    return Convert.ToHexStringLower(SHA256.HashData(stream));
}
var lines = new List<string>();
var watch = Stopwatch.StartNew();
int production = 0, tests = 0, compileCount = 0, productionEdges = 0, testEdges = 0, packageCount = 0;
foreach (var project in projects)
{
    Need(watch.Elapsed < TimeSpan.FromSeconds(900), "Overall evaluation budget exhausted.");
    var projectDir = Path.GetDirectoryName(Path.GetFullPath(project))!;
    var projectPrefix = Path.GetDirectoryName(project)!.Replace('\\','/') + "/";
    var isProduction = project.StartsWith("src/projects/", StringComparison.Ordinal);
    var assemblyName = Path.GetFileNameWithoutExtension(project);
    var xml = XDocument.Load(project);
    using var evaluated = JsonDocument.Parse(Run("dotnet", ["msbuild",project,"-nologo","-v:quiet","-p:Configuration=Release",
        "-getProperty:TargetFramework,LangVersion,AssemblyName,TargetPath,PackageId,IsPackable,NuGetAudit,RestorePackagesWithLockFile",
        "-getItem:ProjectReference,PackageReference,Compile"]));
    var props = evaluated.RootElement.GetProperty("Properties");
    var items = evaluated.RootElement.GetProperty("Items");
    var target = Relative(Property(props,"TargetPath"),projectDir);
    Need(Property(props,"TargetFramework") == "net11.0" && Property(props,"LangVersion") == "15.0" &&
        Property(props,"AssemblyName") == assemblyName && Property(props,"PackageId") == assemblyName &&
        string.Equals(Property(props,"IsPackable"),isProduction ? "true" : "false",StringComparison.OrdinalIgnoreCase) &&
        string.Equals(Property(props,"RestorePackagesWithLockFile"),"true",StringComparison.OrdinalIgnoreCase) &&
        !string.Equals(Property(props,"NuGetAudit"),"false",StringComparison.OrdinalIgnoreCase) &&
        target.StartsWith("build/artifacts/",StringComparison.Ordinal) && target.EndsWith("/" + assemblyName + ".dll",StringComparison.Ordinal),
        "Evaluated identity, framework, lock, audit or target differs: " + project);
    var compile = UniqueSorted(Items(items,"Compile").Select(x => Relative(Identity(x),projectDir)), "Compile");
    var expectedCompile = paths.Where(x => x.StartsWith(projectPrefix,StringComparison.Ordinal) && x.EndsWith(".cs",StringComparison.Ordinal)).ToHashSet(StringComparer.Ordinal);
    Need(expectedCompile.SetEquals(compile) && compile.All(File.Exists), "Evaluated Compile differs from tracked C# inputs: " + project);
    var references = UniqueSorted(Items(items,"ProjectReference").Select(x => Relative(Identity(x),projectDir)), "ProjectReference");
    var declaredReferences = UniqueSorted(xml.Descendants("ProjectReference").Select(x => Relative((string)x.Attribute("Include")!,projectDir)), "declared reference");
    Need(references.SequenceEqual(declaredReferences,StringComparer.Ordinal) &&
        references.All(x => expectedProjects.Contains(x) && x.StartsWith("src/projects/",StringComparison.Ordinal)),
        "Evaluated project reference differs or leaves production roster: " + project);
    var direct = UniqueSorted(Items(items,"PackageReference").Select(Identity), "PackageReference");
    var declaredPackages = UniqueSorted(xml.Descendants("PackageReference").Select(x => (string)x.Attribute("Include")!), "declared package reference");
    Need(direct.SequenceEqual(declaredPackages,StringComparer.Ordinal), "Evaluated package references differ: " + project);
    var lockPath = projectPrefix + "packages.lock.json";
    Need(paths.Contains(lockPath) && File.Exists(lockPath), "Pinned lock missing: " + project);
    using var locked = JsonDocument.Parse(File.ReadAllText(lockPath));
    var targets = locked.RootElement.GetProperty("dependencies");
    Need(targets.EnumerateObject().Count() == 1, "Unexpected lock targets: " + project);
    var dependencies = targets.GetProperty("net11.0");
    var lockedDirect = dependencies.EnumerateObject().Where(x => x.Value.GetProperty("type").GetString() == "Direct")
        .Select(x => x.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
    Need(lockedDirect.SetEquals(direct), "Direct lock identities differ: " + project);
    var packages = direct.Select(id =>
    {
        Need(central.TryGetValue(id,out var centralVersion), "Central version missing: " + id);
        var resolved = dependencies.GetProperty(id).GetProperty("resolved").GetString();
        Need(resolved == centralVersion, "Locked direct version differs from central baseline: " + id);
        return new { id, centralVersion, resolved };
    }).ToArray();
    if (isProduction) { production++; productionEdges += references.Length; }
    else { tests++; testEdges += references.Length; }
    compileCount += compile.Length;
    packageCount += direct.Length;
    var record = new
    {
        path = project, kind = isProduction ? "production" : "test",
        targetFramework = Property(props,"TargetFramework"), langVersion = Property(props,"LangVersion"),
        assemblyName, targetPath = target, packageId = Property(props,"PackageId"), isPackable = isProduction,
        nugetAudit = Property(props,"NuGetAudit"), lockSha256 = Hash(lockPath),
        projectReferences = references.Select(x => Path.GetFileNameWithoutExtension(x)).ToArray(),
        packageReferences = packages, compileInputsRelativeToProject = compile.Select(x => x[projectPrefix.Length..]).ToArray()
    };
    lines.Add(JsonSerializer.Serialize(record));
}
Need(production == 13 && tests == 11 && compileCount == (refresh ? 249 : 239) && productionEdges == 16 && testEdges == 23 && packageCount == 33,
    "Evaluated graph cardinalities differ.");
var body = string.Join("\n",lines);
Need(Encoding.UTF8.GetByteCount(body) <= 65536, "Durable evaluated report budget exceeded.");
var prefix = currentGreen ? "MATH-RS604" : refresh ? "MATH-RS596" : "MATH-RS439";
foreach (var line in lines) Console.WriteLine(prefix + "-PROJECT|" + line);
Console.WriteLine(prefix + "-EVALUATED|" + (refresh ? "sourceCommit=" + pin + "|" : "") +
    "sdk=11.0.100|tfm=net11.0|configuration=Release|projects=24|production=13|tests=11|compile=" + compileCount +
    "|productionEdges=16|testEdges=23|directPackageReferences=33|locks=24|sha256=" +
    Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(body))) + "|restore=false|build=false|apiComplete=false|PASS");

static void Need(bool condition,string reason)
{
    if (!condition) throw new InvalidDataException("M12 evaluated projects: " + reason);
}
static string Run(string executable,string[] arguments)
{
    var info = new ProcessStartInfo(executable)
    {
        WorkingDirectory = Directory.GetCurrentDirectory(), UseShellExecute = false,
        RedirectStandardOutput = true, RedirectStandardError = true, StandardOutputEncoding = Encoding.UTF8
    };
    foreach (var argument in arguments) info.ArgumentList.Add(argument);
    using var process = Process.Start(info) ?? throw new InvalidOperationException("Cannot start " + executable);
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    if (!process.WaitForExit(30000)) { process.Kill(entireProcessTree: true); throw new TimeoutException("Evaluation exceeded 30 seconds."); }
    var output = stdout.GetAwaiter().GetResult();
    var errors = stderr.GetAwaiter().GetResult();
    Need(process.ExitCode == 0 && string.IsNullOrWhiteSpace(errors), "Evaluation failed: " + executable + " " + errors);
    Need(Encoding.UTF8.GetByteCount(output) <= 8_388_608,"Evaluation output budget exceeded.");
    return output;
}
