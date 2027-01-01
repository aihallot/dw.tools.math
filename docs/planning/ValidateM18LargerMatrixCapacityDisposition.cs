#:property PublishAot=false
using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;

const string baseline = "e76938c4121341af1089aad97e0f8b19d5155fa2";
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS1083: " + detail);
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
Need((string?)expectedBacklog["plan_version"] == "0.1.747", "baseline version");
var chunk = expectedBacklog["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03")!;
var task = chunk["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T2")!;
var verify = task["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T2-V")!;
var phase = expectedPlan["milestones"]!.AsArray().Single(x => (string?)x?["id"] == "M18")!["workPackages"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01")!["phases"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03")!;
var nativeTask = phase["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T2")!;
var nativeVerify = nativeTask["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T2-V")!;
Need((string?)verify["status"] == "done" && (string?)nativeVerify["state"] == "done", "baseline VERIFY");
Need((string?)task["status"] == "in_progress" && (string?)nativeTask["state"] == "in-progress" &&
    (string?)task["subtasks"]!.AsArray()[0]!["status"] == "done" && (string?)nativeTask["subtasks"]!.AsArray()[0]!["state"] == "done" && (string?)task["subtasks"]!.AsArray()[1]!["status"] == "done" && (string?)nativeTask["subtasks"]!.AsArray()[1]!["state"] == "done", "RED, GREEN and ancestors");
task["evidence"] = new JsonArray(JsonValue.Create("docs/planning/decisions/m18-larger-matrix-norm-frontier-rs1071.md"), JsonValue.Create("docs/planning/ValidateM18LargerMatrixNormFrontier.cs"), JsonValue.Create(".aura/workflow/reports/RS1070/attempt-001.json"), JsonValue.Create(".workflow/runs/RS1070/preparation-proof.json"), JsonValue.Create("docs/planning/decisions/m18-frobenius-red-readiness-rs1072.md"), JsonValue.Create("docs/planning/ValidateM18FrobeniusRedReadiness.cs"), JsonValue.Create(".aura/workflow/reports/RS1071/attempt-001.json"), JsonValue.Create(".workflow/runs/RS1071/preparation-proof.json"), JsonValue.Create("docs/planning/decisions/m18-frobenius-red-references-rs1073.md"), JsonValue.Create("docs/planning/ValidateM18FrobeniusRedActivation.cs"), JsonValue.Create("tests/projects/dw.tools.math.numerics.tests/M18FrobeniusNormRedTests.cs"), JsonValue.Create(".aura/workflow/reports/RS1072/attempt-001.json"), JsonValue.Create(".workflow/runs/RS1072/preparation-proof.json"), JsonValue.Create("docs/planning/decisions/m18-frobenius-red-closure-rs1074.md"), JsonValue.Create("docs/planning/ValidateM18FrobeniusRedClosure.cs"), JsonValue.Create(".aura/workflow/reports/RS1073/attempt-001.json"), JsonValue.Create(".workflow/runs/RS1073/preparation-proof.json"), JsonValue.Create("docs/planning/decisions/m18-frobenius-candidate-observation-rs1075.md"), JsonValue.Create("docs/planning/ValidateM18FrobeniusCandidateObservation.cs"), JsonValue.Create("tests/projects/dw.tools.math.numerics.tests/M18FrobeniusNormCandidateObservationTests.cs"), JsonValue.Create(".aura/workflow/reports/RS1074/attempt-001.json"), JsonValue.Create(".workflow/runs/RS1074/preparation-proof.json"), JsonValue.Create(".aura/workflow/reports/RS1075/attempt-001.json"), JsonValue.Create(".workflow/runs/RS1075/preparation-proof.json"), JsonValue.Create("docs/planning/decisions/m18-frobenius-cost-disposition-rs1076.md"), JsonValue.Create("docs/planning/ValidateM18FrobeniusCostDisposition.cs"), JsonValue.Create(".aura/workflow/reports/RS1076/attempt-001.json"), JsonValue.Create(".workflow/runs/RS1076/preparation-proof.json"), JsonValue.Create("docs/planning/decisions/m18-frobenius-green-readiness-rs1077.md"), JsonValue.Create("docs/planning/ValidateM18FrobeniusGreenReadiness.cs"), JsonValue.Create("tests/projects/dw.tools.math.numerics.tests/M18FrobeniusNormGreenTests.cs"), JsonValue.Create("docs/planning/decisions/m18-frobenius-green-implementation-rs1078.md"), JsonValue.Create("docs/planning/ValidateM18FrobeniusGreenImplementation.cs"), JsonValue.Create(".aura/workflow/reports/RS1077/attempt-001.json"), JsonValue.Create(".workflow/runs/RS1077/preparation-proof.json"), JsonValue.Create("docs/planning/decisions/m18-frobenius-green-closure-rs1079.md"), JsonValue.Create("docs/planning/ValidateM18FrobeniusGreenClosure.cs"), JsonValue.Create(".aura/workflow/reports/RS1078/attempt-001.json"), JsonValue.Create(".workflow/runs/RS1078/preparation-proof.json"), JsonValue.Create("docs/planning/decisions/m18-frobenius-verify-readiness-rs1080.md"), JsonValue.Create("docs/planning/ValidateM18FrobeniusVerifyReadiness.cs"), JsonValue.Create(".aura/workflow/reports/RS1079/attempt-001.json"), JsonValue.Create(".workflow/runs/RS1079/preparation-proof.json"), JsonValue.Create("docs/planning/decisions/m18-frobenius-verify-activation-rs1081.md"), JsonValue.Create("docs/planning/ValidateM18FrobeniusVerifyActivation.cs"), JsonValue.Create("tests/projects/dw.tools.math.numerics.tests/M18FrobeniusNormVerifyTests.cs"), JsonValue.Create("docs/discovery/qualification/m18-frobenius-dense-api-disposition.json"), JsonValue.Create("docs/discovery/qualification/m18-frobenius-sparse-api-disposition.json"), JsonValue.Create(".aura/workflow/reports/RS1080/attempt-001.json"), JsonValue.Create(".workflow/runs/RS1080/preparation-proof.json"), JsonValue.Create("docs/planning/decisions/m18-frobenius-verify-closure-rs1082.md"), JsonValue.Create("docs/planning/ValidateM18FrobeniusVerifyClosure.cs"), JsonValue.Create(".aura/workflow/reports/RS1081/attempt-001.json"), JsonValue.Create(".workflow/runs/RS1081/preparation-proof.json"), JsonValue.Create("docs/planning/decisions/m18-larger-matrix-capacity-disposition-rs1083.md"), JsonValue.Create("docs/planning/ValidateM18LargerMatrixCapacityDisposition.cs"), JsonValue.Create(".aura/workflow/reports/RS1082/attempt-001.json"), JsonValue.Create(".workflow/runs/RS1082/preparation-proof.json"));
task["evidence"]!.AsArray().Add(JsonValue.Create(".workflow/runs/RS1082/preparation-proof.json"));
task["evidence"]!.AsArray().Add(JsonValue.Create(".aura/workflow/reports/RS1083/attempt-001.json"));
task["evidence"]!.AsArray().Add(JsonValue.Create(".workflow/runs/RS1083/preparation-proof.json"));
task["evidence"]!.AsArray().Add(JsonValue.Create("docs/planning/decisions/m18-bounded-linear-algebra-task-closure-rs1084.md"));
expectedBacklog["plan_version"] = "0.1.748";
task["status"] = "done";
nativeTask["state"] = "done";
Need(JsonNode.DeepEquals(expectedBacklog, actualBacklog), "unexpected product delta or lost requirement");
Need(JsonNode.DeepEquals(expectedPlan, actualPlan), "unexpected native delta or changed HOLD");
foreach (var path in new string[] { "docs/planning/decisions/m18-larger-matrix-capacity-disposition-rs1083.md", "docs/planning/ValidateM18LargerMatrixCapacityDisposition.cs" })
    Need(File.ReadAllBytes(Path.Combine(".workflow","runs","RS1083","staged",path)).AsSpan().SequenceEqual(File.ReadAllBytes(path)), "staged mirror mismatch: "+path);
static JsonObject Report(string id) => JsonNode.Parse(File.ReadAllText($".aura/workflow/reports/{id}/attempt-001.json"))!.AsObject();
static string Output(JsonObject report, string id)
{
    var v = report["validations"]!.AsArray().Single(x => (string?)x?["Id"] == id)!;
    Need((int?)v["ExitCode"] == 0, "validation exit " + id);
    return (string)v["StandardOutput"]!;
}
static string[] Rows(string output, string prefix) => output.Split('\n').Select(x => x.Trim()).Where(x => x.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
static string[] Names(string output) => Rows(output, "Passed ").Where(x => x.Contains(" [", StringComparison.Ordinal)).Select(x => x[7..x.IndexOf(" [", StringComparison.Ordinal)]).Order(StringComparer.Ordinal).ToArray();
var report = Report("RS1082");
Need((string?)report["runId"] == "RS1082" && (int?)report["attempt"] == 1 && (string?)report["outcome"] == "succeeded" &&
    (string?)report["executor"]!["toolVersion"] == "0.1.85" && (bool?)report["correctionMode"] == false &&
    (bool?)report["priorInvocationFailures"]!["firstPassSucceeded"] == true &&
    (int?)report["priorInvocationFailures"]!["count"] == 0 &&
    report["boundaryViolations"]!.AsArray().Count == 0, "durable VERIFY closure");
var transitions = report["progress"]!["transitions"]!.AsArray();
Need(transitions.Count == 1 && (string?)transitions[0]!["id"] == "M18-W01-C03-T2-V" &&
    (string?)transitions[0]!["beforeState"] == "in-progress" && (string?)transitions[0]!["afterState"] == "done" &&
    (bool?)transitions[0]!["completed"] == true, "exact prior VERIFY closure");
var output = Output(report, "math-rs1082-independent-production-and-retained-m3");
var prior = Output(Report("RS1081"), "math-rs1081-independent-production-and-retained-m3");
Need(output.Contains("Total tests: 70", StringComparison.Ordinal) && output.Contains("Passed: 70", StringComparison.Ordinal), "prior test total");
Need(Names(prior).Length == 70 && Names(output).Length == 70 && Names(output).SequenceEqual(Names(prior)), "exact 70 retained test identities");
Need(Rows(output,"M18-FROBENIUS-VERIFY").SequenceEqual(new string[] { "M18-FROBENIUS-VERIFY|masks=4096|shapes=8192|calls=16384|PASS", "M18-FROBENIUS-VERIFY-REFUSAL|refusals=25|ownership=2|PASS", "M18-FROBENIUS-VERIFY-METADATA|members=2|documented=2|agentCallable=0|brokerReady=0|PASS" }), "exact independent verification witnesses");
foreach (var (prefix,count) in new[] { ("M18-FROBENIUS-PRODUCTION-",81), ("M18-FROBENIUS-CANDIDATE-",80), ("M18-FROBENIUS-RED-",1), ("M18-SPARSE-",166), ("M18-FROBENIUS-VERIFY",3) })
    Need(Rows(output,prefix).Length == count && Rows(output,prefix).SequenceEqual(Rows(prior,prefix)), "retained records "+prefix);
var alloc = Rows(output, "M18-FROBENIUS-PRODUCTION-ALLOC|");
Need(alloc.Length == 38 && alloc.All(x=>x.EndsWith("|samples=0,0,0,0,0|min=0|max=0",StringComparison.Ordinal)), "retained allocation");
Need(Output(report, "math-rs1082-source-continuity").Contains("MATH-RS1081-SOURCE-CONTINUITY|historical=874|retainedExtensions=7|baseline=881|added=1|current=882|otherDelta=0|PASS", StringComparison.Ordinal), "durable source continuity");
Console.WriteLine("MATH-RS1083-LARGER-CAPACITY-DISPOSITION|tests=70|cells=4096|entries=4096|offsets=4097|scalarProducts=65536|factorDimension=16|source=882|DEFER|PASS");
