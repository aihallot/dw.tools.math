#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;

var hotPaths=args is ["--check-rational-hot-paths"];
var quantiles=args is ["--check-quantiles"];
var moments=args is ["--check-streaming-moments"];
var numerical=args is ["--check-numerical-kernels"];
if (!hotPaths && !quantiles && !moments && !numerical && args is not ["--check"]) throw new ArgumentException("Expected --check, --check-rational-hot-paths, --check-quantiles, --check-streaming-moments or --check-numerical-kernels.");
if(!numerical) throw new InvalidOperationException("Historical benchmark modes require their pinned pre-RS499 checkout; the current benchmark tool graph includes Numerics and IR.");
const string tool = "tools/dw.tools.math.benchmarks";
const string projectRelative = "tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj";
var protocolRelative=numerical?"docs/engineering/m12-numerical-kernels-protocol-rs499.json":moments?"docs/engineering/m12-streaming-moments-protocol-rs497.json":quantiles?"docs/engineering/m12-quantile-protocol-rs495.json":hotPaths?"docs/engineering/m12-rational-hot-paths-protocol-rs478.json":"docs/engineering/m12-benchmark-laboratory-protocol-rs445.json";
var repo = Path.GetFullPath(".");
using var pinDocument = JsonDocument.Parse(File.ReadAllText("docs/engineering/m12-pinned-assembly-evidence-rs440.json"));
var pin = pinDocument.RootElement;
Need(Text(pin,"sourceCommit") == "155d0d9aa2c3b2237c5a2b30e44a504a710cc366" &&
    Text(pin,"workspace") == "build/artifacts/m12-rs440-f592afe88f61","RS440 pin differs.");
var retained = Path.Combine(repo,Text(pin,"workspace"));
var retainedSnapshot = Path.Combine(retained,"source-snapshot.json");
Need(Hash(retainedSnapshot) == Text(pin,"sourceSnapshotSha256") &&
    Hash(Path.Combine(retained,"assembly-identities.json")) == Text(pin,"identityReportSha256"),"RS440 evidence drift.");
using var snapshot = JsonDocument.Parse(File.ReadAllText(retainedSnapshot));
var inputs = snapshot.RootElement.GetProperty("inputs").EnumerateObject()
    .ToDictionary(x => x.Name, x => x.Value.GetString()!, StringComparer.Ordinal);
Need(inputs.Count == 294 && inputs.Keys.All(x => !Path.IsPathRooted(x) &&
    !x.Split('/').Any(p => p is "" or "." or "..")),"Pinned input roster.");
var expectedCurrent=new Dictionary<string,string>(inputs,StringComparer.Ordinal);
if(hotPaths||quantiles||moments||numerical)
{
    using var deltaDocument=JsonDocument.Parse(File.ReadAllText("docs/engineering/m12-add-budget-evidence-rs458.json"));
    var deltas=deltaDocument.RootElement.GetProperty("sourceDeltas").EnumerateArray().ToArray();
    Need(deltas.Length==2 && deltas.Select(x=>Text(x,"path")).ToHashSet(StringComparer.Ordinal).SetEquals(
        ["src/projects/dw.quantities/ExactRationalBudget.cs","tests/projects/dw.quantities.tests/M1W01C01BudgetTests.cs"]),"Admitted current delta roster.");
    foreach(var delta in deltas)
    {
        var path=Text(delta,"path");
        Need(inputs[path]==Text(delta,"oldSha256"),"Historical delta baseline.");
        expectedCurrent[path]=Text(delta,"currentSha256");
    }
}
if(quantiles||moments||numerical)
{
    const string decoder="src/projects/dw.quantities/ExactBinaryNumber.cs";
    const string tests="tests/projects/dw.quantities.tests/M12Binary64DecodeIntegrationTests.cs";
    Need(expectedCurrent.ContainsKey(decoder) && !expectedCurrent.ContainsKey(tests),"Decoder integration roster.");
    expectedCurrent[decoder]="3833347cd7d2f246a122e1c764ebeb758ec00ce8a0743c4a6a5da343fb0281fe";
    Need(Hash(Path.Combine(repo,tests))=="deb1e1e330ec09a9fda31df6620ea60292d7401c3fa5cfdedfc0cc97f3c199d0","Integrated decoder test identity.");
    foreach(var projectRoot in numerical?new[]{"src/projects/dw.quantities","src/projects/dw.tools.math.statistics","src/projects/dw.tools.math.ir","src/projects/dw.tools.math.numerics"}:new[]{"src/projects/dw.quantities","src/projects/dw.tools.math.statistics"})
    {
        var actual=Directory.EnumerateFiles(Path.Combine(repo,projectRoot),"*",SearchOption.AllDirectories)
            .Where(x=>x.EndsWith(".cs",StringComparison.Ordinal)||x.EndsWith(".csproj",StringComparison.Ordinal)||Path.GetFileName(x)=="packages.lock.json")
            .Select(x=>Path.GetRelativePath(repo,x).Replace('\\','/')).ToHashSet(StringComparer.Ordinal);
        Need(actual.SetEquals(inputs.Keys.Where(x=>x.StartsWith(projectRoot+"/",StringComparison.Ordinal))),"Current benchmark source roster "+projectRoot);
    }
}
void CheckOriginalInputs()
{
    Need(inputs.All(x => Hash(Path.Combine(repo,x.Key)) == expectedCurrent[x.Key] &&
        Hash(Path.Combine(retained,x.Key)) == x.Value),"Original/current source/lock drift.");
}
CheckOriginalInputs();
using var protocol = JsonDocument.Parse(File.ReadAllText(protocolRelative));
var recipe = protocol.RootElement.GetProperty("measurement");
Need(recipe.GetProperty("processLaunches").GetInt32() == 3 &&
    recipe.GetProperty("warmupBatches").GetInt32() == 3 &&
    recipe.GetProperty("measuredBatches").GetInt32() == 7 &&
    recipe.GetProperty("maxMeasurementSeconds").GetInt32() == 180 &&
    recipe.GetProperty("maxSingleProcessSeconds").GetInt32() == 90,"Measurement protocol differs.");
var workloadCounts = protocol.RootElement.GetProperty("workloads").EnumerateArray().ToDictionary(
    x => Text(x,"id"), x => x.GetProperty("operationsPerBatch").GetInt32(), StringComparer.Ordinal);
if(hotPaths)
{
    Need(Text(protocol.RootElement,"sourceCommit")=="d3c0f9c6ceb5677a8664dbb54159941edb5e869b" && workloadCounts.Count==8 &&
        new Dictionary<string,int>(StringComparer.Ordinal){["rational-product-small"]=2000,["rational-product-cross-cancel"]=128,["rational-product-long"]=128,["rational-compare-long"]=256,["rational-parse-small"]=1024,["rational-parse-decimal-long"]=64,["rational-parse-fraction-long"]=64,["rational-parse-mixed-long"]=64}
            .All(x=>workloadCounts.TryGetValue(x.Key,out var count) && count==x.Value),"Rational workload roster.");
}
else if(quantiles)
{
    Need(Text(protocol.RootElement,"sourceCommit")=="5667623c128d64217ebf459eed3f7fedeb944dc8" && workloadCounts.Count==9 &&
        new Dictionary<string,int>(StringComparer.Ordinal){["quantile-finite-small-type7"]=128,["quantile-finite-small-rank"]=128,["quantile-finite-sorted"]=16,["quantile-finite-reverse"]=16,["quantile-finite-shuffled"]=2,["quantile-finite-repeated"]=2,["quantile-finite-multiple"]=4,["quantile-exact-small"]=16,["quantile-exact-long"]=2}
            .All(x=>workloadCounts.TryGetValue(x.Key,out var count) && count==x.Value),"Quantile workload roster.");
}
else if(moments)
{
    Need(Text(protocol.RootElement,"sourceCommit")=="ab3cac1326c747cb846b14c3bc7bb6f2f0621623" && workloadCounts.Count==6 &&
        new Dictionary<string,int>(StringComparer.Ordinal){["moments-small"]=128,["moments-pattern"]=16,["moments-long"]=2,["moments-shifted"]=16,["moments-shifted-reverse"]=16,["moments-checkpoint"]=32}
            .All(x=>workloadCounts.TryGetValue(x.Key,out var count) && count==x.Value),"Moments workload roster.");
}
else if(numerical)
{
    Need(Text(protocol.RootElement,"sourceCommit")=="f75812220598c9ec98377414c0e6926ef59bcc44" && workloadCounts.Count==6 &&
        new Dictionary<string,int>(StringComparer.Ordinal){["numerical-dot-small"]=256,["numerical-dot-long"]=32,["numerical-matrix-add"]=16,["numerical-matrix-vector"]=16,["numerical-matrix-product-small"]=32,["numerical-matrix-product-budget"]=2}
            .All(x=>workloadCounts.TryGetValue(x.Key,out var count) && count==x.Value),"Numerical workload roster.");
}
else Need(workloadCounts.Count == 3 && workloadCounts["exact-rational-product"] == 200 &&
    workloadCounts["finite-type7-median"] == 32 && workloadCounts["streaming-moments"] == 32,"Workload roster.");
var sampleCount=workloadCounts.Count*7;
var selfMarker=numerical?"MATH-NUMERICAL-SELFTEST|workloads=6|orderControls=4|signedZeroControls=3|refusalControls=10|negativeControls=2|PASS":moments?"MATH-MOMENTS-SELFTEST|workloads=6|checkpointBoundaries=6|refusalControls=9|negativeControls=2|PASS":quantiles?"MATH-QUANTILE-SELFTEST|workloads=9|signedZeroFixtures=4|refusalControls=11|enumerationControls=3|negativeControls=2|PASS":hotPaths?"MATH-RATIONAL-HOT-SELFTEST|workloads=8|additionalExactCases=6|negativeControls=11|PASS":
    "MATH-BENCH-SELFTEST|oracles=3|negativeControls=5|PASS";
var measureMarker=numerical?"MATH-NUMERICAL-MEASURE|workloads=6|warmupBatches=3|measuredBatches=7|samples=42|PASS":moments?"MATH-MOMENTS-MEASURE|workloads=6|warmupBatches=3|measuredBatches=7|samples=42|PASS":quantiles?"MATH-QUANTILE-MEASURE|workloads=9|warmupBatches=3|measuredBatches=7|samples=63|PASS":hotPaths?"MATH-RATIONAL-HOT-MEASURE|workloads=8|warmupBatches=3|measuredBatches=7|samples=56|PASS":
    "MATH-BENCH-MEASURE|workloads=3|warmupBatches=3|measuredBatches=7|samples=21|PASS";
var root = Path.Combine(repo,"build","artifacts",(numerical?"m12-numerical-red-":moments?"m12-moments-red-":quantiles?"m12-quantile-red-":hotPaths?"m12-rational-red-":"m12-benchmark-green-")+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(root);
var selected = inputs.Keys.Where(x => x.StartsWith("src/projects/dw.quantities/",StringComparison.Ordinal) ||
    x.StartsWith("src/projects/dw.tools.math.statistics/",StringComparison.Ordinal) ||
    (numerical && (x.StartsWith("src/projects/dw.tools.math.ir/",StringComparison.Ordinal) || x.StartsWith("src/projects/dw.tools.math.numerics/",StringComparison.Ordinal))) ||
    x is "global.json" or "Directory.Build.props" or "Directory.Packages.props" or "NuGet.config" ||
    x.StartsWith("docs/distribution/m5-package-",StringComparison.Ordinal)).ToArray();
string[] toolInputs = [projectRelative,tool+"/Program.cs",tool+"/packages.lock.json"];
var copied = new SortedDictionary<string,string>(StringComparer.Ordinal);
foreach (var relative in selected.Concat(toolInputs))
{
    var source = Path.Combine(repo,relative);
    var destination = Path.Combine(root,relative);
    Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
    File.Copy(source,destination,overwrite:false);
    var hash = Hash(source);
    Need(Hash(destination) == hash,"Snapshot copy drift.");
    copied.Add(relative,hash);
}
File.WriteAllText(Path.Combine(root,"Directory.Build.targets"),"<Project />\n");
var project = Path.Combine(root,projectRelative);
var sdk = Run(root,root,30000,"--version").Output.Trim();
Need(sdk == "11.0.100","SDK differs.");
_ = Run(root,root,180000,"restore",project,"--locked-mode","--configfile",Path.Combine(root,"NuGet.config"),
    "--packages",Path.Combine(root,"packages"),"--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror");
var lockPath = Path.Combine(root,tool,"packages.lock.json");
using (var lockDocument = JsonDocument.Parse(File.ReadAllText(lockPath)))
{
    var targets = lockDocument.RootElement.GetProperty("dependencies").EnumerateObject().ToArray();
    Need(targets.Length == 1 && targets[0].Name == "net11.0","Tool lock TFM.");
    var deps = targets[0].Value.EnumerateObject().ToArray();
    string[] expectedProjects=numerical?["dw.quantities","dw.tools.math.statistics","dw.tools.math.ir","dw.tools.math.numerics"]:["dw.quantities","dw.tools.math.statistics"];
    Need(deps.Length == expectedProjects.Length && deps.Select(x => x.Name).ToHashSet(StringComparer.Ordinal)
        .SetEquals(expectedProjects) &&
        deps.All(x => Text(x.Value,"type") == "Project"),"Tool lock must be project-only.");
}
_ = Run(root,root,180000,"build",project,"-c","Release","--no-restore","--no-incremental","-warnaserror");
var output = Path.Combine(root,"build","artifacts","bin","dw.tools.math.benchmarks","Release","net11.0");
var toolDll = Path.Combine(output,"dw.tools.math.benchmarks.dll");
var binaries = new SortedDictionary<string,string>(StringComparer.Ordinal);
foreach (var name in numerical?new[]{"dw.quantities","dw.tools.math.statistics","dw.tools.math.ir","dw.tools.math.numerics"}:new[]{"dw.quantities","dw.tools.math.statistics"})
{
    var producer = Path.Combine(root,"build","artifacts","bin",name,"Release","net11.0",name+".dll");
    var consumerCopy = Path.Combine(output,name+".dll");
    var digest = Hash(producer);
    Need(Hash(consumerCopy) == digest,"Benchmark consumer binary differs.");
    binaries.Add(name,digest);
}
binaries.Add("dw.tools.math.benchmarks",Hash(toolDll));
var measurementClock = Stopwatch.StartNew();
int RemainingTimeout()
{
    var remaining = 180000 - measurementClock.ElapsedMilliseconds;
    Need(remaining > 0,"Aggregate measurement time budget exceeded.");
    return (int)global::System.Math.Min(90000,remaining);
}
var self = Run(root,root,RemainingTimeout(),toolDll,numerical?"--self-test-numerical":moments?"--self-test-moments":quantiles?"--self-test-quantiles":hotPaths?"--self-test-rational-hot-paths":"--self-test").Output;
Need(self.Contains(selfMarker,StringComparison.Ordinal),"Self-test evidence.");
var launches = new List<object>();
var samples = new List<Sample>();
var startups = new List<long>();
for (var launch = 0; launch < 3; launch++)
{
    var measured = Run(root,root,RemainingTimeout(),toolDll,numerical?"--measure-numerical":moments?"--measure-moments":quantiles?"--measure-quantiles":hotPaths?"--measure-rational-hot-paths":"--measure");
    var host = SingleJson(measured.Output,"MATH-BENCH-HOST|");
    var memory = SingleJson(measured.Output,"MATH-BENCH-MEMORY|");
    Need(host.GetProperty("stopwatchFrequency").GetInt64() > 0 &&
        host.GetProperty("logicalProcessors").GetInt32() > 0 &&
        !string.IsNullOrWhiteSpace(Text(host,"cpu")) &&
        memory.GetProperty("workingSetBytes").GetInt64() > 0 &&
        memory.GetProperty("peakWorkingSetBytes").GetInt64() >= memory.GetProperty("workingSetBytes").GetInt64(),"Host or memory evidence.");
    Need(measured.Output.Contains(selfMarker,StringComparison.Ordinal) &&
        measured.Output.Contains(measureMarker,StringComparison.Ordinal),"Measurement marker.");
    var rows = ReadRows(measured.Output,"MATH-BENCH-SAMPLE|").ToArray();
    Need(rows.Length == sampleCount,"Sample count.");
    foreach (var workload in workloadCounts.Keys)
    {
        var group = rows.Where(x => Text(x,"workload") == workload).ToArray();
        Need(group.Length == 7 && group.Select(x => x.GetProperty("batch").GetInt32()).Order().SequenceEqual(Enumerable.Range(0,7)),"Batch roster.");
        foreach (var row in group)
        {
            var operations = row.GetProperty("operations").GetInt32();
            var ticks = row.GetProperty("elapsedTicks").GetInt64();
            var frequency = row.GetProperty("frequency").GetInt64();
            var allocated = row.GetProperty("allocatedBytes").GetInt64();
            Need(operations == workloadCounts[workload] && ticks > 0 && allocated >= 0 &&
                frequency == host.GetProperty("stopwatchFrequency").GetInt64(),"Raw sample validity.");
            samples.Add(new(launch,workload,row.GetProperty("batch").GetInt32(),operations,ticks,frequency,allocated));
        }
    }
    launches.Add(new { launch, host, memory });
    var startup = Run(root,root,RemainingTimeout(),toolDll,"--startup");
    Need(startup.Output.Trim() == "MATH-BENCH-STARTUP|PASS" && startup.ElapsedTicks > 0,"Startup witness.");
    startups.Add(startup.ElapsedTicks);
}
Need(measurementClock.ElapsedMilliseconds <= 180000 && samples.Count == sampleCount*3 && startups.Count == 3,"Measurement total budget/roster.");
CheckOriginalInputs();
Need(copied.All(x => Hash(Path.Combine(repo,x.Key)) == x.Value && Hash(Path.Combine(root,x.Key)) == x.Value),
    "Source, project or lock drift.");
foreach (var item in binaries)
    Need(Hash(Path.Combine(output,item.Key+".dll")) == item.Value,"Measured binary drift.");
var summaries = workloadCounts.Keys.Select(workload =>
{
    var group = samples.Where(x => x.Workload == workload).ToArray();
    var time = group.Select(x => (double)x.ElapsedTicks * 1e9 / x.Frequency / x.Operations).Order().ToArray();
    var allocations = group.Select(x => (double)x.AllocatedBytes / x.Operations).Order().ToArray();
    Need(time.Length == 21 && time.All(double.IsFinite) && allocations.All(double.IsFinite),"Summary validity.");
    return new { workload, samples = group.Length, minNsPerOp = time[0], medianNsPerOp = time[10],
        maxNsPerOp = time[^1], rangeNsPerOp = time[^1]-time[0], minBytesPerOp = allocations[0],
        medianBytesPerOp = allocations[10], maxBytesPerOp = allocations[^1] };
}).ToArray();
var report = new
{
    schemaVersion=1, sourceCommit=(hotPaths||quantiles||moments||numerical)?Text(protocol.RootElement,"sourceCommit"):Text(pin,"sourceCommit"), sdk, tfm="net11.0", configuration="Release",
    protocolSha256=Hash(protocolRelative), driverSha256=Hash("docs/engineering/ProbeM12BenchmarkMeasurements.cs"),
    inputHashes=copied, binaryHashes=binaries, launches, samples, summaries,
    startupTicks=startups, startupFrequency=Stopwatch.Frequency,
    startupScope="fresh dotnet process wall time including host overhead",
    measurementElapsedMilliseconds=measurementClock.ElapsedMilliseconds,
    auditEnabled=true, coverageQualified=false, performanceImprovementClaimed=false, publication=false
};
var bytes = JsonSerializer.SerializeToUtf8Bytes(report,new JsonSerializerOptions { WriteIndented=true });
Need(bytes.Length <= 1_048_576,"Report size budget.");
var reportPath = Path.Combine(root,"measurement-report.json");
File.WriteAllBytes(reportPath,bytes);
var prefix=numerical?"MATH-RS499":moments?"MATH-RS497":quantiles?"MATH-RS495":hotPaths?"MATH-RS478":"MATH-RS449";
foreach (var summary in summaries) Console.WriteLine(prefix+"-WORKLOAD|" + JsonSerializer.Serialize(summary));
Console.WriteLine(prefix+"-STARTUP|ticks="+string.Join(",",startups)+"|frequency="+Stopwatch.Frequency+"|scope=host-inclusive|PASS");
Console.WriteLine(prefix+"-MEASUREMENTS|workspace="+Path.GetRelativePath(repo,root).Replace('\\','/')+
    "|reportSha256="+Hash(reportPath)+"|reportBytes="+bytes.Length+"|sdk="+sdk+
    "|workloads="+workloadCounts.Count+"|launches=3|samples="+samples.Count+"|startupSamples=3|audit=true|coverageQualified=false|publication=false|PASS");

static IEnumerable<JsonElement> ReadRows(string output,string prefix) =>
    output.Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x => x.TrimEnd('\r'))
    .Where(x => x.StartsWith(prefix,StringComparison.Ordinal)).Select(x =>
    {
        using var document = JsonDocument.Parse(x[prefix.Length..]);
        return document.RootElement.Clone();
    });
static JsonElement SingleJson(string output,string prefix) => ReadRows(output,prefix).Single();
static string Text(JsonElement node,string property) => node.GetProperty(property).GetString() ?? throw new InvalidDataException("Missing "+property);
static string Hash(string path)
{
    using var stream = File.OpenRead(path);
    return Convert.ToHexStringLower(SHA256.HashData(stream));
}
static void Need(bool ok,string reason)
{
    if (!ok) throw new InvalidDataException("M12 benchmark measurements: "+reason);
}
static (string Output,long ElapsedTicks) Run(string directory,string isolated,int timeout,params string[] arguments)
{
    var info = new ProcessStartInfo("dotnet") { WorkingDirectory=directory, UseShellExecute=false,
        RedirectStandardOutput=true, RedirectStandardError=true };
    info.Environment["NUGET_PACKAGES"]=Path.Combine(isolated,"packages");
    info.Environment["NUGET_HTTP_CACHE_PATH"]=Path.Combine(isolated,"http-cache");
    info.Environment["NUGET_PLUGINS_CACHE_PATH"]=Path.Combine(isolated,"plugins-cache");
    foreach(var argument in arguments) info.ArgumentList.Add(argument);
    var start = Stopwatch.GetTimestamp();
    using var process = Process.Start(info) ?? throw new InvalidOperationException("dotnet unavailable.");
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    if (!process.WaitForExit(timeout))
    {
        process.Kill(entireProcessTree:true);
        throw new TimeoutException("dotnet "+arguments[0]);
    }
    var elapsed = Stopwatch.GetTimestamp()-start;
    var output = stdout.GetAwaiter().GetResult();
    var errors = stderr.GetAwaiter().GetResult();
    Need(output.Length <= 1_048_576 && errors.Length <= 1_048_576,"Process output budget.");
    if (process.ExitCode != 0) throw new InvalidDataException("dotnet failed: "+arguments[0]+"\n"+output+"\n"+errors);
    if (arguments[0] != "--version" && !arguments[0].EndsWith(".dll",StringComparison.Ordinal)) Console.WriteLine(output);
    if (!string.IsNullOrWhiteSpace(errors)) Console.WriteLine(errors);
    return (output,elapsed);
}
sealed record Sample(int Launch,string Workload,int Batch,int Operations,long ElapsedTicks,long Frequency,long AllocatedBytes);
