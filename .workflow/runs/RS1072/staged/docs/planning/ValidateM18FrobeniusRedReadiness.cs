#:property PublishAot=false
using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;

const string baseline = "82d200013cd8e94ec537b15a6d3ef7289cb36e6f";
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS1072: " + detail);
}
static JsonObject Pinned(string commit, string path)
{
    using var process = new Process { StartInfo = new ProcessStartInfo
    {
        FileName = "git", WorkingDirectory = Directory.GetCurrentDirectory(), UseShellExecute = false,
        RedirectStandardOutput = true, RedirectStandardError = true, StandardOutputEncoding = Encoding.UTF8
    }};
    process.StartInfo.ArgumentList.Add("show");
    process.StartInfo.ArgumentList.Add(commit + ":" + path);
    Need(process.Start(), "pinned source read");
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    if (!process.WaitForExit(30000)) { process.Kill(entireProcessTree: true); throw new TimeoutException("Pinned source read timed out."); }
    Need(process.ExitCode == 0, "pinned source unavailable: " + stderr.GetAwaiter().GetResult());
    return JsonNode.Parse(stdout.GetAwaiter().GetResult())!.AsObject();
}
Need(args is ["--check"], "expected --check");
const string backlogPath = "docs/planning/backlog.json";
const string planPath = ".aura/workflow/plan/project.json";
var expectedBacklog = Pinned(baseline, backlogPath);
var expectedPlan = Pinned(baseline, planPath);
var actualBacklog = JsonNode.Parse(File.ReadAllText(backlogPath))!.AsObject();
var actualPlan = JsonNode.Parse(File.ReadAllText(planPath))!.AsObject();
Need((string?)expectedBacklog["plan_version"] == "0.1.736", "baseline version");
var chunk = expectedBacklog["chunks"]!.AsArray()[115]!;
var task = chunk["tasks"]!.AsArray()[1]!;
var red = task["subtasks"]!.AsArray()[0]!;
var nativeTask = expectedPlan["milestones"]!.AsArray()[18]!["workPackages"]!.AsArray()[0]!["phases"]!.AsArray()[2]!["tasks"]!.AsArray()[1]!;
var nativeRed = nativeTask["subtasks"]!.AsArray()[0]!;
Need((string?)chunk["id"] == "M18-W01-C03" && (string?)chunk["status"] == "in_progress" &&
    (string?)chunk["tasks"]!.AsArray()[0]!["status"] == "done" &&
    (string?)task["id"] == "M18-W01-C03-T2" && (string?)task["status"] == "planned" &&
    (string?)red["id"] == "M18-W01-C03-T2-R" && (string?)red["status"] == "planned", "retained product baseline");
Need((string?)nativeTask["id"] == "M18-W01-C03-T2" && (string?)nativeTask["state"] == "not-ready" &&
    (string?)nativeRed["id"] == "M18-W01-C03-T2-R" && (string?)nativeRed["state"] == "not-ready", "native baseline");
nativeTask["state"] = "ready";
nativeRed["state"] = "ready";
expectedBacklog["plan_version"] = "0.1.737";
chunk["readiness"] = "RS1072 admits only C03/T2 and T2/R as ready for bounded Frobenius RED under retained capacity. T2-G/V, T3-T5 and all other HOLDs remain not-ready or unchanged; larger-shape admission remains deferred.";
chunk["refinement"] = "Preserve RS1056 prerequisites, explicit C02 integrated gate and all HOLDs. Retain the original C03 deliverables and acceptance unchanged. T1 is the only selected candidate; T2-T5 need separate named justified slices and retained M3 gates. No downstream demand, interval API, provider or wider capacity admission. RS1059 binds the exact future M18SparseStorageRedTests fixture, independent RS1058 witnesses and retained M3W01C02Tests command; no implementation or compiled new capability asserted. RS1060 stages independent literal, exhaustive, boundary, refusal and ownership RED witnesses and a compiled-signature absence observation; no implementation or GREEN admission. RS1061 closes RED on the observed 25/25 focused tests, including eight RED witnesses and four absent candidate signatures. Proposed bounded row/column traversal and the separate local measurement protocol are binding before GREEN readiness; no measured candidate costs or production implementation asserted. RS1062 and RS1063 establish and dispose candidate-only costs; RS1064 binds the exact four production methods, the parameterized X64 allocation ceilings, phase traversal, independent witnesses and retained M3 gate. Actual production measurement and qualification remain required; no implementation or API/Discovery admission by this readiness run. RS1065 stages only the four admitted production operations and a direct-call fixture with per-case allocation ceilings, measured phase visits, exact refusal and retained M3 checks; GREEN closure requires the durable result. No Discovery or provider admission. RS1066 binds all 164 candidate and production observation rows, 31 passing tests, 160 production-direction allocation samples and exact 877-file source continuity; all four actual directions meet the accepted per-case ceilings and exact traversal. VERIFY and API inventory/Discovery qualification require separate admission. RS1067 binds a separate independent VERIFY fixture, exact compiled metadata for the four methods including parameter and tuple names, Documented-only disposition, retained M3 and production measurements, and exact source continuity. No VERIFY execution or closure, new production behavior or Discovery admission by readiness. RS1068 stages the admitted independent fixture and four-member Documented-only disposition; actual local results and separate VERIFY closure remain required. RS1069 binds durable RS1068 36/36 tests, 8192 independent configurations, 58 refusals, four Documented-only CLR members and exact 878-file source continuity. VERIFY is complete; task closure and any subsequent task admission remain separate. RS1070 closes T1 on durable completed RED, GREEN and VERIFY leaves, the repeated 36-test qualification, four Documented-only members, bounded allocation/work and exact 878-file source continuity. The next task requires separate bounded frontier review and admission. RS1071 reviews retained dense/sparse and M3 factorization reuse; proposes a minimum scaled Frobenius norm slice with independent witnesses and separate work/allocation qualification. Larger shape capacity remains a separate HOLD until named demand and per-operation budgets are justified; no T2 readiness or source change. RS1072 binds two prospective FrobeniusNorm() signatures on retained dense/sparse matrices, exact independent RED witnesses and separate two-pass work/allocation protocol. Only T2 and RED become ready; the larger-shape obligation remains open and no production signature or fixture is asserted compiled.";
foreach (var item in new string[] { "docs/planning/decisions/m18-frobenius-red-readiness-rs1072.md", "docs/planning/ValidateM18FrobeniusRedReadiness.cs", ".aura/workflow/reports/RS1071/attempt-001.json", ".workflow/runs/RS1071/preparation-proof.json" }) chunk["files"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
foreach (var item in new string[] { "docs/planning/decisions/m18-frobenius-red-readiness-rs1072.md", "docs/planning/ValidateM18FrobeniusRedReadiness.cs", ".aura/workflow/reports/RS1071/attempt-001.json", ".workflow/runs/RS1071/preparation-proof.json" }) chunk["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
task["status"] = "ready";
foreach (var item in new string[] { "docs/planning/decisions/m18-frobenius-red-readiness-rs1072.md", "docs/planning/ValidateM18FrobeniusRedReadiness.cs", ".aura/workflow/reports/RS1071/attempt-001.json", ".workflow/runs/RS1071/preparation-proof.json" }) task["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
red["status"] = "ready";
foreach (var item in new string[] { "docs/planning/decisions/m18-frobenius-red-readiness-rs1072.md", "docs/planning/ValidateM18FrobeniusRedReadiness.cs", ".aura/workflow/reports/RS1071/attempt-001.json", ".workflow/runs/RS1071/preparation-proof.json" }) red["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
Need(JsonNode.DeepEquals(expectedBacklog, actualBacklog), "unexpected product delta or lost requirement");
Need(JsonNode.DeepEquals(expectedPlan, actualPlan), "unexpected native delta or changed HOLD");
var report = JsonNode.Parse(File.ReadAllText(".aura/workflow/reports/RS1071/attempt-001.json"))!.AsObject();
Need(JsonNode.DeepEquals(report, Pinned(baseline, ".aura/workflow/reports/RS1071/attempt-001.json")), "pinned prior report");
Need((string?)report["runId"] == "RS1071" && (int?)report["attempt"] == 1 && (string?)report["outcome"] == "succeeded", "prior outcome");
Need(report["boundaryViolations"]!.AsArray().Count == 0 && report["progress"]!["transitions"]!.AsArray().Count == 0, "review-only predecessor");
var validation = report["validations"]!.AsArray().Single(x => (string?)x?["Id"] == "math-rs1071-independent-production-and-retained-m3")!;
Need((int?)validation["ExitCode"] == 0, "prior test exit");
var output = (string)validation["StandardOutput"]!;
Need(output.Contains("Total tests: 52", StringComparison.Ordinal) && output.Contains("Passed: 52", StringComparison.Ordinal), "52 passing tests");
var passed = output.Split('\n').Select(x => x.Trim()).Where(x => x.StartsWith("Passed ", StringComparison.Ordinal) && x.Contains(" [", StringComparison.Ordinal)).Select(x => x[7..x.IndexOf(" [", StringComparison.Ordinal)]).Order(StringComparer.Ordinal).ToArray();
string[] expectedNames = new string[] { "ObserveFourDirectionsAtBoundedShapes", "CandidateMatchesAllFrozenSmallOccupancyShapes", "CandidateRefusalsAndOwnershipMatchFrozenWitnesses", "CompiledFourPublicSignaturesAreExact", "ObserveFourDirectionsAtBoundedShapes", "ProductionMatchesAllFrozenSmallOccupancyShapes", "ProductionRefusalsAndOwnershipMatchFrozenWitnesses", "LiteralRectangularCsrAndCscWitnessesMatchIndependentDenseAndRetainedCoordinates", "EmptyAndLeadingTrailingSegmentsHaveFrozenOffsets", "SingletonAndMaximumSkinnyShapesHaveIndependentIndexFormula", "FiniteExtremeBitsAndNegativeSubnormalAreExact", "ExhaustiveSmallOccupanciesMatchIndependentOffsetsAndRetainedCoordinateOracle", "BothDirectionsHaveFrozenRefusalClassesForMalformedAndOverBudgetInputs", "OwnershipAndReplayWitnessesKeepReferenceAndRetainedCoordinatesSeparate", "IndependentLiteralAndCrossFormat", "IndependentAllMasksAndTransposes", "IndependentBoundsAndExtremeBits", "IndependentRefusalsOwnershipAndReplay", "ActualMetadataMatchesDocumentedOnlyDisposition", "TwoByTwoDenseAdditionMatchesIndependentHandOracle", "TwoByTwoDenseProductMatchesIndependentHandOracle", "MatrixVectorProductMatchesHandOracle", "VectorDotProductKeepsApproximatePrecisionExplicit", "AdditionRejectsIncompatibleShapesBeforeArithmetic", "MultiplicationRejectsIncompatibleInnerDimensions", "MatrixShapeBudgetIsCheckedBeforeMaterialization", "MultiplicationWorkBudgetIsIndependentOfCellQuota", "NonfiniteBinary64InputsAreRejected", "NonfiniteArithmeticDoesNotBecomeAValidResult", "SparseCoordinatesAreSortedAndConvertExplicitlyToDense", "SparseDuplicateAndZeroCoordinatesAreRefused", "ApproximateIrRoundTripPreservesValuesAndSignedZero", "ExactRationalIrIsNeverSilentlyConvertedToDouble", "ProviderArrayConversionsCopyRatherThanAlias", "MissingAndExtraMatrixEntriesAreRefused", "SparseEmptyMatrixHasOnlyZeroValues", "HandVerifiedTwoByTwoSolveReportsSpectralConditionEstimate", "DiagonalTwoByTwoConditionIsRatioOfMagnitudes", "ConditionNumberIsInvariantUnderAdmittedPositiveScaling", "ConditionNumberIsInvariantUnderNegativeDiagonalSigns", "OneByOneSolveDoesNotInventTwoByTwoCondition", "ThreeByThreeSolveDoesNotInventHigherOrderCondition", "SingularMatrixProvidesNoUniqueSolutionOrConditionEstimate", "UnresolvableSpectrumLeavesConditionUnavailableRatherThanInventingValue", "NearDependentQrIsControlledByDeclaredRankTolerance", "NearSingularLuIsControlledByDeclaredPivotTolerance", "HouseholderQrChecksReconstructionNotArbitraryColumnSigns", "SixteenBySixteenDeclaredDimensionCapIsExecutable", "FiniteSolveWithNonfiniteResidualNormalizerDoesNotFabricateRelativeClaim", "RowPermutationsPreserveSystemSolutionNotVectorSignConventions", "VerySmallUniformScalingPreservesFiniteAdmittedConditioning", "ConsumerAssemblyHasNoImplicitMathNetOrAuraBinding" };
Need(passed.SequenceEqual(expectedNames.Order(StringComparer.Ordinal)), "exact test identities");
var retained = Pinned(baseline, ".aura/workflow/reports/RS1070/attempt-001.json");
var retainedOutput = (string)retained["validations"]!.AsArray().Single(x => (string?)x?["Id"] == "math-rs1070-independent-production-and-retained-m3")!["StandardOutput"]!;
static string[] Rows(string value) => value.Split('\n').Select(x => x.Trim()).Where(x => x.StartsWith("M18-SPARSE-", StringComparison.Ordinal)).ToArray();
Need(Rows(output).Length == 166 && Rows(output).SequenceEqual(Rows(retainedOutput)), "exact retained measurements and independent metadata rows");
var continuity = report["validations"]!.AsArray().Single(x => (string?)x?["Id"] == "math-rs1071-source-continuity")!;
Need((int?)continuity["ExitCode"] == 0 && ((string)continuity["StandardOutput"]!).Contains("MATH-RS1068-SOURCE-CONTINUITY|historical=874|retainedExtensions=3|baseline=877|added=1|current=878|otherDelta=0|PASS", StringComparison.Ordinal), "source continuity");
Need(File.Exists("docs/planning/decisions/m18-frobenius-red-readiness-rs1072.md") && !File.Exists("tests/projects/dw.tools.math.numerics.tests/M18FrobeniusNormRedTests.cs"), "document-only readiness");
Console.WriteLine("MATH-RS1072-FROBENIUS-RED-READINESS|ready=2|red=1|priorTests=52|retainedRows=166|capacityWidened=0|otherDelta=0|PASS");
