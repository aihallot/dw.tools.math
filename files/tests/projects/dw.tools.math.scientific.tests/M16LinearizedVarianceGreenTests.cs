using System.Numerics;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16LinearizedVarianceGreenTests
{
    private const string OraclePath = "docs/planning/evidence/m16-metrology-reference-oracles-rs676.json";

    [TestMethod]
    public void AcceptsAllSevenFrozenVarianceCasesWithExactDimensions()
    {
        using var fixture = ReadFixture();
        int count = 0;
        foreach (var row in Cases(fixture).Where(x => ReadString(x, "expected") == "accept"))
        {
            var (inputs, matrix, sensitivities, output) = Decode(row);
            var result = LinearizedVariancePropagation.Propagate(inputs, matrix, sensitivities,
                output, "output", ReadString(row, "id"), "frozen fixture");
            Assert.AreEqual(new Quantity(ExactRational.ParseInvariant(ReadString(row, "expectedVariance")), output + output),
                result.Variance, ReadString(row, "id"));
            Assert.AreEqual(output, result.OutputDimension);
            Assert.AreEqual("output", result.OutputQuantityKind);
            Assert.AreEqual(ReadString(row, "id"), result.ModelId);
            count++;
        }
        Assert.AreEqual(7, count);
        Console.WriteLine("MATH-RS681-ORACLES|validVarianceFixtures=7|exact=true|dimensions=true|PASS");
    }

    [TestMethod]
    public void RefusesAllSixFrozenInvalidCovariancesIncludingPositiveSelectedProjection()
    {
        using var fixture = ReadFixture();
        int count = 0;
        foreach (var row in Cases(fixture).Where(x => ReadString(x, "expected") == "refuse"))
        {
            var (inputs, matrix, sensitivities, output) = Decode(row);
            Assert.ThrowsExactly<ArgumentException>(() =>
                LinearizedVariancePropagation.Propagate(inputs, matrix, sensitivities,
                    output, "output", ReadString(row, "id"), "frozen fixture"));
            count++;
        }
        Assert.AreEqual(6, count);
        Console.WriteLine("MATH-RS681-PSD|invalidFixtures=6|fullMatrixRequired=true|positiveProjectionInsufficient=true|PASS");
    }

    [TestMethod]
    public void PermutingInputRosterAndBothMatrixAxesPreservesVariance()
    {
        using var fixture = ReadFixture();
        var row = Cases(fixture).Single(x => ReadString(x, "id") == "three-positive-definite");
        var (inputs, matrix, sensitivities, output) = Decode(row);
        int[] order = [2, 0, 1];
        var permuted = new Quantity[3, 3];
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                permuted[i, j] = matrix[order[i], order[j]];
        var result = LinearizedVariancePropagation.Propagate(order.Select(i => inputs[i]).ToArray(),
            permuted, order.Select(i => sensitivities[i]).ToArray(), output, "output", "permuted", "test");
        Assert.AreEqual(new Quantity(new ExactRational(52, 1), DimensionVector.Scalar), result.Variance);
    }

    [TestMethod]
    public void AdmitsZeroPivotOnlyWithZeroRemainingRowAndSupportsAllZeroCovariance()
    {
        var inputs = new[] { Measure(ExactRational.Zero), Measure(new ExactRational(3, 1)) };
        Quantity[,] matrix = { { Scalar("0"), Scalar("0") }, { Scalar("0"), Scalar("9") } };
        var result = Propagate(inputs, matrix, [Scalar("5"), Scalar("-1")]);
        Assert.AreEqual(Scalar("9"), result.Variance);
        var allZero = Propagate([Measure(ExactRational.Zero)], new Quantity[,] { { Scalar("0") } }, [Scalar("7")]);
        Assert.AreEqual(Scalar("0"), allZero.Variance);
        matrix[0, 1] = Scalar("1");
        matrix[1, 0] = Scalar("1");
        Assert.ThrowsExactly<ArgumentException>(() => Propagate(inputs, matrix, [Scalar("0"), Scalar("1")]));
    }

    [TestMethod]
    public void NearSemidefiniteBoundaryIsExactRatherThanToleranceBased()
    {
        var inputs = new[] { Measure(ExactRational.One), Measure(ExactRational.One) };
        Quantity[,] matrix = { { Scalar("1"), Scalar("999/1000") }, { Scalar("999/1000"), Scalar("1") } };
        var result = Propagate(inputs, matrix, [Scalar("1"), Scalar("-1")]);
        Assert.AreEqual(Scalar("1/500"), result.Variance);
        matrix[0, 1] = Scalar("1001/1000");
        matrix[1, 0] = Scalar("1001/1000");
        Assert.ThrowsExactly<ArgumentException>(() => Propagate(inputs, matrix, [Scalar("1"), Scalar("0")]));
        Console.WriteLine("MATH-RS681-NEAR|exactPsdBoundary=true|noBinaryTolerance=true|PASS");
    }

    [TestMethod]
    public void SupportsEightInputsAndRejectsEmptyOversizedAndWrongShapes()
    {
        var inputs = Enumerable.Repeat(Measure(ExactRational.One), 8).ToArray();
        var matrix = new Quantity[8, 8];
        var sensitivities = Enumerable.Repeat(Scalar("1"), 8).ToArray();
        for (int i = 0; i < 8; i++)
            matrix[i, i] = Scalar("1");
        Assert.AreEqual(Scalar("8"), Propagate(inputs, matrix, sensitivities).Variance);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Propagate([], new Quantity[0, 0], []));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            Propagate(Enumerable.Repeat(inputs[0], 9).ToArray(), new Quantity[9, 9], new Quantity[9]));
        Assert.ThrowsExactly<ArgumentException>(() => Propagate(inputs, new Quantity[8, 7], sensitivities));
        Assert.ThrowsExactly<ArgumentException>(() => Propagate(inputs, matrix, new Quantity[7]));
        Assert.ThrowsExactly<ArgumentException>(() => Propagate([null!], new Quantity[1, 1], [Scalar("1")]));
        Assert.ThrowsExactly<ArgumentNullException>(() => Propagate(null!, matrix, sensitivities));
        Assert.ThrowsExactly<ArgumentNullException>(() => Propagate(inputs, null!, sensitivities));
        Assert.ThrowsExactly<ArgumentNullException>(() => Propagate(inputs, matrix, null!));
    }

    [TestMethod]
    public void RequiresEveryCovarianceAndSensitivityDimensionEvenForZero()
    {
        var length = DimensionVector.LengthDimension;
        var time = DimensionVector.TimeDimension;
        var inputs = new[] { Measure(ExactRational.One, length), Measure(ExactRational.One, time) };
        Quantity[,] matrix =
        {
            { new(ExactRational.One, length + length), new(ExactRational.Zero, length + time) },
            { new(ExactRational.Zero, time + length), new(ExactRational.One, time + time) }
        };
        Quantity[] sensitivities = [new(ExactRational.Zero, DimensionVector.Scalar), new(ExactRational.One, length - time)];
        var good = LinearizedVariancePropagation.Propagate(inputs, matrix, sensitivities, length, "length", "model", "test");
        Assert.AreEqual(new Quantity(ExactRational.One, length + length), good.Variance);
        matrix[0, 1] = Scalar("0");
        Assert.ThrowsExactly<ArgumentException>(() =>
            LinearizedVariancePropagation.Propagate(inputs, matrix, sensitivities, length, "length", "model", "test"));
        matrix[0, 1] = new(ExactRational.Zero, length + time);
        sensitivities[0] = new(ExactRational.Zero, time);
        Assert.ThrowsExactly<ArgumentException>(() =>
            LinearizedVariancePropagation.Propagate(inputs, matrix, sensitivities, length, "length", "model", "test"));
    }

    [TestMethod]
    public void EnforcesOutputDomainAndCallerModelMetadata()
    {
        var inputs = new[] { Measure(ExactRational.One) };
        var matrix = new Quantity[,] { { Scalar("1") } };
        Quantity[] sensitivities = [Scalar("1")];
        Assert.ThrowsExactly<ArgumentException>(() => LinearizedVariancePropagation.Propagate(inputs, matrix,
            sensitivities, DimensionVector.TemperatureDimension, "temperature", "model", "test"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => LinearizedVariancePropagation.Propagate(inputs, matrix,
            sensitivities, new DimensionVector(33, 0, 0, 0, 0, 0, 0), "output", "model", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => LinearizedVariancePropagation.Propagate(inputs, matrix,
            sensitivities, DimensionVector.Scalar, "bad kind", "model", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => LinearizedVariancePropagation.Propagate(inputs, matrix,
            sensitivities, DimensionVector.Scalar, "scalar", new string('a', 129), "test"));
        Assert.ThrowsExactly<ArgumentNullException>(() => LinearizedVariancePropagation.Propagate(inputs, matrix,
            sensitivities, DimensionVector.Scalar, "scalar", null!, "test"));
        Assert.ThrowsExactly<ArgumentException>(() => LinearizedVariancePropagation.Propagate(inputs, matrix,
            sensitivities, DimensionVector.Scalar, "scalar", "model", " "));
    }

    [TestMethod]
    public void CopiesInputsSensitivitiesAndOriginalCovarianceBeforeElimination()
    {
        var first = Measure(new ExactRational(2, 1));
        var second = Measure(new ExactRational(3, 1));
        QuantityWithStandardUncertainty[] inputs = [first, second];
        Quantity[,] matrix = { { Scalar("4"), Scalar("3") }, { Scalar("3"), Scalar("9") } };
        Quantity[] sensitivities = [Scalar("1"), Scalar("1")];
        var result = Propagate(inputs, matrix, sensitivities);
        inputs[0] = second;
        matrix[0, 1] = Scalar("0");
        sensitivities[0] = Scalar("99");
        Assert.AreSame(first, result.Inputs[0]);
        Assert.AreEqual(Scalar("3"), result.CovarianceRowMajor[1]);
        Assert.AreEqual(Scalar("9"), result.CovarianceRowMajor[3]);
        Assert.AreEqual(Scalar("1"), result.Sensitivities[0]);
        Assert.AreEqual(Scalar("19"), result.Variance);
        Assert.AreEqual("test-model", result.ModelId);
        Assert.AreEqual("caller declaration", result.Provenance);
        Console.WriteLine("MATH-RS681-SNAPSHOT|inputsCopied=true|covarianceUnmodified=true|PASS");
    }

    [TestMethod]
    public void BoundsAllOperandsAndExactIntermediateArithmeticWithoutPartialResults()
    {
        var inputs = new[] { Measure(ExactRational.One) };
        var matrix = new Quantity[,] { { Scalar("1") } };
        var over = new Quantity(new ExactRational(BigInteger.One << 4096, 1), DimensionVector.Scalar);
        Assert.ThrowsExactly<ArithmeticException>(() => Propagate(inputs, matrix, [over]));
        Assert.ThrowsExactly<ArithmeticException>(() => Propagate(inputs, new Quantity[,] { { over } }, [Scalar("0")]));
        var large = new Quantity(new ExactRational(BigInteger.One << 2048, 1), DimensionVector.Scalar);
        Assert.ThrowsExactly<ArithmeticException>(() => Propagate(inputs, matrix, [large]));
        Assert.ThrowsExactly<ArithmeticException>(() => Propagate([Measure(large.Value)], matrix, [Scalar("0")]));
        var edge = new Quantity(new ExactRational(BigInteger.One << 2046, 1), DimensionVector.Scalar);
        var result = Propagate(inputs, matrix, [edge]);
        Assert.AreEqual(new Quantity(new ExactRational(BigInteger.One << 4092, 1), DimensionVector.Scalar), result.Variance);
        Console.WriteLine("MATH-RS681-BUDGET|inputAndIntermediateRefusals=true|nearBoundaryExact=true|PASS");
    }

    private static LinearizedVarianceResult Propagate(QuantityWithStandardUncertainty[] inputs,
        Quantity[,] matrix, Quantity[] sensitivities) =>
        LinearizedVariancePropagation.Propagate(inputs, matrix, sensitivities, DimensionVector.Scalar,
            "scalar", "test-model", "caller declaration");

    private static QuantityWithStandardUncertainty Measure(ExactRational uncertainty, DimensionVector? dimension = null)
    {
        var d = dimension ?? DimensionVector.Scalar;
        return new(new Quantity(ExactRational.One, d), new Quantity(uncertainty, d), "input", "test fixture");
    }

    private static Quantity Scalar(string value) => new(ExactRational.ParseInvariant(value), DimensionVector.Scalar);
    private static string ReadString(JsonElement row, string property) => row.GetProperty(property).GetString()!;
    private static JsonElement.ArrayEnumerator Cases(JsonDocument fixture) =>
        fixture.RootElement.GetProperty("covariance").GetProperty("cases").EnumerateArray();

    private static (QuantityWithStandardUncertainty[] Inputs, Quantity[,] Matrix, Quantity[] Sensitivities, DimensionVector Output)
        Decode(JsonElement row)
    {
        var matrixRows = row.GetProperty("matrix").EnumerateArray().ToArray();
        int count = matrixRows.Length;
        var dimensions = row.TryGetProperty("inputDimensions", out var declaredDimensions)
            ? declaredDimensions.EnumerateArray().Select(ReadDimension).ToArray()
            : Enumerable.Repeat(DimensionVector.Scalar, count).ToArray();
        var output = row.TryGetProperty("outputDimension", out var declaredOutput)
            ? ReadDimension(declaredOutput) : DimensionVector.Scalar;
        var uncertainties = row.TryGetProperty("standardUncertainties", out var declaredUncertainties)
            ? declaredUncertainties.EnumerateArray().Select(x => ExactRational.ParseInvariant(x.GetString()!)).ToArray()
            // The negative-diagonal refusal fixture has no declared uncertainties.
            : Enumerable.Repeat(ExactRational.Zero, count).ToArray();
        var inputs = uncertainties.Select((u, i) => Measure(u, dimensions[i])).ToArray();
        var matrix = new Quantity[count, count];
        for (int i = 0; i < count; i++)
        {
            var cells = matrixRows[i].EnumerateArray().ToArray();
            for (int j = 0; j < count; j++)
                matrix[i, j] = new(ExactRational.ParseInvariant(cells[j].GetString()!), dimensions[i] + dimensions[j]);
        }
        var sensitivities = row.GetProperty("sensitivities").EnumerateArray().Select((x, i) =>
            new Quantity(ExactRational.ParseInvariant(x.GetString()!), output - dimensions[i])).ToArray();
        return (inputs, matrix, sensitivities, output);
    }

    private static DimensionVector ReadDimension(JsonElement value)
    {
        var d = value.EnumerateArray().Select(x => x.GetInt32()).ToArray();
        return new(d[0], d[1], d[2], d[3], d[4], d[5], d[6], d[7]);
    }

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
        throw new InvalidOperationException("The pinned metrology reference fixture is required.");
    }
}
