using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Xml.Linq;

const string packageName = "nodatime.3.3.7.nupkg";
const string archiveSha = "19a0721939061e86911c01efb044a148d5ad40558fe46fe5fd02bf5baf81d243";
const string dllSha = "65ac20e37ed7c2dcd058588ffa36d50ad26ea22a25eb46c416f7b7a6021867ac";
const string packageKey = "NodaTime/3.3.7";
const string asset = "lib/net8.0/NodaTime.dll";
string repository = Directory.GetCurrentDirectory();
string retained = Path.GetFullPath("build/artifacts/m14-rs789-nodatime-3.3.7/" + packageName);
string root = Path.GetFullPath("build/artifacts/m14-rs790-nodatime-" + Guid.NewGuid().ToString("N"));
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
static bool SamePath(string a, string b) => string.Equals(
    Path.TrimEndingDirectorySeparator(Path.GetFullPath(a)), Path.TrimEndingDirectorySeparator(Path.GetFullPath(b)),
    OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
static async Task<string> Run(string dir, string? cache, params string[] arguments)
{
    var start = new ProcessStartInfo("dotnet")
    {
        WorkingDirectory = dir, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true
    };
    foreach (string argument in arguments) start.ArgumentList.Add(argument);
    if (cache is not null) start.Environment["NUGET_PACKAGES"] = cache;
    using var process = Process.Start(start) ?? throw new InvalidOperationException("Cannot start dotnet");
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    await process.WaitForExitAsync();
    string result = await stdout;
    Console.WriteLine(result);
    Console.WriteLine(await stderr);
    Need(process.ExitCode == 0, "dotnet command failed: " + arguments[0]);
    return result.Trim();
}
Need(new FileInfo(retained).Length == 810390 && Hash(retained) == archiveSha, "RS789 retained archive identity mismatch");
Directory.CreateDirectory(root);
string feed = Path.Combine(root, "feed");
Directory.CreateDirectory(feed);
string copied = Path.Combine(feed, packageName);
File.Copy(retained, copied, overwrite: false);
Need(Hash(copied) == archiveSha, "Local source archive identity mismatch");
string project = Path.Combine(root, "m14-rs790-candidate.csproj");
string config = Path.Combine(root, "NuGet.config");
File.Copy(Path.Combine(repository, "global.json"), Path.Combine(root, "global.json"));
File.WriteAllText(Path.Combine(root, "Directory.Build.props"),
    "<Project><PropertyGroup><BaseOutputPath>$(MSBuildThisFileDirectory)outputs/</BaseOutputPath><BaseIntermediateOutputPath>$(MSBuildThisFileDirectory)intermediate/</BaseIntermediateOutputPath></PropertyGroup></Project>");
File.WriteAllText(Path.Combine(root, "Directory.Build.targets"), "<Project />");
File.WriteAllText(Path.Combine(root, "Directory.Packages.props"),
    "<Project><PropertyGroup><ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally></PropertyGroup></Project>");
File.WriteAllText(project, """
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <LangVersion>15.0</LangVersion>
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
string sdk = await Run(root, null, "--version");
Need(sdk.StartsWith("11.0.1", StringComparison.Ordinal) && Version.TryParse(sdk, out var parsed) && parsed.Major == 11 && parsed.Minor == 0 && parsed.Build >= 100 && parsed.Build < 200, "Unexpected SDK feature band");
string lockPath = Path.Combine(root, "packages.lock.json");
string assetsPath = Path.Combine(root, "intermediate", "project.assets.json");
string first = Path.Combine(root, "cache-initial");
string second = Path.Combine(root, "cache-locked");
string[] RestoreArgs(string cache) =>
    ["restore", project, "--configfile", config, "--source", feed, "--packages", cache, "--use-lock-file", "--no-http-cache",
     "-p:NuGetAudit=true", "-p:NuGetAuditMode=all", "-p:NuGetAuditLevel=low", "-warnaserror"];
string Verify(string cache)
{
    using var locked = JsonDocument.Parse(File.ReadAllBytes(lockPath));
    var frameworks = locked.RootElement.GetProperty("dependencies").EnumerateObject().ToArray();
    Need(frameworks.Length == 1 && frameworks[0].Name == "net11.0", "Lock framework mismatch");
    var packages = frameworks[0].Value.EnumerateObject().ToArray();
    Need(packages.Length == 1 && packages[0].Name == "NodaTime", "Lock graph mismatch");
    var row = packages[0].Value;
    Need(Value(row, "type") == "Direct" && Value(row, "resolved") == "3.3.7", "Lock identity mismatch");
    string requested = Value(row, "requested").Replace(" ", "", StringComparison.Ordinal);
    Need(requested is "[3.3.7]" or "[3.3.7,3.3.7]", "Lock exact range mismatch: " + requested);
    Need(!row.TryGetProperty("dependencies", out var lockDeps) || !lockDeps.EnumerateObject().Any(), "Unexpected locked dependencies");
    string contentHash = Value(row, "contentHash");
    Need(Convert.FromBase64String(contentHash).Length == 64, "Invalid NuGet content hash");
    using var assets = JsonDocument.Parse(File.ReadAllBytes(assetsPath));
    var a = assets.RootElement;
    var targets = a.GetProperty("targets").EnumerateObject().ToArray();
    Need(targets.Length == 1 && targets[0].Name is "net11.0" or ".NETCoreApp,Version=v11.0", "Assets target mismatch");
    var target = targets[0].Value.EnumerateObject().ToArray();
    Need(target.Length == 1 && target[0].Name == packageKey, "Assets graph mismatch");
    var t = target[0].Value;
    Need(!t.TryGetProperty("dependencies", out var deps) || !deps.EnumerateObject().Any(), "Unexpected resolved dependencies");
    foreach (string kind in new[] { "compile", "runtime" })
    {
        var entries = t.GetProperty(kind).EnumerateObject().Select(x => x.Name).ToArray();
        Need(entries.SequenceEqual(new[] { asset }), "Unexpected " + kind + " asset");
    }
    var libs = a.GetProperty("libraries").EnumerateObject().ToArray();
    Need(libs.Length == 1 && libs[0].Name == packageKey && Value(libs[0].Value, "sha512") == contentHash, "Assets content hash mismatch");
    var folders = a.GetProperty("packageFolders").EnumerateObject().ToArray();
    Need(folders.Length == 1 && SamePath(folders[0].Name, cache), "Unexpected package folder");
    string folder = Path.Combine(cache, "nodatime", "3.3.7");
    string cached = Path.Combine(folder, packageName);
    Need(Hash(cached) == archiveSha && Hash(Path.Combine(folder, "lib", "net8.0", "NodaTime.dll")) == dllSha, "Cached archive or selected DLL differs");
    // NuGet stores two distinct hashes for signed packages: raw archive bytes and unsigned content.
    using var metadata = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(folder, ".nupkg.metadata")));
    Need(Value(metadata.RootElement, "contentHash") == contentHash, "Cache metadata content hash mismatch");
    Need(contentHash == "4Rc3zup1sZqtlcgkWZOsjoVbhm+RkDvxrFDJfIxi7nr32ZgzVW+zCTBr827+KG/4r5owpchUjqx8tO4K2ZtpOw==", "RS789 verified package content hash mismatch");
    string archiveSha512;
    using (var stream = File.OpenRead(cached))
        archiveSha512 = Convert.ToBase64String(SHA512.HashData(stream));
    Need(File.ReadAllText(cached + ".sha512").Trim() == archiveSha512, "Cache raw archive SHA-512 mismatch");
    Console.WriteLine($"rawArchiveSha512={archiveSha512}; metadataContentHash={contentHash}; verifiedRS789ContentHash=true");
    Console.WriteLine($"cache={cache}; package={packageKey}; dependencies=0; compile={asset}; runtime={asset}; contentHash={contentHash}; archiveSha256={archiveSha}; dllSha256={dllSha}");
    return contentHash;
}
await Run(root, first, RestoreArgs(first));
string initialHash = Verify(first);
string lockSha = Hash(lockPath);
await Run(root, second, [..RestoreArgs(second), "--locked-mode", "--force"]);
string secondHash = Verify(second);
Need(initialHash == secondHash && Hash(lockPath) == lockSha, "Locked replay identity mismatch");
Need(Hash(retained) == archiveSha && Hash(copied) == archiveSha, "Archive custody drift");
Console.WriteLine($"sdk={sdk}; workspace={Path.GetRelativePath(repository, root)}; projectSha256={Hash(project)}; configSha256={Hash(config)}; lockSha256={lockSha}");
Console.WriteLine("lockBase64=" + Convert.ToBase64String(File.ReadAllBytes(lockPath)));
Console.WriteLine("audit=true; mode=all; level=low; auditSource=nuget.org; warningsAsErrors=true; candidateExecution=deferred");
Console.WriteLine("MATH-RS790-NODATIME-RESTORE|packages=1|dependencies=0|asset=net8.0|lockedReplay=true|audit=true|PASS");
return 0;
