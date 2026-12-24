using System.Numerics;
using System.Reflection;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16KinematicsGreenTests
{
    private const string OraclePath = "docs/planning/evidence/m16-mechanics-reference-oracles-rs689.json";

    [TestMethod]
    public void SpeedRelationsMatchAllThreeFrozenRows()
    {
        using var document = ReadFixture();
        var rows = Rows(document, "average-speed");
        Assert.AreEqual(3, rows.Length);
        foreach (var row in rows)
        {
            var speed = new Speed(Rational(row, "left"));
            var time = new Duration(Rational(row, "right"));
            var distance = new Distance(Rational(row, "product"));
            Assert.AreEqual(speed, ExactKinematics.AverageSpeed(distance, time), Text(row, "id"));
            Assert.AreEqual(distance, ExactKinematics.PathDistance(speed, time), Text(row, "id"));
            if (speed.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactKinematics.ElapsedTimeFromDistance(distance, speed));
            else
                Assert.AreEqual(time, ExactKinematics.ElapsedTimeFromDistance(distance, speed), Text(row, "id"));
        }
        Console.WriteLine("MATH-RS691-SPEED|tuples=3|allDirections=true|zeroInverseRefused=true|PASS");
    }

    [TestMethod]
    public void VelocityRelationsMatchAllThreeFrozenRows()
    {
        using var document = ReadFixture();
        var rows = Rows(document, "average-velocity");
        Assert.AreEqual(3, rows.Length);
        foreach (var row in rows)
        {
            var velocity = new Velocity(Rational(row, "left"));
            var time = new Duration(Rational(row, "right"));
            var displacement = new Displacement(Rational(row, "product"));
            Assert.AreEqual(velocity, ExactKinematics.AverageVelocity(displacement, time), Text(row, "id"));
            Assert.AreEqual(displacement, ExactKinematics.DisplacementFromVelocity(velocity, time), Text(row, "id"));
            if (velocity.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactKinematics.ElapsedTimeFromDisplacement(displacement, velocity));
            else
                Assert.AreEqual(time, ExactKinematics.ElapsedTimeFromDisplacement(displacement, velocity), Text(row, "id"));
        }
        Console.WriteLine("MATH-RS691-VELOCITY|tuples=3|signed=true|allDirections=true|zeroInverseRefused=true|PASS");
    }

    [TestMethod]
    public void AccelerationRelationsMatchBothFrozenRows()
    {
        using var document = ReadFixture();
        var rows = Rows(document, "average-acceleration");
        Assert.AreEqual(2, rows.Length);
        foreach (var row in rows)
        {
            var acceleration = new Acceleration(Rational(row, "left"));
            var time = new Duration(Rational(row, "right"));
            var change = new Velocity(Rational(row, "product"));
            Assert.AreEqual(acceleration, ExactKinematics.AverageAccelerationFromVelocityChange(change, time), Text(row, "id"));
            Assert.AreEqual(change, ExactKinematics.VelocityChange(acceleration, time), Text(row, "id"));
            if (acceleration.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactKinematics.ElapsedTimeFromVelocityChange(change, acceleration));
            else
                Assert.AreEqual(time, ExactKinematics.ElapsedTimeFromVelocityChange(change, acceleration), Text(row, "id"));
        }
        Console.WriteLine("MATH-RS691-ACCELERATION|tuples=2|signedChange=true|allDirections=true|zeroInverseRefused=true|PASS");
    }

    [TestMethod]
    public void AllSixFrozenKinematicsRefusalsAreExecutedAgainstTypedContracts()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("expectedRefusals").EnumerateArray()
            .Where(x => Text(x, "relation") is "average-speed" or "average-velocity" or "average-acceleration").ToArray();
        Assert.AreEqual(6, rows.Length);
        foreach (var row in rows)
        {
            var values = row.GetProperty("operands").EnumerateArray()
                .Select(x => ExactRational.ParseInvariant(x.GetString()!)).ToArray();
            Assert.AreEqual(2, values.Length);
            switch (Text(row, "id"))
            {
                case "zero-elapsed-time":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                        ExactKinematics.AverageSpeed(new Distance(values[0]), new Duration(values[1])));
                    break;
                case "negative-elapsed-time":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                        ExactKinematics.AverageVelocity(new Displacement(values[0]), new Duration(values[1])));
                    break;
                case "negative-distance":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                        ExactKinematics.AverageSpeed(new Distance(values[0]), new Duration(values[1])));
                    break;
                case "zero-speed-inverse-duration":
                    Assert.ThrowsExactly<DivideByZeroException>(() =>
                        ExactKinematics.ElapsedTimeFromDistance(new Distance(values[0]), new Speed(values[1])));
                    break;
                case "opposed-velocity-inverse-duration":
                    Assert.ThrowsExactly<ArgumentException>(() =>
                        ExactKinematics.ElapsedTimeFromDisplacement(new Displacement(values[0]), new Velocity(values[1])));
                    break;
                case "zero-acceleration-inverse-duration":
                    Assert.ThrowsExactly<DivideByZeroException>(() =>
                        ExactKinematics.ElapsedTimeFromVelocityChange(new Velocity(values[0]), new Acceleration(values[1])));
                    break;
                default:
                    throw new InvalidDataException("Unexpected refusal " + Text(row, "id"));
            }
        }
        Console.WriteLine("MATH-RS691-FROZEN-REFUSALS|actual=6|typedAdmissionOrLaw=true|PASS");
    }

    [TestMethod]
    public void AllDirectLawsRequirePositiveDurationIncludingTypedZero()
    {
        var duration = default(Duration);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactKinematics.AverageSpeed(default, duration));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactKinematics.PathDistance(default, duration));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactKinematics.AverageVelocity(default, duration));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactKinematics.DisplacementFromVelocity(default, duration));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactKinematics.AverageAccelerationFromVelocityChange(default, duration));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactKinematics.VelocityChange(default, duration));
        var elapsed = new Duration(new ExactRational(1, 8));
        Assert.AreEqual(default(Distance), ExactKinematics.PathDistance(default, elapsed));
        Assert.AreEqual(default(Displacement), ExactKinematics.DisplacementFromVelocity(default, elapsed));
        Assert.AreEqual(default(Velocity), ExactKinematics.VelocityChange(default, elapsed));
    }

    [TestMethod]
    public void DurationInversesRefuseZeroOrInconsistentInputsAndRetainSignedExactness()
    {
        var one = ExactRational.One;
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactKinematics.ElapsedTimeFromDistance(new Distance(one), default));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactKinematics.ElapsedTimeFromDisplacement(new Displacement(one), default));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactKinematics.ElapsedTimeFromVelocityChange(new Velocity(one), default));
        Assert.ThrowsExactly<ArgumentException>(() => ExactKinematics.ElapsedTimeFromDistance(default, new Speed(one)));
        Assert.ThrowsExactly<ArgumentException>(() => ExactKinematics.ElapsedTimeFromDisplacement(default, new Velocity(one)));
        Assert.ThrowsExactly<ArgumentException>(() => ExactKinematics.ElapsedTimeFromVelocityChange(default, new Acceleration(one)));
        Assert.ThrowsExactly<ArgumentException>(() => ExactKinematics.ElapsedTimeFromVelocityChange(
            new Velocity(new ExactRational(-2, 1)), new Acceleration(one)));
        Assert.AreEqual(new Duration(new ExactRational(3, 2)), ExactKinematics.ElapsedTimeFromDisplacement(
            new Displacement(new ExactRational(-3, 4)), new Velocity(new ExactRational(-1, 2))));
        Assert.AreEqual(new Duration(new ExactRational(5, 6)), ExactKinematics.ElapsedTimeFromVelocityChange(
            new Velocity(new ExactRational(-5, 9)), new Acceleration(new ExactRational(-2, 3))));
    }

    [TestMethod]
    public void ExactBudgetRefusesOperandsAndIntermediatesBeforeReturningAValue()
    {
        var one = ExactRational.One;
        var edge = new ExactRational(BigInteger.One << 4095, BigInteger.One);
        var oversized = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        var tinyOversized = new ExactRational(BigInteger.One, BigInteger.One << 4096);
        Assert.AreEqual(new Speed(edge), ExactKinematics.AverageSpeed(new Distance(edge), new Duration(one)));
        Assert.AreEqual(new Distance(edge), ExactKinematics.PathDistance(new Speed(edge), new Duration(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactKinematics.AverageSpeed(new Distance(oversized), new Duration(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactKinematics.AverageVelocity(default, new Duration(oversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactKinematics.AverageSpeed(default, new Duration(tinyOversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactKinematics.PathDistance(new Speed(edge), new Duration(new ExactRational(2, 1))));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactKinematics.AverageSpeed(new Distance(edge), new Duration(new ExactRational(1, 2))));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactKinematics.PathDistance(default, new Duration(oversized)));
        Console.WriteLine("MATH-RS691-BUDGET|bits=4096|operandAndIntermediateRefusals=true|zeroDoesNotBypassBudget=true|PASS");
    }

    [TestMethod]
    public void CompiledFacadeHasExactlyNineTypedSignaturesAndInternalArithmetic()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var facade = typeof(ExactKinematics);
        Assert.IsTrue(facade.IsPublic && facade.IsAbstract && facade.IsSealed);
        Assert.AreEqual(9, facade.GetMethods(flags).Length);
        (string Name, Type Result, Type Left, Type Right)[] shapes =
        [
            ("AverageSpeed", typeof(Speed), typeof(Distance), typeof(Duration)),
            ("PathDistance", typeof(Distance), typeof(Speed), typeof(Duration)),
            ("ElapsedTimeFromDistance", typeof(Duration), typeof(Distance), typeof(Speed)),
            ("AverageVelocity", typeof(Velocity), typeof(Displacement), typeof(Duration)),
            ("DisplacementFromVelocity", typeof(Displacement), typeof(Velocity), typeof(Duration)),
            ("ElapsedTimeFromDisplacement", typeof(Duration), typeof(Displacement), typeof(Velocity)),
            ("AverageAccelerationFromVelocityChange", typeof(Acceleration), typeof(Velocity), typeof(Duration)),
            ("VelocityChange", typeof(Velocity), typeof(Acceleration), typeof(Duration)),
            ("ElapsedTimeFromVelocityChange", typeof(Duration), typeof(Velocity), typeof(Acceleration))
        ];
        foreach (var (name, result, left, right) in shapes)
        {
            var method = facade.GetMethod(name, flags, null, new[] { left, right }, null);
            Assert.IsNotNull(method, name);
            Assert.AreEqual(result, method.ReturnType, name);
            Assert.IsFalse(method.IsGenericMethod, name);
        }
        var helper = facade.Assembly.GetType("Dw.Tools.Math.Scientific.ExactPhysicalLawArithmetic", throwOnError: true)!;
        Assert.IsFalse(helper.IsPublic);
        Assert.IsFalse(facade.Assembly.GetExportedTypes().Contains(helper));
        Console.WriteLine("MATH-RS691-KINEMATICS-API|methods=9|helperInternal=true|PASS");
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
