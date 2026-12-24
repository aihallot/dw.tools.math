using System.Numerics;
using System.Reflection;
using dw.quantities;
using dw.quantities.standard;
using Dw.Tools.Math.Ir;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M15WireRedTests
{
    // The historical absence result is retained in RS642's durable report.
    // GREEN replaces only that assertion; the other five controls remain.
    [TestMethod]
    public void ProposedWireTypesAndSignaturesArePublicInTheirOwningAssemblies()
    {
        var core = typeof(ExactRational).Assembly;
        var standard = typeof(InheritedStandardUnitCatalog).Assembly;
        Assert.AreEqual("dw.quantities", core.GetName().Name);
        Assert.AreEqual("dw.quantities.standard", standard.GetName().Name);
        CheckCodec(core, "dw.quantities.ExactRationalWireCodec", typeof(ExactRational));
        CheckCodec(standard, "dw.quantities.standard.ExactQuantityWireCodec", typeof(ExactQuantityWireValue));
        var value = standard.GetType("dw.quantities.standard.ExactQuantityWireValue", throwOnError: true)!;
        Assert.IsTrue(value.IsPublic && value.IsSealed);
        Assert.AreEqual(typeof(ExactQuantityWireValue), value);
        Assert.AreEqual(typeof(Quantity), value.GetProperty("BaseQuantity")?.PropertyType);
        foreach (var name in new[] { "CatalogueId", "CatalogueVersion", "Profile", "PresentationUnitId", "Kind" })
            Assert.AreEqual(typeof(string), value.GetProperty(name)?.PropertyType, name);
        foreach (var assembly in new[] { core, standard })
            Assert.IsFalse(assembly.GetReferencedAssemblies().Any(x =>
                x.Name is "dw.tools.math.ir" or "dw.tools.math.discovery"));
        Console.WriteLine("MATH-RS644-WIRE-API|publicTypes=3|signatures=4|irDependency=false|PASS");
    }

    private static void CheckCodec(Assembly assembly, string name, Type valueType)
    {
        var codec = assembly.GetType(name, throwOnError: true)!;
        Assert.IsTrue(codec.IsPublic && codec.IsAbstract && codec.IsSealed, name);
        var encode = codec.GetMethod("Encode", BindingFlags.Public | BindingFlags.Static,
            binder: null, types: new[] { valueType }, modifiers: null);
        var decode = codec.GetMethod("Decode", BindingFlags.Public | BindingFlags.Static,
            binder: null, types: new[] { typeof(ReadOnlyMemory<byte>) }, modifiers: null);
        Assert.AreEqual(typeof(byte[]), encode?.ReturnType, name);
        Assert.AreEqual(valueType, decode?.ReturnType, name);
    }

    [TestMethod]
    public void ObserveNormalizedRationalAndExactNumericControls()
    {
        var half = new ExactRational(-1, -2);
        Assert.AreEqual(new ExactRational(1, 2), half);
        Assert.AreEqual(BigInteger.One, half.Numerator);
        Assert.AreEqual(new BigInteger(2), half.Denominator);
        Assert.AreEqual(ExactRational.Zero, default(ExactRational));
        Assert.AreEqual(BigInteger.One, default(ExactRational).Denominator);
        Assert.ThrowsExactly<DivideByZeroException>(() => _ = new ExactRational(1, 0));
        var decimalTenth = ExactRational.ParseInvariantDecimal("0.1");
        var binaryTenth = ExactBinaryNumber.FromDouble(0.1);
        Assert.AreEqual(new ExactRational(1, 10), decimalTenth);
        Assert.AreEqual(new ExactRational(3602879701896397L, 36028797018963968L), binaryTenth);
        Assert.AreNotEqual(decimalTenth, binaryTenth);
        // Existing arithmetic must not inherit the proposed wire numeral budget.
        var large = BigInteger.Pow(10, 256);
        Assert.AreEqual(large, new ExactRational(large, 1).Numerator);
        Assert.AreEqual(large, new ExactRational(1, large).Denominator);
        Console.WriteLine("MATH-RS642-EXACT|normalized=1/2|zero=0/1|decimal=1/10|binary64=3602879701896397/36028797018963968|core257Digits=true|PASS");
    }

    [TestMethod]
    public void ObserveExactMassAndLegacyDimensionalBoundary()
    {
        var gram = InheritedStandardUnitCatalog.All.Single(x => x.Id == "si.gram");
        var kilogram = InheritedStandardUnitCatalog.All.Single(x => x.Id == "si.kilogram");
        Assert.AreEqual("0.2.0", ReadPublicStringConstant(typeof(InheritedStandardUnitCatalog), nameof(InheritedStandardUnitCatalog.Version)));
        Assert.AreEqual(UnitSystem.Si, gram.System);
        Assert.AreEqual(DimensionVector.MassDimension, gram.Dimension);
        Assert.AreEqual(UnitTransformKind.Linear, gram.TransformKind);
        Assert.AreEqual(ExactRational.Zero, gram.OffsetToBase);
        Assert.AreEqual(new ExactRational(1, 1000), gram.ScaleToBase);
        var mass = new Quantity(gram.ToBase(new ExactRational(250, 1)), gram.Dimension);
        Assert.AreEqual(new Quantity(new ExactRational(1, 4), DimensionVector.MassDimension), mass);
        Assert.AreEqual(mass.Value, PureUnitConverter.Convert(new ExactRational(250, 1), gram, kilogram));
        Assert.AreEqual(new ExactRational(250, 1), gram.FromBase(mass.Value));
        Assert.IsFalse(mass.TryAdd(new Quantity(ExactRational.One, DimensionVector.TimeDimension), out _));
        Assert.IsTrue(mass.TryAdd(mass, out var sum));
        Assert.AreEqual(new Quantity(new ExactRational(1, 2), DimensionVector.MassDimension), sum);
        Console.WriteLine("MATH-RS642-MASS|unit=si.gram|base=1/4|profile=Si|legacyDimensionOnly=true|wireKindQualified=false|PASS");
    }

    [TestMethod]
    public void ObserveCatalogueIdentityAndCupAmbiguity()
    {
        Assert.AreEqual("2026-10-exact-v1", ReadPublicStringConstant(typeof(StandardUnitCatalog), nameof(StandardUnitCatalog.CatalogVersion)));
        Assert.AreEqual("math.si-electrochemical", ReadPublicStringConstant(typeof(ElectrochemicalUnitProfile), nameof(ElectrochemicalUnitProfile.ProfileId)));
        Assert.AreEqual("2026-11-electrochemical-exact-v1", ReadPublicStringConstant(typeof(ElectrochemicalUnitProfile), nameof(ElectrochemicalUnitProfile.ProfileVersion)));
        Assert.AreEqual(3, StandardExpressionUnitResolver.FindCandidates("cup").Length);
        Assert.AreEqual(3, StandardExpressionUnitResolver.FindInheritedCandidates("cup").Length);
        Assert.ThrowsExactly<InvalidOperationException>(() => StandardExpressionUnitResolver.Resolve("cup"));
        Assert.ThrowsExactly<InvalidOperationException>(() => StandardExpressionUnitResolver.ResolveInherited("cup"));
        var cup = StandardExpressionUnitResolver.Resolve("cup", UnitSystem.AustralianCulinary);
        var inherited = StandardExpressionUnitResolver.ResolveInherited("cup", UnitSystem.AustralianCulinary);
        Assert.AreEqual("au-metric-cup", cup.Id);
        Assert.AreEqual("au.cup", inherited.Id);
        Assert.AreEqual(new ExactRational(1, 4000), cup.ScaleToBase);
        Assert.AreEqual(cup.ScaleToBase, inherited.ScaleToBase);
        Assert.AreNotEqual(cup.Id, inherited.Id);
        Console.WriteLine("MATH-RS642-CATALOGUE|bareCupRefused=true|strict=au-metric-cup|inherited=au.cup|identityMerge=false|PASS");
    }

    [TestMethod]
    public void ObserveTaggedAffineTemperatureWithoutAdmittingTemperatureWire()
    {
        var celsius = InheritedStandardUnitCatalog.All.Single(x => x.Id == "si.celsius");
        var kelvin = InheritedStandardUnitCatalog.All.Single(x => x.Id == "si.kelvin");
        Assert.AreEqual(UnitTransformKind.AbsoluteTemperature, celsius.TransformKind);
        Assert.AreEqual(UnitTransformKind.AbsoluteTemperature, kelvin.TransformKind);
        var absolute = celsius.ToBase(TemperatureMeasurement.Absolute(ExactRational.Zero));
        var interval = celsius.ToBase(TemperatureMeasurement.Interval(ExactRational.One));
        Assert.AreEqual(TemperatureMeasurement.Absolute(new ExactRational(27315, 100)), absolute);
        Assert.AreEqual(TemperatureMeasurement.Interval(ExactRational.One), interval);
        Assert.ThrowsExactly<InvalidOperationException>(() => absolute.Add(absolute));
        Console.WriteLine("MATH-RS642-AFFINE|absolute=27315/100|interval=1|temperatureWireQualified=false|PASS");
    }

    [TestMethod]
    public void ObserveHistoricalIrCanonicalBytesAndLexicalCompatibility()
    {
        const string canonical = "{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"exact\",\"numerator\":\"1\",\"denominator\":\"2\"}}";
        Assert.AreEqual("math-ir/1", ReadPublicStringConstant(typeof(IrCanonicalJsonCodec), nameof(IrCanonicalJsonCodec.Version)));
        Assert.AreEqual(canonical, IrCanonicalJsonCodec.Encode(new IrExactScalar(new ExactRational(1, 2))));
        var lexicalAlternative = canonical.Replace("\"numerator\":\"1\"", "\"numerator\":\"+01\"", StringComparison.Ordinal);
        Assert.AreNotEqual(canonical, lexicalAlternative);
        Assert.AreEqual(canonical, IrCanonicalJsonCodec.Encode(IrCanonicalJsonCodec.Decode(lexicalAlternative)));
        Assert.ThrowsExactly<FormatException>(() => IrCanonicalJsonCodec.Decode(
            canonical.Replace("\"denominator\":\"2\"", "\"denominator\":\"0\"", StringComparison.Ordinal)));
        var digits = new string('9', 1024);
        var atLimit = canonical.Replace("\"numerator\":\"1\"", "\"numerator\":\"" + digits + "\"", StringComparison.Ordinal)
            .Replace("\"denominator\":\"2\"", "\"denominator\":\"1\"", StringComparison.Ordinal);
        Assert.AreEqual(atLimit, IrCanonicalJsonCodec.Encode(IrCanonicalJsonCodec.Decode(atLimit)));
        Assert.ThrowsExactly<FormatException>(() => IrCanonicalJsonCodec.Decode(
            atLimit.Replace(digits, digits + "9", StringComparison.Ordinal)));
        Console.WriteLine("MATH-RS642-IR|version=math-ir/1|lexicalAlternativeAccepted=true|1024CharactersAccepted=true|1025CharactersRefused=true|newWireQualified=false|PASS");
    }

    // Read the compiled field metadata rather than comparing constants inlined
    // by the test compiler. These are actual API identity observations.
    private static string ReadPublicStringConstant(Type owner, string name)
    {
        var field = owner.GetField(name, BindingFlags.Public | BindingFlags.Static);
        if (field is null || !field.IsLiteral || field.FieldType != typeof(string)
            || field.GetRawConstantValue() is not string value)
            throw new InvalidOperationException("Missing public string constant: " + owner.FullName + "." + name);
        return value;
    }
}
