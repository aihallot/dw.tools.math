#:property PublishAot=false
using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Xml.Linq;

const string quantities = "dw.quantities";
const string ir = "dw.tools.math.ir";
const string numerics = "dw.tools.math.numerics";
const string statistics = "dw.tools.math.statistics";
const string temporal = "dw.tools.math.temporal";
const string temporalStatistics = "dw.tools.math.temporal.statistics";
var packages = new (string Id, string Version, string[] Dependencies)[]
{
    (quantities, "0.2.0-preview.1", []),
    (ir, "0.3.0-preview.1", [quantities]),
    (numerics, "0.4.0-preview.4", [ir]),
    (statistics, "0.4.0-preview.6", [quantities, numerics]),
    (temporal, "0.1.0-preview.1", [quantities]),
    (temporalStatistics, "0.1.0-preview.1", [temporal, statistics])
};
var versions = packages.ToDictionary(p => p.Id, p => p.Version, StringComparer.Ordinal);
var root = Directory.GetCurrentDirectory();
Need(File.Exists(Path.Combine(root, "dw.tools.math.slnx")), "repository root required");
var scratch = Path.Combine(root, "build", "artifacts", "rs973-package-graph", Guid.NewGuid().ToString("N"));
var feed = Directory.CreateDirectory(Path.Combine(scratch, "feed")).FullName;
var archives = new Dictionary<string, string>(StringComparer.Ordinal);
var audit = new[] { "-p:NuGetAudit=true", "-p:NuGetAuditMode=all", "-p:NuGetAuditLevel=low", "-warnaserror" };

foreach (var package in packages)
{
    var project = Path.Combine(root, "src", "projects", package.Id, package.Id + ".csproj");
    Dotnet(root, ["pack", project, "--configuration", "Release", "--output", feed,
        "-p:RestoreLockedMode=true", .. audit]);
    var archive = Path.Combine(feed, package.Id + "." + package.Version + ".nupkg");
    Need(File.Exists(archive), "missing candidate " + package.Id);
    archives.Add(package.Id, archive);
    using var zip = ZipFile.OpenRead(archive);
    var manifest = zip.Entries.Single(e => e.FullName.EndsWith(".nuspec", StringComparison.Ordinal));
    using var stream = manifest.Open();
    var xml = XDocument.Load(stream);
    var metadata = xml.Descendants().Single(e => e.Name.LocalName == "metadata");
    string Value(string key) => metadata.Elements().Single(e => e.Name.LocalName == key).Value;
    Need(Value("id") == package.Id && Value("version") == package.Version, "candidate identity");
    var groups = metadata.Descendants().Where(e => e.Name.LocalName == "group").ToArray();
    Need(groups.Length == 1 && (string?)groups[0].Attribute("targetFramework") is "net11.0" or ".NETCoreApp11.0" or ".NETCoreApp,Version=v11.0", "target framework: " + package.Id);
    var dependencies = groups[0].Elements().Where(e => e.Name.LocalName == "dependency")
        .ToDictionary(e => (string)e.Attribute("id")!, e => (string)e.Attribute("version")!, StringComparer.Ordinal);
    Need(dependencies.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(package.Dependencies), "nuspec closure: " + package.Id);
    foreach (var dependency in dependencies)
    {
        var v = versions[dependency.Key];
        Need(dependency.Value == v || dependency.Value.Replace(" ", "", StringComparison.Ordinal) == "[" + v + ",)" ||
            dependency.Value == "[" + v + "]", "nuspec version: " + dependency.Key);
    }
    Need(zip.GetEntry("lib/net11.0/" + package.Id + ".dll") is not null, "candidate assembly " + package.Id);
    Console.WriteLine("CANDIDATE " + package.Id + " " + package.Version + " SHA256=" + Sha(archive));
}
Need(Directory.GetFiles(feed, "*.nupkg").Length == packages.Length, "unexpected feed content");

var config = Path.Combine(scratch, "NuGet.Config");
new XDocument(new XElement("configuration",
    new XElement("packageSources", new XElement("clear"), new XElement("add", new XAttribute("key", "candidate"), new XAttribute("value", feed))),
    new XElement("auditSources", new XElement("clear"), new XElement("add", new XAttribute("key", "nuget.org"), new XAttribute("value", "https://api.nuget.org/v3/index.json")))))
    .Save(config);
File.WriteAllText(Path.Combine(scratch, "Directory.Build.props"), """
<Project>
  <PropertyGroup>
    <BaseOutputPath>$(MSBuildThisFileDirectory)out/bin/$(MSBuildProjectName)/</BaseOutputPath>
    <BaseIntermediateOutputPath>$(MSBuildThisFileDirectory)out/obj/$(MSBuildProjectName)/</BaseIntermediateOutputPath>
  </PropertyGroup>
</Project>
""");
File.WriteAllText(Path.Combine(scratch, "Directory.Packages.props"), "<Project><PropertyGroup><ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally></PropertyGroup></Project>");

Consumer("statistics-probe", statistics, [quantities, ir, numerics, statistics], """
using Dw.Tools.Math.Statistics;
var result = DescriptiveStatistics64.Analyze(new double[] { 1, 2, 3, 4 });
if (result.Count != 4 || result.Sum != 10 || result.Mean != 2.5 || result.PopulationVariance != 1.25)
    throw new InvalidOperationException("Statistics package oracle");
Console.WriteLine("STATISTICS-PACKAGE-PASS");
""");
Consumer("temporal-statistics-probe", temporalStatistics, packages.Select(p => p.Id).ToArray(), """
using dw.quantities;
using Dw.Tools.Math.Temporal;
using Dw.Tools.Math.Temporal.Statistics;
TemporalInstant Point(long n) => new(TemporalInstant.UniformUnixSecondsScaleId, new ExactRational(n, 1));
var result = WindowedSeriesOperations64.AggregateUnweighted(
    new InstantInterval[] { new(Point(0), Point(10)) },
    new WindowedSeriesSample64[] { new(Point(0), 2), new(Point(9), 4), new(Point(10), 8) }, 16, 16);
if (result.ProvidedCount != 3 || result.ExcludedCount != 1 || result.Buckets.Single().Count != 2 ||
    result.Buckets.Single().Statistics?.Mean != 3)
    throw new InvalidOperationException("Temporal Statistics package oracle");
Console.WriteLine("TEMPORAL-STATISTICS-PACKAGE-PASS");
""");
Console.WriteLine("MATH-RS973:PACKAGES=6;SOURCE-FREE-CONSUMERS=2;LOCKED-REPLAY=PASS;PUBLICATION=false");

void Consumer(string name, string direct, string[] expected, string program)
{
    var directory = Directory.CreateDirectory(Path.Combine(scratch, name)).FullName;
    var cache = Directory.CreateDirectory(Path.Combine(directory, "cache")).FullName;
    var project = Path.Combine(directory, name + ".csproj");
    File.WriteAllText(project, $"""
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0</TargetFramework>
    <LangVersion>15.0</LangVersion>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    <ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally>
    <RestorePackagesWithLockFile>true</RestorePackagesWithLockFile>
    <RestorePackagesPath>{System.Security.SecurityElement.Escape(cache)}</RestorePackagesPath>
    <NuGetAudit>true</NuGetAudit>
    <NuGetAuditMode>all</NuGetAuditMode>
    <NuGetAuditLevel>low</NuGetAuditLevel>
    <IsPackable>false</IsPackable>
  </PropertyGroup>
  <ItemGroup><PackageReference Include="{direct}" Version="[{versions[direct]}]" /></ItemGroup>
</Project>
""");
    File.WriteAllText(Path.Combine(directory, "Program.cs"), program);
    Dotnet(directory, ["restore", project, "--configfile", config, "--packages", cache, "--use-lock-file", .. audit]);
    var lockPath = Path.Combine(directory, "packages.lock.json");
    var lockHash = Sha(lockPath);
    using (var doc = JsonDocument.Parse(File.ReadAllText(lockPath)))
    {
        var dependencies = doc.RootElement.GetProperty("dependencies").GetProperty("net11.0");
        Need(dependencies.EnumerateObject().Select(e => e.Name).ToHashSet(StringComparer.Ordinal).SetEquals(expected), "consumer closure " + name);
        foreach (var p in dependencies.EnumerateObject())
        {
            Need(p.Value.GetProperty("type").GetString() == (p.Name == direct ? "Direct" : "Transitive"), "consumer directness " + p.Name);
            Need(p.Value.GetProperty("resolved").GetString() == versions[p.Name], "consumer version " + p.Name);
            var installed = Path.Combine(cache, p.Name, versions[p.Name], p.Name + "." + versions[p.Name] + ".nupkg");
            Need(File.Exists(installed) && Sha(installed) == Sha(archives[p.Name]), "exact archive custody " + p.Name);
            var digest = Convert.ToBase64String(SHA512.HashData(File.ReadAllBytes(archives[p.Name])));
            Need(p.Value.GetProperty("contentHash").GetString() == digest, "lock content hash " + p.Name);
        }
    }
    Dotnet(directory, ["restore", project, "--configfile", config, "--packages", cache, "--locked-mode", .. audit]);
    Need(Sha(lockPath) == lockHash, "locked replay altered " + name);
    Dotnet(directory, ["run", "--project", project, "--configuration", "Release", "--no-restore"]);
    Console.WriteLine("CONSUMER " + name + " LOCK-SHA256=" + lockHash);
}
static string Sha(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
static void Need(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException("RS973 " + message);
}
static void Dotnet(string directory, string[] args)
{
    using var process = new Process { StartInfo = new ProcessStartInfo
        { FileName = "dotnet", WorkingDirectory = directory, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true } };
    process.StartInfo.Environment["DOTNET_ADD_GLOBAL_TOOLS_TO_PATH"] = "false";
    foreach (var arg in args) process.StartInfo.ArgumentList.Add(arg);
    Need(process.Start(), "cannot start dotnet");
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    if (!process.WaitForExit(180000))
    {
        process.Kill(entireProcessTree: true);
        throw new TimeoutException("RS973 dotnet " + args[0]);
    }
    Console.WriteLine(stdout.GetAwaiter().GetResult());
    Console.WriteLine(stderr.GetAwaiter().GetResult());
    Need(process.ExitCode == 0, "dotnet " + args[0] + " failed");
}
