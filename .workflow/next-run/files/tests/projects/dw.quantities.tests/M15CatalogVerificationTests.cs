using System.Collections.Immutable;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using dw.quantities;
using dw.quantities.standard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M15CatalogVerificationTests
{
    private const BindingFlags DeclaredPublic =
        BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    private static readonly ApproximationTolerance ApproximateTolerance = new(
        new ExactRational(1, 1000000000000L), new ExactRational(1, 5000000000000L));

    private static readonly ApproximationTolerance RelativeTolerance = new(
        ExactRational.Zero, new ExactRational(1, 5000000000000L));

    [TestMethod]
    public void CountVersionedIdentitiesWithoutMergingDistinctPolicies()
    {
        var si = ExactLinearUnitCatalog.SiV1;
        var prefix = ExactPrefixUnitCatalog.V1;
        var conventional = ExactImperialUnitCatalog.V1;
        var temperature = ExactTemperatureUnitCatalog.V1;
        var approximate = ApproximateUnitCatalog64.V1;
        Assert.AreEqual("math.si-exact-linear", si.CatalogId);
        Assert.AreEqual("2026-12-exact-v1", si.Version);
        Assert.AreEqual("math.exact-prefix", prefix.CatalogId);
        Assert.AreEqual("2026-12-prefix-v1", prefix.Version);
        Assert.AreEqual("math.exact-conventional-linear", conventional.CatalogId);
        Assert.AreEqual("2026-12-conventional-v1", conventional.Version);
        Assert.AreEqual("math.exact-temperature", temperature.CatalogId);
        Assert.AreEqual("2026-12-temperature-v1", temperature.Version);
        Assert.AreEqual("math.approximate-unit64", approximate.CatalogId);
        Assert.AreEqual("2026-12-approximate-v1", approximate.Version);
        Assert.AreEqual(11, si.Entries.Length);
        Assert.AreEqual(371, prefix.Entries.Length);
        Assert.AreEqual(29, conventional.Entries.Length);
        Assert.AreEqual(4, temperature.Units.Length);
        Assert.AreEqual(7, approximate.Entries.Length);

        var rows = new[] { si, prefix, conventional }
            .SelectMany(c => c.Entries.Select(e =>
                (CatalogId: c.CatalogId, Version: c.Version, UnitId: e.Definition.Id)))
            .Concat(temperature.Units.Select(u =>
                (CatalogId: temperature.CatalogId, Version: temperature.Version, UnitId: u.Id)))
            .Concat(approximate.Entries.Select(e =>
                (CatalogId: approximate.CatalogId, Version: approximate.Version, UnitId: e.Id)))
            .ToArray();
        Assert.AreEqual(422, rows.Length);
        Assert.AreEqual(422, rows.Distinct().Count());
        Assert.AreEqual(5, rows.Select(x => (x.CatalogId, x.Version)).Distinct().Count());
        var groups = rows.GroupBy(x => x.UnitId, StringComparer.Ordinal).ToArray();
        Assert.AreEqual(408, groups.Length);
        var repeated = groups.Where(g => g.Count() > 1).ToArray();
        string[] expectedRepeated = [
            "si.candela", "si.newton", "si.joule", "si.hertz", "si.becquerel", "si.radian",
            "si.kilonewton", "si.kilojoule", "si.kilohertz", "si.kilobecquerel",
            "si.milliradian", "si.metre", "si.kilogram"];
        Assert.AreEqual(13, repeated.Length);
        Assert.IsTrue(repeated.Select(g => g.Key).ToHashSet(StringComparer.Ordinal).SetEquals(expectedRepeated));
        Assert.AreEqual(14, repeated.Sum(g => g.Count() - 1));
        foreach (var group in repeated)
        {
            Assert.AreEqual(group.Key == "si.radian" ? 3 : 2, group.Count(), group.Key);
            var expectedCatalogs = group.Key switch
            {
                "si.radian" => new[] { "math.si-exact-linear", "math.exact-prefix", "math.approximate-unit64" },
                "si.metre" or "si.kilogram" => new[] { "math.exact-prefix", "math.exact-conventional-linear" },
                _ => new[] { "math.si-exact-linear", "math.exact-prefix" }
            };
            Assert.IsTrue(group.Select(x => x.CatalogId).ToHashSet(StringComparer.Ordinal).SetEquals(expectedCatalogs), group.Key);
            Console.WriteLine("MATH-RS663-OVERLAP|" + group.Key + "|" +
                string.Join(",", group.Select(x => x.CatalogId + "/" + x.Version).Order(StringComparer.Ordinal)));
        }
        var original = StandardUnitCatalog.All.Concat(InheritedStandardUnitCatalog.All)
            .Concat(ElectrochemicalUnitProfile.All).ToArray();
        Assert.AreEqual(78, original.Length);
        Assert.AreEqual(78, original.Select(u => u.Id).Distinct(StringComparer.Ordinal).Count());
        Console.WriteLine("MATH-RS663-IDENTITIES|snapshots=5|rows=422|distinctVersionedRows=422|distinctIdStrings=408|overlapGroups=13|extraRows=14|historicalIds=78|physicalQuantityCount=false|PASS");
    }

    [TestMethod]
    public void RepeatedExactDefinitionsAgreeWithoutErasingProvenance()
    {
        var si = ExactLinearUnitCatalog.SiV1;
        var prefix = ExactPrefixUnitCatalog.V1;
        var conventional = ExactImperialUnitCatalog.V1;
        int provenanceDifferences = 0;
        int aliasDifferences = 0;
        foreach (var entry in si.Entries)
            Compare(entry, Find(prefix, entry.Definition.Id));
        foreach (var id in new[] { "si.metre", "si.kilogram" })
            Compare(Find(conventional, id), Find(prefix, id));
        Assert.AreEqual(7, provenanceDifferences);
        Assert.AreEqual(1, aliasDifferences);

        var radian = Find(si, "si.radian");
        Assert.IsTrue(ApproximateUnitCatalog64.V1.TryGetById("si.radian", out var approximate));
        Assert.IsNotNull(approximate);
        Assert.AreEqual(radian.QuantityKind, approximate.QuantityKind);
        Assert.AreEqual(radian.Definition.Dimension, approximate.Dimension);
        Assert.AreEqual("binary64-linear", approximate.Transform);
        Assert.AreEqual(UnitTransformKind.Linear, radian.Definition.TransformKind);
        var converted = ApproximateUnitCatalog64.V1.Convert(1d, "si.radian", "si.radian");
        Assert.AreEqual("math.binary64-bounded-unit-v1", converted.PolicyId);
        Assert.IsFalse(converted.ErrorBoundGuaranteed);
        Console.WriteLine("MATH-RS663-CROSS-SNAPSHOT|exactOverlapPairs=13|provenanceDifferences=7|aliasDifferences=1|approximateRadianSeparate=true|PASS");

        void Compare(ExactLinearCatalogEntry expected, ExactLinearCatalogEntry observed)
        {
            var a = expected.Definition;
            var z = observed.Definition;
            Assert.AreEqual(a.Id, z.Id);
            Assert.AreEqual(a.Name, z.Name);
            Assert.AreEqual(a.Symbol, z.Symbol);
            Assert.AreEqual(a.Dimension, z.Dimension);
            Assert.AreEqual(a.ScaleToBase, z.ScaleToBase);
            Assert.AreEqual(a.OffsetToBase, z.OffsetToBase);
            Assert.AreEqual(a.TransformKind, z.TransformKind);
            Assert.AreEqual(a.System, z.System);
            Assert.AreEqual(expected.QuantityKind, observed.QuantityKind);
            if (expected.Provenance != observed.Provenance)
            {
                provenanceDifferences++;
                Console.WriteLine("MATH-RS663-PROVENANCE|" + a.Id + "|" + expected.Provenance + "|" + observed.Provenance);
            }
            if (!a.Aliases.SequenceEqual(z.Aliases, StringComparer.Ordinal))
            {
                aliasDifferences++;
                Console.WriteLine("MATH-RS663-ALIASES|" + a.Id + "|" + string.Join(",", a.Aliases) + "|" + string.Join(",", z.Aliases));
            }
        }
    }

    [TestMethod]
    public void CompiledStandardTypeAndDependencyBoundaryMatchesScopedDisposition()
    {
        var assembly = typeof(ExactLinearUnitCatalog).Assembly;
        Assert.AreEqual("dw.quantities.standard", assembly.GetName().Name);
        var historical = new[]
        {
            "ElectrochemicalUnitProfile", "ExactQuantityWireValue", "ExactQuantityWireCodec",
            "ExplicitProfileExpressionUnitResolver", "InheritedStandardUnitCatalog",
            "PureUnitConverter", "StandardExpressionUnitResolver", "StandardUnitCatalog"
        };
        var additive = new[]
        {
            "ExactLinearCatalogEntry", "ExactLinearUnitCatalog", "ExactPrefixUnitCatalog",
            "ExactImperialUnitCatalog", "ExactTemperatureUnitCatalog", "ApproximateCatalogEntry64",
            "ApproximateUnitConversion64", "ApproximateUnitCatalog64"
        };
        // Preserve the complete RS663 catalogue roster and the scoped RS669 type.
        // Admit only the separately scoped RS670 nominal converter in addition.
        var expectedNames = historical.Concat(additive)
            .Append("ApproximatePlaneAngle64").Append("ExactNominalUnitConverter")
            .Select(name => "dw.quantities.standard." + name);
        var exported = assembly.GetExportedTypes();
        Assert.AreEqual(18, exported.Length);
        Assert.IsTrue(exported.Select(t => t.FullName!).ToHashSet(StringComparer.Ordinal).SetEquals(expectedNames));
        Assert.IsTrue(typeof(ApproximatePlaneAngle64).IsPublic && typeof(ApproximatePlaneAngle64).IsValueType);
        Assert.IsTrue(typeof(ExactNominalUnitConverter).IsPublic &&
            typeof(ExactNominalUnitConverter).IsAbstract && typeof(ExactNominalUnitConverter).IsSealed);
        foreach (var name in additive)
        {
            var type = assembly.GetType("dw.quantities.standard." + name, throwOnError: true)!;
            Assert.IsTrue(type.IsPublic && type.IsSealed, name);
            Assert.IsFalse(type.IsGenericType, name);
            Console.WriteLine("MATH-RS663-DOCUMENTED|" + type.FullName);
        }
        var nonFramework = assembly.GetReferencedAssemblies().Select(a => a.Name!)
            .Where(name => name != "mscorlib" && name != "netstandard" &&
                name != "System" && !name.StartsWith("System.", StringComparison.Ordinal))
            .ToHashSet(StringComparer.Ordinal);
        Assert.IsTrue(nonFramework.SetEquals(new[] { "dw.quantities", "dw.quantities.expression" }),
            string.Join(",", nonFramework.Order(StringComparer.Ordinal)));
        Console.WriteLine("MATH-RS670-STANDARD-TYPES|historical=8|catalogueDocumented=8|nominalApproximate=1|nominalConverter=1|exported=18|nonFrameworkReferences=2|completeApiAccounting=false|PASS");
    }

    [TestMethod]
    public void CompiledScopedDeclaredMemberSignaturesHaveNoUnexpectedAdditions()
    {
        var linear = typeof(ExactLinearUnitCatalog);
        Shape(linear, 4, 6, 1);
        Constructor(linear, typeof(string), typeof(string), typeof(IEnumerable<ExactLinearCatalogEntry>));
        Property(linear, "CatalogId", typeof(string));
        Property(linear, "Version", typeof(string));
        Property(linear, "Entries", typeof(ImmutableArray<ExactLinearCatalogEntry>));
        Property(linear, "SiV1", linear, isStatic: true);
        Method(linear, "TryGetById", typeof(bool), false, typeof(string), typeof(ExactLinearCatalogEntry).MakeByRefType());
        Method(linear, "Convert", typeof(ExactRational), false, typeof(ExactRational), typeof(string), typeof(string));

        var prefix = typeof(ExactPrefixUnitCatalog);
        Shape(prefix, 1, 2, 0);
        Property(prefix, "V1", linear, isStatic: true);
        Method(prefix, "TryGetPrefixed", typeof(bool), true, typeof(string), typeof(string), typeof(ExactLinearCatalogEntry).MakeByRefType());

        var imperial = typeof(ExactImperialUnitCatalog);
        Shape(imperial, 1, 1, 0);
        Property(imperial, "V1", linear, isStatic: true);

        var temperature = typeof(ExactTemperatureUnitCatalog);
        Shape(temperature, 5, 7, 0);
        Property(temperature, "CatalogId", typeof(string));
        Property(temperature, "Version", typeof(string));
        Property(temperature, "Provenance", typeof(string));
        Property(temperature, "Units", typeof(ImmutableArray<UnitDefinition>));
        Property(temperature, "V1", temperature, isStatic: true);
        Method(temperature, "TryGetById", typeof(bool), false, typeof(string), typeof(UnitDefinition).MakeByRefType());
        Method(temperature, "Convert", typeof(TemperatureMeasurement), false, typeof(TemperatureMeasurement), typeof(string), typeof(string));

        var approximate = typeof(ApproximateUnitCatalog64);
        Shape(approximate, 5, 7, 0);
        Property(approximate, "CatalogId", typeof(string));
        Property(approximate, "Version", typeof(string));
        Property(approximate, "PolicyId", typeof(string));
        Property(approximate, "Entries", typeof(ImmutableArray<ApproximateCatalogEntry64>));
        Property(approximate, "V1", approximate, isStatic: true);
        Method(approximate, "TryGetById", typeof(bool), false, typeof(string), typeof(ApproximateCatalogEntry64).MakeByRefType());
        Method(approximate, "Convert", typeof(ApproximateUnitConversion64), false, typeof(double), typeof(string), typeof(string));

        Record(typeof(ExactLinearCatalogEntry),
            [("Definition", typeof(UnitDefinition)), ("QuantityKind", typeof(string)), ("Provenance", typeof(string))]);
        Record(typeof(ApproximateCatalogEntry64),
            [("Id", typeof(string)), ("Symbol", typeof(string)), ("QuantityKind", typeof(string)),
             ("Dimension", typeof(DimensionVector)), ("Transform", typeof(string)),
             ("ReferenceConvention", typeof(string)), ("Provenance", typeof(string))]);
        Record(typeof(ApproximateUnitConversion64),
            [("Value", typeof(double)), ("CatalogId", typeof(string)), ("CatalogVersion", typeof(string)),
             ("SourceId", typeof(string)), ("TargetId", typeof(string)), ("QuantityKind", typeof(string)), ("PolicyId", typeof(string))],
            extraReadOnlyBoolean: "ErrorBoundGuaranteed");
        Console.WriteLine("MATH-RS663-MEMBERS|catalogueClasses=5|records=3|declaredPublicShape=true|synthesizedRecordMembersChecked=true|completeApiAccounting=false|PASS");
    }

    [TestMethod]
    public void IndependentExactPrefixAndConventionalGoldenPairs()
    {
        var prefix = ExactPrefixUnitCatalog.V1;
        ExactPair(prefix, "si.quectogram", "si.kilogram", ExactRational.One,
            new ExactRational(1, BigInteger.Pow(10, 33)));
        ExactPair(prefix, "si.quettagram", "si.kilogram", ExactRational.One,
            new ExactRational(BigInteger.Pow(10, 27), 1));
        ExactPair(prefix, "iec.quebibyte", "iec.yobibyte", ExactRational.One, new ExactRational(1048576, 1));
        ExactPair(prefix, "si.megagram", "si.kilogram", new ExactRational(3, 2), new ExactRational(1500, 1));
        ExactPair(prefix, "si.millimetre", "si.micrometre", new ExactRational(1, 8), new ExactRational(125, 1));
        var conventional = ExactImperialUnitCatalog.V1;
        ExactPair(conventional, "imperial.long-ton", "imperial.stone", ExactRational.One, new ExactRational(160, 1));
        ExactPair(conventional, "us.short-ton", "imperial.stone", ExactRational.One, new ExactRational(1000, 7));
        ExactPair(conventional, "us.quart", "us.fluid-ounce", ExactRational.One, new ExactRational(32, 1));
        ExactPair(conventional, "imperial.quart", "imperial.fluid-ounce", ExactRational.One, new ExactRational(40, 1));
        Assert.ThrowsExactly<ArgumentException>(() =>
            prefix.Convert(ExactRational.One, "si.megahertz", "si.megabecquerel"));
        Assert.ThrowsExactly<KeyNotFoundException>(() =>
            conventional.Convert(ExactRational.One, "us.dry-quart", "metric.litre"));
        Console.WriteLine("MATH-RS663-EXACT|prefixPairs=5|conventionalPairs=4|inverse=9|refusals=2|PASS");
    }

    [TestMethod]
    public void IndependentTaggedTemperatureGoldenPairsAndZeroBoundary()
    {
        var catalog = ExactTemperatureUnitCatalog.V1;
        TemperaturePair(catalog, TemperatureKind.Absolute, "si.celsius", "us.fahrenheit",
            new ExactRational(-40, 1), new ExactRational(-40, 1));
        TemperaturePair(catalog, TemperatureKind.Absolute, "si.celsius", "us.rankine",
            new ExactRational(100, 1), new ExactRational(67167, 100));
        TemperaturePair(catalog, TemperatureKind.Absolute, "si.celsius", "si.kelvin",
            new ExactRational(-27314, 100), new ExactRational(1, 100));
        TemperaturePair(catalog, TemperatureKind.Absolute, "si.kelvin", "us.rankine",
            ExactRational.Zero, ExactRational.Zero);
        TemperaturePair(catalog, TemperatureKind.Interval, "si.kelvin", "us.fahrenheit",
            new ExactRational(-1, 1), new ExactRational(-9, 5));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            catalog.Convert(TemperatureMeasurement.Absolute(new ExactRational(-27316, 100)), "si.celsius", "si.celsius"));
        Console.WriteLine("MATH-RS663-AFFINE|pointPairs=4|intervalPairs=1|inverse=5|belowZeroIdentityRefusal=1|PASS");
    }

    [TestMethod]
    public void IndependentApproximateGoldensAndAdjacentInputBoundaryRefusals()
    {
        var catalog = ApproximateUnitCatalog64.V1;
        var angle = catalog.Convert(45d, "angle.degree", "si.radian");
        Near("0.785398163397448309615660845820", angle.Value, ApproximateTolerance);
        Near("45", catalog.Convert(angle.Value, "si.radian", "angle.degree").Value, ApproximateTolerance);
        var turn = catalog.Convert(-0.125d, "angle.turn", "angle.degree");
        Near("-45", turn.Value, ApproximateTolerance);
        Near("-0.125", catalog.Convert(turn.Value, "angle.degree", "angle.turn").Value, ApproximateTolerance);
        var power = catalog.Convert(0.5d, "ratio.power", "log.power-decibel");
        Near("-3.010299956639811952137388947245", power.Value, ApproximateTolerance);
        Near("0.5", catalog.Convert(power.Value, "log.power-decibel", "ratio.power").Value, RelativeTolerance);
        var amplitude = catalog.Convert(0.5d, "ratio.amplitude", "log.amplitude-decibel");
        Near("-6.020599913279623904274777894490", amplitude.Value, ApproximateTolerance);
        Near("0.5", catalog.Convert(amplitude.Value, "log.amplitude-decibel", "ratio.amplitude").Value, RelativeTolerance);
        var positive = catalog.Convert(3d, "log.power-decibel", "ratio.power");
        Near("1.995262314968879601352455396739", positive.Value, RelativeTolerance);
        Near("3", catalog.Convert(positive.Value, "ratio.power", "log.power-decibel").Value, ApproximateTolerance);
        var negative = catalog.Convert(-6d, "log.amplitude-decibel", "ratio.amplitude");
        Near("0.501187233627272285001554186885", negative.Value, RelativeTolerance);
        Near("-6", catalog.Convert(negative.Value, "ratio.amplitude", "log.amplitude-decibel").Value, ApproximateTolerance);
        foreach (var result in new[] { angle, turn, power, amplitude, positive, negative })
            Assert.IsFalse(result.ErrorBoundGuaranteed);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            catalog.Convert(Math.BitIncrement(1e6), "angle.degree", "angle.degree"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            catalog.Convert(Math.BitDecrement(1e-100), "si.radian", "si.radian"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            catalog.Convert(Math.BitDecrement(1e-12), "ratio.power", "ratio.power"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            catalog.Convert(Math.BitIncrement(1e12), "ratio.amplitude", "ratio.amplitude"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            catalog.Convert(Math.BitIncrement(120d), "log.power-decibel", "ratio.power"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            catalog.Convert(Math.BitDecrement(-240d), "log.amplitude-decibel", "ratio.amplitude"));
        var nearMaximum = Math.BitDecrement(1e6);
        Assert.AreEqual(nearMaximum, catalog.Convert(nearMaximum, "angle.degree", "angle.degree").Value);
        var nearMinimumRatio = Math.BitIncrement(1e-12);
        Assert.AreEqual(nearMinimumRatio, catalog.Convert(nearMinimumRatio, "ratio.power", "ratio.power").Value);
        Console.WriteLine("MATH-RS663-APPROXIMATE|goldenPairs=6|inverse=6|adjacentRefusals=6|adjacentPositives=2|certifiedErrorBound=false|PASS");
    }

    private static ExactLinearCatalogEntry Find(ExactLinearUnitCatalog catalog, string id)
    {
        Assert.IsTrue(catalog.TryGetById(id, out var entry), id);
        Assert.IsNotNull(entry);
        return entry;
    }

    private static void ExactPair(ExactLinearUnitCatalog catalog, string source, string target,
        ExactRational input, ExactRational expected)
    {
        var measured = catalog.Convert(input, source, target);
        Assert.AreEqual(expected, measured, source);
        Assert.AreEqual(input, catalog.Convert(measured, target, source), target);
    }

    private static void TemperaturePair(ExactTemperatureUnitCatalog catalog, TemperatureKind kind,
        string source, string target, ExactRational input, ExactRational expected)
    {
        var initial = new TemperatureMeasurement(input, kind);
        var measured = catalog.Convert(initial, source, target);
        Assert.AreEqual(new TemperatureMeasurement(expected, kind), measured, source);
        Assert.AreEqual(initial, catalog.Convert(measured, target, source), target);
    }

    private static void Near(string expected, double observed, ApproximationTolerance tolerance)
    {
        Assert.IsTrue(double.IsFinite(observed));
        var oracle = ExactRational.ParseInvariantDecimal(expected);
        var represented = ExactBinaryNumber.FromDouble(observed);
        Assert.IsTrue(ApproximateEquivalence.AreEquivalent(oracle, represented, tolerance),
            "Expected " + expected + ", observed " + represented.ToFractionString());
    }

    private static void Shape(Type type, int properties, int methods, int constructors)
    {
        Assert.AreEqual(properties, type.GetProperties(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(methods, type.GetMethods(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(constructors, type.GetConstructors(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetFields(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetEvents(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetNestedTypes(BindingFlags.Public).Length, type.Name);
    }

    private static void Constructor(Type type, params Type[] parameterTypes)
    {
        Assert.IsNotNull(type.GetConstructor(DeclaredPublic, binder: null, types: parameterTypes, modifiers: null), type.Name);
    }

    private static void Property(Type type, string name, Type expectedType, bool isStatic = false, bool init = false)
    {
        var property = type.GetProperty(name, DeclaredPublic);
        Assert.IsNotNull(property, type.Name + "." + name);
        Assert.AreEqual(expectedType, property.PropertyType, name);
        var getter = property.GetMethod;
        Assert.IsNotNull(getter, name);
        Assert.IsTrue(getter.IsPublic, name);
        Assert.AreEqual(isStatic, getter.IsStatic, name);
        Assert.AreEqual(0, property.GetIndexParameters().Length, name);
        if (!init)
        {
            Assert.IsNull(property.SetMethod, name);
            return;
        }
        var setter = property.SetMethod;
        Assert.IsNotNull(setter, name);
        Assert.IsTrue(setter.IsPublic && !setter.IsStatic, name);
        Assert.IsTrue(setter.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(IsExternalInit)), name);
    }

    private static void Method(Type type, string name, Type result, bool isStatic, params Type[] parameterTypes)
    {
        var method = type.GetMethod(name, DeclaredPublic, binder: null, types: parameterTypes, modifiers: null);
        Assert.IsNotNull(method, type.Name + "." + name);
        Assert.AreEqual(result, method.ReturnType, name);
        Assert.AreEqual(isStatic, method.IsStatic, name);
        Assert.IsFalse(method.IsGenericMethod, name);
    }

    private static void Record(Type type, (string Name, Type Type)[] positional, string? extraReadOnlyBoolean = null)
    {
        int extras = extraReadOnlyBoolean is null ? 0 : 1;
        // Eight compiler-synthesized public methods in addition to accessors:
        // two Equals, GetHashCode, ToString, Deconstruct, two operators and clone.
        Shape(type, positional.Length + extras, 2 * positional.Length + 8 + extras, 1);
        Constructor(type, positional.Select(p => p.Type).ToArray());
        foreach (var p in positional)
            Property(type, p.Name, p.Type, init: true);
        if (extraReadOnlyBoolean is not null)
            Property(type, extraReadOnlyBoolean, typeof(bool));
        Method(type, "Equals", typeof(bool), false, typeof(object));
        Method(type, "Equals", typeof(bool), false, type);
        Method(type, "GetHashCode", typeof(int), false);
        Method(type, "ToString", typeof(string), false);
        Method(type, "Deconstruct", typeof(void), false, positional.Select(p => p.Type.MakeByRefType()).ToArray());
        Method(type, "op_Equality", typeof(bool), true, type, type);
        Method(type, "op_Inequality", typeof(bool), true, type, type);
        Method(type, "<Clone>$", type, false);
    }
}
