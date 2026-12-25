#:property TargetFramework=net11.0
#:property PublishAot=false
using System;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.InteropServices;

// Independent literal witnesses only. No Math product or external provider is loaded.
static T Add<T>(T a, T b) where T : IAdditionOperators<T, T, T> => a + b;
static void Need(bool condition, string id)
{
    if (!condition) throw new InvalidOperationException("M18-PRECISION|" + id + "|FAIL");
    Console.WriteLine("M18-PRECISION|" + id + "|PASS");
}
if (args.Length != 1 || args[0] != "--observe")
    throw new ArgumentException("Only --observe is admitted.");

Console.WriteLine("M18-PRECISION-RUNTIME|" + RuntimeInformation.FrameworkDescription +
    "|version=" + Environment.Version + "|tfm=" + AppContext.TargetFrameworkName +
    "|architecture=" + RuntimeInformation.ProcessArchitecture);
var watch = Stopwatch.StartNew();

var large = BigInteger.One << 255;
var sum = Add(large, BigInteger.One);
Need(large.GetBitLength() == 256 && sum.GetBitLength() == 256 &&
    sum - large == BigInteger.One, "bounded-integer-generic-add");

decimal one = 1m, three = 3m, eight = 8m;
decimal third = one / three;
Need(BigInteger.Pow(10, 28) % 3 == BigInteger.One &&
    third == 0.3333333333333333333333333333m, "one-third-nonrepresentable");
Need(one / eight == 0.125m && Add(0.125m, 0.125m) == 0.25m,
    "one-eighth-exact");

decimal maximum = decimal.MaxValue;
bool overflow = false;
try { _ = Add(maximum, one); }
catch (OverflowException) { overflow = true; }
Need(overflow, "decimal-overflow");

double tenth = 0.1, fifth = 0.2;
double rounded = Add(tenth, fifth);
Need(BitConverter.DoubleToInt64Bits(rounded) == 0x3fd3333333333334L &&
    new BigInteger(1351079888211149L) * 10 != new BigInteger(4503599627370496L) * 3,
    "binary64-not-exact-three-tenths");

var z = new Complex(3, 4);
var conjugate = new Complex(3, -4);
Need(z * conjugate == new Complex(25, 0) &&
    Add(z, conjugate) == new Complex(6, 0), "complex-conjugate");

watch.Stop();
Console.WriteLine("M18-PRECISION-COST|cases=6|operandBitsMax=256|elapsedTicks=" +
    watch.ElapsedTicks + "|frequency=" + Stopwatch.Frequency + "|singleRunNotBenchmark=true");
Console.WriteLine("M18-PRECISION-DISPOSITION|interval=deferred|tensor=deferred|provider=not-admitted|certifiedError=false");
