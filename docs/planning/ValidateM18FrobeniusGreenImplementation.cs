#:property PublishAot=false
using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;

const string baseline = "af7a0f1e2993d78d7cf6bf17addc697d677737f1";
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS1078: " + detail);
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
    const string fixture = "tests/projects/dw.tools.math.numerics.tests/M18FrobeniusNormGreenTests.cs";
    Need(current.Count == 880, "pinned source count");
    foreach (var item in after)
        Need(current.TryGetValue(item.Key, out var actual) && actual == (item.Key == production ? "cb9c1a6a2cb8ecabb18e885f67ce7f7d2daa2096" : item.Value), "historical source changed: " + item.Key);
    foreach (var (path, blob) in new[] {
        ("tests/projects/dw.tools.math.numerics.tests/M18SparseStorageRedTests.cs","71f4682e83b099b1ac37e21394803008d7b8700b"),
        ("tests/projects/dw.tools.math.numerics.tests/M18SparseStorageCandidateObservationTests.cs","710278b15b0613c19b9f8ccca4826eee3853d739"),
        ("tests/projects/dw.tools.math.numerics.tests/M18SparseStorageGreenTests.cs","d7198ed581f5c617e2e199e68cf9d122680b06df"),
        ("tests/projects/dw.tools.math.numerics.tests/M18SparseStorageVerifyTests.cs","89270cadf391995404399eaeafb9130caf634cc1"),
        ("tests/projects/dw.tools.math.numerics.tests/M18FrobeniusNormRedTests.cs","31e9308a0a059817207ea299dc361811d0aec0e9"),
        ("tests/projects/dw.tools.math.numerics.tests/M18FrobeniusNormCandidateObservationTests.cs","425e570fa13e0e40fa4fc4feb748031e322b9e3e") })
        Need(!after.ContainsKey(path) && current.TryGetValue(path, out var actual) && actual == blob, "retained fixture " + path);
    Need(!current.ContainsKey(fixture), "new fixture already in baseline");
    var tracked = Git(["diff","--name-status","--no-renames",currentPin,"--",..scopes]).Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r')).ToHashSet(StringComparer.Ordinal);
    var untracked = Git(["ls-files","--others","--exclude-standard","--",..scopes]).Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r')).ToHashSet(StringComparer.Ordinal);
    Need(tracked.Remove("M\t"+production), "production delta is missing");
    if (tracked.Remove("A\t"+fixture)) Need(untracked.Count == 0, "unexpected untracked source");
    else Need(untracked.Remove(fixture) && untracked.Count == 0, "missing or unexpected untracked source");
    Need(tracked.Count == 0, "unexpected tracked source delta");
    foreach (var path in new string[] { "src/projects/dw.tools.math.numerics/NumericalMatrices.cs", "tests/projects/dw.tools.math.numerics.tests/M18FrobeniusNormGreenTests.cs", "docs/planning/decisions/m18-frobenius-green-implementation-rs1078.md", "docs/planning/ValidateM18FrobeniusGreenImplementation.cs" })
        Need(File.ReadAllBytes(Path.Combine(".workflow","runs","RS1078","staged",path)).AsSpan().SequenceEqual(File.ReadAllBytes(path)), "staged mirror mismatch: "+path);
    string Normalize(string value) => value.Replace("\r\n", "\n", StringComparison.Ordinal);
    var original = Normalize(Git(["show", currentPin+":"+production]));
    var implemented = Normalize(File.ReadAllText(production));
    Need(implemented.Contains("    /// <summary>Approximate Frobenius norm; refuses a nonfinite final result.</summary>\n    public double FrobeniusNorm() => FrobeniusNormCore().Norm;\n\n    private (double Norm, int Scale, int Sum, int Ratios, int Sqrt, int Product, int Auxiliary) FrobeniusNormCore()\n    {\n        var values = _values.AsSpan();\n        var accumulator = new FrobeniusAccumulator64();\n        foreach (var value in values) accumulator.ObserveScale(value);\n        if (accumulator.HasPositiveScale)\n            foreach (var value in values) accumulator.Accumulate(value);\n        return accumulator.Finish();\n    }\n\n    public FiniteMatrix64 Add(FiniteMatrix64 other)", StringComparison.Ordinal), "missing exact insertion 1");
    implemented = implemented.Replace("    /// <summary>Approximate Frobenius norm; refuses a nonfinite final result.</summary>\n    public double FrobeniusNorm() => FrobeniusNormCore().Norm;\n\n    private (double Norm, int Scale, int Sum, int Ratios, int Sqrt, int Product, int Auxiliary) FrobeniusNormCore()\n    {\n        var values = _values.AsSpan();\n        var accumulator = new FrobeniusAccumulator64();\n        foreach (var value in values) accumulator.ObserveScale(value);\n        if (accumulator.HasPositiveScale)\n            foreach (var value in values) accumulator.Accumulate(value);\n        return accumulator.Finish();\n    }\n\n    public FiniteMatrix64 Add(FiniteMatrix64 other)", "    public FiniteMatrix64 Add(FiniteMatrix64 other)", StringComparison.Ordinal);
    Need(implemented.Contains("    /// <summary>Approximate Frobenius norm over stored nonzero entries; refuses a nonfinite final result.</summary>\n    public double FrobeniusNorm() => FrobeniusNormCore().Norm;\n\n    private (double Norm, int Scale, int Sum, int Ratios, int Sqrt, int Product, int Auxiliary) FrobeniusNormCore()\n    {\n        var entries = Entries.AsSpan();\n        var accumulator = new FrobeniusAccumulator64();\n        foreach (var entry in entries) accumulator.ObserveScale(entry.Value);\n        if (accumulator.HasPositiveScale)\n            foreach (var entry in entries) accumulator.Accumulate(entry.Value);\n        return accumulator.Finish();\n    }\n\n    public FiniteMatrix64 ToDense()", StringComparison.Ordinal), "missing exact insertion 2");
    implemented = implemented.Replace("    /// <summary>Approximate Frobenius norm over stored nonzero entries; refuses a nonfinite final result.</summary>\n    public double FrobeniusNorm() => FrobeniusNormCore().Norm;\n\n    private (double Norm, int Scale, int Sum, int Ratios, int Sqrt, int Product, int Auxiliary) FrobeniusNormCore()\n    {\n        var entries = Entries.AsSpan();\n        var accumulator = new FrobeniusAccumulator64();\n        foreach (var entry in entries) accumulator.ObserveScale(entry.Value);\n        if (accumulator.HasPositiveScale)\n            foreach (var entry in entries) accumulator.Accumulate(entry.Value);\n        return accumulator.Finish();\n    }\n\n    public FiniteMatrix64 ToDense()", "    public FiniteMatrix64 ToDense()", StringComparison.Ordinal);
    Need(implemented.Contains("// One scalar responsibility shared by both immutable representations. The\n// per-call value counters describe the actual phases, not estimated work.\ninternal struct FrobeniusAccumulator64\n{\n    private double _scale, _sum;\n    private int _scaleVisits, _sumVisits, _ratios, _sqrt, _product;\n    internal readonly bool HasPositiveScale => _scale > 0d;\n\n    internal void ObserveScale(double value)\n    {\n        var magnitude = global::System.Math.Abs(value);\n        _scaleVisits++;\n        if (magnitude > _scale) _scale = magnitude;\n    }\n\n    internal void Accumulate(double value)\n    {\n        var ratio = value / _scale;\n        _sumVisits++;\n        _sum += ratio * ratio;\n        _ratios++;\n    }\n\n    internal (double Norm, int Scale, int Sum, int Ratios, int Sqrt, int Product, int Auxiliary) Finish()\n    {\n        if (!HasPositiveScale) return (0d, _scaleVisits, 0, 0, 0, 0, 0);\n        var root = global::System.Math.Sqrt(_sum);\n        _sqrt++;\n        var result = _scale * root;\n        _product++;\n        return (FiniteMatrix64.RequireFinite(result), _scaleVisits, _sumVisits, _ratios, _sqrt, _product, 0);\n    }\n}\n\n/// <summary>Bounded immutable vector, separate from exact quantities and binary transport.</summary>", StringComparison.Ordinal), "missing exact insertion 3");
    implemented = implemented.Replace("// One scalar responsibility shared by both immutable representations. The\n// per-call value counters describe the actual phases, not estimated work.\ninternal struct FrobeniusAccumulator64\n{\n    private double _scale, _sum;\n    private int _scaleVisits, _sumVisits, _ratios, _sqrt, _product;\n    internal readonly bool HasPositiveScale => _scale > 0d;\n\n    internal void ObserveScale(double value)\n    {\n        var magnitude = global::System.Math.Abs(value);\n        _scaleVisits++;\n        if (magnitude > _scale) _scale = magnitude;\n    }\n\n    internal void Accumulate(double value)\n    {\n        var ratio = value / _scale;\n        _sumVisits++;\n        _sum += ratio * ratio;\n        _ratios++;\n    }\n\n    internal (double Norm, int Scale, int Sum, int Ratios, int Sqrt, int Product, int Auxiliary) Finish()\n    {\n        if (!HasPositiveScale) return (0d, _scaleVisits, 0, 0, 0, 0, 0);\n        var root = global::System.Math.Sqrt(_sum);\n        _sqrt++;\n        var result = _scale * root;\n        _product++;\n        return (FiniteMatrix64.RequireFinite(result), _scaleVisits, _sumVisits, _ratios, _sqrt, _product, 0);\n    }\n}\n\n/// <summary>Bounded immutable vector, separate from exact quantities and binary transport.</summary>", "/// <summary>Bounded immutable vector, separate from exact quantities and binary transport.</summary>", StringComparison.Ordinal);
    Need(implemented == original, "retained production code outside exact insertions changed");
    Console.WriteLine("MATH-RS1042-SOURCE-DELTA|before=430|after=874|added=444|modified=14|removed=0|PASS");
    Console.WriteLine("MATH-RS1078-SOURCE-CONTINUITY|historical=874|retainedExtensions=6|baseline=880|modified=1|added=1|current=881|otherDelta=0|PASS");
}

if (args is ["--verify-source"]) { VerifySourceDelta(baseline); return; }
Need(args is ["--check"], "expected --check");
const string backlogPath = "docs/planning/backlog.json";
const string planPath = ".aura/workflow/plan/project.json";
var expectedBacklog = Pinned(baseline, backlogPath);
var expectedPlan = Pinned(baseline, planPath);
var actualBacklog = JsonNode.Parse(File.ReadAllText(backlogPath))!.AsObject();
var actualPlan = JsonNode.Parse(File.ReadAllText(planPath))!.AsObject();
Need((string?)expectedBacklog["plan_version"] == "0.1.741", "baseline version");
var chunk = expectedBacklog["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03")!;
var task = chunk["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T2")!;
var green = task["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T2-G")!;
var phase = expectedPlan["milestones"]!.AsArray().Single(x => (string?)x?["id"] == "M18")!["workPackages"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01")!["phases"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03")!;
var nativeTask = phase["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T2")!;
var nativeGreen = nativeTask["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T2-G")!;
Need((string?)green["status"] == "ready" && (string?)nativeGreen["state"] == "ready", "baseline GREEN");
Need((string?)task["status"] == "in_progress" && (string?)nativeTask["state"] == "in-progress" &&
    (string?)task["subtasks"]!.AsArray()[0]!["status"] == "done" && (string?)nativeTask["subtasks"]!.AsArray()[0]!["state"] == "done", "RED and ancestors");
nativeGreen["state"] = "in-progress";
expectedBacklog["plan_version"] = "0.1.742";
chunk["readiness"] = "RS1078 activates only C03/T2/G and stages two bounded direct Frobenius norm methods and actual-call qualification. GREEN closure, VERIFY, the larger-shape obligation and all other HOLDs remain separate.";
chunk["refinement"] = "Preserve RS1056 prerequisites, explicit C02 integrated gate and all HOLDs. Retain the original C03 deliverables and acceptance unchanged. T1 is the only selected candidate; T2-T5 need separate named justified slices and retained M3 gates. No downstream demand, interval API, provider or wider capacity admission. RS1059 binds the exact future M18SparseStorageRedTests fixture, independent RS1058 witnesses and retained M3W01C02Tests command; no implementation or compiled new capability asserted. RS1060 stages independent literal, exhaustive, boundary, refusal and ownership RED witnesses and a compiled-signature absence observation; no implementation or GREEN admission. RS1061 closes RED on the observed 25/25 focused tests, including eight RED witnesses and four absent candidate signatures. Proposed bounded row/column traversal and the separate local measurement protocol are binding before GREEN readiness; no measured candidate costs or production implementation asserted. RS1062 and RS1063 establish and dispose candidate-only costs; RS1064 binds the exact four production methods, the parameterized X64 allocation ceilings, phase traversal, independent witnesses and retained M3 gate. Actual production measurement and qualification remain required; no implementation or API/Discovery admission by this readiness run. RS1065 stages only the four admitted production operations and a direct-call fixture with per-case allocation ceilings, measured phase visits, exact refusal and retained M3 checks; GREEN closure requires the durable result. No Discovery or provider admission. RS1066 binds all 164 candidate and production observation rows, 31 passing tests, 160 production-direction allocation samples and exact 877-file source continuity; all four actual directions meet the accepted per-case ceilings and exact traversal. VERIFY and API inventory/Discovery qualification require separate admission. RS1067 binds a separate independent VERIFY fixture, exact compiled metadata for the four methods including parameter and tuple names, Documented-only disposition, retained M3 and production measurements, and exact source continuity. No VERIFY execution or closure, new production behavior or Discovery admission by readiness. RS1068 stages the admitted independent fixture and four-member Documented-only disposition; actual local results and separate VERIFY closure remain required. RS1069 binds durable RS1068 36/36 tests, 8192 independent configurations, 58 refusals, four Documented-only CLR members and exact 878-file source continuity. VERIFY is complete; task closure and any subsequent task admission remain separate. RS1070 closes T1 on durable completed RED, GREEN and VERIFY leaves, the repeated 36-test qualification, four Documented-only members, bounded allocation/work and exact 878-file source continuity. The next task requires separate bounded frontier review and admission. RS1071 reviews retained dense/sparse and M3 factorization reuse; proposes a minimum scaled Frobenius norm slice with independent witnesses and separate work/allocation qualification. Larger shape capacity remains a separate HOLD until named demand and per-operation budgets are justified; no T2 readiness or source change. RS1072 binds two prospective FrobeniusNorm() signatures on retained dense/sparse matrices, exact independent RED witnesses and separate two-pass work/allocation protocol. Only T2 and RED become ready; the larger-shape obligation remains open and no production signature or fixture is asserted compiled. RS1073 stages the named test-only independent Frobenius references and compiled absence observation, with retained T1/M3 replay and exact 879-file source continuity. RED closure requires durable evidence; candidate measurement, GREEN and larger-shape admission remain separate. RS1074 closes RED on durable RS1073 59/59 passing tests, seven named Frobenius RED witnesses, two absent compiled signatures, 128 independent small configurations, exact retained T1/M3 evidence and 879-file source continuity. The candidate two-pass recipe and its separately measured work/allocation remain prerequisites of GREEN readiness; no production implementation, new Discovery or capacity widening. RS1075 stages a separate two-pass test-only candidate with one generic scalar loop and dense/sparse immutable adapters, 19 cases, 38 direction/work rows and 190 allocation samples planned, independent RED comparison, overflow and ownership replay; actual costs and GREEN readiness remain separate decisions. No production source, capacity or lifecycle change. RS1076 disposes exact candidate-only work and 190 zero-byte samples; RS1077 admits only T2 GREEN with one shared numerics scalar responsibility, two direct traversal methods and independently measured production qualification at the observed runtime. The scientific geometry private magnitude is not callable without crossing a distinct contract/dependency boundary; cross-owner extraction remains separate. No larger-capacity, VERIFY, provider, API or Discovery admission. RS1078 stages two direct methods in the existing immutable matrix owner, one shared scalar accumulator, actual phase counters and independent direct-call allocation, signature, reference, overflow and ownership witnesses. Only GREEN activation is authorized; actual qualification and closure require durable local evidence. No larger-capacity or API/Discovery admission.";
foreach (var item in new string[] { "tests/projects/dw.tools.math.numerics.tests/M18FrobeniusNormGreenTests.cs", "docs/planning/decisions/m18-frobenius-green-implementation-rs1078.md", "docs/planning/ValidateM18FrobeniusGreenImplementation.cs", ".aura/workflow/reports/RS1077/attempt-001.json", ".workflow/runs/RS1077/preparation-proof.json" }) chunk["files"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
foreach (var item in new string[] { "tests/projects/dw.tools.math.numerics.tests/M18FrobeniusNormGreenTests.cs", "docs/planning/decisions/m18-frobenius-green-implementation-rs1078.md", "docs/planning/ValidateM18FrobeniusGreenImplementation.cs", ".aura/workflow/reports/RS1077/attempt-001.json", ".workflow/runs/RS1077/preparation-proof.json" }) chunk["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
foreach (var item in new string[] { "dotnet test tests/projects/dw.tools.math.numerics.tests/dw.tools.math.numerics.tests.csproj --configuration Release --filter \"(FullyQualifiedName~M18SparseStorageRedTests&FullyQualifiedName!~CompiledSparseMatrixLacksAllFourCandidateOperations)|FullyQualifiedName~M18SparseStorageGreenTests|FullyQualifiedName~M18SparseStorageCandidateObservationTests|FullyQualifiedName~M18SparseStorageVerifyTests|FullyQualifiedName~M3W01C02Tests|FullyQualifiedName~M3W01C03T2Tests|(FullyQualifiedName~M18FrobeniusNormRedTests&FullyQualifiedName!~CompiledMatricesLackBothCandidateNormOperations)|FullyQualifiedName~M18FrobeniusNormCandidateObservationTests|FullyQualifiedName~M18FrobeniusNormGreenTests\" --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror" }) chunk["commands"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
foreach (var item in new string[] { "tests/projects/dw.tools.math.numerics.tests/M18FrobeniusNormGreenTests.cs", "docs/planning/decisions/m18-frobenius-green-implementation-rs1078.md", "docs/planning/ValidateM18FrobeniusGreenImplementation.cs", ".aura/workflow/reports/RS1077/attempt-001.json", ".workflow/runs/RS1077/preparation-proof.json" }) task["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
green["status"] = "in_progress";
foreach (var item in new string[] { "tests/projects/dw.tools.math.numerics.tests/M18FrobeniusNormGreenTests.cs", "docs/planning/decisions/m18-frobenius-green-implementation-rs1078.md", "docs/planning/ValidateM18FrobeniusGreenImplementation.cs", ".aura/workflow/reports/RS1077/attempt-001.json", ".workflow/runs/RS1077/preparation-proof.json" }) green["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
Need(JsonNode.DeepEquals(expectedBacklog, actualBacklog), "unexpected product delta or lost requirement");
Need(JsonNode.DeepEquals(expectedPlan, actualPlan), "unexpected native delta or changed HOLD");
VerifySourceDelta(baseline);
var report = JsonNode.Parse(File.ReadAllText(".aura/workflow/reports/RS1077/attempt-001.json"))!;
Need((string?)report["outcome"] == "succeeded" && (int?)report["attempt"] == 1 &&
    (bool?)report["priorInvocationFailures"]!["firstPassSucceeded"] == true &&
    report["boundaryViolations"]!.AsArray().Count == 0, "durable GREEN readiness");
var transitions = report["progress"]!["transitions"]!.AsArray();
Need(transitions.Count == 1 && (string?)transitions[0]!["id"] == "M18-W01-C03-T2-G" &&
    (string?)transitions[0]!["beforeState"] == "not-ready" && (string?)transitions[0]!["afterState"] == "ready", "exact prior readiness transition");
var evidence = report["validations"]!.AsArray().Single(x => (string?)x?["Id"] == "math-rs1077-independent-production-and-retained-m3")!;
Need((int?)evidence["ExitCode"] == 0 && ((string)evidence["StandardOutput"]!).Contains("Total tests: 62", StringComparison.Ordinal), "prior focused tests");
Console.WriteLine("MATH-RS1078-GREEN-ACTIVATION|active=1|priorTests=62|otherDelta=0|PASS");
