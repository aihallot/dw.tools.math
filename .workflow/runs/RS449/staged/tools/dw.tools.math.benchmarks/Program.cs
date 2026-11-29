using System.Diagnostics;
using System.Numerics;
using System.Runtime;
using System.Runtime.InteropServices;
using System.Text.Json;
using dw.quantities;
using Dw.Tools.Math.Statistics;

if (args is ["--startup"])
{
    Console.WriteLine("MATH-BENCH-STARTUP|PASS");
    return;
}
if (args is not ["--self-test"] && args is not ["--measure"])
    throw new ArgumentException("Expected --startup, --self-test or --measure.");

var big = (BigInteger.One << 256) + BigInteger.One;
var left = new ExactRational(big, 3);
var right = new ExactRational(3, big);
double[] quantilePattern = [21d, -8d, 9d, 2d];
var quantileSample = Enumerable.Range(0, 5000).Select(i => quantilePattern[i % 4]).ToArray();
double[] momentsPattern = [-3d, -1d, 1d, 3d];
var momentsSample = Enumerable.Range(0, 4096).Select(i => momentsPattern[i % 4]).ToArray();

ExactRational Product() => left * right;
double Median() => QuantileStatistics64.Evaluate(quantileSample, 0.5d, QuantileConvention64.Type7, 5000);
StreamingMomentsResult64 Moments()
{
    var accumulator = new StreamingMoments64(momentsSample.Length);
    foreach (var value in momentsSample) accumulator.Add(value);
    return accumulator.GetResult();
}
void CheckInputs()
{
    Need(quantileSample.Select((value,index) => value == quantilePattern[index % 4]).All(x => x), "quantile-input-mutated");
    Need(momentsSample.Select((value,index) => value == momentsPattern[index % 4]).All(x => x), "moments-input-mutated");
}
ExactOracle(Product());
MedianOracle(Median());
MomentsOracle(Moments());
WrongResult(() => ExactOracle(new ExactRational(2,1)), "rational-oracle");
WrongResult(() => MedianOracle(6.5d), "median-oracle");
WrongResult(() => MomentsOracle(Moments() with { PopulationVariance = 6d }), "moments-oracle");
Refusal<ArgumentOutOfRangeException>(() => QuantileStatistics64.Evaluate(quantileSample, 0.5d, QuantileConvention64.Type7, 4999));
var bounded = new StreamingMoments64(1);
bounded.Add(2d);
var checkpoint = bounded.Snapshot();
Refusal<InvalidOperationException>(() => bounded.Add(3d));
Need(bounded.Snapshot() == checkpoint, "streaming-refusal-mutated-state");
CheckInputs();
Console.WriteLine("MATH-BENCH-SELFTEST|oracles=3|negativeControls=5|PASS");
if (args is ["--self-test"]) return;

string CpuIdentity()
{
    var cpu = Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER");
    if (!string.IsNullOrWhiteSpace(cpu)) return cpu;
    if (OperatingSystem.IsLinux() && File.Exists("/proc/cpuinfo"))
        return File.ReadLines("/proc/cpuinfo").FirstOrDefault(line => line.StartsWith("model name", StringComparison.Ordinal))
            ?.Split(':', 2).Last().Trim() ?? "unobserved";
    return "unobserved";
}
Console.WriteLine("MATH-BENCH-HOST|" + JsonSerializer.Serialize(new
{
    framework = RuntimeInformation.FrameworkDescription,
    runtimeVersion = Environment.Version.ToString(),
    rid = RuntimeInformation.RuntimeIdentifier,
    os = RuntimeInformation.OSDescription,
    architecture = RuntimeInformation.ProcessArchitecture.ToString(),
    cpu = CpuIdentity(),
    logicalProcessors = Environment.ProcessorCount,
    stopwatchFrequency = Stopwatch.Frequency,
    stopwatchHighResolution = Stopwatch.IsHighResolution,
    gcServer = GCSettings.IsServerGC,
    gcLatency = GCSettings.LatencyMode.ToString(),
    tieredCompilation = Environment.GetEnvironmentVariable("DOTNET_TieredCompilation") ??
        Environment.GetEnvironmentVariable("COMPlus_TieredCompilation") ?? "runtime-default-unobserved",
    tieredPgo = Environment.GetEnvironmentVariable("DOTNET_TieredPGO") ??
        Environment.GetEnvironmentVariable("COMPlus_TieredPGO") ?? "runtime-default-unobserved"
}));
Measure("exact-rational-product", 200, Product, ExactOracle);
Measure("finite-type7-median", 32, Median, MedianOracle);
Measure("streaming-moments", 32, Moments, MomentsOracle);
CheckInputs();
using var process = Process.GetCurrentProcess();
process.Refresh();
Console.WriteLine("MATH-BENCH-MEMORY|" + JsonSerializer.Serialize(new
{
    workingSetBytes = process.WorkingSet64,
    peakWorkingSetBytes = process.PeakWorkingSet64,
    scope = "process"
}));
Console.WriteLine("MATH-BENCH-MEASURE|workloads=3|warmupBatches=3|measuredBatches=7|samples=21|PASS");

static void Need(bool ok,string reason)
{
    if (!ok) throw new InvalidDataException(reason);
}
static void ExactOracle(ExactRational value) =>
    Need(value.Numerator == BigInteger.One && value.Denominator == BigInteger.One, "rational-oracle");
static void MedianOracle(double value) => Need(value == 5.5d, "median-oracle");
static void MomentsOracle(StreamingMomentsResult64 value)
{
    static bool Close(double? actual,double expected) => actual.HasValue &&
        double.IsFinite(actual.Value) && global::System.Math.Abs(actual.Value - expected) <= 1e-10d;
    Need(value.Count == 4096 && Close(value.Mean,0d) && Close(value.PopulationVariance,5d) &&
        Close(value.SampleVariance,20480d/4095d), "moments-oracle");
}
static void WrongResult(Action check,string reason)
{
    try { check(); }
    catch (InvalidDataException error) when (error.Message == reason) { return; }
    throw new InvalidDataException("wrong-result-accepted-" + reason);
}
static void Refusal<T>(Action action) where T : Exception
{
    try { action(); }
    catch (T) { return; }
    throw new InvalidDataException("expected-refusal-" + typeof(T).Name);
}
static void Measure<T>(string workload,int operations,Func<T> operation,Action<T> oracle)
{
    const int warmups = 3;
    const int measurements = 7;
    for (var batch = -warmups; batch < measurements; batch++)
    {
        T result = default!;
        var allocationStart = GC.GetAllocatedBytesForCurrentThread();
        var start = Stopwatch.GetTimestamp();
        for (var i = 0; i < operations; i++) result = operation();
        var elapsed = Stopwatch.GetTimestamp() - start;
        var allocation = GC.GetAllocatedBytesForCurrentThread() - allocationStart;
        // Validate and retain the result outside the timed and allocation window.
        oracle(result);
        GC.KeepAlive(result);
        Need(elapsed > 0 && allocation >= 0, "measurement-counter");
        if (batch < 0) continue;
        Console.WriteLine("MATH-BENCH-SAMPLE|" + JsonSerializer.Serialize(new
        {
            workload, batch, operations, elapsedTicks = elapsed,
            frequency = Stopwatch.Frequency, allocatedBytes = allocation
        }));
    }
}
