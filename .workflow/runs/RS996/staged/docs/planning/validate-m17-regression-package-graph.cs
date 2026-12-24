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
bool verifyRegression = args.Length == 1 && args[0] == "--verify-regression";
bool verifyStreaming = args.Length == 1 && args[0] == "--verify-streaming";
Need(args.Length == 0 || verifyRegression || verifyStreaming, "unknown qualification mode");
var sdk = Dotnet(root, ["--version"]).Trim();
Need(Version.TryParse(sdk, out var sdkVersion) && sdkVersion.Major == 11 && sdkVersion.Minor == 0 &&
    sdkVersion.Build is >= 100 and < 200, "stable SDK 11.0.1xx required: " + sdk);
Console.WriteLine("CANDIDATE-SDK=" + sdk);
var scratch = Path.Combine(root, "build", "artifacts", verifyStreaming ? "rs996-package-graph" : verifyRegression ? "rs980-package-graph" : "rs973-package-graph", Guid.NewGuid().ToString("N"));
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

var statisticsProgram = """
using Dw.Tools.Math.Statistics;
var result = DescriptiveStatistics64.Analyze(new double[] { 1, 2, 3, 4 });
if (result.Count != 4 || result.Sum != 10 || result.Mean != 2.5 || result.PopulationVariance != 1.25)
    throw new InvalidOperationException("Statistics package oracle");
Console.WriteLine("STATISTICS-PACKAGE-PASS");
""";
if (verifyRegression)
    statisticsProgram += "\n" + """
const double rank = 1e-12;
static void Close(double expected, double observed, double tolerance)
{
    if (!double.IsFinite(observed) || System.Math.Abs(expected - observed) > tolerance)
        throw new InvalidOperationException($"Regression package oracle: {expected} != {observed}");
}
var multiple = RegressionStatistics64.FitMultiple(new double[,] {{0,0},{1,0},{0,1},{1,1}}, [3,4,-3,2], true, rank);
if (multiple.ObservationCount != 4 || multiple.Coefficients.Length != 3)
    throw new InvalidOperationException("Multiple package shape");
Close(2, multiple.Coefficients[0], 1e-9);
Close(3, multiple.Coefficients[1], 1e-9);
Close(-4, multiple.Coefficients[2], 1e-9);
Close(4, multiple.ResidualSumOfSquares, 1e-9);
var polynomial = RegressionStatistics64.FitPolynomial([-2,-1,0,1,2], [-6,-2,7,-2,18], 3, rank);
double[] expectedPolynomial = [1,-2,1,2];
if (polynomial.Coefficients.Length != expectedPolynomial.Length)
    throw new InvalidOperationException("Polynomial package shape");
for (int i = 0; i < expectedPolynomial.Length; ++i)
    Close(expectedPolynomial[i], polynomial.Coefficients[i], 1e-9);
Close(70, polynomial.ResidualSumOfSquares, 1e-9);
var logistic = RegressionStatistics64.FitLogistic(new double[,] {{2},{2},{2},{2}}, [0,1,1,1], false, rank, 1e-10, 64);
if (logistic.Coefficients.Length != 1 || !(logistic.ScoreInfinityNorm <= 1e-10))
    throw new InvalidOperationException("Logistic package shape or score");
Close(System.Math.Log(3)/2, logistic.Coefficients[0], 1e-8);
Close(System.Math.Log(0.25)+3*System.Math.Log(0.75), logistic.LogLikelihood, 1e-9);
var start = SplitMix64PositionCodec.Parse("splitmix64/v1|0000000000000000|0000000000000000");
var batch = ResamplingStatistics64.BootstrapIndices(3,5,1,start,5);
if (!batch.Indices.SequenceEqual(new int[]{1,0,1,1,1}) || batch.RawDrawCount != 5 ||
    SplitMix64PositionCodec.Format(batch.End) != "splitmix64/v1|0000000000000000|0000000000000005")
    throw new InvalidOperationException("Bootstrap package oracle");
var first = ResamplingStatistics64.BootstrapIndices(2,1,1,start,1);
var resumed = SplitMix64PositionCodec.Parse(SplitMix64PositionCodec.Format(first.End));
var permutation = ResamplingStatistics64.PermutationIndices(2,1,resumed,1);
if (first.At(0,0) != 1 || !permutation.Indices.SequenceEqual(new int[]{1,0}) ||
    permutation.RawDrawCount != 1 ||
    SplitMix64PositionCodec.Format(permutation.End) != "splitmix64/v1|0000000000000000|0000000000000002")
    throw new InvalidOperationException("Permutation package replay");
try
{
    _ = ResamplingStatistics64.BootstrapIndices(3,5,1,start,4);
    throw new Exception("Insufficient budget accepted");
}
catch (InvalidOperationException) { }
Console.WriteLine("REGRESSION-RESAMPLING-PACKAGE-PASS");
""";
if (verifyStreaming)
    statisticsProgram += "\n" + """
var histogram = new StreamingHistogram64(new[]{0d,2d,4d},7);
foreach(double x in new[]{-1d,0,1,2,3,4,5}) histogram.Add(x);
if (!histogram.GetResult().Counts.SequenceEqual(new[]{1,2,2,2}) ||
    histogram.QueryRank(7,0).Representative != 5)
    throw new InvalidOperationException("Histogram package oracle");
var window = new StreamingCountWindow64(3,5);
foreach(double x in new[]{1d,3,5,7,9}) window.Add(x);
if (window.GetResult()?.Mean != 7 || window.GetResult()?.SampleVariance != 4)
    throw new InvalidOperationException("Window package oracle");
var left = new StreamingMoments64(2); left.Add(1); left.Add(3);
var right = new StreamingMoments64(2); right.Add(5); right.Add(7);
var merged = StreamingMomentCombination64.Combine(left.GetResult(),right.GetResult(),4);
if (merged.Count != 4 || merged.Mean != 4 || merged.PopulationVariance != 5)
    throw new InvalidOperationException("Moment combination package oracle");
var chain = new FiniteMarkovChain64(new int[,]{{3,1},{2,2}},4);
var probabilities = chain.Propagate(0,3);
if (probabilities[0] != new dw.quantities.ExactRational(43,64) ||
    probabilities[1] != new dw.quantities.ExactRational(21,64))
    throw new InvalidOperationException("Markov package oracle");
var start = new SplitMix64Random(0).Snapshot();
var path = chain.Sample(0,2,start,2);
if (!path.States.SequenceEqual(new[]{0,1,0}) || path.FinalPosition.Counter != 2)
    throw new InvalidOperationException("Markov package replay");
Console.WriteLine("STREAMING-STOCHASTIC-PACKAGE-PASS");
""";
Consumer("statistics-probe", statistics, [quantities, ir, numerics, statistics], statisticsProgram);
var temporalProgram = """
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
""";
if (verifyRegression)
    temporalProgram += "\n" + """
var transitiveFit = Dw.Tools.Math.Statistics.RegressionStatistics64.FitPolynomial([0,1,2], [1,3,5], 1, 1e-12);
if (transitiveFit.Coefficients.Length != 2 || !double.IsFinite(transitiveFit.Coefficients[0]) ||
    !double.IsFinite(transitiveFit.Coefficients[1]) || System.Math.Abs(transitiveFit.Coefficients[0]-1) > 1e-9 ||
    System.Math.Abs(transitiveFit.Coefficients[1]-2) > 1e-9)
    throw new InvalidOperationException("Transitive regression package oracle");
Console.WriteLine("TRANSITIVE-REGRESSION-PACKAGE-PASS");
""";
if (verifyStreaming)
    temporalProgram += "\n" + """
var window = new Dw.Tools.Math.Statistics.StreamingCountWindow64(2,2);
window.Add(2);window.Add(4);
if (window.GetResult()?.Mean != 3)
    throw new InvalidOperationException("Transitive streaming package oracle");
Console.WriteLine("TRANSITIVE-STREAMING-PACKAGE-PASS");
""";
Consumer("temporal-statistics-probe", temporalStatistics, packages.Select(p => p.Id).ToArray(), temporalProgram);
Console.WriteLine((verifyStreaming ? "MATH-RS996" : verifyRegression ? "MATH-RS980" : "MATH-RS973") + ":PACKAGES=6;SOURCE-FREE-CONSUMERS=2;LOCKED-REPLAY=PASS;PUBLICATION=false");

void Consumer(string name, string direct, string[] expected, string program)
{
    var directory = Directory.CreateDirectory(Path.Combine(scratch, name)).FullName;
    Need(Dotnet(directory, ["--version"]).Trim() == sdk, "consumer SDK mismatch " + name);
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
    if (!condition) throw new InvalidOperationException("package graph " + message);
}
static string Dotnet(string directory, string[] arguments)
{
    using var process = new Process { StartInfo = new ProcessStartInfo
        { FileName = "dotnet", WorkingDirectory = directory, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true } };
    process.StartInfo.Environment["DOTNET_ADD_GLOBAL_TOOLS_TO_PATH"] = "false";
    foreach (var arg in arguments) process.StartInfo.ArgumentList.Add(arg);
    Need(process.Start(), "cannot start dotnet");
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    if (!process.WaitForExit(180000))
    {
        process.Kill(entireProcessTree: true);
        throw new TimeoutException("package graph dotnet " + arguments[0]);
    }
    var output = stdout.GetAwaiter().GetResult();
    Console.WriteLine(output);
    Console.WriteLine(stderr.GetAwaiter().GetResult());
    Need(process.ExitCode == 0, "dotnet " + arguments[0] + " failed");
    return output;
}
