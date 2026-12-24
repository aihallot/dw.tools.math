using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

/// <summary>Existing logarithm/exponential substrate observations; no pH law or new provider admitted.</summary>
[TestClass]
public sealed class M16ChemicalPhSubstrateRedTests
{
    private const string OraclePath = "docs/planning/evidence/m16-chemical-quantities-reference-oracles-rs742.json";

    [TestMethod]
    public void ObserveNineFrozenPhRowsAgainstExistingManagedLogSubstrate()
    {
        using var doc = ReadFixture();
        var ph = doc.RootElement.GetProperty("ph");
        var tolerance = ph.GetProperty("absoluteTolerance").GetDouble();
        var direct = ph.GetProperty("activityRows").EnumerateArray().ToArray();
        var proxy = ph.GetProperty("idealConcentrationRows").EnumerateArray().ToArray();
        Assert.AreEqual(6, direct.Length);
        Assert.AreEqual(3, proxy.Length);
        var logTen = Observe(SpecialFunctionKind64.NaturalLogarithm, 10d);
        foreach (var row in direct) Check(row, "activity");
        foreach (var row in proxy) Check(row, "activityProxy");
        Console.WriteLine("MATH-RS742-PH-LOG-SUBSTRATE|rows=9|existingManaged=true|substrateOnly=true|PASS");

        void Check(JsonElement row, string key)
        {
            var exact = R(row, key);
            var input = (double)exact.Numerator / (double)exact.Denominator;
            var actual = -Observe(SpecialFunctionKind64.NaturalLogarithm, input) / logTen;
            Assert.AreEqual(row.GetProperty("ph").GetDouble(), actual, tolerance, Text(row, "id"));
        }
    }

    [TestMethod]
    public void ObserveManagedDomainRangeAndCancellationWithoutWideningProvider()
    {
        var logTen = Observe(SpecialFunctionKind64.NaturalLogarithm, 10d);
        Assert.AreEqual(2.995732273553991d, Observe(SpecialFunctionKind64.NaturalLogarithm, 20d), 1e-12d);
        Refuse(SpecialFunctionStatus64.UnsupportedDomain, SpecialFunctionKind64.NaturalLogarithm, 0d);
        Refuse(SpecialFunctionStatus64.UnsupportedDomain, SpecialFunctionKind64.NaturalLogarithm, -1d);
        Refuse(SpecialFunctionStatus64.OutsideQualifiedRange, SpecialFunctionKind64.NaturalLogarithm, global::System.Math.BitIncrement(20d));
        Refuse(SpecialFunctionStatus64.InvalidInput, SpecialFunctionKind64.NaturalLogarithm, double.NaN);
        // A mathematical pH of 14 makes the raw inverse exponent exceed the provider's limit.
        Refuse(SpecialFunctionStatus64.OutsideQualifiedRange, SpecialFunctionKind64.Exponential, -14d * logTen);
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        var cancelled = BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.NaturalLogarithm, 1d, cancellationToken: cts.Token);
        Assert.AreEqual(SpecialFunctionStatus64.Cancelled, cancelled.Status);
        Assert.IsFalse(cancelled.Succeeded);
        Assert.IsNull(cancelled.Value);
        Console.WriteLine("MATH-RS742-PH-SUBSTRATE-BOUNDARY|logMaximum=20|rawInverseRefused=true|nonpartial=true|providerUnchanged=true|PASS");
    }

    private static double Observe(SpecialFunctionKind64 kind, double argument)
    {
        var actual = BoundedSpecialFunctions64.EvaluateReal(kind, argument);
        Assert.AreEqual("dw-math-managed-bcl-special-1", actual.ProviderId);
        Assert.AreEqual("dw-math-bounded-special-functions-real-complex-1", actual.RuleId);
        Assert.IsTrue(actual.Succeeded);
        Assert.IsFalse(actual.ErrorBoundGuaranteed);
        Assert.IsNotNull(actual.Value);
        return actual.Value!.Value;
    }

    private static void Refuse(SpecialFunctionStatus64 expected, SpecialFunctionKind64 kind, double argument)
    {
        var actual = BoundedSpecialFunctions64.EvaluateReal(kind, argument);
        Assert.AreEqual(expected, actual.Status);
        Assert.IsFalse(actual.Succeeded);
        Assert.IsNull(actual.Value);
        Assert.IsFalse(actual.ErrorBoundGuaranteed);
    }

    private static string Text(JsonElement row, string key) => row.GetProperty(key).GetString()!;
    private static ExactRational R(JsonElement row, string key) => ExactRational.ParseInvariant(Text(row, key));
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
        throw new InvalidOperationException("The pinned chemical reference fixture is required.");
    }
}
