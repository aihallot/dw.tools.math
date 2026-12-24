using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Xml.Linq;

const string packageName = "nodatime.3.3.7.nupkg";
const string archiveSha = "19a0721939061e86911c01efb044a148d5ad40558fe46fe5fd02bf5baf81d243";
const string dllSha = "65ac20e37ed7c2dcd058588ffa36d50ad26ea22a25eb46c416f7b7a6021867ac";
const string lockSha = "414be04465c2c633728aa22f2de7e087b853e7d211a7600fe6dc266a48e912b3";
const string contentHash = "4Rc3zup1sZqtlcgkWZOsjoVbhm+RkDvxrFDJfIxi7nr32ZgzVW+zCTBr827+KG/4r5owpchUjqx8tO4K2ZtpOw==";
const string lockBase64 = "ew0KICAidmVyc2lvbiI6IDEsDQogICJkZXBlbmRlbmNpZXMiOiB7DQogICAgIm5ldDExLjAiOiB7DQogICAgICAiTm9kYVRpbWUiOiB7DQogICAgICAgICJ0eXBlIjogIkRpcmVjdCIsDQogICAgICAgICJyZXF1ZXN0ZWQiOiAiWzMuMy43LCAzLjMuN10iLA0KICAgICAgICAicmVzb2x2ZWQiOiAiMy4zLjciLA0KICAgICAgICAiY29udGVudEhhc2giOiAiNFJjM3p1cDFzWnF0bGNna1daT3Nqb1ZiaG0rUmtEdnhyRkRKZkl4aTducjMyWmd6VlcrekNUQnI4MjcrS0cvNHI1b3dwY2hVanF4OHRPNEsyWnRwT3c9PSINCiAgICAgIH0NCiAgICB9DQogIH0NCn0=";
const string fixture = "docs/engineering/fixtures/M14NodaTimeZoneVersionReplay.cs";
string repository = Directory.GetCurrentDirectory();
string retained = Path.GetFullPath("build/artifacts/m14-rs789-nodatime-3.3.7/" + packageName);
string root = Path.GetFullPath("build/artifacts/m14-rs842-nodatime-" + Guid.NewGuid().ToString("N"));
static void Need(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}
static string Hash(string path)
{
    using var stream = File.OpenRead(path);
    return Convert.ToHexStringLower(SHA256.HashData(stream));
}
static string Value(JsonElement element, string property) =>
    element.GetProperty(property).GetString() ?? throw new InvalidOperationException("Missing string " + property);
static async Task<string> Run(string dir, string cache, params string[] arguments)
{
    var start = new ProcessStartInfo("dotnet")
    {
        WorkingDirectory = dir, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true
    };
    foreach (string argument in arguments) start.ArgumentList.Add(argument);
    start.Environment["NUGET_PACKAGES"] = cache;
    using var process = Process.Start(start) ?? throw new InvalidOperationException("Cannot start dotnet");
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(180));
    try { await process.WaitForExitAsync(timeout.Token); }
    catch (OperationCanceledException) { process.Kill(entireProcessTree: true); throw new TimeoutException(arguments[0]); }
    string output = await stdout;
    Console.WriteLine(output);
    Console.WriteLine(await stderr);
    Need(process.ExitCode == 0, "dotnet command failed: " + arguments[0]);
    return output;
}
Need(new FileInfo(retained).Length == 810390 && Hash(retained) == archiveSha, "RS789 retained archive identity mismatch");
string fixtureSha = Hash(fixture);
Directory.CreateDirectory(root);
string feed = Path.Combine(root, "feed");
string cache = Path.Combine(root, "cache");
Directory.CreateDirectory(feed);
string copied = Path.Combine(feed, packageName);
File.Copy(retained, copied, overwrite: false);
string project = Path.Combine(root, "m14-rs842-candidate.csproj");
string config = Path.Combine(root, "NuGet.config");
string lockPath = Path.Combine(root, "packages.lock.json");
File.WriteAllBytes(lockPath, Convert.FromBase64String(lockBase64));
Need(Hash(lockPath) == lockSha, "RS790 lock bytes mismatch");
File.Copy(Path.Combine(repository, "global.json"), Path.Combine(root, "global.json"));
File.Copy(fixture, Path.Combine(root, "Program.cs"));
File.WriteAllText(Path.Combine(root, "Directory.Build.props"),
    "<Project><PropertyGroup><BaseOutputPath>$(MSBuildThisFileDirectory)outputs/</BaseOutputPath><BaseIntermediateOutputPath>$(MSBuildThisFileDirectory)intermediate/</BaseIntermediateOutputPath></PropertyGroup></Project>");
File.WriteAllText(Path.Combine(root, "Directory.Build.targets"), "<Project />");
File.WriteAllText(Path.Combine(root, "Directory.Packages.props"),
    "<Project><PropertyGroup><ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally></PropertyGroup></Project>");
File.WriteAllText(project, """
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0</TargetFramework>
    <LangVersion>15.0</LangVersion>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <RestorePackagesWithLockFile>true</RestorePackagesWithLockFile>
    <NuGetAudit>true</NuGetAudit>
    <NuGetAuditMode>all</NuGetAuditMode>
    <NuGetAuditLevel>low</NuGetAuditLevel>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>
  <ItemGroup><PackageReference Include="NodaTime" Version="[3.3.7]" /></ItemGroup>
</Project>
""");
new XDocument(new XElement("configuration",
    new XElement("packageSources", new XElement("clear"), new XElement("add", new XAttribute("key", "candidate"), new XAttribute("value", feed))),
    new XElement("fallbackPackageFolders", new XElement("clear")),
    new XElement("auditSources", new XElement("clear"), new XElement("add", new XAttribute("key", "nuget.org"), new XAttribute("value", "https://api.nuget.org/v3/index.json"), new XAttribute("protocolVersion", "3"))))).Save(config);
string sdk = (await Run(repository, cache, "--version")).Trim();
Need(Version.TryParse(sdk, out var version) && version.Major == 11 && version.Minor == 0 && version.Build >= 100 && version.Build < 200,
    "Expected stable SDK 11.0.1xx");
Need((await Run(root, cache, "--version")).Trim() == sdk, "Isolated SDK differs");
await Run(root, cache, "restore", project, "--configfile", config, "--source", feed, "--packages", cache, "--locked-mode", "--no-http-cache",
    "-p:NuGetAudit=true", "-p:NuGetAuditMode=all", "-p:NuGetAuditLevel=low", "-warnaserror");
Need(Hash(lockPath) == lockSha, "Locked restore altered RS790 lock");
using (var assets = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root, "intermediate", "project.assets.json"))))
{
    var a = assets.RootElement;
    var targets = a.GetProperty("targets").EnumerateObject().ToArray();
    Need(targets.Length == 1 && targets[0].Name is "net11.0" or ".NETCoreApp,Version=v11.0", "Unexpected target");
    var rows = targets[0].Value.EnumerateObject().ToArray();
    Need(rows.Length == 1 && rows[0].Name == "NodaTime/3.3.7", "Unexpected dependency graph");
    var row = rows[0].Value;
    Need(!row.TryGetProperty("dependencies", out var deps) || !deps.EnumerateObject().Any(), "Unexpected dependency");
    foreach (string kind in new[] { "compile", "runtime" })
        Need(row.GetProperty(kind).EnumerateObject().Select(x => x.Name).SequenceEqual(new[] { "lib/net8.0/NodaTime.dll" }), "Unexpected " + kind + " asset");
    var libraries = a.GetProperty("libraries").EnumerateObject().ToArray();
    Need(libraries.Length == 1 && libraries[0].Name == "NodaTime/3.3.7" && Value(libraries[0].Value, "sha512") == contentHash, "Assets content hash mismatch");
    var folders = a.GetProperty("packageFolders").EnumerateObject().ToArray();
    Need(folders.Length == 1 && string.Equals(Path.TrimEndingDirectorySeparator(Path.GetFullPath(folders[0].Name)),
        Path.TrimEndingDirectorySeparator(cache), OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal), "Unexpected package folder");
}
string package = Path.Combine(cache, "nodatime", "3.3.7");
Need(Hash(Path.Combine(package, packageName)) == archiveSha && Hash(Path.Combine(package, "lib", "net8.0", "NodaTime.dll")) == dllSha, "Cached package or asset differs");
using (var metadata = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(package, ".nupkg.metadata"))))
    Need(Value(metadata.RootElement, "contentHash") == contentHash, "Cached content hash differs");
await Run(root, cache, "build", project, "--configuration", "Release", "--no-restore", "-warnaserror");
string assembly = Path.Combine(root, "outputs", "Release", "net11.0", "m14-rs842-candidate.dll");
Need(Hash(Path.Combine(Path.GetDirectoryName(assembly)!, "NodaTime.dll")) == dllSha, "Built consumer candidate DLL differs");
string observed = await Run(root, cache, assembly);
string[] markers = observed.Split('\n').Select(x => x.Trim()).Where(x => x.StartsWith("MATH-RS842-ORACLE|", StringComparison.Ordinal)).ToArray();
string[] expectedIds = ["V01","V02","V03","V04","V05","V06","V07"];
Need(markers.SequenceEqual(expectedIds.Select(id => "MATH-RS842-ORACLE|id=" + id + "|PASS"), StringComparer.Ordinal),
    "Independent candidate oracle identities differ");
string dataPath = Path.Combine(root, "tzdb.nzd");
string mappingPath = Path.Combine(root, "windows-mapping.json");
Need(File.Exists(dataPath) && File.Exists(mappingPath), "Missing exact rule/mapping artifacts");
Need(new FileInfo(dataPath).Length == 132773 && Hash(dataPath) == "b17c31650e9163761b50645b4ab3806649deb24be55c790857fdd004b5611be3" &&
    Hash(mappingPath) == "03428be03201686ee7fceb73a8eda7c68f1dec81325ab53176fbf6d1c602bb76", "RS840 pinned exact data identity differs");
string syntheticA = Path.Combine(root, "synthetic-a.txt");
string syntheticB = Path.Combine(root, "synthetic-b.txt");
Need(File.Exists(syntheticA) && Hash(syntheticA) == "7af69fd16ec4d1fa1341546a93edab77bd9fc6663bd73425dbb8cee977608d9a" &&
    File.Exists(syntheticB) && Hash(syntheticB) == "08c5c35650ec870d3e47f28cd7ef569a1a2fb8900947bda351c94f8d5f061375", "Synthetic authority identity differs");
Need(observed.Contains("MATH-RS842-REPLAY-CONTROLS|sameVersionWrongDigest=true|wrongMapping=true|tamperRefused=true|PASS", StringComparison.Ordinal),
    "Missing exact identity refusal controls");
Need(observed.Contains("|nzdSha256=" + Hash(dataPath) + "|", StringComparison.Ordinal) &&
    observed.Contains("|mappingSha256=" + Hash(mappingPath) + "|", StringComparison.Ordinal), "Artifact identity differs from loaded observation");
Console.WriteLine("MATH-RS842-CANDIDATE-ARTIFACTS|nzd=" + Path.GetRelativePath(repository, dataPath).Replace('\\','/') +
    "|mapping=" + Path.GetRelativePath(repository, mappingPath).Replace('\\','/') + "|PASS");
Need(Hash(lockPath) == lockSha && Hash(retained) == archiveSha && Hash(copied) == archiveSha &&
    Hash(fixture) == fixtureSha && Hash(Path.Combine(root, "Program.cs")) == fixtureSha, "Post-execution identity drift");
Console.WriteLine($"workspace={Path.GetRelativePath(repository, root)}; lockSha256={lockSha}; fixtureSha256={fixtureSha}; archiveSha256={archiveSha}; dllSha256={dllSha}; audit=true");
Console.WriteLine("MATH-RS842-NODATIME-REPLAY|locked=true|loadedIdentity=true|frozenReplayRows=7|syntheticVersions=2|explicitReload=true|productOracles=0|PASS");
return 0;
