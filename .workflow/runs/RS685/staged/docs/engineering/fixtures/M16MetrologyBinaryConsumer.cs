using System.Numerics;
using System.Security.Cryptography;
using System.Text.Json;
using dw.quantities;
using Dw.Tools.Math.Ir;
using Dw.Tools.Math.Scientific;
using Dw.Tools.Math.Symbolics;

if (args.Length != 5) throw new ArgumentException("Expected oracle path and four exact package DLL SHA-256 values.");
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("M16-METROLOGY-BINARY: " + detail);
}
static string Text(JsonElement row, string key) =>
    row.GetProperty(key).GetString() ?? throw new InvalidDataException("Missing " + key);
static ExactRational Rational(string value) => ExactRational.ParseInvariant(value);
static DimensionVector Dimension(JsonElement value)
{
    var d = value.EnumerateArray().Select(x => x.GetInt32()).ToArray();
    Need(d.Length == 8, "dimension arity");
    return new(d[0], d[1], d[2], d[3], d[4], d[5], d[6], d[7]);
}
static ExactRational Scaled(JsonElement row, string field)
{
    var mantissa = ExactRational.ParseInvariantDecimal(Text(row, field));
    int power = row.GetProperty("power10").GetInt32();
    var scale = new ExactRational(BigInteger.Pow(10, System.Math.Abs(power)), BigInteger.One);
    return power >= 0 ? mantissa * scale : mantissa / scale;
}
static QuantityWithStandardUncertainty Measure(ExactRational value, ExactRational uncertainty, DimensionVector d) =>
    new(new Quantity(value, d), new Quantity(uncertainty, d), "declared-input", "frozen metrology fixture");

string[] ids = ["dw.quantities", "dw.tools.math.ir", "dw.tools.math.symbolics", "dw.tools.math.scientific"];
var assemblies = new[] { typeof(ExactSquareRoot).Assembly, typeof(IrNode).Assembly,
    typeof(SymbolicExactRealSolving).Assembly, typeof(QuantityWithStandardUncertainty).Assembly };
Need(assemblies.Distinct().Count() == ids.Length, "assembly ownership");
for (int i = 0; i < assemblies.Length; i++)
{
    var assembly = assemblies[i];
    Need(assembly.GetName().Name == ids[i], "assembly identity " + ids[i]);
    using var dll = File.OpenRead(assembly.Location);
    var hash = Convert.ToHexStringLower(SHA256.HashData(dll));
    Need(hash == args[i + 1], "loaded DLL SHA-256 " + ids[i]);
    Console.WriteLine("M16-METROLOGY-BINARY-LOADED|id=" + ids[i] + "|sha256=" + hash + "|PASS");
}
using var document = JsonDocument.Parse(File.ReadAllBytes(args[0]));
var corpus = document.RootElement;
var references = corpus.GetProperty("references").EnumerateArray()
    .ToDictionary(x => Text(x, "id"), StringComparer.Ordinal);
void CheckProvenance(PhysicalConstantDescriptor descriptor)
{
    var reference = references[descriptor.SourceId];
    Need(descriptor.SourceEdition == Text(reference, "edition") &&
        descriptor.SourceReference == Text(reference, "url") &&
        descriptor.Measurement.Provenance == descriptor.SourceId + " | " + descriptor.SourceEdition + " | " + descriptor.SourceReference,
        "provenance " + descriptor.Id);
}
var constantIds = new List<string>();
int defining = 0, measured = 0, derived = 0;
foreach (var row in corpus.GetProperty("constantRows").EnumerateArray())
{
    var id = Text(row, "id");
    var descriptor = PhysicalConstantCatalog.GetById(id);
    var measurement = descriptor.Measurement;
    var dimension = Dimension(row.GetProperty("dimension"));
    bool exact = row.GetProperty("exactDefinition").GetBoolean();
    Need(descriptor.Id == id && descriptor.SourceId == Text(row, "sourceId") &&
        descriptor.UnitText == Text(row, "unit") &&
        descriptor.Condition == (row.TryGetProperty("condition", out var condition) ? condition.GetString() : null) &&
        measurement.QuantityKind == Text(row, "kind") && descriptor.FactorIds.IsEmpty, "constant metadata " + id);
    Need(descriptor.Classification == (exact ? PhysicalConstantClassification.ExactDefining : PhysicalConstantClassification.MeasuredEstimate),
        "constant classification " + id);
    Need(measurement.Value == new Quantity(Scaled(row, "mantissa"), dimension) &&
        measurement.StandardUncertainty == new Quantity(Scaled(row, "standardUncertaintyMantissa"), dimension),
        "constant value/uncertainty " + id);
    Need(exact ? measurement.StandardUncertainty.Value == ExactRational.Zero :
        measurement.StandardUncertainty.Value > ExactRational.Zero, "constant uncertainty " + id);
    CheckProvenance(descriptor);
    if (exact) defining++; else measured++;
    constantIds.Add(id);
}
foreach (var row in corpus.GetProperty("derivedExact").EnumerateArray())
{
    var id = Text(row, "id");
    var descriptor = PhysicalConstantCatalog.GetById(id);
    var dimension = Dimension(row.GetProperty("dimension"));
    Need(descriptor.Classification == PhysicalConstantClassification.ExactDerived &&
        descriptor.UnitText == Text(row, "unit") && descriptor.SourceId == "si-2018-resolution-1" &&
        descriptor.Condition is null &&
        descriptor.FactorIds.SequenceEqual(row.GetProperty("factors").EnumerateArray().Select(x => x.GetString()!), StringComparer.Ordinal),
        "derived metadata " + id);
    Need(descriptor.Measurement.Value == new Quantity(ExactRational.ParseInvariantDecimal(Text(row, "expectedDecimal")), dimension) &&
        descriptor.Measurement.StandardUncertainty == new Quantity(ExactRational.Zero, dimension), "derived exact value " + id);
    CheckProvenance(descriptor);
    derived++;
    constantIds.Add(id);
}
Need(defining == 7 && measured == 3 && derived == 2 &&
    PhysicalConstantCatalog.All.Select(x => x.Id).SequenceEqual(constantIds, StringComparer.Ordinal), "constant roster");
int accepted = 0, refused = 0, roots = 0;
foreach (var row in corpus.GetProperty("covariance").GetProperty("cases").EnumerateArray())
{
    var id = Text(row, "id");
    var matrixRows = row.GetProperty("matrix").EnumerateArray().ToArray();
    int count = matrixRows.Length;
    var dimensions = row.TryGetProperty("inputDimensions", out var declaredDimensions)
        ? declaredDimensions.EnumerateArray().Select(Dimension).ToArray()
        : Enumerable.Repeat(DimensionVector.Scalar, count).ToArray();
    var outputDimension = row.TryGetProperty("outputDimension", out var declaredOutput)
        ? Dimension(declaredOutput) : DimensionVector.Scalar;
    var uncertainties = row.TryGetProperty("standardUncertainties", out var declaredUncertainties)
        ? declaredUncertainties.EnumerateArray().Select(x => Rational(x.GetString()!)).ToArray()
        : Enumerable.Repeat(ExactRational.Zero, count).ToArray();
    var inputs = uncertainties.Select((u, i) => Measure(ExactRational.One, u, dimensions[i])).ToArray();
    var matrix = new Quantity[count, count];
    for (int i = 0; i < count; i++)
    {
        var cells = matrixRows[i].EnumerateArray().ToArray();
        for (int j = 0; j < count; j++)
            matrix[i, j] = new(Rational(cells[j].GetString()!), dimensions[i] + dimensions[j]);
    }
    var sensitivities = row.GetProperty("sensitivities").EnumerateArray().Select((x, i) =>
        new Quantity(Rational(x.GetString()!), outputDimension - dimensions[i])).ToArray();
    bool shouldRefuse = Text(row, "expected") == "refuse";
    LinearizedVarianceResult? result = null;
    try
    {
        result = LinearizedVariancePropagation.Propagate(inputs, matrix, sensitivities, outputDimension,
            "declared-output", id, "frozen covariance fixture");
    }
    catch (ArgumentException error) when (shouldRefuse && error.GetType() == typeof(ArgumentException))
    {
        refused++;
        continue;
    }
    Need(!shouldRefuse && result is not null, "variance admission " + id);
    var propagation = result ?? throw new InvalidDataException("Missing variance " + id);
    Need(propagation.Variance == new Quantity(Rational(Text(row, "expectedVariance")), outputDimension + outputDimension) &&
        propagation.OutputDimension == outputDimension && propagation.ModelId == id &&
        propagation.OutputQuantityKind == "declared-output", "exact variance " + id);
    var root = StandardUncertaintyRoot.FromVariance(propagation);
    Need(ReferenceEquals(root.Propagation, propagation) && root.Radicand == propagation.Variance &&
        root.Dimension == outputDimension && root.QuantityKind == propagation.OutputQuantityKind, "root provenance/dimension " + id);
    string? exactRoot = id switch
    {
        "singular-perfect-cancellation" => "0",
        "mixed-electrical-independent" => "1/2",
        _ => null
    };
    if (exactRoot is not null)
        Need(root.IsRational && root.ExactRationalValue == new Quantity(Rational(exactRoot), outputDimension), "rational root " + id);
    else
        Need(!root.IsRational && root.ExactRationalValue is null, "radical root " + id);
    if (id == "mixed-electrical")
    {
        var presentation = root.ReportDecimalPlaces(4, DecimalRoundingMode.HalfEven);
        Need(presentation.Lexeme == "0.6083" && !presentation.IsExact &&
            presentation.RoundedValue == new Quantity(Rational("6083/10000"), outputDimension), "irrational root display");
    }
    if (id == "mixed-electrical-independent")
    {
        var presentation = root.ReportDecimalPlaces(4, DecimalRoundingMode.HalfEven);
        Need(presentation.Lexeme == "0.5000" && presentation.IsExact, "exact root display");
    }
    accepted++;
    roots++;
}
Need(accepted == 7 && refused == 6 && roots == 7, "covariance/root roster");
int reports = 0, errors = 0;
foreach (var row in corpus.GetProperty("reportingAndError").GetProperty("cases").EnumerateArray())
{
    var id = Text(row, "id");
    if (row.TryGetProperty("input", out var input))
    {
        var original = ExactRational.ParseInvariantDecimal(input.GetString()!);
        var expectedLexeme = Text(row, "expectedLexeme");
        if (row.TryGetProperty("decimalPlaces", out var places))
        {
            var fixedReport = MeasurementReporting.ReportDecimalPlaces(original, places.GetInt32(), DecimalRoundingMode.HalfEven);
            Need(fixedReport.Lexeme == expectedLexeme && fixedReport.OriginalValue == original &&
                fixedReport.RoundedValue == Rational(expectedLexeme) && fixedReport.SignificantFigures is null &&
                fixedReport.DecimalResolutionPower10 == -places.GetInt32(), "fixed report " + id);
        }
        if (row.TryGetProperty("declaredSignificantFigures", out var figures))
        {
            var significant = MeasurementReporting.ReportSignificantFigures(original, figures.GetInt32(), DecimalRoundingMode.HalfEven);
            Need(significant.Lexeme == expectedLexeme && significant.OriginalValue == original &&
                significant.RoundedValue == Rational(Text(row, "expectedMagnitude")) &&
                significant.SignificantFigures == figures.GetInt32(), "significant report " + id);
        }
        reports++;
    }
    else
    {
        var estimate = Measure(Rational(Text(row, "estimate")), Rational("99"), DimensionVector.Scalar);
        var reference = Measure(Rational(Text(row, "reference")), ExactRational.Zero, DimensionVector.Scalar);
        var error = ReferenceErrors.Calculate(estimate, reference);
        var relative = row.GetProperty("expectedRelativeError");
        Need(ReferenceEquals(error.Estimate, estimate) && ReferenceEquals(error.Reference, reference) &&
            error.AbsoluteError == new Quantity(Rational(Text(row, "expectedAbsoluteError")), DimensionVector.Scalar), "reference error " + id);
        Need(relative.ValueKind == JsonValueKind.Null
            ? !error.RelativeErrorDefined && error.RelativeError is null
            : error.RelativeErrorDefined && error.RelativeError == Rational(relative.GetString()!), "relative error " + id);
        errors++;
    }
}
Need(reports == 3 && errors == 3, "reporting/error roster");

Need(ExactSquareRoot.FloorInteger(new BigInteger(80)) == new BigInteger(8), "integer floor");
Need(ExactSquareRoot.TryGetRational(Rational("49/81"), out var square) && square == Rational("7/9"), "rational square");
Need(!ExactSquareRoot.TryGetRational(Rational("2"), out var radical) && radical == ExactRational.Zero, "non-square refusal");
var variable = IrSymbol.Free("x", "x");
var equation = IrApply.Create(IrOperation.Square, [variable]);
SymbolicRealSolvingResult Solve(string value) => SymbolicExactRealSolving.Solve(
    equation, IrRelationKind.Equal, new IrExactScalar(Rational(value)), variable);
var finite = Solve("4/9");
Need(finite.Status == SymbolicRealSolvingStatus.Finite && finite.IsComplete &&
    finite.Roots.SequenceEqual(new[] { Rational("-2/3"), Rational("2/3") }), "symbolic exact roots");
var unknown = Solve("2");
Need(unknown.Status == SymbolicRealSolvingStatus.Unknown && !unknown.IsComplete && unknown.Roots.IsEmpty, "symbolic irrational unknown");
var empty = Solve("-1");
Need(empty.Status == SymbolicRealSolvingStatus.Empty && empty.IsComplete && empty.Roots.IsEmpty, "symbolic negative empty");
var gcd = BoundedExactScientific.GreatestCommonDivisor(54, 24);
Need(gcd.Succeeded && gcd.Value == new BigInteger(6), "historical scientific exact integer control");
Console.WriteLine("M16-METROLOGY-BINARY|assemblies=4|constants=12|varianceAccept=7|varianceRefuse=6|roots=7|reports=3|errors=3|coreControls=3|symbolic=3|historical=1|PASS");
