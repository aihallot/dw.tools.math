using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using System.Runtime;
using System.Runtime.InteropServices;
using System.Text.Json;
using dw.quantities;
using Dw.Tools.Math.Statistics;
using Dw.Tools.Math.Numerics;

if (args is ["--self-test-numerical"] or ["--measure-numerical"])
{
    RunNumericalBaseline(args[0]=="--measure-numerical");
    return;
}
if (args is ["--self-test-moments"] or ["--measure-moments"])
{
    RunMomentsBaseline(args[0]=="--measure-moments");
    return;
}
if (args is ["--self-test-quantiles"] or ["--measure-quantiles"])
{
    RunQuantileBaseline(args[0]=="--measure-quantiles");
    return;
}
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

static void RunQuantileBaseline(bool measure)
{
    CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
    const double probability=0.375d;
    var type7=QuantileConvention64.Type7;
    var rank=QuantileConvention64.NearestRank;
    var small=Enumerable.Range(0,32).Select(i=>(double)((i*13)%32-16)).ToArray();
    var sorted=Enumerable.Range(-2500,5000).Select(i=>(double)i).ToArray();
    var reverse=sorted.Reverse().ToArray();
    var shuffled=Enumerable.Range(-32768,65536).Select(i=>(double)i).ToArray();
    // Fixed arithmetic permutation, independent of System.Random implementation.
    uint state=495;
    for(int i=shuffled.Length-1;i>0;i--)
    {
        state=unchecked(1664525u*state+1013904223u);
        int j=(int)(state%(uint)(i+1));
        (shuffled[i],shuffled[j])=(shuffled[j],shuffled[i]);
    }
    double[] pattern=[21d,-8d,9d,2d];
    var repeated=Enumerable.Range(0,65536).Select(i=>pattern[i%4]).ToArray();
    var smallExact=Enumerable.Range(0,32).Select(i=>(i*13)%32-16).ToArray();
    var longExact=Enumerable.Range(0,4096).Select(i=>(i*997)%4096-2048).ToArray();
    var smallRationals=smallExact.Select(i=>new ExactRational(i,7)).ToArray();
    var longRationals=longExact.Select(i=>new ExactRational(i,7)).ToArray();
    var exactP=new ExactRational(1,3);
    var finiteInputs=new[]{small,sorted,reverse,shuffled,repeated};
    var finiteWitnesses=finiteInputs.Select(a=>a.Select(BitConverter.DoubleToInt64Bits).ToArray()).ToArray();
    var exactInputs=new[]{smallRationals,longRationals};
    var exactWitnesses=exactInputs.Select(a=>a.ToArray()).ToArray();
    void CheckInputs()
    {
        Need(finiteInputs.Select((a,i)=>a.Select(BitConverter.DoubleToInt64Bits).SequenceEqual(finiteWitnesses[i])).All(x=>x) &&
            exactInputs.Select((a,i)=>a.SequenceEqual(exactWitnesses[i])).All(x=>x),"quantile-input-mutated");
    }
    // Independent rank/index calculation over a private sorted copy. Preserve the
    // current binary64 interpolation operation order and equal-value bit choice.
    static double Reference(double[] values,double p,bool nearest)
    {
        var ordered=(double[])values.Clone();
        Array.Sort(ordered);
        if(nearest)
        {
            var oneBased=global::System.Math.Max(1,(int)global::System.Math.Ceiling(p*ordered.Length));
            return ordered[oneBased-1];
        }
        var location=(ordered.Length-1)*p;
        int left=(int)location;
        double weight=location-left;
        if(left+1==ordered.Length || weight==0d || ordered[left]==ordered[left+1])return ordered[left];
        return ordered[left]+weight*(ordered[left+1]-ordered[left]);
    }
    static void Bits(double actual,double expected,string label)=>
        Need(BitConverter.DoubleToInt64Bits(actual)==BitConverter.DoubleToInt64Bits(expected),label);
    static (BigInteger Numerator,BigInteger Denominator) ExactReference(int[] numerators,bool nearest)
    {
        var ordered=numerators.Order().ToArray();
        if(nearest)
        {
            int oneBased=(ordered.Length+2)/3;
            return (ordered[oneBased-1],7);
        }
        int left=(ordered.Length-1)/3;
        int remainder=(ordered.Length-1)%3;
        return (new BigInteger(ordered[left])*(3-remainder)+new BigInteger(ordered[left+1])*remainder,21);
    }
    static void ExactCheck(ExactRational actual,(BigInteger Numerator,BigInteger Denominator) expected,string label)
    {
        Need(actual.Denominator>0 && BigInteger.GreatestCommonDivisor(BigInteger.Abs(actual.Numerator),actual.Denominator)==BigInteger.One &&
            actual.Numerator*expected.Denominator==expected.Numerator*actual.Denominator,label);
    }
    double Finite(double[] a,QuantileConvention64 convention,double p=probability)=>
        QuantileStatistics64.Evaluate(a,p,convention,a.Length);
    double SmallType7()=>Finite(small,type7);
    double SmallRank()=>Finite(small,rank);
    double Sorted()=>Finite(sorted,type7);
    double Reverse()=>Finite(reverse,rank);
    double Shuffled()=>Finite(shuffled,type7);
    double Repeated()=>Finite(repeated,rank);
    double[] Multiple()=>[Finite(reverse,type7,0d),Finite(reverse,rank,0.25d),Finite(reverse,type7,0.5d),
        Finite(reverse,rank,0.75d),Finite(reverse,type7,1d)];
    ExactRational SmallExact()=>QuantileStatistics64.EvaluateExact(smallRationals,exactP,type7,smallRationals.Length);
    ExactRational LongExact()=>QuantileStatistics64.EvaluateExact(longRationals,exactP,rank,longRationals.Length);
    var expectedSmall=Reference(small,probability,false);
    var expectedRank=Reference(small,probability,true);
    var expectedSorted=Reference(sorted,probability,false);
    var expectedReverse=Reference(reverse,probability,true);
    var expectedShuffled=Reference(shuffled,probability,false);
    var expectedRepeated=Reference(repeated,probability,true);
    double[] expectedMultiple=[Reference(reverse,0d,false),Reference(reverse,0.25d,true),Reference(reverse,0.5d,false),
        Reference(reverse,0.75d,true),Reference(reverse,1d,false)];
    var expectedSmallExact=ExactReference(smallExact,false);
    var expectedLongExact=ExactReference(longExact,true);
    void MultipleCheck(double[] actual)
    {
        Need(actual.Length==expectedMultiple.Length,"quantile-multiple-count");
        for(int i=0;i<actual.Length;i++)Bits(actual[i],expectedMultiple[i],"quantile-multiple-bits");
    }
    void SmallCheck(double v)=>Bits(v,expectedSmall,"quantile-small-type7");
    void RankCheck(double v)=>Bits(v,expectedRank,"quantile-small-rank");
    void SortedCheck(double v)=>Bits(v,expectedSorted,"quantile-sorted");
    void ReverseCheck(double v)=>Bits(v,expectedReverse,"quantile-reverse");
    void ShuffledCheck(double v)=>Bits(v,expectedShuffled,"quantile-shuffled");
    void RepeatedCheck(double v)=>Bits(v,expectedRepeated,"quantile-repeated");
    void SmallExactCheck(ExactRational v)=>ExactCheck(v,expectedSmallExact,"quantile-exact-small");
    void LongExactCheck(ExactRational v)=>ExactCheck(v,expectedLongExact,"quantile-exact-long");
    SmallCheck(SmallType7());RankCheck(SmallRank());SortedCheck(Sorted());ReverseCheck(Reverse());
    ShuffledCheck(Shuffled());RepeatedCheck(Repeated());MultipleCheck(Multiple());
    SmallExactCheck(SmallExact());LongExactCheck(LongExact());
    double[] hand=[21d,-8d,9d,2d];
    Bits(Finite(hand,type7,0.5d),5.5d,"quantile-hand-type7");
    Bits(Finite(hand,rank,0.5d),2d,"quantile-hand-rank");
    var negativeZero=BitConverter.Int64BitsToDouble(long.MinValue);
    Bits(Finite([negativeZero],type7,0.5d),negativeZero,"quantile-negative-zero-singleton");
    Bits(Finite([0d],rank,0.5d),0d,"quantile-positive-zero-singleton");
    double[] zeros=[0d,negativeZero,negativeZero,0d,-1d,1d];
    Bits(Finite(zeros,type7,0.5d),Reference(zeros,0.5d,false),"quantile-signed-zero-interpolation");
    Bits(Finite(zeros,rank,0.5d),Reference(zeros,0.5d,true),"quantile-signed-zero-rank");
    static void Reject<T>(Action action,string? parameter=null) where T:Exception
    {
        try{action();}
        catch(Exception error)
        {
            Need(error.GetType()==typeof(T) && (error is not ArgumentException argument || argument.ParamName==parameter),
                "quantile-refusal-type-or-parameter");
            return;
        }
        throw new InvalidDataException("quantile-expected-refusal-"+typeof(T).Name);
    }
    Reject<ArgumentNullException>(()=>QuantileStatistics64.Evaluate(null!,0.5d,type7),"observations");
    Reject<ArgumentOutOfRangeException>(()=>QuantileStatistics64.Evaluate(hand,double.NaN,type7),"probability");
    Reject<ArgumentOutOfRangeException>(()=>QuantileStatistics64.Evaluate(hand,0.5d,(QuantileConvention64)99),"convention");
    Reject<ArgumentOutOfRangeException>(()=>QuantileStatistics64.Evaluate(hand,0.5d,type7,0),"maxObservations");
    Reject<ArgumentOutOfRangeException>(()=>QuantileStatistics64.Evaluate(hand,0.5d,type7,3),"count");
    Reject<ArgumentException>(()=>QuantileStatistics64.Evaluate(Array.Empty<double>(),0.5d,type7));
    Reject<ArithmeticException>(()=>Finite([1d,double.PositiveInfinity],type7));
    Reject<ArithmeticException>(()=>Finite([-double.MaxValue,double.MaxValue],type7,0.5d));
    Reject<ArgumentOutOfRangeException>(()=>QuantileStatistics64.EvaluateExact(smallRationals,new ExactRational(4,3),type7),"probability");
    Reject<ArgumentOutOfRangeException>(()=>QuantileStatistics64.EvaluateExact(smallRationals,exactP,type7,8193),"maxObservations");
    var huge=new ExactRational(BigInteger.One<<4095,BigInteger.One);
    Reject<ArgumentOutOfRangeException>(()=>QuantileStatistics64.EvaluateExact(new[]{new ExactRational(-huge.Numerator,huge.Denominator),huge},new ExactRational(1,2),type7),"value");
    int enumerated=0,disposed=0;
    IEnumerable<double> Counted(int count)
    {
        try{for(int i=0;i<count;i++){enumerated++;yield return i;}}
        finally{disposed++;}
    }
    Bits(QuantileStatistics64.Evaluate(Counted(3),0.5d,type7,3),1d,"quantile-enumeration-success");
    Need(enumerated==3 && disposed==1,"quantile-enumeration-success-count");
    enumerated=0;disposed=0;
    Reject<ArgumentOutOfRangeException>(()=>QuantileStatistics64.Evaluate(Counted(10),0.5d,type7,3),"count");
    Need(enumerated==4 && disposed==1,"quantile-enumeration-budget-count");
    enumerated=0;disposed=0;
    Reject<ArgumentOutOfRangeException>(()=>QuantileStatistics64.Evaluate(Counted(10),double.NaN,type7,3),"probability");
    Need(enumerated==0 && disposed==0,"quantile-enumeration-invalid-probability");
    WrongResult(()=>SmallCheck(expectedSmall+1d),"quantile-small-type7");
    WrongResult(()=>SmallExactCheck(new ExactRational(expectedSmallExact.Numerator+1,expectedSmallExact.Denominator)),"quantile-exact-small");
    CheckInputs();
    Console.WriteLine("MATH-QUANTILE-SELFTEST|workloads=9|signedZeroFixtures=4|refusalControls=11|enumerationControls=3|negativeControls=2|PASS");
    if(!measure)return;
    ReportHost();
    Measure("quantile-finite-small-type7",128,SmallType7,SmallCheck);
    Measure("quantile-finite-small-rank",128,SmallRank,RankCheck);
    Measure("quantile-finite-sorted",16,Sorted,SortedCheck);
    Measure("quantile-finite-reverse",16,Reverse,ReverseCheck);
    Measure("quantile-finite-shuffled",2,Shuffled,ShuffledCheck);
    Measure("quantile-finite-repeated",2,Repeated,RepeatedCheck);
    Measure("quantile-finite-multiple",4,Multiple,MultipleCheck);
    Measure("quantile-exact-small",16,SmallExact,SmallExactCheck);
    Measure("quantile-exact-long",2,LongExact,LongExactCheck);
    CheckInputs();
    ReportMemory();
    Console.WriteLine("MATH-QUANTILE-MEASURE|workloads=9|warmupBatches=3|measuredBatches=7|samples=63|PASS");
}

static void RunMomentsBaseline(bool measure)
{
    CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
    var small=Enumerable.Range(0,32).Select(i=>(i*13)%19-9).ToArray();
    var pattern=Enumerable.Range(0,4096).Select(i=>2*(i%4)-3).ToArray();
    var large=Enumerable.Range(0,65536).Select(i=>(i*37)%19-9).ToArray();
    var shifted=Enumerable.Range(0,4096).Select(i=>(i*37)%19-9).ToArray();
    var reversed=shifted.Reverse().ToArray();
    var checkpoint=Enumerable.Range(0,257).Select(i=>(i*37)%19-9).ToArray();
    const double origin=1099511627776d;
    const double scale=1d/1024d;
    static double[] Values(int[] offsets,double origin,double scale)=>
        offsets.Select(x=>origin+x*scale).ToArray();
    var smallValues=Values(small,0d,1d);
    var patternValues=Values(pattern,0d,1d);
    var largeValues=Values(large,0d,1d);
    var shiftedValues=Values(shifted,origin,scale);
    var reverseValues=Values(reversed,origin,scale);
    var checkpointValues=Values(checkpoint,origin,scale);
    var inputs=new[]{smallValues,patternValues,largeValues,shiftedValues,reverseValues,checkpointValues};
    var witnesses=inputs.Select(x=>x.Select(BitConverter.DoubleToInt64Bits).ToArray()).ToArray();
    void CheckInputs()=>Need(inputs.Select((x,i)=>x.Select(BitConverter.DoubleToInt64Bits)
        .SequenceEqual(witnesses[i])).All(x=>x),"moments-input-mutated");
    static StreamingMomentsResult64 Reference(int[] offsets,double origin,double scale)
    {
        long n=offsets.Length;
        long sum=offsets.Sum(x=>(long)x);
        long squares=offsets.Sum(x=>(long)x*x);
        long numerator=checked(n*squares-sum*sum);
        return new(offsets.Length,origin+(double)sum/n*scale,
            (double)numerator/(n*n)*scale*scale,
            (double)numerator/(n*(n-1))*scale*scale);
    }
    static bool Close(double? value,double? expected,double absolute,double relative)
    {
        if(!value.HasValue||!expected.HasValue)return value.HasValue==expected.HasValue;
        return double.IsFinite(value.Value) &&
            global::System.Math.Abs(value.Value-expected.Value)<=absolute+
            relative*global::System.Math.Abs(expected.Value);
    }
    static void Verify(StreamingMomentsResult64 actual,StreamingMomentsResult64 expected,double meanTolerance,string label)
    {
        Need(actual.Count==expected.Count && actual.Precision==DescriptivePrecisionKind.FiniteBinary64 &&
            Close(actual.Mean,expected.Mean,meanTolerance,0d) &&
            Close(actual.PopulationVariance,expected.PopulationVariance,1e-15d,1e-11d) &&
            Close(actual.SampleVariance,expected.SampleVariance,1e-15d,1e-11d),label);
    }
    static bool SameBits(double? a,double? b)=>
        a.HasValue==b.HasValue && (!a.HasValue || BitConverter.DoubleToInt64Bits(a.Value)==BitConverter.DoubleToInt64Bits(b!.Value));
    static void SameState(StreamingMomentsSnapshot64 a,StreamingMomentsSnapshot64 b)
    {
        Need(a.Algorithm==b.Algorithm && a.MaxObservations==b.MaxObservations && a.Count==b.Count &&
            SameBits(a.Origin,b.Origin) && SameBits(a.MeanOffset,b.MeanOffset) && SameBits(a.M2,b.M2),"moments-checkpoint-state");
    }
    static void SameResult(StreamingMomentsResult64 a,StreamingMomentsResult64 b)
    {
        Need(a.Count==b.Count && SameBits(a.Mean,b.Mean) && SameBits(a.PopulationVariance,b.PopulationVariance) &&
            SameBits(a.SampleVariance,b.SampleVariance),"moments-checkpoint-result");
    }
    static StreamingMomentsResult64 Observe(double[] data)
    {
        var s=new StreamingMoments64(data.Length);
        foreach(var value in data)s.Add(value);
        return s.GetResult();
    }
    int[] boundaries=[0,1,17,128,256,257];
    StreamingMomentsResult64 Checkpointed()
    {
        var s=new StreamingMoments64(checkpointValues.Length);
        int nextBoundary=0;
        for(int i=0;i<=checkpointValues.Length;i++)
        {
            if(nextBoundary<boundaries.Length && i==boundaries[nextBoundary])
            {
                s=StreamingMoments64.FromSnapshot(s.Snapshot());
                nextBoundary++;
            }
            if(i<checkpointValues.Length)s.Add(checkpointValues[i]);
        }
        return s.GetResult();
    }
    var expectedSmall=Reference(small,0d,1d);
    var expectedPattern=Reference(pattern,0d,1d);
    var expectedLarge=Reference(large,0d,1d);
    var expectedShifted=Reference(shifted,origin,scale);
    var expectedReverse=Reference(reversed,origin,scale);
    var expectedCheckpoint=Reference(checkpoint,origin,scale);
    void SmallCheck(StreamingMomentsResult64 x)=>Verify(x,expectedSmall,1e-10d,"moments-small");
    void PatternCheck(StreamingMomentsResult64 x)=>Verify(x,expectedPattern,1e-10d,"moments-pattern");
    void LongCheck(StreamingMomentsResult64 x)=>Verify(x,expectedLarge,1e-10d,"moments-long");
    void ShiftedCheck(StreamingMomentsResult64 x)=>Verify(x,expectedShifted,0.00025d,"moments-shifted");
    void ReverseCheck(StreamingMomentsResult64 x)=>Verify(x,expectedReverse,0.00025d,"moments-reverse");
    void CheckpointCheck(StreamingMomentsResult64 x)=>Verify(x,expectedCheckpoint,0.00025d,"moments-checkpoint");
    SmallCheck(Observe(smallValues));PatternCheck(Observe(patternValues));LongCheck(Observe(largeValues));
    ShiftedCheck(Observe(shiftedValues));ReverseCheck(Observe(reverseValues));CheckpointCheck(Checkpointed());
    var continuous=new StreamingMoments64(checkpointValues.Length);
    var resumed=new StreamingMoments64(checkpointValues.Length);
    for(int i=0;i<=checkpointValues.Length;i++)
    {
        if(boundaries.Contains(i))
        {
            var saved=resumed.Snapshot();
            resumed=StreamingMoments64.FromSnapshot(saved);
            SameState(saved,resumed.Snapshot());
        }
        SameState(continuous.Snapshot(),resumed.Snapshot());
        if(i==checkpointValues.Length)break;
        continuous.Add(checkpointValues[i]);resumed.Add(checkpointValues[i]);
    }
    SameResult(continuous.GetResult(),resumed.GetResult());
    SameResult(continuous.GetResult(),Checkpointed());
    var singleton=new StreamingMoments64(2);
    Need(singleton.GetResult()==new StreamingMomentsResult64(0,null,null,null),"moments-empty");
    singleton.Add(BitConverter.Int64BitsToDouble(long.MinValue));
    SameResult(singleton.GetResult(),StreamingMoments64.FromSnapshot(singleton.Snapshot()).GetResult());
    Need(BitConverter.DoubleToInt64Bits(singleton.GetResult().Mean!.Value)==long.MinValue &&
        singleton.GetResult().SampleVariance is null,"moments-negative-zero");
    var constant=Observe([3d,3d,3d,3d]);
    Need(constant==new StreamingMomentsResult64(4,3d,0d,0d),"moments-constant");
    static void Reject<T>(Action action,string? parameter=null) where T:Exception
    {
        try{action();}
        catch(Exception error)
        {
            Need(error.GetType()==typeof(T) && (error is not ArgumentException a || a.ParamName==parameter),"moments-refusal-type");
            return;
        }
        throw new InvalidDataException("moments-expected-refusal-"+typeof(T).Name);
    }
    Reject<ArgumentOutOfRangeException>(()=>new StreamingMoments64(0),"maxObservations");
    Reject<ArgumentOutOfRangeException>(()=>new StreamingMoments64(1_000_001),"maxObservations");
    var full=new StreamingMoments64(1);full.Add(1d);
    var fullState=full.Snapshot();
    Reject<ArgumentOutOfRangeException>(()=>full.Add(double.NaN),"value");SameState(fullState,full.Snapshot());
    Reject<ArgumentOutOfRangeException>(()=>full.Add(double.PositiveInfinity),"value");SameState(fullState,full.Snapshot());
    Reject<InvalidOperationException>(()=>full.Add(2d));SameState(fullState,full.Snapshot());
    var extreme=new StreamingMoments64(3);extreme.Add(double.MaxValue);
    var extremeState=extreme.Snapshot();
    Reject<ArithmeticException>(()=>extreme.Add(-double.MaxValue));SameState(extremeState,extreme.Snapshot());
    var squareOverflow=new StreamingMoments64(3);squareOverflow.Add(0d);
    var before=squareOverflow.Snapshot();
    Reject<ArithmeticException>(()=>squareOverflow.Add(1e155));SameState(before,squareOverflow.Snapshot());
    squareOverflow.Add(2d);squareOverflow.Add(4d);
    Verify(squareOverflow.GetResult(),new(3,2d,8d/3d,4d),1e-12d,"moments-continuation");
    Reject<ArgumentNullException>(()=>StreamingMoments64.FromSnapshot(null!),"snapshot");
    Reject<ArgumentException>(()=>StreamingMoments64.FromSnapshot(fullState with { Algorithm="unknown/v2" }),"snapshot");
    WrongResult(()=>SmallCheck(expectedSmall with { Mean=expectedSmall.Mean!.Value+1d }),"moments-small");
    WrongResult(()=>SameState(fullState,fullState with { Origin=2d }),"moments-checkpoint-state");
    CheckInputs();
    Console.WriteLine("MATH-MOMENTS-SELFTEST|workloads=6|checkpointBoundaries=6|refusalControls=9|negativeControls=2|PASS");
    if(!measure)return;
    ReportHost();
    Measure("moments-small",128,()=>Observe(smallValues),SmallCheck);
    Measure("moments-pattern",16,()=>Observe(patternValues),PatternCheck);
    Measure("moments-long",2,()=>Observe(largeValues),LongCheck);
    Measure("moments-shifted",16,()=>Observe(shiftedValues),ShiftedCheck);
    Measure("moments-shifted-reverse",16,()=>Observe(reverseValues),ReverseCheck);
    Measure("moments-checkpoint",32,Checkpointed,CheckpointCheck);
    CheckInputs();
    ReportMemory();
    Console.WriteLine("MATH-MOMENTS-MEASURE|workloads=6|warmupBatches=3|measuredBatches=7|samples=42|PASS");
}

static void RunNumericalBaseline(bool measure)
{
    CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
    static int[] Pattern(int count,int seed)=>Enumerable.Range(0,count)
        .Select(i=>(i*seed)%19-9).ToArray();
    static FiniteVector64 Vector(int[] values)=>FiniteVector64.Create(values.Select(x=>(double)x));
    static FiniteMatrix64 Matrix(int rows,int columns,int[] values)=>
        FiniteMatrix64.Create(rows,columns,values.Select(x=>(double)x));
    var smallLeft=Pattern(8,7);var smallRight=Pattern(8,11);
    var longLeft=Pattern(4096,7);var longRight=Pattern(4096,13);
    var addLeft=Pattern(4096,5);var addRight=Pattern(4096,17);
    var mvRight=Pattern(64,7);
    var mmSmallLeft=Pattern(64,7);var mmSmallRight=Pattern(64,13);
    var mmBudgetLeft=Pattern(2048,11);var mmBudgetRight=Pattern(2048,17);
    var vs=Vector(smallLeft);var vsRight=Vector(smallRight);
    var vl=Vector(longLeft);var vlRight=Vector(longRight);
    var ma=Matrix(64,64,addLeft);var mb=Matrix(64,64,addRight);
    var vm=Vector(mvRight);
    var ms=Matrix(8,8,mmSmallLeft);var msRight=Matrix(8,8,mmSmallRight);
    var ml=Matrix(32,64,mmBudgetLeft);var mlRight=Matrix(64,32,mmBudgetRight);
    static void Bits(double actual,double expected,string label)=>
        Need(BitConverter.DoubleToInt64Bits(actual)==BitConverter.DoubleToInt64Bits(expected),label);
    static long DotReference(int[] left,int[] right)=>
        left.Zip(right,(a,b)=>(long)a*b).Sum();
    // Integer sufficient sums are exact at all admitted fixture magnitudes.
    static long[] ProductReference(int rows,int inner,int cols,int[] left,int[] right)=>
        Enumerable.Range(0,rows*cols).Select(cell=>
            Enumerable.Range(0,inner).Sum(k=>(long)left[(cell/cols)*inner+k]*right[k*cols+cell%cols])).ToArray();
    static void CheckVector(FiniteVector64 actual,long[] expected,string label)
    {
        Need(actual.Length==expected.Length && actual.Precision==NumericalPrecisionKind.FiniteBinary64,label);
        for(int i=0;i<expected.Length;i++)Bits(actual.At(i),expected[i],label);
    }
    static void CheckMatrix(FiniteMatrix64 actual,int rows,int cols,long[] expected,string label)
    {
        Need(actual.Rows==rows && actual.Columns==cols && actual.Precision==NumericalPrecisionKind.FiniteBinary64,label);
        for(int i=0;i<expected.Length;i++)Bits(actual.At(i/cols,i%cols),expected[i],label);
    }
    void CheckInputs()
    {
        CheckVector(vs,smallLeft.Select(x=>(long)x).ToArray(),"numeric-input");
        CheckVector(vsRight,smallRight.Select(x=>(long)x).ToArray(),"numeric-input");
        CheckVector(vl,longLeft.Select(x=>(long)x).ToArray(),"numeric-input");
        CheckVector(vlRight,longRight.Select(x=>(long)x).ToArray(),"numeric-input");
        CheckVector(vm,mvRight.Select(x=>(long)x).ToArray(),"numeric-input");
        CheckMatrix(ma,64,64,addLeft.Select(x=>(long)x).ToArray(),"numeric-input");
        CheckMatrix(mb,64,64,addRight.Select(x=>(long)x).ToArray(),"numeric-input");
        CheckMatrix(ms,8,8,mmSmallLeft.Select(x=>(long)x).ToArray(),"numeric-input");
        CheckMatrix(msRight,8,8,mmSmallRight.Select(x=>(long)x).ToArray(),"numeric-input");
        CheckMatrix(ml,32,64,mmBudgetLeft.Select(x=>(long)x).ToArray(),"numeric-input");
        CheckMatrix(mlRight,64,32,mmBudgetRight.Select(x=>(long)x).ToArray(),"numeric-input");
    }
    double SmallDot()=>vs.Dot(vsRight);
    double LongDot()=>vl.Dot(vlRight);
    FiniteMatrix64 Add()=>ma.Add(mb);
    FiniteVector64 MatVec()=>ma.Multiply(vm);
    FiniteMatrix64 SmallProduct()=>ms.Multiply(msRight);
    FiniteMatrix64 BudgetProduct()=>ml.Multiply(mlRight);
    var expectedSmall=DotReference(smallLeft,smallRight);
    var expectedLong=DotReference(longLeft,longRight);
    var expectedAdd=addLeft.Zip(addRight,(a,b)=>(long)a+b).ToArray();
    var expectedMatVec=ProductReference(64,64,1,addLeft,mvRight);
    var expectedSmallProduct=ProductReference(8,8,8,mmSmallLeft,mmSmallRight);
    var expectedBudgetProduct=ProductReference(32,64,32,mmBudgetLeft,mmBudgetRight);
    void SmallCheck(double x)=>Bits(x,expectedSmall,"numeric-small-dot");
    void LongCheck(double x)=>Bits(x,expectedLong,"numeric-long-dot");
    void AddCheck(FiniteMatrix64 x)=>CheckMatrix(x,64,64,expectedAdd,"numeric-add");
    void MatVecCheck(FiniteVector64 x)=>CheckVector(x,expectedMatVec,"numeric-matvec");
    void SmallProductCheck(FiniteMatrix64 x)=>CheckMatrix(x,8,8,expectedSmallProduct,"numeric-small-product");
    void BudgetProductCheck(FiniteMatrix64 x)=>CheckMatrix(x,32,32,expectedBudgetProduct,"numeric-budget-product");
    SmallCheck(SmallDot());LongCheck(LongDot());AddCheck(Add());MatVecCheck(MatVec());
    SmallProductCheck(SmallProduct());BudgetProductCheck(BudgetProduct());
    var hand=FiniteMatrix64.Create(2,2,[1d,2d,3d,4d]);
    CheckMatrix(hand.Multiply(FiniteMatrix64.Create(2,2,[2d,0d,1d,2d])),2,2,[4L,4L,10L,8L],"numeric-hand-product");
    CheckVector(hand.Multiply(FiniteVector64.Create([5d,6d])),[17L,39L],"numeric-hand-matvec");
    var ones=FiniteVector64.Create([1d,1d,1d]);
    double[] cancellationA=[1e16,1d,-1e16],cancellationB=[1e16,-1e16,1d];
    Bits(FiniteVector64.Create(cancellationA).Dot(ones),0d,"numeric-order-dot-a");
    Bits(FiniteVector64.Create(cancellationB).Dot(ones),1d,"numeric-order-dot-b");
    Bits(FiniteMatrix64.Create(1,3,cancellationA).Multiply(ones).At(0),0d,"numeric-order-matvec");
    Bits(FiniteMatrix64.Create(1,3,cancellationB).Multiply(FiniteMatrix64.Create(3,1,[1d,1d,1d])).At(0,0),1d,"numeric-order-matmul");
    var negativeZero=BitConverter.Int64BitsToDouble(long.MinValue);
    var zero=FiniteMatrix64.Create(1,1,[negativeZero]);
    Bits(zero.Add(zero).At(0,0),negativeZero,"numeric-signed-zero-add");
    Bits(FiniteVector64.Create([negativeZero]).Dot(FiniteVector64.Create([1d])),0d,"numeric-signed-zero-dot");
    Bits(zero.Multiply(FiniteMatrix64.Create(1,1,[1d])).At(0,0),0d,"numeric-signed-zero-product");
    static void Reject<T>(Action action,string? parameter=null) where T:Exception
    {
        try{action();}
        catch(Exception error)
        {
            Need(error.GetType()==typeof(T) && (error is not ArgumentException a || a.ParamName==parameter),"numeric-refusal-type");
            return;
        }
        throw new InvalidDataException("numeric-expected-refusal-"+typeof(T).Name);
    }
    Reject<ArgumentException>(()=>vs.Dot(vl),"other");
    Reject<ArgumentException>(()=>ma.Add(ms),"other");
    Reject<ArgumentException>(()=>ma.Multiply(vs),"vector");
    Reject<ArgumentOutOfRangeException>(()=>FiniteMatrix64.Create(65,64,Array.Empty<double>()),"rows");
    Reject<ArgumentOutOfRangeException>(()=>ma.Multiply(mb),"other");
    Reject<ArithmeticException>(()=>FiniteVector64.Create([double.NaN]));
    Reject<ArithmeticException>(()=>FiniteMatrix64.Create(1,1,[double.PositiveInfinity]));
    Reject<ArithmeticException>(()=>FiniteVector64.Create([double.MaxValue]).Dot(FiniteVector64.Create([2d])));
    Reject<ArithmeticException>(()=>FiniteVector64.Create([double.MaxValue,double.MaxValue,-double.MaxValue]).Dot(ones));
    var huge=FiniteMatrix64.Create(1,1,[double.MaxValue]);
    Reject<ArithmeticException>(()=>huge.Add(huge));
    WrongResult(()=>SmallCheck(expectedSmall+1d),"numeric-small-dot");
    WrongResult(()=>SmallProductCheck(FiniteMatrix64.Create(8,8,Enumerable.Repeat(0d,64))),"numeric-small-product");
    CheckInputs();
    Console.WriteLine("MATH-NUMERICAL-SELFTEST|workloads=6|orderControls=4|signedZeroControls=3|refusalControls=10|negativeControls=2|PASS");
    if(!measure)return;
    ReportHost();
    Measure("numerical-dot-small",256,SmallDot,SmallCheck);
    Measure("numerical-dot-long",32,LongDot,LongCheck);
    Measure("numerical-matrix-add",16,Add,AddCheck);
    Measure("numerical-matrix-vector",16,MatVec,MatVecCheck);
    Measure("numerical-matrix-product-small",32,SmallProduct,SmallProductCheck);
    Measure("numerical-matrix-product-budget",2,BudgetProduct,BudgetProductCheck);
    CheckInputs();
    ReportMemory();
    Console.WriteLine("MATH-NUMERICAL-MEASURE|workloads=6|warmupBatches=3|measuredBatches=7|samples=42|PASS");
}
