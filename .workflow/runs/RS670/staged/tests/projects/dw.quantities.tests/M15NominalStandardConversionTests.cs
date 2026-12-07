using System.Reflection;
using dw.quantities;
using dw.quantities.standard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M15NominalStandardConversionTests
{
    [TestMethod]
    public void ElectricalPrefixesComposeWithTheExactTypedOhmLaw()
    {
        var catalogue = ExactPrefixUnitCatalog.V1;
        Resistance resistance = ExactNominalUnitConverter.ResistanceFromUnit(
            new ExactRational(2, 1), catalogue, "si.kiloohm");
        ElectricCurrent current = ExactNominalUnitConverter.ElectricCurrentFromUnit(
            new ExactRational(3, 1), catalogue, "si.milliampere");
        Voltage signedVoltage = ExactNominalUnitConverter.VoltageFromUnit(
            new ExactRational(-1500, 1), catalogue, "si.millivolt");
        Voltage voltage = resistance * current;
        Assert.AreEqual(new ExactRational(2000, 1), resistance.BaseValue);
        Assert.AreEqual(new ExactRational(3, 1000), current.BaseValue);
        Assert.AreEqual(new ExactRational(6, 1), voltage.BaseValue);
        Assert.AreEqual(new ExactRational(-3, 2), signedVoltage.BaseValue);
        Assert.AreEqual(new ExactRational(2, 1),
            ExactNominalUnitConverter.ToUnit(resistance, catalogue, "si.kiloohm"));
        Assert.AreEqual(new ExactRational(3, 1),
            ExactNominalUnitConverter.ToUnit(current, catalogue, "si.milliampere"));
        Assert.AreEqual(new ExactRational(6000, 1),
            ExactNominalUnitConverter.ToUnit(voltage, catalogue, "si.millivolt"));
        Assert.AreEqual(new ExactRational(-1500, 1),
            ExactNominalUnitConverter.ToUnit(signedVoltage, catalogue, "si.millivolt"));
        Assert.AreEqual(new ExactRational(6, 1),
            ExactNominalUnitConverter.ToUnit(voltage, catalogue, "si.volt"));
        Console.WriteLine("MATH-RS670-ELECTRICAL|ohm=2000|ampere=3/1000|volt=6|millivolt=6000|signed=true|PASS");
    }

    [TestMethod]
    public void SignedEnergyAndAngleRetainTheirOwnExactConversions()
    {
        var si = ExactLinearUnitCatalog.SiV1;
        var prefix = ExactPrefixUnitCatalog.V1;
        Energy energy = ExactNominalUnitConverter.EnergyFromUnit(
            new ExactRational(-5, 2), si, "si.kilojoule");
        PlaneAngle angle = ExactNominalUnitConverter.PlaneAngleFromUnit(
            new ExactRational(-250, 1), si, "si.milliradian");
        Assert.AreEqual(new ExactRational(-2500, 1), energy.BaseValue);
        Assert.AreEqual(new ExactRational(-1, 4), angle.BaseValue);
        Assert.AreEqual(new ExactRational(-5, 2),
            ExactNominalUnitConverter.ToUnit(energy, si, "si.kilojoule"));
        Assert.AreEqual(new ExactRational(-2500, 1),
            ExactNominalUnitConverter.ToUnit(energy, prefix, "si.joule"));
        Assert.AreEqual(new ExactRational(-250, 1),
            ExactNominalUnitConverter.ToUnit(angle, prefix, "si.milliradian"));
        Assert.AreEqual(new ExactRational(-1, 4),
            ExactNominalUnitConverter.ToUnit(angle, si, "si.radian"));
        Assert.AreEqual(energy, ExactNominalUnitConverter.EnergyFromUnit(
            new ExactRational(-2500, 1), prefix, "si.joule"));
        Assert.AreEqual(angle, ExactNominalUnitConverter.PlaneAngleFromUnit(
            new ExactRational(-1, 4), prefix, "si.radian"));
        Console.WriteLine("MATH-RS670-SIGNED|joule=-2500|radian=-1/4|explicitSnapshots=2|PASS");
    }

    [TestMethod]
    public void FrequencyAndRadioactiveActivityHaveSeparateExactRoutes()
    {
        var si = ExactLinearUnitCatalog.SiV1;
        var prefix = ExactPrefixUnitCatalog.V1;
        Frequency frequency = ExactNominalUnitConverter.FrequencyFromUnit(
            new ExactRational(3, 2), si, "si.kilohertz");
        RadioactiveActivity activity = ExactNominalUnitConverter.RadioactiveActivityFromUnit(
            new ExactRational(7, 4), prefix, "si.kilobecquerel");
        Assert.AreEqual(new ExactRational(1500, 1), frequency.BaseValue);
        Assert.AreEqual(new ExactRational(1750, 1), activity.BaseValue);
        Assert.AreEqual(new ExactRational(3, 2),
            ExactNominalUnitConverter.ToUnit(frequency, prefix, "si.kilohertz"));
        Assert.AreEqual(new ExactRational(7, 4),
            ExactNominalUnitConverter.ToUnit(activity, si, "si.kilobecquerel"));
        Assert.AreEqual(new ExactRational(1500, 1),
            ExactNominalUnitConverter.ToUnit(frequency, si, "si.hertz"));
        Assert.AreEqual(new ExactRational(1750, 1),
            ExactNominalUnitConverter.ToUnit(activity, si, "si.becquerel"));
        Console.WriteLine("MATH-RS670-RATES|hertz=1500|becquerel=1750|distinctRoutes=true|PASS");
    }

    [TestMethod]
    public void KindAndDimensionRefusalsApplyInBothDirections()
    {
        var prefix = ExactPrefixUnitCatalog.V1;
        Assert.ThrowsExactly<ArgumentException>(() =>
            ExactNominalUnitConverter.FrequencyFromUnit(ExactRational.One, prefix, "si.becquerel"));
        Assert.ThrowsExactly<ArgumentException>(() =>
            ExactNominalUnitConverter.RadioactiveActivityFromUnit(ExactRational.One, prefix, "si.hertz"));
        Assert.ThrowsExactly<ArgumentException>(() =>
            ExactNominalUnitConverter.ToUnit(new Frequency(ExactRational.One), prefix, "si.becquerel"));
        Assert.ThrowsExactly<ArgumentException>(() =>
            ExactNominalUnitConverter.ToUnit(new RadioactiveActivity(ExactRational.One), prefix, "si.hertz"));
        Assert.ThrowsExactly<ArgumentException>(() =>
            ExactNominalUnitConverter.ResistanceFromUnit(ExactRational.One, prefix, "si.volt"));
        Assert.ThrowsExactly<ArgumentException>(() =>
            ExactNominalUnitConverter.ToUnit(new Voltage(ExactRational.One), prefix, "si.ohm"));
        Assert.ThrowsExactly<ArgumentException>(() =>
            ExactNominalUnitConverter.PlaneAngleFromUnit(ExactRational.One, prefix, "si.joule"));
        Assert.ThrowsExactly<ArgumentException>(() =>
            ExactNominalUnitConverter.ToUnit(new Energy(ExactRational.One), prefix, "si.radian"));
        Console.WriteLine("MATH-RS670-KIND-REFUSAL|equalDimension=4|differentDimension=4|PASS");
    }

    [TestMethod]
    public void CanonicalIdsCannotFallBackToAliasesOtherSnapshotsOrApproximateUnits()
    {
        var si = ExactLinearUnitCatalog.SiV1;
        var prefix = ExactPrefixUnitCatalog.V1;
        Assert.ThrowsExactly<KeyNotFoundException>(() =>
            ExactNominalUnitConverter.ResistanceFromUnit(ExactRational.One, si, "si.ohm"));
        Assert.ThrowsExactly<KeyNotFoundException>(() =>
            ExactNominalUnitConverter.VoltageFromUnit(ExactRational.One, prefix, "V"));
        Assert.ThrowsExactly<KeyNotFoundException>(() =>
            ExactNominalUnitConverter.EnergyFromUnit(ExactRational.One, si, "SI.JOULE"));
        Assert.ThrowsExactly<KeyNotFoundException>(() =>
            ExactNominalUnitConverter.PlaneAngleFromUnit(ExactRational.One, si, "angle.degree"));
        Assert.ThrowsExactly<KeyNotFoundException>(() =>
            ExactNominalUnitConverter.ToUnit(default(PlaneAngle), prefix, "angle.turn"));
        Assert.ThrowsExactly<ArgumentException>(() =>
            ExactNominalUnitConverter.ToUnit(default(Voltage), prefix, " "));
        Console.WriteLine("MATH-RS670-ID-REFUSAL|unknownCanonical=5|invalidToken=1|PASS");
    }

    [TestMethod]
    public void OnlyTheTwoAdmittedSnapshotInstancesAreAccepted()
    {
        var si = ExactLinearUnitCatalog.SiV1;
        var copied = new ExactLinearUnitCatalog(si.CatalogId, si.Version, si.Entries);
        Assert.AreEqual(si.CatalogId, copied.CatalogId);
        Assert.AreEqual(si.Version, copied.Version);
        Assert.AreEqual(si.Entries.Length, copied.Entries.Length);
        Assert.AreNotSame(si, copied);
        Assert.ThrowsExactly<ArgumentException>(() =>
            ExactNominalUnitConverter.EnergyFromUnit(ExactRational.One, copied, "si.joule"));
        Assert.ThrowsExactly<ArgumentException>(() =>
            ExactNominalUnitConverter.ToUnit(default(Energy), copied, "si.joule"));
        Assert.ThrowsExactly<ArgumentException>(() =>
            ExactNominalUnitConverter.EnergyFromUnit(ExactRational.One, ExactImperialUnitCatalog.V1, "si.joule"));
        Assert.ThrowsExactly<ArgumentNullException>(() =>
            ExactNominalUnitConverter.EnergyFromUnit(ExactRational.One, null!, "si.joule"));
        Assert.ThrowsExactly<ArgumentNullException>(() =>
            ExactNominalUnitConverter.ToUnit(default(Energy), null!, "si.joule"));
        Console.WriteLine("MATH-RS670-SNAPSHOT-REFUSAL|copiedIdentity=2|otherSnapshot=1|nullSnapshot=2|PASS");
    }

    [TestMethod]
    public void NominalNonnegativeDomainsAndTypedZerosSurviveUnitConversion()
    {
        var prefix = ExactPrefixUnitCatalog.V1;
        var negative = new ExactRational(-1, 1);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            ExactNominalUnitConverter.ResistanceFromUnit(negative, prefix, "si.kiloohm"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            ExactNominalUnitConverter.FrequencyFromUnit(negative, prefix, "si.kilohertz"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            ExactNominalUnitConverter.RadioactiveActivityFromUnit(negative, prefix, "si.kilobecquerel"));
        Assert.AreEqual(default(Resistance),
            ExactNominalUnitConverter.ResistanceFromUnit(ExactRational.Zero, prefix, "si.kiloohm"));
        Assert.AreEqual(default(Frequency),
            ExactNominalUnitConverter.FrequencyFromUnit(ExactRational.Zero, prefix, "si.kilohertz"));
        Assert.AreEqual(default(RadioactiveActivity),
            ExactNominalUnitConverter.RadioactiveActivityFromUnit(ExactRational.Zero, prefix, "si.kilobecquerel"));
        Assert.AreEqual(ExactRational.Zero, ExactNominalUnitConverter.ToUnit(default(Resistance), prefix, "si.ohm"));
        Assert.AreEqual(ExactRational.Zero, ExactNominalUnitConverter.ToUnit(default(Frequency), prefix, "si.hertz"));
        Assert.AreEqual(ExactRational.Zero, ExactNominalUnitConverter.ToUnit(default(RadioactiveActivity), prefix, "si.becquerel"));
        Console.WriteLine("MATH-RS670-DOMAIN|negativeRefusals=3|typedZeroRoundTrips=3|PASS");
    }

    [TestMethod]
    public void ScopedPublicSurfaceContainsOnlySevenExplicitFactoryAndPresentationPairs()
    {
        var type = typeof(ExactNominalUnitConverter);
        var admitted = new[]
        {
            typeof(Resistance), typeof(ElectricCurrent), typeof(Voltage), typeof(Energy),
            typeof(Frequency), typeof(RadioactiveActivity), typeof(PlaneAngle)
        };
        var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);
        Assert.AreEqual(14, methods.Length);
        foreach (var nominal in admitted)
        {
            var factory = methods.Single(m => m.Name == nominal.Name + "FromUnit");
            Assert.AreEqual(nominal, factory.ReturnType);
            CollectionAssert.AreEqual(new[] { typeof(ExactRational), typeof(ExactLinearUnitCatalog), typeof(string) },
                factory.GetParameters().Select(p => p.ParameterType).ToArray());
            var presentation = methods.Single(m => m.Name == "ToUnit" &&
                m.GetParameters()[0].ParameterType == nominal);
            Assert.AreEqual(typeof(ExactRational), presentation.ReturnType);
            CollectionAssert.AreEqual(new[] { nominal, typeof(ExactLinearUnitCatalog), typeof(string) },
                presentation.GetParameters().Select(p => p.ParameterType).ToArray());
            Assert.IsFalse(factory.IsGenericMethod);
            Assert.IsFalse(presentation.IsGenericMethod);
        }
        Assert.IsFalse(methods.Any(m => m.ReturnType == typeof(Torque) ||
            m.ReturnType == typeof(DimensionlessScalar) || m.ReturnType == typeof(ApproximatePlaneAngle64)));
        Console.WriteLine("MATH-RS670-CONVERTER-API|factories=7|presentations=7|genericPublic=false|PASS");
    }
}
