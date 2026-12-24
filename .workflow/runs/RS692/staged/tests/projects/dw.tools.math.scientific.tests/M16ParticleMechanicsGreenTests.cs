using System.Numerics;
using System.Reflection;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16ParticleMechanicsGreenTests
{
    private const string OraclePath = "docs/planning/evidence/m16-mechanics-reference-oracles-rs689.json";

    [TestMethod]
    public void NewtonForceMatchesAllThreeFrozenRowsInAllAdmissibleDirections()
    {
        using var document = ReadFixture();
        var rows = Rows(document, "newton-force");
        Assert.AreEqual(3, rows.Length);
        foreach (var row in rows)
        {
            var mass = new Mass(Rational(row, "left"));
            var acceleration = new Acceleration(Rational(row, "right"));
            var force = new Force(Rational(row, "product"));
            Assert.AreEqual(force, ExactParticleMechanics.NetForce(mass, acceleration), Text(row, "id"));
            Assert.AreEqual(acceleration, ExactParticleMechanics.AccelerationFromNetForce(force, mass), Text(row, "id"));
            if (acceleration.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactParticleMechanics.MassFromNetForce(force, acceleration));
            else
                Assert.AreEqual(mass, ExactParticleMechanics.MassFromNetForce(force, acceleration), Text(row, "id"));
        }
        Console.WriteLine("MATH-RS692-FORCE|tuples=3|allDirections=true|PASS");
    }

    [TestMethod]
    public void MomentumMatchesBothFrozenRowsInAllAdmissibleDirections()
    {
        using var document = ReadFixture();
        var rows = Rows(document, "momentum");
        Assert.AreEqual(2, rows.Length);
        foreach (var row in rows)
        {
            var mass = new Mass(Rational(row, "left"));
            var velocity = new Velocity(Rational(row, "right"));
            var momentum = new Momentum(Rational(row, "product"));
            Assert.AreEqual(momentum, ExactParticleMechanics.LinearMomentum(mass, velocity), Text(row, "id"));
            Assert.AreEqual(velocity, ExactParticleMechanics.VelocityFromMomentum(momentum, mass), Text(row, "id"));
            if (velocity.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactParticleMechanics.MassFromMomentum(momentum, velocity));
            else
                Assert.AreEqual(mass, ExactParticleMechanics.MassFromMomentum(momentum, velocity), Text(row, "id"));
        }
        Console.WriteLine("MATH-RS692-MOMENTUM|tuples=2|allDirections=true|PASS");
    }

    [TestMethod]
    public void AllFourFrozenKineticCasesUseExactPrincipalRootsAndPositiveMass()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("kineticEnergy").GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(4, rows.Length);
        foreach (var row in rows)
        {
            var mass = new Mass(Rational(row, "mass"));
            var energy = new Energy(Rational(row, "energy"));
            var rationalSpeed = row.GetProperty("rationalSpeed");
            var success = ExactParticleMechanics.TryGetSpeedFromKineticEnergy(energy, mass, out var speed);
            if (rationalSpeed.ValueKind == JsonValueKind.Null)
            {
                Assert.IsFalse(success, Text(row, "id"));
                Assert.AreEqual(default(Speed), speed);
                continue;
            }
            Assert.IsTrue(success, Text(row, "id"));
            var expected = new Speed(Rational(row, "rationalSpeed"));
            Assert.AreEqual(expected, speed, Text(row, "id"));
            Assert.AreEqual(energy, ExactParticleMechanics.KineticEnergy(mass, expected), Text(row, "id"));
            if (expected.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactParticleMechanics.MassFromKineticEnergy(energy, expected));
            else
                Assert.AreEqual(mass, ExactParticleMechanics.MassFromKineticEnergy(energy, expected), Text(row, "id"));
        }
        Console.WriteLine("MATH-RS692-KINETIC|cases=4|rational=3|nonrational=1|PASS");
    }

    [TestMethod]
    public void AllSixFrozenParticleRefusalsAreExecuted()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("expectedRefusals").EnumerateArray()
            .Where(x => Text(x, "relation") is "newton-force" or "momentum" or "kinetic-energy").ToArray();
        Assert.AreEqual(6, rows.Length);
        foreach (var row in rows)
        {
            var values = row.GetProperty("operands").EnumerateArray()
                .Select(x => ExactRational.ParseInvariant(x.GetString()!)).ToArray();
            Assert.AreEqual(2, values.Length);
            switch (Text(row, "id"))
            {
                case "zero-mass-force":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                        ExactParticleMechanics.AccelerationFromNetForce(new Force(values[0]), new Mass(values[1])));
                    break;
                case "negative-derived-mass":
                    Assert.ThrowsExactly<ArgumentException>(() =>
                        ExactParticleMechanics.MassFromNetForce(new Force(values[0]), new Acceleration(values[1])));
                    break;
                case "zero-velocity-mass-inverse":
                    Assert.ThrowsExactly<DivideByZeroException>(() =>
                        ExactParticleMechanics.MassFromMomentum(new Momentum(values[0]), new Velocity(values[1])));
                    break;
                case "negative-kinetic-energy":
                case "zero-mass-kinetic-inverse":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                        ExactParticleMechanics.TryGetSpeedFromKineticEnergy(new Energy(values[0]), new Mass(values[1]), out _));
                    break;
                case "nonrational-kinetic-inverse":
                    Assert.IsFalse(ExactParticleMechanics.TryGetSpeedFromKineticEnergy(new Energy(values[0]), new Mass(values[1]), out var refused));
                    Assert.AreEqual(default(Speed), refused);
                    break;
                default:
                    throw new InvalidDataException("Unexpected refusal " + Text(row, "id"));
            }
        }
        Console.WriteLine("MATH-RS692-PARTICLE-FROZEN-REFUSALS|actual=6|PASS");
    }

    [TestMethod]
    public void KnownMassMustBePositiveAndSignedZeroResultsAreAllowed()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactParticleMechanics.NetForce(default, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactParticleMechanics.AccelerationFromNetForce(default, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactParticleMechanics.LinearMomentum(default, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactParticleMechanics.VelocityFromMomentum(default, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactParticleMechanics.KineticEnergy(default, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactParticleMechanics.TryGetSpeedFromKineticEnergy(default, default, out _));
        var mass = new Mass(new ExactRational(3, 2));
        Assert.AreEqual(default(Force), ExactParticleMechanics.NetForce(mass, default));
        Assert.AreEqual(default(Acceleration), ExactParticleMechanics.AccelerationFromNetForce(default, mass));
        Assert.AreEqual(default(Momentum), ExactParticleMechanics.LinearMomentum(mass, default));
        Assert.AreEqual(default(Velocity), ExactParticleMechanics.VelocityFromMomentum(default, mass));
        Assert.AreEqual(default(Energy), ExactParticleMechanics.KineticEnergy(mass, default));
    }

    [TestMethod]
    public void IndependentMassInverseAndNonpositiveOrUnderdeterminedCases()
    {
        var one = ExactRational.One;
        Assert.AreEqual(new Mass(new ExactRational(7, 3)), ExactParticleMechanics.MassFromNetForce(
            new Force(new ExactRational(-7, 6)), new Acceleration(new ExactRational(-1, 2))));
        Assert.AreEqual(new Mass(new ExactRational(5, 6)), ExactParticleMechanics.MassFromMomentum(
            new Momentum(new ExactRational(-5, 12)), new Velocity(new ExactRational(-1, 2))));
        Assert.AreEqual(new Mass(new ExactRational(7, 3)), ExactParticleMechanics.MassFromKineticEnergy(
            new Energy(new ExactRational(21, 8)), new Speed(new ExactRational(3, 2))));
        Assert.ThrowsExactly<ArgumentException>(() => ExactParticleMechanics.MassFromNetForce(default, new Acceleration(one)));
        Assert.ThrowsExactly<ArgumentException>(() => ExactParticleMechanics.MassFromMomentum(default, new Velocity(one)));
        Assert.ThrowsExactly<ArgumentException>(() => ExactParticleMechanics.MassFromMomentum(new Momentum(one), new Velocity(new ExactRational(-1, 1))));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactParticleMechanics.MassFromNetForce(new Force(one), default));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactParticleMechanics.MassFromMomentum(new Momentum(one), default));
        Assert.ThrowsExactly<ArgumentException>(() => ExactParticleMechanics.MassFromKineticEnergy(default, new Speed(one)));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactParticleMechanics.MassFromKineticEnergy(new Energy(one), default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactParticleMechanics.MassFromKineticEnergy(
            new Energy(new ExactRational(-1, 1)), new Speed(one)));
    }

    [TestMethod]
    public void BudgetAppliesToAllParticleLawFamiliesAndZeroDoesNotBypassAdmission()
    {
        var one = ExactRational.One;
        var edge = new ExactRational(BigInteger.One << 4095, BigInteger.One);
        var oversized = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        var tinyOversized = new ExactRational(BigInteger.One, BigInteger.One << 4096);
        Assert.AreEqual(new Force(edge), ExactParticleMechanics.NetForce(new Mass(edge), new Acceleration(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactParticleMechanics.NetForce(new Mass(edge), new Acceleration(new ExactRational(2, 1))));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactParticleMechanics.LinearMomentum(new Mass(oversized), default));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactParticleMechanics.AccelerationFromNetForce(default, new Mass(tinyOversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactParticleMechanics.KineticEnergy(new Mass(one), new Speed(edge)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactParticleMechanics.KineticEnergy(new Mass(oversized), default));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactParticleMechanics.TryGetSpeedFromKineticEnergy(new Energy(edge), new Mass(one), out _));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactParticleMechanics.TryGetSpeedFromKineticEnergy(default, new Mass(oversized), out _));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactParticleMechanics.MassFromKineticEnergy(new Energy(one), new Speed(edge)));
        Console.WriteLine("MATH-RS692-PARTICLE-BUDGET|bits=4096|operandAndIntermediateRefusals=true|PASS");
    }

    [TestMethod]
    public void CompiledFacadeHasExactlyNineTypedSignaturesIncludingOutSpeed()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var facade = typeof(ExactParticleMechanics);
        Assert.IsTrue(facade.IsPublic && facade.IsAbstract && facade.IsSealed);
        Assert.AreEqual(9, facade.GetMethods(flags).Length);
        (string Name, Type Result, Type[] Arguments)[] shapes =
        [
            ("NetForce", typeof(Force), [typeof(Mass), typeof(Acceleration)]),
            ("AccelerationFromNetForce", typeof(Acceleration), [typeof(Force), typeof(Mass)]),
            ("MassFromNetForce", typeof(Mass), [typeof(Force), typeof(Acceleration)]),
            ("LinearMomentum", typeof(Momentum), [typeof(Mass), typeof(Velocity)]),
            ("VelocityFromMomentum", typeof(Velocity), [typeof(Momentum), typeof(Mass)]),
            ("MassFromMomentum", typeof(Mass), [typeof(Momentum), typeof(Velocity)]),
            ("KineticEnergy", typeof(Energy), [typeof(Mass), typeof(Speed)]),
            ("TryGetSpeedFromKineticEnergy", typeof(bool), [typeof(Energy), typeof(Mass), typeof(Speed).MakeByRefType()]),
            ("MassFromKineticEnergy", typeof(Mass), [typeof(Energy), typeof(Speed)])
        ];
        foreach (var (name, result, arguments) in shapes)
        {
            var method = facade.GetMethod(name, flags, null, arguments, null);
            Assert.IsNotNull(method, name);
            Assert.AreEqual(result, method.ReturnType, name);
            Assert.IsFalse(method.IsGenericMethod, name);
            if (name == "TryGetSpeedFromKineticEnergy")
                Assert.IsTrue(method.GetParameters()[2].IsOut);
        }
        Console.WriteLine("MATH-RS692-PARTICLE-API|methods=9|outSpeed=true|PASS");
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
