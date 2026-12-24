using System.Numerics;
using System.Reflection;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16ElectromagneticRelationsGreenTests
{
    private const string OraclePath = "docs/planning/evidence/m16-electrical-reference-oracles-rs702.json";

    [TestMethod]
    public void ElectricForceMatchesBothFrozenRowsInAllAdmissibleDirections()
    {
        using var document = ReadFixture();
        var rows = Rows(document, "electric-force");
        Assert.AreEqual(2, rows.Length);
        foreach (var row in rows)
        {
            var expectedLeft = new ElectricFieldStrength(Rational(row, "left"));
            var expectedRight = new ElectricCharge(Rational(row, "right"));
            var expectedProduct = new Force(Rational(row, "product"));
            Assert.AreEqual(expectedProduct, ExactElectromagneticRelations.ElectricForce(expectedLeft, expectedRight), Text(row, "id"));
            if (expectedRight.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactElectromagneticRelations.ElectricFieldFromForce(expectedProduct, expectedRight));
            else
                Assert.AreEqual(expectedLeft, ExactElectromagneticRelations.ElectricFieldFromForce(expectedProduct, expectedRight), Text(row, "id"));
            if (expectedLeft.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactElectromagneticRelations.ChargeFromElectricForce(expectedProduct, expectedLeft));
            else
                Assert.AreEqual(expectedRight, ExactElectromagneticRelations.ChargeFromElectricForce(expectedProduct, expectedLeft), Text(row, "id"));
        }
    }

    [TestMethod]
    public void UniformPotentialDropMatchesBothFrozenRowsInAllAdmissibleDirections()
    {
        using var document = ReadFixture();
        var rows = Rows(document, "uniform-potential-drop");
        Assert.AreEqual(2, rows.Length);
        foreach (var row in rows)
        {
            var expectedLeft = new ElectricFieldStrength(Rational(row, "left"));
            var expectedRight = new Displacement(Rational(row, "right"));
            var expectedProduct = new Voltage(Rational(row, "product"));
            Assert.AreEqual(expectedProduct, ExactElectromagneticRelations.UniformPotentialDrop(expectedLeft, expectedRight), Text(row, "id"));
            if (expectedRight.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactElectromagneticRelations.ElectricFieldFromPotentialDrop(expectedProduct, expectedRight));
            else
                Assert.AreEqual(expectedLeft, ExactElectromagneticRelations.ElectricFieldFromPotentialDrop(expectedProduct, expectedRight), Text(row, "id"));
            if (expectedLeft.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactElectromagneticRelations.DisplacementFromPotentialDrop(expectedProduct, expectedLeft));
            else
                Assert.AreEqual(expectedRight, ExactElectromagneticRelations.DisplacementFromPotentialDrop(expectedProduct, expectedLeft), Text(row, "id"));
        }
    }

    [TestMethod]
    public void UniformElectricFluxMatchesBothFrozenRowsInAllAdmissibleDirections()
    {
        using var document = ReadFixture();
        var rows = Rows(document, "uniform-electric-flux");
        Assert.AreEqual(2, rows.Length);
        foreach (var row in rows)
        {
            var expectedLeft = new ElectricFieldStrength(Rational(row, "left"));
            var expectedRight = new Area(Rational(row, "right"));
            var expectedProduct = new ElectricFlux(Rational(row, "product"));
            Assert.AreEqual(expectedProduct, ExactElectromagneticRelations.UniformElectricFlux(expectedLeft, expectedRight), Text(row, "id"));
            Assert.AreEqual(expectedLeft, ExactElectromagneticRelations.ElectricFieldFromFlux(expectedProduct, expectedRight), Text(row, "id"));
            if (expectedLeft.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactElectromagneticRelations.AreaFromElectricFlux(expectedProduct, expectedLeft));
            else
                Assert.AreEqual(expectedRight, ExactElectromagneticRelations.AreaFromElectricFlux(expectedProduct, expectedLeft), Text(row, "id"));
        }
    }

    [TestMethod]
    public void UniformMagneticFluxMatchesBothFrozenRowsInAllAdmissibleDirections()
    {
        using var document = ReadFixture();
        var rows = Rows(document, "uniform-magnetic-flux");
        Assert.AreEqual(2, rows.Length);
        foreach (var row in rows)
        {
            var expectedLeft = new MagneticFluxDensity(Rational(row, "left"));
            var expectedRight = new Area(Rational(row, "right"));
            var expectedProduct = new MagneticFlux(Rational(row, "product"));
            Assert.AreEqual(expectedProduct, ExactElectromagneticRelations.UniformMagneticFlux(expectedLeft, expectedRight), Text(row, "id"));
            Assert.AreEqual(expectedLeft, ExactElectromagneticRelations.MagneticFluxDensityFromFlux(expectedProduct, expectedRight), Text(row, "id"));
            if (expectedLeft.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactElectromagneticRelations.AreaFromMagneticFlux(expectedProduct, expectedLeft));
            else
                Assert.AreEqual(expectedRight, ExactElectromagneticRelations.AreaFromMagneticFlux(expectedProduct, expectedLeft), Text(row, "id"));
        }
    }

    [TestMethod]
    public void BothFrozenInductionRowsPreserveFaradaySignAndLinkedFluxKind()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("induction").GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(2, rows.Length);
        foreach (var row in rows)
        {
            var expectedLinkageChange = new FluxLinkage(Rational(row, "linkageChange"));
            var expectedDuration = new Duration(Rational(row, "duration"));
            var expectedEmf = new Voltage(Rational(row, "emf"));
            Assert.AreEqual(expectedEmf, ExactElectromagneticRelations.AverageInducedEmf(expectedLinkageChange, expectedDuration), Text(row, "id"));
            Assert.AreEqual(expectedLinkageChange, ExactElectromagneticRelations.FluxLinkageChangeFromEmf(expectedEmf, expectedDuration), Text(row, "id"));
            Assert.AreEqual(expectedDuration, ExactElectromagneticRelations.DurationFromInducedEmf(expectedLinkageChange, expectedEmf), Text(row, "id"));
        }
    }

    [TestMethod]
    public void FiveFrozenRefusalsAndAdjacentSignedModelDomainsAreExecuted()
    {
        using var document = ReadFixture();
        var selected = document.RootElement.GetProperty("expectedRefusals").EnumerateArray()
            .Where(x => Text(x, "model") is "electric-force" or "uniform-potential-drop" or "uniform-magnetic-flux" or "uniform-electric-flux" or "average-induced-emf").ToArray();
        Assert.AreEqual(5, selected.Length);
        foreach (var row in selected)
        {
            var v = row.GetProperty("operands").EnumerateArray().Select(x => ExactRational.ParseInvariant(x.GetString()!)).ToArray();
            switch (Text(row, "id"))
            {
                case "zero-charge-field-inverse":
                    Assert.ThrowsExactly<DivideByZeroException>(() => ExactElectromagneticRelations.ElectricFieldFromForce(new Force(v[0]), new ElectricCharge(v[1])));
                    break;
                case "zero-displacement-field-inverse":
                    Assert.ThrowsExactly<DivideByZeroException>(() => ExactElectromagneticRelations.ElectricFieldFromPotentialDrop(new Voltage(v[0]), new Displacement(v[1])));
                    break;
                case "zero-magnetic-area":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectromagneticRelations.MagneticFluxDensityFromFlux(new MagneticFlux(v[0]), new Area(v[1])));
                    break;
                case "zero-electric-area":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectromagneticRelations.ElectricFieldFromFlux(new ElectricFlux(v[0]), new Area(v[1])));
                    break;
                case "zero-emf-interval":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectromagneticRelations.AverageInducedEmf(new FluxLinkage(v[0]), new Duration(v[1])));
                    break;
                default:
                    throw new InvalidDataException("Unexpected refusal " + Text(row, "id"));
            }
        }
        var one = ExactRational.One;
        var negative = new ExactRational(-1, 1);
        Assert.AreEqual(default(Force), ExactElectromagneticRelations.ElectricForce(new ElectricFieldStrength(one), default));
        Assert.AreEqual(default(Voltage), ExactElectromagneticRelations.UniformPotentialDrop(new ElectricFieldStrength(one), default));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactElectromagneticRelations.ChargeFromElectricForce(default, default));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactElectromagneticRelations.DisplacementFromPotentialDrop(default, default));
        Assert.AreEqual(default(ElectricFlux), ExactElectromagneticRelations.UniformElectricFlux(default, new Area(one)));
        Assert.AreEqual(default(MagneticFlux), ExactElectromagneticRelations.UniformMagneticFlux(default, new Area(one)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectromagneticRelations.UniformElectricFlux(default, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectromagneticRelations.UniformMagneticFlux(default, default));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactElectromagneticRelations.AreaFromElectricFlux(default, default));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactElectromagneticRelations.AreaFromMagneticFlux(default, default));
        Assert.ThrowsExactly<ArgumentException>(() => ExactElectromagneticRelations.AreaFromElectricFlux(new ElectricFlux(negative), new ElectricFieldStrength(one)));
        Assert.ThrowsExactly<ArgumentException>(() => ExactElectromagneticRelations.AreaFromMagneticFlux(new MagneticFlux(one), new MagneticFluxDensity(negative)));
        Assert.ThrowsExactly<ArgumentException>(() => ExactElectromagneticRelations.AreaFromElectricFlux(default, new ElectricFieldStrength(one)));
        Assert.ThrowsExactly<ArgumentException>(() => ExactElectromagneticRelations.AreaFromMagneticFlux(default, new MagneticFluxDensity(one)));
        Assert.AreEqual(default(Voltage), ExactElectromagneticRelations.AverageInducedEmf(default, new Duration(one)));
        Assert.AreEqual(default(FluxLinkage), ExactElectromagneticRelations.FluxLinkageChangeFromEmf(default, new Duration(one)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectromagneticRelations.FluxLinkageChangeFromEmf(default, default));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactElectromagneticRelations.DurationFromInducedEmf(default, default));
        Assert.ThrowsExactly<ArgumentException>(() => ExactElectromagneticRelations.DurationFromInducedEmf(new FluxLinkage(one), new Voltage(one)));
        Assert.ThrowsExactly<ArgumentException>(() => ExactElectromagneticRelations.DurationFromInducedEmf(default, new Voltage(one)));
        Console.WriteLine("MATH-RS706-FIELD-FROZEN-REFUSALS|actual=5|PASS");
    }

    [TestMethod]
    public void ExactBudgetAppliesToAllFieldFluxAndInductionFamilies()
    {
        var one = ExactRational.One;
        var edge = new ExactRational(BigInteger.One << 4095, BigInteger.One);
        var oversized = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        var tinyOversized = new ExactRational(BigInteger.One, BigInteger.One << 4096);
        Assert.AreEqual(new Force(edge), ExactElectromagneticRelations.ElectricForce(new ElectricFieldStrength(edge), new ElectricCharge(one)));
        var negativeEdge = new ExactRational(-(BigInteger.One << 4095), BigInteger.One);
        Assert.AreEqual(new Voltage(negativeEdge), ExactElectromagneticRelations.AverageInducedEmf(new FluxLinkage(edge), new Duration(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectromagneticRelations.ElectricForce(new ElectricFieldStrength(oversized), default));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectromagneticRelations.ElectricFieldFromForce(default, new ElectricCharge(tinyOversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectromagneticRelations.ChargeFromElectricForce(new Force(oversized), new ElectricFieldStrength(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectromagneticRelations.UniformPotentialDrop(new ElectricFieldStrength(edge), new Displacement(new ExactRational(2, 1))));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectromagneticRelations.ElectricFieldFromPotentialDrop(default, new Displacement(tinyOversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectromagneticRelations.DisplacementFromPotentialDrop(new Voltage(oversized), new ElectricFieldStrength(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectromagneticRelations.UniformElectricFlux(default, new Area(oversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectromagneticRelations.ElectricFieldFromFlux(default, new Area(tinyOversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectromagneticRelations.AreaFromElectricFlux(new ElectricFlux(oversized), new ElectricFieldStrength(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectromagneticRelations.UniformMagneticFlux(new MagneticFluxDensity(oversized), new Area(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectromagneticRelations.MagneticFluxDensityFromFlux(default, new Area(tinyOversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectromagneticRelations.AreaFromMagneticFlux(new MagneticFlux(oversized), new MagneticFluxDensity(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectromagneticRelations.AverageInducedEmf(new FluxLinkage(oversized), new Duration(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectromagneticRelations.FluxLinkageChangeFromEmf(default, new Duration(oversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectromagneticRelations.DurationFromInducedEmf(new FluxLinkage(one), new Voltage(tinyOversized)));
    }

    [TestMethod]
    public void CompiledFacadeHasExactlyFifteenTypedSignatures()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var facade = typeof(ExactElectromagneticRelations);
        Assert.IsTrue(facade.IsPublic && facade.IsAbstract && facade.IsSealed);
        Assert.AreEqual(15, facade.GetMethods(flags).Length);
        (string Name, Type Result, Type Left, Type Right)[] shapes =
        [
            ("ElectricForce", typeof(Force), typeof(ElectricFieldStrength), typeof(ElectricCharge)),
            ("ElectricFieldFromForce", typeof(ElectricFieldStrength), typeof(Force), typeof(ElectricCharge)),
            ("ChargeFromElectricForce", typeof(ElectricCharge), typeof(Force), typeof(ElectricFieldStrength)),
            ("UniformPotentialDrop", typeof(Voltage), typeof(ElectricFieldStrength), typeof(Displacement)),
            ("ElectricFieldFromPotentialDrop", typeof(ElectricFieldStrength), typeof(Voltage), typeof(Displacement)),
            ("DisplacementFromPotentialDrop", typeof(Displacement), typeof(Voltage), typeof(ElectricFieldStrength)),
            ("UniformElectricFlux", typeof(ElectricFlux), typeof(ElectricFieldStrength), typeof(Area)),
            ("ElectricFieldFromFlux", typeof(ElectricFieldStrength), typeof(ElectricFlux), typeof(Area)),
            ("AreaFromElectricFlux", typeof(Area), typeof(ElectricFlux), typeof(ElectricFieldStrength)),
            ("UniformMagneticFlux", typeof(MagneticFlux), typeof(MagneticFluxDensity), typeof(Area)),
            ("MagneticFluxDensityFromFlux", typeof(MagneticFluxDensity), typeof(MagneticFlux), typeof(Area)),
            ("AreaFromMagneticFlux", typeof(Area), typeof(MagneticFlux), typeof(MagneticFluxDensity)),
            ("AverageInducedEmf", typeof(Voltage), typeof(FluxLinkage), typeof(Duration)),
            ("FluxLinkageChangeFromEmf", typeof(FluxLinkage), typeof(Voltage), typeof(Duration)),
            ("DurationFromInducedEmf", typeof(Duration), typeof(FluxLinkage), typeof(Voltage))
        ];
        foreach (var (name, result, left, right) in shapes)
        {
            var method = facade.GetMethod(name, flags, null, new[] { left, right }, null);
            Assert.IsNotNull(method, name);
            Assert.AreEqual(result, method.ReturnType, name);
            Assert.IsFalse(method.IsGenericMethod, name);
        }
        Console.WriteLine("MATH-RS706-FIELD-API|methods=15|PASS");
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
        throw new InvalidOperationException("The pinned electrical reference fixture is required.");
    }
}
