using System.Globalization;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using dw.quantities;
using dw.quantities.standard;
using dw.quantities.expression;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M15WireVerifyTests
{
    // Independently retained RS635 observed rows, before either codec existed.
    // The test checks the actual catalogue definitions and derives expected bytes
    // from these pinned values, not from either production encoder.
    private sealed record Row(string Catalogue, string Version, string Id, string Profile,
        UnitSystem System, DimensionVector Dimension, string Scale, string Offset, UnitTransformKind Transform);

    private static readonly Row[] Rows =
    [
        new("math.si-electrochemical", "2026-11-electrochemical-exact-v1", "si.ampere", "si", UnitSystem.Si, new DimensionVector(0, 0, 0, 1, 0, 0, 0, 0), "1", "0", UnitTransformKind.Linear),
        new("math.si-electrochemical", "2026-11-electrochemical-exact-v1", "si.mole", "si", UnitSystem.Si, new DimensionVector(0, 0, 0, 0, 0, 1, 0, 0), "1", "0", UnitTransformKind.Linear),
        new("math.si-electrochemical", "2026-11-electrochemical-exact-v1", "si.mole-per-cubic-metre", "si", UnitSystem.Si, new DimensionVector(-3, 0, 0, 0, 0, 1, 0, 0), "1", "0", UnitTransformKind.Linear),
        new("math.si-electrochemical", "2026-11-electrochemical-exact-v1", "si.ohm", "si", UnitSystem.Si, new DimensionVector(2, 1, -3, -2, 0, 0, 0, 0), "1", "0", UnitTransformKind.Linear),
        new("math.si-electrochemical", "2026-11-electrochemical-exact-v1", "si.volt", "si", UnitSystem.Si, new DimensionVector(2, 1, -3, -1, 0, 0, 0, 0), "1", "0", UnitTransformKind.Linear),
        new("math.si-electrochemical", "2026-11-electrochemical-exact-v1", "si.watt", "si", UnitSystem.Si, new DimensionVector(2, 1, -3, 0, 0, 0, 0, 0), "1", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "au.cup", "australian-culinary", UnitSystem.AustralianCulinary, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), "1/4000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "au.tablespoon", "australian-culinary", UnitSystem.AustralianCulinary, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), "1/50000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "au.teaspoon", "australian-culinary", UnitSystem.AustralianCulinary, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), "1/200000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "iec.exbibyte", "iec-binary", UnitSystem.IecBinary, new DimensionVector(0, 0, 0, 0, 0, 0, 0, 1), "1152921504606846976", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "iec.gibibyte", "iec-binary", UnitSystem.IecBinary, new DimensionVector(0, 0, 0, 0, 0, 0, 0, 1), "1073741824", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "iec.kibibyte", "iec-binary", UnitSystem.IecBinary, new DimensionVector(0, 0, 0, 0, 0, 0, 0, 1), "1024", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "iec.mebibyte", "iec-binary", UnitSystem.IecBinary, new DimensionVector(0, 0, 0, 0, 0, 0, 0, 1), "1048576", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "iec.pebibyte", "iec-binary", UnitSystem.IecBinary, new DimensionVector(0, 0, 0, 0, 0, 0, 0, 1), "1125899906842624", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "iec.tebibyte", "iec-binary", UnitSystem.IecBinary, new DimensionVector(0, 0, 0, 0, 0, 0, 0, 1), "1099511627776", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "iec.yobibyte", "iec-binary", UnitSystem.IecBinary, new DimensionVector(0, 0, 0, 0, 0, 0, 0, 1), "1208925819614629174706176", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "iec.zebibyte", "iec-binary", UnitSystem.IecBinary, new DimensionVector(0, 0, 0, 0, 0, 0, 0, 1), "1180591620717411303424", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "imperial.acre", "british-imperial", UnitSystem.BritishImperial, new DimensionVector(2, 0, 0, 0, 0, 0, 0, 0), "316160658/78125", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "imperial.foot", "british-imperial", UnitSystem.BritishImperial, new DimensionVector(1, 0, 0, 0, 0, 0, 0, 0), "381/1250", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "imperial.gallon", "british-imperial", UnitSystem.BritishImperial, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), "454609/100000000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "imperial.inch", "british-imperial", UnitSystem.BritishImperial, new DimensionVector(1, 0, 0, 0, 0, 0, 0, 0), "127/5000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "imperial.mile", "british-imperial", UnitSystem.BritishImperial, new DimensionVector(1, 0, 0, 0, 0, 0, 0, 0), "201168/125", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "imperial.ounce", "british-imperial", UnitSystem.BritishImperial, new DimensionVector(0, 1, 0, 0, 0, 0, 0, 0), "45359237/1600000000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "imperial.pint", "british-imperial", UnitSystem.BritishImperial, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), "454609/800000000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "imperial.pound", "british-imperial", UnitSystem.BritishImperial, new DimensionVector(0, 1, 0, 0, 0, 0, 0, 0), "45359237/100000000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "imperial.square-foot", "british-imperial", UnitSystem.BritishImperial, new DimensionVector(2, 0, 0, 0, 0, 0, 0, 0), "145161/1562500", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "imperial.yard", "british-imperial", UnitSystem.BritishImperial, new DimensionVector(1, 0, 0, 0, 0, 0, 0, 0), "1143/1250", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "information.byte", "si", UnitSystem.Si, new DimensionVector(0, 0, 0, 0, 0, 0, 0, 1), "1", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "metric.cup", "metric-international", UnitSystem.MetricInternational, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), "1/4000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "metric.kilometre-per-hour", "metric-international", UnitSystem.MetricInternational, new DimensionVector(1, 0, -1, 0, 0, 0, 0, 0), "5/18", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "metric.litre", "metric-international", UnitSystem.MetricInternational, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), "1/1000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "metric.millilitre", "metric-international", UnitSystem.MetricInternational, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), "1/1000000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "metric.pint", "metric-international", UnitSystem.MetricInternational, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), "1/2000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "metric.tablespoon", "metric-international", UnitSystem.MetricInternational, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), "3/200000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "metric.teaspoon", "metric-international", UnitSystem.MetricInternational, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), "1/200000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "si.celsius", "si", UnitSystem.Si, new DimensionVector(0, 0, 0, 0, 1, 0, 0, 0), "1", "5463/20", UnitTransformKind.AbsoluteTemperature),
        new("math.inherited-standard", "0.2.0", "si.centimetre", "si", UnitSystem.Si, new DimensionVector(1, 0, 0, 0, 0, 0, 0, 0), "1/100", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "si.cubic-metre", "si", UnitSystem.Si, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), "1", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "si.exabyte", "si", UnitSystem.Si, new DimensionVector(0, 0, 0, 0, 0, 0, 0, 1), "1000000000000000000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "si.gigabyte", "si", UnitSystem.Si, new DimensionVector(0, 0, 0, 0, 0, 0, 0, 1), "1000000000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "si.gram", "si", UnitSystem.Si, new DimensionVector(0, 1, 0, 0, 0, 0, 0, 0), "1/1000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "si.hour", "si", UnitSystem.Si, new DimensionVector(0, 0, 1, 0, 0, 0, 0, 0), "3600", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "si.kelvin", "si", UnitSystem.Si, new DimensionVector(0, 0, 0, 0, 1, 0, 0, 0), "1", "0", UnitTransformKind.AbsoluteTemperature),
        new("math.inherited-standard", "0.2.0", "si.kilobyte", "si", UnitSystem.Si, new DimensionVector(0, 0, 0, 0, 0, 0, 0, 1), "1000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "si.kilogram", "si", UnitSystem.Si, new DimensionVector(0, 1, 0, 0, 0, 0, 0, 0), "1", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "si.kilometre", "si", UnitSystem.Si, new DimensionVector(1, 0, 0, 0, 0, 0, 0, 0), "1000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "si.megabyte", "si", UnitSystem.Si, new DimensionVector(0, 0, 0, 0, 0, 0, 0, 1), "1000000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "si.metre", "si", UnitSystem.Si, new DimensionVector(1, 0, 0, 0, 0, 0, 0, 0), "1", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "si.metre-per-second", "si", UnitSystem.Si, new DimensionVector(1, 0, -1, 0, 0, 0, 0, 0), "1", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "si.millimetre", "si", UnitSystem.Si, new DimensionVector(1, 0, 0, 0, 0, 0, 0, 0), "1/1000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "si.minute", "si", UnitSystem.Si, new DimensionVector(0, 0, 1, 0, 0, 0, 0, 0), "60", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "si.petabyte", "si", UnitSystem.Si, new DimensionVector(0, 0, 0, 0, 0, 0, 0, 1), "1000000000000000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "si.second", "si", UnitSystem.Si, new DimensionVector(0, 0, 1, 0, 0, 0, 0, 0), "1", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "si.square-metre", "si", UnitSystem.Si, new DimensionVector(2, 0, 0, 0, 0, 0, 0, 0), "1", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "si.terabyte", "si", UnitSystem.Si, new DimensionVector(0, 0, 0, 0, 0, 0, 0, 1), "1000000000000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "si.yottabyte", "si", UnitSystem.Si, new DimensionVector(0, 0, 0, 0, 0, 0, 0, 1), "1000000000000000000000000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "si.zettabyte", "si", UnitSystem.Si, new DimensionVector(0, 0, 0, 0, 0, 0, 0, 1), "1000000000000000000000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "us.cup", "us-customary", UnitSystem.UsCustomary, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), "473176473/2000000000000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "us.fahrenheit", "us-customary", UnitSystem.UsCustomary, new DimensionVector(0, 0, 0, 0, 1, 0, 0, 0), "5/9", "45967/180", UnitTransformKind.AbsoluteTemperature),
        new("math.inherited-standard", "0.2.0", "us.gallon", "us-customary", UnitSystem.UsCustomary, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), "473176473/125000000000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "us.mile-per-hour", "us-customary", UnitSystem.UsCustomary, new DimensionVector(1, 0, -1, 0, 0, 0, 0, 0), "1397/3125", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "us.pint", "us-customary", UnitSystem.UsCustomary, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), "473176473/1000000000000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "us.tablespoon", "us-customary", UnitSystem.UsCustomary, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), "473176473/32000000000000", "0", UnitTransformKind.Linear),
        new("math.inherited-standard", "0.2.0", "us.teaspoon", "us-customary", UnitSystem.UsCustomary, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), "157725491/32000000000000", "0", UnitTransformKind.Linear),
        new("math.standard", "2026-10-exact-v1", "au-beer-pint-570ml", "australian-culinary", UnitSystem.AustralianCulinary, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), "57/100000", "0", UnitTransformKind.Linear),
        new("math.standard", "2026-10-exact-v1", "au-metric-cup", "australian-culinary", UnitSystem.AustralianCulinary, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), "1/4000", "0", UnitTransformKind.Linear),
        new("math.standard", "2026-10-exact-v1", "byte", "iec-binary", UnitSystem.IecBinary, new DimensionVector(0, 0, 0, 0, 0, 0, 0, 1), "1", "0", UnitTransformKind.Linear),
        new("math.standard", "2026-10-exact-v1", "centimetre", "si", UnitSystem.Si, new DimensionVector(1, 0, 0, 0, 0, 0, 0, 0), "1/100", "0", UnitTransformKind.Linear),
        new("math.standard", "2026-10-exact-v1", "inch", "british-imperial", UnitSystem.BritishImperial, new DimensionVector(1, 0, 0, 0, 0, 0, 0, 0), "127/5000", "0", UnitTransformKind.Linear),
        new("math.standard", "2026-10-exact-v1", "kibibyte", "iec-binary", UnitSystem.IecBinary, new DimensionVector(0, 0, 0, 0, 0, 0, 0, 1), "1024", "0", UnitTransformKind.Linear),
        new("math.standard", "2026-10-exact-v1", "kilometre", "si", UnitSystem.Si, new DimensionVector(1, 0, 0, 0, 0, 0, 0, 0), "1000", "0", UnitTransformKind.Linear),
        new("math.standard", "2026-10-exact-v1", "metre", "si", UnitSystem.Si, new DimensionVector(1, 0, 0, 0, 0, 0, 0, 0), "1", "0", UnitTransformKind.Linear),
        new("math.standard", "2026-10-exact-v1", "minute", "si", UnitSystem.Si, new DimensionVector(0, 0, 1, 0, 0, 0, 0, 0), "60", "0", UnitTransformKind.Linear),
        new("math.standard", "2026-10-exact-v1", "second", "si", UnitSystem.Si, new DimensionVector(0, 0, 1, 0, 0, 0, 0, 0), "1", "0", UnitTransformKind.Linear),
        new("math.standard", "2026-10-exact-v1", "uk-imperial-cup", "british-imperial", UnitSystem.BritishImperial, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), "454609/1600000000", "0", UnitTransformKind.Linear),
        new("math.standard", "2026-10-exact-v1", "uk-imperial-pint", "british-imperial", UnitSystem.BritishImperial, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), "454609/800000000", "0", UnitTransformKind.Linear),
        new("math.standard", "2026-10-exact-v1", "us-liquid-cup", "us-customary", UnitSystem.UsCustomary, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), "473176473/2000000000000", "0", UnitTransformKind.Linear),
        new("math.standard", "2026-10-exact-v1", "us-liquid-pint", "us-customary", UnitSystem.UsCustomary, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), "473176473/1000000000000", "0", UnitTransformKind.Linear),
    ];

    private static readonly (string Catalogue, string Version)[] Selectors =
    [
        ("math.standard", "2026-10-exact-v1"),
        ("math.inherited-standard", "0.2.0"),
        ("math.si-electrochemical", "2026-11-electrochemical-exact-v1")
    ];

    private static readonly string[] Profiles =
        ["si", "metric-international", "us-customary", "british-imperial", "australian-culinary", "iec-binary"];

    private static byte[] Bytes(string value) => Encoding.UTF8.GetBytes(value);
    private static string Number(BigInteger n) => n.ToString(CultureInfo.InvariantCulture);
    private static string RationalJson(string numerator, string denominator) =>
        "{\"version\":\"math-rational/1\",\"numerator\":\"" + numerator +
        "\",\"denominator\":\"" + denominator + "\"}";
    private static string RationalJson(ExactRational value) =>
        RationalJson(Number(value.Numerator), Number(value.Denominator));

    private static string QuantityJson(ExactQuantityWireValue value, string? baseJson = null)
    {
        var d = value.BaseQuantity.Dimension;
        var dimensions = string.Join(",", new[] { d.Length, d.Mass, d.Time, d.ElectricCurrent,
            d.Temperature, d.AmountOfSubstance, d.LuminousIntensity, d.Information }
            .Select(n => n.ToString(CultureInfo.InvariantCulture)));
        return "{\"version\":\"math-quantity/1\",\"base\":" +
            (baseJson ?? RationalJson(value.BaseQuantity.Value)) + ",\"dimensions\":[" + dimensions +
            "],\"catalogue\":\"" + value.CatalogueId + "\",\"catalogueVersion\":\"" + value.CatalogueVersion +
            "\",\"profile\":\"" + value.Profile + "\",\"unit\":\"" + value.PresentationUnitId +
            "\",\"kind\":\"" + value.Kind + "\"}";
    }

    private static ExactQuantityWireValue Value(Row row, ExactRational magnitude, string kind = "unknown") =>
        new(new Quantity(magnitude, row.Dimension), row.Catalogue, row.Version, row.Profile, row.Id, kind);

    private static ExactQuantityWireValue Mass(ExactRational magnitude) =>
        new(new Quantity(magnitude, DimensionVector.MassDimension),
            "math.inherited-standard", "0.2.0", "si", "si.gram", "mass");

    private static void VerifyQuantity(ExactQuantityWireValue value, string context)
    {
        var expected = Bytes(QuantityJson(value));
        CollectionAssert.AreEqual(expected, ExactQuantityWireCodec.Encode(value), context);
        var decoded = ExactQuantityWireCodec.Decode(expected);
        Assert.AreEqual(value, decoded, context);
        CollectionAssert.AreEqual(expected, ExactQuantityWireCodec.Encode(decoded), context);
    }

    private static void RefuseQuantity(ExactQuantityWireValue value, string context)
    {
        Assert.ThrowsExactly<ArgumentException>(() => _ = ExactQuantityWireCodec.Encode(value), context);
        var expectedInvalid = Bytes(QuantityJson(value));
        Assert.ThrowsExactly<FormatException>(() => _ = ExactQuantityWireCodec.Decode(expectedInvalid), context);
    }

    [TestMethod]
    public void CompleteRetainedCatalogueHasIndependentCanonicalAdmissionAndRefusal()
    {
        var actual = StandardUnitCatalog.All.Select(x => (Catalogue: "math.standard", Unit: x))
            .Concat(InheritedStandardUnitCatalog.All.Select(x => (Catalogue: "math.inherited-standard", Unit: x)))
            .Concat(ElectrochemicalUnitProfile.All.Select(x => (Catalogue: "math.si-electrochemical", Unit: x)))
            .ToDictionary(x => (x.Catalogue, x.Unit.Id), x => x.Unit);
        Assert.AreEqual(78, actual.Count);
        Assert.AreEqual(78, Rows.Length);
        Assert.AreEqual(78, Rows.Select(x => x.Id).Distinct(StringComparer.Ordinal).Count());
        Assert.IsTrue(actual.Keys.ToHashSet().SetEquals(Rows.Select(x => (x.Catalogue, x.Id))));
        Assert.IsTrue(Rows.Select(x => x.Profile).ToHashSet(StringComparer.Ordinal).SetEquals(Profiles));

        var admitted = 0;
        var affine = 0;
        var mass = 0;
        var magnitudes = new[] { new ExactRational(-17, 7), ExactRational.Zero, new ExactRational(29, 11) };
        foreach (var row in Rows)
        {
            var unit = actual[(row.Catalogue, row.Id)];
            Assert.AreEqual(row.System, unit.System, row.Id);
            Assert.AreEqual(row.Dimension, unit.Dimension, row.Id);
            Assert.AreEqual(row.Transform, unit.TransformKind, row.Id);
            var scale = ExactRational.ParseInvariant(row.Scale);
            var offset = ExactRational.ParseInvariant(row.Offset);
            Assert.AreEqual(scale, unit.ScaleToBase, row.Id);
            Assert.AreEqual(offset, unit.OffsetToBase, row.Id);
            var sample = new ExactRational(17, 7);
            Assert.AreEqual(sample * scale + offset, unit.ToBase(sample), row.Id);
            Assert.AreEqual(sample, unit.FromBase(sample * scale + offset), row.Id);

            if (row.Transform == UnitTransformKind.AbsoluteTemperature)
            {
                RefuseQuantity(Value(row, sample), row.Id);
                affine++;
                Console.WriteLine("MATH-RS646-CATALOGUE|id=" + row.Id + "|affine=refused|PASS");
                continue;
            }

            foreach (var magnitude in magnitudes)
                VerifyQuantity(Value(row, magnitude), row.Id);
            if (row.Dimension == DimensionVector.MassDimension)
            {
                VerifyQuantity(Value(row, sample, "mass"), row.Id);
                mass++;
            }
            admitted++;
            Console.WriteLine("MATH-RS646-CATALOGUE|id=" + row.Id + "|linear=admitted|baseReplay=3|PASS");
        }
        Assert.AreEqual(75, admitted);
        Assert.AreEqual(3, affine);
        Assert.AreEqual(4, mass);
        Console.WriteLine("MATH-RS646-CATALOGUE|roster=78|linear=75|affine=3|profiles=6|unknownReplay=225|massReplay=4|PASS");
    }

    [TestMethod]
    public void AllLinearIdentitiesRejectCrossCatalogueProfileCaseAndKindSubstitution()
    {
        var catalogueRefusals = 0;
        var profileRefusals = 0;
        var caseRefusals = 0;
        var kindRefusals = 0;
        var massRefusals = 0;
        var versionRefusals = 0;
        foreach (var row in Rows.Where(x => x.Transform == UnitTransformKind.Linear))
        {
            var value = Value(row, new ExactRational(17, 7));
            foreach (var other in Selectors.Where(x => x.Catalogue != row.Catalogue))
            {
                RefuseQuantity(value with { CatalogueId = other.Catalogue, CatalogueVersion = other.Version }, row.Id);
                catalogueRefusals++;
            }
            foreach (var other in Profiles.Where(x => x != row.Profile))
            {
                RefuseQuantity(value with { Profile = other }, row.Id);
                profileRefusals++;
            }
            RefuseQuantity(value with { PresentationUnitId = row.Id.ToUpperInvariant() }, row.Id);
            caseRefusals++;
            RefuseQuantity(value with { Kind = "unadmitted" }, row.Id);
            kindRefusals++;
            RefuseQuantity(value with { CatalogueVersion = row.Version + "-other" }, row.Id);
            versionRefusals++;
            if (row.Dimension != DimensionVector.MassDimension)
            {
                RefuseQuantity(value with { Kind = "mass" }, row.Id);
                massRefusals++;
            }
        }
        Assert.AreEqual(150, catalogueRefusals);
        Assert.AreEqual(375, profileRefusals);
        Assert.AreEqual(75, caseRefusals);
        Assert.AreEqual(75, kindRefusals);
        Assert.AreEqual(75, versionRefusals);
        Assert.AreEqual(71, massRefusals);
        Console.WriteLine("MATH-RS646-IDENTITY|catalogue=150|profile=375|case=75|kind=75|version=75|mass=71|bothDirections=true|PASS");
    }

    [TestMethod]
    public void SimultaneousAndAsymmetricNumeralBoundariesRemainIndependent()
    {
        var n = BigInteger.Pow(10, 256) - BigInteger.One;
        var d = n - BigInteger.One;
        var cases = new (BigInteger Numerator, BigInteger Denominator)[]
        {
            (n, d), (-n, d), (BigInteger.One, n), (n, BigInteger.One),
            (BigInteger.Zero, BigInteger.One), (-17, 29)
        };
        foreach (var (numerator, denominator) in cases)
        {
            var expected = RationalJson(Number(numerator), Number(denominator));
            var value = new ExactRational(numerator, denominator);
            CollectionAssert.AreEqual(Bytes(expected), ExactRationalWireCodec.Encode(value));
            Assert.AreEqual(value, ExactRationalWireCodec.Decode(Bytes(expected)));
            CollectionAssert.AreEqual(Bytes(expected), ExactRationalWireCodec.Encode(ExactRationalWireCodec.Decode(Bytes(expected))));
            var quantity = Mass(value);
            var quantityExpected = Bytes(QuantityJson(quantity, expected));
            CollectionAssert.AreEqual(quantityExpected, ExactQuantityWireCodec.Encode(quantity));
            Assert.AreEqual(quantity, ExactQuantityWireCodec.Decode(quantityExpected));
            CollectionAssert.AreEqual(quantityExpected, ExactQuantityWireCodec.Encode(ExactQuantityWireCodec.Decode(quantityExpected)));
        }
        var over = n + BigInteger.One;
        foreach (var (numerator, denominator) in new (BigInteger, BigInteger)[]
            { (over, 1), (-over, 1), (1, over), (n, over), (over, d - BigInteger.One) })
        {
            var value = new ExactRational(numerator, denominator);
            Assert.ThrowsExactly<ArgumentException>(() => _ = ExactRationalWireCodec.Encode(value));
            Assert.ThrowsExactly<ArgumentException>(() => _ = ExactQuantityWireCodec.Encode(Mass(value)));
            var invalid = RationalJson(Number(numerator), Number(denominator));
            Assert.ThrowsExactly<FormatException>(() => _ = ExactRationalWireCodec.Decode(Bytes(invalid)));
            Assert.ThrowsExactly<FormatException>(() => _ = ExactQuantityWireCodec.Decode(Bytes(QuantityJson(Mass(value), invalid))));
        }
        Assert.AreEqual(over, new ExactRational(over, 1).Numerator);
        Console.WriteLine("MATH-RS646-NUMERALS|positive=6|oversized=5|bothCodecs=true|encodeDecode=true|coreUnchanged=true|PASS");
    }

    [TestMethod]
    public void NestedLexicalShapeAndByteBudgetsRefuseWithoutPartialValues()
    {
        var mass = Mass(new ExactRational(1, 4));
        string[] nested =
        [
            RationalJson("-0", "1"), RationalJson("01", "4"), RationalJson("+1", "4"),
            RationalJson("2", "8"), RationalJson("1", "0"), RationalJson("1", "-4"),
            "{\"version\":\"math-rational/1\",\"numerator\":\"1\",\"denominator\":\"4\",\"extra\":0}",
            "{\"version\":\"math-rational/1\",\"numerator\":\"1\",\"numerator\":\"1\",\"denominator\":\"4\"}",
            "{\"version\":\"math-rational/1\",\"numerator\":\"\\u0031\",\"denominator\":\"4\"}",
            "{\"denominator\":\"4\",\"numerator\":\"1\",\"version\":\"math-rational/1\"}",
            RationalJson("1", "4") + " "
        ];
        foreach (var invalid in nested)
        {
            Assert.ThrowsExactly<FormatException>(() => _ = ExactRationalWireCodec.Decode(Bytes(invalid)));
            // A trailing space outside the nested object becomes inter-property
            // whitespace in the enclosing quantity, which is also noncanonical.
            Assert.ThrowsExactly<FormatException>(() => _ = ExactQuantityWireCodec.Decode(Bytes(QuantityJson(mass, invalid))));
        }

        var rational = RationalJson("1", "4");
        var quantity = QuantityJson(mass);
        var malformedRational = new byte[] { 0xff }.Concat(Bytes(rational)).ToArray();
        var malformedQuantity = Bytes(quantity[..^1]).Concat(new byte[] { 0xc3, 0x28, (byte)'}' }).ToArray();
        Assert.ThrowsExactly<FormatException>(() => _ = ExactRationalWireCodec.Decode(malformedRational));
        Assert.ThrowsExactly<FormatException>(() => _ = ExactQuantityWireCodec.Decode(malformedQuantity));

        foreach (var length in new[] { 16384, 16385 })
        {
            var paddedRational = Bytes(rational.PadRight(length));
            var paddedQuantity = Bytes(quantity.PadRight(length));
            Assert.ThrowsExactly<FormatException>(() => _ = ExactRationalWireCodec.Decode(paddedRational));
            Assert.ThrowsExactly<FormatException>(() => _ = ExactQuantityWireCodec.Decode(paddedQuantity));
        }
        Assert.AreEqual(mass, ExactQuantityWireCodec.Decode(Bytes(quantity)));
        Assert.AreEqual(new ExactRational(1, 4), ExactRationalWireCodec.Decode(Bytes(rational)));
        Console.WriteLine("MATH-RS646-LEXICAL|nested=11|bothCodecs=true|malformed=2|paddedBoundary=4|subsequentValid=true|PASS");
    }

    private static string Signature(Type returns, string name, params Type[] parameters) =>
        returns + " " + name + "(" + string.Join(",", parameters.Select(x => x.ToString())) + ")";

    private static string Signature(MethodInfo method) =>
        Signature(method.ReturnType, method.Name, method.GetParameters().Select(x => x.ParameterType).ToArray());

    private static string[] PublicSignatures(Type type) => type
        .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
        .Select(Signature).ToArray();

    [TestMethod]
    public void NewPublicDeclarationRosterAndRecordInfrastructureAreExplicit()
    {
        var rational = typeof(ExactRationalWireCodec);
        var quantity = typeof(ExactQuantityWireCodec);
        var value = typeof(ExactQuantityWireValue);
        Assert.AreEqual("dw.quantities", rational.Assembly.GetName().Name);
        Assert.AreEqual("dw.quantities.standard", quantity.Assembly.GetName().Name);
        Assert.AreEqual(quantity.Assembly, value.Assembly);
        foreach (var codec in new[] { rational, quantity })
        {
            Assert.IsTrue(codec.IsPublic && codec.IsAbstract && codec.IsSealed);
            var valueType = codec == rational ? typeof(ExactRational) : value;
            CollectionAssert.AreEquivalent(new[]
            {
                Signature(typeof(byte[]), "Encode", valueType),
                Signature(valueType, "Decode", typeof(ReadOnlyMemory<byte>))
            }, PublicSignatures(codec));
            Assert.AreEqual(0, codec.GetConstructors().Length);
        }
        Assert.IsTrue(value.IsPublic && value.IsSealed);
        Assert.IsTrue(typeof(IEquatable<ExactQuantityWireValue>).IsAssignableFrom(value));
        var properties = new (string Name, Type Type)[]
        {
            ("BaseQuantity", typeof(Quantity)), ("CatalogueId", typeof(string)),
            ("CatalogueVersion", typeof(string)), ("Profile", typeof(string)),
            ("PresentationUnitId", typeof(string)), ("Kind", typeof(string))
        };
        var propertyTypes = properties.Select(x => x.Type).ToArray();
        var constructors = value.GetConstructors(BindingFlags.Public | BindingFlags.Instance);
        Assert.AreEqual(1, constructors.Length);
        CollectionAssert.AreEqual(propertyTypes, constructors[0].GetParameters().Select(x => x.ParameterType).ToArray());
        var actualProperties = value.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        CollectionAssert.AreEquivalent(properties.Select(x => x.Name).ToArray(), actualProperties.Select(x => x.Name).ToArray());

        var expectedMethods = new List<string>();
        foreach (var property in properties)
        {
            var actual = actualProperties.Single(x => x.Name == property.Name);
            Assert.AreEqual(property.Type, actual.PropertyType);
            var getter = actual.GetMethod ?? throw new InvalidOperationException("Missing getter: " + property.Name);
            var setter = actual.SetMethod ?? throw new InvalidOperationException("Missing setter: " + property.Name);
            Assert.IsTrue(getter.IsPublic);
            Assert.IsTrue(setter.IsPublic);
            Assert.IsTrue(setter.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(IsExternalInit)));
            expectedMethods.Add(Signature(property.Type, "get_" + property.Name));
            expectedMethods.Add(Signature(typeof(void), "set_" + property.Name, property.Type));
        }
        expectedMethods.AddRange(new[]
        {
            Signature(typeof(string), "ToString"),
            Signature(typeof(int), "GetHashCode"),
            Signature(typeof(bool), "Equals", typeof(object)),
            Signature(typeof(bool), "Equals", value),
            Signature(typeof(bool), "op_Equality", value, value),
            Signature(typeof(bool), "op_Inequality", value, value),
            Signature(value, "<Clone>$"),
            Signature(typeof(void), "Deconstruct", propertyTypes.Select(x => x.MakeByRefType()).ToArray())
        });
        var methods = PublicSignatures(value);
        CollectionAssert.AreEquivalent(expectedMethods.ToArray(), methods);
        Assert.AreEqual(20, methods.Length);
        Assert.AreEqual(0, value.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly).Length);

        foreach (var signature in PublicSignatures(rational).Concat(PublicSignatures(quantity)).Order(StringComparer.Ordinal))
            Console.WriteLine("MATH-RS646-API|disposition=transport|" + signature);
        foreach (var signature in methods.Order(StringComparer.Ordinal))
            Console.WriteLine("MATH-RS646-API|disposition=record-infrastructure|" + signature);
        Console.WriteLine("MATH-RS646-API|types=3|codecMethods=4|recordProperties=6|recordMethods=20|recordConstructors=1|discoveryDeferred=true|PASS");
    }

    [TestMethod]
    public void ExistingRepositoryAssemblyDependencyClosureIsPreserved()
    {
        var core = typeof(ExactRational).Assembly;
        var standard = typeof(StandardUnitCatalog).Assembly;
        var expression = typeof(IExpressionUnitResolver).Assembly;
        VerifyReferences(core, []);
        VerifyReferences(expression, ["dw.quantities"]);
        VerifyReferences(standard, ["dw.quantities", "dw.quantities.expression"]);
        Console.WriteLine("MATH-RS646-DEPENDENCIES|core=0|expression=1|standard=2|irDependency=false|discoveryDependency=false|PASS");
    }

    private static void VerifyReferences(Assembly assembly, string[] expected)
    {
        var actual = assembly.GetReferencedAssemblies()
            .Select(x => x.Name ?? throw new InvalidOperationException("Missing assembly reference name."))
            .Where(x => x != "System" && x != "mscorlib" && x != "netstandard" &&
                x != "Microsoft.CSharp" && !x.StartsWith("System.", StringComparison.Ordinal))
            .ToArray();
        CollectionAssert.AreEquivalent(expected, actual, assembly.GetName().Name);
        Console.WriteLine("MATH-RS646-REFERENCES|assembly=" + assembly.GetName().Name + "|nonBcl=" +
            string.Join(",", actual.Order(StringComparer.Ordinal)) + "|PASS");
    }
}
