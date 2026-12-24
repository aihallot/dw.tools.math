using System.Globalization;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using dw.quantities;
using dw.quantities.expression;
using dw.quantities.standard;

if (args.Length != 4) throw new ArgumentException("Expected oracle path, core, expression and Standard DLL SHA-256.");
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("M15-WIRE-BINARY: " + detail);
}
static string Text(JsonElement row, string key) => row.GetProperty(key).GetString() ?? throw new InvalidDataException("Missing " + key);
static byte[] Utf8(string text) => Encoding.UTF8.GetBytes(text);
static ExactRational Rational(JsonElement row) => new(
    BigInteger.Parse(Text(row, "numerator"), CultureInfo.InvariantCulture),
    BigInteger.Parse(Text(row, "denominator"), CultureInfo.InvariantCulture));
static ExactQuantityWireValue WireQuantity(JsonElement row)
{
    int[] d = row.GetProperty("dimensions").EnumerateArray().Select(x => x.GetInt32()).ToArray();
    Need(d.Length == 8, "oracle dimension arity");
    return new(new Quantity(Rational(row.GetProperty("base")), new DimensionVector(d[0], d[1], d[2], d[3], d[4], d[5], d[6], d[7])),
        Text(row, "catalogue"), Text(row, "catalogueVersion"), Text(row, "profile"), Text(row, "unit"), Text(row, "kind"));
}
static void Refuse<T>(Action action, string id) where T : Exception
{
    try { action(); }
    catch (T error) when (error.GetType() == typeof(T)) { return; }
    throw new InvalidDataException("Expected " + typeof(T).Name + ": " + id);
}
Need(Environment.Version.Major == 11, "net11 runtime");
var assemblies = new[] { typeof(ExactRationalWireCodec).Assembly, typeof(ExpressionParser).Assembly, typeof(ExactQuantityWireCodec).Assembly };
string[] ids = ["dw.quantities", "dw.quantities.expression", "dw.quantities.standard"];
Need(assemblies.Distinct().Count() == 3 && typeof(ExactQuantityWireValue).Assembly == assemblies[2], "assembly ownership");
for (int i = 0; i < ids.Length; i++)
{
    var asm = assemblies[i];
    Need(asm.GetName().Name == ids[i] && !string.IsNullOrEmpty(asm.Location), "loaded assembly: " + ids[i]);
    var hash = Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(asm.Location)));
    Need(hash == args[i + 1], "loaded DLL SHA-256: " + ids[i]);
    Console.WriteLine("M15-WIRE-BINARY-LOADED|id=" + ids[i] + "|sha256=" + hash + "|PASS");
}
using var corpus = JsonDocument.Parse(File.ReadAllBytes(args[0]));
var root = corpus.RootElement;
Need(Text(root, "status") == "expected-only-not-executed", "oracle status");
var positive = root.GetProperty("positive");
var negative = root.GetProperty("negative");
var additional = root.GetProperty("additionalByteVectors");
Need(positive.GetArrayLength() == 12 && negative.GetArrayLength() == 35 && additional.GetArrayLength() == 4, "oracle roster");
var original = CultureInfo.CurrentCulture;
int positiveExecutions = 0;
try
{
    foreach (var culture in new[] { "en-US", "fr-BE", "tr-TR" })
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
        foreach (var row in positive.EnumerateArray())
        {
            var id = Text(row, "id");
            var expected = Utf8(Text(row, "utf8"));
            using var expectedDocument = JsonDocument.Parse(expected);
            var expectedRoot = expectedDocument.RootElement;
            switch (Text(row, "codec"))
            {
                case "rational":
                    var rational = Rational(expectedRoot);
                    Need(ExactRationalWireCodec.Encode(rational).AsSpan().SequenceEqual(expected), "rational encode: " + id);
                    Need(ExactRationalWireCodec.Decode(expected) == rational, "rational decode: " + id);
                    Need(ExactRationalWireCodec.Encode(ExactRationalWireCodec.Decode(expected)).AsSpan().SequenceEqual(expected), "rational replay: " + id);
                    break;
                case "quantity":
                    var quantity = WireQuantity(expectedRoot);
                    Need(ExactQuantityWireCodec.Encode(quantity).AsSpan().SequenceEqual(expected), "quantity encode: " + id);
                    Need(ExactQuantityWireCodec.Decode(expected) == quantity, "quantity decode: " + id);
                    Need(ExactQuantityWireCodec.Encode(ExactQuantityWireCodec.Decode(expected)).AsSpan().SequenceEqual(expected), "quantity replay: " + id);
                    break;
                default: throw new InvalidDataException("Unknown oracle codec");
            }
            positiveExecutions++;
        }
    }
}
finally { CultureInfo.CurrentCulture = original; }
int decodeRefusals = 0;
foreach (var row in negative.EnumerateArray())
{
    var id = Text(row, "id");
    var bytes = Utf8(Text(row, "utf8"));
    switch (Text(row, "codec"))
    {
        case "rational": Refuse<FormatException>(() => _ = ExactRationalWireCodec.Decode(bytes), id); break;
        case "quantity": Refuse<FormatException>(() => _ = ExactQuantityWireCodec.Decode(bytes), id); break;
        default: throw new InvalidDataException("Unknown oracle codec");
    }
    decodeRefusals++;
}
foreach (var row in additional.EnumerateArray())
{
    var id = Text(row, "id");
    byte[] bytes = id switch
    {
        "utf8-over-limit" => Utf8(new string(' ', 16385)),
        "utf8-exact-limit-malformed" => Utf8(new string(' ', 16384)),
        "invalid-utf8" => Convert.FromHexString(Text(row, "hex")),
        "utf8-bom" => new byte[] { 0xef, 0xbb, 0xbf }.Concat(Utf8("{\"version\":\"math-rational/1\",\"numerator\":\"1\",\"denominator\":\"2\"}")).ToArray(),
        _ => throw new InvalidDataException("Unknown byte vector")
    };
    Refuse<FormatException>(() => _ = ExactRationalWireCodec.Decode(bytes), id);
    Refuse<FormatException>(() => _ = ExactQuantityWireCodec.Decode(bytes), id);
    decodeRefusals += 2;
}
var oversized = BigInteger.Pow(10, 256);
int encodeRefusals = 0;
foreach (var value in new[] { new ExactRational(oversized, 1), new ExactRational(-oversized, 1), new ExactRational(1, oversized) })
{
    Refuse<ArgumentException>(() => _ = ExactRationalWireCodec.Encode(value), "rational encode budget");
    encodeRefusals++;
}
var mass = new ExactQuantityWireValue(new Quantity(new ExactRational(1, 4), DimensionVector.MassDimension),
    "math.inherited-standard", "0.2.0", "si", "si.gram", "mass");
foreach (var value in new[] { mass with { Profile = "us-customary" }, mass with { Kind = "nutrient.protein" },
    mass with { BaseQuantity = new Quantity(ExactRational.One, DimensionVector.LengthDimension) } })
{
    Refuse<ArgumentException>(() => _ = ExactQuantityWireCodec.Encode(value), "quantity encode identity");
    encodeRefusals++;
}
var sum = ExpressionParser.Evaluate("1/3 + 1/6");
Need(sum is ExpressionEvaluationOutcome.Success success && success.Quantity.Value == new ExactRational(1, 2) &&
    success.Quantity.Dimension == DimensionVector.Scalar, "exact Expression arithmetic");
Need(positiveExecutions == 36 && decodeRefusals == 43 && encodeRefusals == 6, "executed roster");
Console.WriteLine("M15-WIRE-BINARY|assemblies=3|positiveVectors=12|cultures=3|positiveExecutions=" + positiveExecutions +
    "|decodeRefusals=" + decodeRefusals + "|encodeRefusals=" + encodeRefusals + "|expression=1/2|PASS");
