#:property PublishAot=false
using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;

const string baseline = "e390b5c47b0adbcbdd2e8454a2944adc2ae7acc6";
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS1074: " + detail);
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
foreach (var path in new string[] { "docs/planning/decisions/m18-frobenius-red-closure-rs1074.md", "docs/planning/ValidateM18FrobeniusRedClosure.cs" })
    Need(File.ReadAllBytes(Path.Combine(".workflow","runs","RS1074","staged",path)).AsSpan().SequenceEqual(File.ReadAllBytes(path)), "staged mirror mismatch: "+path);
const string backlogPath = "docs/planning/backlog.json";
const string planPath = ".aura/workflow/plan/project.json";
var expectedBacklog = Pinned(baseline, backlogPath);
var expectedPlan = Pinned(baseline, planPath);
var actualBacklog = JsonNode.Parse(File.ReadAllText(backlogPath))!.AsObject();
var actualPlan = JsonNode.Parse(File.ReadAllText(planPath))!.AsObject();
Need((string?)expectedBacklog["plan_version"] == "0.1.738", "baseline version");
var chunk = expectedBacklog["chunks"]!.AsArray()[115]!;
var task = chunk["tasks"]!.AsArray()[1]!;
var red = task["subtasks"]!.AsArray()[0]!;
var nativeTask = expectedPlan["milestones"]!.AsArray()[18]!["workPackages"]!.AsArray()[0]!["phases"]!.AsArray()[2]!["tasks"]!.AsArray()[1]!;
var nativeRed = nativeTask["subtasks"]!.AsArray()[0]!;
Need((string?)task["id"] == "M18-W01-C03-T2" && (string?)red["id"] == "M18-W01-C03-T2-R" && (string?)task["status"] == "in_progress" && (string?)red["status"] == "in_progress" && (string?)nativeTask["state"] == "in-progress" && (string?)nativeRed["state"] == "in-progress", "active baseline");
nativeRed["state"] = "done";
expectedBacklog["plan_version"] = "0.1.739";
chunk["readiness"] = "RS1074 closes only C03/T2/R on durable independent bounded Frobenius references. T2 remains in progress; GREEN, VERIFY, T3-T5 and all other HOLDs remain not-ready or unchanged. Larger-shape capacity remains deferred.";
chunk["refinement"] = "Preserve RS1056 prerequisites, explicit C02 integrated gate and all HOLDs. Retain the original C03 deliverables and acceptance unchanged. T1 is the only selected candidate; T2-T5 need separate named justified slices and retained M3 gates. No downstream demand, interval API, provider or wider capacity admission. RS1059 binds the exact future M18SparseStorageRedTests fixture, independent RS1058 witnesses and retained M3W01C02Tests command; no implementation or compiled new capability asserted. RS1060 stages independent literal, exhaustive, boundary, refusal and ownership RED witnesses and a compiled-signature absence observation; no implementation or GREEN admission. RS1061 closes RED on the observed 25/25 focused tests, including eight RED witnesses and four absent candidate signatures. Proposed bounded row/column traversal and the separate local measurement protocol are binding before GREEN readiness; no measured candidate costs or production implementation asserted. RS1062 and RS1063 establish and dispose candidate-only costs; RS1064 binds the exact four production methods, the parameterized X64 allocation ceilings, phase traversal, independent witnesses and retained M3 gate. Actual production measurement and qualification remain required; no implementation or API/Discovery admission by this readiness run. RS1065 stages only the four admitted production operations and a direct-call fixture with per-case allocation ceilings, measured phase visits, exact refusal and retained M3 checks; GREEN closure requires the durable result. No Discovery or provider admission. RS1066 binds all 164 candidate and production observation rows, 31 passing tests, 160 production-direction allocation samples and exact 877-file source continuity; all four actual directions meet the accepted per-case ceilings and exact traversal. VERIFY and API inventory/Discovery qualification require separate admission. RS1067 binds a separate independent VERIFY fixture, exact compiled metadata for the four methods including parameter and tuple names, Documented-only disposition, retained M3 and production measurements, and exact source continuity. No VERIFY execution or closure, new production behavior or Discovery admission by readiness. RS1068 stages the admitted independent fixture and four-member Documented-only disposition; actual local results and separate VERIFY closure remain required. RS1069 binds durable RS1068 36/36 tests, 8192 independent configurations, 58 refusals, four Documented-only CLR members and exact 878-file source continuity. VERIFY is complete; task closure and any subsequent task admission remain separate. RS1070 closes T1 on durable completed RED, GREEN and VERIFY leaves, the repeated 36-test qualification, four Documented-only members, bounded allocation/work and exact 878-file source continuity. The next task requires separate bounded frontier review and admission. RS1071 reviews retained dense/sparse and M3 factorization reuse; proposes a minimum scaled Frobenius norm slice with independent witnesses and separate work/allocation qualification. Larger shape capacity remains a separate HOLD until named demand and per-operation budgets are justified; no T2 readiness or source change. RS1072 binds two prospective FrobeniusNorm() signatures on retained dense/sparse matrices, exact independent RED witnesses and separate two-pass work/allocation protocol. Only T2 and RED become ready; the larger-shape obligation remains open and no production signature or fixture is asserted compiled. RS1073 stages the named test-only independent Frobenius references and compiled absence observation, with retained T1/M3 replay and exact 879-file source continuity. RED closure requires durable evidence; candidate measurement, GREEN and larger-shape admission remain separate. RS1074 closes RED on durable RS1073 59/59 passing tests, seven named Frobenius RED witnesses, two absent compiled signatures, 128 independent small configurations, exact retained T1/M3 evidence and 879-file source continuity. The candidate two-pass recipe and its separately measured work/allocation remain prerequisites of GREEN readiness; no production implementation, new Discovery or capacity widening.";
foreach (var item in new string[] { "docs/planning/decisions/m18-frobenius-red-closure-rs1074.md", "docs/planning/ValidateM18FrobeniusRedClosure.cs", ".aura/workflow/reports/RS1073/attempt-001.json", ".workflow/runs/RS1073/preparation-proof.json" }) chunk["files"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
foreach (var item in new string[] { "docs/planning/decisions/m18-frobenius-red-closure-rs1074.md", "docs/planning/ValidateM18FrobeniusRedClosure.cs", ".aura/workflow/reports/RS1073/attempt-001.json", ".workflow/runs/RS1073/preparation-proof.json" }) chunk["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
foreach (var item in new string[] { "docs/planning/decisions/m18-frobenius-red-closure-rs1074.md", "docs/planning/ValidateM18FrobeniusRedClosure.cs", ".aura/workflow/reports/RS1073/attempt-001.json", ".workflow/runs/RS1073/preparation-proof.json" }) task["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
red["status"] = "done";
foreach (var item in new string[] { "docs/planning/decisions/m18-frobenius-red-closure-rs1074.md", "docs/planning/ValidateM18FrobeniusRedClosure.cs", ".aura/workflow/reports/RS1073/attempt-001.json", ".workflow/runs/RS1073/preparation-proof.json" }) red["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
Need(JsonNode.DeepEquals(expectedBacklog, actualBacklog), "unexpected product delta or lost requirement");
Need(JsonNode.DeepEquals(expectedPlan, actualPlan), "unexpected native delta or changed HOLD");
var report = JsonNode.Parse(File.ReadAllText(".aura/workflow/reports/RS1073/attempt-001.json"))!.AsObject();
Need(JsonNode.DeepEquals(report, Pinned(baseline, ".aura/workflow/reports/RS1073/attempt-001.json")), "pinned prior report");
Need((string?)report["runId"] == "RS1073" && (int?)report["attempt"] == 1 && (string?)report["outcome"] == "succeeded", "prior outcome");
Need(report["boundaryViolations"]!.AsArray().Count == 0 && report["progress"]!["transitions"]!.AsArray().Count == 2, "activation predecessor");
var transitions = report["progress"]!["transitions"]!.AsArray();
foreach (var (index, id) in new[] { (0, "M18-W01-C03-T2"), (1, "M18-W01-C03-T2-R") })
    Need((string?)transitions[index]!["id"] == id && (string?)transitions[index]!["beforeState"] == "ready" && (string?)transitions[index]!["afterState"] == "in-progress", "exact prior activation transition");
var validation = report["validations"]!.AsArray().Single(x => (string?)x?["Id"] == "math-rs1073-independent-production-and-retained-m3")!;
Need((int?)validation["ExitCode"] == 0, "prior test exit");
var output = (string)validation["StandardOutput"]!;
Need(output.Contains("Total tests: 59", StringComparison.Ordinal) && output.Contains("Passed: 59", StringComparison.Ordinal), "59 passing tests");
var passed = output.Split('\n').Select(x => x.Trim()).Where(x => x.StartsWith("Passed ", StringComparison.Ordinal) && x.Contains(" [", StringComparison.Ordinal)).Select(x => x[7..x.IndexOf(" [", StringComparison.Ordinal)]).Order(StringComparer.Ordinal).ToArray();
string[] expectedNames = new string[] { "ActualMetadataMatchesDocumentedOnlyDisposition", "AdditionRejectsIncompatibleShapesBeforeArithmetic", "ApproximateIrRoundTripPreservesValuesAndSignedZero", "BothDirectionsHaveFrozenRefusalClassesForMalformedAndOverBudgetInputs", "CandidateMatchesAllFrozenSmallOccupancyShapes", "CandidateRefusalsAndOwnershipMatchFrozenWitnesses", "CompiledFourPublicSignaturesAreExact", "CompiledMatricesLackBothCandidateNormOperations", "ConditionNumberIsInvariantUnderAdmittedPositiveScaling", "ConditionNumberIsInvariantUnderNegativeDiagonalSigns", "ConsumerAssemblyHasNoImplicitMathNetOrAuraBinding", "DiagonalTwoByTwoConditionIsRatioOfMagnitudes", "EmptyAndLeadingTrailingSegmentsHaveFrozenOffsets", "ExactRationalIrIsNeverSilentlyConvertedToDouble", "ExhaustiveSmallOccupanciesMatchIndependentOffsetsAndRetainedCoordinateOracle", "FiniteExtremeBitsAndNegativeSubnormalAreExact", "FiniteSolveWithNonfiniteResidualNormalizerDoesNotFabricateRelativeClaim", "HandVerifiedTwoByTwoSolveReportsSpectralConditionEstimate", "HouseholderQrChecksReconstructionNotArbitraryColumnSigns", "IndependentAllMasksAndTransposes", "IndependentAllSmallMasksAndTransposes", "IndependentBoundedShapes", "IndependentBoundsAndExtremeBits", "IndependentExtremeMagnitudeReferences", "IndependentLiteralAndCrossFormat", "IndependentRefusalsOwnershipAndReplay", "LiteralCrossFormatAndInvariance", "LiteralRectangularCsrAndCscWitnessesMatchIndependentDenseAndRetainedCoordinates", "MatrixShapeBudgetIsCheckedBeforeMaterialization", "MatrixVectorProductMatchesHandOracle", "MissingAndExtraMatrixEntriesAreRefused", "MultiplicationRejectsIncompatibleInnerDimensions", "MultiplicationWorkBudgetIsIndependentOfCellQuota", "NearDependentQrIsControlledByDeclaredRankTolerance", "NearSingularLuIsControlledByDeclaredPivotTolerance", "NonfiniteArithmeticDoesNotBecomeAValidResult", "NonfiniteBinary64InputsAreRejected", "ObserveFourDirectionsAtBoundedShapes", "ObserveFourDirectionsAtBoundedShapes", "OneByOneSolveDoesNotInventTwoByTwoCondition", "OwnershipAndReplayKeepFrozenReferencesIndependent", "OwnershipAndReplayWitnessesKeepReferenceAndRetainedCoordinatesSeparate", "ProductionMatchesAllFrozenSmallOccupancyShapes", "ProductionRefusalsAndOwnershipMatchFrozenWitnesses", "ProviderArrayConversionsCopyRatherThanAlias", "RetainedRefusalClassesAndReferenceOverflow", "RowPermutationsPreserveSystemSolutionNotVectorSignConventions", "SingletonAndMaximumSkinnyShapesHaveIndependentIndexFormula", "SingularMatrixProvidesNoUniqueSolutionOrConditionEstimate", "SixteenBySixteenDeclaredDimensionCapIsExecutable", "SparseCoordinatesAreSortedAndConvertExplicitlyToDense", "SparseDuplicateAndZeroCoordinatesAreRefused", "SparseEmptyMatrixHasOnlyZeroValues", "ThreeByThreeSolveDoesNotInventHigherOrderCondition", "TwoByTwoDenseAdditionMatchesIndependentHandOracle", "TwoByTwoDenseProductMatchesIndependentHandOracle", "UnresolvableSpectrumLeavesConditionUnavailableRatherThanInventingValue", "VectorDotProductKeepsApproximatePrecisionExplicit", "VerySmallUniformScalingPreservesFiniteAdmittedConditioning" };
Need(passed.SequenceEqual(expectedNames.Order(StringComparer.Ordinal)), "exact test identities");
static string[] Rows(string value, string prefix) => value.Split('\n').Select(x => x.Trim()).Where(x => x.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
Need(Rows(output, "M18-FROBENIUS-RED-").SequenceEqual(new[] { "M18-FROBENIUS-RED-ABSENCE|types=2|absent=2|PASS", "M18-FROBENIUS-RED-REFERENCE|masks=64|shapes=128|PASS" }), "exact independent RED markers");
var retained = Pinned(baseline, ".aura/workflow/reports/RS1072/attempt-001.json");
var retainedOutput = (string)retained["validations"]!.AsArray().Single(x => (string?)x?["Id"] == "math-rs1072-independent-production-and-retained-m3")!["StandardOutput"]!;
Need(Rows(output, "M18-SPARSE-").Length == 166 && Rows(output, "M18-SPARSE-").SequenceEqual(Rows(retainedOutput, "M18-SPARSE-")), "exact retained measurements and independent metadata rows");
var continuity = report["validations"]!.AsArray().Single(x => (string?)x?["Id"] == "math-rs1073-source-continuity")!;
Need((int?)continuity["ExitCode"] == 0 && ((string)continuity["StandardOutput"]!).Contains("MATH-RS1073-SOURCE-CONTINUITY|historical=874|retainedExtensions=4|baseline=878|added=1|current=879|otherDelta=0|PASS", StringComparison.Ordinal), "source continuity");
Console.WriteLine("MATH-RS1074-FROBENIUS-RED-CLOSURE|done=1|priorTests=59|redTests=7|absent=2|independentShapes=128|retainedRows=166|capacityWidened=0|otherDelta=0|PASS");
