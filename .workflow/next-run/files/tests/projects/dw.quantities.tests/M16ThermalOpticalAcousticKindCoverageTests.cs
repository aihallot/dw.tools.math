using System.Text.Json;
using dw.quantities;
using dw.quantities.standard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M16ThermalOpticalAcousticKindCoverageTests
{
    private const string OraclePath = "docs/planning/evidence/m16-thermal-optical-acoustic-reference-oracles-rs721.json";
    private const string LedgerPath = "docs/planning/evidence/m16-thermal-optical-acoustic-green-coverage-rs732.json";

    [TestMethod]
    public void AllTwentyTwoExactKindsMatchFrozenDimensionsAndExplicitAdmission()
    {
        using var oracle = ReadFixture(OraclePath);
        using var ledger = ReadFixture(LedgerPath);
        var value = new ExactRational(7, 3);
        var actual = new Dictionary<string, (Quantity Value, Func<Quantity, Quantity> Bridge)>(StringComparer.Ordinal)
        {
            ["absolute-temperature"] = (new AbsoluteTemperature(value).ToQuantity(), q => AbsoluteTemperature.FromQuantity(q, "absolute-temperature", "rs732-reference").ToQuantity()),
            ["temperature-interval"] = (new TemperatureInterval(value).ToQuantity(), q => TemperatureInterval.FromQuantity(q, "temperature-interval", "rs732-reference").ToQuantity()),
            ["mass"] = (new Mass(value).ToQuantity(), q => Mass.FromQuantity(q, "mass", "rs732-reference").ToQuantity()),
            ["specific-heat-capacity"] = (new SpecificHeatCapacity(value).ToQuantity(), q => SpecificHeatCapacity.FromQuantity(q, "specific-heat-capacity", "rs732-reference").ToQuantity()),
            ["heat-capacity"] = (new HeatCapacity(value).ToQuantity(), q => HeatCapacity.FromQuantity(q, "heat-capacity", "rs732-reference").ToQuantity()),
            ["heat-transfer"] = (new HeatTransfer(value).ToQuantity(), q => HeatTransfer.FromQuantity(q, "heat-transfer", "rs732-reference").ToQuantity()),
            ["work-by-system"] = (new WorkBySystem(value).ToQuantity(), q => WorkBySystem.FromQuantity(q, "work-by-system", "rs732-reference").ToQuantity()),
            ["internal-energy-change"] = (new InternalEnergyChange(value).ToQuantity(), q => InternalEnergyChange.FromQuantity(q, "internal-energy-change", "rs732-reference").ToQuantity()),
            ["entropy-change"] = (new EntropyChange(value).ToQuantity(), q => EntropyChange.FromQuantity(q, "entropy-change", "rs732-reference").ToQuantity()),
            ["wavelength"] = (new Wavelength(value).ToQuantity(), q => Wavelength.FromQuantity(q, "wavelength", "rs732-reference").ToQuantity()),
            ["frequency"] = (new Frequency(value).ToQuantity(), q => Frequency.FromQuantity(q, "frequency", "rs732-reference").ToQuantity()),
            ["angular-frequency"] = (new AngularFrequency(value).ToQuantity(), q => AngularFrequency.FromQuantity(q, "angular-frequency", "rs732-reference").ToQuantity()),
            ["speed"] = (new Speed(value).ToQuantity(), q => Speed.FromQuantity(q, "speed", "rs732-reference").ToQuantity()),
            ["refractive-index"] = (new RefractiveIndex(value).ToQuantity(), q => RefractiveIndex.FromQuantity(q, "refractive-index", "rs732-reference").ToQuantity()),
            ["plane-angle"] = (new PlaneAngle(value).ToQuantity(), q => PlaneAngle.FromQuantity(q, "plane-angle", "rs732-reference").ToQuantity()),
            ["focal-length"] = (new FocalLength(value).ToQuantity(), q => FocalLength.FromQuantity(q, "focal-length", "rs732-reference").ToQuantity()),
            ["object-distance"] = (new ObjectDistance(value).ToQuantity(), q => ObjectDistance.FromQuantity(q, "object-distance", "rs732-reference").ToQuantity()),
            ["image-distance"] = (new ImageDistance(value).ToQuantity(), q => ImageDistance.FromQuantity(q, "image-distance", "rs732-reference").ToQuantity()),
            ["transverse-magnification"] = (new TransverseMagnification(value).ToQuantity(), q => TransverseMagnification.FromQuantity(q, "transverse-magnification", "rs732-reference").ToQuantity()),
            ["acoustic-power"] = (new AcousticPower(value).ToQuantity(), q => AcousticPower.FromQuantity(q, "acoustic-power", "rs732-reference").ToQuantity()),
            ["area"] = (new Area(value).ToQuantity(), q => Area.FromQuantity(q, "area", "rs732-reference").ToQuantity()),
            ["acoustic-intensity"] = (new AcousticIntensity(value).ToQuantity(), q => AcousticIntensity.FromQuantity(q, "acoustic-intensity", "rs732-reference").ToQuantity()),
        };
        var rows = oracle.RootElement.GetProperty("kinds").EnumerateArray().ToArray();
        var dispositions = ledger.RootElement.GetProperty("kindRows").EnumerateArray()
            .ToDictionary(x => Text(x, "id"), StringComparer.Ordinal);
        Assert.AreEqual(23, rows.Length);
        Assert.AreEqual(23, dispositions.Count);
        Assert.AreEqual(22, actual.Count);
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var d = row.GetProperty("dimension").EnumerateArray().Select(x => x.GetInt32()).ToArray();
            Assert.AreEqual(8, d.Length, id);
            var expectedDimension = new DimensionVector(d[0], d[1], d[2], d[3], d[4], d[5], d[6], d[7]);
            var disposition = dispositions[id];
            CollectionAssert.AreEqual(d, disposition.GetProperty("dimension").EnumerateArray().Select(x => x.GetInt32()).ToArray(), id);
            if (id == "sound-intensity-level")
            {
                Assert.IsTrue(expectedDimension == DimensionVector.Scalar, id);
                Assert.AreEqual("approximate-referenced-result-only", Text(disposition, "disposition"));
                Assert.IsNull(typeof(Quantity).Assembly.GetType("dw.quantities.SoundIntensityLevel"));
                continue;
            }

            Assert.IsTrue(actual.Remove(id, out var item), id);
            Assert.AreEqual("exact-nominal", Text(disposition, "disposition"), id);
            var expected = new Quantity(value, expectedDimension);
            Assert.AreEqual(expected, item.Value, id);
            Assert.AreEqual(expected, item.Bridge(expected), id);
            var declaredType = typeof(Quantity).Assembly.GetType(Text(disposition, "type"));
            Assert.IsNotNull(declaredType, id);
            Assert.IsTrue(declaredType.IsPublic && declaredType.IsValueType, id);
        }
        Assert.AreEqual(0, actual.Count);
        Console.WriteLine("MATH-RS732-KINDS|exactNominal=22|approximateReferenced=1|dimensionsAndBridges=true|PASS");
    }

    [TestMethod]
    public void AllSixFrozenTemperatureRowsTraverseTheExplicitTaggedNominalKelvinBridge()
    {
        using var oracle = ReadFixture(OraclePath);
        var rows = oracle.RootElement.GetProperty("temperature").GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(6, rows.Length);
        var catalogue = ExactTemperatureUnitCatalog.V1;
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var source = Text(row, "source");
            var target = Text(row, "target");
            var kind = Enum.Parse<TemperatureKind>(Text(row, "kind"));
            var input = new TemperatureMeasurement(R(row, "input"), kind);
            var expected = new TemperatureMeasurement(R(row, "expected"), kind);
            var baseInput = catalogue.Convert(input, source, "si.kelvin");
            var baseExpected = catalogue.Convert(expected, target, "si.kelvin");
            var admitted = kind == TemperatureKind.Absolute
                ? AbsoluteTemperature.FromBaseKelvin(baseInput).ToBaseKelvin()
                : TemperatureInterval.FromBaseKelvin(baseInput).ToBaseKelvin();
            var admittedExpected = kind == TemperatureKind.Absolute
                ? AbsoluteTemperature.FromBaseKelvin(baseExpected).ToBaseKelvin()
                : TemperatureInterval.FromBaseKelvin(baseExpected).ToBaseKelvin();
            Assert.AreEqual(baseExpected, admitted, id);
            Assert.AreEqual(expected, catalogue.Convert(admitted, "si.kelvin", target), id);
            Assert.AreEqual(input, catalogue.Convert(admittedExpected, "si.kelvin", source), id);
            if (kind == TemperatureKind.Absolute)
                Assert.ThrowsExactly<ArgumentException>(() => TemperatureInterval.FromBaseKelvin(admitted), id);
            else
                Assert.ThrowsExactly<ArgumentException>(() => AbsoluteTemperature.FromBaseKelvin(admitted), id);
        }
        var witness = oracle.RootElement.GetProperty("expectedRefusals").EnumerateArray()
            .Single(x => Text(x, "id") == "ordinary-below-zero");
        var negative = ExactRational.ParseInvariant(witness.GetProperty("operands")[0].GetString()!);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            catalogue.Convert(TemperatureMeasurement.Absolute(negative), "si.kelvin", "si.celsius"));
        Console.WriteLine("MATH-RS732-TAGGED-TEMPERATURE|rows=6|forward=6|inverse=6|crossTagRefusal=6|belowZeroRefused=true|PASS");
    }

    private static string Text(JsonElement row, string key) => row.GetProperty(key).GetString()!;
    private static ExactRational R(JsonElement row, string key) => ExactRational.ParseInvariant(Text(row, key));

    private static JsonDocument ReadFixture(string relativePath)
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var path = Path.Combine(directory.FullName, relativePath);
            if (File.Exists(Path.Combine(directory.FullName, "global.json")) && File.Exists(path))
                return JsonDocument.Parse(File.ReadAllText(path));
            directory = directory.Parent;
        }
        throw new InvalidOperationException("The pinned C04 fixture is required.");
    }
}
