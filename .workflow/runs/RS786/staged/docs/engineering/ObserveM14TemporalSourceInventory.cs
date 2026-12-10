using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

const string baseline = "4d7d445fb4c8d1de42123a42bf5ce28a3253c651";
string[] scope = ["src", "tests", "Directory.Build.props", "Directory.Build.targets", "Directory.Packages.props", "global.json", "NuGet.config", "NuGet.Config"];
string[] tokens = ["DateTime", "DateTimeOffset", "DateOnly", "TimeOnly", "TimeSpan", "TimeZoneInfo", "TimeProvider", "Duration", "NodaTime", "FinancialDayCountConvention64", "BoundedDatedFinancialMath64", "Actual365Fixed"];
var matcher = new Regex(@"(?<![\p{L}\p{N}_])(?:" + string.Join("|", tokens.Select(Regex.Escape)) + @")(?![\p{L}\p{N}_])", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(2));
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
static void EmitJson(Action<Utf8JsonWriter> write)
{
    using var stream = new MemoryStream();
    using (var writer = new Utf8JsonWriter(stream))
    {
        writer.WriteStartObject();
        write(writer);
        writer.WriteEndObject();
        writer.Flush();
    }
    Console.WriteLine(Encoding.UTF8.GetString(stream.ToArray()));
}
static bool Authority(string path)
{
    string name = Path.GetFileName(path);
    string extension = Path.GetExtension(path);
    return extension.Equals(".csproj", StringComparison.OrdinalIgnoreCase) ||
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
string[] required = ["Directory.Build.props", "Directory.Packages.props", "global.json",
    "src/projects/dw.quantities/Duration.cs", "src/projects/dw.quantities/DimensionVector.cs",
    "src/projects/dw.quantities/ExactRational.cs", "src/projects/dw.quantities/dw.quantities.csproj",
    "src/projects/dw.quantities/packages.lock.json", "src/projects/dw.tools.math.scientific/ExactKinematics.cs",
    "src/projects/dw.tools.math.scientific/BoundedFinancialMath64.cs",
    "src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj",
    "src/projects/dw.tools.math.scientific/packages.lock.json",
    "tests/projects/dw.quantities.tests/M16KinematicsNominalGreenTests.cs",
    "tests/projects/dw.tools.math.scientific.tests/BoundedFinancialMath64AliasTests.cs"];
foreach (string path in required)
    if (!selected.Contains(path, StringComparer.Ordinal)) throw new InvalidOperationException("Missing pinned witness: " + path);
if (!selected.Any(path => Path.GetFileName(path).Equals("NuGet.config", StringComparison.OrdinalIgnoreCase)))
    throw new InvalidOperationException("No NuGet config authority.");
var counts = tokens.ToDictionary(token => token, _ => 0, StringComparer.Ordinal);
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
        foreach (string token in matcher.Matches(line).Select(match => match.Value).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal))
        {
            rows.Add((lineNumber, token, Hint(path, line)));
            counts[token]++; rowCount++;
        }
    }
    manifest.Append(path).Append('\t').Append(hash).Append('\n');
    if (rows.Count != 0) matchedFiles++;
    if (authority || rows.Count != 0)
        EmitJson(writer =>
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
        });
}
foreach (string token in new[] { "Duration", "DateOnly", "FinancialDayCountConvention64" })
    if (counts[token] == 0) throw new InvalidOperationException("Missing expected lexical witness " + token);
EmitJson(writer =>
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
    writer.WriteEndObject();
    writer.WriteString("limitation", "Lexical candidates only, one row per line and token; no proof of semantic usage or absence outside scope.");
});
Console.WriteLine("RS786 temporal source inventory PASS");
