using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

const string baseline = "5ead590b5c2b5eecbddbbb1e96c6ca93a1c0b66f";
string[] scope = ["src", "tests", "Directory.Build.props", "Directory.Build.targets", "Directory.Packages.props", "global.json", "NuGet.config", "NuGet.Config", "dw.tools.math.slnx"];
string[] tokens = ["DateTime", "DateTimeOffset", "DateOnly", "TimeOnly", "TimeSpan", "TimeZoneInfo", "TimeProvider", "Duration", "NodaTime", "ExactRational", "ExactRationalBudget", "TemporalInstant", "SignedElapsedDuration", "OffsetCivilDateTime", "CivilDate", "CivilTime", "CivilDateTime", "FixedUtcOffset", "TemporalExactPolicy", "CalendarPeriod", "DateTimeKind", "DateTimeStyles", "MidpointRounding", "BigInteger", "ToUnixTimeSeconds", "ToUnixTimeMilliseconds", "FromUnixTimeSeconds", "FromUnixTimeMilliseconds", "Ticks", "ToOADate", "FromOADate", "UnixTime", "Epoch", "Offset", "TimeScale", "Precision", "Resolution", "Round", "Julian", "Excel", "NTP", "GPS", "TAI", "UTC", "Iso8601", "ISO8601", "Rfc3339", "RFC3339"];
string[] compounds = ["Unix", "Ticks", "Epoch", "Iso8601", "ISO8601", "Rfc3339", "RFC3339", "OADate", "Excel", "Julian", "MJD", "Ntp", "NTP", "Gps", "GPS", "Tai", "TAI", "Utc", "UTC", "TimeScale", "Resolution", "Precision", "Nanosecond", "Microsecond", "Millisecond", "Temporal", "Offset", "Round"];
var matcher = new Regex(@"(?<![\p{L}\p{N}_])[\p{L}_][\p{L}\p{N}_]*(?![\p{L}\p{N}_])", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(2));
var exact = tokens.ToHashSet(StringComparer.Ordinal);
static string Run(string name, params string[] arguments)
{
    using var process = new Process { StartInfo = new ProcessStartInfo {
        FileName = name, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true,
        StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8
    }};
    foreach (var argument in arguments) process.StartInfo.ArgumentList.Add(argument);
    if (!process.Start()) throw new InvalidOperationException("Cannot start " + name);
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    if (!process.WaitForExit(120000)) { process.Kill(entireProcessTree: true); throw new TimeoutException(name); }
    var output = stdout.GetAwaiter().GetResult();
    var errors = stderr.GetAwaiter().GetResult();
    if (process.ExitCode != 0) throw new InvalidOperationException(name + " exit=" + process.ExitCode + "\n" + output + "\n" + errors);
    return output;
}
static string[] Paths(string output) => output.Split('\0', StringSplitOptions.RemoveEmptyEntries).Order(StringComparer.Ordinal).ToArray();
static string Sha(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
static string EmitJson(Action<Utf8JsonWriter> write)
{
    using var stream = new MemoryStream();
    using (var writer = new Utf8JsonWriter(stream))
    {
        writer.WriteStartObject();
        write(writer);
        writer.WriteEndObject();
        writer.Flush();
    }
    return Encoding.UTF8.GetString(stream.ToArray());
}
static bool Authority(string path)
{
    string name = Path.GetFileName(path);
    string extension = Path.GetExtension(path);
    return extension.Equals(".csproj", StringComparison.OrdinalIgnoreCase) ||
        extension.Equals(".slnx", StringComparison.OrdinalIgnoreCase) ||
        extension.Equals(".props", StringComparison.OrdinalIgnoreCase) ||
        extension.Equals(".targets", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("packages.lock.json", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("global.json", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("NuGet.config", StringComparison.OrdinalIgnoreCase);
}
static string Hint(string path, string line)
{
    string trimmed = line.TrimStart();
    if (trimmed.StartsWith("//", StringComparison.Ordinal) || trimmed.StartsWith("/*", StringComparison.Ordinal) || trimmed.StartsWith("*", StringComparison.Ordinal))
        return "comment-candidate";
    if (path.EndsWith("/Duration.cs", StringComparison.Ordinal) || path.Contains("Kinematics", StringComparison.Ordinal))
        return "physical-duration-candidate";
    if (path.Contains("Financial", StringComparison.Ordinal) || path.Contains("M6W02C04", StringComparison.Ordinal))
        return "financial-candidate";
    if (Authority(path)) return "dependency-authority-candidate";
    return "unclassified-lexical-candidate";
}
if (Run("git", "rev-parse", "--show-prefix").Trim().Length != 0)
    throw new InvalidOperationException("Run from the repository root.");
Run("git", ["diff", "--exit-code", baseline, "--", ..scope]);
var pinned = Paths(Run("git", ["ls-tree", "-r", "-z", "--name-only", baseline, "--", ..scope]));
var tracked = Paths(Run("git", ["ls-files", "-z", "--", ..scope]));
if (!pinned.SequenceEqual(tracked, StringComparer.Ordinal))
    throw new InvalidOperationException("Tracked scope differs from pinned tree.");
if (tracked.Distinct(StringComparer.Ordinal).Count() != tracked.Length ||
    tracked.Distinct(StringComparer.OrdinalIgnoreCase).Count() != tracked.Length)
    throw new InvalidOperationException("Duplicate or case-colliding tracked paths.");
var selected = tracked.Where(path => path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase) || Authority(path)).ToArray();
string[] required = ["Directory.Build.props",
    "Directory.Packages.props",
    "global.json",
    "dw.tools.math.slnx",
    "src/projects/dw.quantities/ExactRational.cs",
    "src/projects/dw.quantities/ExactRationalBudget.cs",
    "src/projects/dw.quantities/Duration.cs",
    "src/projects/dw.quantities/dw.quantities.csproj",
    "src/projects/dw.quantities/packages.lock.json",
    "src/projects/dw.tools.math.temporal/TemporalInstant.cs",
    "src/projects/dw.tools.math.temporal/SignedElapsedDuration.cs",
    "src/projects/dw.tools.math.temporal/CivilDate.cs",
    "src/projects/dw.tools.math.temporal/CivilTime.cs",
    "src/projects/dw.tools.math.temporal/OffsetCivilDateTime.cs",
    "src/projects/dw.tools.math.temporal/FixedUtcOffset.cs",
    "src/projects/dw.tools.math.temporal/TemporalExactPolicy.cs",
    "src/projects/dw.tools.math.temporal/dw.tools.math.temporal.csproj",
    "src/projects/dw.tools.math.temporal/packages.lock.json",
    "tests/projects/dw.tools.math.temporal.tests/dw.tools.math.temporal.tests.csproj",
    "tests/projects/dw.tools.math.temporal.tests/packages.lock.json",
    "tests/projects/dw.tools.math.temporal.tests/M14IndependentTemporalReferenceTests.cs",
    "tests/projects/dw.tools.math.temporal.tests/M14IndependentTemporalApiTests.cs"];
foreach (string path in required)
    if (!selected.Contains(path, StringComparer.Ordinal)) throw new InvalidOperationException("Missing pinned witness: " + path);
if (!selected.Any(path => Path.GetFileName(path).Equals("NuGet.config", StringComparison.OrdinalIgnoreCase)))
    throw new InvalidOperationException("No NuGet config authority.");
const string oracle = "docs/planning/evidence/m14-temporal-representation-oracles.json";
byte[] oracleBytes = File.ReadAllBytes(oracle);
using (var document = JsonDocument.Parse(oracleBytes))
{
    var root = document.RootElement;
    if (root.GetProperty("schemaVersion").GetInt32() != 1 || root.GetProperty("baseline").GetString() != baseline)
        throw new InvalidOperationException("Oracle identity mismatch");
    var ids = new HashSet<string>(StringComparer.Ordinal);
    var families = new Dictionary<string, int>(StringComparer.Ordinal);
    foreach (var row in root.GetProperty("rows").EnumerateArray())
    {
        if (!ids.Add(row.GetProperty("id").GetString()!) || string.IsNullOrWhiteSpace(row.GetProperty("family").GetString()) ||
            string.IsNullOrWhiteSpace(row.GetProperty("input").GetString()) || string.IsNullOrWhiteSpace(row.GetProperty("expected").GetString()) ||
            string.IsNullOrWhiteSpace(row.GetProperty("basis").GetString()) ||
            row.GetProperty("status").GetString() != "proposed-contract-oracle-not-executed")
            throw new InvalidOperationException("Invalid independent oracle row");
        var family = row.GetProperty("family").GetString()!;
        families[family] = families.GetValueOrDefault(family) + 1;
    }
    if (ids.Count != 76 || families.Count != 9) throw new InvalidOperationException("Oracle row/family count mismatch");
    if (families.GetValueOrDefault("ISO8601/RFC3339 strict candidate") != 11) throw new InvalidOperationException("Oracle family mismatch");
    if (families.GetValueOrDefault("Unix counts and explicit resolution") != 13) throw new InvalidOperationException("Oracle family mismatch");
    if (families.GetValueOrDefault("Resolution and rounding policy candidates") != 8) throw new InvalidOperationException("Oracle family mismatch");
    if (families.GetValueOrDefault("CLR ticks") != 9) throw new InvalidOperationException("Oracle family mismatch");
    if (families.GetValueOrDefault("OLE Automation date candidate") != 6) throw new InvalidOperationException("Oracle family mismatch");
    if (families.GetValueOrDefault("Excel date system candidate") != 10) throw new InvalidOperationException("Oracle family mismatch");
    if (families.GetValueOrDefault("Julian and modified Julian day candidate") != 6) throw new InvalidOperationException("Oracle family mismatch");
    if (families.GetValueOrDefault("NTP era and fractional wire candidate") != 7) throw new InvalidOperationException("Oracle family mismatch");
    if (families.GetValueOrDefault("Unsupported scale and provenance") != 6) throw new InvalidOperationException("Oracle family mismatch");
}
var counts = tokens.ToDictionary(token => token, _ => 0, StringComparer.Ordinal);
string artifactRoot = Path.GetFullPath("build/artifacts/m14-rs812-representation-surface-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(artifactRoot);
string artifact = Path.Combine(artifactRoot, "inventory.jsonl");
using var ledger = new StreamWriter(new FileStream(artifact, FileMode.CreateNew, FileAccess.Write, FileShare.None), new UTF8Encoding(false));
var candidatePaths = new List<string>();
var manifest = new StringBuilder();
int sources = 0, authorities = 0, matchedFiles = 0, rowCount = 0;
foreach (string path in selected)
{
    if (!File.Exists(path)) throw new FileNotFoundException("Missing tracked path", path);
    byte[] bytes = File.ReadAllBytes(path);
    string hash = Sha(bytes);
    bool authority = Authority(path);
    if (authority) authorities++; else sources++;
    var rows = new List<(int Line, string Token, string Hint)>();
    using var reader = new StreamReader(new MemoryStream(bytes, writable: false), new UTF8Encoding(false, true), detectEncodingFromByteOrderMarks: true);
    int lineNumber = 0;
    while (reader.ReadLine() is string line)
    {
        lineNumber++;
        foreach (string token in matcher.Matches(line).Select(match => match.Value).Where(token => exact.Contains(token) || compounds.Any(part => token.Contains(part, StringComparison.Ordinal))).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal))
        {
            rows.Add((lineNumber, token, Hint(path, line)));
            counts[token] = counts.GetValueOrDefault(token) + 1; rowCount++;
        }
    }
    manifest.Append(path).Append('\t').Append(hash).Append('\n');
    if (rows.Count != 0) { matchedFiles++; if (!authority) candidatePaths.Add(path); }
    if (authority || rows.Count != 0)
        ledger.WriteLine(EmitJson(writer =>
        {
            writer.WriteString("path", path);
            writer.WriteString("sha256", hash);
            writer.WriteNumber("byteCount", bytes.Length);
            writer.WriteBoolean("authority", authority);
            writer.WriteStartArray("rows");
            foreach (var row in rows)
            {
                writer.WriteStartObject();
                writer.WriteNumber("line", row.Line);
                writer.WriteString("token", row.Token);
                writer.WriteString("hint", row.Hint);
                writer.WriteEndObject();
            }
            writer.WriteEndArray();
        }));
}
// Only the delivered core identities are mandatory positive witnesses.
// BCL and representation candidates are observations, including zero matches.
// RS786 already observed zero DateTimeOffset matches in its scoped source inventory;
// RS787 separately executed BCL engineering probes outside src/tests.
foreach (string token in new[] { "TemporalInstant", "SignedElapsedDuration", "OffsetCivilDateTime", "CivilDate", "ExactRational", "ExactRationalBudget" })
    if (counts[token] == 0) throw new InvalidOperationException("Missing delivered core lexical witness " + token);
string summary = EmitJson(writer =>
{
    writer.WriteString("baseline", baseline);
    writer.WriteString("scope", "tracked src/tests C# and project/props/targets/lock/config authorities plus root configs");
    writer.WriteString("digestKind", "sha256 of ordinal path-tab-checkout-byte-sha256-LF rows; checkout line endings may differ by platform");
    writer.WriteString("manifestSha256", Sha(Encoding.UTF8.GetBytes(manifest.ToString())));
    writer.WriteString("sdk", Run("dotnet", "--version").Trim());
    writer.WriteString("runtime", RuntimeInformation.FrameworkDescription);
    writer.WriteString("os", RuntimeInformation.OSDescription);
    writer.WriteString("architecture", RuntimeInformation.ProcessArchitecture.ToString());
    writer.WriteNumber("trackedPaths", tracked.Length);
    writer.WriteNumber("selectedPaths", selected.Length);
    writer.WriteNumber("sources", sources);
    writer.WriteNumber("authorities", authorities);
    writer.WriteNumber("matchedFiles", matchedFiles);
    writer.WriteNumber("rows", rowCount);
    writer.WriteStartObject("counts");
    foreach (string token in tokens) writer.WriteNumber(token, counts[token]);
    writer.WriteNumber("distinctMatchedIdentifiers", counts.Count(pair => pair.Value > 0));
    writer.WriteEndObject();
    writer.WriteStartArray("zeroMatchTokens");
    foreach (string token in tokens.Where(token => counts[token] == 0)) writer.WriteStringValue(token);
    writer.WriteEndArray();
    writer.WriteString("oracleSha256", Sha(oracleBytes));
    writer.WriteNumber("frozenRows", 76);
    writer.WriteNumber("oracleFamilies", 9);
    writer.WriteNumber("executedProductOracles", 0);
    writer.WriteString("limitation", "Lexical candidates only; no proof of semantic usage or absence. Independent literals structurally checked but not executed against product.");
});
ledger.WriteLine(summary);
ledger.Dispose();
Console.WriteLine(summary);
Console.WriteLine("inventory=" + Path.GetRelativePath(Directory.GetCurrentDirectory(), artifact) + "; sha256=" + Sha(File.ReadAllBytes(artifact)));
foreach (string path in candidatePaths.Where(path => path.StartsWith("src/", StringComparison.Ordinal)))
    Console.WriteLine("sourceCandidate=" + path);
Console.WriteLine("MATH-RS812-REPRESENTATION-RED|frozenRows=76|families=9|executedProductOracles=0|pinnedInventory=true|PASS");
