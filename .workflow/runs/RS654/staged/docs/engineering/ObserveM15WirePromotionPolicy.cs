#:property PublishAot=false
using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Xml.Linq;

if (args is not ["--check"]) throw new ArgumentException("Expected --check.");
if (!OperatingSystem.IsWindows()) throw new PlatformNotSupportedException("Windows stable planner observation only.");
const string date = "2026-12-06";
const string originalRoot = "build/artifacts/m15-rs651-21aeb616a0314c63bdf17949f57b91ee";
var packages = new (string Id, string Version, int Bytes, string Sha, string[] Dependencies)[]
{
    ("dw.quantities", "20260.20261206.1001", 16602, "fd4cda9b1f2e1672ad19cb3858c0597857ef83a38ef1773a144e14b080ca6003", []),
    ("dw.quantities.expression", "20260.20261206.1002", 13943, "f3e15eca5e1de2cb869f2bb6fb6bbef4ba0c810deefc231b9b5b5c8c05cd12ab", ["dw.quantities"]),
    ("dw.quantities.standard", "20260.20261206.1003", 18869, "c0445cb2ef831602c49ea91d865f7805bcb8120ef80c7ae5ca9029cbbcd7562c", ["dw.quantities","dw.quantities.expression"])
};
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS654: " + detail);
}
static string Hash(string path)
{
    using var stream = File.OpenRead(path);
    return Convert.ToHexStringLower(SHA256.HashData(stream));
}
static void ExactFile(string path, long length, string sha)
{
    var info = new FileInfo(path);
    Need(info.Exists && (info.Attributes & (FileAttributes.Directory | FileAttributes.ReparsePoint)) == 0 &&
        info.Length == length && Hash(path) == sha, "missing, redirected or changed immutable file: " + path);
}
static string Leaf(string id, string version) => id + "." + version + ".nupkg";
static string NormalizeDirectory(string path) => Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
var original = NormalizeDirectory(originalRoot);
var originalFeed = Path.Combine(original, "feed");
var manifest = Path.Combine(original, "candidate-identities.json");
var shared = Environment.GetEnvironmentVariable("NUGET_LOCAL");
Need(!string.IsNullOrWhiteSpace(shared) && Path.IsPathFullyQualified(shared) && Directory.Exists(shared), "existing absolute NUGET_LOCAL required");
var selectedFeed = NormalizeDirectory(shared!);
Need((File.GetAttributes(selectedFeed) & FileAttributes.ReparsePoint) == 0 &&
    !selectedFeed.Equals(originalFeed, StringComparison.OrdinalIgnoreCase) &&
    !selectedFeed.StartsWith(original + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) &&
    !original.StartsWith(selectedFeed + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase), "feed overlaps or redirection");
var historical = new (string Leaf, int Bytes, string Sha)[]
{
    ("dw.quantities.20260.20261102.1001.nupkg", 14747, "e8ab26619c72e0f683088ca5e3af1b5c02a01e5ad0793b0bde620ec6eafcf81d"),
    ("dw.quantities.expression.20260.20261102.1001.nupkg", 13951, "d4eda8b7704093cc908056c3d998662931060e7ebf8e4a98b8057e6dab2cecae"),
    ("dw.quantities.standard.20260.20261103.1001.nupkg", 13604, "c600644b960b164f0f48c4088924d9d31b9b73c9e3d973e86d088c080a809b75")
};
void CheckRetained()
{
    ExactFile(manifest, 8389, "3ff1e9ddb70e574ab00e333e792e6bd0681a06864632bd4def7027d2ecf40d42");
    foreach (var item in historical) ExactFile(Path.Combine(selectedFeed, item.Leaf), item.Bytes, item.Sha);
    foreach (var item in packages)
    {
        ExactFile(Path.Combine(originalFeed, Leaf(item.Id, item.Version)), item.Bytes, item.Sha);
        var flat = Path.Combine(selectedFeed, Leaf(item.Id, item.Version));
        var hierarchical = Path.Combine(selectedFeed, item.Id, item.Version);
        Need(!File.Exists(flat) && !Directory.Exists(flat) && !File.Exists(hierarchical) && !Directory.Exists(hierarchical),
            "canonical target exists: " + item.Id);
    }
}
CheckRetained();
using var attestation = JsonDocument.Parse(File.ReadAllText("docs/planning/evidence/M0-W02-C01-owner-rights-attestation.json"));
var authorization = attestation.RootElement.GetProperty("authorization");
Need(authorization.GetProperty("package_from_dw_tools_math").GetBoolean() &&
    authorization.GetProperty("redistribute_from_dw_tools_math").GetBoolean() &&
    attestation.RootElement.GetProperty("license_and_notices").GetProperty("model").GetString() == "owner-authorized proprietary code", "existing scoped rights changed");
foreach (var item in packages)
{
    var path = Path.Combine(originalFeed, Leaf(item.Id, item.Version));
    using var archive = ZipFile.OpenRead(path);
    using var descriptor = archive.Entries.Single(e => e.FullName == item.Id + ".nuspec").Open();
    var xml = XDocument.Load(descriptor).Root ?? throw new InvalidDataException("missing nuspec");
    var ns = xml.Name.Namespace;
    var meta = xml.Element(ns + "metadata") ?? throw new InvalidDataException("missing metadata");
    Need(meta.Element(ns + "id")?.Value == item.Id && meta.Element(ns + "version")?.Value == item.Version, "nuspec identity");
    var deps = meta.Descendants(ns + "dependency").ToArray();
    Need(deps.Length == item.Dependencies.Length && deps.Select(x => (string?)x.Attribute("id") ?? "").ToHashSet(StringComparer.Ordinal).SetEquals(item.Dependencies) &&
        deps.All(x => (string?)x.Attribute("version") == "[" + packages.Single(p => p.Id == (string)x.Attribute("id")!).Version + "]"), "nuspec exact graph");
    var licenses = meta.Elements().Where(x => x.Name.LocalName is "license" or "licenseUrl" or "requireLicenseAcceptance")
        .Select(x => x.Name.LocalName + ":" + x.Value).ToArray();
    var notices = archive.Entries.Where(e => Path.GetFileName(e.FullName).StartsWith("notice", StringComparison.OrdinalIgnoreCase) ||
        Path.GetFileName(e.FullName).StartsWith("license", StringComparison.OrdinalIgnoreCase) ||
        Path.GetFileName(e.FullName).StartsWith("third-party", StringComparison.OrdinalIgnoreCase)).Select(e => e.FullName).ToArray();
    Console.WriteLine("MATH-RS654-RIGHTS-METADATA|id=" + item.Id + "|fields=" + string.Join(",", licenses) +
        "|noticeEntries=" + string.Join(",", notices) + "|ownerGrantForNewRelease=false|PASS");
    Console.WriteLine("MATH-RS654-TARGET|id=" + item.Id + "|version=" + item.Version + "|canonicalFlatAbsent=true|canonicalHierarchicalAbsent=true|PASS");
}
var stable = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "dw.tools.workflow", "bin", "dwf.exe");
Need(File.Exists(stable), "installed stable dwf unavailable");
var version = ObserveDwf(stable, "version");
Need(version.ExitCode == 0 && Lines(version.Output).FirstOrDefault() == "dw.tools.workflow 0.1.82", "unexpected stable planner version: " + version.Output + version.Error);
Console.WriteLine("MATH-RS654-PLANNER|tool=dwf|version=0.1.82|sha256=" + Hash(stable) + "|PASS");
const string prefix = "Candidate preview (informational only): ";
int matches = 0;
foreach (var item in packages)
{
    var observed = ObserveDwf(stable, "nuget", "plan", item.Id, "--date", date, "--feed", selectedFeed);
    Console.WriteLine("MATH-RS654-PREVIEW-BEGIN|id=" + item.Id + "|requested=" + item.Version);
    Console.WriteLine(observed.Output);
    if (!string.IsNullOrWhiteSpace(observed.Error)) Console.WriteLine(observed.Error);
    if (observed.ExitCode != 0)
    {
        Console.WriteLine("MATH-RS654-POLICY|id=" + item.Id + "|requested=" + item.Version + "|exitCode=" + observed.ExitCode + "|result=BLOCKED-OBSERVATION");
        continue;
    }
    var lines = Lines(observed.Output);
    Need(lines.Contains("NuGet calendar preview: read-only", StringComparer.Ordinal) &&
        lines.Contains("PackageId: " + item.Id, StringComparer.Ordinal) &&
        lines.Contains("Date: " + date, StringComparer.Ordinal) &&
        lines.Contains("Feed: " + selectedFeed, StringComparer.OrdinalIgnoreCase) &&
        lines.Contains("No package published; no version reserved; normalized aliases not merged.", StringComparer.Ordinal), "unexpected planner response");
    var candidates = lines.Where(line => line.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
    var blocked = lines.Contains("Candidate preview: none (blocked)", StringComparer.Ordinal);
    Need(blocked ? candidates.Length == 0 : candidates.Length == 1, "ambiguous planner result");
    var candidate = blocked ? "none" : candidates[0][prefix.Length..];
    var eligible = !blocked && lines.Contains("Preview blockers: 0", StringComparer.Ordinal) && candidate == item.Version;
    if (eligible) matches++;
    Console.WriteLine("MATH-RS654-POLICY|id=" + item.Id + "|requested=" + item.Version + "|preview=" + candidate + "|result=" +
        (eligible ? "EXACT-CANDIDATE" : "BLOCKED"));
}
CheckRetained();
Console.WriteLine("MATH-RS654-PROMOTION|packages=3|ordinaryPreviewMatches=" + matches + "|ordinaryGroupAdmission=false|operationalG1Admitted=false|ownerPublicationAuthorized=false|rightsAttestationPresent=true|originalsUnchanged=true|publication=false|rebuild=false|verdict=HOLD|PASS");

static string[] Lines(string text) => text.Split('\n', StringSplitOptions.RemoveEmptyEntries)
    .Select(line => line.TrimEnd('\r')).ToArray();

static (int ExitCode, string Output, string Error) ObserveDwf(string executable, params string[] arguments)
{
    var info = new ProcessStartInfo(executable)
    {
        WorkingDirectory = Directory.GetCurrentDirectory(), UseShellExecute = false,
        RedirectStandardOutput = true, RedirectStandardError = true
    };
    foreach (var argument in arguments) info.ArgumentList.Add(argument);
    using var process = Process.Start(info) ?? throw new InvalidOperationException("Stable dwf unavailable.");
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    if (!process.WaitForExit(60000))
    {
        process.Kill(entireProcessTree: true);
        throw new TimeoutException("Read-only DWF policy observation timed out.");
    }
    return (process.ExitCode, stdout.GetAwaiter().GetResult(), stderr.GetAwaiter().GetResult());
}
