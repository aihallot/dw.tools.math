using System.Numerics;
using System.Reflection;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16ExactThinLensGreenTests
{
    private const string OraclePath = "docs/planning/evidence/m16-thermal-optical-acoustic-reference-oracles-rs721.json";

    [TestMethod]
    public void FourFrozenLensRowsMatchEveryFiniteDirectionAndOrientation()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("lens").GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(4, rows.Length);
        foreach (var row in rows)
        {
            var id = row.GetProperty("id").GetString()!;
            var expectedFocal = new FocalLength(R(row, "focalLength"));
            var expectedObject = new ObjectDistance(R(row, "objectDistance"));
            var expectedImage = new ImageDistance(R(row, "imageDistance"));
            var expectedMagnification = new TransverseMagnification(R(row, "magnification"));
            Assert.AreEqual(expectedImage, ExactThinLens.ImageFromObject(expectedFocal, expectedObject), id);
            Assert.AreEqual(expectedFocal, ExactThinLens.FocalFromDistances(expectedObject, expectedImage), id);
            Assert.AreEqual(expectedObject, ExactThinLens.ObjectFromImage(expectedFocal, expectedImage), id);
            Assert.AreEqual(expectedMagnification, ExactThinLens.MagnificationFromDistances(expectedObject, expectedImage), id);
        }
        Console.WriteLine("MATH-RS726-THIN-LENS|rows=4|image=4|focal=4|object=4|magnification=4|PASS");
    }

    [TestMethod]
    public void ZeroModelParametersAndAbsentFiniteSolutionsRefuse()
    {
        var focal = new FocalLength(new ExactRational(1, 5));
        var obj = new ObjectDistance(new ExactRational(1, 3));
        var image = new ImageDistance(new ExactRational(1, 5));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactThinLens.ImageFromObject(default, obj));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactThinLens.ImageFromObject(focal, default));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactThinLens.ImageFromObject(focal, new ObjectDistance(new ExactRational(1, 5))));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactThinLens.FocalFromDistances(obj, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactThinLens.FocalFromDistances(default, image));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactThinLens.FocalFromDistances(obj, new ImageDistance(new ExactRational(-1, 3))));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactThinLens.ObjectFromImage(default, image));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactThinLens.ObjectFromImage(focal, default));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactThinLens.ObjectFromImage(focal, image));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactThinLens.MagnificationFromDistances(default, image));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactThinLens.MagnificationFromDistances(obj, default));
    }

    [TestMethod]
    public void VirtualObjectInverseRefusesWithoutDiscardingSignedImage()
    {
        var focal = new FocalLength(new ExactRational(1, 10));
        var virtualObjectCase = new ImageDistance(new ExactRational(1, 20));
        Assert.ThrowsExactly<ArgumentException>(() => ExactThinLens.ObjectFromImage(focal, virtualObjectCase));
        var realObject = new ObjectDistance(new ExactRational(1, 20));
        var expectedImage = new ImageDistance(new ExactRational(-1, 10));
        var expectedMagnification = new TransverseMagnification(new ExactRational(2, 1));
        Assert.AreEqual(expectedImage, ExactThinLens.ImageFromObject(focal, realObject));
        Assert.AreEqual(realObject, ExactThinLens.ObjectFromImage(focal, expectedImage));
        Assert.AreEqual(expectedMagnification, ExactThinLens.MagnificationFromDistances(realObject, expectedImage));
    }

    [TestMethod]
    public void CheckedBudgetRejectsOversizedOperandsAndProductsWithoutPartialResults()
    {
        var huge = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        var one = ExactRational.One;
        var f = new FocalLength(huge);
        var o = new ObjectDistance(huge);
        var i = new ImageDistance(huge);
        Assert.ThrowsExactly<ArithmeticException>(() => ExactThinLens.ImageFromObject(f, new ObjectDistance(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactThinLens.ImageFromObject(new FocalLength(one), o));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactThinLens.FocalFromDistances(o, new ImageDistance(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactThinLens.ObjectFromImage(new FocalLength(one), i));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactThinLens.MagnificationFromDistances(new ObjectDistance(one), i));
        var bounded = new ExactRational(BigInteger.One << 3000, BigInteger.One);
        Assert.ThrowsExactly<ArithmeticException>(() => ExactThinLens.ImageFromObject(new FocalLength(bounded), new ObjectDistance(bounded)));
        var expected = new TransverseMagnification(new ExactRational(-(BigInteger.One << 100), BigInteger.One));
        Assert.AreEqual(expected, ExactThinLens.MagnificationFromDistances(new ObjectDistance(one), new ImageDistance(new ExactRational(BigInteger.One << 100, BigInteger.One))));
    }

    [TestMethod]
    public void CompiledFacadeExposesOnlyFourTypedDirections()
    {
        var type = typeof(ExactThinLens);
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;
        Assert.IsTrue(type.IsPublic && type.IsAbstract && type.IsSealed);
        Assert.AreEqual(4, type.GetMethods(flags).Length);
        Verify("ImageFromObject", typeof(ImageDistance), typeof(FocalLength), typeof(ObjectDistance));
        Verify("FocalFromDistances", typeof(FocalLength), typeof(ObjectDistance), typeof(ImageDistance));
        Verify("ObjectFromImage", typeof(ObjectDistance), typeof(FocalLength), typeof(ImageDistance));
        Verify("MagnificationFromDistances", typeof(TransverseMagnification), typeof(ObjectDistance), typeof(ImageDistance));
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
        throw new InvalidOperationException("The pinned thin-lens reference fixture is required.");
    }
}
