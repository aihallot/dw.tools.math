#:property PublishAot=false
using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;

const string baseline = "211588a15cab10361231bc140eda06bfefcc96b6";
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS1077: " + detail);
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
Need((string?)expectedBacklog["plan_version"] == "0.1.740", "baseline version");
var chunk = expectedBacklog["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03")!;
var task = chunk["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T2")!;
var green = task["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T2-G")!;
var phase = expectedPlan["milestones"]!.AsArray().Single(x => (string?)x?["id"] == "M18")!["workPackages"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01")!["phases"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03")!;
var nativeTask = phase["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T2")!;
var nativeGreen = nativeTask["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T2-G")!;
Need((string?)green["status"] == "planned" && (string?)nativeGreen["state"] == "not-ready", "baseline GREEN");
Need((string?)task["status"] == "in_progress" && (string?)nativeTask["state"] == "in-progress" &&
    (string?)task["subtasks"]!.AsArray()[0]!["status"] == "done" && (string?)nativeTask["subtasks"]!.AsArray()[0]!["state"] == "done", "RED and ancestors");
nativeGreen["state"] = "ready";
expectedBacklog["plan_version"] = "0.1.741";
chunk["readiness"] = "RS1077 admits only C03/T2/G for the bounded dense/sparse Frobenius norm slice after durable RED and cost disposition. T2 remains in progress; VERIFY, larger-shape obligation and all other HOLDs remain not-ready.";
chunk["refinement"] = "Preserve RS1056 prerequisites, explicit C02 integrated gate and all HOLDs. Retain the original C03 deliverables and acceptance unchanged. T1 is the only selected candidate; T2-T5 need separate named justified slices and retained M3 gates. No downstream demand, interval API, provider or wider capacity admission. RS1059 binds the exact future M18SparseStorageRedTests fixture, independent RS1058 witnesses and retained M3W01C02Tests command; no implementation or compiled new capability asserted. RS1060 stages independent literal, exhaustive, boundary, refusal and ownership RED witnesses and a compiled-signature absence observation; no implementation or GREEN admission. RS1061 closes RED on the observed 25/25 focused tests, including eight RED witnesses and four absent candidate signatures. Proposed bounded row/column traversal and the separate local measurement protocol are binding before GREEN readiness; no measured candidate costs or production implementation asserted. RS1062 and RS1063 establish and dispose candidate-only costs; RS1064 binds the exact four production methods, the parameterized X64 allocation ceilings, phase traversal, independent witnesses and retained M3 gate. Actual production measurement and qualification remain required; no implementation or API/Discovery admission by this readiness run. RS1065 stages only the four admitted production operations and a direct-call fixture with per-case allocation ceilings, measured phase visits, exact refusal and retained M3 checks; GREEN closure requires the durable result. No Discovery or provider admission. RS1066 binds all 164 candidate and production observation rows, 31 passing tests, 160 production-direction allocation samples and exact 877-file source continuity; all four actual directions meet the accepted per-case ceilings and exact traversal. VERIFY and API inventory/Discovery qualification require separate admission. RS1067 binds a separate independent VERIFY fixture, exact compiled metadata for the four methods including parameter and tuple names, Documented-only disposition, retained M3 and production measurements, and exact source continuity. No VERIFY execution or closure, new production behavior or Discovery admission by readiness. RS1068 stages the admitted independent fixture and four-member Documented-only disposition; actual local results and separate VERIFY closure remain required. RS1069 binds durable RS1068 36/36 tests, 8192 independent configurations, 58 refusals, four Documented-only CLR members and exact 878-file source continuity. VERIFY is complete; task closure and any subsequent task admission remain separate. RS1070 closes T1 on durable completed RED, GREEN and VERIFY leaves, the repeated 36-test qualification, four Documented-only members, bounded allocation/work and exact 878-file source continuity. The next task requires separate bounded frontier review and admission. RS1071 reviews retained dense/sparse and M3 factorization reuse; proposes a minimum scaled Frobenius norm slice with independent witnesses and separate work/allocation qualification. Larger shape capacity remains a separate HOLD until named demand and per-operation budgets are justified; no T2 readiness or source change. RS1072 binds two prospective FrobeniusNorm() signatures on retained dense/sparse matrices, exact independent RED witnesses and separate two-pass work/allocation protocol. Only T2 and RED become ready; the larger-shape obligation remains open and no production signature or fixture is asserted compiled. RS1073 stages the named test-only independent Frobenius references and compiled absence observation, with retained T1/M3 replay and exact 879-file source continuity. RED closure requires durable evidence; candidate measurement, GREEN and larger-shape admission remain separate. RS1074 closes RED on durable RS1073 59/59 passing tests, seven named Frobenius RED witnesses, two absent compiled signatures, 128 independent small configurations, exact retained T1/M3 evidence and 879-file source continuity. The candidate two-pass recipe and its separately measured work/allocation remain prerequisites of GREEN readiness; no production implementation, new Discovery or capacity widening. RS1075 stages a separate two-pass test-only candidate with one generic scalar loop and dense/sparse immutable adapters, 19 cases, 38 direction/work rows and 190 allocation samples planned, independent RED comparison, overflow and ownership replay; actual costs and GREEN readiness remain separate decisions. No production source, capacity or lifecycle change. RS1076 disposes exact candidate-only work and 190 zero-byte samples; RS1077 admits only T2 GREEN with one shared numerics scalar responsibility, two direct traversal methods and independently measured production qualification at the observed runtime. The scientific geometry private magnitude is not callable without crossing a distinct contract/dependency boundary; cross-owner extraction remains separate. No larger-capacity, VERIFY, provider, API or Discovery admission.";
foreach (var item in new string[] { ".aura/workflow/reports/RS1075/attempt-001.json", ".workflow/runs/RS1075/preparation-proof.json", "docs/planning/decisions/m18-frobenius-cost-disposition-rs1076.md", "docs/planning/ValidateM18FrobeniusCostDisposition.cs", ".aura/workflow/reports/RS1076/attempt-001.json", ".workflow/runs/RS1076/preparation-proof.json", "docs/planning/decisions/m18-frobenius-green-readiness-rs1077.md", "docs/planning/ValidateM18FrobeniusGreenReadiness.cs" }) chunk["files"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
foreach (var item in new string[] { ".aura/workflow/reports/RS1075/attempt-001.json", ".workflow/runs/RS1075/preparation-proof.json", "docs/planning/decisions/m18-frobenius-cost-disposition-rs1076.md", "docs/planning/ValidateM18FrobeniusCostDisposition.cs", ".aura/workflow/reports/RS1076/attempt-001.json", ".workflow/runs/RS1076/preparation-proof.json", "docs/planning/decisions/m18-frobenius-green-readiness-rs1077.md", "docs/planning/ValidateM18FrobeniusGreenReadiness.cs" }) chunk["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
foreach (var item in new string[] { ".aura/workflow/reports/RS1075/attempt-001.json", ".workflow/runs/RS1075/preparation-proof.json", "docs/planning/decisions/m18-frobenius-cost-disposition-rs1076.md", "docs/planning/ValidateM18FrobeniusCostDisposition.cs", ".aura/workflow/reports/RS1076/attempt-001.json", ".workflow/runs/RS1076/preparation-proof.json", "docs/planning/decisions/m18-frobenius-green-readiness-rs1077.md", "docs/planning/ValidateM18FrobeniusGreenReadiness.cs" }) task["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
green["status"] = "ready";
foreach (var item in new string[] { "docs/planning/decisions/m18-frobenius-candidate-observation-rs1075.md", "docs/planning/ValidateM18FrobeniusCandidateObservation.cs", "tests/projects/dw.tools.math.numerics.tests/M18FrobeniusNormCandidateObservationTests.cs", ".aura/workflow/reports/RS1074/attempt-001.json", ".workflow/runs/RS1074/preparation-proof.json", ".aura/workflow/reports/RS1075/attempt-001.json", ".workflow/runs/RS1075/preparation-proof.json", "docs/planning/decisions/m18-frobenius-cost-disposition-rs1076.md", "docs/planning/ValidateM18FrobeniusCostDisposition.cs", ".aura/workflow/reports/RS1076/attempt-001.json", ".workflow/runs/RS1076/preparation-proof.json", "docs/planning/decisions/m18-frobenius-green-readiness-rs1077.md", "docs/planning/ValidateM18FrobeniusGreenReadiness.cs" }) green["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
Need(JsonNode.DeepEquals(expectedBacklog, actualBacklog), "unexpected product delta or lost requirement");
Need(JsonNode.DeepEquals(expectedPlan, actualPlan), "unexpected native delta or changed HOLD");
foreach (var path in new string[] { "docs/planning/decisions/m18-frobenius-green-readiness-rs1077.md", "docs/planning/ValidateM18FrobeniusGreenReadiness.cs" })
    Need(File.ReadAllBytes(Path.Combine(".workflow", "runs", "RS1077", "staged", path)).AsSpan().SequenceEqual(File.ReadAllBytes(path)), "staged mirror mismatch: " + path);
static JsonObject Report(string id) => JsonNode.Parse(File.ReadAllText($".aura/workflow/reports/{id}/attempt-001.json"))!.AsObject();
static string Output(JsonObject report, string id)
{
    var v = report["validations"]!.AsArray().Single(x => (string?)x?["Id"] == id)!;
    Need((int?)v["ExitCode"] == 0, "validation exit " + id);
    return (string)v["StandardOutput"]!;
}
static string[] Rows(string output, string prefix) => output.Split('\n').Select(x => x.Trim()).Where(x => x.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
static string[] Names(string output) => Rows(output, "Passed ").Where(x => x.Contains(" [", StringComparison.Ordinal)).Select(x => x[7..x.IndexOf(" [", StringComparison.Ordinal)]).Order(StringComparer.Ordinal).ToArray();
var report = Report("RS1076");
Need((string?)report["runId"] == "RS1076" && (int?)report["attempt"] == 1 && (string?)report["outcome"] == "succeeded" &&
    (string?)report["executor"]!["toolVersion"] == "0.1.85" && (bool?)report["correctionMode"] == false &&
    (bool?)report["priorInvocationFailures"]!["firstPassSucceeded"] == true &&
    (int?)report["priorInvocationFailures"]!["count"] == 0 &&
    report["boundaryViolations"]!.AsArray().Count == 0 && report["progress"]!["transitions"]!.AsArray().Count == 0, "durable cost disposition");
var output = Output(report, "math-rs1076-independent-production-and-retained-m3");
var prior = Output(Report("RS1075"), "math-rs1075-independent-production-and-retained-m3");
Need(output.Contains("Total tests: 62", StringComparison.Ordinal) && output.Contains("Passed: 62", StringComparison.Ordinal) &&
    Names(output).Length == 62 && Names(output).SequenceEqual(Names(prior)), "exact test identities");
foreach (var (prefix, count) in new[] { ("M18-FROBENIUS-CANDIDATE-", 80), ("M18-FROBENIUS-RED-", 2), ("M18-SPARSE-", 166) })
    Need(Rows(output, prefix).Length == count && Rows(output, prefix).SequenceEqual(Rows(prior, prefix)), "exact retained rows " + prefix);
Need(Output(report, "math-rs1076-source-continuity").Contains("MATH-RS1075-SOURCE-CONTINUITY|historical=874|retainedExtensions=5|baseline=879|added=1|current=880|otherDelta=0|PASS", StringComparison.Ordinal), "source continuity");
Console.WriteLine("MATH-RS1077-GREEN-READINESS|ready=1|tests=62|candidateRows=80|retainedRows=166|source=880|otherDelta=0|PASS");
