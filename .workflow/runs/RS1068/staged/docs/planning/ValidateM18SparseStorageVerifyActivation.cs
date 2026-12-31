#:property PublishAot=false
using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;

const string baseline = "24903f6ba7c4ea249f122a178e4e7e6282830c66";
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS1068: " + detail);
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
    const string fixture = "tests/projects/dw.tools.math.numerics.tests/M18SparseStorageVerifyTests.cs";
    Need(current.Count == 877, "pinned source count");
    foreach (var item in after)
        Need(current.TryGetValue(item.Key, out var actual) && actual == (item.Key == production ? "cb9c1a6a2cb8ecabb18e885f67ce7f7d2daa2096" : item.Value), "historical source changed: " + item.Key);
    foreach (var (path, blob) in new[] {
        ("tests/projects/dw.tools.math.numerics.tests/M18SparseStorageRedTests.cs","71f4682e83b099b1ac37e21394803008d7b8700b"),
        ("tests/projects/dw.tools.math.numerics.tests/M18SparseStorageCandidateObservationTests.cs","710278b15b0613c19b9f8ccca4826eee3853d739"),
        ("tests/projects/dw.tools.math.numerics.tests/M18SparseStorageGreenTests.cs","d7198ed581f5c617e2e199e68cf9d122680b06df") })
        Need(!after.ContainsKey(path) && current.TryGetValue(path, out var actual) && actual == blob, "retained fixture " + path);
    Need(!current.ContainsKey(fixture), "new fixture already in baseline");
    var tracked = Git(["diff","--name-status","--no-renames",currentPin,"--",..scopes]).Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r')).ToHashSet(StringComparer.Ordinal);
    var untracked = Git(["ls-files","--others","--exclude-standard","--",..scopes]).Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r')).ToHashSet(StringComparer.Ordinal);
    if (tracked.Remove("A\t"+fixture)) Need(untracked.Count == 0, "unexpected untracked source");
    else Need(untracked.Remove(fixture) && untracked.Count == 0, "missing or unexpected untracked source");
    Need(tracked.Count == 0, "unexpected tracked source delta");
    Console.WriteLine("MATH-RS1042-SOURCE-DELTA|before=430|after=874|added=444|modified=14|removed=0|PASS");
    Console.WriteLine("MATH-RS1068-SOURCE-CONTINUITY|historical=874|retainedExtensions=3|baseline=877|added=1|current=878|otherDelta=0|PASS");
}
foreach (var path in new string[] { "tests/projects/dw.tools.math.numerics.tests/M18SparseStorageVerifyTests.cs", "docs/discovery/qualification/m18-sparse-storage-api-disposition.json", "docs/planning/decisions/m18-sparse-storage-verify-activation-rs1068.md", "docs/planning/ValidateM18SparseStorageVerifyActivation.cs" })
    Need(File.ReadAllBytes(Path.Combine(".workflow","runs","RS1068","staged",path)).AsSpan().SequenceEqual(File.ReadAllBytes(path)), "staged mirror mismatch: "+path);
VerifySourceDelta(baseline);
if (args is ["--verify-source"]) return;
Need(args is ["--check"], "expected --check");
const string backlogPath = "docs/planning/backlog.json";
const string planPath = ".aura/workflow/plan/project.json";
var expectedBacklog = Pinned(baseline, backlogPath);
var expectedPlan = Pinned(baseline, planPath);
var actualBacklog = JsonNode.Parse(File.ReadAllText(backlogPath))!.AsObject();
var actualPlan = JsonNode.Parse(File.ReadAllText(planPath))!.AsObject();
Need((string?)expectedBacklog["plan_version"] == "0.1.732", "baseline version");
var chunk = expectedBacklog["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03")!;
var task = chunk["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1")!;
var verify = task["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1-V")!;
var phase = expectedPlan["milestones"]!.AsArray().Single(x => (string?)x?["id"] == "M18")!["workPackages"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01")!["phases"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03")!;
var nativeTask = phase["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1")!;
var nativeVerify = nativeTask["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1-V")!;
Need((string?)verify["status"] == "ready" && (string?)nativeVerify["state"] == "ready", "baseline VERIFY");
Need((string?)task["status"] == "in_progress" && (string?)nativeTask["state"] == "in-progress" &&
    (string?)task["subtasks"]!.AsArray()[0]!["status"] == "done" && (string?)nativeTask["subtasks"]!.AsArray()[0]!["state"] == "done", "RED and ancestors");
Need((string?)task["subtasks"]!.AsArray()[1]!["status"] == "done" && (string?)nativeTask["subtasks"]!.AsArray()[1]!["state"] == "done", "GREEN predecessor");
nativeVerify["state"] = "in-progress";
expectedBacklog["plan_version"] = "0.1.733";
chunk["readiness"] = "RS1068 activates only C03/T1/V for bounded independent CSR/CSC verification; RED and GREEN stay done and all other HOLDs remain unchanged.";
chunk["refinement"] = "Preserve RS1056 prerequisites, explicit C02 integrated gate and all HOLDs. Retain the original C03 deliverables and acceptance unchanged. T1 is the only selected candidate; T2-T5 need separate named justified slices and retained M3 gates. No downstream demand, interval API, provider or wider capacity admission. RS1059 binds the exact future M18SparseStorageRedTests fixture, independent RS1058 witnesses and retained M3W01C02Tests command; no implementation or compiled new capability asserted. RS1060 stages independent literal, exhaustive, boundary, refusal and ownership RED witnesses and a compiled-signature absence observation; no implementation or GREEN admission. RS1061 closes RED on the observed 25/25 focused tests, including eight RED witnesses and four absent candidate signatures. Proposed bounded row/column traversal and the separate local measurement protocol are binding before GREEN readiness; no measured candidate costs or production implementation asserted. RS1062 and RS1063 establish and dispose candidate-only costs; RS1064 binds the exact four production methods, the parameterized X64 allocation ceilings, phase traversal, independent witnesses and retained M3 gate. Actual production measurement and qualification remain required; no implementation or API/Discovery admission by this readiness run. RS1065 stages only the four admitted production operations and a direct-call fixture with per-case allocation ceilings, measured phase visits, exact refusal and retained M3 checks; GREEN closure requires the durable result. No Discovery or provider admission. RS1066 binds all 164 candidate and production observation rows, 31 passing tests, 160 production-direction allocation samples and exact 877-file source continuity; all four actual directions meet the accepted per-case ceilings and exact traversal. VERIFY and API inventory/Discovery qualification require separate admission. RS1067 binds a separate independent VERIFY fixture, exact compiled metadata for the four methods including parameter and tuple names, Documented-only disposition, retained M3 and production measurements, and exact source continuity. No VERIFY execution or closure, new production behavior or Discovery admission by readiness. RS1068 stages the admitted independent fixture and four-member Documented-only disposition; actual local results and separate VERIFY closure remain required.";
foreach (var item in new string[] { "docs/planning/decisions/m18-sparse-storage-verify-activation-rs1068.md", "docs/planning/ValidateM18SparseStorageVerifyActivation.cs", "tests/projects/dw.tools.math.numerics.tests/M18SparseStorageVerifyTests.cs", "docs/discovery/qualification/m18-sparse-storage-api-disposition.json", ".aura/workflow/reports/RS1067/attempt-001.json", ".workflow/runs/RS1067/preparation-proof.json" }) chunk["files"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
foreach (var item in new string[] { "docs/planning/decisions/m18-sparse-storage-verify-activation-rs1068.md", "docs/planning/ValidateM18SparseStorageVerifyActivation.cs", "tests/projects/dw.tools.math.numerics.tests/M18SparseStorageVerifyTests.cs", "docs/discovery/qualification/m18-sparse-storage-api-disposition.json", ".aura/workflow/reports/RS1067/attempt-001.json", ".workflow/runs/RS1067/preparation-proof.json" }) chunk["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
foreach (var item in new string[] { "dotnet test tests/projects/dw.tools.math.numerics.tests/dw.tools.math.numerics.tests.csproj --configuration Release --filter \"(FullyQualifiedName~M18SparseStorageRedTests&FullyQualifiedName!~CompiledSparseMatrixLacksAllFourCandidateOperations)|FullyQualifiedName~M18SparseStorageGreenTests|FullyQualifiedName~M18SparseStorageCandidateObservationTests|FullyQualifiedName~M18SparseStorageVerifyTests|FullyQualifiedName~M3W01C02Tests\" --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror" }) chunk["commands"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
verify["status"] = "in_progress";
foreach (var item in new string[] { "docs/planning/decisions/m18-sparse-storage-verify-activation-rs1068.md", "docs/planning/ValidateM18SparseStorageVerifyActivation.cs", "tests/projects/dw.tools.math.numerics.tests/M18SparseStorageVerifyTests.cs", "docs/discovery/qualification/m18-sparse-storage-api-disposition.json", ".aura/workflow/reports/RS1067/attempt-001.json", ".workflow/runs/RS1067/preparation-proof.json" }) verify["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
Need(JsonNode.DeepEquals(expectedBacklog, actualBacklog), "unexpected product delta or lost requirement");
Need(JsonNode.DeepEquals(expectedPlan, actualPlan), "unexpected native delta or changed HOLD");
var report = JsonNode.Parse(File.ReadAllText(".aura/workflow/reports/RS1067/attempt-001.json"))!.AsObject();
Need((string?)report["runId"] == "RS1067" && (int?)report["attempt"] == 1 && (string?)report["outcome"] == "succeeded", "prior outcome");
var validation = report["validations"]!.AsArray().Single(x => (string?)x?["Id"] == "math-rs1067-production-and-retained-m3")!;
Need((int?)validation["ExitCode"] == 0, "prior test exit");
var output = (string)validation["StandardOutput"]!;
Need(output.Contains("Total tests: 31", StringComparison.Ordinal) && output.Contains("Passed: 31", StringComparison.Ordinal), "prior test total");
var passed = output.Split('\n').Select(x => x.Trim()).Where(x => x.StartsWith("Passed ", StringComparison.Ordinal) && x.Contains(" [", StringComparison.Ordinal)).Select(x => x[7..x.IndexOf(" [", StringComparison.Ordinal)]).Order(StringComparer.Ordinal).ToArray();
string[] expectedNames = ["ObserveFourDirectionsAtBoundedShapes", "CandidateMatchesAllFrozenSmallOccupancyShapes", "CandidateRefusalsAndOwnershipMatchFrozenWitnesses", "CompiledFourPublicSignaturesAreExact", "ObserveFourDirectionsAtBoundedShapes", "ProductionMatchesAllFrozenSmallOccupancyShapes", "ProductionRefusalsAndOwnershipMatchFrozenWitnesses", "LiteralRectangularCsrAndCscWitnessesMatchIndependentDenseAndRetainedCoordinates", "EmptyAndLeadingTrailingSegmentsHaveFrozenOffsets", "SingletonAndMaximumSkinnyShapesHaveIndependentIndexFormula", "FiniteExtremeBitsAndNegativeSubnormalAreExact", "ExhaustiveSmallOccupanciesMatchIndependentOffsetsAndRetainedCoordinateOracle", "BothDirectionsHaveFrozenRefusalClassesForMalformedAndOverBudgetInputs", "OwnershipAndReplayWitnessesKeepReferenceAndRetainedCoordinatesSeparate", "TwoByTwoDenseAdditionMatchesIndependentHandOracle", "TwoByTwoDenseProductMatchesIndependentHandOracle", "MatrixVectorProductMatchesHandOracle", "VectorDotProductKeepsApproximatePrecisionExplicit", "AdditionRejectsIncompatibleShapesBeforeArithmetic", "MultiplicationRejectsIncompatibleInnerDimensions", "MatrixShapeBudgetIsCheckedBeforeMaterialization", "MultiplicationWorkBudgetIsIndependentOfCellQuota", "NonfiniteBinary64InputsAreRejected", "NonfiniteArithmeticDoesNotBecomeAValidResult", "SparseCoordinatesAreSortedAndConvertExplicitlyToDense", "SparseDuplicateAndZeroCoordinatesAreRefused", "ApproximateIrRoundTripPreservesValuesAndSignedZero", "ExactRationalIrIsNeverSilentlyConvertedToDouble", "ProviderArrayConversionsCopyRatherThanAlias", "MissingAndExtraMatrixEntriesAreRefused", "SparseEmptyMatrixHasOnlyZeroValues"];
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
var actualRows = output.Split('\n').Select(x => x.Trim()).Where(x => x.StartsWith("M18-SPARSE-", StringComparison.Ordinal)).ToArray();
Need(actualRows.Length == 164 && actualRows.SequenceEqual(expectedRows), "exact durable candidate and production rows");
Need(maxima.SequenceEqual(new[] {163928,65712,180336,82120}) && ceilings.SequenceEqual(new[] {164864,66568,181272,82976}), "allocation maxima");
var sourceValidation = report["validations"]!.AsArray().Single(x => (string?)x?["Id"] == "math-rs1067-source-continuity")!;
Need((int?)sourceValidation["ExitCode"] == 0 && ((string)sourceValidation["StandardOutput"]!).Contains("MATH-RS1065-SOURCE-CONTINUITY|historical=874|retainedExtensions=2|baseline=876|modified=1|added=1|current=877|otherDelta=0|PASS", StringComparison.Ordinal), "source continuity");
Console.WriteLine("MATH-RS1068-VERIFY-ACTIVATION|active=1|priorTests=31|observationRows=164|productionDirections=32|productionSamples=160|otherDelta=0|PASS");
Console.WriteLine("MATH-RS1068-PRODUCTION-MAX|csrImport=163928|csrExport=65712|cscImport=180336|cscExport=82120|BYTES");
