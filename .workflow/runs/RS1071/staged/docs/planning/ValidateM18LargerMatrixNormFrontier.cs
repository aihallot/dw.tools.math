#:property PublishAot=false
using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;

const string baseline = "97f9594dd01f19e06e4a336be2438ce6aa74b406";
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS1071: " + detail);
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
Need((string?)expectedBacklog["plan_version"] == "0.1.735", "baseline version");
var chunk = expectedBacklog["chunks"]!.AsArray()[115]!;
var task = chunk["tasks"]!.AsArray()[1]!;
Need((string?)chunk["id"] == "M18-W01-C03" && (string?)chunk["status"] == "in_progress" &&
    (string?)chunk["tasks"]!.AsArray()[0]!["status"] == "done" &&
    chunk["tasks"]!.AsArray()[0]!["subtasks"]!.AsArray().All(x => (string?)x?["status"] == "done") &&
    (string?)task["id"] == "M18-W01-C03-T2" && (string?)task["status"] == "planned" &&
    task["subtasks"]!.AsArray().All(x => (string?)x?["status"] == "planned"), "retained T1 closure and T2 HOLD");
expectedBacklog["plan_version"] = "0.1.736";
chunk["readiness"] = "RS1071 reviews T2 larger matrices and norms after durable T1 closure. Frobenius norm is a candidate for separate RED readiness under retained bounds; larger capacity, T2-T5 and all other HOLDs remain not-ready or unchanged.";
chunk["refinement"] = "Preserve RS1056 prerequisites, explicit C02 integrated gate and all HOLDs. Retain the original C03 deliverables and acceptance unchanged. T1 is the only selected candidate; T2-T5 need separate named justified slices and retained M3 gates. No downstream demand, interval API, provider or wider capacity admission. RS1059 binds the exact future M18SparseStorageRedTests fixture, independent RS1058 witnesses and retained M3W01C02Tests command; no implementation or compiled new capability asserted. RS1060 stages independent literal, exhaustive, boundary, refusal and ownership RED witnesses and a compiled-signature absence observation; no implementation or GREEN admission. RS1061 closes RED on the observed 25/25 focused tests, including eight RED witnesses and four absent candidate signatures. Proposed bounded row/column traversal and the separate local measurement protocol are binding before GREEN readiness; no measured candidate costs or production implementation asserted. RS1062 and RS1063 establish and dispose candidate-only costs; RS1064 binds the exact four production methods, the parameterized X64 allocation ceilings, phase traversal, independent witnesses and retained M3 gate. Actual production measurement and qualification remain required; no implementation or API/Discovery admission by this readiness run. RS1065 stages only the four admitted production operations and a direct-call fixture with per-case allocation ceilings, measured phase visits, exact refusal and retained M3 checks; GREEN closure requires the durable result. No Discovery or provider admission. RS1066 binds all 164 candidate and production observation rows, 31 passing tests, 160 production-direction allocation samples and exact 877-file source continuity; all four actual directions meet the accepted per-case ceilings and exact traversal. VERIFY and API inventory/Discovery qualification require separate admission. RS1067 binds a separate independent VERIFY fixture, exact compiled metadata for the four methods including parameter and tuple names, Documented-only disposition, retained M3 and production measurements, and exact source continuity. No VERIFY execution or closure, new production behavior or Discovery admission by readiness. RS1068 stages the admitted independent fixture and four-member Documented-only disposition; actual local results and separate VERIFY closure remain required. RS1069 binds durable RS1068 36/36 tests, 8192 independent configurations, 58 refusals, four Documented-only CLR members and exact 878-file source continuity. VERIFY is complete; task closure and any subsequent task admission remain separate. RS1070 closes T1 on durable completed RED, GREEN and VERIFY leaves, the repeated 36-test qualification, four Documented-only members, bounded allocation/work and exact 878-file source continuity. The next task requires separate bounded frontier review and admission. RS1071 reviews retained dense/sparse and M3 factorization reuse; proposes a minimum scaled Frobenius norm slice with independent witnesses and separate work/allocation qualification. Larger shape capacity remains a separate HOLD until named demand and per-operation budgets are justified; no T2 readiness or source change.";
foreach (var item in new string[] { "docs/planning/decisions/m18-larger-matrix-norm-frontier-rs1071.md", "docs/planning/ValidateM18LargerMatrixNormFrontier.cs", ".aura/workflow/reports/RS1070/attempt-001.json", ".workflow/runs/RS1070/preparation-proof.json" }) chunk["files"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
foreach (var item in new string[] { "docs/planning/decisions/m18-larger-matrix-norm-frontier-rs1071.md", "docs/planning/ValidateM18LargerMatrixNormFrontier.cs", ".aura/workflow/reports/RS1070/attempt-001.json", ".workflow/runs/RS1070/preparation-proof.json" }) chunk["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
foreach (var item in new string[] { "dotnet test tests/projects/dw.tools.math.numerics.tests/dw.tools.math.numerics.tests.csproj --configuration Release --filter \"(FullyQualifiedName~M18SparseStorageRedTests&FullyQualifiedName!~CompiledSparseMatrixLacksAllFourCandidateOperations)|FullyQualifiedName~M18SparseStorageGreenTests|FullyQualifiedName~M18SparseStorageCandidateObservationTests|FullyQualifiedName~M18SparseStorageVerifyTests|FullyQualifiedName~M3W01C02Tests|FullyQualifiedName~M3W01C03T2Tests\" --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror" }) chunk["commands"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
foreach (var item in new string[] { "docs/planning/decisions/m18-larger-matrix-norm-frontier-rs1071.md", "docs/planning/ValidateM18LargerMatrixNormFrontier.cs", ".aura/workflow/reports/RS1070/attempt-001.json", ".workflow/runs/RS1070/preparation-proof.json" }) task["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
Need(JsonNode.DeepEquals(expectedBacklog, actualBacklog), "unexpected product delta or lost requirement");
Need(JsonNode.DeepEquals(expectedPlan, actualPlan), "unexpected native delta or changed HOLD");
var report = JsonNode.Parse(File.ReadAllText(".aura/workflow/reports/RS1070/attempt-001.json"))!.AsObject();
Need((string?)report["runId"] == "RS1070" && (int?)report["attempt"] == 1 && (string?)report["outcome"] == "succeeded", "prior outcome");
var validation = report["validations"]!.AsArray().Single(x => (string?)x?["Id"] == "math-rs1070-independent-production-and-retained-m3")!;
Need((int?)validation["ExitCode"] == 0, "prior test exit");
var output = (string)validation["StandardOutput"]!;
Need(output.Contains("Total tests: 36", StringComparison.Ordinal) && output.Contains("Passed: 36", StringComparison.Ordinal), "prior test total");
var passed = output.Split('\n').Select(x => x.Trim()).Where(x => x.StartsWith("Passed ", StringComparison.Ordinal) && x.Contains(" [", StringComparison.Ordinal)).Select(x => x[7..x.IndexOf(" [", StringComparison.Ordinal)]).Order(StringComparer.Ordinal).ToArray();
string[] expectedNames = ["ObserveFourDirectionsAtBoundedShapes", "CandidateMatchesAllFrozenSmallOccupancyShapes", "CandidateRefusalsAndOwnershipMatchFrozenWitnesses", "CompiledFourPublicSignaturesAreExact", "ObserveFourDirectionsAtBoundedShapes", "ProductionMatchesAllFrozenSmallOccupancyShapes", "ProductionRefusalsAndOwnershipMatchFrozenWitnesses", "LiteralRectangularCsrAndCscWitnessesMatchIndependentDenseAndRetainedCoordinates", "EmptyAndLeadingTrailingSegmentsHaveFrozenOffsets", "SingletonAndMaximumSkinnyShapesHaveIndependentIndexFormula", "FiniteExtremeBitsAndNegativeSubnormalAreExact", "ExhaustiveSmallOccupanciesMatchIndependentOffsetsAndRetainedCoordinateOracle", "BothDirectionsHaveFrozenRefusalClassesForMalformedAndOverBudgetInputs", "OwnershipAndReplayWitnessesKeepReferenceAndRetainedCoordinatesSeparate", "TwoByTwoDenseAdditionMatchesIndependentHandOracle", "TwoByTwoDenseProductMatchesIndependentHandOracle", "MatrixVectorProductMatchesHandOracle", "VectorDotProductKeepsApproximatePrecisionExplicit", "AdditionRejectsIncompatibleShapesBeforeArithmetic", "MultiplicationRejectsIncompatibleInnerDimensions", "MatrixShapeBudgetIsCheckedBeforeMaterialization", "MultiplicationWorkBudgetIsIndependentOfCellQuota", "NonfiniteBinary64InputsAreRejected", "NonfiniteArithmeticDoesNotBecomeAValidResult", "SparseCoordinatesAreSortedAndConvertExplicitlyToDense", "SparseDuplicateAndZeroCoordinatesAreRefused", "ApproximateIrRoundTripPreservesValuesAndSignedZero", "ExactRationalIrIsNeverSilentlyConvertedToDouble", "ProviderArrayConversionsCopyRatherThanAlias", "MissingAndExtraMatrixEntriesAreRefused", "SparseEmptyMatrixHasOnlyZeroValues", "IndependentLiteralAndCrossFormat", "IndependentAllMasksAndTransposes", "IndependentBoundsAndExtremeBits", "IndependentRefusalsOwnershipAndReplay", "ActualMetadataMatchesDocumentedOnlyDisposition"];
Need(passed.SequenceEqual(expectedNames.Order(StringComparer.Ordinal)), "exact test identities");
var cases = new (string Name, int R, int C, int N, int Create, int Dense)[]
{
    ("literal",3,4,4,1080,320), ("extreme",2,2,4,1080,192),
    ("1x4096-empty",1,4096,0,272,65664), ("1x4096-full",1,4096,4096,470640,65664),
    ("4096x1-empty",4096,1,0,272,65664), ("4096x1-full",4096,1,4096,470640,65664),
    ("64x64-empty",64,64,0,272,65664), ("64x64-full",64,64,4096,470640,65664)
};
static int Align(int value) => (value + 7) / 8 * 8;
var expectedRows = new List<string>();
var maxima = new int[4];
var ceilings = new int[4];
foreach (bool production in new[] { false, true })
{
    string prefix = production ? "M18-SPARSE-PRODUCTION-" : "M18-SPARSE-";
    expectedRows.Add(prefix + "RUNTIME|.NET 11.0.1|version=11.0.1|tfm=.NETCoreApp,Version=v8.0|arch=X64|samples=5|warmups=3");
    foreach (var (name, r, c, n, create, dense) in cases)
    {
        void Allocation(string operation, int bytes) => expectedRows.Add($"{prefix}ALLOC|{name}|{operation}|samples={string.Join(",", Enumerable.Repeat(bytes,5))}|min={bytes}|max={bytes}");
        Allocation("retained-create", create);
        Allocation("retained-to-dense", dense);
        foreach (bool csc in new[] { false, true })
        {
            string format = csc ? "CSC" : "CSR";
            int m = csc ? c : r;
            int extraImport = csc ? Align(24+4*r) : 0;
            int extraExport = Align(4*(m+1))+Align(4*n)+8*n+(csc ? Align(24+4*m) : 0);
            int import = (production ? 88 : 112)+40*n+extraImport;
            int export = (production ? 168 : 240)+extraExport;
            int importCeil = 1024+40*n+extraImport;
            int exportCeil = 1024+extraExport;
            Need(import <= importCeil && export <= exportCeil, "per-case allocation ceiling");
            if (production)
            {
                int i = csc ? 2 : 0;
                maxima[i] = Math.Max(maxima[i], import); maxima[i+1] = Math.Max(maxima[i+1], export);
                ceilings[i] = Math.Max(ceilings[i], importCeil); ceilings[i+1] = Math.Max(ceilings[i+1], exportCeil);
            }
            Allocation(format+"|import", import);
            Allocation(format+"|export", export);
            expectedRows.Add($"{prefix}WORK|{name}|{format}|import|offsets={m+1}|segments={2*m}|checked={n}|counts={(csc?n:0)}|prefix={(csc?r:0)}|cursors={(csc?n:0)}|writes={n}|copies=0");
            expectedRows.Add($"{prefix}WORK|{name}|{format}|export|offsets=0|segments=0|checked=0|counts={n}|prefix={m}|cursors={(csc?m+n:0)}|writes={n}|copies=0");
        }
    }
    expectedRows.Add(prefix + "OBSERVATION|cases=8|" + (production ? "productionDirections" : "candidateDirections") + "=32|retainedContext=16|samplesPerDirection=5|PASS");
}
var actualRows = output.Split('\n').Select(x => x.Trim()).Where(x => x.StartsWith("M18-SPARSE-", StringComparison.Ordinal) && !x.StartsWith("M18-SPARSE-VERIFY", StringComparison.Ordinal)).ToArray();
Need(actualRows.Length == 164 && actualRows.SequenceEqual(expectedRows), "exact durable candidate and production rows");
Need(maxima.SequenceEqual(new[] {163928,65712,180336,82120}) && ceilings.SequenceEqual(new[] {164864,66568,181272,82976}), "allocation maxima");
var sourceValidation = report["validations"]!.AsArray().Single(x => (string?)x?["Id"] == "math-rs1070-source-continuity")!;
Need((int?)sourceValidation["ExitCode"] == 0 && ((string)sourceValidation["StandardOutput"]!).Contains("MATH-RS1068-SOURCE-CONTINUITY|historical=874|retainedExtensions=3|baseline=877|added=1|current=878|otherDelta=0|PASS", StringComparison.Ordinal), "source continuity");
var independent = output.Split('\n').Select(x => x.Trim()).Where(x => x.StartsWith("M18-SPARSE-VERIFY", StringComparison.Ordinal)).ToArray();
Need(independent.SequenceEqual(new[] { "M18-SPARSE-VERIFY|masks=4096|shapes=8192|PASS", "M18-SPARSE-VERIFY-METADATA|members=4|documented=4|agentCallable=0|brokerReady=0|PASS" }), "independent and compiled metadata markers");
const string dispositionPath = "docs/discovery/qualification/m18-sparse-storage-api-disposition.json";
var disposition = JsonNode.Parse(File.ReadAllText(dispositionPath))!.AsObject();
Need(JsonNode.DeepEquals(disposition, Pinned(baseline, dispositionPath)), "retained disposition changed");
Need((string?)disposition["sourceGitBlob"] == "cb9c1a6a2cb8ecabb18e885f67ce7f7d2daa2096", "production source blob");
var members = disposition["entries"]!.AsArray();
Need(members.Select(x => (string?)x?["member"]).SequenceEqual(new[] { "FromCsr", "FromCsc", "ToCsr", "ToCsc" }), "four exact members");
Need(members.All(x => (string?)x?["status"] == "Documented" && (bool?)x?["agentCallable"] == false && (bool?)x?["brokerReady"] == false), "documented-only boundary");
foreach (var (run, attempt, leaf, validationId, count) in new[] {
    ("RS1061", 2, "R", "math-rs1061-sparse-storage-red-and-retained-m3", 25),
    ("RS1066", 1, "G", "math-rs1066-production-and-retained-m3", 31),
    ("RS1069", 1, "V", "math-rs1069-independent-production-and-retained-m3", 36) })
{
    var closure = JsonNode.Parse(File.ReadAllText($".aura/workflow/reports/{run}/attempt-{attempt:D3}.json"))!.AsObject();
    Need((string?)closure["runId"] == run && (int?)closure["attempt"] == attempt && (string?)closure["outcome"] == "succeeded", "durable leaf closure " + run);
    Need(closure["boundaryViolations"]!.AsArray().Count == 0, "leaf boundary " + run);
    var transitions = closure["progress"]!["transitions"]!.AsArray();
    Need(transitions.Count == 1, "leaf-only closure " + run);
    var transition = transitions[0]!;
    Need((string?)transition["id"] == "M18-W01-C03-T1-" + leaf && (string?)transition["beforeState"] == "in-progress" && (string?)transition["afterState"] == "done" && (bool?)transition["completed"] == true && !string.IsNullOrWhiteSpace((string?)transition["achievement"]), "leaf completion " + run);
    var test = closure["validations"]!.AsArray().Single(x => (string?)x?["Id"] == validationId)!;
    Need((int?)test["ExitCode"] == 0 && ((string)test["StandardOutput"]!).Contains($"Total tests: {count}", StringComparison.Ordinal) && ((string)test["StandardOutput"]!).Contains($"Passed: {count}", StringComparison.Ordinal), "leaf test result " + run);
}
Need(JsonNode.DeepEquals(report, Pinned(baseline, ".aura/workflow/reports/RS1070/attempt-001.json")), "pinned prior report");
var transitionT1 = report["progress"]!["transitions"]!.AsArray();
Need(transitionT1.Count == 1 && (string?)transitionT1[0]!["id"] == "M18-W01-C03-T1" && (string?)transitionT1[0]!["afterState"] == "done" && (bool?)transitionT1[0]!["completed"] == true, "T1-only closure");
Need(File.Exists("docs/planning/decisions/m18-larger-matrix-norm-frontier-rs1071.md"), "frontier review present");
Console.WriteLine("MATH-RS1071-T2-FRONTIER|priorTests=36|observationRows=164|independentShapes=8192|members=4|T2Ready=0|capacityWidened=0|otherDelta=0|PASS");
