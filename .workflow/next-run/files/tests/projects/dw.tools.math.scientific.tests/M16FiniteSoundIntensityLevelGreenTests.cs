using System.Numerics;
using System.Reflection;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16FiniteSoundIntensityLevelGreenTests
{
    private const string ReferencePath = "docs/planning/evidence/m16-thermal-optical-acoustic-reference-oracles-rs721.json";
    private const string ContractPath = "docs/planning/evidence/m16-sound-intensity-level-contract-oracles-rs730.json";
    private const string ReferenceId = "caller.sound.reference-1";
    private const string ForwardRule = "dw-math-finite-sound-intensity-level-forward-1";
    private const string InverseRule = "dw-math-finite-sound-intensity-level-inverse-1";
    private static readonly ExactRational One = ExactRational.One;
    private static readonly ExactRational Zero = ExactRational.Zero;

    [TestMethod]
    public void ActualDirectionsMatchAllSixRetainedReferenceRows()
    {
        using var document = ReadFixture(ReferencePath);
        var family = document.RootElement.GetProperty("soundLevel");
        var dbTolerance = family.GetProperty("absoluteToleranceDb").GetDouble();
        var ratioTolerance = family.GetProperty("absoluteToleranceRatio").GetDouble();
        var rows = family.GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(6, rows.Length);
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var input = R(row, "intensity");
            var reference = R(row, "referenceIntensity");
            var expectedDb = row.GetProperty("levelDb").GetDouble();
            var expectedRatio = Binary(R(row, "ratio"));
            var forward = Forward(input, reference);
            CheckSuccess(forward, ForwardRule, reference, ReferenceId, id);
            Assert.AreEqual(expectedDb, forward.Decibels!.Value, dbTolerance, id);
            Assert.AreEqual(expectedRatio, forward.Ratio!.Value, ratioTolerance, id);
            Assert.AreEqual(Binary(input), forward.IntensityWattsPerSquareMetre!.Value, 0d, id);
            var inverse = Inverse(expectedDb, reference);
            CheckSuccess(inverse, InverseRule, reference, ReferenceId, id);
            Assert.AreEqual(expectedDb, inverse.Decibels!.Value, 0d, id);
            Assert.AreEqual(expectedRatio, inverse.Ratio!.Value, ratioTolerance, id);
            CheckRelative(Binary(input), inverse.IntensityWattsPerSquareMetre!.Value, 2e-13, id);
        }
    }

    [TestMethod]
    public void TenFrozenForwardRowsExerciseActualDecadeReduction()
    {
        using var doc = ReadFixture(ContractPath);
        var p = doc.RootElement.GetProperty("policy");
        var tolerance = p.GetProperty("dbAbsoluteTolerance").GetDouble();
        var rows = doc.RootElement.GetProperty("forwardRows").EnumerateArray().ToArray();
        Assert.AreEqual(10, rows.Length);
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var reference = R(row, "referenceIntensity");
            var input = R(row, "intensity");
            var actual = Forward(input, reference);
            CheckSuccess(actual, ForwardRule, reference, ReferenceId, id);
            var expectedDb = row.GetProperty("levelDb").GetDouble();
            Assert.AreEqual(expectedDb, actual.Decibels!.Value, tolerance, id);
            CheckRelative(Binary(R(row, "ratio")), actual.Ratio!.Value, 2e-13, id);
            Assert.AreEqual(Binary(input), actual.IntensityWattsPerSquareMetre!.Value, 0d, id);
        }
        Console.WriteLine("MATH-RS731-LEVEL-FORWARD|rows=10|actualFacade=true|PASS");
    }

    [TestMethod]
    public void NineFrozenInverseRowsExerciseActualBoundedReconstruction()
    {
        using var doc = ReadFixture(ContractPath);
        var tolerance = doc.RootElement.GetProperty("policy").GetProperty("inverseRelativeTolerance").GetDouble();
        var rows = doc.RootElement.GetProperty("inverseRows").EnumerateArray().ToArray();
        Assert.AreEqual(9, rows.Length);
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var reference = R(row, "referenceIntensity");
            var expectedDb = row.GetProperty("levelDb").GetDouble();
            var actual = Inverse(expectedDb, reference);
            CheckSuccess(actual, InverseRule, reference, ReferenceId, id);
            Assert.AreEqual(expectedDb, actual.Decibels!.Value, 0d, id);
            CheckRelative(row.GetProperty("ratio").GetDouble(), actual.Ratio!.Value, tolerance, id);
            CheckRelative(row.GetProperty("intensity").GetDouble(), actual.IntensityWattsPerSquareMetre!.Value, tolerance, id);
        }
        Console.WriteLine("MATH-RS731-LEVEL-INVERSE|rows=9|actualFacade=true|PASS");
    }

    [TestMethod]
    public void OriginalRefusalsAndNonfiniteLevelsRemainNonpartial()
    {
        using var doc = ReadFixture(ReferencePath);
        var rows = doc.RootElement.GetProperty("expectedRefusals").EnumerateArray()
            .Where(x => Text(x, "model") == "sound-level").ToArray();
        Assert.AreEqual(3, rows.Length);
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var value = ExactRational.ParseInvariant(row.GetProperty("operands")[0].GetString()!);
            switch (id)
            {
                case "zero-intensity-log":
                    CheckRefusal(FiniteSoundIntensityLevelStatus64.InvalidInput, Forward(value, One),
                        ForwardRule, One, ReferenceId, id);
                    break;
                case "zero-reference-log":
                    CheckRefusal(FiniteSoundIntensityLevelStatus64.InvalidInput, Forward(One, value),
                        ForwardRule, value, ReferenceId, id);
                    break;
                case "negative-intensity-log":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new AcousticIntensity(value));
                    break;
                default: Assert.Fail("Unexpected refusal " + id); break;
            }
        }
        foreach (var db in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity })
            CheckRefusal(FiniteSoundIntensityLevelStatus64.InvalidInput, Inverse(db, One),
                InverseRule, One, ReferenceId, "nonfinite dB");
        CheckRefusal(FiniteSoundIntensityLevelStatus64.InvalidInput, Inverse(0d, Zero),
            InverseRule, Zero, ReferenceId, "zero reference");
    }

    [TestMethod]
    public void ExactRatioAndReceivedDbEndpointsAreInclusiveWithoutClamping()
    {
        var min = new ExactRational(1, 1000000000000L);
        var max = new ExactRational(1000000000000L, 1);
        var lower = Forward(min, One);
        var upper = Forward(max, One);
        CheckSuccess(lower, ForwardRule, One, ReferenceId, "minimum ratio");
        CheckSuccess(upper, ForwardRule, One, ReferenceId, "maximum ratio");
        Assert.AreEqual(-120d, lower.Decibels!.Value);
        Assert.AreEqual(120d, upper.Decibels!.Value);
        CheckRefusal(FiniteSoundIntensityLevelStatus64.OutsideQualifiedRange,
            Forward(new ExactRational(1, 1000000000001L), One), ForwardRule, One, ReferenceId, "below minimum ratio");
        CheckRefusal(FiniteSoundIntensityLevelStatus64.OutsideQualifiedRange,
            Forward(new ExactRational(1000000000001L, 1), One), ForwardRule, One, ReferenceId, "above maximum ratio");
        CheckSuccess(Inverse(-120d, One), InverseRule, One, ReferenceId, "minimum dB");
        CheckSuccess(Inverse(120d, One), InverseRule, One, ReferenceId, "maximum dB");
        CheckRefusal(FiniteSoundIntensityLevelStatus64.OutsideQualifiedRange,
            Inverse(global::System.Math.BitDecrement(-120d), One), InverseRule, One, ReferenceId, "below minimum dB");
        CheckRefusal(FiniteSoundIntensityLevelStatus64.OutsideQualifiedRange,
            Inverse(global::System.Math.BitIncrement(120d), One), InverseRule, One, ReferenceId, "above maximum dB");
        var tiny = Inverse(double.Epsilon, One);
        CheckSuccess(tiny, InverseRule, One, ReferenceId, "tiny positive received level");
        Assert.AreEqual(double.Epsilon, tiny.Decibels!.Value);
        Assert.AreEqual(1d, tiny.Ratio!.Value);
    }

    [TestMethod]
    public void ExactResourcePrimitiveAndReducedMantissaBoundariesRemainDistinct()
    {
        var largest = (BigInteger.One << 53) - BigInteger.One;
        var small = new ExactRational(1, largest);
        var wide = new ExactRational(1, BigInteger.One << 53);
        var atBudget = new ExactRational(1, BigInteger.One << 4095);
        var aboveBudget = new ExactRational(1, BigInteger.One << 4096);
        CheckSuccess(Forward(small, small), ForwardRule, small, ReferenceId, "53-bit unity");
        CheckSuccess(Inverse(0d, small), InverseRule, small, ReferenceId, "53-bit reference");
        CheckRefusal(FiniteSoundIntensityLevelStatus64.ConversionRefused,
            Forward(wide, wide), ForwardRule, wide, ReferenceId, "54-bit unity");
        CheckRefusal(FiniteSoundIntensityLevelStatus64.ConversionRefused,
            Inverse(0d, wide), InverseRule, wide, ReferenceId, "54-bit reference");
        CheckRefusal(FiniteSoundIntensityLevelStatus64.ConversionRefused,
            Inverse(0d, atBudget), InverseRule, atBudget, ReferenceId, "4096-bit reference");
        CheckRefusal(FiniteSoundIntensityLevelStatus64.ResourceLimit,
            Forward(aboveBudget, aboveBudget), ForwardRule, aboveBudget, ReferenceId, "4097-bit unity");
        CheckRefusal(FiniteSoundIntensityLevelStatus64.ResourceLimit,
            Inverse(0d, aboveBudget), InverseRule, aboveBudget, ReferenceId, "4097-bit reference");
        var first = new ExactRational(134217729, 134217728);
        var second = new ExactRational(134217731, 134217727);
        CheckRefusal(FiniteSoundIntensityLevelStatus64.ConversionRefused,
            Forward(first, second), ForwardRule, second, ReferenceId, "wide reduced mantissa");

        // A wide raw exact ratio is not itself a conversion failure when the normalized
        // mantissa and both primitives fit the selected 53-bit profile.
        var admittedInput = new ExactRational(1000000, 1);
        var admittedReference = new ExactRational(100000000000003L, 300000000000007L);
        var raw = admittedInput / admittedReference;
        Assert.IsTrue(raw.Numerator.GetBitLength() > 53);
        var actual = Forward(admittedInput, admittedReference);
        CheckSuccess(actual, ForwardRule, admittedReference, ReferenceId, "wide raw ratio");
        CheckRelative(Binary(admittedInput) / Binary(admittedReference), actual.Ratio!.Value, 2e-13, "wide raw ratio");
    }

    [TestMethod]
    public void ReferenceIdentityIsExplicitOrdinalBoundedAndNeverFabricated()
    {
        const string alternate = "Alt.Ref_2-User";
        var reference = new ExactRational(3, 7);
        CheckSuccess(Forward(One, reference, alternate), ForwardRule, reference, alternate, "alternate");
        CheckSuccess(Inverse(0d, reference, alternate), InverseRule, reference, alternate, "alternate inverse");
        var maximumId = new string('a', 128);
        CheckSuccess(Inverse(0d, reference, maximumId), InverseRule, reference, maximumId, "maximum identity");
        foreach (var invalid in new[] { null, "", " ", "ref with space", "référence", "ref/path", new string('a', 129) })
        {
            CheckRefusal(FiniteSoundIntensityLevelStatus64.InvalidInput, Forward(One, reference, invalid!),
                ForwardRule, reference, null, "invalid reference identity");
            CheckRefusal(FiniteSoundIntensityLevelStatus64.InvalidInput, Inverse(0d, reference, invalid!),
                InverseRule, reference, null, "invalid inverse identity");
        }
        CheckRefusal(FiniteSoundIntensityLevelStatus64.InvalidInput, Forward(Zero, reference, alternate),
            ForwardRule, reference, alternate, "valid metadata on refusal");
    }

    [TestMethod]
    public void CancellationPrecedesInvalidInputsAndRetainsOnlyAdmittedMetadata()
    {
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        CheckRefusal(FiniteSoundIntensityLevelStatus64.Cancelled,
            Forward(One, One, ReferenceId, cancelled.Token), ForwardRule, One, ReferenceId, "cancelled unity");
        CheckRefusal(FiniteSoundIntensityLevelStatus64.Cancelled,
            Forward(Zero, Zero, "invalid token", cancelled.Token), ForwardRule, Zero, null, "cancelled invalid");
        CheckRefusal(FiniteSoundIntensityLevelStatus64.Cancelled,
            Inverse(double.NaN, One, ReferenceId, cancelled.Token), InverseRule, One, ReferenceId, "cancelled inverse");
    }

    [TestMethod]
    public void PublicFacadeResultAndStatusPreserveTheFrozenTypedContract()
    {
        using var doc = ReadFixture(ContractPath);
        var p = doc.RootElement.GetProperty("policy");
        var expectedForward = Text(p, "forwardRuleId");
        var expectedInverse = Text(p, "inverseRuleId");
        var actualForward = FiniteSoundIntensityLevel64.ForwardRuleId;
        var actualInverse = FiniteSoundIntensityLevel64.InverseRuleId;
        Assert.AreEqual(expectedForward, actualForward);
        Assert.AreEqual(expectedInverse, actualInverse);
        CollectionAssert.AreEqual(p.GetProperty("expectedStatuses").EnumerateArray().Select(x => x.GetString()!).ToArray(),
            Enum.GetNames<FiniteSoundIntensityLevelStatus64>());
        CollectionAssert.AreEqual(Enumerable.Range(1, 8).ToArray(),
            Enum.GetValues<FiniteSoundIntensityLevelStatus64>().Select(x => (int)x).ToArray());

        const BindingFlags facadeFlags = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var facade = typeof(FiniteSoundIntensityLevel64);
        Assert.IsTrue(facade.IsPublic && facade.IsAbstract && facade.IsSealed);
        Assert.AreEqual(2, facade.GetMethods(facadeFlags).Length);
        VerifyMethod("FromIntensity", typeof(AcousticIntensity));
        VerifyMethod("FromDecibels", typeof(double));
        void VerifyMethod(string name, Type input)
        {
            var method = facade.GetMethod(name, [input, typeof(AcousticIntensity), typeof(string), typeof(CancellationToken)]);
            Assert.IsNotNull(method, name);
            Assert.AreEqual(typeof(FiniteSoundIntensityLevelResult64), method.ReturnType, name);
            Assert.IsFalse(method.IsGenericMethod, name);
            Assert.IsFalse(method.GetParameters()[2].IsOptional, name);
            Assert.IsTrue(method.GetParameters()[3].IsOptional, name);
        }

        const BindingFlags resultFlags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly;
        var result = typeof(FiniteSoundIntensityLevelResult64);
        Assert.IsTrue(result.IsPublic && result.IsClass && result.IsSealed);
        Assert.AreEqual(0, result.GetConstructors(resultFlags).Length);
        Assert.AreEqual(10, result.GetProperties(resultFlags).Length);
        VerifyProperty("Status", typeof(FiniteSoundIntensityLevelStatus64));
        VerifyProperty("RuleId", typeof(string));
        VerifyProperty("ProviderId", typeof(string));
        VerifyProperty("ReferenceId", typeof(string));
        VerifyProperty("ReferenceIntensity", typeof(AcousticIntensity));
        VerifyProperty("Decibels", typeof(double?));
        VerifyProperty("Ratio", typeof(double?));
        VerifyProperty("IntensityWattsPerSquareMetre", typeof(double?));
        VerifyProperty("ErrorBoundGuaranteed", typeof(bool));
        VerifyProperty("Succeeded", typeof(bool));
        void VerifyProperty(string name, Type expectedType)
        {
            var property = result.GetProperty(name, resultFlags);
            Assert.IsNotNull(property, name);
            Assert.AreEqual(expectedType, property.PropertyType, name);
            Assert.IsNull(property.SetMethod, name);
        }
    }

    private static FiniteSoundIntensityLevelResult64 Forward(ExactRational intensity, ExactRational reference,
        string id = ReferenceId, CancellationToken token = default) =>
        FiniteSoundIntensityLevel64.FromIntensity(new AcousticIntensity(intensity), new AcousticIntensity(reference), id, token);

    private static FiniteSoundIntensityLevelResult64 Inverse(double db, ExactRational reference,
        string id = ReferenceId, CancellationToken token = default) =>
        FiniteSoundIntensityLevel64.FromDecibels(db, new AcousticIntensity(reference), id, token);

    private static void CheckMetadata(FiniteSoundIntensityLevelResult64 actual, string rule, ExactRational reference,
        string? expectedId, string id)
    {
        Assert.AreEqual(rule, actual.RuleId, id);
        Assert.AreEqual("dw-math-managed-bcl-special-1", actual.ProviderId, id);
        Assert.AreEqual(expectedId, actual.ReferenceId, id);
        Assert.AreEqual(new AcousticIntensity(reference), actual.ReferenceIntensity, id);
        Assert.IsFalse(actual.ErrorBoundGuaranteed, id);
    }

    private static void CheckSuccess(FiniteSoundIntensityLevelResult64 actual, string rule, ExactRational reference,
        string expectedId, string id)
    {
        CheckMetadata(actual, rule, reference, expectedId, id);
        Assert.AreEqual(FiniteSoundIntensityLevelStatus64.Success, actual.Status, id);
        Assert.IsTrue(actual.Succeeded, id);
        Assert.IsNotNull(actual.Decibels, id);
        Assert.IsNotNull(actual.Ratio, id);
        Assert.IsNotNull(actual.IntensityWattsPerSquareMetre, id);
    }

    private static void CheckRefusal(FiniteSoundIntensityLevelStatus64 expected,
        FiniteSoundIntensityLevelResult64 actual, string rule, ExactRational reference, string? expectedId, string id)
    {
        CheckMetadata(actual, rule, reference, expectedId, id);
        Assert.AreEqual(expected, actual.Status, id);
        Assert.IsFalse(actual.Succeeded, id);
        Assert.IsNull(actual.Decibels, id);
        Assert.IsNull(actual.Ratio, id);
        Assert.IsNull(actual.IntensityWattsPerSquareMetre, id);
    }

    private static void CheckRelative(double expected, double actual, double tolerance, string id)
    {
        Assert.IsTrue(double.IsFinite(actual) && actual > 0d && expected > 0d, id);
        Assert.IsTrue(global::System.Math.Abs(actual / expected - 1d) <= tolerance, id);
    }

    private static double Binary(ExactRational value) => (double)value.Numerator / (double)value.Denominator;
    private static string Text(JsonElement row, string key) => row.GetProperty(key).GetString()!;
    private static ExactRational R(JsonElement row, string key) => ExactRational.ParseInvariant(Text(row, key));

    private static JsonDocument ReadFixture(string relativePath)
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var path = Path.Combine(directory.FullName, relativePath);
            if (File.Exists(Path.Combine(directory.FullName, "global.json")) && File.Exists(path))
                return JsonDocument.Parse(File.ReadAllText(path));
            directory = directory.Parent;
        }
        throw new InvalidOperationException("The pinned sound intensity level reference fixture is required.");
    }
}
