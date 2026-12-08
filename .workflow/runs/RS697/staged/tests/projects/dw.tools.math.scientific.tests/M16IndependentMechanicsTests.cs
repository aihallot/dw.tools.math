using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16IndependentMechanicsTests
{
    private const BindingFlags DeclaredPublic =
        BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
    private const string DispositionPath = "docs/discovery/qualification/m16-mechanics-api-disposition-rs696.json";
    private static readonly Type[] NominalTypes =
    [
        typeof(Distance),
        typeof(Displacement),
        typeof(Duration),
        typeof(Speed),
        typeof(Velocity),
        typeof(Acceleration),
        typeof(Mass),
        typeof(Force),
        typeof(Momentum),
        typeof(Area),
        typeof(Volume),
        typeof(Pressure),
        typeof(MassDensity),
        typeof(VolumetricFlowRate),
        typeof(DynamicViscosity),
        typeof(ShearRate),
        typeof(ShearStress)
    ];

    [TestMethod]
    public void CompiledSeventeenNominalRecordsHaveExactlyTheAdmittedShapes()
    {
        foreach (var type in NominalTypes)
        {
            Assert.IsTrue(type.IsPublic && type.IsValueType && type.IsSealed && !type.IsGenericType, type.Name);
            Assert.IsTrue(type.IsDefined(typeof(IsReadOnlyAttribute), inherit: false), type.Name);
            Assert.IsTrue(typeof(IEquatable<>).MakeGenericType(type).IsAssignableFrom(type), type.Name);
            Shape(type, 1, 9, 1, false);
            Assert.IsNotNull(type.GetConstructor(DeclaredPublic, null, new[] { typeof(ExactRational) }, null), type.Name);
            var property = type.GetProperty("BaseValue", DeclaredPublic);
            Assert.IsNotNull(property, type.Name);
            Assert.AreEqual(typeof(ExactRational), property.PropertyType, type.Name);
            Assert.IsNull(property.SetMethod, type.Name);
            Assert.AreEqual(0, property.GetIndexParameters().Length, type.Name);
            Method(type, "get_BaseValue", typeof(ExactRational), false);
            Method(type, "ToQuantity", typeof(Quantity), false);
            Method(type, "FromQuantity", type, true, typeof(Quantity), typeof(string), typeof(string));
            Method(type, "Equals", typeof(bool), false, typeof(object));
            Method(type, "Equals", typeof(bool), false, type);
            Method(type, "GetHashCode", typeof(int), false);
            Method(type, "ToString", typeof(string), false);
            Method(type, "op_Equality", typeof(bool), true, type, type);
            Method(type, "op_Inequality", typeof(bool), true, type, type);
            var zero = Activator.CreateInstance(type);
            Assert.IsNotNull(zero, type.Name);
            Assert.AreEqual(ExactRational.Zero, (ExactRational)property.GetValue(zero)!, type.Name);
        }
        Console.WriteLine("MATH-RS697-NOMINAL-SHAPES|records=17|methodsPerRecord=9|defaultZeros=true|PASS");
    }

    [TestMethod]
    public void CompiledFourFacadesHaveExactlyThirtyEightTypedLawSignatures()
    {
        Shape(typeof(ExactKinematics), 0, 9, 0, true);
        Method(typeof(ExactKinematics), "AverageSpeed", typeof(Speed), true, typeof(Distance), typeof(Duration));
        Method(typeof(ExactKinematics), "PathDistance", typeof(Distance), true, typeof(Speed), typeof(Duration));
        Method(typeof(ExactKinematics), "ElapsedTimeFromDistance", typeof(Duration), true, typeof(Distance), typeof(Speed));
        Method(typeof(ExactKinematics), "AverageVelocity", typeof(Velocity), true, typeof(Displacement), typeof(Duration));
        Method(typeof(ExactKinematics), "DisplacementFromVelocity", typeof(Displacement), true, typeof(Velocity), typeof(Duration));
        Method(typeof(ExactKinematics), "ElapsedTimeFromDisplacement", typeof(Duration), true, typeof(Displacement), typeof(Velocity));
        Method(typeof(ExactKinematics), "AverageAccelerationFromVelocityChange", typeof(Acceleration), true, typeof(Velocity), typeof(Duration));
        Method(typeof(ExactKinematics), "VelocityChange", typeof(Velocity), true, typeof(Acceleration), typeof(Duration));
        Method(typeof(ExactKinematics), "ElapsedTimeFromVelocityChange", typeof(Duration), true, typeof(Velocity), typeof(Acceleration));

        Shape(typeof(ExactParticleMechanics), 0, 9, 0, true);
        Method(typeof(ExactParticleMechanics), "NetForce", typeof(Force), true, typeof(Mass), typeof(Acceleration));
        Method(typeof(ExactParticleMechanics), "AccelerationFromNetForce", typeof(Acceleration), true, typeof(Force), typeof(Mass));
        Method(typeof(ExactParticleMechanics), "MassFromNetForce", typeof(Mass), true, typeof(Force), typeof(Acceleration));
        Method(typeof(ExactParticleMechanics), "LinearMomentum", typeof(Momentum), true, typeof(Mass), typeof(Velocity));
        Method(typeof(ExactParticleMechanics), "VelocityFromMomentum", typeof(Velocity), true, typeof(Momentum), typeof(Mass));
        Method(typeof(ExactParticleMechanics), "MassFromMomentum", typeof(Mass), true, typeof(Momentum), typeof(Velocity));
        Method(typeof(ExactParticleMechanics), "KineticEnergy", typeof(Energy), true, typeof(Mass), typeof(Speed));
        Method(typeof(ExactParticleMechanics), "TryGetSpeedFromKineticEnergy", typeof(bool), true, typeof(Energy), typeof(Mass), typeof(Speed).MakeByRefType());
        Method(typeof(ExactParticleMechanics), "MassFromKineticEnergy", typeof(Mass), true, typeof(Energy), typeof(Speed));

        Shape(typeof(ExactFluidRelations), 0, 12, 0, true);
        Method(typeof(ExactFluidRelations), "NormalPressure", typeof(Pressure), true, typeof(Force), typeof(Area));
        Method(typeof(ExactFluidRelations), "NormalForceMagnitude", typeof(Force), true, typeof(Pressure), typeof(Area));
        Method(typeof(ExactFluidRelations), "AreaFromNormalPressure", typeof(Area), true, typeof(Force), typeof(Pressure));
        Method(typeof(ExactFluidRelations), "MeanMassDensity", typeof(MassDensity), true, typeof(Mass), typeof(Volume));
        Method(typeof(ExactFluidRelations), "MassFromDensity", typeof(Mass), true, typeof(MassDensity), typeof(Volume));
        Method(typeof(ExactFluidRelations), "VolumeFromDensity", typeof(Volume), true, typeof(Mass), typeof(MassDensity));
        Method(typeof(ExactFluidRelations), "AverageVolumetricFlow", typeof(VolumetricFlowRate), true, typeof(Volume), typeof(Duration));
        Method(typeof(ExactFluidRelations), "TransportedVolume", typeof(Volume), true, typeof(VolumetricFlowRate), typeof(Duration));
        Method(typeof(ExactFluidRelations), "ElapsedTimeFromVolumeFlow", typeof(Duration), true, typeof(Volume), typeof(VolumetricFlowRate));
        Method(typeof(ExactFluidRelations), "CrossSectionFlow", typeof(VolumetricFlowRate), true, typeof(Area), typeof(Speed));
        Method(typeof(ExactFluidRelations), "MeanNormalSpeed", typeof(Speed), true, typeof(VolumetricFlowRate), typeof(Area));
        Method(typeof(ExactFluidRelations), "AreaFromCrossSectionFlow", typeof(Area), true, typeof(VolumetricFlowRate), typeof(Speed));

        Shape(typeof(ExactNewtonianShear), 0, 8, 0, true);
        Method(typeof(ExactNewtonianShear), "ShearRateFromPlateMotion", typeof(ShearRate), true, typeof(Speed), typeof(Distance));
        Method(typeof(ExactNewtonianShear), "PlateSpeed", typeof(Speed), true, typeof(ShearRate), typeof(Distance));
        Method(typeof(ExactNewtonianShear), "GapFromPlateMotion", typeof(Distance), true, typeof(Speed), typeof(ShearRate));
        Method(typeof(ExactNewtonianShear), "StressFromShearRate", typeof(ShearStress), true, typeof(DynamicViscosity), typeof(ShearRate));
        Method(typeof(ExactNewtonianShear), "ShearRateFromStress", typeof(ShearRate), true, typeof(ShearStress), typeof(DynamicViscosity));
        Method(typeof(ExactNewtonianShear), "ViscosityFromStress", typeof(DynamicViscosity), true, typeof(ShearStress), typeof(ShearRate));
        Method(typeof(ExactNewtonianShear), "PlateForceMagnitude", typeof(Force), true, typeof(ShearStress), typeof(Area));
        Method(typeof(ExactNewtonianShear), "ShearStressFromPlateForce", typeof(ShearStress), true, typeof(Force), typeof(Area));
        var inverse = typeof(ExactParticleMechanics).GetMethod("TryGetSpeedFromKineticEnergy", DeclaredPublic);
        Assert.IsNotNull(inverse);
        Assert.IsTrue(inverse.GetParameters()[2].IsOut);
        var scientific = typeof(ExactKinematics).Assembly;
        var helper = scientific.GetType("Dw.Tools.Math.Scientific.ExactPhysicalLawArithmetic", throwOnError: true)!;
        Assert.IsFalse(helper.IsVisible);
        Assert.IsFalse(scientific.GetExportedTypes().Contains(helper));
        Console.WriteLine("MATH-RS697-LAW-SHAPES|facades=4|laws=38|internalHelper=true|PASS");
    }

    [TestMethod]
    public void IndependentLiteralKinematicsControlsCoverAllNineDirections()
    {
        var time = new Duration(R(5, 2));
        var distance = new Distance(R(35, 4));
        var speed = new Speed(R(7, 2));
        var displacement = new Displacement(R(-15, 4));
        var velocity = new Velocity(R(-3, 2));
        var change = new Velocity(R(-25, 4));
        var acceleration = new Acceleration(R(-5, 2));
        Assert.AreEqual(speed, ExactKinematics.AverageSpeed(distance, time));
        Assert.AreEqual(distance, ExactKinematics.PathDistance(speed, time));
        Assert.AreEqual(time, ExactKinematics.ElapsedTimeFromDistance(distance, speed));
        Assert.AreEqual(velocity, ExactKinematics.AverageVelocity(displacement, time));
        Assert.AreEqual(displacement, ExactKinematics.DisplacementFromVelocity(velocity, time));
        Assert.AreEqual(time, ExactKinematics.ElapsedTimeFromDisplacement(displacement, velocity));
        Assert.AreEqual(acceleration, ExactKinematics.AverageAccelerationFromVelocityChange(change, time));
        Assert.AreEqual(change, ExactKinematics.VelocityChange(acceleration, time));
        Assert.AreEqual(time, ExactKinematics.ElapsedTimeFromVelocityChange(change, acceleration));
        Console.WriteLine("MATH-RS697-KINEMATICS|directions=9|PASS");
    }

    [TestMethod]
    public void IndependentLiteralParticleControlsCoverAllNineDirections()
    {
        var mass = new Mass(R(9, 2));
        var acceleration = new Acceleration(R(-4, 3));
        var force = new Force(R(-6));
        var velocity = new Velocity(R(-7, 3));
        var momentum = new Momentum(R(-21, 2));
        var speed = new Speed(R(2, 3));
        var energy = new Energy(R(1));
        Assert.AreEqual(force, ExactParticleMechanics.NetForce(mass, acceleration));
        Assert.AreEqual(acceleration, ExactParticleMechanics.AccelerationFromNetForce(force, mass));
        Assert.AreEqual(mass, ExactParticleMechanics.MassFromNetForce(force, acceleration));
        Assert.AreEqual(momentum, ExactParticleMechanics.LinearMomentum(mass, velocity));
        Assert.AreEqual(velocity, ExactParticleMechanics.VelocityFromMomentum(momentum, mass));
        Assert.AreEqual(mass, ExactParticleMechanics.MassFromMomentum(momentum, velocity));
        Assert.AreEqual(energy, ExactParticleMechanics.KineticEnergy(mass, speed));
        Assert.IsTrue(ExactParticleMechanics.TryGetSpeedFromKineticEnergy(energy, mass, out var actualSpeed));
        Assert.AreEqual(speed, actualSpeed);
        Assert.AreEqual(mass, ExactParticleMechanics.MassFromKineticEnergy(energy, speed));
        Assert.IsFalse(ExactParticleMechanics.TryGetSpeedFromKineticEnergy(new Energy(R(3)), mass, out var irrational));
        Assert.AreEqual(default(Speed), irrational);
        Console.WriteLine("MATH-RS697-PARTICLE|directions=9|nonrationalRefusal=true|PASS");
    }

    [TestMethod]
    public void IndependentLiteralFluidControlsCoverAllTwelveDirections()
    {
        var force = new Force(R(77, 12));
        var area = new Area(R(7, 3));
        var pressure = new Pressure(R(11, 4));
        var volume = new Volume(R(21, 5));
        var mass = new Mass(R(33, 5));
        var density = new MassDensity(R(11, 7));
        var time = new Duration(R(14, 3));
        var flow = new VolumetricFlowRate(R(9, 10));
        var normalSpeed = new Speed(R(27, 70));
        Assert.AreEqual(pressure, ExactFluidRelations.NormalPressure(force, area));
        Assert.AreEqual(force, ExactFluidRelations.NormalForceMagnitude(pressure, area));
        Assert.AreEqual(area, ExactFluidRelations.AreaFromNormalPressure(force, pressure));
        Assert.AreEqual(density, ExactFluidRelations.MeanMassDensity(mass, volume));
        Assert.AreEqual(mass, ExactFluidRelations.MassFromDensity(density, volume));
        Assert.AreEqual(volume, ExactFluidRelations.VolumeFromDensity(mass, density));
        Assert.AreEqual(flow, ExactFluidRelations.AverageVolumetricFlow(volume, time));
        Assert.AreEqual(volume, ExactFluidRelations.TransportedVolume(flow, time));
        Assert.AreEqual(time, ExactFluidRelations.ElapsedTimeFromVolumeFlow(volume, flow));
        Assert.AreEqual(flow, ExactFluidRelations.CrossSectionFlow(area, normalSpeed));
        Assert.AreEqual(normalSpeed, ExactFluidRelations.MeanNormalSpeed(flow, area));
        Assert.AreEqual(area, ExactFluidRelations.AreaFromCrossSectionFlow(flow, normalSpeed));
        Console.WriteLine("MATH-RS697-FLUIDS|directions=12|PASS");
    }

    [TestMethod]
    public void IndependentLiteralParallelPlateControlsCoverAllEightDirections()
    {
        var speed = new Speed(R(9, 5));
        var gap = new Distance(R(3, 7));
        var rate = new ShearRate(R(21, 5));
        var viscosity = new DynamicViscosity(R(5, 6));
        var stress = new ShearStress(R(7, 2));
        var area = new Area(R(4, 9));
        var force = new Force(R(14, 9));
        Assert.AreEqual(rate, ExactNewtonianShear.ShearRateFromPlateMotion(speed, gap));
        Assert.AreEqual(speed, ExactNewtonianShear.PlateSpeed(rate, gap));
        Assert.AreEqual(gap, ExactNewtonianShear.GapFromPlateMotion(speed, rate));
        Assert.AreEqual(stress, ExactNewtonianShear.StressFromShearRate(viscosity, rate));
        Assert.AreEqual(rate, ExactNewtonianShear.ShearRateFromStress(stress, viscosity));
        Assert.AreEqual(viscosity, ExactNewtonianShear.ViscosityFromStress(stress, rate));
        Assert.AreEqual(force, ExactNewtonianShear.PlateForceMagnitude(stress, area));
        Assert.AreEqual(stress, ExactNewtonianShear.ShearStressFromPlateForce(force, area));
        Console.WriteLine("MATH-RS697-SHEAR|directions=8|PASS");
    }

    [TestMethod]
    public void IndependentDomainKindAndResourceControlsPreserveRefusals()
    {
        Assert.AreEqual(default(Speed), ExactKinematics.AverageSpeed(default, new Duration(R(2))));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactKinematics.AverageSpeed(new Distance(R(1)), default));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactKinematics.ElapsedTimeFromDistance(default, default));
        Assert.ThrowsExactly<ArgumentException>(() => ExactKinematics.ElapsedTimeFromDisplacement(new Displacement(R(-3)), new Velocity(R(2))));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactParticleMechanics.NetForce(default, new Acceleration(R(4))));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactParticleMechanics.TryGetSpeedFromKineticEnergy(new Energy(R(-1)), new Mass(R(3)), out _));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactFluidRelations.NormalPressure(new Force(R(-2)), new Area(R(3))));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactFluidRelations.MeanMassDensity(new Mass(R(2)), default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactNewtonianShear.StressFromShearRate(default, new ShearRate(R(2))));
        Assert.ThrowsExactly<ArgumentException>(() => ExactNewtonianShear.ViscosityFromStress(default, new ShearRate(R(2))));
        var pressure = new Pressure(R(11, 7));
        Assert.ThrowsExactly<ArgumentException>(() => ShearStress.FromQuantity(pressure.ToQuantity(), "pressure", "independent fixture"));
        var frequency = new Frequency(R(13, 5));
        Assert.ThrowsExactly<ArgumentException>(() => ShearRate.FromQuantity(frequency.ToQuantity(), "frequency", "independent fixture"));
        var large = new ExactRational(BigInteger.One << 4095, BigInteger.One);
        Assert.AreEqual(new Distance(large), ExactKinematics.PathDistance(new Speed(large), new Duration(R(1))));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactKinematics.PathDistance(new Speed(large), new Duration(R(2))));
        var oversized = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        Assert.ThrowsExactly<ArithmeticException>(() => ExactKinematics.AverageSpeed(new Distance(R(1)), new Duration(oversized)));
        Console.WriteLine("MATH-RS697-BOUNDARIES|signedDomains=true|contrastKinds=true|budget=true|PASS");
    }

    [TestMethod]
    public void RetainedDispositionAndActualCompilerReceiptAgreeWithCompiledTypes()
    {
        var root = FindRepository();
        using var ledger = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, DispositionPath)));
        var entries = ledger.RootElement.GetProperty("entries").EnumerateArray().ToArray();
        Assert.AreEqual(21, entries.Length);
        var expected = NominalTypes.Concat(new[] { typeof(ExactKinematics), typeof(ExactParticleMechanics),
            typeof(ExactFluidRelations), typeof(ExactNewtonianShear) }).ToDictionary(t => t.FullName!, StringComparer.Ordinal);
        CollectionAssert.AreEquivalent(expected.Keys.ToArray(), entries.Select(e => e.GetProperty("type").GetString()!).ToArray());
        foreach (var entry in entries)
        {
            var type = expected[entry.GetProperty("type").GetString()!];
            Assert.AreEqual(type.Assembly.GetName().Name, entry.GetProperty("assembly").GetString());
            Assert.AreEqual("Documented", entry.GetProperty("exposure").GetString());
            Assert.IsFalse(entry.GetProperty("agentCallable").GetBoolean());
            Assert.IsFalse(entry.GetProperty("brokerReady").GetBoolean());
        }
        Assert.IsFalse(ledger.RootElement.GetProperty("completeApiAccounting").GetBoolean());
        Assert.IsFalse(ledger.RootElement.GetProperty("publication").GetBoolean());
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, ".aura/workflow/reports/RS695/attempt-001.json")));
        var report = receipt.RootElement;
        Assert.AreEqual("succeeded", report.GetProperty("outcome").GetString());
        Assert.AreEqual(0, report.GetProperty("boundaryViolations").GetArrayLength());
        var validation = report.GetProperty("validations")[0];
        Assert.AreEqual("math-rs695-actual-mechanics-compiler-contracts", validation.GetProperty("Id").GetString());
        Assert.AreEqual(0, validation.GetProperty("ExitCode").GetInt32());
        var markers = validation.GetProperty("StandardOutput").GetString()!.Split('\n').Select(x => x.Trim()).ToHashSet(StringComparer.Ordinal);
        string[] positives = ["speed", "velocity", "acceleration", "particle", "kinetic", "pressure-density", "volumetric-flow", "shear", "explicit-bridge-defaults"];
        foreach (var id in positives)
            Assert.IsTrue(markers.Contains("MATH-RS695-MECHANICS-POSITIVE|" + id + "|PASS"), id);
        string[] negatives = [
            "distance-displacement|diagnostics=CS0029", "speed-velocity|diagnostics=CS0029",
            "stress-pressure|diagnostics=CS0029", "rate-frequency|diagnostics=CS0029",
            "energy-speed|diagnostics=CS0029", "implicit-dynamic-to-mass|diagnostics=CS0029",
            "implicit-pressure-to-dynamic|diagnostics=CS0029", "implicit-double-to-speed|diagnostics=CS0029",
            "distance-displacement-add|diagnostics=CS0019", "pressure-stress-add|diagnostics=CS0019",
            "mass-acceleration-product|diagnostics=CS0019", "signed-velocity-as-speed|diagnostics=CS1503",
            "pressure-as-shear|diagnostics=CS1503", "frequency-as-shear-rate|diagnostics=CS1503"];
        foreach (var entry in negatives)
            Assert.IsTrue(markers.Contains("MATH-RS695-CASE|id=" + entry + "|PASS"), entry);
        var compiler = ledger.RootElement.GetProperty("compilerReceipt");
        foreach (var item in compiler.GetProperty("assemblyHashes").EnumerateArray())
            Assert.IsTrue(markers.Contains("MATH-RS695-ASSEMBLY|name=" + item.GetProperty("assembly").GetString() +
                "|sha256=" + item.GetProperty("sha256").GetString() + "|PASS"));
        Assert.IsTrue(markers.Any(x => x.StartsWith("MATH-RS695-COMPILER|positive=9|compileNegatives=14|actualAssemblies=2|sourceLocks=2|consumerLock=1|sourceUnchanged=true|reportSha256=" +
            compiler.GetProperty("reportSha256").GetString() + "|artifact=", StringComparison.Ordinal) && x.EndsWith("|PASS", StringComparison.Ordinal)));
        Console.WriteLine("MATH-RS697-RETAINED-EVIDENCE|documented=21|compilerPositive=9|compilerNegative=14|PASS");
    }

    private static ExactRational R(int numerator, int denominator = 1) => new(numerator, denominator);

    private static void Shape(Type type, int properties, int methods, int constructors, bool isStatic)
    {
        Assert.IsTrue(type.IsPublic && type.IsSealed && !type.IsGenericType, type.Name);
        Assert.AreEqual(isStatic, type.IsAbstract, type.Name);
        Assert.AreEqual(properties, type.GetProperties(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(methods, type.GetMethods(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(constructors, type.GetConstructors(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetFields(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetEvents(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetNestedTypes(BindingFlags.Public).Length, type.Name);
    }

    private static void Method(Type type, string name, Type result, bool isStatic, params Type[] parameterTypes)
    {
        var method = type.GetMethod(name, DeclaredPublic, null, parameterTypes, null);
        Assert.IsNotNull(method, type.Name + "." + name);
        Assert.AreEqual(result, method.ReturnType, name);
        Assert.AreEqual(isStatic, method.IsStatic, name);
        Assert.IsFalse(method.IsGenericMethod, name);
    }

    private static string FindRepository()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "global.json")) &&
                File.Exists(Path.Combine(directory.FullName, DispositionPath)))
                return directory.FullName;
            directory = directory.Parent;
        }
        throw new InvalidOperationException("The retained mechanics evidence is required for this source-project verification.");
    }
}
