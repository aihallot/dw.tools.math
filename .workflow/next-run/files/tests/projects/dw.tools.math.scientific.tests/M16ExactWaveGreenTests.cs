using System.Numerics;
using System.Reflection;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16ExactWaveGreenTests
{
    private const string OraclePath = "docs/planning/evidence/m16-thermal-optical-acoustic-reference-oracles-rs721.json";

    [TestMethod]
    public void ThreePeriodicWaveRowsAndBothUniqueInversesMatchFrozenReferences()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("relations").EnumerateArray()
            .Single(x => x.GetProperty("id").GetString() == "wave-speed")
            .GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(3, rows.Length);
        foreach (var row in rows)
        {
            var id = row.GetProperty("id").GetString()!;
            var expectedWavelength = new Wavelength(R(row, "left"));
            var expectedFrequency = new Frequency(R(row, "right"));
            var expectedSpeed = new Speed(R(row, "product"));
            Assert.AreEqual(expectedSpeed, ExactWaveRelations.SpeedFromWavelength(expectedWavelength, expectedFrequency), id);
            Assert.AreEqual(expectedWavelength, ExactWaveRelations.WavelengthFromSpeed(expectedSpeed, expectedFrequency), id);
            Assert.AreEqual(expectedFrequency, ExactWaveRelations.FrequencyFromSpeed(expectedSpeed, expectedWavelength), id);
        }
    }

    [TestMethod]
    public void ThreeOrdinaryMediumRowsMatchFrozenReferencesAndPinnedSiConstant()
    {
        using var document = ReadFixture();
        var medium = document.RootElement.GetProperty("mediumIndex");
        var expectedVacuumSpeed = R(medium, "vacuumSpeed");
        var constant = PhysicalConstantCatalog.GetById("si.speed-of-light");
        Assert.AreEqual(PhysicalConstantClassification.ExactDefining, constant.Classification);
        Assert.AreEqual(new Quantity(expectedVacuumSpeed, new DimensionVector(1, 0, -1, 0, 0, 0, 0, 0)), constant.Measurement.Value);
        Assert.AreEqual(ExactRational.Zero, constant.Measurement.StandardUncertainty.Value);
        Assert.AreEqual("speed", constant.Measurement.QuantityKind);
        Assert.AreEqual("in vacuum", constant.Condition);
        var rows = medium.GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(3, rows.Length);
        foreach (var row in rows)
        {
            var id = row.GetProperty("id").GetString()!;
            var expectedIndex = new RefractiveIndex(R(row, "index"));
            var expectedSpeed = new Speed(R(row, "speed"));
            Assert.AreEqual(expectedSpeed, ExactWaveRelations.OrdinaryMediumSpeed(expectedIndex), id);
            Assert.AreEqual(expectedIndex, ExactWaveRelations.OrdinaryMediumIndex(expectedSpeed), id);
        }
        Console.WriteLine("MATH-RS725-MEDIUM|rows=3|forward=3|inverse=3|siExactDefining=true|PASS");
    }

    [TestMethod]
    public void ModelRefusalsDistinguishZeroAndOrdinaryIndexDomain()
    {
        var wavelength = new Wavelength(ExactRational.One);
        var frequency = new Frequency(ExactRational.One);
        var speed = new Speed(ExactRational.One);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactWaveRelations.SpeedFromWavelength(default, frequency));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactWaveRelations.SpeedFromWavelength(wavelength, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactWaveRelations.WavelengthFromSpeed(speed, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactWaveRelations.WavelengthFromSpeed(default, frequency));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactWaveRelations.FrequencyFromSpeed(speed, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactWaveRelations.FrequencyFromSpeed(default, wavelength));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactWaveRelations.OrdinaryMediumSpeed(default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactWaveRelations.OrdinaryMediumSpeed(new RefractiveIndex(new ExactRational(3, 4))));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactWaveRelations.OrdinaryMediumIndex(default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactWaveRelations.OrdinaryMediumIndex(new Speed(new ExactRational(299792459, 1))));
    }

    [TestMethod]
    public void CheckedBudgetRejectsOversizedInputsAndIntermediateProducts()
    {
        var huge = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        var w = new Wavelength(huge);
        var f = new Frequency(huge);
        var s = new Speed(huge);
        var one = ExactRational.One;
        Assert.ThrowsExactly<ArithmeticException>(() => ExactWaveRelations.SpeedFromWavelength(w, new Frequency(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactWaveRelations.SpeedFromWavelength(new Wavelength(one), f));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactWaveRelations.WavelengthFromSpeed(s, new Frequency(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactWaveRelations.FrequencyFromSpeed(new Speed(one), w));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactWaveRelations.OrdinaryMediumSpeed(new RefractiveIndex(huge)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactWaveRelations.OrdinaryMediumIndex(s));
        var bounded = new ExactRational(BigInteger.One << 3000, BigInteger.One);
        Assert.ThrowsExactly<ArithmeticException>(() => ExactWaveRelations.SpeedFromWavelength(new Wavelength(bounded), new Frequency(bounded)));
        var expected = new Speed(new ExactRational(BigInteger.One << 100, BigInteger.One));
        Assert.AreEqual(expected, ExactWaveRelations.SpeedFromWavelength(new Wavelength(expected.BaseValue), new Frequency(one)));
    }

    [TestMethod]
    public void CompiledFacadeExposesOnlyFiveTypedDirections()
    {
        var type = typeof(ExactWaveRelations);
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;
        Assert.IsTrue(type.IsPublic && type.IsAbstract && type.IsSealed);
        Assert.AreEqual(5, type.GetMethods(flags).Length);
        Verify("SpeedFromWavelength", typeof(Speed), typeof(Wavelength), typeof(Frequency));
        Verify("WavelengthFromSpeed", typeof(Wavelength), typeof(Speed), typeof(Frequency));
        Verify("FrequencyFromSpeed", typeof(Frequency), typeof(Speed), typeof(Wavelength));
        Verify("OrdinaryMediumSpeed", typeof(Speed), typeof(RefractiveIndex));
        Verify("OrdinaryMediumIndex", typeof(RefractiveIndex), typeof(Speed));
        void Verify(string name, Type result, params Type[] inputs)
        {
            var method = type.GetMethod(name, inputs);
            Assert.IsNotNull(method, name);
            Assert.AreEqual(result, method.ReturnType, name);
            Assert.IsTrue(method.IsStatic && !method.IsGenericMethod, name);
        }
    }

    private static ExactRational R(JsonElement row, string key) => ExactRational.ParseInvariant(row.GetProperty(key).GetString()!);

    private static JsonDocument ReadFixture()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var path = Path.Combine(directory.FullName, OraclePath);
            if (File.Exists(Path.Combine(directory.FullName, "global.json")) && File.Exists(path))
                return JsonDocument.Parse(File.ReadAllText(path));
            directory = directory.Parent;
        }
        throw new InvalidOperationException("The pinned wave reference fixture is required.");
    }
}
