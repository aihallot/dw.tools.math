using System.Numerics;
using System.Reflection;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16NewtonianShearGreenTests
{
    private const string OraclePath = "docs/planning/evidence/m16-mechanics-reference-oracles-rs689.json";

    [TestMethod]
    public void ShearConstitutiveLawMatchesBothFrozenRowsInAllAdmissibleDirections()
    {
        using var document = ReadFixture();
        var rows = Rows(document, "newtonian-shear");
        Assert.AreEqual(2, rows.Length);
        foreach (var row in rows)
        {
            var viscosity = new DynamicViscosity(Rational(row, "left"));
            var rate = new ShearRate(Rational(row, "right"));
            var stress = new ShearStress(Rational(row, "product"));
            Assert.AreEqual(stress, ExactNewtonianShear.StressFromShearRate(viscosity, rate), Text(row, "id"));
            Assert.AreEqual(rate, ExactNewtonianShear.ShearRateFromStress(stress, viscosity), Text(row, "id"));
            if (rate.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactNewtonianShear.ViscosityFromStress(stress, rate));
            else
                Assert.AreEqual(viscosity, ExactNewtonianShear.ViscosityFromStress(stress, rate), Text(row, "id"));
        }
        Console.WriteLine("MATH-RS694-SHEAR-TUPLES|tuples=2|allDirections=true|PASS");
    }

    [TestMethod]
    public void IndependentFrozenParallelPlateIdentityMatchesAllEightTypedLaws()
    {
        using var document = ReadFixture();
        var row = document.RootElement.GetProperty("plateShear").GetProperty("row");
        var gap = new Distance(Rational(row, "gap"));
        var area = new Area(Rational(row, "area"));
        var speed = new Speed(Rational(row, "speed"));
        var viscosity = new DynamicViscosity(Rational(row, "viscosity"));
        var rate = new ShearRate(Rational(row, "shearRate"));
        var stress = new ShearStress(Rational(row, "shearStress"));
        var force = new Force(Rational(row, "force"));
        var actualRate = ExactNewtonianShear.ShearRateFromPlateMotion(speed, gap);
        var actualStress = ExactNewtonianShear.StressFromShearRate(viscosity, actualRate);
        var actualForce = ExactNewtonianShear.PlateForceMagnitude(actualStress, area);
        Assert.AreEqual(rate, actualRate);
        Assert.AreEqual(stress, actualStress);
        Assert.AreEqual(force, actualForce);
        Assert.AreEqual(speed, ExactNewtonianShear.PlateSpeed(rate, gap));
        Assert.AreEqual(gap, ExactNewtonianShear.GapFromPlateMotion(speed, rate));
        Assert.AreEqual(rate, ExactNewtonianShear.ShearRateFromStress(stress, viscosity));
        Assert.AreEqual(viscosity, ExactNewtonianShear.ViscosityFromStress(stress, rate));
        Assert.AreEqual(stress, ExactNewtonianShear.ShearStressFromPlateForce(force, area));
        Console.WriteLine("MATH-RS694-PARALLEL-PLATE|identity=1|typedDirections=8|PASS");
    }

    [TestMethod]
    public void BothFrozenShearRefusalsAreExecuted()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("expectedRefusals").EnumerateArray()
            .Where(x => Text(x, "relation") == "newtonian-shear").ToArray();
        Assert.AreEqual(2, rows.Length);
        foreach (var row in rows)
        {
            var values = row.GetProperty("operands").EnumerateArray()
                .Select(x => ExactRational.ParseInvariant(x.GetString()!)).ToArray();
            Assert.AreEqual(2, values.Length);
            switch (Text(row, "id"))
            {
                case "zero-shear-rate-viscosity-inverse":
                    Assert.ThrowsExactly<DivideByZeroException>(() =>
                        ExactNewtonianShear.ViscosityFromStress(new ShearStress(values[0]), new ShearRate(values[1])));
                    break;
                case "zero-viscosity-shear-inverse":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                        ExactNewtonianShear.ShearRateFromStress(new ShearStress(values[0]), new DynamicViscosity(values[1])));
                    break;
                default:
                    throw new InvalidDataException("Unexpected refusal " + Text(row, "id"));
            }
        }
        Console.WriteLine("MATH-RS694-SHEAR-FROZEN-REFUSALS|actual=2|PASS");
    }

    [TestMethod]
    public void DirectLawsRequirePositiveModelExtentsAndAdmitZeroMotionAndTraction()
    {

        var one = ExactRational.One;
        Assert.AreEqual(default(ShearRate), ExactNewtonianShear.ShearRateFromPlateMotion(default, new Distance(one)));
        Assert.AreEqual(default(Speed), ExactNewtonianShear.PlateSpeed(default, new Distance(one)));
        Assert.AreEqual(default(ShearStress), ExactNewtonianShear.StressFromShearRate(new DynamicViscosity(one), default));
        Assert.AreEqual(default(ShearRate), ExactNewtonianShear.ShearRateFromStress(default, new DynamicViscosity(one)));
        Assert.AreEqual(default(Force), ExactNewtonianShear.PlateForceMagnitude(default, new Area(one)));
        Assert.AreEqual(default(ShearStress), ExactNewtonianShear.ShearStressFromPlateForce(default, new Area(one)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            ExactNewtonianShear.ShearStressFromPlateForce(new Force(new ExactRational(-1, 1)), new Area(one)));
    }

    [TestMethod]
    public void InferredGapAndViscosityRequireNonzeroGradientAndPositiveResult()
    {
        var one = ExactRational.One;
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactNewtonianShear.GapFromPlateMotion(default, default));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactNewtonianShear.GapFromPlateMotion(new Speed(one), default));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactNewtonianShear.ViscosityFromStress(new ShearStress(one), default));
        Assert.ThrowsExactly<ArgumentException>(() => ExactNewtonianShear.GapFromPlateMotion(default, new ShearRate(one)));
        Assert.ThrowsExactly<ArgumentException>(() => ExactNewtonianShear.ViscosityFromStress(default, new ShearRate(one)));
    }

    [TestMethod]
    public void IndependentFractionalControlsExerciseInverseAndMagnitudeContracts()
    {
        Assert.AreEqual(new Distance(new ExactRational(7, 3)), ExactNewtonianShear.GapFromPlateMotion(
            new Speed(new ExactRational(7, 6)), new ShearRate(new ExactRational(1, 2))));
        Assert.AreEqual(new DynamicViscosity(new ExactRational(5, 6)), ExactNewtonianShear.ViscosityFromStress(
            new ShearStress(new ExactRational(5, 12)), new ShearRate(new ExactRational(1, 2))));
        Assert.AreEqual(new Force(new ExactRational(3, 5)), ExactNewtonianShear.PlateForceMagnitude(
            new ShearStress(new ExactRational(3, 2)), new Area(new ExactRational(2, 5))));
        Assert.AreEqual(new ShearStress(new ExactRational(3, 2)), ExactNewtonianShear.ShearStressFromPlateForce(
            new Force(new ExactRational(3, 5)), new Area(new ExactRational(2, 5))));
    }

    [TestMethod]
    public void BudgetAppliesAcrossShearFamiliesIncludingZeroOperands()
    {
        var one = ExactRational.One;
        var edge = new ExactRational(BigInteger.One << 4095, BigInteger.One);
        var oversized = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        var tinyOversized = new ExactRational(BigInteger.One, BigInteger.One << 4096);
        Assert.AreEqual(new ShearRate(edge), ExactNewtonianShear.ShearRateFromPlateMotion(new Speed(edge), new Distance(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactNewtonianShear.ShearRateFromPlateMotion(default, new Distance(tinyOversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactNewtonianShear.PlateSpeed(new ShearRate(edge), new Distance(new ExactRational(2, 1))));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactNewtonianShear.StressFromShearRate(new DynamicViscosity(oversized), default));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactNewtonianShear.ShearRateFromStress(new ShearStress(oversized), new DynamicViscosity(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactNewtonianShear.PlateForceMagnitude(default, new Area(oversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactNewtonianShear.ViscosityFromStress(new ShearStress(one), new ShearRate(tinyOversized)));
        Console.WriteLine("MATH-RS694-SHEAR-BUDGET|bits=4096|operandAndIntermediateRefusals=true|PASS");
    }

    [TestMethod]
    public void CompiledFacadeHasExactlyEightTypedSignatures()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var facade = typeof(ExactNewtonianShear);
        Assert.IsTrue(facade.IsPublic && facade.IsAbstract && facade.IsSealed);
        Assert.AreEqual(8, facade.GetMethods(flags).Length);
        (string Name, Type Result, Type Left, Type Right)[] shapes =
        [
            ("ShearRateFromPlateMotion", typeof(ShearRate), typeof(Speed), typeof(Distance)),
            ("PlateSpeed", typeof(Speed), typeof(ShearRate), typeof(Distance)),
            ("GapFromPlateMotion", typeof(Distance), typeof(Speed), typeof(ShearRate)),
            ("StressFromShearRate", typeof(ShearStress), typeof(DynamicViscosity), typeof(ShearRate)),
            ("ShearRateFromStress", typeof(ShearRate), typeof(ShearStress), typeof(DynamicViscosity)),
            ("ViscosityFromStress", typeof(DynamicViscosity), typeof(ShearStress), typeof(ShearRate)),
            ("PlateForceMagnitude", typeof(Force), typeof(ShearStress), typeof(Area)),
            ("ShearStressFromPlateForce", typeof(ShearStress), typeof(Force), typeof(Area))
        ];
        foreach (var (name, result, left, right) in shapes)
        {
            var method = facade.GetMethod(name, flags, null, new[] { left, right }, null);
            Assert.IsNotNull(method, name);
            Assert.AreEqual(result, method.ReturnType, name);
            Assert.IsFalse(method.IsGenericMethod, name);
        }
        Console.WriteLine("MATH-RS694-SHEAR-API|methods=8|PASS");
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
