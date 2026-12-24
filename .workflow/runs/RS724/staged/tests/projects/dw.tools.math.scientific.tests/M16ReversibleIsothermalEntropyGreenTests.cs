using System.Numerics;
using System.Reflection;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16ReversibleIsothermalEntropyGreenTests
{
    private const string OraclePath = "docs/planning/evidence/m16-thermal-optical-acoustic-reference-oracles-rs721.json";

    [TestMethod]
    public void ThreeFrozenSignedRowsAndUniqueInversesMatchActualLaws()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("relations").EnumerateArray()
            .Single(x => x.GetProperty("id").GetString() == "reversible-isothermal-entropy")
            .GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(3, rows.Length);
        foreach (var row in rows)
        {
            var id = row.GetProperty("id").GetString()!;
            var expectedTemperature = new AbsoluteTemperature(R(row, "left"));
            var expectedEntropy = new EntropyChange(R(row, "right"));
            var expectedHeat = new HeatTransfer(R(row, "product"));
            Assert.AreEqual(expectedHeat, ExactReversibleIsothermalEntropy.HeatFromEntropy(expectedTemperature, expectedEntropy, isReversibleIsothermal: true), id);
            Assert.AreEqual(expectedEntropy, ExactReversibleIsothermalEntropy.EntropyFromHeat(expectedHeat, expectedTemperature, isReversibleIsothermal: true), id);
            if (expectedEntropy.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactReversibleIsothermalEntropy.TemperatureFromHeat(expectedHeat, expectedEntropy, isReversibleIsothermal: true));
            else
                Assert.AreEqual(expectedTemperature, ExactReversibleIsothermalEntropy.TemperatureFromHeat(expectedHeat, expectedEntropy, isReversibleIsothermal: true), id);
        }
        Console.WriteLine("MATH-RS724-ENTROPY-ORACLES|rows=3|forward=3|entropyInverse=3|temperatureInverse=2|nonuniqueRefused=1|PASS");
    }

    [TestMethod]
    public void ModelDeclarationAndPositiveAbsoluteTemperatureAreMandatory()
    {
        var t = new AbsoluteTemperature(new ExactRational(300, 1));
        var s = new EntropyChange(ExactRational.One);
        var q = new HeatTransfer(new ExactRational(300, 1));
        Assert.ThrowsExactly<ArgumentException>(() => ExactReversibleIsothermalEntropy.HeatFromEntropy(t, s, isReversibleIsothermal: false));
        Assert.ThrowsExactly<ArgumentException>(() => ExactReversibleIsothermalEntropy.EntropyFromHeat(q, t, isReversibleIsothermal: false));
        Assert.ThrowsExactly<ArgumentException>(() => ExactReversibleIsothermalEntropy.TemperatureFromHeat(q, s, isReversibleIsothermal: false));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactReversibleIsothermalEntropy.HeatFromEntropy(default, default, isReversibleIsothermal: true));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactReversibleIsothermalEntropy.EntropyFromHeat(default, default, isReversibleIsothermal: true));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactReversibleIsothermalEntropy.TemperatureFromHeat(default, default, isReversibleIsothermal: true));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactReversibleIsothermalEntropy.TemperatureFromHeat(q, default, isReversibleIsothermal: true));
        Assert.ThrowsExactly<ArgumentException>(() => ExactReversibleIsothermalEntropy.TemperatureFromHeat(default, s, isReversibleIsothermal: true));
        Assert.ThrowsExactly<ArgumentException>(() => ExactReversibleIsothermalEntropy.TemperatureFromHeat(new HeatTransfer(new ExactRational(-1, 1)), s, isReversibleIsothermal: true));
        Assert.AreEqual(default(HeatTransfer), ExactReversibleIsothermalEntropy.HeatFromEntropy(t, default, isReversibleIsothermal: true));
        Assert.AreEqual(default(EntropyChange), ExactReversibleIsothermalEntropy.EntropyFromHeat(default, t, isReversibleIsothermal: true));
    }

    [TestMethod]
    public void SharedBudgetRejectsOversizedOperandsIncludingZeroResults()
    {
        var huge = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        var t = new AbsoluteTemperature(huge);
        var q = new HeatTransfer(huge);
        var s = new EntropyChange(huge);
        var one = ExactRational.One;
        Assert.ThrowsExactly<ArithmeticException>(() => ExactReversibleIsothermalEntropy.HeatFromEntropy(t, default, isReversibleIsothermal: true));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactReversibleIsothermalEntropy.HeatFromEntropy(new AbsoluteTemperature(one), s, isReversibleIsothermal: true));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactReversibleIsothermalEntropy.EntropyFromHeat(default, t, isReversibleIsothermal: true));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactReversibleIsothermalEntropy.EntropyFromHeat(q, new AbsoluteTemperature(one), isReversibleIsothermal: true));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactReversibleIsothermalEntropy.TemperatureFromHeat(default, s, isReversibleIsothermal: true));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactReversibleIsothermalEntropy.TemperatureFromHeat(q, new EntropyChange(one), isReversibleIsothermal: true));
        var bounded = new ExactRational(BigInteger.One << 100, BigInteger.One);
        var expected = new HeatTransfer(bounded);
        Assert.AreEqual(expected, ExactReversibleIsothermalEntropy.HeatFromEntropy(new AbsoluteTemperature(bounded), new EntropyChange(one), isReversibleIsothermal: true));
    }

    [TestMethod]
    public void CompiledFacadeHasThreeTypedDirectionsWithRequiredDeclaration()
    {
        var type = typeof(ExactReversibleIsothermalEntropy);
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;
        Assert.IsTrue(type.IsPublic && type.IsAbstract && type.IsSealed);
        Assert.AreEqual(3, type.GetMethods(flags).Length);
        Verify("HeatFromEntropy", typeof(HeatTransfer), typeof(AbsoluteTemperature), typeof(EntropyChange));
        Verify("EntropyFromHeat", typeof(EntropyChange), typeof(HeatTransfer), typeof(AbsoluteTemperature));
        Verify("TemperatureFromHeat", typeof(AbsoluteTemperature), typeof(HeatTransfer), typeof(EntropyChange));
        void Verify(string name, Type result, Type first, Type second)
        {
            var method = type.GetMethod(name, [first, second, typeof(bool)]);
            Assert.IsNotNull(method, name);
            Assert.AreEqual(result, method.ReturnType, name);
            Assert.IsTrue(method.IsStatic && !method.IsGenericMethod, name);
            var declaration = method.GetParameters()[2];
            Assert.AreEqual("isReversibleIsothermal", declaration.Name, name);
            Assert.IsFalse(declaration.IsOptional || declaration.HasDefaultValue, name);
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
        throw new InvalidOperationException("The pinned entropy reference fixture is required.");
    }
}
