using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.Json;
using dw.quantities;
using dw.quantities.standard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M15WireGreenTests
{
    private const string ResourceName = "M15MinimalWireOraclesRS640.json";

    private static JsonDocument ReadCorpus()
    {
        using var stream = typeof(M15WireGreenTests).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException("Pinned RS640 oracle resource is missing.");
        return JsonDocument.Parse(stream);
    }

    private static string Text(JsonElement row, string key) => row.GetProperty(key).GetString()!;
    private static byte[] Utf8(string text) => Encoding.UTF8.GetBytes(text);
    private static ExactQuantityWireValue Mass(string unit = "si.gram", string kind = "mass") =>
        new(new Quantity(new ExactRational(1, 4), DimensionVector.MassDimension),
            "math.inherited-standard", "0.2.0", "si", unit, kind);
    private static ExactQuantityWireValue Cup() =>
        new(new Quantity(new ExactRational(1, 4000), new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0)),
            "math.standard", "2026-10-exact-v1", "australian-culinary", "au-metric-cup", "unknown");

    private static ExactRational RationalFor(string id)
    {
        var largest = BigInteger.Pow(10, 256) - BigInteger.One;
        return id switch
        {
            "normalized-negative-denominator" => new ExactRational(-1, -2),
            "exact-decimal-tenth" => ExactRational.ParseInvariantDecimal("0.1"),
            "exact-binary64-tenth" => ExactBinaryNumber.FromDouble(0.1),
            "canonical-zero" => default,
            "independent-256-digit-numerator" => new ExactRational(largest, 1),
            "independent-256-digit-denominator" => new ExactRational(1, largest),
            "signed-256-digit-numerator" => new ExactRational(-largest, 1),
            _ => throw new InvalidOperationException("Unmapped rational oracle: " + id)
        };
    }

    private static ExactQuantityWireValue QuantityFor(string id) => id switch
    {
        "250-gram-unknown-kind" => Mass(kind: "unknown"),
        "250-gram-explicit-mass" => Mass(),
        "quarter-kilogram-presentation" => Mass("si.kilogram"),
        "explicit-australian-cup" => Cup(),
        "electrochemical-voltage-unknown-kind" => new(
            new Quantity(new ExactRational(6, 1), new DimensionVector(2, 1, -3, -1, 0, 0, 0, 0)),
            "math.si-electrochemical", "2026-11-electrochemical-exact-v1", "si", "si.volt", "unknown"),
        _ => throw new InvalidOperationException("Unmapped quantity oracle: " + id)
    };

    [TestMethod]
    public void AllPinnedPositiveVectorsMatchIndependentValuesAndReplay()
    {
        using var corpus = ReadCorpus();
        var rows = corpus.RootElement.GetProperty("positive");
        Assert.AreEqual(12, rows.GetArrayLength());
        var rationalCount = 0;
        var quantityCount = 0;
        foreach (var row in rows.EnumerateArray())
        {
            var id = Text(row, "id");
            var expected = Utf8(Text(row, "utf8"));
            switch (Text(row, "codec"))
            {
                case "rational":
                    var rational = RationalFor(id);
                    CollectionAssert.AreEqual(expected, ExactRationalWireCodec.Encode(rational), id);
                    Assert.AreEqual(rational, ExactRationalWireCodec.Decode(expected), id);
                    CollectionAssert.AreEqual(expected,
                        ExactRationalWireCodec.Encode(ExactRationalWireCodec.Decode(expected)), id);
                    rationalCount++;
                    break;
                case "quantity":
                    var quantity = QuantityFor(id);
                    CollectionAssert.AreEqual(expected, ExactQuantityWireCodec.Encode(quantity), id);
                    Assert.AreEqual(quantity, ExactQuantityWireCodec.Decode(expected), id);
                    CollectionAssert.AreEqual(expected,
                        ExactQuantityWireCodec.Encode(ExactQuantityWireCodec.Decode(expected)), id);
                    quantityCount++;
                    break;
                default:
                    throw new InvalidOperationException("Unknown oracle codec: " + id);
            }
            Console.WriteLine("MATH-RS644-POSITIVE|id=" + id + "|PASS");
        }
        Assert.AreEqual(7, rationalCount);
        Assert.AreEqual(5, quantityCount);
        CollectionAssert.AreEqual(ExactRationalWireCodec.Encode(ExactRational.Zero),
            ExactRationalWireCodec.Encode(default));
        Console.WriteLine("MATH-RS644-POSITIVE|rational=7|quantity=5|replay=12|PASS");
    }

    [TestMethod]
    public void AllPinnedNegativeVectorsRefuseWithFormatException()
    {
        using var corpus = ReadCorpus();
        var rows = corpus.RootElement.GetProperty("negative");
        Assert.AreEqual(35, rows.GetArrayLength());
        foreach (var row in rows.EnumerateArray())
        {
            var id = Text(row, "id");
            var bytes = Utf8(Text(row, "utf8"));
            switch (Text(row, "codec"))
            {
                case "rational":
                    Assert.ThrowsExactly<FormatException>(() => _ = ExactRationalWireCodec.Decode(bytes), id);
                    break;
                case "quantity":
                    Assert.ThrowsExactly<FormatException>(() => _ = ExactQuantityWireCodec.Decode(bytes), id);
                    break;
                default:
                    throw new InvalidOperationException("Unknown oracle codec: " + id);
            }
            Console.WriteLine("MATH-RS644-NEGATIVE|id=" + id + "|PASS");
        }
        Console.WriteLine("MATH-RS644-NEGATIVE|vectors=35|PASS");
    }

    [TestMethod]
    public void AllPinnedByteBoundariesRefuseInBothCodecs()
    {
        using var corpus = ReadCorpus();
        var rows = corpus.RootElement.GetProperty("additionalByteVectors");
        Assert.AreEqual(4, rows.GetArrayLength());
        foreach (var row in rows.EnumerateArray())
        {
            var id = Text(row, "id");
            byte[] bytes = id switch
            {
                "utf8-over-limit" => Utf8(new string(' ', 16385)),
                "utf8-exact-limit-malformed" => Utf8(new string(' ', 16384)),
                "invalid-utf8" => Convert.FromHexString(Text(row, "hex")),
                "utf8-bom" => new byte[] { 0xef, 0xbb, 0xbf }.Concat(
                    Utf8("{\"version\":\"math-rational/1\",\"numerator\":\"1\",\"denominator\":\"2\"}")).ToArray(),
                _ => throw new InvalidOperationException("Unknown byte oracle: " + id)
            };
            Assert.ThrowsExactly<FormatException>(() => _ = ExactRationalWireCodec.Decode(bytes), id);
            Assert.ThrowsExactly<FormatException>(() => _ = ExactQuantityWireCodec.Decode(bytes), id);
            Console.WriteLine("MATH-RS644-BYTES|id=" + id + "|PASS");
        }
        Console.WriteLine("MATH-RS644-BYTES|vectors=4|codecRefusals=8|PASS");
    }

    [TestMethod]
    public void InvalidEncodeInputsRefuseWithoutChangingCoreArithmetic()
    {
        var tooLarge = BigInteger.Pow(10, 256);
        Assert.ThrowsExactly<ArgumentException>(() => _ = ExactRationalWireCodec.Encode(new ExactRational(tooLarge, 1)));
        Assert.ThrowsExactly<ArgumentException>(() => _ = ExactRationalWireCodec.Encode(new ExactRational(-tooLarge, 1)));
        Assert.ThrowsExactly<ArgumentException>(() => _ = ExactRationalWireCodec.Encode(new ExactRational(1, tooLarge)));
        Assert.ThrowsExactly<ArgumentNullException>(() => _ = ExactQuantityWireCodec.Encode(null!));
        var mass = Mass();
        ExactQuantityWireValue[] invalid =
        [
            mass with { CatalogueId = "unregistered" },
            mass with { CatalogueVersion = "0.2.1" },
            mass with { Profile = "us-customary" },
            mass with { PresentationUnitId = "SI.GRAM" },
            mass with { PresentationUnitId = new string('a', 129) },
            mass with { PresentationUnitId = null! },
            mass with { Kind = "nutrient.protein" },
            mass with { BaseQuantity = new Quantity(ExactRational.One, DimensionVector.LengthDimension) },
            mass with { BaseQuantity = new Quantity(ExactRational.One, new DimensionVector(65, 1, 0, 0, 0, 0, 0, 0)) },
            mass with { BaseQuantity = new Quantity(new ExactRational(tooLarge, 1), DimensionVector.MassDimension) },
            Cup() with { PresentationUnitId = "cup" },
            Cup() with { Kind = "mass" },
            mass with { BaseQuantity = new Quantity(ExactRational.One, DimensionVector.TemperatureDimension),
                PresentationUnitId = "si.kelvin", Kind = "unknown" },
            mass with { BaseQuantity = new Quantity(ExactRational.One, DimensionVector.TemperatureDimension),
                PresentationUnitId = "si.celsius", Kind = "unknown" }
        ];
        foreach (var value in invalid)
            Assert.ThrowsExactly<ArgumentException>(() => _ = ExactQuantityWireCodec.Encode(value));
        Assert.AreEqual(tooLarge, new ExactRational(tooLarge, 1).Numerator);
        Console.WriteLine("MATH-RS644-ENCODE-REFUSALS|rational=3|quantity=15|coreUnchanged=true|PASS");
    }

    [TestMethod]
    public void QuantityOuterShapeAndDepthAreClosed()
    {
        var canonical = Encoding.UTF8.GetString(ExactQuantityWireCodec.Encode(Mass()));
        var alternatives = new[]
        {
            canonical + " ",
            canonical.Replace("\"kind\":\"mass\"", "\"kind\":\"mass\",\"kind\":\"mass\"", StringComparison.Ordinal),
            canonical.Replace("\"kind\":\"mass\"", "\"kind\":\"mass\",\"extra\":0", StringComparison.Ordinal),
            canonical.Replace(",\"kind\":\"mass\"", "", StringComparison.Ordinal),
            canonical.Replace("\"kind\":\"mass\"", "\"kind\":\"\\u006dass\"", StringComparison.Ordinal),
            canonical.Replace("\"kind\":\"mass\"", "\"kind\":\"mass\",\"nested\":" + new string('[', 9) +
                "0" + new string(']', 9), StringComparison.Ordinal),
            canonical.Replace("[0,1,0,0,0,0,0,0]", "[-0,1,0,0,0,0,0,0]", StringComparison.Ordinal)
        };
        foreach (var alternative in alternatives)
        {
            Assert.AreNotEqual(canonical, alternative);
            Assert.ThrowsExactly<FormatException>(() => _ = ExactQuantityWireCodec.Decode(Utf8(alternative)));
        }
        Assert.ThrowsExactly<FormatException>(() => _ = ExactQuantityWireCodec.Decode(ReadOnlyMemory<byte>.Empty));
        Assert.ThrowsExactly<FormatException>(() => _ = ExactRationalWireCodec.Decode(ReadOnlyMemory<byte>.Empty));
        Console.WriteLine("MATH-RS644-CLOSED-SHAPE|quantityAlternatives=7|emptyRefusals=2|PASS");
    }

    [TestMethod]
    public void PresentationAndKindStayExplicitAcrossCultures()
    {
        var gram = Mass(kind: "unknown");
        var kilogram = Mass("si.kilogram", "mass");
        var gramBytes = ExactQuantityWireCodec.Encode(gram);
        var kiloBytes = ExactQuantityWireCodec.Encode(kilogram);
        Assert.IsFalse(gramBytes.AsSpan().SequenceEqual(kiloBytes));
        var original = CultureInfo.CurrentCulture;
        try
        {
            foreach (var name in new[] { "en-US", "fr-BE", "tr-TR" })
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(name);
                CollectionAssert.AreEqual(gramBytes, ExactQuantityWireCodec.Encode(gram), name);
                CollectionAssert.AreEqual(kiloBytes, ExactQuantityWireCodec.Encode(kilogram), name);
                var decodedGram = ExactQuantityWireCodec.Decode(gramBytes);
                var decodedKilo = ExactQuantityWireCodec.Decode(kiloBytes);
                Assert.AreEqual(decodedGram.BaseQuantity, decodedKilo.BaseQuantity);
                Assert.AreEqual("unknown", decodedGram.Kind);
                Assert.AreEqual("mass", decodedKilo.Kind);
                Assert.AreNotEqual(decodedGram.PresentationUnitId, decodedKilo.PresentationUnitId);
            }
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
        Console.WriteLine("MATH-RS644-PRESENTATION|cultures=3|baseUnchanged=true|kindExplicit=true|PASS");
    }
}
