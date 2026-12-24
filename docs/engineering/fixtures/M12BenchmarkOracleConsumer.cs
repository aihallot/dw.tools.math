using System.Numerics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using dw.quantities;
using Dw.Tools.Math.Statistics;

if (args.Length != 2) throw new ArgumentException("Expected the two exact Math DLL hashes.");
static void Need(bool condition,string reason)
{
    if (!condition) throw new InvalidDataException(reason);
}
static string Hash(string path)
{
    using var stream=File.OpenRead(path);
    return Convert.ToHexStringLower(SHA256.HashData(stream));
}
static void ExactOracle(ExactRational value) =>
    Need(value.Numerator==BigInteger.One && value.Denominator==BigInteger.One,"rational-oracle");
static void MedianOracle(double value) => Need(value==5.5d,"median-oracle");
static void MomentsOracle(StreamingMomentsResult64 value)
{
    static bool Close(double? actual,double expected) => actual.HasValue &&
        double.IsFinite(actual.Value) && Math.Abs(actual.Value-expected)<=1e-10d;
    Need(value.Count==4096 && Close(value.Mean,0d) && Close(value.PopulationVariance,5d) &&
        Close(value.SampleVariance,20480d/4095d),"moments-oracle");
}
static void WrongResult(Action check,string reason)
{
    try { check(); }
    catch(InvalidDataException error) when(error.Message==reason) { return; }
    throw new InvalidDataException("wrong-result-accepted-"+reason);
}
static void Refusal<T>(Action action) where T:Exception
{
    try { action(); }
    catch(T) { return; }
    throw new InvalidDataException("expected-refusal-"+typeof(T).Name);
}
var quantities=typeof(ExactRational).Assembly;
var statistics=typeof(StreamingMoments64).Assembly;
Need(Hash(quantities.Location)==args[0] && Hash(statistics.Location)==args[1],"loaded-binary-drift");
var numerator=(BigInteger.One<<256)+BigInteger.One;
var left=new ExactRational(numerator,3);
var right=new ExactRational(3,numerator);
var product=left*right;
ExactOracle(product);
WrongResult(()=>ExactOracle(new ExactRational(2,1)),"rational-oracle");
double[] quantilePattern=[21d,-8d,9d,2d];
var sample=Enumerable.Range(0,5000).Select(i=>quantilePattern[i%4]).ToArray();
var median=QuantileStatistics64.Evaluate(sample,0.5d,QuantileConvention64.Type7,5000);
MedianOracle(median);
Need(sample.Select((value,index)=>value==quantilePattern[index%4]).All(value=>value),"quantile-input-mutated");
WrongResult(()=>MedianOracle(6.5d),"median-oracle");
Refusal<ArgumentOutOfRangeException>(()=>QuantileStatistics64.Evaluate(sample,0.5d,QuantileConvention64.Type7,4999));
double[] momentsPattern=[-3d,-1d,1d,3d];
var stream=new StreamingMoments64(4096);
for(var i=0;i<4096;i++) stream.Add(momentsPattern[i%4]);
var moments=stream.GetResult();
MomentsOracle(moments);
WrongResult(()=>MomentsOracle(moments with { PopulationVariance=6d }),"moments-oracle");
var checkpoint=stream.Snapshot();
Refusal<InvalidOperationException>(()=>stream.Add(0d));
Need(stream.Snapshot()==checkpoint,"streaming-refusal-mutated-state");
Console.WriteLine(FormattableString.Invariant($"MATH-RS447-ORACLES|rational={product.Numerator}/{product.Denominator}|median={median:R}|count={moments.Count}|mean={moments.Mean:R}|population={moments.PopulationVariance:R}|sample={moments.SampleVariance:R}|PASS"));
Console.WriteLine("MATH-RS447-NEGATIVES|wrongRational=PASS|wrongMedian=PASS|wrongMoments=PASS|quantileBudget=PASS|streamBudgetAtomic=PASS");
Console.WriteLine("MATH-RS447-CONSUMER|quantitiesSha256="+args[0]+"|statisticsSha256="+args[1]+
    "|rid="+RuntimeInformation.RuntimeIdentifier+"|oracles=3|negativeControls=5|PASS");
