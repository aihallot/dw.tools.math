#:property PublishAot=false
using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;

const string baseline = "248a7aab2413c6a0b4d3f39270efd2b969644676";
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS1073: " + detail);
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
static void VerifySourceDelta(string currentPin)
{
    string Git(params string[] args)
    {
        using var p=new Process{StartInfo=new ProcessStartInfo("git"){UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true}};
        foreach(var a in args)p.StartInfo.ArgumentList.Add(a);
        if(!p.Start())throw new InvalidOperationException("Git unavailable.");
        var o=p.StandardOutput.ReadToEndAsync();var e=p.StandardError.ReadToEndAsync();
        if(!p.WaitForExit(30000)){p.Kill(true);throw new TimeoutException("Git timeout.");}
        var output=o.GetAwaiter().GetResult();var error=e.GetAwaiter().GetResult();
        if(p.ExitCode!=0)throw new InvalidDataException("Git "+string.Join(" ",args)+" exited "+p.ExitCode+": "+output+" "+error);
        return output;
    }
    string[] scopes=["src","tests/projects","tools","samples","global.json","Directory.Build.props","Directory.Build.targets","Directory.Packages.props","NuGet.config","dw.tools.math.slnx"];
    Dictionary<string,string> Tree(string pin)
    {
        var result=new Dictionary<string,string>(StringComparer.Ordinal);
        foreach(var line in Git(["ls-tree","-r",pin,"--",..scopes]).Split('\n',StringSplitOptions.RemoveEmptyEntries))
        {
            var parts=line.TrimEnd('\r').Split('\t',2);
            var meta=parts[0].Split(' ');
            if(meta[1]!="blob")throw new InvalidDataException("Unexpected tree entry.");
            result.Add(parts[1],meta[2]);
        }
        return result;
    }
    var before=Tree("92a1cd3f6ad56449b1d55db4b2eb4e20c8cada3c");var after=Tree("d89b8109235812316b81bb8417754d612d7a73c7");
    var rows=new JsonArray();
    foreach(var path in before.Keys.Union(after.Keys,StringComparer.Ordinal).Order(StringComparer.Ordinal))
    {
        before.TryGetValue(path,out var a);after.TryGetValue(path,out var b);
        if(a!=b)rows.Add(new JsonObject{["path"]=path,["before"]=a,["after"]=b});
    }
    var expected=JsonNode.Parse(File.ReadAllText("docs/discovery/qualification/m13-source-delta-rs1042.json"))!;
    if(before.Count!=430||after.Count!=874||rows.Count!=458||!JsonNode.DeepEquals(rows,expected["rows"]))throw new InvalidDataException("Pinned source delta differs.");
    var current = Tree(currentPin);
    const string production = "src/projects/dw.tools.math.numerics/NumericalMatrices.cs";
    const string fixture = "tests/projects/dw.tools.math.numerics.tests/M18FrobeniusNormRedTests.cs";
    Need(current.Count == 878, "pinned source count");
    foreach (var item in after)
        Need(current.TryGetValue(item.Key, out var actual) && actual == (item.Key == production ? "cb9c1a6a2cb8ecabb18e885f67ce7f7d2daa2096" : item.Value), "historical source changed: " + item.Key);
    foreach (var (path, blob) in new[] {
        ("tests/projects/dw.tools.math.numerics.tests/M18SparseStorageRedTests.cs","71f4682e83b099b1ac37e21394803008d7b8700b"),
        ("tests/projects/dw.tools.math.numerics.tests/M18SparseStorageCandidateObservationTests.cs","710278b15b0613c19b9f8ccca4826eee3853d739"),
        ("tests/projects/dw.tools.math.numerics.tests/M18SparseStorageGreenTests.cs","d7198ed581f5c617e2e199e68cf9d122680b06df"),
        ("tests/projects/dw.tools.math.numerics.tests/M18SparseStorageVerifyTests.cs","89270cadf391995404399eaeafb9130caf634cc1") })
        Need(!after.ContainsKey(path) && current.TryGetValue(path, out var actual) && actual == blob, "retained fixture " + path);
    Need(!current.ContainsKey(fixture), "new fixture already in baseline");
    var tracked = Git(["diff","--name-status","--no-renames",currentPin,"--",..scopes]).Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r')).ToHashSet(StringComparer.Ordinal);
    var untracked = Git(["ls-files","--others","--exclude-standard","--",..scopes]).Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r')).ToHashSet(StringComparer.Ordinal);
    if (tracked.Remove("A\t"+fixture)) Need(untracked.Count == 0, "unexpected untracked source");
    else Need(untracked.Remove(fixture) && untracked.Count == 0, "missing or unexpected untracked source");
    Need(tracked.Count == 0, "unexpected tracked source delta");
    Console.WriteLine("MATH-RS1042-SOURCE-DELTA|before=430|after=874|added=444|modified=14|removed=0|PASS");
    Console.WriteLine("MATH-RS1073-SOURCE-CONTINUITY|historical=874|retainedExtensions=4|baseline=878|added=1|current=879|otherDelta=0|PASS");
}
foreach (var path in new string[] { "docs/planning/decisions/m18-frobenius-red-references-rs1073.md", "docs/planning/ValidateM18FrobeniusRedActivation.cs", "tests/projects/dw.tools.math.numerics.tests/M18FrobeniusNormRedTests.cs" })
    Need(File.ReadAllBytes(Path.Combine(".workflow","runs","RS1073","staged",path)).AsSpan().SequenceEqual(File.ReadAllBytes(path)), "staged mirror mismatch: "+path);
VerifySourceDelta(baseline);
if (args is ["--verify-source"]) return;
Need(args is ["--check"], "expected --check");
const string backlogPath = "docs/planning/backlog.json";
const string planPath = ".aura/workflow/plan/project.json";
var expectedBacklog = Pinned(baseline, backlogPath);
var expectedPlan = Pinned(baseline, planPath);
var actualBacklog = JsonNode.Parse(File.ReadAllText(backlogPath))!.AsObject();
var actualPlan = JsonNode.Parse(File.ReadAllText(planPath))!.AsObject();
Need((string?)expectedBacklog["plan_version"] == "0.1.737", "baseline version");
var chunk = expectedBacklog["chunks"]!.AsArray()[115]!;
var task = chunk["tasks"]!.AsArray()[1]!;
var red = task["subtasks"]!.AsArray()[0]!;
var nativeTask = expectedPlan["milestones"]!.AsArray()[18]!["workPackages"]!.AsArray()[0]!["phases"]!.AsArray()[2]!["tasks"]!.AsArray()[1]!;
var nativeRed = nativeTask["subtasks"]!.AsArray()[0]!;
Need((string?)task["status"] == "ready" && (string?)red["status"] == "ready" && (string?)nativeTask["state"] == "ready" && (string?)nativeRed["state"] == "ready", "ready baseline");
nativeTask["state"] = "in-progress";
nativeRed["state"] = "in-progress";
expectedBacklog["plan_version"] = "0.1.738";
chunk["readiness"] = "RS1073 activates only C03/T2 and T2/R under retained capacity. T2-G/V, T3-T5 and all other HOLDs remain not-ready or unchanged; larger-shape admission remains deferred.";
chunk["refinement"] = "Preserve RS1056 prerequisites, explicit C02 integrated gate and all HOLDs. Retain the original C03 deliverables and acceptance unchanged. T1 is the only selected candidate; T2-T5 need separate named justified slices and retained M3 gates. No downstream demand, interval API, provider or wider capacity admission. RS1059 binds the exact future M18SparseStorageRedTests fixture, independent RS1058 witnesses and retained M3W01C02Tests command; no implementation or compiled new capability asserted. RS1060 stages independent literal, exhaustive, boundary, refusal and ownership RED witnesses and a compiled-signature absence observation; no implementation or GREEN admission. RS1061 closes RED on the observed 25/25 focused tests, including eight RED witnesses and four absent candidate signatures. Proposed bounded row/column traversal and the separate local measurement protocol are binding before GREEN readiness; no measured candidate costs or production implementation asserted. RS1062 and RS1063 establish and dispose candidate-only costs; RS1064 binds the exact four production methods, the parameterized X64 allocation ceilings, phase traversal, independent witnesses and retained M3 gate. Actual production measurement and qualification remain required; no implementation or API/Discovery admission by this readiness run. RS1065 stages only the four admitted production operations and a direct-call fixture with per-case allocation ceilings, measured phase visits, exact refusal and retained M3 checks; GREEN closure requires the durable result. No Discovery or provider admission. RS1066 binds all 164 candidate and production observation rows, 31 passing tests, 160 production-direction allocation samples and exact 877-file source continuity; all four actual directions meet the accepted per-case ceilings and exact traversal. VERIFY and API inventory/Discovery qualification require separate admission. RS1067 binds a separate independent VERIFY fixture, exact compiled metadata for the four methods including parameter and tuple names, Documented-only disposition, retained M3 and production measurements, and exact source continuity. No VERIFY execution or closure, new production behavior or Discovery admission by readiness. RS1068 stages the admitted independent fixture and four-member Documented-only disposition; actual local results and separate VERIFY closure remain required. RS1069 binds durable RS1068 36/36 tests, 8192 independent configurations, 58 refusals, four Documented-only CLR members and exact 878-file source continuity. VERIFY is complete; task closure and any subsequent task admission remain separate. RS1070 closes T1 on durable completed RED, GREEN and VERIFY leaves, the repeated 36-test qualification, four Documented-only members, bounded allocation/work and exact 878-file source continuity. The next task requires separate bounded frontier review and admission. RS1071 reviews retained dense/sparse and M3 factorization reuse; proposes a minimum scaled Frobenius norm slice with independent witnesses and separate work/allocation qualification. Larger shape capacity remains a separate HOLD until named demand and per-operation budgets are justified; no T2 readiness or source change. RS1072 binds two prospective FrobeniusNorm() signatures on retained dense/sparse matrices, exact independent RED witnesses and separate two-pass work/allocation protocol. Only T2 and RED become ready; the larger-shape obligation remains open and no production signature or fixture is asserted compiled. RS1073 stages the named test-only independent Frobenius references and compiled absence observation, with retained T1/M3 replay and exact 879-file source continuity. RED closure requires durable evidence; candidate measurement, GREEN and larger-shape admission remain separate.";
foreach (var item in new string[] { "docs/planning/decisions/m18-frobenius-red-references-rs1073.md", "docs/planning/ValidateM18FrobeniusRedActivation.cs", "tests/projects/dw.tools.math.numerics.tests/M18FrobeniusNormRedTests.cs", ".aura/workflow/reports/RS1072/attempt-001.json", ".workflow/runs/RS1072/preparation-proof.json" }) chunk["files"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
foreach (var item in new string[] { "docs/planning/decisions/m18-frobenius-red-references-rs1073.md", "docs/planning/ValidateM18FrobeniusRedActivation.cs", "tests/projects/dw.tools.math.numerics.tests/M18FrobeniusNormRedTests.cs", ".aura/workflow/reports/RS1072/attempt-001.json", ".workflow/runs/RS1072/preparation-proof.json" }) chunk["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
foreach (var item in new string[] { "dotnet test tests/projects/dw.tools.math.numerics.tests/dw.tools.math.numerics.tests.csproj --configuration Release --filter \"(FullyQualifiedName~M18SparseStorageRedTests&FullyQualifiedName!~CompiledSparseMatrixLacksAllFourCandidateOperations)|FullyQualifiedName~M18SparseStorageGreenTests|FullyQualifiedName~M18SparseStorageCandidateObservationTests|FullyQualifiedName~M18SparseStorageVerifyTests|FullyQualifiedName~M3W01C02Tests|FullyQualifiedName~M3W01C03T2Tests|FullyQualifiedName~M18FrobeniusNormRedTests\" --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror" }) chunk["commands"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
task["status"] = "in_progress";
foreach (var item in new string[] { "docs/planning/decisions/m18-frobenius-red-references-rs1073.md", "docs/planning/ValidateM18FrobeniusRedActivation.cs", "tests/projects/dw.tools.math.numerics.tests/M18FrobeniusNormRedTests.cs", ".aura/workflow/reports/RS1072/attempt-001.json", ".workflow/runs/RS1072/preparation-proof.json" }) task["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
red["status"] = "in_progress";
foreach (var item in new string[] { "docs/planning/decisions/m18-frobenius-red-references-rs1073.md", "docs/planning/ValidateM18FrobeniusRedActivation.cs", "tests/projects/dw.tools.math.numerics.tests/M18FrobeniusNormRedTests.cs", ".aura/workflow/reports/RS1072/attempt-001.json", ".workflow/runs/RS1072/preparation-proof.json" }) red["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
Need(JsonNode.DeepEquals(expectedBacklog, actualBacklog), "unexpected product delta or lost requirement");
Need(JsonNode.DeepEquals(expectedPlan, actualPlan), "unexpected native delta or changed HOLD");
var report = JsonNode.Parse(File.ReadAllText(".aura/workflow/reports/RS1072/attempt-001.json"))!.AsObject();
Need(JsonNode.DeepEquals(report, Pinned(baseline, ".aura/workflow/reports/RS1072/attempt-001.json")), "pinned prior report");
Need((string?)report["runId"] == "RS1072" && (int?)report["attempt"] == 1 && (string?)report["outcome"] == "succeeded", "prior outcome");
Need(report["boundaryViolations"]!.AsArray().Count == 0 && report["progress"]!["transitions"]!.AsArray().Count == 2, "readiness predecessor");
var validation = report["validations"]!.AsArray().Single(x => (string?)x?["Id"] == "math-rs1072-independent-production-and-retained-m3")!;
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
var continuity = report["validations"]!.AsArray().Single(x => (string?)x?["Id"] == "math-rs1072-source-continuity")!;
Need((int?)continuity["ExitCode"] == 0 && ((string)continuity["StandardOutput"]!).Contains("MATH-RS1068-SOURCE-CONTINUITY|historical=874|retainedExtensions=3|baseline=877|added=1|current=878|otherDelta=0|PASS", StringComparison.Ordinal), "source continuity");
var transitions = report["progress"]!["transitions"]!.AsArray();
foreach (var (index, id) in new[] { (0, "M18-W01-C03-T2"), (1, "M18-W01-C03-T2-R") })
    Need((string?)transitions[index]!["id"] == id && (string?)transitions[index]!["beforeState"] == "not-ready" && (string?)transitions[index]!["afterState"] == "ready", "exact prior readiness transition");
Console.WriteLine("MATH-RS1073-FROBENIUS-RED-ACTIVATION|active=2|red=1|priorTests=52|retainedRows=166|capacityWidened=0|otherDelta=0|PASS");
