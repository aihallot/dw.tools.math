#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Xml.Linq;

if (args is not ["--check"]) throw new ArgumentException("Expected --check.");
const string packetPath = "docs/coordination/handovers/dt-math-pkg-id-001-rs637.json";
const string oraclePath = "docs/planning/evidence/m15-minimal-wire-oracles-rs640.json";
const string fixturePath = "docs/engineering/fixtures/M15WireBinaryConsumer.cs";
const string core = "dw.quantities";
const string expression = "dw.quantities.expression";
const string standard = "dw.quantities.standard";
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS649: " + detail);
}
static string Text(JsonElement row, string key) => row.GetProperty(key).GetString() ?? throw new InvalidDataException("Missing " + key);
static string Hash(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));
static string Sha(string file) => Hash(File.ReadAllBytes(file));
using var packet = JsonDocument.Parse(File.ReadAllBytes(packetPath));
var snapshot = packet.RootElement.GetProperty("snapshots").EnumerateArray().Single(x =>
    Text(x, "path") == "docs/planning/data-transition/evidence/RS553-math-recipient-qualified-handoff.json");
using var handoff = JsonDocument.Parse(Convert.FromBase64String(Text(snapshot, "contentBase64")));
var authority = handoff.RootElement;
var packages = authority.GetProperty("packages").EnumerateArray().ToArray();
Need(packages.Length == 3 && packages.Select(x => Text(x, "id")).Order(StringComparer.Ordinal)
    .SequenceEqual(new[] { core, expression, standard }.Order(StringComparer.Ordinal), StringComparer.Ordinal), "historical package roster");
var lockAuthority = authority.GetProperty("lock");
var lockBytes = Convert.FromBase64String(Text(lockAuthority, "base64"));
var lockHash = Hash(lockBytes);
Need(lockHash == "e83143954e22ecf0e04dec7d867a479e62ed5dd5c0da1eb96242ec777f3f19e3" && lockHash == Text(lockAuthority, "sha256"), "historical lock identity");
using var locked = JsonDocument.Parse(lockBytes);
var lockRows = locked.RootElement.GetProperty("dependencies").GetProperty("net11.0");
Need(lockRows.EnumerateObject().Count() == 3, "historical lock roster");
foreach (var pkg in packages)
{
    var row = lockRows.GetProperty(Text(pkg, "id"));
    Need(Text(row, "resolved") == Text(pkg, "version") && Text(row, "contentHash") == Text(pkg, "nugetContentHash"), "retained lock identity");
}
using var oracle = JsonDocument.Parse(File.ReadAllBytes(oraclePath));
Need(Text(oracle.RootElement, "status") == "expected-only-not-executed" &&
    oracle.RootElement.GetProperty("positive").GetArrayLength() == 12 &&
    oracle.RootElement.GetProperty("negative").GetArrayLength() == 35 &&
    oracle.RootElement.GetProperty("additionalByteVectors").GetArrayLength() == 4, "oracle roster");
var fixtureHash = Sha(fixturePath);
var oracleHash = Sha(oraclePath);
Console.WriteLine("MATH-RS649-FROZEN|fixtureSha256=" + fixtureHash + "|oracleSha256=" + oracleHash + "|fixtureExecuted=false|PASS");

var shared = Environment.GetEnvironmentVariable("NUGET_LOCAL");
Need(!string.IsNullOrWhiteSpace(shared) && Path.IsPathFullyQualified(shared) && Directory.Exists(shared), "existing absolute NUGET_LOCAL required");
Need((File.GetAttributes(shared!) & FileAttributes.ReparsePoint) == 0, "redirected shared feed");
var root = Path.GetFullPath(Path.Combine("build", "artifacts", "m15-rs649-" + Guid.NewGuid().ToString("N")));
var complete = Path.Combine(root, "feed-complete");
var missing = Path.Combine(root, "feed-missing");
Directory.CreateDirectory(complete);
Directory.CreateDirectory(missing);
byte[] Physical(JsonElement pkg)
{
    var path = Path.Combine(shared!, Text(pkg, "fileName"));
    var info = new FileInfo(path);
    Need(info.Exists && (info.Attributes & FileAttributes.ReparsePoint) == 0 && info.Length == pkg.GetProperty("bytes").GetInt32(), "historical archive length/path");
    var bytes = File.ReadAllBytes(path);
    Need(Hash(bytes) == Text(pkg, "sha256"), "historical archive identity: " + Text(pkg, "id"));
    return bytes;
}
foreach (var pkg in packages)
{
    var bytes = Physical(pkg);
    File.WriteAllBytes(Path.Combine(complete, Text(pkg, "fileName")), bytes);
    if (Text(pkg, "id") != core) File.WriteAllBytes(Path.Combine(missing, Text(pkg, "fileName")), bytes);
}
Need(Directory.GetFiles(complete, "*.nupkg").Length == 3 && Directory.GetFiles(missing, "*.nupkg").Length == 2, "isolated snapshots");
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
var standardVersion = Text(packages.Single(x => Text(x, "id") == standard), "version");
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
    File.WriteAllText(Path.Combine(dir, "Program.cs"), """
using dw.quantities;
using dw.quantities.standard;
Console.WriteLine(typeof(ExactRationalWireCodec).FullName);
Console.WriteLine(typeof(ExactQuantityWireCodec).FullName);
Console.WriteLine(typeof(ExactQuantityWireValue).FullName);
""");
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
        var id = Text(pkg, "id");
        var version = Text(pkg, "version");
        var folder = Path.Combine(w.Cache, id, version);
        Need(Sha(Path.Combine(folder, Text(pkg, "fileName"))) == Text(pkg, "sha256") &&
            Sha(Path.Combine(folder, "lib", "net10.0", id + ".dll")) == Text(pkg, "dllSha256"), "restored exact archive/DLL: " + id);
    }
    Console.WriteLine("MATH-RS649-LOCK|phase=" + phase + "|packages=3|sha256=" + lockHash + "|PASS");
}
static string[] Errors(string output) => Regex.Matches(output, @"\berror\s+((?:NU|CS|MSB|NETSDK)\d+)\b", RegexOptions.CultureInvariant)
    .Select(match => match.Groups[1].Value).Distinct(StringComparer.Ordinal).ToArray();
var baseline = Workspace("historical", complete, lockBytes);
var sdk = Run(baseline.Dir, baseline.Cache, "--version");
Need(sdk.Exit == 0 && sdk.Output.Trim() == "11.0.100", "SDK identity: " + sdk.Output);
var restored = Restore(baseline, complete);
Need(restored.Exit == 0, "historical locked restore: " + restored.Output);
VerifyRecovered(baseline, "historical");
var compiled = Run(baseline.Dir, baseline.Cache, "build", baseline.Project, "-c", "Release", "--no-restore", "-warnaserror");
var compilerCodes = Errors(compiled.Output);
Need(compiled.Exit != 0 && compilerCodes.SequenceEqual(new[] { "CS0246" }, StringComparer.Ordinal) &&
    new[] { "ExactRationalWireCodec", "ExactQuantityWireCodec", "ExactQuantityWireValue" }.All(x => compiled.Output.Contains(x, StringComparison.Ordinal)),
    "expected historical missing wire API refusal: " + compiled.Output);
Console.WriteLine("MATH-RS649-REFUSAL|case=historical-wire-compile|code=CS0246|types=3|exit=" + compiled.Exit + "|PASS");
var missingCase = Workspace("missing-core", missing, lockBytes);
var missingResult = Restore(missingCase, missing);
var missingCodes = Errors(missingResult.Output);
Need(missingResult.Exit != 0 && missingCodes.Length > 0 && missingCodes.All(x => x is "NU1101" or "NU1102") &&
    missingResult.Output.Contains(core, StringComparison.OrdinalIgnoreCase) && Sha(missingCase.Lock) == lockHash,
    "missing exact core refusal: " + missingResult.Output);
Console.WriteLine("MATH-RS649-REFUSAL|case=missing-exact-transitive|codes=" + string.Join(",", missingCodes) + "|exit=" + missingResult.Exit + "|lockUnchanged=true|PASS");
var altered = JsonNode.Parse(lockBytes) ?? throw new InvalidDataException("missing lock");
altered["dependencies"]!["net11.0"]![core]!["contentHash"] = Convert.ToBase64String(new byte[64]);
var alteredBytes = System.Text.Encoding.UTF8.GetBytes(altered.ToJsonString());
var alteredCase = Workspace("changed-hash", complete, alteredBytes);
var alteredResult = Restore(alteredCase, complete);
var alteredCodes = Errors(alteredResult.Output);
Need(alteredResult.Exit != 0 && alteredCodes.SequenceEqual(new[] { "NU1403" }, StringComparer.Ordinal) &&
    alteredResult.Output.Contains(core, StringComparison.OrdinalIgnoreCase) && Sha(alteredCase.Lock) == Hash(alteredBytes),
    "altered content hash refusal: " + alteredResult.Output);
Console.WriteLine("MATH-RS649-REFUSAL|case=changed-content-hash|code=NU1403|exit=" + alteredResult.Exit + "|lockUnchanged=true|PASS");
var recovery = Workspace("recovery", complete, lockBytes);
var recovered = Restore(recovery, complete);
Need(recovered.Exit == 0, "same exact lock recovery: " + recovered.Output);
VerifyRecovered(recovery, "recovery");
foreach (var pkg in packages)
{
    _ = Physical(pkg);
    Need(Sha(Path.Combine(complete, Text(pkg, "fileName"))) == Text(pkg, "sha256"), "snapshot preservation");
}
Need(Sha(fixturePath) == fixtureHash && Sha(oraclePath) == oracleHash, "frozen fixture/oracle preservation");
Console.WriteLine("MATH-RS649-ACQUISITION|sdk=11.0.100|historicalPackages=3|refusals=3|recoveries=1|freshCaches=4|audit=true|feedRechecked=true|fixtureExecuted=false|candidateBuilt=false|publication=false|PASS");
