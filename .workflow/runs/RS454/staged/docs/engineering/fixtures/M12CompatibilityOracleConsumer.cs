using System.Numerics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using dw.quantities;
using Dw.Tools.Math.Statistics;

if (args.Length != 2) throw new ArgumentException("Expected two pinned DLL digests.");
static void Need(bool condition,string reason)
{
    if(!condition) throw new InvalidDataException(reason);
}
static string Hash(string path)
{
    using var input=File.OpenRead(path);
    return Convert.ToHexStringLower(SHA256.HashData(input));
}
static void Refusal<T>(Action action) where T:Exception
{
    try { action(); }
    catch(T ex) when(ex.GetType()==typeof(T)) { return; }
    throw new InvalidDataException("Expected refusal: "+typeof(T).Name);
}
static void Fraction(ExactRational x,int n,int d) =>
    Need(x.Numerator==new BigInteger(n) && x.Denominator==new BigInteger(d),"Exact fraction changed.");
static void SameBits(StreamingMomentsSnapshot64 a,StreamingMomentsSnapshot64 b) =>
    Need(a.Algorithm==b.Algorithm && a.MaxObservations==b.MaxObservations && a.Count==b.Count &&
        BitConverter.DoubleToInt64Bits(a.Origin)==BitConverter.DoubleToInt64Bits(b.Origin) &&
        BitConverter.DoubleToInt64Bits(a.MeanOffset)==BitConverter.DoubleToInt64Bits(b.MeanOffset) &&
        BitConverter.DoubleToInt64Bits(a.M2)==BitConverter.DoubleToInt64Bits(b.M2),"Refusal changed streaming state.");

Need(Hash(typeof(ExactRational).Assembly.Location)==args[0] &&
    Hash(typeof(StreamingMoments64).Assembly.Location)==args[1],"Loaded binary identity.");
const int bits=5;
var a=new ExactRational(7,1);
var b=new ExactRational(1,7);
var c=new ExactRational(5,1);
var d=new ExactRational(1,5);
Fraction(ExactRationalBudget.Multiply(c,c,bits),25,1);
Fraction(ExactRationalBudget.Multiply(d,d,bits),1,25);
Fraction(ExactRationalBudget.Add(new ExactRational(1,3),new ExactRational(1,6),64),1,2);
Refusal<ArithmeticException>(()=>ExactRationalBudget.Multiply(a,a,4));
Refusal<ArithmeticException>(()=>ExactRationalBudget.Multiply(b,b,4));
Refusal<ArgumentOutOfRangeException>(()=>ExactRationalBudget.Multiply(a,a,1));
Fraction(a*a,49,1);
Fraction(b*b,1,49);

// Independent integer expectation: 2^5 - 1 = 31, and 7*7 = 49.
// Both normalized operands fit 5 bits; their uncancelled product does not.
var max=(BigInteger.One<<bits)-BigInteger.One;
Need(new BigInteger(7)<=max && new BigInteger(49)>max,"Independent boundary arithmetic.");
var numeratorGap=ExactRationalBudget.Multiply(a,a,bits);
var denominatorGap=ExactRationalBudget.Multiply(b,b,bits);
Fraction(numeratorGap,49,1);
Fraction(denominatorGap,1,49);
Need(BigInteger.Abs(numeratorGap.Numerator)>max && denominatorGap.Denominator>max,"Expected bounded multiplication gap not reproduced.");
Console.WriteLine("MATH-RS454-MULTIPLY-RED|budget=5|maxMagnitude=31|numerator=49|denominator=49|expected=refusal|observed=accepted|gaps=2|PASS");

var ok=ExactRationalBudget.TryScaleToInt64(c,5,bits);
var limited=ExactRationalBudget.TryScaleToInt64(a,7,bits);
var nonIntegral=ExactRationalBudget.TryScaleToInt64(b,1,bits);
var overflow=ExactRationalBudget.TryScaleToInt64(new ExactRational(long.MaxValue,1),2,64);
Need(ok.Status==ExactInt64ScaleStatus.Success && ok.Value==25 &&
    limited.Status==ExactInt64ScaleStatus.ResourceLimit && limited.Value is null &&
    nonIntegral.Status==ExactInt64ScaleStatus.NonIntegral && nonIntegral.Value is null &&
    overflow.Status==ExactInt64ScaleStatus.Overflow && overflow.Value is null,"Typed Int64 boundary changed.");
var stream=new StreamingMoments64(3);
stream.Add(0d);
var initial=stream.Snapshot();
Refusal<ArithmeticException>(()=>stream.Add(1e155));
SameBits(initial,stream.Snapshot());
stream.Add(2d);
stream.Add(4d);
var result=stream.GetResult();
Need(result.Count==3 && result.Mean==2d && result.PopulationVariance is double population &&
    double.IsFinite(population) && Math.Abs(population-8d/3d)<=1e-14 &&
    result.SampleVariance==4d,"Finite streaming moment oracle.");
var full=stream.Snapshot();
Refusal<InvalidOperationException>(()=>stream.Add(0d));
SameBits(full,stream.Snapshot());
Console.WriteLine("MATH-RS454-PRESERVED-CONTROLS|exactInBudget=3|strictRefusals=3|unbudgetedExact=2|typedScale=4|streamingOracle=1|atomicRefusals=2|PASS");
Console.WriteLine("MATH-RS454-BINARY-ORACLE|quantitiesSha256="+args[0]+"|statisticsSha256="+args[1]+"|rid="+RuntimeInformation.RuntimeIdentifier+"|PASS");
