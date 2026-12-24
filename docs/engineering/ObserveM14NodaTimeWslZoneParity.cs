using System.Diagnostics;
using System.Security.Cryptography;

const string archiveSha = "19a0721939061e86911c01efb044a148d5ad40558fe46fe5fd02bf5baf81d243";
const string archiveRelative = "build/artifacts/m14-rs789-nodatime-3.3.7/nodatime.3.3.7.nupkg";
const string recoveryRoot = "build/artifacts/m14-rs843-recovery-ccb714033b624f32bfa022817906f08e";
if (!OperatingSystem.IsWindows())
    throw new PlatformNotSupportedException("RS844 requires the established Windows to default WSL Linux route.");
string repository = Directory.GetCurrentDirectory();
string root = Path.GetFullPath("build/artifacts/m14-rs844-wsl-zone-" + Guid.NewGuid().ToString("N"));
string recovered = Path.Combine(repository, recoveryRoot, archiveRelative);
string retained = Path.Combine(root, archiveRelative);
var probes = new (string Id, string Runner, string Fixture, string[] WindowsMarkers)[]
{
    ("RS839", "docs/engineering/ObserveM14NodaTimeZoneDataIdentity.cs", "docs/engineering/fixtures/M14NodaTimeZoneDataIdentity.cs", new string[]{"MATH-RS839-DATA-IDENTITY|resource=NodaTime.TimeZones.Tzdb.nzd|bytes=132773|nzdSha256=b17c31650e9163761b50645b4ab3806649deb24be55c790857fdd004b5611be3|mappingSha256=03428be03201686ee7fceb73a8eda7c68f1dec81325ab53176fbf6d1c602bb76|tzdb=2026f|mappingVersion=49|mappingTzdbVersion=2021a|mappingRows=505|aliasEntries=597|explicitReload=true|PASS","MATH-RS839-ORACLE|id=D01|PASS","MATH-RS839-ORACLE|id=D02|PASS","MATH-RS839-ORACLE|id=D03|PASS","MATH-RS839-ORACLE|id=H01|PASS","MATH-RS839-ORACLE|id=H02|PASS","MATH-RS839-ORACLE|id=H03|PASS","MATH-RS839-ORACLE|id=H04|PASS","MATH-RS839-ORACLE|id=H05|PASS","MATH-RS839-ORACLE|id=H06|PASS","MATH-RS839-ORACLE|id=H07|PASS","MATH-RS839-ORACLE|id=H08|PASS","MATH-RS839-ORACLE|id=W01|PASS","MATH-RS839-ORACLE|id=W02|PASS","MATH-RS839-ORACLE|id=W03|PASS","MATH-RS839-ORACLE|id=W07|PASS","MATH-RS839-REPLAY|sameDataBytes=true|candidateOracles=15|sourceInstances=3|aliasAuthority=true|PASS","MATH-RS839-NODATIME-DATA|locked=true|loadedIdentity=true|candidateOracles=15|explicitReload=true|productOracles=0|PASS"}),
    ("RS841", "docs/engineering/ObserveM14NodaTimeExactZoneBridge.cs", "docs/engineering/fixtures/M14NodaTimeExactZoneBridge.cs", new string[]{"MATH-RS841-DATA-IDENTITY|resource=NodaTime.TimeZones.Tzdb.nzd|bytes=132773|nzdSha256=b17c31650e9163761b50645b4ab3806649deb24be55c790857fdd004b5611be3|mappingSha256=03428be03201686ee7fceb73a8eda7c68f1dec81325ab53176fbf6d1c602bb76|tzdb=2026f|mappingVersion=49|mappingTzdbVersion=2021a|mappingRows=505|aliasEntries=597|explicitReload=true|PASS","MATH-RS841-ORACLE|id=R01|PASS","MATH-RS841-ORACLE|id=R02|PASS","MATH-RS841-ORACLE|id=R03|PASS","MATH-RS841-ORACLE|id=R04|PASS","MATH-RS841-ORACLE|id=R05|PASS","MATH-RS841-ORACLE|id=R07|PASS","MATH-RS841-ORACLE|id=R08|PASS","MATH-RS841-ORACLE|id=R09|PASS","MATH-RS841-ORACLE|id=R10|PASS","MATH-RS841-ORACLE|id=R11|PASS","MATH-RS841-ORACLE|id=R12|PASS","MATH-RS841-BRIDGE-CONTROLS|negativeFloor=true|localDayBoundary=true|PASS","MATH-RS841-BRIDGE-OBSERVATION|frozenBridgeRows=11|sourceInstances=3|profileRefusalsAreProbePolicy=true|productOracles=0|PASS","MATH-RS841-NODATIME-BRIDGE|locked=true|loadedIdentity=true|frozenBridgeRows=11|extraControls=2|explicitReload=true|productOracles=0|PASS"}),
    ("RS842", "docs/engineering/ObserveM14NodaTimeZoneVersionReplay.cs", "docs/engineering/fixtures/M14NodaTimeZoneVersionReplay.cs", new string[]{"MATH-RS842-DATA-IDENTITY|resource=NodaTime.TimeZones.Tzdb.nzd|bytes=132773|nzdSha256=b17c31650e9163761b50645b4ab3806649deb24be55c790857fdd004b5611be3|mappingSha256=03428be03201686ee7fceb73a8eda7c68f1dec81325ab53176fbf6d1c602bb76|tzdb=2026f|mappingVersion=49|mappingTzdbVersion=2021a|mappingRows=505|aliasEntries=597|explicitReload=true|PASS","MATH-RS842-ORACLE|id=V01|PASS","MATH-RS842-ORACLE|id=V02|PASS","MATH-RS842-ORACLE|id=V03|PASS","MATH-RS842-ORACLE|id=V04|PASS","MATH-RS842-ORACLE|id=V05|PASS","MATH-RS842-ORACLE|id=V06|PASS","MATH-RS842-ORACLE|id=V07|PASS","MATH-RS842-REPLAY-CONTROLS|sameVersionWrongDigest=true|wrongMapping=true|tamperRefused=true|PASS","MATH-RS842-REPLAY-OBSERVATION|frozenReplayRows=7|syntheticVersions=2|probePolicy=true|productOracles=0|PASS","MATH-RS842-NODATIME-REPLAY|locked=true|loadedIdentity=true|frozenReplayRows=7|syntheticVersions=2|explicitReload=true|productOracles=0|PASS"})
};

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

Need(Exact(recovered), "Missing or altered exact RS843 recovered archive: " + recovered);
Need(!Directory.Exists(root), "WSL qualification workspace already exists.");
Directory.CreateDirectory(root);
Directory.CreateDirectory(Path.GetDirectoryName(retained)!);
File.Copy(recovered, retained, overwrite: false);
Need(Exact(retained), "Copied recovered archive differs.");
var inputs = probes.SelectMany(p => new[] { p.Runner, p.Fixture }).Append("global.json").ToArray();
var inputDigests = inputs.ToDictionary(path => path, path => Hash(Path.Combine(repository, path)), StringComparer.Ordinal);
foreach (string path in inputs)
{
    string target = Path.Combine(root, path);
    Directory.CreateDirectory(Path.GetDirectoryName(target)!);
    File.Copy(Path.Combine(repository, path), target, overwrite: false);
    Need(Hash(target) == inputDigests[path], "Copied probe differs: " + path);
}
File.WriteAllText(Path.Combine(root, "Directory.Build.props"),
    "<Project><PropertyGroup><BaseOutputPath>$(MSBuildThisFileDirectory)build/outputs/</BaseOutputPath><BaseIntermediateOutputPath>$(MSBuildThisFileDirectory)build/intermediate/</BaseIntermediateOutputPath></PropertyGroup></Project>");
File.WriteAllText(Path.Combine(root, "Directory.Build.targets"), "<Project />");
File.WriteAllText(Path.Combine(root, "Directory.Packages.props"),
    "<Project><PropertyGroup><ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally></PropertyGroup></Project>");

async Task<string> Wsl(int seconds, string label, params string[] arguments)
{
    var start = new ProcessStartInfo("wsl.exe")
    {
        WorkingDirectory = repository, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true
    };
    foreach (string argument in arguments) start.ArgumentList.Add(argument);
    using var process = Process.Start(start) ?? throw new InvalidOperationException("Default WSL route unavailable: " + label);
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(seconds));
    try { await process.WaitForExitAsync(timeout.Token); }
    catch (OperationCanceledException) { process.Kill(entireProcessTree: true); throw new TimeoutException("WSL " + label); }
    string output = await stdout;
    Console.WriteLine(output);
    Console.WriteLine(await stderr);
    Need(process.ExitCode == 0, "Default WSL " + label + " failed with exit " + process.ExitCode);
    return output;
}
string linuxRoot = (await Wsl(60, "path mapping", "--exec", "wslpath", "-a", "-u", root)).Trim();
Need(linuxRoot.StartsWith("/", StringComparison.Ordinal) && !linuxRoot.Contains('\n') && !linuxRoot.Contains('\r'),
    "Invalid WSL path mapping.");
string kernel = (await Wsl(60, "kernel", "--exec", "uname", "-s")).Trim();
Need(kernel == "Linux", "Expected actual Linux kernel.");
string machine = (await Wsl(60, "machine", "--exec", "uname", "-m")).Trim();
Need(machine.Length > 0 && !machine.Contains('\n'), "Missing Linux machine observation.");
await Wsl(60, "kernel details", "--exec", "uname", "-sr");
string distribution = await Wsl(60, "distribution", "--exec", "cat", "/etc/os-release");
string prettyNameLine = distribution.Split('\n').Select(line => line.Trim())
    .SingleOrDefault(line => line.StartsWith("PRETTY_NAME=", StringComparison.Ordinal))
    ?? throw new InvalidOperationException("Missing Linux distribution PRETTY_NAME.");
string distributionName = prettyNameLine["PRETTY_NAME=".Length..].Trim().Trim('"');
Need(distributionName.Length > 0, "Empty Linux distribution PRETTY_NAME.");

// Same positional shell route as the previously qualified M8 WSL probe.
// The outer file-app cache is local to this new workspace. Each unchanged
// candidate runner additionally creates its own feed and locked package cache.
Task<string> Dotnet(int seconds, string label, params string[] arguments)
{
    var command = new List<string>
    {
        "--exec", "bash", "-lc",
        "cd \"$1\" && shift && export NUGET_PACKAGES=\"$PWD/build/file-app-cache\" && dotnet \"$@\"",
        "bash", linuxRoot
    };
    command.AddRange(arguments);
    return Wsl(seconds, label, command.ToArray());
}
string sdk = (await Dotnet(60, "SDK", "--version")).Trim();
Need(Version.TryParse(sdk, out var version) && version.Major == 11 && version.Minor == 0 &&
    version.Build >= 100 && version.Build < 200, "Default WSL must have stable SDK 11.0.1xx; no installation authorized.");
string runtimeInfo = await Dotnet(60, "runtime information", "--info");
Need(runtimeInfo.Split('\n').Select(line => line.Trim())
    .Any(line => line.StartsWith("OS Platform:", StringComparison.Ordinal) &&
        line["OS Platform:".Length..].Trim() == "Linux"),
    "Expected dotnet runtime platform Linux inside WSL.");
int total = 0;
foreach (var probe in probes)
{
    string output = await Dotnet(600, probe.Id, "run", "--file", probe.Runner);
    string prefix = "MATH-" + probe.Id + "-";
    string[] observed = output.Split('\n').Select(x => x.Trim()).Where(x =>
        x.StartsWith(prefix, StringComparison.Ordinal) &&
        !x.StartsWith(prefix + "ENVIRONMENT|", StringComparison.Ordinal) &&
        !x.StartsWith(prefix + "CANDIDATE-ARTIFACTS|", StringComparison.Ordinal)).ToArray();
    Need(observed.SequenceEqual(probe.WindowsMarkers, StringComparer.Ordinal),
        "Linux/Windows semantic marker mismatch: " + probe.Id);
    string[] environment = output.Split('\n').Select(x => x.Trim()).Where(x =>
        x.StartsWith(prefix + "ENVIRONMENT|", StringComparison.Ordinal)).ToArray();
    // RuntimeInformation.OSDescription commonly returns the distro PRETTY_NAME
    // (for example Ubuntu 24.04.5 LTS), not the kernel name. The explicit Linux
    // kernel and dotnet OS Platform checks above remain mandatory.
    Need(environment.Length == 1, "Missing or duplicate candidate environment: " + probe.Id);
    string[] environmentFields = environment[0].Split('|');
    string osField = environmentFields.SingleOrDefault(field => field.StartsWith("os=", StringComparison.Ordinal))
        ?? throw new InvalidOperationException("Missing candidate OS description: " + probe.Id);
    string architectureField = environmentFields.SingleOrDefault(field => field.StartsWith("architecture=", StringComparison.Ordinal))
        ?? throw new InvalidOperationException("Missing candidate architecture: " + probe.Id);
    Need(environmentFields.Any(field => field.StartsWith("runtime=.NET ", StringComparison.Ordinal)) &&
        architectureField.Length > "architecture=".Length &&
        !osField.Contains("Windows", StringComparison.OrdinalIgnoreCase) &&
        (osField == "os=" + distributionName || osField == "os=Linux" ||
            osField.StartsWith("os=Linux ", StringComparison.Ordinal)),
        "Candidate OS description differs from actual WSL Linux distribution: " + probe.Id + ": " + osField);
    int count = observed.Count(x => x.StartsWith(prefix + "ORACLE|", StringComparison.Ordinal));
    total += count;
    Need(Exact(retained) && Exact(recovered), "Archive identity changed: " + probe.Id);
    Console.WriteLine("MATH-RS844-PLATFORM-PARITY|probe=" + probe.Id + "|rows=" + count +
        "|windowsMarkersEqual=true|linuxRuntime=true|PASS");
}
Need(total == 33, "Expected 33 existing candidate references across three probes.");
foreach (string path in inputs)
    Need(Hash(Path.Combine(repository, path)) == inputDigests[path] &&
        Hash(Path.Combine(root, path)) == inputDigests[path], "Source identity changed: " + path);
Need(Exact(recovered) && Exact(retained), "Recovered archive identity changed.");
Console.WriteLine("MATH-RS844-WSL-WORKSPACE|path=" + Path.GetRelativePath(repository, root).Replace('\\', '/') +
    "|sdk=" + sdk + "|kernel=" + kernel + "|machine=" + machine + "|PASS");
Console.WriteLine("MATH-RS844-NODATIME-WSL|locked=true|audit=true|recoveredArchive=true|windowsMarkerParity=true|candidateRows=33|productOracles=0|PASS");
return 0;
