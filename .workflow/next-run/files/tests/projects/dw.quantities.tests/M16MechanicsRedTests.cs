using dw.quantities;
using dw.quantities.standard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

/// <summary>Observe existing dimensional arithmetic and selected nominal mechanics gaps, not physical law implementations.</summary>
[TestClass]
public sealed class M16MechanicsRedTests
{
    [TestMethod]
    public void ObserveSignedDynamicDisplacementPerTime()
    {
        var time = Q(2, 1, DimensionVector.TimeDimension);
        var displacement = Q(15, 1, DimensionVector.LengthDimension);
        var opposite = Q(-15, 1, DimensionVector.LengthDimension);
        var velocityDimension = new DimensionVector(1, 0, -1, 0, 0, 0, 0, 0);
        Assert.AreEqual(Q(15, 2, velocityDimension), displacement.Divide(time));
        Assert.AreEqual(Q(-15, 2, velocityDimension), opposite.Divide(time));
        Console.WriteLine("MATH-RS688-KINEMATICS|positive=15/2|negative=-15/2|dimension=velocity|PASS");
    }

    [TestMethod]
    public void ObserveExactDynamicAccelerationForceAndMomentum()
    {
        var velocityDimension = new DimensionVector(1, 0, -1, 0, 0, 0, 0, 0);
        var change = Q(-6, 1, velocityDimension);
        var acceleration = change.Divide(Q(3, 1, DimensionVector.TimeDimension));
        Assert.AreEqual(Q(-2, 1, new DimensionVector(1, 0, -2, 0, 0, 0, 0, 0)), acceleration);
        var mass = Q(3, 1, DimensionVector.MassDimension);
        Assert.AreEqual(Q(-6, 1, new DimensionVector(1, 1, -2, 0, 0, 0, 0, 0)), mass.Multiply(acceleration));
        Assert.AreEqual(Q(-6, 1, new DimensionVector(1, 1, -1, 0, 0, 0, 0, 0)),
            mass.Multiply(Q(-2, 1, velocityDimension)));
        Console.WriteLine("MATH-RS688-DYNAMICS|acceleration=-2|force=-6|momentum=-6|PASS");
    }

    [TestMethod]
    public void ObserveExactDynamicPressureDensityFlowAndViscosityDimensions()
    {
        var force = Q(6, 1, new DimensionVector(1, 1, -2, 0, 0, 0, 0, 0));
        var area = Q(2, 1, new DimensionVector(2, 0, 0, 0, 0, 0, 0, 0));
        var volume = Q(2, 1, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0));
        var pressure = force.Divide(area);
        Assert.AreEqual(Q(3, 1, new DimensionVector(-1, 1, -2, 0, 0, 0, 0, 0)), pressure);
        Assert.AreEqual(Q(3, 1, new DimensionVector(-3, 1, 0, 0, 0, 0, 0, 0)),
            Q(6, 1, DimensionVector.MassDimension).Divide(volume));
        Assert.AreEqual(Q(1, 2, new DimensionVector(3, 0, -1, 0, 0, 0, 0, 0)),
            volume.Divide(Q(4, 1, DimensionVector.TimeDimension)));
        // A pressure-times-time dimension is not by itself a constitutive viscosity law.
        Assert.AreEqual(Q(6, 1, new DimensionVector(-1, 1, -1, 0, 0, 0, 0, 0)),
            pressure.Multiply(Q(2, 1, DimensionVector.TimeDimension)));
        Console.WriteLine("MATH-RS688-FLUIDS|pressure=3|density=3|volumetricFlow=1/2|pressureTimesTime=6|PASS");
    }

    [TestMethod]
    public void ObserveDimensionOnlyArithmeticAndExplicitNominalRefusals()
    {
        var energy = new Energy(new ExactRational(2, 1));
        var torque = new Torque(new ExactRational(3, 1));
        var energyQuantity = energy.ToQuantity();
        var torqueQuantity = torque.ToQuantity();
        Assert.AreEqual(energyQuantity.Dimension, torqueQuantity.Dimension);
        Assert.IsTrue(energyQuantity.TryAdd(torqueQuantity, out var sum));
        Assert.AreEqual(Q(5, 1, new DimensionVector(2, 1, -2, 0, 0, 0, 0, 0)), sum);
        Assert.IsFalse(energyQuantity.TryAdd(Q(1, 1, DimensionVector.TimeDimension), out _));
        Assert.AreEqual(energy, Energy.FromQuantity(energyQuantity, "energy", "observation"));
        Assert.AreEqual(torque, Torque.FromQuantity(torqueQuantity, "torque", "observation"));
        Assert.ThrowsExactly<ArgumentException>(() => Energy.FromQuantity(torqueQuantity, "torque", "observation"));
        Assert.ThrowsExactly<ArgumentException>(() => Torque.FromQuantity(energyQuantity, "energy", "observation"));
        var length = Q(1, 1, DimensionVector.LengthDimension);
        Assert.ThrowsExactly<DivideByZeroException>(() => length.Divide(Q(0, 1, DimensionVector.TimeDimension)));
        // Legacy arithmetic accepts a negative divisor; future physical duration policy remains undecided.
        Assert.AreEqual(Q(-1, 2, new DimensionVector(1, 0, -1, 0, 0, 0, 0, 0)),
            length.Divide(Q(-2, 1, DimensionVector.TimeDimension)));
        Console.WriteLine("MATH-RS688-BOUNDARY|legacyDimensionAddition=true|zeroDivisionRefused=true|negativeDivisorAdmitted=true|nominalCrossKindRefusals=2|PASS");
    }

    [TestMethod]
    public void ObserveExistingMechanicsRelatedUnitConversionsWithoutMergingCatalogues()
    {
        var kmPerHour = InheritedStandardUnitCatalog.All.Single(x => x.Id == "metric.kilometre-per-hour");
        var metrePerSecond = InheritedStandardUnitCatalog.All.Single(x => x.Id == "si.metre-per-second");
        var litre = InheritedStandardUnitCatalog.All.Single(x => x.Id == "metric.litre");
        var cubicMetre = InheritedStandardUnitCatalog.All.Single(x => x.Id == "si.cubic-metre");
        Assert.AreEqual(new DimensionVector(1, 0, -1, 0, 0, 0, 0, 0), metrePerSecond.Dimension);
        Assert.AreEqual(new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0), cubicMetre.Dimension);
        Assert.AreEqual(new ExactRational(25, 1),
            PureUnitConverter.Convert(new ExactRational(90, 1), kmPerHour, metrePerSecond));
        Assert.AreEqual(ExactRational.One,
            PureUnitConverter.Convert(new ExactRational(1000, 1), litre, cubicMetre));
        var catalog = ExactLinearUnitCatalog.SiV1;
        Assert.AreEqual(new ExactRational(2000, 1), catalog.Convert(new ExactRational(2, 1), "si.kilonewton", "si.newton"));
        Assert.AreEqual(new ExactRational(1500, 1), catalog.Convert(new ExactRational(3, 2), "si.kilojoule", "si.joule"));
        Console.WriteLine("MATH-RS688-UNITS|kmhToMs=25|litreToM3=1|kNToN=2000|kJToJ=1500|PASS");
    }

    [TestMethod]
    public void ObserveAdmittedMechanicsAndRemainingSelectedNominalGapsInTheCompiledCoreOnly()
    {
        var assembly = typeof(Quantity).Assembly;
        Assert.AreEqual("dw.quantities", assembly.GetName().Name);
        var exported = assembly.GetExportedTypes();
        Assert.AreEqual(58, exported.Length);
        Assert.IsTrue(exported.Contains(typeof(Energy)));
        Assert.IsTrue(exported.Contains(typeof(Torque)));
        Assert.IsTrue(exported.Contains(typeof(ExactSquareRoot)));
        // Candidate names only: this says nothing about other assemblies or alternative contracts.
        string[] candidates = ["Length"];
        foreach (var type in new[] { typeof(Distance), typeof(Displacement), typeof(Duration), typeof(Speed),
                     typeof(Velocity), typeof(Acceleration), typeof(Mass), typeof(Force), typeof(Momentum), typeof(Area), typeof(Volume), typeof(Pressure), typeof(MassDensity), typeof(VolumetricFlowRate), typeof(DynamicViscosity), typeof(ShearRate), typeof(ShearStress) })
            Assert.IsTrue(exported.Contains(type), type.Name);
        var names = exported.Select(x => x.FullName).ToHashSet(StringComparer.Ordinal);
        foreach (var candidate in candidates)
            Assert.IsFalse(names.Contains("dw.quantities." + candidate), candidate);
        Console.WriteLine("MATH-RS706-CURRENT-ROSTER|core=58|admittedMechanics=17|remainingSelectedMissingNominalNames=" + candidates.Length + "|scope=dw.quantities|PASS");
    }

    private static Quantity Q(long numerator, long denominator, DimensionVector dimension) =>
        new(new ExactRational(numerator, denominator), dimension);
}
