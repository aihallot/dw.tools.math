using System.Numerics;
using System.Reflection;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16FluidRelationsGreenTests
{
    private const string OraclePath = "docs/planning/evidence/m16-mechanics-reference-oracles-rs689.json";

    [TestMethod]
    public void NormalPressureMatchesAllFrozenRowsInAllAdmissibleDirections()
    {
        using var document = ReadFixture();
        var rows = Rows(document, "normal-pressure");
        Assert.AreEqual(3, rows.Length);
        foreach (var row in rows)
        {
            var left = new Pressure(Rational(row, "left"));
            var right = new Area(Rational(row, "right"));
            var product = new Force(Rational(row, "product"));
            Assert.AreEqual(product, ExactFluidRelations.NormalForceMagnitude(left, right), Text(row, "id"));
            Assert.AreEqual(left, ExactFluidRelations.NormalPressure(product, right), Text(row, "id"));
            if (left.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactFluidRelations.AreaFromNormalPressure(product, left));
            else
                Assert.AreEqual(right, ExactFluidRelations.AreaFromNormalPressure(product, left), Text(row, "id"));
        }
        Console.WriteLine("MATH-RS693-NORMAL-PRESSURE|tuples=3|allDirections=true|PASS");
    }

    [TestMethod]
    public void MeanDensityMatchesAllFrozenRowsInAllAdmissibleDirections()
    {
        using var document = ReadFixture();
        var rows = Rows(document, "mean-density");
        Assert.AreEqual(2, rows.Length);
        foreach (var row in rows)
        {
            var left = new MassDensity(Rational(row, "left"));
            var right = new Volume(Rational(row, "right"));
            var product = new Mass(Rational(row, "product"));
            Assert.AreEqual(product, ExactFluidRelations.MassFromDensity(left, right), Text(row, "id"));
            Assert.AreEqual(left, ExactFluidRelations.MeanMassDensity(product, right), Text(row, "id"));
            if (left.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactFluidRelations.VolumeFromDensity(product, left));
            else
                Assert.AreEqual(right, ExactFluidRelations.VolumeFromDensity(product, left), Text(row, "id"));
        }
        Console.WriteLine("MATH-RS693-MEAN-DENSITY|tuples=2|allDirections=true|PASS");
    }

    [TestMethod]
    public void AverageVolumeFlowMatchesAllFrozenRowsInAllAdmissibleDirections()
    {
        using var document = ReadFixture();
        var rows = Rows(document, "average-volume-flow");
        Assert.AreEqual(2, rows.Length);
        foreach (var row in rows)
        {
            var left = new VolumetricFlowRate(Rational(row, "left"));
            var right = new Duration(Rational(row, "right"));
            var product = new Volume(Rational(row, "product"));
            Assert.AreEqual(product, ExactFluidRelations.TransportedVolume(left, right), Text(row, "id"));
            Assert.AreEqual(left, ExactFluidRelations.AverageVolumetricFlow(product, right), Text(row, "id"));
            if (left.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactFluidRelations.ElapsedTimeFromVolumeFlow(product, left));
            else
                Assert.AreEqual(right, ExactFluidRelations.ElapsedTimeFromVolumeFlow(product, left), Text(row, "id"));
        }
        Console.WriteLine("MATH-RS693-AVERAGE-VOLUME-FLOW|tuples=2|allDirections=true|PASS");
    }

    [TestMethod]
    public void CrossSectionFlowMatchesAllFrozenRowsInAllAdmissibleDirections()
    {
        using var document = ReadFixture();
        var rows = Rows(document, "cross-section-flow");
        Assert.AreEqual(2, rows.Length);
        foreach (var row in rows)
        {
            var left = new Area(Rational(row, "left"));
            var right = new Speed(Rational(row, "right"));
            var product = new VolumetricFlowRate(Rational(row, "product"));
            Assert.AreEqual(product, ExactFluidRelations.CrossSectionFlow(left, right), Text(row, "id"));
            Assert.AreEqual(right, ExactFluidRelations.MeanNormalSpeed(product, left), Text(row, "id"));
            if (right.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactFluidRelations.AreaFromCrossSectionFlow(product, right));
            else
                Assert.AreEqual(left, ExactFluidRelations.AreaFromCrossSectionFlow(product, right), Text(row, "id"));
        }
        Console.WriteLine("MATH-RS693-CROSS-SECTION-FLOW|tuples=2|allDirections=true|PASS");
    }

    [TestMethod]
    public void AllFiveFrozenFluidRefusalsAreExecuted()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("expectedRefusals").EnumerateArray()
            .Where(x => Text(x, "relation") is "normal-pressure" or "mean-density" or "average-volume-flow" or "cross-section-flow").ToArray();
        Assert.AreEqual(5, rows.Length);
        foreach (var row in rows)
        {
            var values = row.GetProperty("operands").EnumerateArray()
                .Select(x => ExactRational.ParseInvariant(x.GetString()!)).ToArray();
            Assert.AreEqual(2, values.Length);
            switch (Text(row, "id"))
            {
                case "zero-area-pressure":
                case "negative-compressive-force":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                        ExactFluidRelations.NormalPressure(new Force(values[0]), new Area(values[1])));
                    break;
                case "zero-volume-density":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                        ExactFluidRelations.MeanMassDensity(new Mass(values[0]), new Volume(values[1])));
                    break;
                case "negative-transferred-volume":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                        ExactFluidRelations.AverageVolumetricFlow(new Volume(values[0]), new Duration(values[1])));
                    break;
                case "zero-section-flow":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                        ExactFluidRelations.MeanNormalSpeed(new VolumetricFlowRate(values[0]), new Area(values[1])));
                    break;
                default:
                    throw new InvalidDataException("Unexpected refusal " + Text(row, "id"));
            }
        }
        Console.WriteLine("MATH-RS693-FLUID-FROZEN-REFUSALS|actual=5|PASS");
    }

    [TestMethod]
    public void AllDirectLawsRequirePositiveDenominatorOrModelExtent()
    {

        var one = ExactRational.One;
        var negativeForce = new Force(new ExactRational(-1, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactFluidRelations.AreaFromNormalPressure(negativeForce, new Pressure(one)));
        Assert.AreEqual(default(Force), ExactFluidRelations.NormalForceMagnitude(default, new Area(one)));
        Assert.AreEqual(default(Mass), ExactFluidRelations.MassFromDensity(default, new Volume(one)));
        Assert.AreEqual(default(Volume), ExactFluidRelations.TransportedVolume(default, new Duration(one)));
        Assert.AreEqual(default(VolumetricFlowRate), ExactFluidRelations.CrossSectionFlow(new Area(one), default));
    }

    [TestMethod]
    public void InversesRefuseZeroDivisorsAndNonpositiveSolutions()
    {
        var one = ExactRational.One;

        Assert.AreEqual(new Area(new ExactRational(7, 3)), ExactFluidRelations.AreaFromNormalPressure(
            new Force(new ExactRational(7, 6)), new Pressure(new ExactRational(1, 2))));
        Assert.AreEqual(new Volume(new ExactRational(5, 6)), ExactFluidRelations.VolumeFromDensity(
            new Mass(new ExactRational(5, 12)), new MassDensity(new ExactRational(1, 2))));
        Assert.AreEqual(new Duration(new ExactRational(7, 4)), ExactFluidRelations.ElapsedTimeFromVolumeFlow(
            new Volume(new ExactRational(7, 8)), new VolumetricFlowRate(new ExactRational(1, 2))));
        Assert.AreEqual(new Area(new ExactRational(9, 5)), ExactFluidRelations.AreaFromCrossSectionFlow(
            new VolumetricFlowRate(new ExactRational(9, 10)), new Speed(new ExactRational(1, 2))));
    }

    [TestMethod]
    public void BudgetAppliesAcrossFluidFamiliesIncludingZeroOperands()
    {
        var one = ExactRational.One;
        var edge = new ExactRational(BigInteger.One << 4095, BigInteger.One);
        var oversized = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        var tinyOversized = new ExactRational(BigInteger.One, BigInteger.One << 4096);
        Assert.AreEqual(new Pressure(edge), ExactFluidRelations.NormalPressure(new Force(edge), new Area(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactFluidRelations.NormalPressure(default, new Area(tinyOversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactFluidRelations.NormalForceMagnitude(new Pressure(edge), new Area(new ExactRational(2, 1))));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactFluidRelations.MassFromDensity(default, new Volume(oversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactFluidRelations.AverageVolumetricFlow(new Volume(oversized), new Duration(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactFluidRelations.CrossSectionFlow(new Area(oversized), default));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactFluidRelations.AreaFromCrossSectionFlow(new VolumetricFlowRate(one), new Speed(tinyOversized)));
        Console.WriteLine("MATH-RS693-FLUID-BUDGET|bits=4096|operandAndIntermediateRefusals=true|PASS");
    }

    [TestMethod]
    public void CompiledFacadeHasExactlyTwelveTypedSignatures()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var facade = typeof(ExactFluidRelations);
        Assert.IsTrue(facade.IsPublic && facade.IsAbstract && facade.IsSealed);
        Assert.AreEqual(12, facade.GetMethods(flags).Length);
        (string Name, Type Result, Type Left, Type Right)[] shapes =
        [
            ("NormalPressure", typeof(Pressure), typeof(Force), typeof(Area)),
            ("NormalForceMagnitude", typeof(Force), typeof(Pressure), typeof(Area)),
            ("AreaFromNormalPressure", typeof(Area), typeof(Force), typeof(Pressure)),
            ("MeanMassDensity", typeof(MassDensity), typeof(Mass), typeof(Volume)),
            ("MassFromDensity", typeof(Mass), typeof(MassDensity), typeof(Volume)),
            ("VolumeFromDensity", typeof(Volume), typeof(Mass), typeof(MassDensity)),
            ("AverageVolumetricFlow", typeof(VolumetricFlowRate), typeof(Volume), typeof(Duration)),
            ("TransportedVolume", typeof(Volume), typeof(VolumetricFlowRate), typeof(Duration)),
            ("ElapsedTimeFromVolumeFlow", typeof(Duration), typeof(Volume), typeof(VolumetricFlowRate)),
            ("CrossSectionFlow", typeof(VolumetricFlowRate), typeof(Area), typeof(Speed)),
            ("MeanNormalSpeed", typeof(Speed), typeof(VolumetricFlowRate), typeof(Area)),
            ("AreaFromCrossSectionFlow", typeof(Area), typeof(VolumetricFlowRate), typeof(Speed))
        ];
        foreach (var (name, result, left, right) in shapes)
        {
            var method = facade.GetMethod(name, flags, null, new[] { left, right }, null);
            Assert.IsNotNull(method, name);
            Assert.AreEqual(result, method.ReturnType, name);
            Assert.IsFalse(method.IsGenericMethod, name);
        }
        Console.WriteLine("MATH-RS693-FLUID-API|methods=12|PASS");
    }

    private static JsonElement[] Rows(JsonDocument document, string relation) =>
        document.RootElement.GetProperty("relations").EnumerateArray()
            .Single(x => Text(x, "id") == relation).GetProperty("rows").EnumerateArray().ToArray();

    private static string Text(JsonElement row, string property) => row.GetProperty(property).GetString()!;
    private static ExactRational Rational(JsonElement row, string property) => ExactRational.ParseInvariant(Text(row, property));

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
        throw new InvalidOperationException("The pinned mechanics reference fixture is required.");
    }
}
