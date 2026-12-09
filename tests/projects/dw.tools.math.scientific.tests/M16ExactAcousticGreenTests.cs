using System.Numerics;
using System.Reflection;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16ExactAcousticGreenTests
{
    private const string OraclePath = "docs/planning/evidence/m16-thermal-optical-acoustic-reference-oracles-rs721.json";

    [TestMethod]
    public void ThreeFrozenRowsMatchAllAdmissibleExactDirections()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("relations").EnumerateArray()
            .Single(e => e.GetProperty("id").GetString() == "acoustic-power-area")
            .GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(3, rows.Length);
        int positiveInverseCount = 0;
        foreach (var row in rows)
        {
            var id = row.GetProperty("id").GetString()!;
            var expectedIntensity = new AcousticIntensity(R(row, "left"));
            var expectedArea = new Area(R(row, "right"));
            var expectedPower = new AcousticPower(R(row, "product"));
            Assert.AreEqual(expectedPower, ExactAcousticTransfer.PowerFromIntensity(expectedIntensity, expectedArea), id);
            Assert.AreEqual(expectedIntensity, ExactAcousticTransfer.IntensityFromPower(expectedPower, expectedArea), id);
            if (expectedIntensity.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactAcousticTransfer.AreaFromPower(expectedPower, expectedIntensity), id);
            else
            {
                Assert.AreEqual(expectedArea, ExactAcousticTransfer.AreaFromPower(expectedPower, expectedIntensity), id);
                positiveInverseCount++;
            }
        }
        Assert.AreEqual(2, positiveInverseCount);
        Console.WriteLine("MATH-RS727-ACOUSTIC|rows=3|power=3|intensity=3|area=2|zeroInverseRefused=1|PASS");
    }

    [TestMethod]
    public void PositiveNormalAreaAndNonnegativeMagnitudesAreMandatory()
    {
        var power = new AcousticPower(new ExactRational(3, 2));
        var intensity = new AcousticIntensity(new ExactRational(1, 8));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactAcousticTransfer.PowerFromIntensity(intensity, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactAcousticTransfer.IntensityFromPower(power, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactAcousticTransfer.PowerFromIntensity(default, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactAcousticTransfer.IntensityFromPower(default, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            ExactAcousticTransfer.IntensityFromPower(new AcousticPower(new ExactRational(-1, 1)), new Area(ExactRational.One)));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactAcousticTransfer.AreaFromPower(default, default));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactAcousticTransfer.AreaFromPower(power, default));
        Assert.ThrowsExactly<ArgumentException>(() => ExactAcousticTransfer.AreaFromPower(default, intensity));
        Assert.AreEqual(default(AcousticPower), ExactAcousticTransfer.PowerFromIntensity(default, new Area(ExactRational.One)));
        Assert.AreEqual(default(AcousticIntensity), ExactAcousticTransfer.IntensityFromPower(default, new Area(ExactRational.One)));
    }

    [TestMethod]
    public void CheckedBudgetRejectsOversizedOperandsEvenForZeroProducts()
    {
        var huge = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        var one = ExactRational.One;
        var p = new AcousticPower(huge);
        var i = new AcousticIntensity(huge);
        var a = new Area(huge);
        Assert.ThrowsExactly<ArithmeticException>(() => ExactAcousticTransfer.PowerFromIntensity(i, new Area(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactAcousticTransfer.PowerFromIntensity(default, a));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactAcousticTransfer.IntensityFromPower(p, new Area(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactAcousticTransfer.IntensityFromPower(default, a));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactAcousticTransfer.AreaFromPower(p, new AcousticIntensity(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactAcousticTransfer.AreaFromPower(default, i));
        var bounded = new ExactRational(BigInteger.One << 3000, BigInteger.One);
        Assert.ThrowsExactly<ArithmeticException>(() =>
            ExactAcousticTransfer.PowerFromIntensity(new AcousticIntensity(bounded), new Area(bounded)));
        var expected = new AcousticPower(new ExactRational(BigInteger.One << 100, BigInteger.One));
        Assert.AreEqual(expected, ExactAcousticTransfer.PowerFromIntensity(
            new AcousticIntensity(expected.BaseValue), new Area(one)));
    }

    [TestMethod]
    public void CompiledFacadeExposesOnlyThreeTypedDirections()
    {
        var type = typeof(ExactAcousticTransfer);
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;
        Assert.IsTrue(type.IsPublic && type.IsAbstract && type.IsSealed);
        Assert.AreEqual(3, type.GetMethods(flags).Length);
        Verify("PowerFromIntensity", typeof(AcousticPower), typeof(AcousticIntensity), typeof(Area));
        Verify("IntensityFromPower", typeof(AcousticIntensity), typeof(AcousticPower), typeof(Area));
        Verify("AreaFromPower", typeof(Area), typeof(AcousticPower), typeof(AcousticIntensity));
        void Verify(string name, Type result, params Type[] inputs)
        {
            var method = type.GetMethod(name, inputs);
            Assert.IsNotNull(method, name);
            Assert.AreEqual(result, method.ReturnType, name);
            Assert.IsTrue(method.IsStatic && !method.IsGenericMethod, name);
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
        throw new InvalidOperationException("The pinned acoustic reference fixture is required.");
    }
}
