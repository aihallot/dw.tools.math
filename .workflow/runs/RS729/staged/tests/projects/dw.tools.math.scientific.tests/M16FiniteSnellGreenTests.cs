using System.Numerics;
using System.Reflection;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16FiniteSnellGreenTests
{
    private const string ReferencePath = "docs/planning/evidence/m16-thermal-optical-acoustic-reference-oracles-rs721.json";
    private const string ContractPath = "docs/planning/evidence/m16-snell-numerical-contract-oracles-rs728.json";
    private static readonly ExactRational One = ExactRational.One;
    private static readonly ExactRational Zero = ExactRational.Zero;

    [TestMethod]
    public void ActualFacadeMatchesAllFourOriginalSnellRows()
    {
        using var document = ReadFixture(ReferencePath);
        var family = document.RootElement.GetProperty("refraction");
        var tolerance = family.GetProperty("absoluteTolerance").GetDouble();
        var rows = family.GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(4, rows.Length);
        foreach (var row in rows)
            CheckSuccess(Evaluate(row), row.GetProperty("transmittedSine").GetDouble(),
                row.GetProperty("transmittedRadians").GetDouble(), tolerance, tolerance, Text(row, "id"));
    }

    [TestMethod]
    public void ActualFacadeDistinguishesAllTenConditioningRowsAndReturnsNoPartialRefusal()
    {
        using var document = ReadFixture(ContractPath);
        var tolerance = document.RootElement.GetProperty("policy").GetProperty("sineAbsoluteTolerance").GetDouble();
        var rows = document.RootElement.GetProperty("conditioningRows").EnumerateArray().ToArray();
        Assert.AreEqual(10, rows.Length);
        int success = 0, near = 0, reflection = 0;
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var actual = Evaluate(row);
            switch (Text(row, "expectedStatus"))
            {
                case "Success":
                    success++;
                    CheckSuccess(actual, row.GetProperty("transmittedSine").GetDouble(),
                        row.GetProperty("transmittedRadians").GetDouble(), tolerance,
                        row.GetProperty("angleAbsoluteTolerance").GetDouble(), id);
                    break;
                case "NearCritical":
                    near++;
                    CheckRefusal(FiniteSnellStatus64.NearCritical, actual, id);
                    break;
                case "TotalInternalReflection":
                    reflection++;
                    CheckRefusal(FiniteSnellStatus64.TotalInternalReflection, actual, id);
                    break;
                default: Assert.Fail("Unexpected fixture status: " + id); break;
            }
        }
        Assert.AreEqual(6, success);
        Assert.AreEqual(2, near);
        Assert.AreEqual(2, reflection);
        Console.WriteLine("MATH-RS729-SNELL-FROZEN|original=4|conditioning=10|success=10|nearCritical=2|tir=2|PASS");
    }

    [TestMethod]
    public void OriginalRefusalWitnessesAndExactDomainBoundariesAreEnforced()
    {
        using var document = ReadFixture(ReferencePath);
        var rows = document.RootElement.GetProperty("expectedRefusals").EnumerateArray()
            .Where(x => Text(x, "model") == "snell").ToArray();
        Assert.AreEqual(3, rows.Length);
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var values = row.GetProperty("operands").EnumerateArray()
                .Select(x => ExactRational.ParseInvariant(x.GetString()!)).ToArray();
            switch (id)
            {
                case "negative-incidence":
                case "beyond-forward-incidence":
                    CheckRefusal(FiniteSnellStatus64.InvalidInput, Evaluate(One, One, values[0]), id);
                    break;
                case "total-internal-reflection":
                    CheckRefusal(FiniteSnellStatus64.TotalInternalReflection,
                        Evaluate(values[0], values[1], values[2]), id);
                    break;
                default: Assert.Fail("Unexpected refusal " + id); break;
            }
        }
        CheckRefusal(FiniteSnellStatus64.InvalidInput, Evaluate(Zero, One, Zero), "zero incident index");
        CheckRefusal(FiniteSnellStatus64.InvalidInput, Evaluate(One, Zero, Zero), "zero transmitted index");
        CheckRefusal(FiniteSnellStatus64.InvalidInput,
            Evaluate(One, One, new ExactRational(1570796326794897L, 1000000000000000L)), "forward upper witness");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new RefractiveIndex(new ExactRational(-1, 1)));
        CheckRefusal(FiniteSnellStatus64.OutsideQualifiedRange,
            Evaluate(new ExactRational(1, 17), One, Zero), "below minimum index");
        CheckRefusal(FiniteSnellStatus64.OutsideQualifiedRange,
            Evaluate(One, new ExactRational(17, 1), Zero), "above maximum index");
        CheckRefusal(FiniteSnellStatus64.OutsideQualifiedRange,
            Evaluate(One, One, new ExactRational(1500001, 1000000)), "beyond qualified incidence");
        CheckSuccess(Evaluate(new ExactRational(1, 16), new ExactRational(16, 1), Zero),
            0d, 0d, 0d, 0d, "inclusive index limits");
    }

    [TestMethod]
    public void ConversionChecksApplyToPrimitivesAndTheNormalizedExactRatio()
    {
        var within = new ExactRational(1, (BigInteger.One << 53) - BigInteger.One);
        var above = new ExactRational(1, BigInteger.One << 53);
        var accepted = Evaluate(One, One, within);
        Assert.IsTrue(accepted.Succeeded);
        Assert.IsTrue(accepted.TransmittedSine is > 0d && accepted.TransmittedRadians is > 0d);
        CheckRefusal(FiniteSnellStatus64.ConversionRefused, Evaluate(One, One, above), "54-bit angle");
        var wideIndex = new ExactRational((BigInteger.One << 53) + BigInteger.One,
            (BigInteger.One << 53) - BigInteger.One);
        CheckRefusal(FiniteSnellStatus64.ConversionRefused, Evaluate(wideIndex, One, Zero), "wide index at normal incidence");
        var first = new ExactRational(134217729, 134217728);
        var second = new ExactRational(134217731, 134217727);
        CheckRefusal(FiniteSnellStatus64.ConversionRefused, Evaluate(first, second, Zero), "wide derived ratio at normal incidence");
        CheckSuccess(Evaluate(new ExactRational(3, 2), new ExactRational(3, 2), Zero),
            0d, 0d, 0d, 0d, "normalized ratio");
    }

    [TestMethod]
    public void ExactResourceLimitPrecedesConversionAndRangeComparisons()
    {
        var within = new ExactRational(1, BigInteger.One << 4095);
        var above = new ExactRational(1, BigInteger.One << 4096);
        CheckRefusal(FiniteSnellStatus64.ConversionRefused, Evaluate(One, One, within), "4096-bit angle");
        CheckRefusal(FiniteSnellStatus64.ResourceLimit, Evaluate(One, One, above), "4097-bit angle");
        CheckRefusal(FiniteSnellStatus64.ResourceLimit, Evaluate(above, One, Zero), "oversized incident index");
        CheckRefusal(FiniteSnellStatus64.ResourceLimit, Evaluate(One, above, Zero), "oversized transmitted index");
        CheckRefusal(FiniteSnellStatus64.InvalidInput, Evaluate(Zero, One, above), "simple sign check precedes resource");
    }

    [TestMethod]
    public void PreCancelledCallNeverReturnsValuesEvenForInvalidOrNormalIncidence()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        CheckRefusal(FiniteSnellStatus64.Cancelled,
            Evaluate(One, One, Zero, cancellation.Token), "normal incidence");
        CheckRefusal(FiniteSnellStatus64.Cancelled,
            Evaluate(Zero, Zero, new ExactRational(-1, 1), cancellation.Token), "invalid inputs");
        CheckRefusal(FiniteSnellStatus64.Cancelled,
            Evaluate(new ExactRational(3, 2), One, One, cancellation.Token), "TIR candidate");
    }

    [TestMethod]
    public void PublicFacadeResultAndStatusPreserveTheFrozenTypedContract()
    {
        using var document = ReadFixture(ContractPath);
        var p = document.RootElement.GetProperty("policy");
        var expectedRuleId = Text(p, "ruleId");
        var actualRuleId = FiniteSnellRefraction64.RuleId;
        var expectedInverseProviderId = Text(p, "inverseProviderId");
        var actualInverseProviderId = FiniteSnellRefraction64.InverseProviderIdentity;
        Assert.AreEqual(expectedRuleId, actualRuleId);
        Assert.AreEqual(expectedInverseProviderId, actualInverseProviderId);
        CollectionAssert.AreEqual(p.GetProperty("expectedStatuses").EnumerateArray().Select(x => x.GetString()!).ToArray(),
            Enum.GetNames<FiniteSnellStatus64>());
        CollectionAssert.AreEqual(Enumerable.Range(1, 10).ToArray(),
            Enum.GetValues<FiniteSnellStatus64>().Select(x => (int)x).ToArray());
        const BindingFlags facadeFlags = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var facade = typeof(FiniteSnellRefraction64);
        Assert.IsTrue(facade.IsPublic && facade.IsAbstract && facade.IsSealed);
        Assert.AreEqual(1, facade.GetMethods(facadeFlags).Length);
        var method = facade.GetMethod("Transmit", [typeof(RefractiveIndex), typeof(RefractiveIndex),
            typeof(PlaneAngle), typeof(CancellationToken)]);
        Assert.IsNotNull(method);
        Assert.AreEqual(typeof(FiniteSnellResult64), method.ReturnType);
        Assert.IsFalse(method.IsGenericMethod);
        Assert.IsTrue(method.GetParameters()[3].IsOptional);
        const BindingFlags resultFlags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly;
        var result = typeof(FiniteSnellResult64);
        Assert.IsTrue(result.IsPublic && result.IsSealed && result.IsClass);
        Assert.AreEqual(0, result.GetConstructors(resultFlags).Length);
        Assert.AreEqual(8, result.GetProperties(resultFlags).Length);
        Verify("Status", typeof(FiniteSnellStatus64));
        Verify("RuleId", typeof(string));
        Verify("SineProviderId", typeof(string));
        Verify("InverseProviderId", typeof(string));
        Verify("TransmittedSine", typeof(double?));
        Verify("TransmittedRadians", typeof(double?));
        Verify("ErrorBoundGuaranteed", typeof(bool));
        Verify("Succeeded", typeof(bool));
        void Verify(string name, Type expectedType)
        {
            var property = result.GetProperty(name, resultFlags);
            Assert.IsNotNull(property, name);
            Assert.AreEqual(expectedType, property.PropertyType, name);
            Assert.IsNull(property.SetMethod, name);
        }
    }

    private static FiniteSnellResult64 Evaluate(JsonElement row) =>
        Evaluate(R(row, "n1"), R(row, "n2"), R(row, "incidentRadians"));

    private static FiniteSnellResult64 Evaluate(ExactRational n1, ExactRational n2, ExactRational radians,
        CancellationToken token = default) =>
        FiniteSnellRefraction64.Transmit(new RefractiveIndex(n1), new RefractiveIndex(n2), new PlaneAngle(radians), token);

    private static void CheckIdentity(FiniteSnellResult64 result, string id)
    {
        Assert.AreEqual("dw-math-finite-snell-forward-1", result.RuleId, id);
        Assert.AreEqual("dw-math-managed-bcl-special-1", result.SineProviderId, id);
        Assert.AreEqual("dw-math-managed-bcl-asin-real-1", result.InverseProviderId, id);
        Assert.IsFalse(result.ErrorBoundGuaranteed, id);
    }

    private static void CheckSuccess(FiniteSnellResult64 actual, double expectedSine, double expectedRadians,
        double sineTolerance, double angleTolerance, string id)
    {
        CheckIdentity(actual, id);
        Assert.AreEqual(FiniteSnellStatus64.Success, actual.Status, id);
        Assert.IsTrue(actual.Succeeded, id);
        Assert.IsNotNull(actual.TransmittedSine, id);
        Assert.IsNotNull(actual.TransmittedRadians, id);
        Assert.AreEqual(expectedSine, actual.TransmittedSine!.Value, sineTolerance, id);
        Assert.AreEqual(expectedRadians, actual.TransmittedRadians!.Value, angleTolerance, id);
    }

    private static void CheckRefusal(FiniteSnellStatus64 expected, FiniteSnellResult64 actual, string id)
    {
        CheckIdentity(actual, id);
        Assert.AreEqual(expected, actual.Status, id);
        Assert.IsFalse(actual.Succeeded, id);
        Assert.IsNull(actual.TransmittedSine, id);
        Assert.IsNull(actual.TransmittedRadians, id);
    }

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
        throw new InvalidOperationException("The pinned Snell reference fixture is required.");
    }
}
