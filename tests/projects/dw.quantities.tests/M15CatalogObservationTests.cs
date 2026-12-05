using System.Text.Json;
using dw.quantities;
using dw.quantities.standard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M15CatalogObservationTests
{
    // Test-only observations of existing product definitions. A matching
    // conversion tuple is not a declaration of quantity-kind equivalence.
    private sealed record CatalogRow(string Catalogue, UnitDefinition Unit);

    [TestMethod]
    public void ObserveCatalogRostersAndCrossCatalogueConversionTuples()
    {
        var strict = StandardUnitCatalog.All;
        var inherited = InheritedStandardUnitCatalog.All;
        var electrochemical = ElectrochemicalUnitProfile.All;
        Assert.AreEqual(14, strict.Length);
        Assert.AreEqual(58, inherited.Length);
        Assert.AreEqual(6, electrochemical.Length);
        var rows = strict.Select(x => new CatalogRow("strict", x))
            .Concat(inherited.Select(x => new CatalogRow("inherited", x)))
            .Concat(electrochemical.Select(x => new CatalogRow("electrochemical", x)))
            .OrderBy(x => x.Catalogue, StringComparer.Ordinal)
            .ThenBy(x => x.Unit.Id, StringComparer.Ordinal).ToArray();
        Assert.AreEqual(78, rows.Length);
        Assert.AreEqual(78, rows.Select(x => x.Unit.Id).Distinct(StringComparer.Ordinal).Count());
        Assert.AreEqual(78, rows.Select(x => x.Unit.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.AreEqual(3, rows.Count(x => x.Unit.TransformKind == UnitTransformKind.AbsoluteTemperature));
        Assert.AreEqual(75, rows.Count(x => x.Unit.TransformKind == UnitTransformKind.Linear));
        Assert.IsTrue(rows.All(x => x.Unit.ScaleToBase > ExactRational.Zero));
        Assert.IsTrue(rows.Where(x => x.Unit.TransformKind == UnitTransformKind.Linear)
            .All(x => x.Unit.OffsetToBase == ExactRational.Zero));
        Assert.IsFalse(rows.Any(x => x.Unit.Dimension == DimensionVector.Scalar));
        var equivalentPairs = (from left in strict
                               from right in inherited
                               where SameConversionTuple(left, right)
                               select (left.Id, right.Id)).ToArray();
        var expectedPairs = new (string, string)[]
        {
            ("metre", "si.metre"), ("centimetre", "si.centimetre"),
            ("kilometre", "si.kilometre"), ("inch", "imperial.inch"),
            ("second", "si.second"), ("minute", "si.minute"),
            ("byte", "information.byte"), ("kibibyte", "iec.kibibyte"),
            ("us-liquid-cup", "us.cup"), ("au-metric-cup", "metric.cup"),
            ("au-metric-cup", "au.cup"), ("us-liquid-pint", "us.pint"),
            ("uk-imperial-pint", "imperial.pint")
        };
        Assert.AreEqual(expectedPairs.Length, equivalentPairs.Length);
        Assert.IsTrue(equivalentPairs.ToHashSet().SetEquals(expectedPairs),
            "Exact conversion-tuple matches, without merging IDs or profiles.");
        Assert.IsFalse(electrochemical.Any(unit => strict.Concat(inherited)
            .Any(other => SameConversionTuple(unit, other))));
        var value = new ExactRational(17, 7);
        foreach (var row in rows)
        {
            var unit = row.Unit;
            Assert.AreEqual(value, unit.FromBase(unit.ToBase(value)), unit.Id);
            var d = unit.Dimension;
            Console.WriteLine("MATH-RS635-UNIT|" + JsonSerializer.Serialize(new
            {
                catalogue = row.Catalogue, id = unit.Id, symbol = unit.Symbol, name = unit.Name,
                system = unit.System.ToString(),
                dimensions = new[] { d.Length, d.Mass, d.Time, d.ElectricCurrent, d.Temperature,
                    d.AmountOfSubstance, d.LuminousIntensity, d.Information },
                scale = unit.ScaleToBase.ToFractionString(), offset = unit.OffsetToBase.ToFractionString(),
                transform = unit.TransformKind.ToString(),
                aliases = unit.Aliases.Order(StringComparer.Ordinal).ToArray()
            }));
        }
        foreach (var (left, right) in equivalentPairs.OrderBy(x => x.Item1, StringComparer.Ordinal)
                     .ThenBy(x => x.Item2, StringComparer.Ordinal))
            Console.WriteLine("MATH-RS635-TUPLE|strict=" + left + "|inherited=" + right);
        Console.WriteLine("MATH-RS635-CATALOGUES|strict=14|inherited=58|electrochemical=6|observations=78|distinctOrdinalIds=78|linear=75|affine=3|crossCatalogueTuplePairs=13|semanticEquivalenceQualified=false|PASS");
    }

    [TestMethod]
    public void ObserveProfileDifferencesWithoutImplicitMerge()
    {
        var strictCup = StandardExpressionUnitResolver.FindCandidates("cup");
        var inheritedCup = StandardExpressionUnitResolver.FindInheritedCandidates("cup");
        var strictPint = StandardExpressionUnitResolver.FindCandidates("pint");
        var inheritedPint = StandardExpressionUnitResolver.FindInheritedCandidates("pint");
        foreach (var candidates in new[] { strictCup, inheritedCup, strictPint, inheritedPint })
            Assert.AreEqual(3, candidates.Length);
        Assert.ThrowsExactly<InvalidOperationException>(() => StandardExpressionUnitResolver.Resolve("cup"));
        Assert.ThrowsExactly<InvalidOperationException>(() => StandardExpressionUnitResolver.ResolveInherited("cup"));
        Assert.ThrowsExactly<InvalidOperationException>(() => StandardExpressionUnitResolver.Resolve("pint"));
        Assert.ThrowsExactly<InvalidOperationException>(() => StandardExpressionUnitResolver.ResolveInherited("pint"));
        var strictAuPint = StandardExpressionUnitResolver.Resolve("pint", UnitSystem.AustralianCulinary);
        Assert.AreEqual("au-beer-pint-570ml", strictAuPint.Id);
        Assert.AreEqual(new ExactRational(57, 100000), strictAuPint.ScaleToBase);
        Assert.ThrowsExactly<KeyNotFoundException>(() =>
            StandardExpressionUnitResolver.ResolveInherited("pint", UnitSystem.AustralianCulinary));
        var inheritedMetricPint = StandardExpressionUnitResolver.ResolveInherited("pint", UnitSystem.MetricInternational);
        Assert.AreEqual("metric.pint", inheritedMetricPint.Id);
        Assert.AreEqual(new ExactRational(1, 2000), inheritedMetricPint.ScaleToBase);
        Assert.ThrowsExactly<KeyNotFoundException>(() =>
            StandardExpressionUnitResolver.Resolve("pint", UnitSystem.MetricInternational));
        var strictByte = StandardExpressionUnitResolver.Resolve("B");
        var inheritedByte = StandardExpressionUnitResolver.ResolveInherited("information.byte");
        Assert.IsTrue(SameConversionTuple(strictByte, inheritedByte));
        Assert.AreNotEqual(strictByte.System, inheritedByte.System);
        Console.WriteLine("MATH-RS635-PROFILES|bareCupAndPintRefused=true|distinctPintPolicies=true|byteSystemDifference=true|PASS");
    }

    [TestMethod]
    [DataRow("energy-torque", 2, 1, -2)]
    [DataRow("frequency-activity", 0, 0, -1)]
    [DataRow("angle-scalar", 0, 0, 0)]
    public void ObserveLegacyDimensionOnlyAddition(string proposedKindPair, int length, int mass, int time)
    {
        var dimension = new DimensionVector(length, mass, time, 0, 0, 0, 0, 0);
        // The labels are test context only. Quantity deliberately carries no
        // kind identity, so these two values have the same legacy dimension.
        var left = new Quantity(new ExactRational(2, 1), dimension);
        var right = new Quantity(new ExactRational(3, 1), dimension);
        Assert.IsTrue(left.TryAdd(right, out var sum));
        Assert.AreEqual(new Quantity(new ExactRational(5, 1), dimension), sum);
        Console.WriteLine("MATH-RS635-KIND|case=" + proposedKindPair +
            "|legacyAddition=true|value=" + sum.Value.ToFractionString() + "|kindAwareAdmission=false|PASS");
    }

    private static bool SameConversionTuple(UnitDefinition left, UnitDefinition right) =>
        left.Dimension == right.Dimension && left.ScaleToBase == right.ScaleToBase &&
        left.OffsetToBase == right.OffsetToBase && left.TransformKind == right.TransformKind;
}
