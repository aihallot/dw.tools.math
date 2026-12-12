using System.Diagnostics;
using System.Security.Cryptography;

const string archiveSha = "19a0721939061e86911c01efb044a148d5ad40558fe46fe5fd02bf5baf81d243";
const string relativeArchive = "build/artifacts/m14-rs789-nodatime-3.3.7/nodatime.3.3.7.nupkg";
const string acquire = "docs/engineering/AcquireM14NodaTimeCandidate.cs";
const string replay = "docs/engineering/ObserveM14NodaTimeZoneVersionReplay.cs";
const string fixture = "docs/engineering/fixtures/M14NodaTimeZoneVersionReplay.cs";
const string acquisitionMarker = "MATH-RS789-NODATIME-CUSTODY|exactIdentity=true|archiveRetained=true|signatureVerificationExit=0|PASS";
const string replayMarker = "MATH-RS842-NODATIME-REPLAY|locked=true|loadedIdentity=true|frozenReplayRows=7|syntheticVersions=2|explicitReload=true|productOracles=0|PASS";
string repository = Directory.GetCurrentDirectory();
string root = Path.GetFullPath("build/artifacts/m14-rs843-recovery-" + Guid.NewGuid().ToString("N"));
string original = Path.Combine(repository, relativeArchive);
string recovered = Path.Combine(root, relativeArchive);

static void Need(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}
static string Hash(string path)
{
    using var stream = File.OpenRead(path);
    return Convert.ToHexStringLower(SHA256.HashData(stream));
}
static bool Exact(string path) => File.Exists(path) &&
    new FileInfo(path).Length == 810390 && Hash(path) == archiveSha;

bool originalPresent = File.Exists(original);
Need(!originalPresent || Exact(original), "Existing custody does not match the pinned RS789 archive.");
Need(!Directory.Exists(root), "Recovery workspace already exists.");
Directory.CreateDirectory(root);
string[] inputs = [acquire, replay, fixture, "global.json"];
var inputDigests = inputs.ToDictionary(path => path, path => Hash(Path.Combine(repository, path)), StringComparer.Ordinal);
foreach (string path in inputs)
{
    string target = Path.Combine(root, path);
    Directory.CreateDirectory(Path.GetDirectoryName(target)!);
    File.Copy(Path.Combine(repository, path), target, overwrite: false);
    Need(Hash(target) == inputDigests[path], "Recovery source differs: " + path);
}
// Prevent accidental inheritance from the production project above the isolated workspace.
File.WriteAllText(Path.Combine(root, "Directory.Build.props"),
    "<Project><PropertyGroup><BaseOutputPath>$(MSBuildThisFileDirectory)build/outputs/</BaseOutputPath><BaseIntermediateOutputPath>$(MSBuildThisFileDirectory)build/intermediate/</BaseIntermediateOutputPath></PropertyGroup></Project>");
File.WriteAllText(Path.Combine(root, "Directory.Build.targets"), "<Project />");
File.WriteAllText(Path.Combine(root, "Directory.Packages.props"),
    "<Project><PropertyGroup><ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally></PropertyGroup></Project>");
string isolatedCache = Path.Combine(root, "build", "file-app-cache");
Need(!File.Exists(recovered) && !Directory.Exists(isolatedCache), "Recovery did not start without custody or cache.");

async Task<string> Run(string dir, string label, int seconds, params string[] arguments)
{
    var start = new ProcessStartInfo("dotnet")
    {
        WorkingDirectory = dir, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true
    };
    foreach (string argument in arguments) start.ArgumentList.Add(argument);
    start.Environment["NUGET_PACKAGES"] = isolatedCache;
    using var process = Process.Start(start) ?? throw new InvalidOperationException("Cannot start " + label);
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(seconds));
    try { await process.WaitForExitAsync(timeout.Token); }
    catch (OperationCanceledException) { process.Kill(entireProcessTree: true); throw new TimeoutException(label); }
    string output = await stdout;
    Console.WriteLine(output);
    Console.WriteLine(await stderr);
    Need(process.ExitCode == 0, label + " failed: " + process.ExitCode);
    return output;
}
string sdk = (await Run(repository, "repository SDK", 60, "--version")).Trim();
Need(Version.TryParse(sdk, out var version) && version.Major == 11 && version.Minor == 0 &&
    version.Build >= 100 && version.Build < 200, "Expected stable SDK 11.0.1xx.");
Need((await Run(root, "recovery SDK", 60, "--version")).Trim() == sdk, "Recovery SDK differs.");
// The existing acquisition probe uses only the declared exact nuget.org endpoint,
// verifies the signature and creates custody without overwrite. Its destination is
// the fresh workspace, never the canonical historical custody path.
string acquisition = await Run(root, "exact acquisition", 480, "run", "--file", acquire);
Need(acquisition.Contains(acquisitionMarker, StringComparison.Ordinal) &&
    acquisition.Contains("custody=created-without-overwrite", StringComparison.Ordinal) &&
    Exact(recovered), "Recovery failed the independent pinned archive boundary.");
Need(File.Exists(original) == originalPresent && (!originalPresent || Exact(original)), "Historical custody changed.");
Console.WriteLine("MATH-RS843-REACQUIRED|freshCustody=true|exactArchive=true|signatureVerified=true|historicalCustodyPreserved=true|PASS");

// Use the unchanged RS842 runner. It constructs its own fresh local feed,
// locked audited isolated package cache and exact loaded-data checks.
string observation = await Run(root, "recovered locked replay", 900, "run", "--file", replay);
Need(observation.Contains(replayMarker, StringComparison.Ordinal) && Exact(recovered),
    "Recovered archive did not support the exact RS842 locked replay.");
foreach (string path in inputs)
{
    Need(Hash(Path.Combine(repository, path)) == inputDigests[path] &&
        Hash(Path.Combine(root, path)) == inputDigests[path], "Recovery inputs changed: " + path);
}
Need(File.Exists(original) == originalPresent && (!originalPresent || Exact(original)), "Historical custody changed.");
Console.WriteLine("MATH-RS843-RECOVERY-WORKSPACE|path=" + Path.GetRelativePath(repository, root).Replace('\\', '/') +
    "|sdk=" + sdk + "|historicalCustodyPresent=" + originalPresent.ToString().ToLowerInvariant() + "|PASS");
Console.WriteLine("MATH-RS843-NODATIME-RECOVERY|exactReacquisition=true|signatureVerified=true|lockedReplay=true|sameHostSimulation=true|backupAttested=false|productOracles=0|PASS");
return 0;
