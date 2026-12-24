using System.Numerics;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16IndependentThermalOpticalAcousticNumericalTests
{
    private const string ReferenceId = "rs736-independent-reference";

    [TestMethod]
    public void LiteralCapacityHeatAndCalorimetryCoverSevenDirections()
    {
        var mass = new Mass(R(7, 3));
        var specific = new SpecificHeatCapacity(R(9, 5));
        var capacity = new HeatCapacity(R(21, 5));
        var interval = new TemperatureInterval(R(-11, 4));
        var heat = new HeatTransfer(R(-231, 20));
        Assert.AreEqual(capacity, ExactThermalRelations.CapacityFromMass(mass, specific));
        Assert.AreEqual(mass, ExactThermalRelations.MassFromCapacity(capacity, specific));
        Assert.AreEqual(specific, ExactThermalRelations.SpecificCapacityFromMass(capacity, mass));
        Assert.AreEqual(heat, ExactThermalRelations.SensibleHeat(capacity, interval));
        Assert.AreEqual(interval, ExactThermalRelations.IntervalFromHeat(heat, capacity));
        Assert.AreEqual(capacity, ExactThermalRelations.CapacityFromHeat(heat, interval));
        Assert.AreEqual(heat, ExactThermalRelations.Calorimetry(mass, specific,
            new AbsoluteTemperature(R(1211, 4)), new AbsoluteTemperature(R(300))));
        Assert.AreEqual(default(HeatTransfer), ExactThermalRelations.Calorimetry(mass, specific,
            new AbsoluteTemperature(R(301)), new AbsoluteTemperature(R(301))));
        Console.WriteLine("MATH-RS736-THERMAL|named=7|signedCooling=true|PASS");
    }

    [TestMethod]
    public void LiteralFirstLawAndReversibleEntropyCoverSixDirections()
    {
        var heat = new HeatTransfer(R(-231, 20));
        var work = new WorkBySystem(R(-13, 5));
        var change = new InternalEnergyChange(R(-179, 20));
        Assert.AreEqual(change, ExactThermalBalance.EnergyChange(heat, work));
        Assert.AreEqual(heat, ExactThermalBalance.HeatFromBalance(change, work));
        Assert.AreEqual(work, ExactThermalBalance.WorkFromBalance(heat, change));
        var temperature = new AbsoluteTemperature(R(315, 2));
        var entropy = new EntropyChange(R(-2, 7));
        var reversibleHeat = new HeatTransfer(R(-45));
        Assert.AreEqual(reversibleHeat, ExactReversibleIsothermalEntropy.HeatFromEntropy(temperature, entropy, true));
        Assert.AreEqual(entropy, ExactReversibleIsothermalEntropy.EntropyFromHeat(reversibleHeat, temperature, true));
        Assert.AreEqual(temperature, ExactReversibleIsothermalEntropy.TemperatureFromHeat(reversibleHeat, entropy, true));
        Console.WriteLine("MATH-RS736-BALANCE-ENTROPY|named=6|signedExchange=true|PASS");
    }

    [TestMethod]
    public void LiteralPeriodicWaveAndOrdinaryMediumCoverFiveDirections()
    {
        var wavelength = new Wavelength(R(9, 7));
        var frequency = new Frequency(R(14, 5));
        var speed = new Speed(R(18, 5));
        Assert.AreEqual(speed, ExactWaveRelations.SpeedFromWavelength(wavelength, frequency));
        Assert.AreEqual(wavelength, ExactWaveRelations.WavelengthFromSpeed(speed, frequency));
        Assert.AreEqual(frequency, ExactWaveRelations.FrequencyFromSpeed(speed, wavelength));
        // Exact defining SI vacuum light speed 299792458 m/s divided by 7/4.
        var index = new RefractiveIndex(R(7, 4));
        var mediumSpeed = new Speed(new ExactRational(1199169832L, 7));
        Assert.AreEqual(mediumSpeed, ExactWaveRelations.OrdinaryMediumSpeed(index));
        Assert.AreEqual(index, ExactWaveRelations.OrdinaryMediumIndex(mediumSpeed));
        Console.WriteLine("MATH-RS736-WAVE|named=5|ordinaryModel=true|PASS");
    }

    [TestMethod]
    public void LiteralRealObjectLensAndAcousticPowerCoverSevenDirections()
    {
        var obj = new ObjectDistance(R(5, 7));
        var focal = new FocalLength(R(2, 7));
        var image = new ImageDistance(R(10, 21));
        Assert.AreEqual(image, ExactThinLens.ImageFromObject(focal, obj));
        Assert.AreEqual(focal, ExactThinLens.FocalFromDistances(obj, image));
        Assert.AreEqual(obj, ExactThinLens.ObjectFromImage(focal, image));
        Assert.AreEqual(new TransverseMagnification(R(-2, 3)), ExactThinLens.MagnificationFromDistances(obj, image));
        var diverging = new FocalLength(R(-2, 7));
        var virtualImage = new ImageDistance(R(-10, 49));
        Assert.AreEqual(virtualImage, ExactThinLens.ImageFromObject(diverging, obj));
        Assert.AreEqual(diverging, ExactThinLens.FocalFromDistances(obj, virtualImage));
        Assert.AreEqual(obj, ExactThinLens.ObjectFromImage(diverging, virtualImage));
        Assert.AreEqual(new TransverseMagnification(R(2, 7)), ExactThinLens.MagnificationFromDistances(obj, virtualImage));

        var intensity = new AcousticIntensity(R(7, 9));
        var area = new Area(R(15, 14));
        var power = new AcousticPower(R(5, 6));
        Assert.AreEqual(power, ExactAcousticTransfer.PowerFromIntensity(intensity, area));
        Assert.AreEqual(intensity, ExactAcousticTransfer.IntensityFromPower(power, area));
        Assert.AreEqual(area, ExactAcousticTransfer.AreaFromPower(power, intensity));
        Console.WriteLine("MATH-RS736-LENS-ACOUSTIC|named=7|realAndVirtualImage=true|PASS");
    }

    [TestMethod]
    public void FreshSnellLiteralsMatchPrincipalAnglesAndSeparateRefusals()
    {
        // Independent mpmath 70-digit references for asin((n1/n2)*sin(theta)).
        SnellSuccess(Snell(R(7, 5), R(9, 5), R(3, 7)),
            0.323222553883484895167922850866d, 0.329132858280390071533425710913d);
        SnellSuccess(Snell(R(7, 4), R(5, 4), R(2, 7)),
            0.394579992971093958143131992671d, 0.405610711184257445841678446820d);
        SnellRefusal(FiniteSnellStatus64.TotalInternalReflection, Snell(R(5, 2), R(1), R(3, 4)));
        SnellRefusal(FiniteSnellStatus64.OutsideQualifiedRange, Snell(R(17), R(1), R(0)));
        SnellRefusal(FiniteSnellStatus64.InvalidInput, Snell(R(1), R(1), R(-1, 7)));
        SnellRefusal(FiniteSnellStatus64.ConversionRefused, Snell(R(1), R(1),
            new ExactRational(5, BigInteger.One << 53)));
        SnellRefusal(FiniteSnellStatus64.ResourceLimit, Snell(R(1), R(1),
            new ExactRational(5, BigInteger.One << 4096)));
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        SnellRefusal(FiniteSnellStatus64.Cancelled, Snell(R(0), R(1), R(0), cts.Token));
        Console.WriteLine("MATH-RS736-SNELL|named=1|freshAnalytic=2|nonpartialRefusals=6|PASS");
    }

    [TestMethod]
    public void FreshSoundLevelLiteralsMatchBothDirectionsAndSeparateRefusals()
    {
        // Independent mpmath 70-digit references for 10*log10(ratio) and 10^(dB/10).
        LevelSuccess(Forward(R(7, 8), R(3, 8)), true, R(3, 8),
            3.679767852945943934171883553375d, 2.333333333333333333333333333333d, 0.875d);
        LevelSuccess(Forward(R(3, 8), R(7, 8)), true, R(7, 8),
            -3.679767852945943934171883553375d, 0.428571428571428571428571428571d, 0.375d);
        LevelSuccess(Inverse(-7.5d, R(5, 8)), false, R(5, 8), -7.5d,
            0.177827941003892280122542119519d, 0.111142463127432675076588824700d);
        LevelSuccess(Inverse(12.5d, R(5, 8)), false, R(5, 8), 12.5d,
            17.7827941003892280122542119519d, 11.1142463127432675076588824700d);
        LevelRefusal(FiniteSoundIntensityLevelStatus64.InvalidInput, Forward(R(0), R(3, 8)), true, R(3, 8), ReferenceId);
        LevelRefusal(FiniteSoundIntensityLevelStatus64.InvalidInput, Inverse(double.NaN, R(5, 8)), false, R(5, 8), ReferenceId);
        LevelRefusal(FiniteSoundIntensityLevelStatus64.InvalidInput, Forward(R(1), R(1), ""), true, R(1), null);
        LevelRefusal(FiniteSoundIntensityLevelStatus64.OutsideQualifiedRange, Inverse(-121d, R(5, 8)), false, R(5, 8), ReferenceId);
        LevelRefusal(FiniteSoundIntensityLevelStatus64.ConversionRefused,
            Forward(new ExactRational(7, BigInteger.One << 53), R(1)), true, R(1), ReferenceId);
        LevelRefusal(FiniteSoundIntensityLevelStatus64.ResourceLimit,
            Forward(new ExactRational(7, BigInteger.One << 4096), R(1)), true, R(1), ReferenceId);
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        LevelRefusal(FiniteSoundIntensityLevelStatus64.Cancelled, Inverse(double.NaN, R(5, 8), ReferenceId, cts.Token),
            false, R(5, 8), ReferenceId);
        Console.WriteLine("MATH-RS736-SOUND-LEVEL|named=2|freshAnalytic=4|nonpartialRefusals=7|PASS");
    }

    [TestMethod]
    public void ExactModelDomainSemanticKindsAndBudgetRemainDistinct()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactThermalRelations.CapacityFromMass(default, new SpecificHeatCapacity(R(9, 5))));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactThermalRelations.CapacityFromHeat(default, default));
        Assert.ThrowsExactly<ArgumentException>(() => ExactThermalRelations.CapacityFromHeat(new HeatTransfer(R(-7)), new TemperatureInterval(R(3))));
        Assert.ThrowsExactly<ArgumentException>(() => ExactReversibleIsothermalEntropy.HeatFromEntropy(
            new AbsoluteTemperature(R(315, 2)), new EntropyChange(R(-2, 7)), false));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactReversibleIsothermalEntropy.EntropyFromHeat(new HeatTransfer(R(7)), default, true));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactReversibleIsothermalEntropy.TemperatureFromHeat(default, default, true));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactWaveRelations.OrdinaryMediumSpeed(new RefractiveIndex(R(7, 8))));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactWaveRelations.OrdinaryMediumIndex(new Speed(R(299792460))));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactThinLens.ImageFromObject(new FocalLength(R(2, 7)), new ObjectDistance(R(2, 7))));
        Assert.ThrowsExactly<ArgumentException>(() => ExactThinLens.ObjectFromImage(new FocalLength(R(2, 7)), new ImageDistance(R(1, 7))));
        Assert.ThrowsExactly<ArgumentException>(() => ExactAcousticTransfer.AreaFromPower(default, new AcousticIntensity(R(7, 9))));
        Assert.AreEqual(default(AcousticPower), ExactAcousticTransfer.PowerFromIntensity(default, new Area(R(15, 14))));
        Assert.ThrowsExactly<ArgumentException>(() => TemperatureInterval.FromQuantity(
            new AbsoluteTemperature(R(300)).ToQuantity(), "absolute-temperature", "independent fixture"));
        Assert.ThrowsExactly<ArgumentException>(() => EntropyChange.FromQuantity(
            new HeatCapacity(R(21, 5)).ToQuantity(), "heat-capacity", "independent fixture"));
        Assert.ThrowsExactly<ArgumentException>(() => AcousticPower.FromQuantity(
            new ElectricalPower(R(5, 6)).ToQuantity(), "electrical-power", "independent fixture"));
        var large = new ExactRational(BigInteger.One << 4095, BigInteger.One);
        var oversized = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        Assert.AreEqual(new HeatTransfer(large), ExactThermalRelations.SensibleHeat(new HeatCapacity(large), new TemperatureInterval(R(1))));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactThermalRelations.SensibleHeat(new HeatCapacity(large), new TemperatureInterval(R(2))));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactAcousticTransfer.PowerFromIntensity(default, new Area(oversized)));
        Console.WriteLine("MATH-RS736-EXACT-BOUNDARIES|modelDomain=true|contrastKinds=3|budget=true|PASS");
    }

    private static ExactRational R(int n, int d = 1) => new(n, d);
    private static FiniteSnellResult64 Snell(ExactRational n1, ExactRational n2, ExactRational theta, CancellationToken token = default) =>
        FiniteSnellRefraction64.Transmit(new RefractiveIndex(n1), new RefractiveIndex(n2), new PlaneAngle(theta), token);
    private static FiniteSoundIntensityLevelResult64 Forward(ExactRational i, ExactRational r, string id = ReferenceId) =>
        FiniteSoundIntensityLevel64.FromIntensity(new AcousticIntensity(i), new AcousticIntensity(r), id);
    private static FiniteSoundIntensityLevelResult64 Inverse(double db, ExactRational r, string id = ReferenceId, CancellationToken token = default) =>
        FiniteSoundIntensityLevel64.FromDecibels(db, new AcousticIntensity(r), id, token);

    private static void SnellIdentity(FiniteSnellResult64 actual)
    {
        Assert.AreEqual("dw-math-finite-snell-forward-1", actual.RuleId);
        Assert.AreEqual("dw-math-managed-bcl-special-1", actual.SineProviderId);
        Assert.AreEqual("dw-math-managed-bcl-asin-real-1", actual.InverseProviderId);
        Assert.IsFalse(actual.ErrorBoundGuaranteed);
    }

    private static void SnellSuccess(FiniteSnellResult64 actual, double sine, double angle)
    {
        SnellIdentity(actual);
        Assert.AreEqual(FiniteSnellStatus64.Success, actual.Status);
        Assert.IsTrue(actual.Succeeded);
        Assert.IsNotNull(actual.TransmittedSine);
        Assert.IsNotNull(actual.TransmittedRadians);
        Assert.AreEqual(sine, actual.TransmittedSine!.Value, 1e-12d);
        Assert.AreEqual(angle, actual.TransmittedRadians!.Value, 1e-12d);
    }

    private static void SnellRefusal(FiniteSnellStatus64 status, FiniteSnellResult64 actual)
    {
        SnellIdentity(actual);
        Assert.AreEqual(status, actual.Status);
        Assert.IsFalse(actual.Succeeded);
        Assert.IsNull(actual.TransmittedSine);
        Assert.IsNull(actual.TransmittedRadians);
    }

    private static void LevelIdentity(FiniteSoundIntensityLevelResult64 actual, bool forward, ExactRational reference, string? id)
    {
        Assert.AreEqual(forward ? "dw-math-finite-sound-intensity-level-forward-1" : "dw-math-finite-sound-intensity-level-inverse-1", actual.RuleId);
        Assert.AreEqual("dw-math-managed-bcl-special-1", actual.ProviderId);
        Assert.AreEqual(new AcousticIntensity(reference), actual.ReferenceIntensity);
        Assert.AreEqual(id, actual.ReferenceId);
        Assert.IsFalse(actual.ErrorBoundGuaranteed);
    }

    private static void LevelSuccess(FiniteSoundIntensityLevelResult64 actual, bool forward, ExactRational reference,
        double db, double ratio, double intensity)
    {
        LevelIdentity(actual, forward, reference, ReferenceId);
        Assert.AreEqual(FiniteSoundIntensityLevelStatus64.Success, actual.Status);
        Assert.IsTrue(actual.Succeeded);
        Assert.IsNotNull(actual.Decibels);
        Assert.IsNotNull(actual.Ratio);
        Assert.IsNotNull(actual.IntensityWattsPerSquareMetre);
        Assert.AreEqual(db, actual.Decibels!.Value, 1e-12d);
        Relative(ratio, actual.Ratio!.Value);
        Relative(intensity, actual.IntensityWattsPerSquareMetre!.Value);
    }

    private static void Relative(double expected, double actual)
    {
        Assert.IsTrue(double.IsFinite(actual) && actual > 0d && expected > 0d);
        Assert.IsTrue(global::System.Math.Abs(actual / expected - 1d) <= 1e-12d);
    }

    private static void LevelRefusal(FiniteSoundIntensityLevelStatus64 status, FiniteSoundIntensityLevelResult64 actual,
        bool forward, ExactRational reference, string? id)
    {
        LevelIdentity(actual, forward, reference, id);
        Assert.AreEqual(status, actual.Status);
        Assert.IsFalse(actual.Succeeded);
        Assert.IsNull(actual.Decibels);
        Assert.IsNull(actual.Ratio);
        Assert.IsNull(actual.IntensityWattsPerSquareMetre);
    }
}
