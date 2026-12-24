using System.Diagnostics;
using System.Globalization;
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
if (args is ["--self-test-rational-hot-paths"] or ["--measure-rational-hot-paths"])
{
    RunRationalHotPaths(args[0]=="--measure-rational-hot-paths");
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

ReportHost();
Measure("exact-rational-product", 200, Product, ExactOracle);
Measure("finite-type7-median", 32, Median, MedianOracle);
Measure("streaming-moments", 32, Moments, MomentsOracle);
CheckInputs();
ReportMemory();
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

static string CpuIdentity()
{
    var cpu = Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER");
    if (!string.IsNullOrWhiteSpace(cpu)) return cpu;
    if (OperatingSystem.IsLinux() && File.Exists("/proc/cpuinfo"))
        return File.ReadLines("/proc/cpuinfo").FirstOrDefault(line => line.StartsWith("model name", StringComparison.Ordinal))
            ?.Split(':', 2).Last().Trim() ?? "unobserved";
    return "unobserved";
}

static void ReportHost()
{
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
}
static void ReportMemory()
{
    using var process = Process.GetCurrentProcess();
    process.Refresh();
    Console.WriteLine("MATH-BENCH-MEMORY|" + JsonSerializer.Serialize(new
    {
        workingSetBytes = process.WorkingSet64,
        peakWorkingSetBytes = process.PeakWorkingSet64,
        scope = "process"
    }));
}

static void RunRationalHotPaths(bool measure)
{
    CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
    var one=BigInteger.One;
    var big=one<<2048;
    var decimalDigits=new string('9',1024);
    var decimalScale=BigInteger.Pow(10,1024);
    var decimalMagnitude=decimalScale-one;
    var smallLeft=new ExactRational(2,5);
    var smallRight=new ExactRational(-3,7);
    var cancelLeft=new ExactRational(big+one,3);
    var cancelRight=new ExactRational(3,big+one);
    var longLeft=new ExactRational(big+one,big);
    var longRight=new ExactRational(big+3,big+2);
    var compareRight=new ExactRational(big+2,big+one);
    string decimalText="-0."+decimalDigits;
    string fractionText=decimalDigits+"/7";
    string mixedText="-"+decimalDigits+" 1/7";
    static void Check(ExactRational value,BigInteger n,BigInteger d,string label)
    {
        Need(value.Denominator>0 && BigInteger.GreatestCommonDivisor(BigInteger.Abs(value.Numerator),value.Denominator)==BigInteger.One &&
            value.Numerator*d==n*value.Denominator,label);
        Need(ExactRational.ParseInvariant(value.ToFractionString())==value &&
            ExactRational.ParseInvariant(value.ToMixedNumberString())==value,"round-trip-"+label);
    }
    ExactRational SmallProduct()=>smallLeft*smallRight;
    ExactRational CancelProduct()=>cancelLeft*cancelRight;
    ExactRational LongProduct()=>longLeft*longRight;
    int LongCompare()=>longLeft.CompareTo(compareRight);
    ExactRational SmallParse()=>ExactRational.ParseInvariant("-12.3400");
    ExactRational DecimalParse()=>ExactRational.ParseInvariantDecimal(decimalText);
    ExactRational FractionParse()=>ExactRational.ParseInvariant(fractionText);
    ExactRational MixedParse()=>ExactRational.ParseInvariant(mixedText);
    void CheckSmall(ExactRational value)=>Check(value,-6,35,"small-product");
    void CheckCancel(ExactRational value)=>Check(value,1,1,"cancel-product");
    void CheckLong(ExactRational value)=>Check(value,(big+one)*(big+3),big*(big+2),"long-product");
    static void CheckCompare(int result)=>Need(result>0,"long-comparison");
    static void CheckSmallParse(ExactRational value)=>Check(value,-617,50,"small-decimal");
    void CheckDecimal(ExactRational value)=>Check(value,-decimalMagnitude,decimalScale,"long-decimal");
    void CheckFraction(ExactRational value)=>Check(value,decimalMagnitude,7,"long-fraction");
    void CheckMixed(ExactRational value)=>Check(value,-(decimalMagnitude*7+one),7,"long-mixed");
    CheckSmall(SmallProduct());CheckCancel(CancelProduct());CheckLong(LongProduct());CheckCompare(LongCompare());
    CheckSmallParse(SmallParse());CheckDecimal(DecimalParse());CheckFraction(FractionParse());CheckMixed(MixedParse());
    Check(smallLeft+smallRight,-1,35,"add");
    Check(smallLeft-smallRight,29,35,"subtract");
    Check(smallLeft/smallRight,-14,15,"divide");
    Check(ExactRational.ParseInvariant("-0 1/2"),-1,2,"negative-zero-mixed");
    Check(ExactRationalBudget.Add(new ExactRational(1,3),new ExactRational(1,5),4),8,15,"budget-add");
    Check(ExactRationalBudget.Multiply(new ExactRational(2,3),new ExactRational(3,2),3),1,1,"budget-multiply");
    WrongResult(()=>CheckSmall(new ExactRational(1,1)),"small-product");
    Refusal<FormatException>(()=>ExactRational.ParseInvariantDecimal("."));
    Refusal<FormatException>(()=>ExactRational.ParseInvariantDecimal("1e2"));
    Refusal<FormatException>(()=>ExactRational.ParseInvariantDecimal(" 1"));
    Refusal<FormatException>(()=>ExactRational.ParseInvariant("1/0"));
    Refusal<FormatException>(()=>ExactRational.ParseInvariant("1 2/2"));
    Refusal<FormatException>(()=>ExactRational.ParseInvariant("1 1/-2"));
    Refusal<DivideByZeroException>(()=>{_=smallLeft/ExactRational.Zero;});
    Refusal<ArithmeticException>(()=>ExactRationalBudget.Add(new ExactRational(1,5),new ExactRational(1,7),5));
    Refusal<ArithmeticException>(()=>ExactRationalBudget.Multiply(new ExactRational(3,7),new ExactRational(7,3),3));
    Refusal<ArgumentOutOfRangeException>(()=>ExactRationalBudget.Add(smallLeft,smallRight,1));
    Console.WriteLine("MATH-RATIONAL-HOT-SELFTEST|workloads=8|additionalExactCases=6|negativeControls=11|PASS");
    if(!measure)return;
    ReportHost();
    Measure("rational-product-small",2000,SmallProduct,CheckSmall);
    Measure("rational-product-cross-cancel",128,CancelProduct,CheckCancel);
    Measure("rational-product-long",128,LongProduct,CheckLong);
    Measure("rational-compare-long",256,LongCompare,CheckCompare);
    Measure("rational-parse-small",1024,SmallParse,CheckSmallParse);
    Measure("rational-parse-decimal-long",64,DecimalParse,CheckDecimal);
    Measure("rational-parse-fraction-long",64,FractionParse,CheckFraction);
    Measure("rational-parse-mixed-long",64,MixedParse,CheckMixed);
    ReportMemory();
    Console.WriteLine("MATH-RATIONAL-HOT-MEASURE|workloads=8|warmupBatches=3|measuredBatches=7|samples=56|PASS");
}
