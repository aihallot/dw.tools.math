using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16ThermalOpticalAcousticReferenceCoverageTests
{
    private const string OraclePath = "docs/planning/evidence/m16-thermal-optical-acoustic-reference-oracles-rs721.json";
    private const string SnellPath = "docs/planning/evidence/m16-snell-numerical-contract-oracles-rs728.json";
    private const string LevelPath = "docs/planning/evidence/m16-sound-intensity-level-contract-oracles-rs730.json";
    private const string LedgerPath = "docs/planning/evidence/m16-thermal-optical-acoustic-green-coverage-rs732.json";
    private static readonly ExactRational One = ExactRational.One;

    [TestMethod]
    public void AllTwentySevenFrozenRefusalsExerciseTheirActualBoundary()
    {
        var root = FindRepository();
        using var oracle = Read(root, OraclePath);
        var rows = oracle.RootElement.GetProperty("expectedRefusals").EnumerateArray().ToArray();
        Assert.AreEqual(27, rows.Length);
        var visited = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            Assert.IsTrue(visited.Add(id), id);
            var a = row.GetProperty("operands").EnumerateArray()
                .Select(x => ExactRational.ParseInvariant(x.GetString()!)).ToArray();
            switch (id)
            {
                case "ordinary-below-zero":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                        AbsoluteTemperature.FromBaseKelvin(TemperatureMeasurement.Absolute(a[0])), id);
                    break;
                case "zero-mass":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                        ExactThermalRelations.CapacityFromMass(new Mass(a[0]), new SpecificHeatCapacity(One)), id);
                    break;
                case "negative-specific-capacity":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new SpecificHeatCapacity(a[0]), id);
                    break;
                case "zero-interval-capacity-inverse":
                    Assert.ThrowsExactly<DivideByZeroException>(() =>
                        ExactThermalRelations.CapacityFromHeat(new HeatTransfer(a[0]), new TemperatureInterval(a[1])), id);
                    break;
                case "opposed-capacity-inverse":
                    Assert.ThrowsExactly<ArgumentException>(() =>
                        ExactThermalRelations.CapacityFromHeat(new HeatTransfer(a[0]), new TemperatureInterval(a[1])), id);
                    break;
                case "negative-endpoint":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new AbsoluteTemperature(a[0]), id);
                    break;
                case "zero-isothermal-point":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                        ExactReversibleIsothermalEntropy.EntropyFromHeat(new HeatTransfer(One),
                            new AbsoluteTemperature(a[0]), isReversibleIsothermal: true), id);
                    break;
                case "zero-entropy-temperature-inverse":
                    Assert.ThrowsExactly<DivideByZeroException>(() =>
                        ExactReversibleIsothermalEntropy.TemperatureFromHeat(new HeatTransfer(a[0]),
                            new EntropyChange(a[1]), isReversibleIsothermal: true), id);
                    break;
                case "nonreversible-isothermal":
                    Assert.AreEqual(ExactRational.Zero, a[0], id);
                    Assert.ThrowsExactly<ArgumentException>(() =>
                        ExactReversibleIsothermalEntropy.EntropyFromHeat(new HeatTransfer(One),
                            new AbsoluteTemperature(One), isReversibleIsothermal: false), id);
                    break;
                case "zero-frequency":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                        ExactWaveRelations.WavelengthFromSpeed(new Speed(One), new Frequency(a[0])), id);
                    break;
                case "zero-wavelength":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                        ExactWaveRelations.FrequencyFromSpeed(new Speed(One), new Wavelength(a[0])), id);
                    break;
                case "zero-index":
                case "subunity-ordinary-index":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                        ExactWaveRelations.OrdinaryMediumSpeed(new RefractiveIndex(a[0])), id);
                    break;
                case "negative-incidence":
                case "beyond-forward-incidence":
                    SnellRefusal(FiniteSnellStatus64.InvalidInput, One, One, a[0], id);
                    break;
                case "total-internal-reflection":
                    SnellRefusal(FiniteSnellStatus64.TotalInternalReflection, a[0], a[1], a[2], id);
                    break;
                case "zero-focal-length":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                        ExactThinLens.ImageFromObject(new FocalLength(a[0]), new ObjectDistance(One)), id);
                    break;
                case "zero-object-distance":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                        ExactThinLens.ImageFromObject(new FocalLength(One), new ObjectDistance(a[0])), id);
                    break;
                case "object-at-focus":
                    Assert.ThrowsExactly<DivideByZeroException>(() =>
                        ExactThinLens.ImageFromObject(new FocalLength(a[0]), new ObjectDistance(a[1])), id);
                    break;
                case "zero-image-distance":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                        ExactThinLens.FocalFromDistances(new ObjectDistance(One), new ImageDistance(a[0])), id);
                    break;
                case "zero-reciprocal-sum":
                    Assert.ThrowsExactly<DivideByZeroException>(() =>
                        ExactThinLens.FocalFromDistances(new ObjectDistance(a[0]), new ImageDistance(a[1])), id);
                    break;
                case "zero-area":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                        ExactAcousticTransfer.IntensityFromPower(new AcousticPower(One), new Area(a[0])), id);
                    break;
                case "negative-average-power":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new AcousticPower(a[0]), id);
                    break;
                case "zero-intensity-area-inverse":
                    Assert.ThrowsExactly<DivideByZeroException>(() =>
                        ExactAcousticTransfer.AreaFromPower(new AcousticPower(a[0]), new AcousticIntensity(a[1])), id);
                    break;
                case "zero-intensity-log":
                    LevelRefusal(a[0], One, id);
                    break;
                case "zero-reference-log":
                    LevelRefusal(One, a[0], id);
                    break;
                case "negative-intensity-log":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new AcousticIntensity(a[0]), id);
                    break;
                default:
                    Assert.Fail("Unclassified frozen refusal: " + id);
                    break;
            }
        }
        Assert.AreEqual(27, visited.Count);
        Console.WriteLine("MATH-RS732-REFUSALS|frozen=27|nominalOrTagged=5|actualLaw=22|PASS");
    }

    [TestMethod]
    public void AllOriginalAndSupplementalRowsHaveOneExplicitAttribution()
    {
        var root = FindRepository();
        using var oracle = Read(root, OraclePath);
        using var snell = Read(root, SnellPath);
        using var level = Read(root, LevelPath);
        using var ledger = Read(root, LedgerPath);

        var expected = new List<string>();
        var original = oracle.RootElement;
        foreach (var group in original.GetProperty("relations").EnumerateArray()
            .Concat(new[] { "temperature", "calorimetry", "firstLaw", "mediumIndex", "lens", "refraction", "soundLevel" }
                .Select(original.GetProperty)))
        {
            var model = Text(group, "id");
            var category = model is "snell" or "sound-level" ? "finite" : "exact";
            var run = EvidenceRun(model);
            foreach (var row in group.GetProperty("rows").EnumerateArray())
                expected.Add(Key("RS721", category, model, Text(row, "id"), run));
        }
        foreach (var row in original.GetProperty("expectedRefusals").EnumerateArray())
            expected.Add(Key("RS721", "refusal", Text(row, "model"), Text(row, "id"), "RS732-pending"));
        AddSupplement(snell.RootElement, "conditioningRows", "RS728", "conditioning", "snell", "RS729");
        AddSupplement(snell.RootElement, "inverseRows", "RS728", "isolated-inverse", "snell", "RS728");
        AddSupplement(level.RootElement, "forwardRows", "RS730", "forward", "sound-level", "RS731");
        AddSupplement(level.RootElement, "inverseRows", "RS730", "inverse", "sound-level", "RS731");

        var entries = ledger.RootElement.GetProperty("referenceRows").EnumerateArray().ToArray();
        var actual = entries.Select(x => Key(Text(x, "corpus"), Text(x, "category"), Text(x, "model"),
            Text(x, "id"), Text(x, "evidenceRun"))).ToArray();
        Assert.AreEqual(105, expected.Count);
        Assert.AreEqual(105, actual.Length);
        Assert.AreEqual(105, actual.Distinct(StringComparer.Ordinal).Count());
        CollectionAssert.AreEquivalent(expected.ToArray(), actual);
        var counts = ledger.RootElement.GetProperty("counts");
        Assert.AreEqual(23, counts.GetProperty("kinds").GetInt32());
        Assert.AreEqual(34, Count("RS721", "exact"));
        Assert.AreEqual(10, Count("RS721", "finite"));
        Assert.AreEqual(27, Count("RS721", "refusal"));
        Assert.AreEqual(10, Count("RS728", "conditioning"));
        Assert.AreEqual(5, Count("RS728", "isolated-inverse"));
        Assert.AreEqual(10, Count("RS730", "forward"));
        Assert.AreEqual(9, Count("RS730", "inverse"));
        foreach (var (name, corpus, category) in new (string, string, string)[]
        {
            ("exact", "RS721", "exact"), ("finite", "RS721", "finite"),
            ("refusals", "RS721", "refusal"), ("snellConditioning", "RS728", "conditioning"),
            ("snellIsolatedInverse", "RS728", "isolated-inverse"),
            ("soundForward", "RS730", "forward"), ("soundInverse", "RS730", "inverse")
        })
            Assert.AreEqual(Count(corpus, category), counts.GetProperty(name).GetInt32(), name);

        var isolated = entries.Where(x => Text(x, "category") == "isolated-inverse").ToArray();
        Assert.AreEqual(5, isolated.Length);
        Assert.IsTrue(isolated.All(x => Text(x, "disposition") == "substrate-only"));
        var actualRefusals = entries.Where(x => Text(x, "category") == "refusal").ToArray();
        Assert.AreEqual(5, actualRefusals.Count(x => Text(x, "disposition") == "nominal-or-tagged-admission"));
        Assert.AreEqual(22, actualRefusals.Count(x => Text(x, "disposition") == "actual-law-refusal"));
        Assert.IsTrue(actualRefusals.All(x => Text(x, "method") == nameof(AllTwentySevenFrozenRefusalsExerciseTheirActualBoundary)));
        var retained = level.RootElement.GetProperty("retainedRows").EnumerateArray().Select(x => Text(x, "id")).ToArray();
        var originalSound = original.GetProperty("soundLevel").GetProperty("rows").EnumerateArray().Select(x => Text(x, "id")).ToArray();
        CollectionAssert.AreEquivalent(originalSound, retained);

        var kind = ledger.RootElement.GetProperty("kindRows").EnumerateArray()
            .Single(x => Text(x, "id") == "sound-intensity-level");
        var actualTypeName = typeof(FiniteSoundIntensityLevelResult64).FullName;
        Assert.AreEqual(Text(kind, "type"), actualTypeName);
        var actualDbType = typeof(FiniteSoundIntensityLevelResult64).GetProperty("Decibels")!.PropertyType;
        Assert.AreEqual(typeof(double?), actualDbType);
        Console.WriteLine("MATH-RS732-REFERENCE-ATTRIBUTION|original=71|supplement=34|rows=105|isolatedInverseSubstrateOnly=5|PASS");

        int Count(string corpus, string category) => entries.Count(x =>
            Text(x, "corpus") == corpus && Text(x, "category") == category);
        void AddSupplement(JsonElement fixture, string property, string corpus, string category, string model, string run)
        {
            foreach (var row in fixture.GetProperty(property).EnumerateArray())
                expected.Add(Key(corpus, category, model, Text(row, "id"), run));
        }
    }

    [TestMethod]
    public void NineGreenReceiptsAndAttributedPassedMethodsPreserveActualHistory()
    {
        var root = FindRepository();
        using var ledger = Read(root, LedgerPath);
        var entries = ledger.RootElement.GetProperty("greenFocusedReceipts").EnumerateArray().ToArray();
        var expectedRuns = new[] { "RS723", "RS724", "RS725", "RS726", "RS727", "RS728", "RS729", "RS730", "RS731" };
        CollectionAssert.AreEqual(expectedRuns, entries.Select(x => Text(x, "runId")).ToArray());
        var counts = new Dictionary<string, int[]>(StringComparer.Ordinal)
        {
            ["RS723"] = [51, 17], ["RS724"] = [54, 21], ["RS725"] = [57, 26],
            ["RS726"] = [60, 31], ["RS727"] = [63, 35], ["RS728"] = [5],
            ["RS729"] = [47], ["RS730"] = [5], ["RS731"] = [61]
        };
        var passedLines = new Dictionary<string, string[][]>(StringComparer.Ordinal);
        foreach (var entry in entries)
        {
            var id = Text(entry, "runId");
            var attempt = id == "RS729" ? 2 : 1;
            var expectedReport = ".aura/workflow/reports/" + id + "/attempt-" + attempt.ToString("D3") + ".json";
            var expectedProof = ".workflow/runs/" + id + "/preparation-proof.json";
            Assert.AreEqual(expectedReport, Text(entry, "report"), id);
            Assert.AreEqual(expectedProof, Text(entry, "preparationProof"), id);
            using var receipt = Read(root, expectedReport);
            using var proof = Read(root, expectedProof);
            var report = receipt.RootElement;
            Assert.AreEqual(id, Text(report, "runId"), id);
            Assert.AreEqual(attempt, report.GetProperty("attempt").GetInt32(), id);
            Assert.AreEqual("succeeded", Text(report, "outcome"), id);
            Assert.AreEqual("0.1.82", Text(report.GetProperty("executor"), "toolVersion"), id);
            Assert.AreEqual(0, report.GetProperty("boundaryViolations").GetArrayLength(), id);
            Assert.AreEqual(4, proof.RootElement.GetProperty("rehearsedValidationCount").GetInt32(), id);
            Assert.AreEqual(attempt, entry.GetProperty("attempt").GetInt32(), id);
            Assert.AreEqual(4, entry.GetProperty("structuralChecks").GetInt32(), id);
            var history = report.GetProperty("priorInvocationFailures");
            Assert.AreEqual(attempt - 1, history.GetProperty("count").GetInt32(), id);
            Assert.AreEqual(attempt == 1, history.GetProperty("firstPassSucceeded").GetBoolean(), id);
            Assert.AreEqual(attempt == 1, entry.GetProperty("firstPassSucceeded").GetBoolean(), id);
            Assert.AreEqual(attempt - 1, entry.GetProperty("priorInvocationFailureCount").GetInt32(), id);
            if (id == "RS729")
            {
                Assert.IsTrue(report.GetProperty("correctionMode").GetBoolean());
                Assert.AreEqual(1, report.GetProperty("correctionSourceAttempt").GetInt32());
                var failure = history.GetProperty("failures").EnumerateArray().Single();
                Assert.AreEqual(1, failure.GetProperty("attempt").GetInt32());
                Assert.AreEqual("failed", Text(failure, "outcome"));
                Assert.IsTrue(failure.GetProperty("attemptAllocated").GetBoolean());
                Assert.AreEqual("refs/heads/workflow/evidence/rs729/run-next-20261209T002119Z-cb20890a4184b7c2",
                    Text(failure, "evidencePublicationReference"));
            }

            var measured = report.GetProperty("validations").EnumerateArray().ToArray();
            var recorded = entry.GetProperty("focused").EnumerateArray().ToArray();
            Assert.AreEqual(counts[id].Length, measured.Length, id);
            Assert.AreEqual(measured.Length, recorded.Length, id);
            var linesByValidation = new string[measured.Length][];
            for (int i = 0; i < measured.Length; i++)
            {
                var count = counts[id][i];
                var expectedId = Text(recorded[i], "id");
                var actualId = Text(measured[i], "Id");
                Assert.AreEqual(expectedId, actualId, id);
                Assert.AreEqual(0, measured[i].GetProperty("ExitCode").GetInt32(), id);
                Assert.AreEqual(0, recorded[i].GetProperty("exitCode").GetInt32(), id);
                Assert.AreEqual(count, recorded[i].GetProperty("total").GetInt32(), id);
                Assert.AreEqual(count, recorded[i].GetProperty("passed").GetInt32(), id);
                var lines = Text(measured[i], "StandardOutput").Split('\n').Select(x => x.Trim()).ToArray();
                Assert.IsTrue(lines.Contains("Total tests: " + count), id);
                Assert.IsTrue(lines.Contains("Passed: " + count), id);
                linesByValidation[i] = lines;
            }
            passedLines.Add(id, linesByValidation);
        }

        var attributed = ledger.RootElement.GetProperty("referenceRows").EnumerateArray()
            .Where(x => Text(x, "evidenceRun") != "RS732-pending").ToArray();
        Assert.AreEqual(78, attributed.Length);
        foreach (var row in attributed)
        {
            var id = Text(row, "id");
            var method = Text(row, "method");
            var run = Text(row, "evidenceRun");
            var validation = row.GetProperty("validationIndex").GetInt32();
            Assert.IsTrue(passedLines[run][validation].Any(x =>
                x.StartsWith("Passed " + method + " [", StringComparison.Ordinal)), id);
        }
        Console.WriteLine("MATH-RS732-RETAINED-RECEIPTS|greenRuns=9|attributedRows=78|rs729FirstPass=false|finalCore=63|finalScientific=61|PASS");
    }

    private static string EvidenceRun(string model) => model switch
    {
        "heat-capacity" or "sensible-heat" or "calorimetry" or "first-law-balance" or "temperature-conversion" => "RS723",
        "reversible-isothermal-entropy" => "RS724",
        "wave-speed" or "medium-index" => "RS725",
        "thin-lens" => "RS726",
        "acoustic-power-area" => "RS727",
        "snell" => "RS729",
        "sound-level" => "RS731",
        _ => throw new InvalidDataException("Unclassified reference model: " + model)
    };

    private static void SnellRefusal(FiniteSnellStatus64 expected, ExactRational n1, ExactRational n2,
        ExactRational angle, string id)
    {
        var actual = FiniteSnellRefraction64.Transmit(new RefractiveIndex(n1), new RefractiveIndex(n2), new PlaneAngle(angle));
        Assert.AreEqual(expected, actual.Status, id);
        Assert.IsFalse(actual.Succeeded, id);
        Assert.IsNull(actual.TransmittedSine, id);
        Assert.IsNull(actual.TransmittedRadians, id);
    }

    private static void LevelRefusal(ExactRational intensity, ExactRational reference, string id)
    {
        var actual = FiniteSoundIntensityLevel64.FromIntensity(new AcousticIntensity(intensity),
            new AcousticIntensity(reference), "rs732.reference");
        Assert.AreEqual(FiniteSoundIntensityLevelStatus64.InvalidInput, actual.Status, id);
        Assert.IsFalse(actual.Succeeded, id);
        Assert.IsNull(actual.Decibels, id);
        Assert.IsNull(actual.Ratio, id);
        Assert.IsNull(actual.IntensityWattsPerSquareMetre, id);
        Assert.AreEqual("rs732.reference", actual.ReferenceId, id);
        Assert.AreEqual(new AcousticIntensity(reference), actual.ReferenceIntensity, id);
    }

    private static string Key(string corpus, string category, string model, string id, string run) =>
        string.Join("|", corpus, category, model, id, run);
    private static string Text(JsonElement row, string key) => row.GetProperty(key).GetString()!;
    private static JsonDocument Read(string root, string path) => JsonDocument.Parse(File.ReadAllText(Path.Combine(root, path)));

    private static string FindRepository()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "global.json")) && File.Exists(Path.Combine(directory.FullName, LedgerPath)))
                return directory.FullName;
            directory = directory.Parent;
        }
        throw new InvalidOperationException("The pinned C04 coverage ledger is required.");
    }
}
