#:property PublishAot=false
#:property NuGetAudit=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json.Nodes;

const string Baseline = "a9547114a0ff0fc6ef6d0667bcc19f4079188ed8";
const string Audit = "docs/planning/math-2.0/audit-original.fr.md";
const string Proposal = "docs/planning/math-2.0/roadmap-admission.json";
static void Need(bool condition, string message)
{
    if (!condition) throw new InvalidDataException("MATH-2.0-ADMISSION: " + message);
}
static JsonObject Read(string path) => JsonNode.Parse(File.ReadAllText(path))!.AsObject();
static JsonObject AtBaseline(string commit, string path) => JsonNode.Parse(AtBaselineText(commit,path))!.AsObject();
static string AtBaselineText(string commit, string path)
{
    using var process = new Process { StartInfo = new ProcessStartInfo
    {
        FileName = "git", UseShellExecute = false, RedirectStandardOutput = true,
        RedirectStandardError = true, StandardOutputEncoding = System.Text.Encoding.UTF8,
        WorkingDirectory = Directory.GetCurrentDirectory()
    }};
    process.StartInfo.ArgumentList.Add("show");
    process.StartInfo.ArgumentList.Add(commit + ":" + path);
    Need(process.Start(), "Could not read pinned historical Git object.");
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    if (!process.WaitForExit(30000)) { process.Kill(entireProcessTree: true); throw new TimeoutException("Historical Git object read timed out."); }
    Need(process.ExitCode == 0, "Historical Git object unavailable: " + stderr.GetAwaiter().GetResult());
    return stdout.GetAwaiter().GetResult();
}
static string S(JsonNode node, string key) => (string?)node[key] ?? throw new InvalidDataException("Missing " + key);
static IEnumerable<JsonNode> Objects(JsonNode node, string key) => node[key]!.AsArray().Select(x => x!);
static void Exact(JsonNode? a, JsonNode? b, string message) => Need(JsonNode.DeepEquals(a,b),message);
static void CheckAppend(JsonArray original, JsonArray addition, JsonArray actual, string label)
{
    Need(actual.Count == original.Count + addition.Count, "Count " + label);
    for (int i=0;i<original.Count;i++) Exact(original[i],actual[i],"Historical drift "+label+"/"+i);
    for (int i=0;i<addition.Count;i++) Exact(addition[i],actual[original.Count+i],"Admission drift "+label+"/"+i);
}
static IEnumerable<JsonNode> Canonical(JsonNode b)
{
    foreach(var key in new[]{"releases","work_packages","chunks"})
        foreach(var x in Objects(b,key)) yield return x;
    foreach(var c in Objects(b,"chunks"))
        foreach(var t in Objects(c,"tasks"))
        {
            yield return t;
            foreach(var s in Objects(t,"subtasks")) yield return s;
        }
}
static IEnumerable<JsonNode> Walk(JsonNode n)
{
    yield return n;
    foreach(var key in new[]{"workPackages","phases","tasks","subtasks"})
        if(n[key] is JsonArray children)
            foreach(var x in children)
                foreach(var d in Walk(x!)) yield return d;
}





if (args is ["--m13-semantic-registry-verify-activation"])
{
    const string pin618="90ff0ee618969955651163c63621b3a5394aba97";

    var additions618=new[]{".aura/workflow/reports/RS617/attempt-001.json","docs/discovery/qualification/VerifyM13CurrentSemanticRegistry.cs","docs/planning/decisions/m13-semantic-registry-verify-activation-rs618.md"};
    var commands618=new[]{"dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-semantic-registry-verify-activation","dotnet run --file docs/discovery/qualification/VerifyM13CurrentSemanticRegistry.cs -- --verify"};
    const string readiness618="RED and bounded GREEN done; VERIFY in progress. RS618 reconciles the delivered RS617 transitions and targets independent current implementation, binary boundary, frozen historical authority and fixture-output verification. Common-attribute extraction and broader selection remain explicitly outside the qualified slice; final C03 disposition is pending.";
    const string refinement618="Preserve the accepted C03 deliverable and acceptance. RS614–RS616 qualify the bounded non-packable Math tool and consumer: 31 core controls including physical link refusal, all 18 original legacy and nine additional independent RED cases, four historical-only identities, seven nonselected and three pending rows, 20 retained source assertions (14 known, four not applicable, two unresolved), seven parameter observations, one distinct Encode node/root drift, two optional parameters and ten additional provenance negatives. The latest three focused validations succeeded with unchanged original expectations and deterministic ordering. The bounded implementation consumes independently supplied exact declaration evidence, explicitly selected historical descriptors and source-backed facts; it is not an attribute scanner, an exhaustive normalized registry of all public Math methods, a shared protocol replacement or a new scientific truth/permission authority. Do not equate complete synthetic internal descriptors with admitted capabilities. Common-attribute integration and additional capability declarations remain deferred pending qualified shared contracts and explicit selection, not silently claimed as delivered. VERIFY must independently recheck the actual tool and consumer, exact retained receipt lineage, source and binary/project identity boundaries, immutable historical Discovery contract, all original positive/negative controls and provenance/non-escalation. Preserve every C02 unsupported witness, four historical-only IDs, zero BrokerReady, no production dependency, new public API, typed DTO/schema, runtime binding, arbitrary invocation, package publication or sibling mutation. C04 owns independent typed schema/binding. Any unsupported acceptance item must be explicitly classified before C03 closure. RS618 verifies the exact current tool and consumer source roster, unchanged production/test-project source and configuration since RS609, immutable RS617 closure and RS616 actual focused outputs. Independently rebuild the non-packable tool and consumer twice locally, inspect only the resulting tool assembly's public-type boundary and declared dependency references using BCL metadata primitives (no general inventory parser or provider execution), execute the three existing suites directly from the fresh consumer outputs, and compare complete case marker sequences with the pinned RS616 evidence. No new registry implementation, attributes, semantic admission, generated schema or runtime binding. VERIFY must explicitly classify the remaining common-attribute integration and broader coverage gap before C03 completion; do not silently lower the accepted deliverable.";
    const string receipt618=".aura/workflow/reports/RS617/attempt-001.json";

    var report618=Read(receipt618);
    Exact(AtBaseline(pin618,receipt618),report618,"Immutable RS617 closure.");
    Need(S(report618,"runId")=="RS617"&&S(report618,"outcome")=="succeeded"&&(int?)report618["attempt"]==1&&
        S(report618["executor"]!,"toolVersion")=="0.1.82"&&(int?)report618["priorInvocationFailures"]!["count"]==0&&
        (bool?)report618["priorInvocationFailures"]!["firstPassSucceeded"]==true&&Objects(report618,"boundaryViolations").Count()==0,"Exact GREEN closure.");
    var moves618=Objects(report618["progress"]!,"transitions").ToArray();
    Need(moves618.Length==2&&moves618.Count(x=>S(x,"id")=="M13-W01-C03-T1-G"&&S(x,"beforeState")=="in-progress"&&S(x,"afterState")=="done"&&(bool?)x["completed"]==true)==1&&
        moves618.Count(x=>S(x,"id")=="M13-W01-C03-T1-V"&&S(x,"beforeState")=="not-ready"&&S(x,"afterState")=="ready"&&(bool?)x["completed"]==false)==1,"Delivered GREEN closure and VERIFY readiness.");
    var request618=AtBaseline(pin618,".workflow/runs/RS617/preparation-request.json");
    var declared618=Objects(request618,"validations").Select(x=>new JsonObject{["id"]=x["id"]!.DeepClone(),["classification"]=x["classification"]!.DeepClone(),["packs"]=x["packs"]!.DeepClone()}).ToArray();
    var rehearsed618=Objects(report618["preparationValidationEvidence"]!,"validations").ToArray();
    var observed618=Objects(report618["contribution"]!["observed"]!,"validations").ToArray();
    var proof618=Read(".workflow/runs/RS617/preparation-proof.json");
    Exact(AtBaseline(pin618,".workflow/runs/RS617/preparation-proof.json"),proof618,"Immutable GREEN proof.");
    Need(declared618.Length==12&&declared618.All(x=>S(x,"classification")=="structural")&&
        rehearsed618.Length==12&&observed618.Length==12&&rehearsed618.Zip(declared618).All(x=>JsonNode.DeepEquals(x.First,x.Second))&&
        observed618.Zip(declared618).All(x=>JsonNode.DeepEquals(x.First,x.Second))&&Objects(report618,"validations").Count()==0&&
        (bool?)proof618["payloadCompiled"]==true&&(int?)proof618["rehearsedValidationCount"]==12,"Exact GREEN structural evidence.");
    var b618=AtBaseline(pin618,"docs/planning/backlog.json");
    Need(S(b618,"plan_version")=="0.1.311","Canonical baseline.");
    var c618=Canonical(b618).Single(x=>S(x,"id")=="M13-W01-C03");
    var g618=Canonical(b618).Single(x=>S(x,"id")=="M13-W01-C03-T1-G");
    var v618=Canonical(b618).Single(x=>S(x,"id")=="M13-W01-C03-T1-V");
    Need(S(g618,"status")=="in_progress"&&S(v618,"status")=="planned"&&Objects(g618,"evidence").Count()==0&&Objects(v618,"evidence").Count()==0,"Canonical lifecycle baseline.");
    g618["status"]="done";g618["evidence"]!.AsArray().Add(JsonValue.Create(receipt618));v618["status"]="in_progress";
    foreach(var item618 in additions618){Need(File.Exists(item618)&&!Objects(c618,"files").Any(x=>x.GetValue<string>()==item618),"New VERIFY material "+item618);c618["files"]!.AsArray().Add(JsonValue.Create(item618));}
    foreach(var cmd618 in commands618){Need(!Objects(c618,"commands").Any(x=>x.GetValue<string>()==cmd618),"New VERIFY command.");c618["commands"]!.AsArray().Add(JsonValue.Create(cmd618));}
    c618["readiness"]=readiness618;c618["refinement"]=refinement618;b618["plan_version"]="0.1.312";
    Exact(b618,Read("docs/planning/backlog.json"),"Only canonical GREEN reconciliation and VERIFY activation.");
    var p618=AtBaseline(pin618,".aura/workflow/plan/project.json");
    var nodes618=Objects(p618,"milestones").SelectMany(Walk).ToDictionary(x=>S(x,"id"),StringComparer.Ordinal);
    Need(S(nodes618["M13-W01-C03-T1-G"],"state")=="done"&&S(nodes618["M13-W01-C03-T1-V"],"state")=="ready"&&
        S(nodes618["M13-W01-C04"],"state")=="not-ready","Native VERIFY baseline.");
    nodes618["M13-W01-C03-T1-V"]["state"]="in-progress";
    Exact(p618,Read(".aura/workflow/plan/project.json"),"Only native VERIFY activation.");
    foreach(var path618 in new[]{"tools/dw.tools.math.semantic-registry/LegacyDescriptorAdapter.cs","tools/dw.tools.math.semantic-registry/SemanticRegistry.cs","tools/dw.tools.math.semantic-registry/dw.tools.math.semantic-registry.csproj","tests/consumers/m13-semantic-registry/LegacyFixtureChecks.cs","tests/consumers/m13-semantic-registry/Program.cs","tests/consumers/m13-semantic-registry/m13-semantic-registry.csproj"})
        Need(AtBaselineText(pin618,path618).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path618).Replace("\r\n","\n",StringComparison.Ordinal),"Preserved implementation "+path618);
    Console.WriteLine("MATH-RS618-VERIFY-ACTIVATION|green=done|verify=in-progress|fullRegistry=false|runtimeAdmission=false|publication=false|PASS");
    return;
}

if (args is ["--m13-semantic-registry-green-closure"])
{
    const string pin617="18aaf4c85582a5f502166f57327623d037277462";

    var additions617=new[]{".aura/workflow/reports/RS614/attempt-001.json",".aura/workflow/reports/RS615/attempt-001.json",".aura/workflow/reports/RS616/attempt-001.json","tools/dw.tools.math.semantic-registry/LegacyDescriptorAdapter.cs","tests/consumers/m13-semantic-registry/LegacyFixtureChecks.cs","docs/planning/decisions/m13-semantic-registry-green-legacy-adapter-rs615.md","docs/planning/decisions/m13-semantic-registry-green-provenance-rs616.md","docs/planning/decisions/m13-semantic-registry-green-closure-rs617.md"};
    var commands617=new[]{"dotnet run --project tests/consumers/m13-semantic-registry/m13-semantic-registry.csproj --configuration Release -- --legacy","dotnet run --project tests/consumers/m13-semantic-registry/m13-semantic-registry.csproj --configuration Release -- --provenance","dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-semantic-registry-green-closure"};
    const string readiness617="RED done; RS614–RS616 delivered the bounded internal semantic normalization core, original RED fixture adaptation and retained documentary provenance. RS617 targets native GREEN completion and VERIFY readiness; canonical GREEN closure awaits durable delivery. Independent final acceptance remains pending; no public capability, generated schema, runtime binding or publication.";
    const string refinement617="Preserve the accepted C03 deliverable and acceptance. RS614–RS616 qualify the bounded non-packable Math tool and consumer: 31 core controls including physical link refusal, all 18 original legacy and nine additional independent RED cases, four historical-only identities, seven nonselected and three pending rows, 20 retained source assertions (14 known, four not applicable, two unresolved), seven parameter observations, one distinct Encode node/root drift, two optional parameters and ten additional provenance negatives. The latest three focused validations succeeded with unchanged original expectations and deterministic ordering. The bounded implementation consumes independently supplied exact declaration evidence, explicitly selected historical descriptors and source-backed facts; it is not an attribute scanner, an exhaustive normalized registry of all public Math methods, a shared protocol replacement or a new scientific truth/permission authority. Do not equate complete synthetic internal descriptors with admitted capabilities. Common-attribute integration and additional capability declarations remain deferred pending qualified shared contracts and explicit selection, not silently claimed as delivered. VERIFY must independently recheck the actual tool and consumer, exact retained receipt lineage, source and binary/project identity boundaries, immutable historical Discovery contract, all original positive/negative controls and provenance/non-escalation. Preserve every C02 unsupported witness, four historical-only IDs, zero BrokerReady, no production dependency, new public API, typed DTO/schema, runtime binding, arbitrary invocation, package publication or sibling mutation. C04 owns independent typed schema/binding. Any unsupported acceptance item must be explicitly classified before C03 closure.";

    var expectedCore617=new[]{"MATH-RS614-CORE-CASE|id=positive-internal-candidate|result=accepted|PASS","MATH-RS614-CORE-CASE|id=historical-only|result=accepted|PASS","MATH-RS614-CORE-CASE|id=ambiguous-overload|result=ambiguous-overload|PASS","MATH-RS614-CORE-CASE|id=single-name-only|result=exact-declaration-required|PASS","MATH-RS614-CORE-CASE|id=wrong-overload-shape|result=binding-shape-mismatch|PASS","MATH-RS614-CORE-CASE|id=wrong-member|result=binding-identity-mismatch|PASS","MATH-RS614-CORE-CASE|id=unknown-key|result=selection-not-declared|PASS","MATH-RS614-CORE-CASE|id=wrong-historical-fingerprint|result=fingerprint-mismatch|PASS","MATH-RS614-CORE-CASE|id=unknown-historical-id|result=selection-not-declared|PASS","MATH-RS614-CORE-CASE|id=duplicate-id|result=duplicate-id|PASS","MATH-RS614-CORE-CASE|id=duplicate-declaration-selection|result=duplicate-declaration-selection|PASS","MATH-RS614-CORE-CASE|id=duplicate-declaration-evidence|result=duplicate-declaration-evidence|PASS","MATH-RS614-CORE-CASE|id=missing-fact|result=missing-required-fact|PASS","MATH-RS614-CORE-CASE|id=empty-numeric-model|result=missing-required-fact|PASS","MATH-RS614-CORE-CASE|id=invalid-unresolved-value|result=invalid-fact-state|PASS","MATH-RS614-CORE-CASE|id=unresolved-unit-domain|result=accepted|PASS","MATH-RS614-CORE-CASE|id=permission-claim|result=permission-escalation|PASS","MATH-RS614-CORE-CASE|id=broker-claim|result=permission-escalation|PASS","MATH-RS614-CORE-CASE|id=historical-reclassification|result=disposition-conflict|PASS","MATH-RS614-CORE-CASE|id=pending-id-conflict|result=disposition-conflict|PASS","MATH-RS614-CORE-CASE|id=excluded-member-conflict|result=disposition-conflict|PASS","MATH-RS614-CORE-CASE|id=documented-excluded-pending-unselected|result=accepted|PASS","MATH-RS614-CORE-CASE|id=missing-evidence|result=unresolved-evidence-reference|PASS","MATH-RS614-CORE-CASE|id=missing-resource|result=unresolved-resource-reference|PASS","MATH-RS614-CORE-CASE|id=resource-traversal|result=resource-outside-repository|PASS","MATH-RS614-CORE-CASE|id=absolute-resource|result=resource-outside-repository|PASS","MATH-RS614-CORE-CASE|id=duplicate-resource|result=duplicate-reference|PASS","MATH-RS614-CORE-CASE|id=resource-directory|result=unresolved-resource-reference|PASS","MATH-RS614-CORE-CASE|id=resource-link-escape|result=resource-link-refused|PASS","MATH-RS614-LINK-FIXTURE|available=true|escape=refused|PASS","MATH-RS614-CORE-CASE|id=ordering-forward|result=accepted|PASS","MATH-RS614-CORE-CASE|id=ordering-reverse|result=accepted|PASS","MATH-RS614-HISTORICAL|rows=4|normalizedAdmission=false|PASS","MATH-RS614-GREEN-CORE|cases=31|historical=4|internalCandidate=1|ordering=deterministic|linkObserved=true|legacyAdapterQualified=false|runtimeAdmission=false|publication=false|PASS"};
    var expectedLegacy617=new[]{"MATH-RS615-LEGACY-CASE|id=baseline|expected=retain-historical-only|reason=historical-only|actual=retain-historical-only|PASS","MATH-RS615-LEGACY-CASE|id=duplicate-binding-id|expected=refuse|reason=duplicate-id|actual=refuse|PASS","MATH-RS615-LEGACY-CASE|id=duplicate-candidate-id|expected=refuse|reason=duplicate-id|actual=refuse|PASS","MATH-RS615-LEGACY-CASE|id=binding-member-drift|expected=refuse|reason=binding-identity-mismatch|actual=refuse|PASS","MATH-RS615-LEGACY-CASE|id=fingerprint-tamper|expected=refuse|reason=fingerprint-mismatch|actual=refuse|PASS","MATH-RS615-LEGACY-CASE|id=missing-limits|expected=refuse|reason=missing-required-fact|actual=refuse|PASS","MATH-RS615-LEGACY-CASE|id=documented-exposure|expected=refuse|reason=disposition-conflict|actual=refuse|PASS","MATH-RS615-LEGACY-CASE|id=premature-broker|expected=refuse|reason=permission-escalation|actual=refuse|PASS","MATH-RS615-LEGACY-CASE|id=unknown-selected-id|expected=refuse|reason=selection-not-declared|actual=refuse|PASS","MATH-RS615-LEGACY-CASE|id=contradictory-parameter-type|expected=refuse|reason=binding-shape-mismatch|actual=refuse|PASS","MATH-RS615-LEGACY-CASE|id=empty-numeric-model|expected=refuse|reason=missing-required-fact|actual=refuse|PASS","MATH-RS615-LEGACY-CASE|id=empty-limits|expected=refuse|reason=missing-required-fact|actual=refuse|PASS","MATH-RS615-LEGACY-CASE|id=dangling-evidence|expected=refuse|reason=unresolved-evidence-reference|actual=refuse|PASS","MATH-RS615-LEGACY-CASE|id=deferred-id-conflict|expected=refuse|reason=disposition-conflict|actual=refuse|PASS","MATH-RS615-LEGACY-CASE|id=excluded-member-conflict|expected=refuse|reason=disposition-conflict|actual=refuse|PASS","MATH-RS615-LEGACY-CASE|id=permission-claim-ignored|expected=refuse|reason=permission-escalation|actual=refuse|PASS","MATH-RS615-LEGACY-CASE|id=typed-semantic-facts-not-projected|expected=unresolved|reason=typed-facts-unresolved|actual=unresolved|PASS","MATH-RS615-LEGACY-CASE|id=dangling-resource-ignored|expected=refuse|reason=unresolved-resource-reference|actual=refuse|PASS","MATH-RS615-ADDITIONAL-CASE|id=exact-overload-selection|expected=historical-only|reason=exact-historical-declaration|actual=historical-only|PASS","MATH-RS615-ADDITIONAL-CASE|id=ambiguous-overload-name-only|expected=refuse|reason=ambiguous-overload|actual=refuse|PASS","MATH-RS615-ADDITIONAL-CASE|id=wrong-overload-parameter-list|expected=refuse|reason=binding-shape-mismatch|actual=refuse|PASS","MATH-RS615-ADDITIONAL-CASE|id=documented-only-helper|expected=retain-unexposed|reason=documented-only|actual=retain-unexposed|PASS","MATH-RS615-ADDITIONAL-CASE|id=excluded-helper|expected=retain-unexposed|reason=excluded|actual=retain-unexposed|PASS","MATH-RS615-ADDITIONAL-CASE|id=pending-operation|expected=retain-unexposed|reason=pending|actual=retain-unexposed|PASS","MATH-RS615-ADDITIONAL-CASE|id=public-unselected-declaration|expected=retain-unexposed|reason=no-opt-in|actual=retain-unexposed|PASS","MATH-RS615-ADDITIONAL-CASE|id=resource-traversal|expected=refuse|reason=resource-outside-repository|actual=refuse|PASS","MATH-RS615-ADDITIONAL-CASE|id=unresolved-unit-domain|expected=unresolved|reason=typed-facts-unresolved|actual=unresolved|PASS","MATH-RS615-ADAPTER|legacyCases=18|additionalCases=9|legacyRefused=16|legacyHistorical=1|legacyUnresolved=1|additionalRefused=3|historicalRows=4|documentedOrExcluded=7|pending=3|ordering=deterministic|syntheticOverload=true|runtimeAdmission=false|publication=false|PASS"};
    var expectedProvenance617=new[]{"MATH-RS616-PROVENANCE-ROW|id=math.quantity.exact-pipeline.evaluate|assertions=5|parameters=1|historicalOnly=true|PASS","MATH-RS616-PROVENANCE-ROW|id=math.replay.try-evaluate|assertions=5|parameters=4|historicalOnly=true|PASS","MATH-RS616-PROVENANCE-ROW|id=math.ir.canonical.encode|assertions=5|parameters=1|historicalOnly=true|PASS","MATH-RS616-PROVENANCE-ROW|id=math.ir.hash.semantic|assertions=5|parameters=1|historicalOnly=true|PASS","MATH-RS616-PROVENANCE-NEGATIVE|id=signature-fingerprint-conflict|reason=invalid-historical-provenance|PASS","MATH-RS616-PROVENANCE-NEGATIVE|id=invalid-signature-hex|reason=invalid-historical-provenance|PASS","MATH-RS616-PROVENANCE-NEGATIVE|id=parameter-cardinality|reason=invalid-historical-provenance|PASS","MATH-RS616-PROVENANCE-NEGATIVE|id=contradictory-name-drift|reason=invalid-historical-provenance|PASS","MATH-RS616-PROVENANCE-NEGATIVE|id=nonoptional-default|reason=invalid-historical-provenance|PASS","MATH-RS616-PROVENANCE-NEGATIVE|id=duplicate-source-assertion|reason=invalid-historical-provenance|PASS","MATH-RS616-PROVENANCE-NEGATIVE|id=known-assertion-without-markers|reason=invalid-historical-provenance|PASS","MATH-RS616-PROVENANCE-NEGATIVE|id=unresolved-assertion-with-value|reason=invalid-historical-provenance|PASS","MATH-RS616-PROVENANCE-NEGATIVE|id=dangling-authority-reference|reason=unresolved-evidence-reference|PASS","MATH-RS616-PROVENANCE-NEGATIVE|id=authority-traversal|reason=resource-outside-repository|PASS","MATH-RS616-PROVENANCE|historical=4|sourceAssertions=20|known=14|notApplicable=4|unresolved=2|parameters=7|nameDrifts=1|optional=2|negative=10|ordering=deterministic|unresolvedPreserved=true|runtimeAdmission=false|publication=false|PASS"};
    Need(expectedCore617.Length==34&&expectedCore617.Count(x=>x.StartsWith("MATH-RS614-CORE-CASE|",StringComparison.Ordinal))==31&&
        expectedCore617.Contains("MATH-RS614-LINK-FIXTURE|available=true|escape=refused|PASS",StringComparer.Ordinal)&&
        expectedLegacy617.Length==28&&expectedLegacy617.Count(x=>x.StartsWith("MATH-RS615-LEGACY-CASE|",StringComparison.Ordinal))==18&&
        expectedLegacy617.Count(x=>x.StartsWith("MATH-RS615-ADDITIONAL-CASE|",StringComparison.Ordinal))==9&&
        expectedProvenance617.Length==15&&expectedProvenance617.Count(x=>x.StartsWith("MATH-RS616-PROVENANCE-NEGATIVE|",StringComparison.Ordinal))==10,
        "Exact bounded case roster.");
    var runIds617=new[]{"RS614","RS615","RS616"};
    var structuralCounts617=new[]{13,5,5};
    var focusedCounts617=new[]{1,2,3};
    for(var i617=0;i617<runIds617.Length;i617++)
    {
        var id617=runIds617[i617];
        var path617=".aura/workflow/reports/"+id617+"/attempt-001.json";
        var report617=Read(path617);
        Exact(AtBaseline(pin617,path617),report617,"Immutable GREEN receipt "+id617);
        var failures617=report617["priorInvocationFailures"]!;
        Need(S(report617,"runId")==id617&&S(report617,"outcome")=="succeeded"&&(int?)report617["attempt"]==1&&
            S(report617["executor"]!,"toolVersion")=="0.1.82"&&
            (int?)failures617["count"]==(i617==0?1:0)&&(int?)failures617["preparationFailureCount"]==(i617==0?1:0)&&
            (int?)failures617["allocatedAttemptFailureCount"]==0&&(bool?)failures617["firstPassSucceeded"]==(i617!=0)&&
            Objects(report617,"boundaryViolations").Count()==0,"Exact GREEN lineage "+id617);
        var moves617=Objects(report617["progress"]!,"transitions").ToArray();
        Need(i617==0?moves617.Length==1&&S(moves617[0],"id")=="M13-W01-C03-T1-G"&&S(moves617[0],"beforeState")=="ready"&&S(moves617[0],"afterState")=="in-progress":moves617.Length==0,"Exact GREEN movements "+id617);
        var requestPath617=".workflow/runs/"+id617+"/preparation-request.json";
        var proofPath617=".workflow/runs/"+id617+"/preparation-proof.json";
        var request617=Read(requestPath617);var proof617=Read(proofPath617);
        Exact(AtBaseline(pin617,requestPath617),request617,"Unchanged request "+id617);
        Exact(AtBaseline(pin617,proofPath617),proof617,"Unchanged proof "+id617);
        var declared617=Objects(request617,"validations").Select(x=>new JsonObject{["id"]=x["id"]!.DeepClone(),["classification"]=x["classification"]!.DeepClone(),["packs"]=x["packs"]!.DeepClone()}).ToArray();
        var structural617=declared617.Where(x=>S(x,"classification")=="structural").ToArray();
        var focused617=declared617.Where(x=>S(x,"classification")=="focused").ToArray();
        var rehearsed617=Objects(report617["preparationValidationEvidence"]!,"validations").ToArray();
        var observed617=Objects(report617["contribution"]!["observed"]!,"validations").ToArray();
        var actual617=Objects(report617,"validations").ToArray();
        Need(structural617.Length==structuralCounts617[i617]&&focused617.Length==focusedCounts617[i617]&&
            declared617.Length==structural617.Length+focused617.Length&&rehearsed617.Length==structural617.Length&&
            observed617.Length==declared617.Length&&actual617.Length==focused617.Length&&
            rehearsed617.Zip(structural617).All(x=>JsonNode.DeepEquals(x.First,x.Second))&&
            observed617.Zip(declared617).All(x=>JsonNode.DeepEquals(x.First,x.Second))&&
            (bool?)proof617["payloadCompiled"]==true&&(int?)proof617["rehearsedValidationCount"]==structural617.Length,"Exact validation roster "+id617);
        for(var j617=0;j617<actual617.Length;j617++)
        {
            var validation617=actual617[j617];
            var expectedId617=i617==0?"math-rs614-core-consumer":"math-"+id617.ToLowerInvariant()+"-"+(j617==0?"core-regression":j617==1?"original-red-adapter":"retained-provenance");
            Need(S(validation617,"Id")==expectedId617&&S(focused617[j617],"id")==expectedId617&&(int?)validation617["ExitCode"]==0&&
                string.IsNullOrEmpty(S(validation617,"StandardError")),"Successful focused validation "+expectedId617);
            var markers617=S(validation617,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).Where(x=>x.StartsWith("MATH-",StringComparison.Ordinal)).ToArray();
            Need(markers617.SequenceEqual(j617==0?expectedCore617:j617==1?expectedLegacy617:expectedProvenance617,StringComparer.Ordinal),"Exact measured fixture output "+expectedId617);
        }
    }
    var red617=Read("docs/discovery/qualification/m13-semantic-registry-red-contract-rs612.json");
    Need(Objects(red617,"historical").Count()==4&&Objects(red617,"legacyCases").Count()==18&&Objects(red617,"additionalCases").Count()==9&&
        Objects(red617,"historical").Sum(x=>Objects(x["semanticFacts"]!,"assertions").Count())==20,"Retained independent RED oracle.");
    foreach(var path617 in new[]{"docs/discovery/qualification/m13-semantic-registry-red-contract-rs612.json","docs/discovery/qualification/m13-semantic-registry-red-fixtures-rs611.json","docs/discovery/qualification/ObserveM13SemanticRegistryRed.cs","docs/discovery/qualification/VerifyM13SemanticRedContract.cs","docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json","docs/discovery/qualification/m8-selected-clr-bindings.json","docs/discovery/agent-surface-candidates.json","tools/dw.tools.math.discovery-bindings/Program.cs","docs/engineering/m13-metadata-green-qualified-rs607.json","src/projects/dw.tools.math.composition/MathCapabilityCatalog.cs","src/projects/dw.tools.math.composition/OperationContracts.cs","tools/dw.tools.math.semantic-registry/dw.tools.math.semantic-registry.csproj","tools/dw.tools.math.semantic-registry/SemanticRegistry.cs","tools/dw.tools.math.semantic-registry/LegacyDescriptorAdapter.cs","tests/consumers/m13-semantic-registry/m13-semantic-registry.csproj","tests/consumers/m13-semantic-registry/Program.cs","tests/consumers/m13-semantic-registry/LegacyFixtureChecks.cs"})
        Need(AtBaselineText(pin617,path617).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path617).Replace("\r\n","\n",StringComparison.Ordinal),"Preserved GREEN and historical authority "+path617);
    var project617=System.Xml.Linq.XDocument.Load("tools/dw.tools.math.semantic-registry/dw.tools.math.semantic-registry.csproj");
    Need(project617.Descendants("IsPackable").Single().Value=="false"&&project617.Descendants("TargetFramework").Single().Value=="net11.0"&&
        !project617.Descendants("ProjectReference").Any()&&!project617.Descendants("PackageReference").Any(),"Internal independent tool boundary.");
    var b617=AtBaseline(pin617,"docs/planning/backlog.json");
    Need(S(b617,"plan_version")=="0.1.310","Canonical baseline.");
    var c617=Canonical(b617).Single(x=>S(x,"id")=="M13-W01-C03");
    var g617=Canonical(b617).Single(x=>S(x,"id")=="M13-W01-C03-T1-G");
    var v617=Canonical(b617).Single(x=>S(x,"id")=="M13-W01-C03-T1-V");
    Need(S(g617,"status")=="in_progress"&&S(v617,"status")=="planned"&&Objects(g617,"evidence").Count()==0,"Canonical closure awaits durable result.");
    foreach(var item617 in additions617){Need(File.Exists(item617)&&!Objects(c617,"files").Any(x=>x.GetValue<string>()==item617),"New GREEN evidence "+item617);c617["files"]!.AsArray().Add(JsonValue.Create(item617));}
    foreach(var cmd617 in commands617){Need(!Objects(c617,"commands").Any(x=>x.GetValue<string>()==cmd617),"New GREEN command.");c617["commands"]!.AsArray().Add(JsonValue.Create(cmd617));}
    c617["readiness"]=readiness617;c617["refinement"]=refinement617;b617["plan_version"]="0.1.311";
    Exact(b617,Read("docs/planning/backlog.json"),"Canonical GREEN evidence and VERIFY refinement only.");
    var p617=AtBaseline(pin617,".aura/workflow/plan/project.json");
    var nodes617=Objects(p617,"milestones").SelectMany(Walk).ToDictionary(x=>S(x,"id"),StringComparer.Ordinal);
    Need(S(nodes617["M13-W01-C03-T1-R"],"state")=="done"&&S(nodes617["M13-W01-C03-T1-G"],"state")=="in-progress"&&
        S(nodes617["M13-W01-C03-T1-V"],"state")=="not-ready"&&S(nodes617["M13-W01-C04"],"state")=="not-ready","Native GREEN baseline.");
    nodes617["M13-W01-C03-T1-G"]["state"]="done";nodes617["M13-W01-C03-T1-V"]["state"]="ready";
    Exact(p617,Read(".aura/workflow/plan/project.json"),"Only native GREEN completion and VERIFY readiness.");
    Console.WriteLine("MATH-RS617-GREEN-CLOSURE|receipts=3|coreCases=31|originalCases=27|provenanceNegatives=10|sourceAssertions=20|historical=4|linkRefused=true|nativeGreen=done|nativeVerify=ready|canonicalGreen=in_progress|fullRegistry=false|runtimeAdmission=false|publication=false|PASS");
    return;
}

if (args is ["--m13-semantic-registry-green-activation"])
{
    const string pin614="d068b09ee70152dd7c778f5041c0d62d4bd230dd";

    var additions614=new[]{".aura/workflow/reports/RS613/attempt-001.json","tools/dw.tools.math.semantic-registry/dw.tools.math.semantic-registry.csproj","tools/dw.tools.math.semantic-registry/SemanticRegistry.cs","tests/consumers/m13-semantic-registry/m13-semantic-registry.csproj","tests/consumers/m13-semantic-registry/Program.cs","docs/planning/decisions/m13-semantic-registry-green-activation-rs614.md"};
    var commands614=new[]{"dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-semantic-registry-green-activation","dotnet run --project tests/consumers/m13-semantic-registry/m13-semantic-registry.csproj --configuration Release -- --verify"};
    const string readiness614="RED done; GREEN in progress. RS614 reconciles delivered RS613 and targets the first bounded internal descriptor normalization core and independent consumer controls. The legacy fixture adapter and full RS611/RS612 implementation acceptance remain pending. No new public API, exposure, typed schema, semantic/runtime admission or publication.";
    const string refinement614="Preserve the accepted C03 deliverable and acceptance. RS611 measured 18 cases: one historical baseline, eight refusals and nine accepted gap witnesses. RS612 reconciled these observations, four historical IDs and separate technical keys/fingerprints, eight visibility observations, 20 source-backed or explicitly unavailable fact dispositions, seven nonselected rows, three pending operations and nine additional independent expectations. GREEN first slice: implement bounded internal build-time Math descriptor normalization in a separate non-packable tooling slice under tools, preserving the frozen historical binding tool and existing MathOperationCapability, quantity, IR and result contracts. Consume exact C02 declaration evidence; do not implement a second CLR reader, neutral protocol or host permission engine. Use explicit declaration identity and opt-in, stable diagnostics, known/not-applicable/unresolved fact states and historical-only/explicit-candidate/documented-only/excluded/pending dispositions; require contained resolved evidence/resources and reject duplicate, ambiguous, contradictory or permission-granting input. Reuse the RS611/RS612 fixtures as independent oracles, then add a synthetic positive explicit candidate and deterministic ordering and containment/link negatives. Retain four historical-only IDs, Encode node/root drift, 2,332 C02 witnesses and zero BrokerReady; no semantic admission from unresolved facts, automatic exposure, typed DTO/schema generation, arbitrary invocation, package publication, sibling writes or production package dependency. C04 owns independent typed schema/binding. Refine the exact implementation and test paths before GREEN execution. RS614 first implements the internal immutable normalization core in tools/dw.tools.math.semantic-registry and exercises it in an independent non-packable consumer. This slice covers exact supplied identities, explicit dispositions, required fact states, stable refusals, bounded contained references and deterministic ordering; a synthetic complete internal candidate grants no permission. Historical references are consumed from retained C02/RS612 evidence, not re-read by a new CLR parser. The later legacy adapter must exercise all eighteen retained and nine additional original fixtures against the core; physical link containment must be observed before GREEN closure if the local symbolic-link fixture is unavailable. No public registry surface or generator change.";
    const string receipt614=".aura/workflow/reports/RS613/attempt-001.json";

    var report614=Read(receipt614);
    Exact(AtBaseline(pin614,receipt614),report614,"Immutable RS613 closure.");
    Need(S(report614,"runId")=="RS613"&&S(report614,"outcome")=="succeeded"&&(int?)report614["attempt"]==1&&
        S(report614["executor"]!,"toolVersion")=="0.1.82"&&(int?)report614["priorInvocationFailures"]!["count"]==0&&
        (bool?)report614["priorInvocationFailures"]!["firstPassSucceeded"]==true&&Objects(report614,"boundaryViolations").Count()==0,"Exact RED closure.");
    var moves614=Objects(report614["progress"]!,"transitions").ToArray();
    Need(moves614.Length==2&&moves614.Count(x=>S(x,"id")=="M13-W01-C03-T1-R"&&S(x,"beforeState")=="in-progress"&&S(x,"afterState")=="done"&&(bool?)x["completed"]==true)==1&&
        moves614.Count(x=>S(x,"id")=="M13-W01-C03-T1-G"&&S(x,"beforeState")=="not-ready"&&S(x,"afterState")=="ready"&&(bool?)x["completed"]==false)==1,"Delivered RED closure and GREEN readiness.");
    var request614=AtBaseline(pin614,".workflow/runs/RS613/preparation-request.json");
    var declared614=Objects(request614,"validations").Select(x=>new JsonObject{["id"]=x["id"]!.DeepClone(),["classification"]=x["classification"]!.DeepClone(),["packs"]=x["packs"]!.DeepClone()}).ToArray();
    var rehearsed614=Objects(report614["preparationValidationEvidence"]!,"validations").ToArray();
    var observed614=Objects(report614["contribution"]!["observed"]!,"validations").ToArray();
    var proof614=Read(".workflow/runs/RS613/preparation-proof.json");
    Exact(AtBaseline(pin614,".workflow/runs/RS613/preparation-proof.json"),proof614,"Immutable RED proof.");
    Need(declared614.Length==12&&declared614.All(x=>S(x,"classification")=="structural")&&
        rehearsed614.Length==12&&observed614.Length==12&&rehearsed614.Zip(declared614).All(x=>JsonNode.DeepEquals(x.First,x.Second))&&
        observed614.Zip(declared614).All(x=>JsonNode.DeepEquals(x.First,x.Second))&&Objects(report614,"validations").Count()==0&&
        (bool?)proof614["payloadCompiled"]==true&&(int?)proof614["rehearsedValidationCount"]==12,"Exact RED structural evidence.");
    var b614=AtBaseline(pin614,"docs/planning/backlog.json");
    Need(S(b614,"plan_version")=="0.1.309","Canonical baseline.");
    var c614=Canonical(b614).Single(x=>S(x,"id")=="M13-W01-C03");
    var r614=Canonical(b614).Single(x=>S(x,"id")=="M13-W01-C03-T1-R");
    var g614=Canonical(b614).Single(x=>S(x,"id")=="M13-W01-C03-T1-G");
    Need(S(r614,"status")=="in_progress"&&S(g614,"status")=="planned"&&Objects(r614,"evidence").Count()==0&&Objects(g614,"evidence").Count()==0,"Canonical lifecycle baseline.");
    r614["status"]="done";r614["evidence"]!.AsArray().Add(JsonValue.Create(receipt614));g614["status"]="in_progress";
    foreach(var item614 in additions614){Need(File.Exists(item614)&&!Objects(c614,"files").Any(x=>x.GetValue<string>()==item614),"New GREEN material "+item614);c614["files"]!.AsArray().Add(JsonValue.Create(item614));}
    foreach(var cmd614 in commands614){Need(!Objects(c614,"commands").Any(x=>x.GetValue<string>()==cmd614),"New GREEN command.");c614["commands"]!.AsArray().Add(JsonValue.Create(cmd614));}
    c614["readiness"]=readiness614;c614["refinement"]=refinement614;b614["plan_version"]="0.1.310";
    Exact(b614,Read("docs/planning/backlog.json"),"Only canonical RED reconciliation and GREEN activation.");
    var p614=AtBaseline(pin614,".aura/workflow/plan/project.json");
    var nodes614=Objects(p614,"milestones").SelectMany(Walk).ToDictionary(x=>S(x,"id"),StringComparer.Ordinal);
    Need(S(nodes614["M13-W01-C03-T1-R"],"state")=="done"&&S(nodes614["M13-W01-C03-T1-G"],"state")=="ready"&&
        S(nodes614["M13-W01-C03-T1-V"],"state")=="not-ready"&&S(nodes614["M13-W01-C04"],"state")=="not-ready","Native GREEN baseline.");
    nodes614["M13-W01-C03-T1-G"]["state"]="in-progress";
    Exact(p614,Read(".aura/workflow/plan/project.json"),"Only native GREEN activation.");
    foreach(var path614 in new[]{"docs/discovery/qualification/m13-semantic-registry-red-contract-rs612.json","docs/discovery/qualification/m13-semantic-registry-red-fixtures-rs611.json","docs/discovery/qualification/VerifyM13SemanticRedContract.cs","docs/discovery/qualification/ObserveM13SemanticRegistryRed.cs","docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json","docs/discovery/qualification/m8-selected-clr-bindings.json","docs/discovery/agent-surface-candidates.json","tools/dw.tools.math.discovery-bindings/Program.cs","docs/engineering/m13-metadata-green-qualified-rs607.json","src/projects/dw.tools.math.composition/MathCapabilityCatalog.cs","src/projects/dw.tools.math.composition/OperationContracts.cs"})
        Need(AtBaselineText(pin614,path614).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path614).Replace("\r\n","\n",StringComparison.Ordinal),"Preserved authority "+path614);
    var project614=System.Xml.Linq.XDocument.Load("tools/dw.tools.math.semantic-registry/dw.tools.math.semantic-registry.csproj");
    Need(project614.Descendants("IsPackable").Single().Value=="false"&&project614.Descendants("TargetFramework").Single().Value=="net11.0"&&
        !project614.Descendants("ProjectReference").Any()&&!project614.Descendants("PackageReference").Any(),"Nonpackable independent tool.");
    Console.WriteLine("MATH-RS614-GREEN-ACTIVATION|red=done|green=in-progress|core=staged|legacyAdapterQualified=false|runtimeAdmission=false|publication=false|PASS");
    return;
}

if (args is ["--m13-semantic-registry-red-closure"])
{
    const string pin613="71faa1c8ef6f3894a91690f3062050925b931b9f";

    var additions613=new[]{"docs/discovery/qualification/ObserveM13SemanticRegistryRed.cs","docs/discovery/qualification/m13-semantic-registry-red-fixtures-rs611.json","docs/planning/decisions/m13-semantic-registry-red-fixtures-rs611.md",".aura/workflow/reports/RS611/attempt-001.json","docs/discovery/qualification/VerifyM13SemanticRedContract.cs","docs/discovery/qualification/m13-semantic-registry-red-contract-rs612.json","docs/planning/decisions/m13-semantic-registry-red-contract-rs612.md",".aura/workflow/reports/RS612/attempt-001.json","docs/planning/decisions/m13-semantic-registry-red-closure-rs613.md"};
    var commands613=new[]{"dotnet run --file docs/discovery/qualification/ObserveM13SemanticRegistryRed.cs -- --observe","dotnet run --file docs/discovery/qualification/VerifyM13SemanticRedContract.cs -- --verify","dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-semantic-registry-red-closure"};
    const string readiness613="RS611 and RS612 delivered independent legacy RED observations and the source-backed minimum normalized descriptor contract. RS613 targets native RED completion and GREEN readiness; canonical RED closure awaits durable delivery. The registry implementation and independent GREEN validation remain pending; no new API, semantic/runtime admission or publication.";
    const string refinement613="Preserve the accepted C03 deliverable and acceptance. RS611 measured 18 cases: one historical baseline, eight refusals and nine accepted gap witnesses. RS612 reconciled these observations, four historical IDs and separate technical keys/fingerprints, eight visibility observations, 20 source-backed or explicitly unavailable fact dispositions, seven nonselected rows, three pending operations and nine additional independent expectations. GREEN first slice: implement bounded internal build-time Math descriptor normalization in a separate non-packable tooling slice under tools, preserving the frozen historical binding tool and existing MathOperationCapability, quantity, IR and result contracts. Consume exact C02 declaration evidence; do not implement a second CLR reader, neutral protocol or host permission engine. Use explicit declaration identity and opt-in, stable diagnostics, known/not-applicable/unresolved fact states and historical-only/explicit-candidate/documented-only/excluded/pending dispositions; require contained resolved evidence/resources and reject duplicate, ambiguous, contradictory or permission-granting input. Reuse the RS611/RS612 fixtures as independent oracles, then add a synthetic positive explicit candidate and deterministic ordering and containment/link negatives. Retain four historical-only IDs, Encode node/root drift, 2,332 C02 witnesses and zero BrokerReady; no semantic admission from unresolved facts, automatic exposure, typed DTO/schema generation, arbitrary invocation, package publication, sibling writes or production package dependency. C04 owns independent typed schema/binding. Refine the exact implementation and test paths before GREEN execution.";

    var receipt613=Read(".aura/workflow/reports/RS612/attempt-001.json");
    Exact(AtBaseline(pin613,".aura/workflow/reports/RS612/attempt-001.json"),receipt613,"Unchanged RS612 receipt.");
    Need(S(receipt613,"runId")=="RS612"&&S(receipt613,"outcome")=="succeeded"&&(int?)receipt613["attempt"]==1&&
        S(receipt613["executor"]!,"toolVersion")=="0.1.82"&&
        (int?)receipt613["priorInvocationFailures"]!["count"]==0&&
        (bool?)receipt613["priorInvocationFailures"]!["firstPassSucceeded"]==true&&
        Objects(receipt613,"boundaryViolations").Count()==0&&Objects(receipt613["progress"]!,"transitions").Count()==0,
        "Exact RED contract verification receipt.");
    var request613=AtBaseline(pin613,".workflow/runs/RS612/preparation-request.json");
    var declared613=Objects(request613,"validations").Select(x=>new JsonObject
    {
        ["id"]=x["id"]!.DeepClone(),["classification"]=x["classification"]!.DeepClone(),["packs"]=x["packs"]!.DeepClone()
    }).ToArray();
    var structural613=declared613.Where(x=>S(x,"classification")=="structural").ToArray();
    var rehearsed613=Objects(receipt613["preparationValidationEvidence"]!,"validations").ToArray();
    var observed613=Objects(receipt613["contribution"]!["observed"]!,"validations").ToArray();
    var proof613=Read(".workflow/runs/RS612/preparation-proof.json");
    Exact(AtBaseline(pin613,".workflow/runs/RS612/preparation-proof.json"),proof613,"Unchanged RS612 proof.");
    Need(declared613.Length==5&&structural613.Length==4&&rehearsed613.Length==4&&observed613.Length==5&&
        rehearsed613.Zip(structural613).All(x=>JsonNode.DeepEquals(x.First,x.Second))&&
        observed613.Zip(declared613).All(x=>JsonNode.DeepEquals(x.First,x.Second))&&
        (bool?)proof613["payloadCompiled"]==true&&(int?)proof613["rehearsedValidationCount"]==4,"Exact structural and observed rosters.");
    var focused613=Objects(receipt613,"validations").ToArray();
    Need(focused613.Length==1&&S(focused613[0],"Id")=="math-rs612-retained-semantic-contract"&&(int?)focused613[0]["ExitCode"]==0,"Exact focused result.");
    var output613=S(focused613[0],"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).ToArray();
    var contract613=Read("docs/discovery/qualification/m13-semantic-registry-red-contract-rs612.json");
    Exact(AtBaseline(pin613,"docs/discovery/qualification/m13-semantic-registry-red-contract-rs612.json"),contract613,"Unchanged RED contract.");
    Need(S(contract613,"status")=="independent-red-expectations-not-implementation","RED scope.");
    var history613=Objects(contract613,"historical").ToArray();
    var cases613=Objects(contract613,"legacyCases").ToArray();
    var extra613=Objects(contract613,"additionalCases").ToArray();
    Need(history613.Length==4&&cases613.Length==18&&cases613.Count(x=>(bool?)x["observedGap"]==true)==9&&extra613.Length==9&&
        history613.Sum(x=>Objects(x["semanticFacts"]!,"assertions").Count())==20&&Objects(contract613,"notSelected").Count()==7&&Objects(contract613,"pending").Count()==3,"Exact RED coverage.");
    var expected613=history613.Select(x=>"MATH-RS612-HISTORICAL|id="+S(x,"id")+"|canonicalKey="+S(x,"canonicalKey")+"|legacyFingerprint="+S(x,"legacyFingerprint")+"|model="+S(x["semanticFacts"]!,"model")+"|disposition=historical-only|PASS")
        .Concat(cases613.Select(x=>"MATH-RS612-GAP|id="+S(x,"id")+"|owner="+S(x,"owner")+"|expected="+S(x,"expectedRegistryDisposition")+"|reason="+S(x,"reason")+"|PASS"))
        .Concat(extra613.Select(x=>"MATH-RS612-EXPECTED-ONLY|id="+S(x,"id")+"|expected="+S(x,"expected")+"|implementationObserved=false|PASS")).ToArray();
    Need(output613.Where(x=>x.StartsWith("MATH-RS612-HISTORICAL|",StringComparison.Ordinal)||x.StartsWith("MATH-RS612-GAP|",StringComparison.Ordinal)||x.StartsWith("MATH-RS612-EXPECTED-ONLY|",StringComparison.Ordinal)).SequenceEqual(expected613,StringComparer.Ordinal)&&
        output613.Count(x=>x=="MATH-RS612-RED-CONTRACT|retainedCases=18|acceptedGaps=9|historical=4|technicalRows=8|nameDrifts=2|nonselected=7|pending=3|additionalExpectations=9|registryImplemented=false|normalizedAdmission=false|runtimeAdmission=false|publication=false|mode=--verify|PASS")==1,"Exact verification output.");
    var limits613=contract613["limits"]!;
    Need(new[]{"registryImplemented","normalizedAdmission","semanticUseAuthorized","runtimeAdmission","publication"}.All(x=>(bool?)limits613[x]==false)&&(int?)limits613["brokerReady"]==0,"No premature admission.");
    var prior613=Read(".aura/workflow/reports/RS611/attempt-001.json");
    Exact(AtBaseline(pin613,".aura/workflow/reports/RS611/attempt-001.json"),prior613,"Unchanged RS611 receipt.");
    Need(S(prior613,"outcome")=="succeeded"&&(int?)prior613["attempt"]==1&&(bool?)prior613["priorInvocationFailures"]!["firstPassSucceeded"]==true&&
        Objects(prior613,"boundaryViolations").Count()==0,"Exact legacy observation.");
    foreach(var path613 in new[]{"docs/discovery/qualification/m13-semantic-registry-red-fixtures-rs611.json","docs/discovery/qualification/ObserveM13SemanticRegistryRed.cs","docs/discovery/qualification/VerifyM13SemanticRedContract.cs","docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json","docs/discovery/qualification/m8-selected-clr-bindings.json","docs/discovery/agent-surface-candidates.json","tools/dw.tools.math.discovery-bindings/Program.cs","docs/engineering/m13-metadata-green-qualified-rs607.json","src/projects/dw.tools.math.composition/MathCapabilityCatalog.cs","src/projects/dw.tools.math.composition/OperationContracts.cs"})
        Need(AtBaselineText(pin613,path613).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path613).Replace("\r\n","\n",StringComparison.Ordinal),"Preserved authority "+path613);
    var b613=AtBaseline(pin613,"docs/planning/backlog.json");
    Need(S(b613,"plan_version")=="0.1.308","Canonical baseline.");
    var c613=Canonical(b613).Single(x=>S(x,"id")=="M13-W01-C03");
    var r613=Canonical(b613).Single(x=>S(x,"id")=="M13-W01-C03-T1-R");
    var g613=Canonical(b613).Single(x=>S(x,"id")=="M13-W01-C03-T1-G");
    Need(S(c613,"status")=="in_progress"&&S(r613,"status")=="in_progress"&&S(g613,"status")=="planned"&&Objects(r613,"evidence").Count()==0,"Canonical closure awaits durable result.");
    foreach(var item613 in additions613)
    {
        Need(File.Exists(item613)&&!Objects(c613,"files").Any(x=>x.GetValue<string>()==item613),"New RED evidence "+item613);
        c613["files"]!.AsArray().Add(JsonValue.Create(item613));
    }
    foreach(var cmd613 in commands613)
    {
        Need(!Objects(c613,"commands").Any(x=>x.GetValue<string>()==cmd613),"New RED command.");
        c613["commands"]!.AsArray().Add(JsonValue.Create(cmd613));
    }
    c613["readiness"]=readiness613;c613["refinement"]=refinement613;b613["plan_version"]="0.1.309";
    Exact(b613,Read("docs/planning/backlog.json"),"Canonical RED evidence and GREEN refinement only.");
    var p613=AtBaseline(pin613,".aura/workflow/plan/project.json");
    var nodes613=Objects(p613,"milestones").SelectMany(Walk).ToDictionary(x=>S(x,"id"),StringComparer.Ordinal);
    Need(S(nodes613["M13-W01-C03-T1-R"],"state")=="in-progress"&&S(nodes613["M13-W01-C03-T1-G"],"state")=="not-ready"&&
        S(nodes613["M13-W01-C03-T1-V"],"state")=="not-ready"&&S(nodes613["M13-W01-C04"],"state")=="not-ready","Native RED baseline.");
    nodes613["M13-W01-C03-T1-R"]["state"]="done";nodes613["M13-W01-C03-T1-G"]["state"]="ready";
    Exact(p613,Read(".aura/workflow/plan/project.json"),"Only native RED completion and GREEN readiness.");
    Console.WriteLine("MATH-RS613-RED-CLOSURE|legacyCases=18|acceptedGaps=9|historical=4|additionalExpectations=9|nativeRed=done|nativeGreen=ready|canonicalRed=in_progress|registryImplemented=false|normalizedAdmission=false|runtimeAdmission=false|publication=false|PASS");
    return;
}

if (args is ["--m13-semantic-registry-red-activation"])
{
    const string pin610="3a255de5d1ff0ddf019d02fc36ff2e526c54525c";

    var closed610=new[]{"M13-W01-C02","M13-W01-C02-T1","M13-W01-C02-T1-V"};
    var active610=new[]{"M13-W01-C03","M13-W01-C03-T1","M13-W01-C03-T1-R"};
    const string receipt610=".aura/workflow/reports/RS609/attempt-001.json";
    const string decision610="docs/planning/decisions/m13-semantic-registry-red-activation-rs610.md";
    const string command610="dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-semantic-registry-red-activation";
    const string c2read610="RS609 durable C02 closure reconciled: RED, GREEN, VERIFY, task and phase done. Attempt 001 succeeded after one pre-attempt correction; all 2,332 explicit gap/no-source witnesses and five semantic restrictions remain. IsComplete=false, semanticUseAuthorized=false and runtimeAdmission=false.";
    const string c3read610="RS610 activates native and canonical C03 RED with a source-pinned initial authority map. Independent descriptor fixtures and negative controls remain pending; no GREEN, new capability exposure, schema generation or runtime permission.";
    const string suffix610=" RS610 locates and pins existing composition descriptors, historical candidates, bindings, manifest, generator, frozen protocol and retained owner evidence. Next establish independent descriptor fixtures and observe missing Math-owned facts before selecting an additive implementation.";

    var report610=Read(receipt610);
    Exact(AtBaseline(pin610,receipt610),report610,"Immutable RS609 closure report.");
    Need(S(report610,"runId")=="RS609"&&S(report610,"outcome")=="succeeded"&&(int?)report610["attempt"]==1&&
        S(report610["executor"]!,"toolVersion")=="0.1.82"&&Objects(report610,"boundaryViolations").Count()==0&&
        (bool?)report610["correctionMode"]==false&&(int?)report610["priorInvocationFailures"]!["count"]==1&&
        (int?)report610["priorInvocationFailures"]!["preparationFailureCount"]==1&&
        (int?)report610["priorInvocationFailures"]!["allocatedAttemptFailureCount"]==0&&
        (bool?)report610["priorInvocationFailures"]!["firstPassSucceeded"]==false,"Exact RS609 success and pre-attempt correction.");
    var moves610=Objects(report610["progress"]!,"transitions").ToArray();
    Need(moves610.Length==6&&closed610.All(id=>moves610.Count(x=>S(x,"id")==id&&S(x,"beforeState")=="in-progress"&&S(x,"afterState")=="done"&&(bool?)x["completed"]==true)==1)&&
        active610.All(id=>moves610.Count(x=>S(x,"id")==id&&S(x,"beforeState")=="not-ready"&&S(x,"afterState")=="ready"&&(bool?)x["completed"]==false)==1),"Delivered C02 closure and C03 RED readiness.");
    var priorRequest610=AtBaseline(pin610,".workflow/runs/RS609/preparation-request.json");
    var declared610=Objects(priorRequest610,"validations").Select(x=>new JsonObject{["id"]=x["id"]!.DeepClone(),["classification"]=x["classification"]!.DeepClone(),["packs"]=x["packs"]!.DeepClone()}).ToArray();
    var rehearsed610=Objects(report610["preparationValidationEvidence"]!,"validations").ToArray();
    var observed610=Objects(report610["contribution"]!["observed"]!,"validations").ToArray();
    var proof610=Read(".workflow/runs/RS609/preparation-proof.json");
    Exact(AtBaseline(pin610,".workflow/runs/RS609/preparation-proof.json"),proof610,"Unchanged RS609 proof.");
    Need(declared610.Length==10&&declared610.All(x=>S(x,"classification")=="structural")&&
        rehearsed610.Length==10&&observed610.Length==10&&rehearsed610.Zip(declared610).All(x=>JsonNode.DeepEquals(x.First,x.Second))&&
        observed610.Zip(declared610).All(x=>JsonNode.DeepEquals(x.First,x.Second))&&Objects(report610,"validations").Count()==0&&
        (bool?)proof610["payloadCompiled"]==true&&(int?)proof610["rehearsedValidationCount"]==10,"Exact structural closure evidence.");
    var canonical610=AtBaseline(pin610,"docs/planning/backlog.json");
    Need(S(canonical610,"plan_version")=="0.1.307","Canonical baseline.");
    var nodes610=Canonical(canonical610).ToDictionary(x=>S(x,"id"),StringComparer.Ordinal);
    foreach(var id610 in closed610)
    {
        var node610=nodes610[id610];
        Need(S(node610,"status")=="in_progress"&&Objects(node610,"evidence").Count()==0,"Canonical closure baseline "+id610);
        node610["status"]="done";node610["evidence"]!.AsArray().Add(JsonValue.Create(receipt610));
    }
    foreach(var id610 in active610)
    {
        var node610=nodes610[id610];
        Need(S(node610,"status")=="planned"&&Objects(node610,"evidence").Count()==0,"Canonical RED baseline "+id610);
        node610["status"]="in_progress";
    }
    var c2610=nodes610[closed610[0]];var c3610=nodes610[active610[0]];
    foreach(var item610 in new[]{receipt610,decision610})
    {
        Need(File.Exists(item610)&&!Objects(c2610,"files").Any(x=>x.GetValue<string>()==item610),"New C02 evidence.");
        c2610["files"]!.AsArray().Add(JsonValue.Create(item610));
    }
    Need(!Objects(c3610,"files").Any(x=>x.GetValue<string>()==decision610)&&!Objects(c3610,"commands").Any(x=>x.GetValue<string>()==command610),"New RED authority.");
    c3610["files"]!.AsArray().Add(JsonValue.Create(decision610));c3610["commands"]!.AsArray().Add(JsonValue.Create(command610));
    c2610["readiness"]=c2read610;c3610["readiness"]=c3read610;c3610["refinement"]=S(c3610,"refinement")+suffix610;
    canonical610["plan_version"]="0.1.308";
    Exact(canonical610,Read("docs/planning/backlog.json"),"Exact C02 reconciliation and C03 RED activation.");
    var native610=AtBaseline(pin610,".aura/workflow/plan/project.json");
    var n610=Objects(native610,"milestones").SelectMany(Walk).ToDictionary(x=>S(x,"id"),StringComparer.Ordinal);
    foreach(var id610 in closed610)Need(S(n610[id610],"state")=="done","Native C02 closure.");
    foreach(var id610 in active610){Need(S(n610[id610],"state")=="ready","Native RED readiness.");n610[id610]["state"]="in-progress";}
    Need(S(n610["M13-W01-C04"],"state")=="not-ready","C04 remains not-ready.");
    Exact(native610,Read(".aura/workflow/plan/project.json"),"Only native C03 RED activation.");
    var authority610=File.ReadAllText(decision610);
    foreach(var path610 in new[]{".agents/skills/dw-tools-math/references/manifest.json","docs/discovery/agent-surface-candidates.json","docs/discovery/interop/decision-1.0.0-draft.1/conformance.json","docs/discovery/interop/decision-1.0.0-draft.1/manifest.schema.json","docs/discovery/qualification/GenerateM8DiscoveryManifest.cs","docs/discovery/qualification/m13-discovery-authority-observation-rs586.json","docs/discovery/qualification/m8-discovery-manifest.json","docs/discovery/qualification/m8-selected-clr-bindings.json","docs/engineering/m13-metadata-green-qualified-rs607.json","src/projects/dw.tools.math.composition/MathCapabilityCatalog.cs","src/projects/dw.tools.math.composition/OperationContracts.cs"})
    {
        Need(AtBaselineText(pin610,path610).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path610).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged semantic authority "+path610);
        Need(authority610.Contains(path610,StringComparison.Ordinal),"Initial authority map "+path610);
    }
    var manifest610=Read("docs/discovery/qualification/m8-discovery-manifest.json");
    Need(Objects(manifest610,"capabilities").Count()==4&&Objects(manifest610,"brokerCandidateIds").Count()==0&&
        Objects(manifest610,"capabilities").All(x=>S(x["execution"]!,"authorization")=="runtime-only"),"Historical admission unchanged.");
    var limits610=Read("docs/engineering/m13-metadata-green-qualified-rs607.json")["limits"]!;
    Need((int?)limits610["gapWitnesses"]==2332&&(int?)limits610["gapGroups"]==18&&(int?)limits610["brokerReady"]==0&&
        new[]{"completeInventory","semanticUseAuthorized","runtimeAdmission","downstreamDiscoveryAdmitted","publication"}.All(x=>(bool?)limits610[x]==false),"C02 restrictions unchanged.");
    Console.WriteLine("MATH-RS610-C03-RED-ACTIVATION|c02=done|c03Red=in-progress|sourceAuthorities=11|historicalBindings=4|brokerReady=0|descriptorFixtures=pending|semanticUseAuthorized=false|runtimeAdmission=false|publication=false|PASS");
    return;
}

if (args is ["--m13-api-inventory-closure"])
{
    const string pin609="f28e353937a8f5c275ac32ef68ec8868410c63a1";
    const string receiptPath609=".aura/workflow/reports/RS608/attempt-001.json";
    var receipt609=Read(receiptPath609);
    Exact(AtBaseline(pin609,receiptPath609),receipt609,"Unchanged RS608 receipt.");
    Need(S(receipt609,"runId")=="RS608"&&S(receipt609,"outcome")=="succeeded"&&(int?)receipt609["attempt"]==1&&
        S(receipt609["executor"]!,"toolVersion")=="0.1.82"&&(bool?)receipt609["priorInvocationFailures"]!["firstPassSucceeded"]==true&&
        (int?)receipt609["priorInvocationFailures"]!["count"]==0&&Objects(receipt609,"boundaryViolations").Count()==0,"Exact verification receipt.");
    var moves609=Objects(receipt609["progress"]!,"transitions").ToArray();
    Need(moves609.Length==1&&S(moves609[0],"id")=="M13-W01-C02-T1-V"&&S(moves609[0],"beforeState")=="ready"&&
        S(moves609[0],"afterState")=="in-progress"&&(bool?)moves609[0]["completed"]==false,"RS608 activation.");
    // Preparation evidence contains only structural rehearsals. The observed
    // contribution contains the full declared roster; actual focused results
    // are recorded separately in the report's validations array.
    var request609=AtBaseline(pin609,".workflow/runs/RS608/preparation-request.json");
    var declared609=Objects(request609,"validations").Select(x=>new JsonObject
    {
        ["id"]=x["id"]!.DeepClone(),["classification"]=x["classification"]!.DeepClone(),["packs"]=x["packs"]!.DeepClone()
    }).ToArray();
    var structural609=Objects(receipt609["preparationValidationEvidence"]!,"validations").ToArray();
    var observed609=Objects(receipt609["contribution"]!["observed"]!,"validations").ToArray();
    var expectedStructural609=declared609.Where(x=>S(x,"classification")=="structural").ToArray();
    var expectedFocused609=declared609.Where(x=>S(x,"classification")=="focused").ToArray();
    Need(declared609.Length==13&&expectedStructural609.Length==11&&expectedFocused609.Length==2&&
        structural609.Length==11&&observed609.Length==13&&
        structural609.Zip(expectedStructural609).All(x=>JsonNode.DeepEquals(x.First,x.Second))&&
        observed609.Zip(declared609).All(x=>JsonNode.DeepEquals(x.First,x.Second))&&
        structural609.Count(x=>S(x,"id")=="math-rs608-frozen-discovery-authority"&&S(x,"classification")=="structural")==1,
        "Structural preparation and complete observed validation rosters.");
    var focused609=Objects(receipt609,"validations").ToArray();
    Need(focused609.Length==2&&focused609.All(x=>(int?)x["ExitCode"]==0)&&
        focused609.Select(x=>S(x,"Id")).SequenceEqual(expectedFocused609.Select(x=>S(x,"id")),StringComparer.Ordinal),
        "Two exact successful focused validations.");
    string[] Output609(JsonNode r,string id)=>S(Objects(r,"validations").Single(x=>S(x,"Id")==id),"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).ToArray();
    var current609=Output609(receipt609,"math-rs608-independent-current-projection");
    var binding609=Output609(receipt609,"math-rs608-selected-binding-impact");
    Need(current609.Count(x=>x=="MATH-RS606-CURRENT-PROJECTION-VERIFICATION|assemblies=13|policies=2|inventoriesExact=26|previousAccountingParity=26|physicalIdentitiesDifferent=26|rowsPerPolicy=20405|gapWitnesses=2332|gapGroups=18|semanticPolicies=5|sourceInputs=304|bytes=28023409|sha256=79524580db006fb9069438d8db28b0813f7a7744e2e1e365c2911339cd3c8fd3|provenance=exact|missing=refused|duplicate=refused|order=refused|digestDrift=refused|inventoryOmission=refused|semanticEscalation=refused|isComplete=false|semanticUseAuthorized=false|runtimeAdmission=false|publication=false|PASS")==1&&
        new[]{"MATH-RS606-SEMANTIC-RESTRICTION|category=accessor-compatibility|reason=accessor-type-encoding-not-qualified|perPolicy=537|semanticUseAuthorized=false|PASS","MATH-RS606-SEMANTIC-RESTRICTION|category=nullable-member|reason=nullable-generic-value-type-shape|perPolicy=104|semanticUseAuthorized=false|PASS","MATH-RS606-SEMANTIC-RESTRICTION|category=nullable-slot|reason=nullable-generic-value-type-shape|perPolicy=378|semanticUseAuthorized=false|PASS","MATH-RS606-SEMANTIC-RESTRICTION|category=nullable-slot-no-source|reason=nullable-source-absent|perPolicy=20|semanticUseAuthorized=false|PASS","MATH-RS606-SEMANTIC-RESTRICTION|category=physical-attribute|reason=attribute-owner-unsupported|perPolicy=127|semanticUseAuthorized=false|PASS"}.All(m=>current609.Count(x=>x==m)==1)&&
        current609.Count(x=>x.StartsWith("MATH-RS606-SEMANTIC-RESTRICTION|",StringComparison.Ordinal))==5,"Current independent acceptance and restrictions.");
    Need(binding609.Count(x=>x=="MATH-RS599-SELECTED-IMPACT|capabilities=4|policies=2|bindings=8|nameDrifts=2|wrongShape=refused|duplicate=refused|directGapWitnesses=0|immediateDtoRootGapWitnesses=18|examinedAssemblyGapWitnesses=96|allGapWitnesses=2332|reportSha256=b4d2c37c60e922ee372ab99821b8888459260ef18aff0f8744b958f23d5605ff|workspace=build/artifacts/m13-rs599-binding-impact-b539c382bbea|transitiveDtoGraphQualified=false|runtimeBindingQualified=false|completeInventory=false|publication=false|PASS")==1,"Selected binding impact.");
    var previous609=Read(".aura/workflow/reports/RS599/attempt-001.json");
    var oldBinding609=Output609(previous609,"math-rs599-selected-binding-impact").Where(x=>x.StartsWith("MATH-RS599-BINDING|",StringComparison.Ordinal)).ToArray();
    var rows609=binding609.Where(x=>x.StartsWith("MATH-RS599-BINDING|",StringComparison.Ordinal)).ToArray();
    Need(rows609.Length==8&&rows609.SequenceEqual(oldBinding609,StringComparer.Ordinal),"Eight unchanged selected binding rows.");
    var frontier609=Read("docs/engineering/m13-metadata-green-frontier-rs600.json");
    var green609=Read("docs/engineering/m13-metadata-green-qualified-rs607.json");
    Exact(frontier609["producer"],green609["provider"],"Exact owner provider.");
    Exact(frontier609["gapReview"]!["semanticPolicies"],green609["semanticPolicies"],"Five explicit semantic restrictions.");
    var limits609=green609["limits"]!;
    Need((int?)limits609["gapWitnesses"]==2332&&(int?)limits609["gapGroups"]==18&&(int?)limits609["brokerReady"]==0&&
        new[]{"completeInventory","semanticUseAuthorized","runtimeAdmission","downstreamDiscoveryAdmitted","publication"}.All(x=>(bool?)limits609[x]==false),"No escalation.");
    foreach(var path609 in new[]{"docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json","docs/discovery/qualification/m8-selected-clr-bindings.json","docs/discovery/agent-surface-candidates.json","src/projects/dw.tools.math.composition/MathCapabilityCatalog.cs","docs/engineering/m13-metadata-green-frontier-rs600.json","docs/engineering/m13-metadata-green-qualified-rs607.json","docs/engineering/m13-metadata-red-frontier-rs593.json"})
        Need(AtBaselineText(pin609,path609).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path609).Replace("\r\n","\n",StringComparison.Ordinal),"Preserved authority "+path609);
    foreach(var path609 in new[]{"docs/engineering/m12-nuget-metadata-provider-evidence-rs438.json","docs/engineering/m12-evaluated-project-evidence-rs439.json","docs/engineering/m12-pinned-assembly-evidence-rs440.json","docs/engineering/m12-bounded-declaration-evidence-rs441.json","docs/engineering/m12-inventory-frontier-rs443.json"})
        Need(AtBaselineText("2cbd12d09ec2c3c0f8c540b884662f2ac560b83d",path609).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path609).Replace("\r\n","\n",StringComparison.Ordinal),"Preserved M12 authority "+path609);
    var b609=AtBaseline(pin609,"docs/planning/backlog.json");
    Need(S(b609,"plan_version")=="0.1.306","Canonical baseline.");
    var c2609=Canonical(b609).Single(x=>S(x,"id")=="M13-W01-C02");
    var c3609=Canonical(b609).Single(x=>S(x,"id")=="M13-W01-C03");
    var v609=Canonical(b609).Single(x=>S(x,"id")=="M13-W01-C02-T1-V");
    Need(S(c2609,"status")=="in_progress"&&S(c3609,"status")=="planned"&&S(v609,"status")=="in_progress"&&Objects(v609,"evidence").Count()==0,"Canonical lifecycle baseline.");
    foreach(var a609 in new[]{"docs/planning/decisions/m13-api-inventory-closure-rs609.md",".aura/workflow/reports/RS608/attempt-001.json"})
    {
        Need(File.Exists(a609)&&!Objects(c2609,"files").Any(x=>x.GetValue<string>()==a609),"New C02 evidence.");
        c2609["files"]!.AsArray().Add(JsonValue.Create(a609));
    }
    foreach(var a609 in new[]{"docs/planning/decisions/m13-api-inventory-closure-rs609.md"})
    {
        Need(File.Exists(a609)&&!Objects(c3609,"files").Any(x=>x.GetValue<string>()==a609),"New C03 authority.");
        c3609["files"]!.AsArray().Add(JsonValue.Create(a609));
    }
    Need(!Objects(c2609,"commands").Any(x=>x.GetValue<string>()=="dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-api-inventory-closure"),"New command.");
    c2609["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-api-inventory-closure"));
    c2609["readiness"]="RS608 durably passed final independent C02 classification verification, preserving the four historical bindings, all 2,332 explicit gap/no-source witnesses and five restrictions. RS609 targets native VERIFY, task and C02 closure with C03 RED readiness. Canonical C02 closure awaits durable delivery. Full semantic completeness, new capability exposure and runtime admission remain false.";
    c2609["refinement"]="Retain the qualified exact shared metadata-only reader and Math build-time bounded projection on the selected 13 assemblies and both fixture scopes. The independent classification acceptance includes every selected declaration and ledger row, exact source/package/dependency/binary provenance, deterministic ordering, negative and drift controls, explicit unsupported facts and preserved historical evidence. IsComplete=false, semanticUseAuthorized=false and runtimeAdmission=false; 2,332 gap/no-source witnesses remain explicit, with no inferred setter compatibility, nullability, attribute semantics, DTO reconstruction or runtime override binding. Preserve four historical IDs/fingerprints and Encode node/root drift; C03 owns explicit opt-in semantic registry, C04 owns independent typed schema/binding. Further generic provider gaps belong to the shared owner. No competing parser, production dependency, sibling writes or publication.";
    c3609["readiness"]="C03 remains canonically planned until durable C02 closure is reconciled. Native C03/task/RED readiness targets a reuse-first observation of existing semantic authorities and an independent negative contract for explicit opt-in registry classification; no new exposure or runtime permission.";
    c3609["refinement"]="First RED slice: inspect MathCapabilityCatalog and its operation descriptor types, the existing M8 candidate classification seed, selected CLR bindings, manifest generator, frozen protocol/schema and retained neutral Discovery owner contracts before selecting any new attributes. Map existing fields, stable IDs, units/domains, numerical assumptions, precision, effects, budgets, refusal/cancellation, versions, evidence and resource references to the C03 obligations; distinguish reusable owner contracts from Math-owned semantic gaps. Establish independent positive and negative descriptor fixtures for duplicate/conflicting IDs, ambiguous overloads, missing required facts, dangling resources, documented-only/excluded/pending dispositions and permission escalation. Use the qualified C02 inventory only as declaration evidence, never automatic capability admission. Preserve the four historical IDs/fingerprints and their historical-only admission; no generated schemas, arbitrary invocation or BrokerReady in C03. Refine exact source/test paths and local command before RED execution; no sibling mutation, production dependency or publication.";
    b609["plan_version"]="0.1.307";
    Exact(b609,Read("docs/planning/backlog.json"),"Canonical evidence/refinement delta only; original acceptance preserved.");
    var p609=AtBaseline(pin609,".aura/workflow/plan/project.json");
    var n609=Objects(p609,"milestones").SelectMany(Walk).ToDictionary(x=>S(x,"id"),StringComparer.Ordinal);
    foreach(var id609 in new[]{"M13-W01-C02-T1-V","M13-W01-C02-T1","M13-W01-C02"})
    {
        Need(S(n609[id609],"state")=="in-progress","Native closure baseline "+id609);
        n609[id609]["state"]="done";
    }
    foreach(var id609 in new[]{"M13-W01-C03","M13-W01-C03-T1","M13-W01-C03-T1-R"})
    {
        Need(S(n609[id609],"state")=="not-ready","Native C03 baseline "+id609);
        n609[id609]["state"]="ready";
    }
    Exact(p609,Read(".aura/workflow/plan/project.json"),"Only C02 completion and C03 RED readiness.");
    Console.WriteLine("MATH-RS609-C02-CLOSURE|classification=qualified|observations=26|gapWitnesses=2332|semanticPolicies=5|historicalBindings=4|nativeC02=done|nativeC03Red=ready|canonicalC02=in_progress|fullInventory=false|semanticUseAuthorized=false|runtimeAdmission=false|publication=false|PASS");
    return;
}

if (args is ["--m13-api-inventory-verification-activation"])
{
    const string pin608="82041cb1e30fc14ef9f3db94118648359d7fe656";
    const string receiptPath608=".aura/workflow/reports/RS607/attempt-001.json";
    var receipt608=Read(receiptPath608);
    Exact(AtBaseline(pin608,receiptPath608),receipt608,"Unchanged RS607 receipt.");
    Need(S(receipt608,"runId")=="RS607"&&S(receipt608,"outcome")=="succeeded"&&(int?)receipt608["attempt"]==1&&
        S(receipt608["executor"]!,"toolVersion")=="0.1.82"&&
        (bool?)receipt608["priorInvocationFailures"]!["firstPassSucceeded"]==true&&
        (int?)receipt608["priorInvocationFailures"]!["count"]==0&&Objects(receipt608,"boundaryViolations").Count()==0,"Exact GREEN closure receipt.");
    var moves608=Objects(receipt608["progress"]!,"transitions").ToArray();
    Need(moves608.Length==2,"RS607 transition roster.");
    var gmove608=moves608.Single(x=>S(x,"id")=="M13-W01-C02-T1-G");
    var vmove608=moves608.Single(x=>S(x,"id")=="M13-W01-C02-T1-V");
    Need(S(gmove608,"beforeState")=="in-progress"&&S(gmove608,"afterState")=="done"&&(bool?)gmove608["completed"]==true&&
        S(vmove608,"beforeState")=="not-ready"&&S(vmove608,"afterState")=="ready"&&(bool?)vmove608["completed"]==false,"Delivered GREEN and VERIFY states.");
    var receiptChecks608=Objects(receipt608["preparationValidationEvidence"]!,"validations").ToArray();
    Need(receiptChecks608.Length==10&&receiptChecks608.Count(x=>S(x,"id")=="math-rs607-m13-api-inventory-green-closure")==1,"RS607 structural validation roster.");
    var ledger608=Read("docs/engineering/m13-metadata-green-qualified-rs607.json");
    var frontier608=Read("docs/engineering/m13-metadata-green-frontier-rs600.json");
    Exact(frontier608["producer"],ledger608["provider"],"Exact owner provider.");
    Exact(frontier608["gapReview"]!["semanticPolicies"],ledger608["semanticPolicies"],"Five explicit semantic restrictions.");
    var limits608=ledger608["limits"]!;
    Need((int?)limits608["gapWitnesses"]==2332&&(int?)limits608["gapGroups"]==18&&(int?)limits608["brokerReady"]==0&&
        new[]{"completeInventory","semanticUseAuthorized","runtimeAdmission","downstreamDiscoveryAdmitted","publication"}.All(x=>(bool?)limits608[x]==false),"No escalation.");
    foreach(var path608 in new[]{"docs/engineering/m12-nuget-metadata-provider-evidence-rs438.json","docs/engineering/m12-evaluated-project-evidence-rs439.json","docs/engineering/m12-pinned-assembly-evidence-rs440.json","docs/engineering/m12-bounded-declaration-evidence-rs441.json","docs/engineering/m12-inventory-frontier-rs443.json"})
        Need(AtBaselineText("2cbd12d09ec2c3c0f8c540b884662f2ac560b83d",path608).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path608).Replace("\r\n","\n",StringComparison.Ordinal),"Preserved M12 authority "+path608);
    foreach(var path608 in new[]{"docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json","docs/discovery/qualification/m8-selected-clr-bindings.json","docs/discovery/agent-surface-candidates.json","docs/engineering/m13-metadata-green-frontier-rs600.json","docs/engineering/m13-metadata-green-qualified-rs607.json","docs/engineering/m13-metadata-red-frontier-rs593.json"})
        Need(AtBaselineText(pin608,path608).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path608).Replace("\r\n","\n",StringComparison.Ordinal),"Preserved authority "+path608);
    var b608=AtBaseline(pin608,"docs/planning/backlog.json");
    Need(S(b608,"plan_version")=="0.1.305","Canonical baseline.");
    var c608=Canonical(b608).Single(x=>S(x,"id")=="M13-W01-C02");
    var g608=Canonical(b608).Single(x=>S(x,"id")=="M13-W01-C02-T1-G");
    var v608=Canonical(b608).Single(x=>S(x,"id")=="M13-W01-C02-T1-V");
    Need(S(g608,"status")=="in_progress"&&S(v608,"status")=="planned"&&Objects(g608,"evidence").Count()==0&&Objects(v608,"evidence").Count()==0,"Canonical lifecycle baseline.");
    g608["status"]="done";g608["evidence"]!.AsArray().Add(JsonValue.Create(receiptPath608));v608["status"]="in_progress";
    foreach(var a608 in new[]{"docs/planning/decisions/m13-api-inventory-verification-activation-rs608.md",".aura/workflow/reports/RS607/attempt-001.json"})
    {
        Need(File.Exists(a608)&&!Objects(c608,"files").Any(x=>x.GetValue<string>()==a608),"New evidence.");
        c608["files"]!.AsArray().Add(JsonValue.Create(a608));
    }
    foreach(var cmd608 in new[]{"dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-api-inventory-verification-activation","dotnet run --file docs/discovery/qualification/VerifyM13DiscoveryAuthority.cs -- --check"})
    {
        Need(!Objects(c608,"commands").Any(x=>x.GetValue<string>()==cmd608),"New command.");
        c608["commands"]!.AsArray().Add(JsonValue.Create(cmd608));
    }
    c608["readiness"]="RED and GREEN done; VERIFY in progress. RS608 reconciles delivered RS607 and targets final bounded C02 acceptance using the existing independent current projection and selected-binding verifiers, retained fixture and owner evidence, and frozen Discovery authority. C02 completion awaits durable verification; no semantic/runtime admission.";
    c608["refinement"]="Preserve the unchanged C02 deliverable and classification acceptance, exact shared package-only reader, bounded build-time aggregate, all RS438–RS607 evidence and separate physical identities. VERIFY must account for the two visibility policies, selected declaration roster, event/accessor, generic, nested, inheritance/override/interface, forwarder, signature, default and nullable fixture categories, refusal and drift controls, fresh production roster and all 2,332 explicit gap/no-source witnesses. Preserve four historical IDs/fingerprints and Encode node/root drift; no typed DTO or new capability admission, IsComplete=false, semanticUseAuthorized=false, runtimeAdmission=false. C03 owns explicit opt-in semantic registry, C04 owns independent typed DTO and invocation qualification. No production dependency, competing parser, sibling mutation or publication.";
    b608["plan_version"]="0.1.306";
    Exact(b608,Read("docs/planning/backlog.json"),"Canonical lifecycle and evidence delta; C02 acceptance unchanged.");
    var p608=AtBaseline(pin608,".aura/workflow/plan/project.json");
    var n608=Objects(p608,"milestones").SelectMany(Walk).ToArray();
    var gn608=n608.Single(x=>S(x,"id")=="M13-W01-C02-T1-G");
    var vn608=n608.Single(x=>S(x,"id")=="M13-W01-C02-T1-V");
    Need(S(gn608,"state")=="done"&&S(vn608,"state")=="ready","Native activation baseline.");
    vn608["state"]="in-progress";
    Exact(p608,Read(".aura/workflow/plan/project.json"),"Only native VERIFY activation.");
    Console.WriteLine("MATH-RS608-VERIFY-ACTIVATION|green=done|verify=in-progress|historicalEvidence=5|provider=exact|semanticPolicies=5|fullInventory=false|runtimeAdmission=false|publication=false|PASS");
    return;
}

if (args is ["--m13-api-inventory-green-closure"])
{
    const string pin607="2ca735c054744660ecd14d13330b3e5df527c064";
    var ledger607=Read("docs/engineering/m13-metadata-green-qualified-rs607.json");
    Need(S(ledger607,"kind")=="m13-c02-bounded-green-qualified-evidence" &&
        S(ledger607,"sourceCommit")=="6a7b3251e3b22eee00008ff6f633daab5cca6c31","GREEN evidence scope.");
    var frontier607=Read("docs/engineering/m13-metadata-green-frontier-rs600.json");
    Exact(frontier607["producer"],ledger607["provider"],"Exact shared provider.");
    Exact(frontier607["gapReview"]!["semanticPolicies"],ledger607["semanticPolicies"],"Five explicit semantic restrictions.");
    var receipts607=Objects(ledger607,"receipts").ToArray();
    Need(receipts607.Select(x=>S(x,"runId")).SequenceEqual(new[]{"RS601","RS602","RS603","RS604","RS605","RS606"}),"Exact GREEN receipt roster.");
    foreach(var item607 in receipts607)
    {
        var id607=S(item607,"runId");
        var path607=S(item607,"path");
        Need(path607==".aura/workflow/reports/"+id607+"/attempt-001.json","Receipt path.");
        var receipt607=Read(path607);
        Exact(AtBaseline(pin607,path607),receipt607,"Unchanged durable receipt "+id607);
        Need(S(receipt607,"runId")==id607&&S(receipt607,"outcome")=="succeeded"&&(int?)receipt607["attempt"]==1&&
            S(receipt607["executor"]!,"toolVersion")=="0.1.82"&&
            (bool?)receipt607["priorInvocationFailures"]!["firstPassSucceeded"]==true&&
            (int?)receipt607["priorInvocationFailures"]!["count"]==0&&Objects(receipt607,"boundaryViolations").Count()==0,"Exact first-pass receipt "+id607);
        var actual607=Objects(receipt607,"validations").ToArray();
        var expected607=Objects(item607,"validations").ToArray();
        Need(actual607.Length==expected607.Length&&actual607.Length==(id607=="RS603"?2:1)&&actual607.All(x=>(int?)x["ExitCode"]==0),"Focused validation roster "+id607);
        foreach(var val607 in expected607)
        {
            var actualVal607=actual607.Single(x=>S(x,"Id")==S(val607,"id"));
            var output607=S(actualVal607,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).ToArray();
            var markers607=Objects(val607,"markers").Select(x=>x.GetValue<string>()).ToArray();
            Need(markers607.Length>0&&markers607.Distinct(StringComparer.Ordinal).Count()==markers607.Length&&
                markers607.All(x=>output607.Count(y=>y==x)==1),"Exact validation markers "+id607);
        }
    }
    var final607=Objects(receipts607.Last(),"validations").Single();
    Need(Objects(final607,"markers").Any(x=>x.GetValue<string>()=="MATH-RS606-CURRENT-PROJECTION-VERIFICATION|assemblies=13|policies=2|inventoriesExact=26|previousAccountingParity=26|physicalIdentitiesDifferent=26|rowsPerPolicy=20405|gapWitnesses=2332|gapGroups=18|semanticPolicies=5|sourceInputs=304|bytes=28023409|sha256=79524580db006fb9069438d8db28b0813f7a7744e2e1e365c2911339cd3c8fd3|provenance=exact|missing=refused|duplicate=refused|order=refused|digestDrift=refused|inventoryOmission=refused|semanticEscalation=refused|isComplete=false|semanticUseAuthorized=false|runtimeAdmission=false|publication=false|PASS"),"Independent current acceptance.");
    var limits607=ledger607["limits"]!;
    Need((int?)limits607["gapWitnesses"]==2332&&(int?)limits607["gapGroups"]==18&&(int?)limits607["brokerReady"]==0&&
        new[]{"completeInventory","semanticUseAuthorized","runtimeAdmission","downstreamDiscoveryAdmitted","publication"}.All(x=>(bool?)limits607[x]==false),"No escalation.");
    var projection607=ledger607["currentProjection"]!;
    Need((int?)projection607["assemblies"]==13&&(int?)projection607["policies"]==2&&(int?)projection607["observations"]==26&&
        (int?)projection607["rowsPerPolicy"]==20405&&(int?)projection607["bytes"]==28023409&&
        S(projection607,"sha256")=="79524580db006fb9069438d8db28b0813f7a7744e2e1e365c2911339cd3c8fd3","Current projection identity.");
    Need((int?)ledger607["fixtureProjection"]!["assemblies"]==3&&(int?)ledger607["fixtureProjection"]!["observations"]==6,"Fixture scope.");
    var b607=AtBaseline(pin607,"docs/planning/backlog.json");
    Need(S(b607,"plan_version")=="0.1.304","Canonical baseline.");
    var c607=Canonical(b607).Single(x=>S(x,"id")=="M13-W01-C02");
    var g607=Canonical(b607).Single(x=>S(x,"id")=="M13-W01-C02-T1-G");
    var verify607=Canonical(b607).Single(x=>S(x,"id")=="M13-W01-C02-T1-V");
    Need(S(g607,"status")=="in_progress"&&S(verify607,"status")=="planned"&&Objects(g607,"evidence").Count()==0,"Canonical lifecycle baseline.");
    foreach(var a607 in new[]{".aura/workflow/reports/RS601/attempt-001.json",".aura/workflow/reports/RS602/attempt-001.json",".aura/workflow/reports/RS603/attempt-001.json",".aura/workflow/reports/RS604/attempt-001.json",".aura/workflow/reports/RS605/attempt-001.json",".aura/workflow/reports/RS606/attempt-001.json","docs/engineering/fixtures/M13FixtureInventoryProjection.cs","docs/planning/decisions/m13-api-inventory-retained-verification-rs602.md","docs/planning/decisions/m13-api-inventory-fixture-qualification-rs603.md","docs/planning/decisions/m13-api-inventory-current-roster-rs604.md","docs/planning/decisions/m13-api-inventory-current-projection-rs605.md","docs/planning/decisions/m13-api-inventory-current-verification-rs606.md","docs/engineering/m13-metadata-green-qualified-rs607.json","docs/planning/decisions/m13-api-inventory-green-closure-rs607.md"})
    {
        Need(File.Exists(a607)&&!Objects(c607,"files").Any(x=>x.GetValue<string>()==a607),"New evidence.");
        c607["files"]!.AsArray().Add(JsonValue.Create(a607));
    }
    foreach(var cmd607 in new[]{"dotnet run --file docs/engineering/VerifyM12RetainedDeclarationEvidence.cs -- --m13-retained-projection","dotnet run --file docs/engineering/ProbeM12NuGetMetadataProvider.cs -- --m13-green-fixture-accounting","dotnet run --file docs/engineering/ProbeM12NuGetMetadataProvider.cs -- --m13-green-fixture-signatures","dotnet run --file docs/engineering/ProbeM12PinnedAssemblies.cs -- --m13-current-green","dotnet run --file docs/engineering/ProbeM12NuGetMetadataProvider.cs -- --m13-current-green-projection","dotnet run --file docs/engineering/VerifyM12RetainedDeclarationEvidence.cs -- --m13-current-projection-verification","dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-api-inventory-green-closure"})
    {
        Need(!Objects(c607,"commands").Any(x=>x.GetValue<string>()==cmd607),"New command.");
        c607["commands"]!.AsArray().Add(JsonValue.Create(cmd607));
    }
    c607["readiness"]="RS601–RS606 durably qualify the reusable bounded inventory projection, both fixture scopes, refreshed current production roster and independent current and historical accounting verification with five explicit restrictions. RS607 targets native GREEN completion and VERIFY readiness; canonical lifecycle reconciliation follows durable delivery. Full C02 acceptance, semantic/runtime and downstream admission remain pending.";
    c607["refinement"]="Preserve full C02 acceptance and historical RS438–RS443/RS590–RS606 evidence. Retain the exact shared package-only reader and Math-owned bounded aggregate with deterministic order and full selected declaration and physical-row accounting; current source/binary/dependency witnesses and both fixture scopes are independently qualified. The 2,332 gap/no-source witnesses across 18 groups and five explicit semantic restrictions remain unknown or unsupported for relevant use; IsComplete=false, no automatic capability exposure or typed schema/runtime admission. VERIFY must independently establish the full stated classification acceptance and preserve the four frozen historical IDs/fingerprints, Encode node/root drift, and C03/C04 semantic/DTO boundaries. No competing parser, production dependency, sibling writes or package publication.";
    b607["plan_version"]="0.1.305";
    Exact(b607,Read("docs/planning/backlog.json"),"Canonical evidence delta only; full acceptance preserved.");
    var p607=AtBaseline(pin607,".aura/workflow/plan/project.json");
    var n607=Objects(p607,"milestones").SelectMany(Walk).ToArray();
    var gn607=n607.Single(x=>S(x,"id")=="M13-W01-C02-T1-G");
    var vn607=n607.Single(x=>S(x,"id")=="M13-W01-C02-T1-V");
    Need(S(gn607,"state")=="in-progress"&&S(vn607,"state")=="not-ready","Native closure baseline.");
    gn607["state"]="done";vn607["state"]="ready";
    Exact(p607,Read(".aura/workflow/plan/project.json"),"Only native GREEN completion and VERIFY readiness.");
    foreach(var path607 in new[]{"docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json","docs/discovery/qualification/m8-selected-clr-bindings.json","docs/discovery/agent-surface-candidates.json","docs/engineering/m13-metadata-green-frontier-rs600.json"})
        Need(AtBaselineText(pin607,path607).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path607).Replace("\r\n","\n",StringComparison.Ordinal),"Preserved authority "+path607);
    Console.WriteLine("MATH-RS607-GREEN-CLOSURE|receipts=6|assemblies=13|observations=26|fixtureObservations=6|gapWitnesses=2332|semanticPolicies=5|nativeGreen=done|nativeVerify=ready|canonicalGreen=in_progress|fullInventory=false|runtimeAdmission=false|publication=false|PASS");
    return;
}

if (args is ["--m13-api-inventory-green-activation"])
{
    const string pin601="ffd25b84d1d917c8648fc7a6846797d3628f8a84";
    var receipt601=Read(".aura/workflow/reports/RS600/attempt-001.json");
    Need(S(receipt601,"runId")=="RS600" && S(receipt601,"outcome")=="succeeded" &&
        (int?)receipt601["attempt"]==1 && S(receipt601["executor"]!,"toolVersion")=="0.1.82" &&
        (bool?)receipt601["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        Objects(receipt601,"boundaryViolations").Count()==0,"RS600 exact successful receipt.");
    var moves601=Objects(receipt601["progress"]!,"transitions").ToArray();
    Need(moves601.Length==1 && S(moves601[0],"id")=="M13-W01-C02-T1-G" &&
        S(moves601[0],"beforeState")=="not-ready" && S(moves601[0],"afterState")=="ready","RS600 readiness transition.");
    var b601=AtBaseline(pin601,"docs/planning/backlog.json");
    Need(S(b601,"plan_version")=="0.1.303","RS601 canonical baseline.");
    var c601=Canonical(b601).Single(x=>S(x,"id")=="M13-W01-C02");
    var g601=Canonical(b601).Single(x=>S(x,"id")=="M13-W01-C02-T1-G");
    Need(S(g601,"status")=="planned" && Objects(g601,"evidence").Count()==0,"GREEN baseline.");
    g601["status"]="in_progress";
    foreach(var a601 in new[]{"docs/engineering/M13BuildTimeInventoryProjection.cs","docs/planning/decisions/m13-api-inventory-projection-rs601.md",".aura/workflow/reports/RS600/attempt-001.json"})
    {
        Need(File.Exists(a601) && !Objects(c601,"files").Any(x=>x.GetValue<string>()==a601),"New evidence.");
        c601["files"]!.AsArray().Add(JsonValue.Create(a601));
    }
    foreach(var cmd601 in new[]{"dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-api-inventory-green-activation","dotnet run --file docs/engineering/ProbeM12NuGetMetadataProvider.cs -- --m13-green-projection"})
    {
        Need(!Objects(c601,"commands").Any(x=>x.GetValue<string>()==cmd601),"New command.");
        c601["commands"]!.AsArray().Add(JsonValue.Create(cmd601));
    }
    c601["readiness"]="RS600 durably readied native GREEN; RS601 reconciles canonical lifecycle and activates native GREEN. First bounded reusable projection and negative controls await the focused RS601 result; VERIFY remains not-ready and no semantic or runtime admission is implied.";
    c601["refinement"]="Preserve full C02 acceptance and RS438–RS443/RS590–RS600 evidence. Reuse the exact shared provider and independent RS596–RS599 witnesses; start with the typed Math build-time projection of the retained 13 assemblies under both visibility policies. Preserve the full accounting inventory, exact source/package/assembly/dependency identity, explicit unsupported facts and scoped keys; refuse missing, duplicate, contradictory and hard-refused inputs, and prove deterministic aggregate bytes. Semantic use is false globally until the relevant qualification. Later GREEN work must reconcile the full projection independently, qualify current roster/fixtures and review downstream eligibility without a competing parser, production dependency, sibling writes or package publication.";
    b601["plan_version"]="0.1.304";
    Exact(b601,Read("docs/planning/backlog.json"),"Only canonical GREEN activation and bounded evidence delta.");
    var p601=AtBaseline(pin601,".aura/workflow/plan/project.json");
    var n601=Objects(p601,"milestones").SelectMany(Walk).ToArray();
    var gn601=n601.Single(x=>S(x,"id")=="M13-W01-C02-T1-G");
    Need(S(gn601,"state")=="ready" && S(n601.Single(x=>S(x,"id")=="M13-W01-C02-T1-V"),"state")=="not-ready","Native readiness.");
    gn601["state"]="in-progress";
    Exact(p601,Read(".aura/workflow/plan/project.json"),"Only native GREEN activation.");
    foreach(var path601 in new[]{"docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json","docs/discovery/qualification/m8-selected-clr-bindings.json","docs/discovery/agent-surface-candidates.json","docs/engineering/m13-metadata-green-frontier-rs600.json"})
        Need(AtBaselineText(pin601,path601).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path601).Replace("\r\n","\n",StringComparison.Ordinal),"Preserved authority "+path601);
    Console.WriteLine("MATH-RS601-GREEN-ACTIVATION|nativeGreen=in-progress|canonicalGreen=in_progress|verify=not-ready|fullInventory=false|publication=false|PASS");
    return;
}

if (args is ["--m13-api-introspection-green-readiness"])
{
    const string pin600="f1236d610630136dfebe06ddde0e4e1b36cc8426";
    var ledger600=Read("docs/engineering/m13-metadata-green-frontier-rs600.json");
    Need(S(ledger600,"kind")=="m13-bounded-metadata-green-readiness" &&
        S(ledger600,"sourcePin")=="38636fae61098a32e1862995615dc3b8b4aca561" &&
        (bool?)ledger600["admission"]!["completeInventory"]==false &&
        (bool?)ledger600["admission"]!["downstreamDiscoveryAdmitted"]==false &&
        (int?)ledger600["admission"]!["brokerReady"]==0 &&
        (bool?)ledger600["admission"]!["publication"]==false,"Bounded admission.");
    var receipts600=Objects(ledger600,"receipts").ToArray();
    Need(receipts600.Select(x=>S(x,"run")).SequenceEqual(new[]{"RS595","RS596","RS597","RS598","RS599"},StringComparer.Ordinal),"Delivered receipt roster.");
    foreach(var item600 in receipts600)
    {
        var path600=S(item600,"path");
        var report600=Read(path600);
        Exact(AtBaseline(pin600,path600),report600,"Immutable receipt "+path600);
        Exact(AtBaseline(S(item600,"resultCommit"),path600),report600,"Exact result receipt "+path600);
        Need(S(report600,"runId")==S(item600,"run") && S(report600,"outcome")=="succeeded" &&
            (int?)report600["attempt"]==1 && S(report600["executor"]!,"toolVersion")=="0.1.82" &&
            (int?)report600["priorInvocationFailures"]!["count"]==0 &&
            (bool?)report600["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
            report600["boundaryViolations"]!.AsArray().Count==0,"First-pass lineage.");
        foreach(var validation600 in Objects(item600,"validations"))
        {
            var actual600=Objects(report600,"validations").Single(x=>S(x,"Id")==S(validation600,"id"));
            Need((int?)actual600["ExitCode"]==0,"Focused validation.");
            var lines600=S(actual600,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).ToArray();
            foreach(var marker600 in Objects(validation600,"markers"))
            {
                var line600=marker600.GetValue<string>();
                Need(line600.EndsWith("PASS",StringComparison.Ordinal) && lines600.Count(x=>x==line600)==1,"Exact durable marker.");
            }
        }
    }
    var provider600=ledger600["producer"]!;
    Need(S(provider600,"request")=="MATH-XR-008" && S(provider600,"version")=="20260.20261203.1001" &&
        S(provider600,"archiveSha256")=="fac0b73151e55cbd8fbdbaa72a2fef16fb189bf23fa18d553141b950540b3db7" &&
        S(provider600,"dllSha256")=="4050d684a8f3691af76c11da544bfbae7e83dfe54ac3e4a6dd72d61187b9fffe" &&
        S(provider600,"lockSha256")=="84f0b577fee5292626e61ff5f800d986747bb1a919a36bb16ac7c788edd4be81","Exact provider.");
    var roster600=ledger600["roster"]!;
    Need((int?)roster600["projects"]==24 && (int?)roster600["compileInputs"]==249 && (int?)roster600["selectedBuildInputs"]==304 &&
        (int?)roster600["productionAssemblies"]==13 && (int?)roster600["observations"]==26 && (int?)roster600["hardRefusals"]==0,"Actual roster.");
    var totals600=Objects(roster600,"totals").ToArray();
    Need(totals600.Length==2 && totals600.All(x=>(int?)x["types"]==302 && (int?)x["fields"]==777 &&
        (int?)x["physicalRows"]==20405 && (int?)x["events"]==0) &&
        (int?)totals600.Single(x=>S(x,"policy")=="PublicOnly")["methods"]==2537 &&
        (int?)totals600.Single(x=>S(x,"policy")=="PublicOnly")["properties"]==749 &&
        (int?)totals600.Single(x=>S(x,"policy")=="PublicAndProtected")["methods"]==2566 &&
        (int?)totals600.Single(x=>S(x,"policy")=="PublicAndProtected")["properties"]==761,"Declaration totals.");
    var gap600=ledger600["gapReview"]!;
    var groups600=Objects(gap600,"groups").ToArray();
    Need(groups600.Length==18 && groups600.Sum(x=>(int)x["count"]!)==2332 && (int?)gap600["witnesses"]==2332,"Gap witnesses.");
    var gapLines600=S(Objects(Read(".aura/workflow/reports/RS598/attempt-001.json"),"validations").Single(),"StandardOutput").Split('\n')
        .Where(x=>x.StartsWith("MATH-RS598-GAP-GROUP|",StringComparison.Ordinal)).ToArray();
    Need(gapLines600.Length==18,"Group source.");
    for(var i=0;i<groups600.Length;i++)
    {
        var actual600=JsonNode.Parse(gapLines600[i]["MATH-RS598-GAP-GROUP|".Length..])!;
        foreach(var k in new[]{"policy","category","reason","subject","scope","count"}) Exact(actual600[k],groups600[i][k],"Exact gap group "+k);
    }
    var policies600=Objects(gap600,"semanticPolicies").ToArray();
    Need(policies600.Select(x=>S(x,"category")).ToHashSet(StringComparer.Ordinal).SetEquals(new[]{"accessor-compatibility","nullable-slot","nullable-member","physical-attribute","nullable-slot-no-source"}) &&
        policies600.Length==5 && policies600.All(x=>!string.IsNullOrWhiteSpace(S(x,"restriction")) && !string.IsNullOrWhiteSpace(S(x,"disposition"))),"Conservative policy roster.");
    foreach(var policy600 in policies600)
    foreach(var visibility600 in new[]{"PublicOnly","PublicAndProtected"})
        Need(groups600.Where(x=>S(x,"policy")==visibility600 && S(x,"category")==S(policy600,"category")).All(x=>S(x,"reason")==S(policy600,"reason")) &&
            groups600.Where(x=>S(x,"policy")==visibility600 && S(x,"category")==S(policy600,"category")).Sum(x=>(int)x["count"]!)==(int)policy600["perPolicy"]!,"Explicit limitation accounting.");
    var selected600=ledger600["selectedBindingImpact"]!;
    var rows600=Objects(selected600,"rows").ToArray();
    Need(rows600.Length==8 && rows600.Select(x=>S(x,"capabilityId")).Distinct(StringComparer.Ordinal).Count()==4 &&
        rows600.All(x=>(int?)x["directGapCount"]==0) && rows600.Sum(x=>Objects(x,"parameterNameDrifts").Count())==2 &&
        (int?)selected600["immediateDtoRootGapWitnesses"]==18 && (bool?)selected600["transitiveDtoGraphQualified"]==false &&
        (bool?)selected600["runtimeBindingQualified"]==false,"Bounded selected impact.");
    var bindingLines600=S(Objects(Read(".aura/workflow/reports/RS599/attempt-001.json"),"validations").Single(),"StandardOutput").Split('\n')
        .Where(x=>x.StartsWith("MATH-RS599-BINDING|",StringComparison.Ordinal)).ToArray();
    Need(bindingLines600.Length==8,"Selected source.");
    for(var i=0;i<rows600.Length;i++)
    {
        var observed600=JsonNode.Parse(bindingLines600[i]["MATH-RS599-BINDING|".Length..])!;
        foreach(var k in new[]{"capabilityId","assembly","policy","methodToken","canonicalKey","legacyFingerprint","signatureHex","directGapCount","immediateDtoRootGapCount"})
            Exact(observed600[k],rows600[i][k],"Selected receipt "+k);
        var drift600=Objects(observed600,"parameterFacts").Where(x=>(bool?)x["nameDrift"]==true).ToArray();
        var projected600=Objects(rows600[i],"parameterNameDrifts").ToArray();
        Need(drift600.Length==projected600.Length,"Name drift count.");
        for(var j=0;j<drift600.Length;j++)
            foreach(var k in new[]{"sequence","descriptorName","declaredName"}) Exact(drift600[j][k],projected600[j][k],"Name drift "+k);
    }
    var expected600=AtBaseline(pin600,"docs/planning/backlog.json");
    Need(S(expected600,"plan_version")=="0.1.302","Canonical baseline.");
    var chunk600=Canonical(expected600).Single(x=>S(x,"id")=="M13-W01-C02");
    foreach(var a600 in new[]{"docs/planning/decisions/m13-shared-metadata-provider-intake-rs595.md","docs/engineering/fixtures/M13DeliveredMetadataOracle.cs","docs/planning/decisions/m13-delivered-provider-fixture-evidence-and-roster-rs596.md","docs/engineering/InspectM12EvaluatedProjects.cs","docs/engineering/ProbeM12PinnedAssemblies.cs","docs/engineering/fixtures/M13RetainedMathAccountingConsumer.cs","docs/planning/decisions/m13-retained-math-accounting-observation-rs597.md","docs/engineering/VerifyM12RetainedDeclarationEvidence.cs","docs/planning/decisions/m13-retained-accounting-gap-disposition-rs598.md","docs/planning/decisions/m13-selected-discovery-binding-impact-rs599.md",".aura/workflow/reports/RS595/attempt-001.json",".aura/workflow/reports/RS596/attempt-001.json",".aura/workflow/reports/RS597/attempt-001.json",".aura/workflow/reports/RS598/attempt-001.json",".aura/workflow/reports/RS599/attempt-001.json","docs/engineering/m13-metadata-green-frontier-rs600.json","docs/planning/decisions/m13-api-introspection-green-readiness-rs600.md"})
    {
        Need(File.Exists(a600) && !Objects(chunk600,"files").Any(x=>x.GetValue<string>()==a600),"New evidence path.");
        chunk600["files"]!.AsArray().Add(JsonValue.Create(a600));
    }
    foreach(var c600 in new[]{"dotnet run --file docs/engineering/ProbeM12NuGetMetadataProvider.cs -- --m13-delivered-accounting","dotnet run --file docs/engineering/ProbeM12NuGetMetadataProvider.cs -- --m13-delivered-signatures","dotnet run --file docs/engineering/ProbeM12PinnedAssemblies.cs -- --m13-refresh","dotnet run --file docs/engineering/ProbeM12NuGetMetadataProvider.cs -- --m13-delivered-math","dotnet run --file docs/engineering/VerifyM12RetainedDeclarationEvidence.cs -- --m13-accounting-gaps","dotnet run --file docs/engineering/VerifyM12RetainedDeclarationEvidence.cs -- --m13-selected-binding-impact","dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-api-introspection-green-readiness"})
    {
        Need(!Objects(chunk600,"commands").Any(x=>x.GetValue<string>()==c600),"New command.");
        chunk600["commands"]!.AsArray().Add(JsonValue.Create(c600));
    }
    chunk600["readiness"]="RS595–RS599 durably qualify the exact shared metadata-only route at fixture and current retained Math declaration scope, classify remaining semantic facts and verify the four direct historical bindings. RS600 targets native GREEN readiness for bounded build-time integration; canonical GREEN activation awaits durable delivery. VERIFY remains not-ready; no full inventory, schema, runtime or downstream Discovery admission.";
    chunk600["refinement"]="Preserve full C02 acceptance and historical RS438–RS443/RS590–RS594 evidence. Reuse exact shared ReadApiAccounting, qualified in RS595 on nine RED categories and RS597 on 13 current Math assemblies under two visibility policies. Preserve independent physical/declaration census, source/binary identity and all unsupported/refusal dispositions. GREEN must implement or qualify reusable bounded Math-owned build-time inventory projection with deterministic ordering, exact provenance and fail-closed unsupported semantics; all selected entries accounted for, no automatic capability admission. Keep IsComplete=false; unsupported setters, nullable transforms, owner attributes and absent nullable sources are explicitly retained and cannot supply typed schema or invocation evidence. Preserve four historical IDs/fingerprints and record Encode node/root name drift; transitive DTO/schema qualification belongs to C04 and cannot be inferred. No competing general parser, Math production dependency, sibling writes or package publication.";
    expected600["plan_version"]="0.1.303";
    Exact(expected600,Read("docs/planning/backlog.json"),"Only canonical evidence and readiness delta; full C02 acceptance preserved.");
    var native600=AtBaseline(pin600,".aura/workflow/plan/project.json");
    var nodes600=Objects(native600,"milestones").SelectMany(Walk).ToArray();
    var green600=nodes600.Single(x=>S(x,"id")=="M13-W01-C02-T1-G");
    Need(S(green600,"state")=="not-ready" && S(nodes600.Single(x=>S(x,"id")=="M13-W01-C02-T1-R"),"state")=="done" &&
        S(nodes600.Single(x=>S(x,"id")=="M13-W01-C02-T1-V"),"state")=="not-ready","Native baseline.");
    green600["state"]="ready";
    Exact(native600,Read(".aura/workflow/plan/project.json"),"Only native GREEN readiness.");
    foreach(var path600 in new[]{"docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json","docs/discovery/qualification/m8-selected-clr-bindings.json","docs/discovery/agent-surface-candidates.json","docs/coordination/requests/MATH-XR-008-nuget-public-api-metadata-accounting.md","docs/coordination/requests/MATH-XR-008-current-provider-red-evidence-rs593.md","docs/engineering/m13-metadata-red-frontier-rs593.json"})
        Need(AtBaselineText(pin600,path600).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path600).Replace("\r\n","\n",StringComparison.Ordinal),"Preserved authority "+path600);
    Console.WriteLine("MATH-RS600-GREEN-READINESS|receipts=5|assemblies=13|observations=26|gapWitnesses=2332|selectedBindings=4|nativeGreen=ready|canonicalGreen=planned|verify=not-ready|fullInventory=false|publication=false|PASS");
    return;
}

if (args is ["--m13-api-introspection-red-reconciliation"])
{
    const string pin594="51edbadbd2f024e7c6d47e74171e084d1e28c8b0";
    const string receipt594=".aura/workflow/reports/RS593/attempt-001.json";
    var report594=Read(receipt594);
    Exact(AtBaseline(pin594,receipt594),report594,"Immutable RED closure receipt.");
    Need(S(report594,"runId")=="RS593" && S(report594,"outcome")=="succeeded" &&
        (int?)report594["attempt"]==1 && S(report594["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report594["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report594["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report594["boundaryViolations"]!.AsArray().Count==0,"RED closure lineage.");
    var transition594=Objects(report594["progress"]!,"transitions").Single();
    Need(S(transition594,"id")=="M13-W01-C02-T1-R" && S(transition594,"beforeState")=="in-progress" &&
        S(transition594,"afterState")=="done" && (bool?)transition594["completed"]==true,"Only delivered native RED closure.");
    Need(Objects(report594["preparationValidationEvidence"]!,"validations").Count(x=>S(x,"id")=="math-rs593-m13-api-introspection-red-closure")==1 &&
        (bool?)Read(".workflow/runs/RS593/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS593/preparation-proof.json")["rehearsedValidationCount"]==10,"RED closure preparation proof.");
    var ledger594=Read("docs/engineering/m13-metadata-red-frontier-rs593.json");
    Exact(AtBaseline(pin594,"docs/engineering/m13-metadata-red-frontier-rs593.json"),ledger594,"Immutable RED ledger.");
    Need(Objects(ledger594,"receipts").Count()==3 && Objects(ledger594,"gaps").Count()==9 &&
        (bool?)ledger594["completeInventory"]==false && (bool?)ledger594["sourceBinaryRosterRefreshed"]==false &&
        S(ledger594["package"]!,"ownerCommit")=="e29a024f31aa273d0f15daa656f801ccbc5b6ecb" &&
        S(ledger594,"greenDisposition")=="not-ready-until-admissible-shared-route" &&
        S(ledger594,"requestDisposition")=="ready-for-owner-after-durable-rs593; not-transmitted" &&
        (bool?)ledger594["publication"]==false,"Retained bounded disposition.");
    var expected594=AtBaseline(pin594,"docs/planning/backlog.json");
    Need(S(expected594,"plan_version")=="0.1.301","Canonical baseline.");
    var canonical594=Canonical(expected594).ToArray();
    var c2594=canonical594.Single(x=>S(x,"id")=="M13-W01-C02");
    var red594=canonical594.Single(x=>S(x,"id")=="M13-W01-C02-T1-R");
    Need(S(c2594,"status")=="in_progress" && S(red594,"status")=="in_progress" &&
        red594["evidence"]!.AsArray().Count==0 &&
        S(canonical594.Single(x=>S(x,"id")=="M13-W01-C02-T1-G"),"status")=="planned" &&
        S(canonical594.Single(x=>S(x,"id")=="M13-W01-C02-T1-V"),"status")=="planned","Canonical RED frontier.");
    red594["status"]="done";
    red594["evidence"]!.AsArray().Add(JsonValue.Create(receipt594));
    foreach(var path594 in new[]{"docs/planning/decisions/m13-api-introspection-red-reconciliation-rs594.md",receipt594})
    {
        Need(File.Exists(path594) && !Objects(c2594,"files").Any(x=>x.GetValue<string>()==path594),"New reconciliation material "+path594);
        c2594["files"]!.AsArray().Add(JsonValue.Create(path594));
    }
    const string command594="dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-api-introspection-red-reconciliation";
    Need(!Objects(c2594,"commands").Any(x=>x.GetValue<string>()==command594),"New reconciliation command.");
    c2594["commands"]!.AsArray().Add(JsonValue.Create(command594));
    c2594["readiness"]="RS593 durably completed native bounded RED; RS594 reconciles canonical RED and the ready_for_owner MATH-XR-008 handoff. GREEN and VERIFY remain not-ready pending an owner-attested or independently qualified equivalent shared metadata-only route. No external acceptance, full inventory or downstream Discovery admission.";
    expected594["plan_version"]="0.1.302";
    Exact(expected594,Read("docs/planning/backlog.json"),"Only canonical delivered RED reconciliation.");
    var native594=AtBaseline(pin594,".aura/workflow/plan/project.json");
    Exact(native594,Read(".aura/workflow/plan/project.json"),"No native lifecycle changes.");
    var nodes594=Objects(native594,"milestones").SelectMany(Walk).ToArray();
    Need(S(nodes594.Single(x=>S(x,"id")=="M13-W01-C02-T1-R"),"state")=="done" &&
        S(nodes594.Single(x=>S(x,"id")=="M13-W01-C02-T1-G"),"state")=="not-ready" &&
        S(nodes594.Single(x=>S(x,"id")=="M13-W01-C02-T1-V"),"state")=="not-ready","Native external gate remains.");
    foreach(var path594 in new[]{"docs/coordination/requests/MATH-XR-008-nuget-public-api-metadata-accounting.md","docs/coordination/requests/MATH-XR-008-current-provider-red-evidence-rs593.md","docs/planning/decisions/m13-api-introspection-red-closure-rs593.md","docs/engineering/m13-metadata-red-frontier-rs593.json","docs/engineering/ProbeM12NuGetMetadataProvider.cs","docs/engineering/m12-nuget-metadata-provider-evidence-rs438.json","docs/engineering/m12-inventory-frontier-rs443.json","docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json"})
        Need(AtBaselineText(pin594,path594).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path594).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged retained authority "+path594);
    var indexBefore594=AtBaselineText(pin594,"docs/coordination/requests/README.md").Replace("\r\n","\n",StringComparison.Ordinal);
    var indexExpected594=indexBefore594.Replace("  - [Current-provider RED evidence and owner handoff](MATH-XR-008-current-provider-red-evidence-rs593.md) (ready for owner after durable RS593; not transmitted)","  - [Current-provider RED evidence and owner handoff](MATH-XR-008-current-provider-red-evidence-rs593.md) (ready_for_owner; RS593 delivered; not transmitted; [receipt](../../../.aura/workflow/reports/RS593/attempt-001.json))",StringComparison.Ordinal);
    Need(indexBefore594!=indexExpected594 && indexExpected594==File.ReadAllText("docs/coordination/requests/README.md").Replace("\r\n","\n",StringComparison.Ordinal),"Only delivered owner readiness in handoff index.");
    var doc594=File.ReadAllText("docs/planning/decisions/m13-api-introspection-red-reconciliation-rs594.md");
    foreach(var marker594 in new[]{"51edbadbd2f024e7c6d47e74171e084d1e28c8b0","e29a024f31aa273d0f15daa656f801ccbc5b6ecb","ready_for_owner","No transmission, acknowledgement, acceptance, implementation or release is inferred.","native GREEN and VERIFY remain not-ready"})
        Need(doc594.Contains(marker594,StringComparison.Ordinal),"Explicit external gate "+marker594);
    Console.WriteLine("MATH-RS594-RED-RECONCILIATION|nativeRed=done|canonicalRed=done|green=not-ready|ownerRequest=ready-for-owner|transmitted=false|fullInventory=false|publication=false|PASS");
    return;
}

if (args is ["--m13-api-introspection-red-closure"])
{
    const string pin593="deaa9c6acd2850db4add6f36136e5e37b99f0d28";
    var evidence593=Read("docs/engineering/m13-metadata-red-frontier-rs593.json");
    Need(S(evidence593,"kind")=="bounded-m13-red-frontier" &&
        (bool?)evidence593["completeInventory"]==false && (bool?)evidence593["sourceBinaryRosterRefreshed"]==false &&
        S(evidence593,"request")=="MATH-XR-008" && S(evidence593,"requestDisposition")=="ready-for-owner-after-durable-rs593; not-transmitted" &&
        S(evidence593,"greenDisposition")=="not-ready-until-admissible-shared-route" &&
        (bool?)evidence593["publication"]==false,"Bounded RED disposition.");
    var package593=evidence593["package"]!;
    Need(S(package593,"id")=="dw.tools.nuget" && S(package593,"version")=="20260.20261202.1001" &&
        S(package593,"archiveSha256")=="a42c1f654bb34c4a1978312a1fd746120668c3e1f8be722d09bec3d86d52d2b6" && S(package593,"dllSha256")=="9d88ba82326dc891e5fb51d577b4bc45b33f044e6795392f26b6b4493aa4cbef" &&
        S(package593,"lockSha256")=="237d3484a5e2fb698ef0c3fed9dfbbab2feb0a350e5546c2bc005b8565a55022" && S(package593,"ownerCommit")=="e29a024f31aa273d0f15daa656f801ccbc5b6ecb" &&
        S(package593,"asBuiltCommit")=="3dfecb5abe927cf54dcafeb11622a53016baa451","Exact current provider identity.");
    var pins593=new[]{
        ("RS590","ac9434de63ebc71dc03f63eb4437c07bb3769543","math-rs590-current-metadata-provider",10,"4e5e1ea838df98d4f03c25c6b7e1eb693a02d6cb"),
        ("RS591","43bedec5cee0aa0581ddfabec8015a876351ba4c","math-rs591-expanded-metadata-accounting",2,"4d63c0270fb0f2d94cbd5fbab23178e174ebe95c"),
        ("RS592","deaa9c6acd2850db4add6f36136e5e37b99f0d28","math-rs592-signature-forwarder-accounting",2,"e6d5298f08ed95968cdedaba6fe8c58a6c2ea255")
    };
    var receipts593=Objects(evidence593,"receipts").ToArray();
    Need(receipts593.Length==pins593.Length,"Exact RED receipt roster.");
    for(var i593=0;i593<pins593.Length;i593++)
    {
        var (run593,commit593,validation593,proofCount593,blob593)=pins593[i593];
        var row593=receipts593[i593];
        var path593=".aura/workflow/reports/"+run593+"/attempt-001.json";
        Need(S(row593,"run")==run593 && S(row593,"commit")==commit593 && S(row593,"reportPath")==path593 &&
            S(row593,"validation")==validation593 && S(row593,"reportGitBlobSha")==blob593 &&
            (int?)row593["proofCount"]==proofCount593 && (int?)row593["attempt"]==1 &&
            S(row593,"executor")=="0.1.82" && (bool?)row593["firstPass"]==true,"Pinned receipt identity "+run593);
        var report593=Read(path593);
        Exact(AtBaseline(commit593,path593),report593,"Immutable RED report "+run593);
        Need(S(report593,"runId")==run593 && S(report593,"outcome")=="succeeded" && (int?)report593["attempt"]==1 &&
            S(report593["executor"]!,"toolVersion")=="0.1.82" &&
            (int?)report593["priorInvocationFailures"]!["count"]==0 &&
            (bool?)report593["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
            report593["boundaryViolations"]!.AsArray().Count==0,"First-pass lineage "+run593);
        var proofPath593=".workflow/runs/"+run593+"/preparation-proof.json";
        var proof593=Read(proofPath593);
        Exact(AtBaseline(commit593,proofPath593),proof593,"Immutable preparation proof "+run593);
        Need((bool?)proof593["payloadCompiled"]==true && (int?)proof593["rehearsedValidationCount"]==proofCount593,"Preparation proof "+run593);
        var v593=Objects(report593,"validations").Single(x=>S(x,"Id")==validation593);
        Need((int?)v593["ExitCode"]==0 && (bool?)v593["TimedOut"]==false && (bool?)v593["Cancelled"]==false,"Focused result "+run593);
        var markers593=S(v593,"StandardOutput").Split('\n').Select(x=>x.TrimEnd()).Where(x=>x.StartsWith("MATH-RS",StringComparison.Ordinal)).ToArray();
        Need(markers593.SequenceEqual(Objects(row593,"markers").Select(x=>x.GetValue<string>()),StringComparer.Ordinal),"Exact markers "+run593);
        Need(markers593.Count(x=>x=="MATH-"+run593+"-PROVIDER-LOCK|packages=6|lockSha256=237d3484a5e2fb698ef0c3fed9dfbbab2feb0a350e5546c2bc005b8565a55022|PASS")==1 &&
            markers593.Count(x=>x.StartsWith("MATH-"+run593+"-PROVIDER-ARCHIVE|",StringComparison.Ordinal))==5 &&
            markers593.Count(x=>x.StartsWith("MATH-"+run593+"-PROVIDER|",StringComparison.Ordinal) &&
                x.Contains("archiveSha256=a42c1f654bb34c4a1978312a1fd746120668c3e1f8be722d09bec3d86d52d2b6|dllSha256=9d88ba82326dc891e5fb51d577b4bc45b33f044e6795392f26b6b4493aa4cbef",StringComparison.Ordinal) &&
                x.Contains("|audit=true|publication=false|completeInventory=false|",StringComparison.Ordinal) && x.EndsWith("|PASS",StringComparison.Ordinal))==1,
            "Exact bounded provider acquisition "+run593);
    }
    var markersAll593=receipts593.SelectMany(x=>Objects(x,"markers")).Select(x=>x.GetValue<string>()).ToArray();
    foreach(var expectedMarker593 in new[]{
        "MATH-RS438-PROVIDER-GAPS|eventDeclaration=not-represented|eventAccessors=2|genericConstraints=not-exposed-by-reviewed-contract|protectedMembers=excluded|forwarders=not-tested|completeInventory=false",
        "MATH-RS591-ROSTER|methods=23|properties=1|missing=refused|duplicate=refused|drift=refused|repeat=identical|PASS",
        "MATH-RS591-GAPS|event=absent|accessors=2|constraints=absent|protected=excluded|nestedTypeIdentity=ambiguous|baseInterfaceOverride=absent|forwarders=not-tested|PASS",
        "MATH-RS591-REFUSALS|malformed=PASS|sourceBudget=PASS|methodBudget=PASS|outputBudget=PASS|cancellation=PASS",
        "MATH-RS592-SIGNATURES|methods=10|rawSignatureParity=true|generic=true|vector=true|matrix=true|byref=true|PASS",
        "MATH-RS592-SEMANTIC-GAPS|optionalDefault=absent|nullableAnnotations=absent|outDirection=absent|PASS",
        "MATH-RS592-FORWARDER|exported=1|targetIdentity=match|providerReference=present|providerForwarder=absent|PASS"
    }) Need(markersAll593.Count(x=>x==expectedMarker593)==1,"Measured RED marker "+expectedMarker593);
    var gaps593=Objects(evidence593,"gaps").ToArray();
    var expectedGaps593=new[]{
        ("eventDeclaration","absent; two event accessors present","RS590,RS591"),
        ("genericConstraints","absent from reviewed output; generic arity and positions represented","RS590,RS591,RS592"),
        ("protectedVisibility","excluded by the public-only declaration route","RS590,RS591"),
        ("nestedTypeIdentity","ambiguous in type projection; method declaring identities distinguish nested owners","RS591"),
        ("baseInterfaceOverride","relationship data absent; declared ownership observed","RS591"),
        ("optionalDefault","absent despite independently observed optional flags/default","RS592"),
        ("nullableAnnotations","absent despite independently observed attributes/context","RS592"),
        ("outDirection","absent despite independent ref/out flag evidence","RS592"),
        ("forwarders","forwarder absent; assembly reference present","RS592")
    };
    Need(gaps593.Length==expectedGaps593.Length &&
        gaps593.Select(x=>(S(x,"category"),S(x,"disposition"),S(x,"evidence"))).SequenceEqual(expectedGaps593),"Exact bounded gap roster.");
    var expected593=AtBaseline(pin593,"docs/planning/backlog.json");
    Need(S(expected593,"plan_version")=="0.1.300","Canonical baseline.");
    var chunk593=Canonical(expected593).Single(x=>S(x,"id")=="M13-W01-C02");
    var canonical593=Canonical(expected593).ToArray();
    Need(S(chunk593,"status")=="in_progress" && S(canonical593.Single(x=>S(x,"id")=="M13-W01-C02-T1-R"),"status")=="in_progress" &&
        S(canonical593.Single(x=>S(x,"id")=="M13-W01-C02-T1-G"),"status")=="planned","Canonical RED frontier.");
    foreach(var path593 in new[]{"docs/engineering/m13-metadata-red-frontier-rs593.json","docs/planning/decisions/m13-api-introspection-red-closure-rs593.md","docs/coordination/requests/MATH-XR-008-current-provider-red-evidence-rs593.md","docs/engineering/fixtures/M13MetadataAccountingFixture.cs","docs/engineering/fixtures/M13MetadataAccountingConsumer.cs","docs/engineering/fixtures/M13MetadataSignatureFixture.cs","docs/engineering/fixtures/M13MetadataForwardTarget.cs","docs/engineering/fixtures/M13MetadataSignatureConsumer.cs","docs/planning/decisions/m13-api-introspection-red-extended-fixture-rs591.md","docs/planning/decisions/m13-api-introspection-red-signature-forwarder-rs592.md",".aura/workflow/reports/RS590/attempt-001.json",".aura/workflow/reports/RS591/attempt-001.json",".aura/workflow/reports/RS592/attempt-001.json"})
    {
        Need(File.Exists(path593) && !Objects(chunk593,"files").Any(x=>x.GetValue<string>()==path593),"New RED closure material "+path593);
        chunk593["files"]!.AsArray().Add(JsonValue.Create(path593));
    }
    foreach(var command593 in new[]{"dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-api-introspection-red-closure","dotnet run --file docs/engineering/ProbeM12NuGetMetadataProvider.cs -- --m13-extended-provider","dotnet run --file docs/engineering/ProbeM12NuGetMetadataProvider.cs -- --m13-signature-provider"})
    {
        Need(!Objects(chunk593,"commands").Any(x=>x.GetValue<string>()==command593),"New RED closure command.");
        chunk593["commands"]!.AsArray().Add(JsonValue.Create(command593));
    }
    chunk593["readiness"]="RS590-RS592 delivered independent bounded RED observations on the exact current private provider. RS593 targets native RED completion and a ready-for-owner MATH-XR-008 evidence supplement; GREEN and VERIFY remain not-ready pending an admissible shared metadata-only route. Canonical RED closure awaits durable delivery.";
    chunk593["refinement"]="Preserve the accepted C02 full-accounting contract and historical RS438-RS443 evidence. The exact current provider exposes bounded public-only declaration and signature data but lacks event declarations, generic constraints, protected surface, unambiguous nested type identity, base/interface/override relationships, optional defaults, nullable annotations, out direction and forwarders. Reuse shared metadata inspection; no competing parser. Seek an owner-attested additive or equivalent qualified metadata-only route before GREEN; independently qualify the exact binary and refresh the full source/assembly roster before downstream Discovery admission. No transmission, migration or publication inferred.";
    expected593["plan_version"]="0.1.301";
    Exact(expected593,Read("docs/planning/backlog.json"),"Only canonical RED evidence consolidation.");
    var native593=AtBaseline(pin593,".aura/workflow/plan/project.json");
    var nativeNodes593=Objects(native593,"milestones").SelectMany(Walk).ToArray();
    var red593=nativeNodes593.Single(x=>S(x,"id")=="M13-W01-C02-T1-R");
    Need(S(red593,"state")=="in-progress" &&
        S(nativeNodes593.Single(x=>S(x,"id")=="M13-W01-C02-T1-G"),"state")=="not-ready" &&
        S(nativeNodes593.Single(x=>S(x,"id")=="M13-W01-C02-T1-V"),"state")=="not-ready","Native RED frontier.");
    red593["state"]="done";
    Exact(native593,Read(".aura/workflow/plan/project.json"),"Only native RED closure; GREEN stays not-ready.");
    foreach(var path593 in new[]{"docs/coordination/requests/MATH-XR-008-nuget-public-api-metadata-accounting.md","docs/engineering/ProbeM12NuGetMetadataProvider.cs","docs/engineering/m12-nuget-metadata-provider-evidence-rs438.json","docs/engineering/m12-inventory-frontier-rs443.json","docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json"})
        Need(AtBaselineText(pin593,path593).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path593).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged retained authority "+path593);
    var beforeIndex593=AtBaselineText(pin593,"docs/coordination/requests/README.md").Replace("\r\n","\n",StringComparison.Ordinal);
    var expectedIndex593=beforeIndex593.Replace("- [MATH-XR-008 — NuGet public API metadata accounting](MATH-XR-008-nuget-public-api-metadata-accounting.md) (draft; not transmitted)","- [MATH-XR-008 — NuGet public API metadata accounting](MATH-XR-008-nuget-public-api-metadata-accounting.md) (draft; not transmitted)\n  - [Current-provider RED evidence and owner handoff](MATH-XR-008-current-provider-red-evidence-rs593.md) (ready for owner after durable RS593; not transmitted)",StringComparison.Ordinal);
    Need(expectedIndex593!=beforeIndex593 && expectedIndex593==File.ReadAllText("docs/coordination/requests/README.md").Replace("\r\n","\n",StringComparison.Ordinal),"Only supplemental handoff index entry.");
    var handoff593=File.ReadAllText("docs/coordination/requests/MATH-XR-008-current-provider-red-evidence-rs593.md");
    foreach(var marker593 in new[]{"Status: ready_for_owner after durable RS593.","Transmission: none from Math.","a42c1f654bb34c4a1978312a1fd746120668c3e1f8be722d09bec3d86d52d2b6","9d88ba82326dc891e5fb51d577b4bc45b33f044e6795392f26b6b4493aa4cbef","ACCEPTED / REJECTED / NEEDS_CHANGE"})
        Need(handoff593.Contains(marker593,StringComparison.Ordinal),"Handoff boundary "+marker593);
    Console.WriteLine("MATH-RS593-RED-CLOSURE|receipts=3|gapCategories=9|red=done|green=not-ready|ownerRequest=ready-for-owner-after-delivery|transmitted=false|fullInventory=false|publication=false|PASS");
    return;
}

if (args is ["--m13-api-introspection-red-activation"])
{
    const string pin590="60ef59e058ad0d2ee9b11fe8c59327c87e79fd8b";
    const string receipt590=".aura/workflow/reports/RS589/attempt-001.json";
    var report590=Read(receipt590);
    Exact(AtBaseline(pin590,receipt590),report590,"Immutable C01 closure receipt.");
    Need(S(report590,"runId")=="RS589" && S(report590,"outcome")=="succeeded" &&
        (int?)report590["attempt"]==1 && S(report590["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report590["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report590["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report590["boundaryViolations"]!.AsArray().Count==0,"C01 closure lineage.");
    var transitions590=Objects(report590["progress"]!,"transitions").ToArray();
    var closed590=new[]{"M13-W01-C01","M13-W01-C01-T1","M13-W01-C01-T1-C"};
    var ready590=new[]{"M13-W01-C02","M13-W01-C02-T1","M13-W01-C02-T1-R"};
    Need(transitions590.Length==6 && closed590.All(id=>transitions590.Count(x=>S(x,"id")==id && S(x,"beforeState")=="in-progress" && S(x,"afterState")=="done" && (bool?)x["completed"]==true)==1) &&
        ready590.All(id=>transitions590.Count(x=>S(x,"id")==id && S(x,"beforeState")=="not-ready" && S(x,"afterState")=="ready" && (bool?)x["completed"]==false)==1),"Delivered C01 closure and RED readiness.");
    Need(Objects(report590["preparationValidationEvidence"]!,"validations").Count(x=>S(x,"id")=="math-rs589-m13-discovery-authority-closure")==1 &&
        (bool?)Read(".workflow/runs/RS589/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS589/preparation-proof.json")["rehearsedValidationCount"]==10,"C01 closure proof.");
    var expected590=AtBaseline(pin590,"docs/planning/backlog.json");
    Need(S(expected590,"plan_version")=="0.1.299","Canonical baseline.");
    var canonical590=Canonical(expected590).ToArray();
    foreach(var id590 in closed590)
    {
        var n590=canonical590.Single(x=>S(x,"id")==id590);
        Need(S(n590,"status")=="in_progress" && n590["evidence"]!.AsArray().Count==0,"Canonical closure baseline "+id590);
        n590["status"]="done";
        n590["evidence"]!.AsArray().Add(JsonValue.Create(receipt590));
    }
    foreach(var id590 in ready590)
    {
        var n590=canonical590.Single(x=>S(x,"id")==id590);
        Need(S(n590,"status")=="planned" && n590["evidence"]!.AsArray().Count==0,"Canonical RED baseline "+id590);
        n590["status"]="in_progress";
    }
    var c1590=canonical590.Single(x=>S(x,"id")=="M13-W01-C01");
    var c2590=canonical590.Single(x=>S(x,"id")=="M13-W01-C02");
    c1590["files"]!.AsArray().Add(JsonValue.Create("docs/planning/decisions/m13-api-introspection-red-provider-rs590.md"));
    foreach(var path590 in new[]{"docs/planning/decisions/m13-api-introspection-red-provider-rs590.md","docs/engineering/ProbeM12NuGetMetadataProvider.cs","docs/engineering/fixtures/M12MetadataProviderFixture.cs","docs/engineering/fixtures/M12MetadataProviderConsumer.cs","docs/engineering/m12-nuget-metadata-provider-evidence-rs438.json","docs/coordination/requests/MATH-XR-008-nuget-public-api-metadata-accounting.md"})
    {
        Need(File.Exists(path590) && !Objects(c2590,"files").Any(x=>x.GetValue<string>()==path590),"New C02 material "+path590);
        c2590["files"]!.AsArray().Add(JsonValue.Create(path590));
    }
    foreach(var command590 in new[]{"dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-api-introspection-red-activation","dotnet run --file docs/engineering/ProbeM12NuGetMetadataProvider.cs -- --m13-current-provider"})
    {
        Need(!Objects(c2590,"commands").Any(x=>x.GetValue<string>()==command590),"New C02 command.");
        c2590["commands"]!.AsArray().Add(JsonValue.Create(command590));
    }
    c1590["readiness"]="RS589 durable closure reconciled: Question, Observation, Decision, task and C01 are done. Frozen protocol and bounded source-only disposition preserved; current neutral package migration and host alignment remain unqualified.";
    c2590["readiness"]="RS589 C02/T1/RED readiness reconciled. RS590 activates native and canonical RED and targets independent re-observation of the exact 20260.20261202.1001 private provider with the retained RS438 fixture and oracle. Expanded metadata accounting remains pending; no GREEN or Discovery admission.";
    c2590["refinement"]="Reuse the existing NuGet PEReader/MetadataReader route first. Reobserve current owner source and exact available package identity; preserve RS438-RS443 evidence. Start with an isolated net11 consumer and independent fixtures for event declarations/accessors, generic constraints, protected/nested visibility, inheritance/overrides, forwarders, overloads and explicit unsupported/refusal accounting. Establish missing/duplicate/drift controls, bounded input/output and cancellation before GREEN. No inspected-code loading, sibling reference, competing general parser or production dependency. MATH-XR-008 remains open. First RED slice: independently acquire the exact physical version directory for 20260.20261202.1001, check owner archive/DLL and all five dependency archive identities, and reobserve the retained RS438 fixture/oracle. Extend independent fixture coverage only after this measured provider baseline.";
    expected590["plan_version"]="0.1.300";
    Exact(expected590,Read("docs/planning/backlog.json"),"Only C01 reconciliation and RED activation.");
    var native590=AtBaseline(pin590,".aura/workflow/plan/project.json");
    var nodes590=Objects(native590,"milestones").SelectMany(Walk).ToArray();
    foreach(var id590 in ready590)
    {
        var n590=nodes590.Single(x=>S(x,"id")==id590);
        Need(S(n590,"state")=="ready","Native RED baseline "+id590);
        n590["state"]="in-progress";
    }
    Exact(native590,Read(".aura/workflow/plan/project.json"),"Only native RED activation.");
    foreach(var path590 in new[]{"docs/engineering/fixtures/M12MetadataProviderFixture.cs","docs/engineering/fixtures/M12MetadataProviderConsumer.cs","docs/engineering/m12-nuget-metadata-provider-evidence-rs438.json","docs/coordination/requests/MATH-XR-008-nuget-public-api-metadata-accounting.md","docs/discovery/qualification/m13-discovery-authority-observation-rs586.json","docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json"})
        Need(AtBaselineText(pin590,path590).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path590).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged retained authority "+path590);
    var runner590=File.ReadAllText("docs/engineering/ProbeM12NuGetMetadataProvider.cs");
    foreach(var marker590 in new[]{"--check","--m13-current-provider","20260.20261202.1001","a42c1f654bb34c4a1978312a1fd746120668c3e1f8be722d09bec3d86d52d2b6","9d88ba82326dc891e5fb51d577b4bc45b33f044e6795392f26b6b4493aa4cbef","acquisition=physical-version-directory","--locked-mode","NuGetAudit=true","MATH-RS438-PROVIDER-GAPS|eventDeclaration=not-represented"})
        Need(runner590.Contains(marker590,StringComparison.Ordinal),"Current provider probe contract "+marker590);
    var record590=File.ReadAllText("docs/planning/decisions/m13-api-introspection-red-provider-rs590.md");
    foreach(var marker590 in new[]{"e29a024f31aa273d0f15daa656f801ccbc5b6ecb","f9073a97942abb48f81a5eda75bd8e21137371c1","3dfecb5abe927cf54dcafeb11622a53016baa451","MATH-XR-008","forwarders remain untested","only the first RED slice"})
        Need(record590.Contains(marker590,StringComparison.Ordinal),"Provider activation record "+marker590);
    Console.WriteLine("MATH-RS590-RED-ACTIVATION|c01=done|c02Red=in-progress|provider=20260.20261202.1001|fixture=RS438|fullInventory=false|publication=false|PASS");
    return;
}

if (args is ["--m13-discovery-authority-closure"])
{
    const string pin589="67d5792dafd4ce1ab29acecaa6e228596b13427e";
    const string receipt589=".aura/workflow/reports/RS588/attempt-001.json";
    var report589=Read(receipt589);
    Exact(AtBaseline(pin589,receipt589),report589,"Immutable Decision activation receipt.");
    Need(S(report589,"runId")=="RS588" && S(report589,"outcome")=="succeeded" &&
        (int?)report589["attempt"]==1 && S(report589["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report589["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report589["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report589["boundaryViolations"]!.AsArray().Count==0,"Decision activation lineage.");
    var transition589=Objects(report589["progress"]!,"transitions").Single();
    Need(S(transition589,"id")=="M13-W01-C01-T1-C" && S(transition589,"beforeState")=="ready" && S(transition589,"afterState")=="in-progress" && (bool?)transition589["completed"]==false,"Delivered Decision activation.");
    Need(Objects(report589["preparationValidationEvidence"]!,"validations").Count(x=>S(x,"id")=="math-rs588-m13-discovery-decision-activation")==1 &&
        (bool?)Read(".workflow/runs/RS588/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS588/preparation-proof.json")["rehearsedValidationCount"]==10,"Activation proof.");
    var observation589=Read("docs/discovery/qualification/m13-discovery-authority-observation-rs586.json");
    Exact(AtBaseline(pin589,"docs/discovery/qualification/m13-discovery-authority-observation-rs586.json"),observation589,"Immutable Observation evidence.");
    var neutral589=observation589["upstream"]!["neutral"]!;
    var decisionOwner589=observation589["upstream"]!["decision"]!;
    Need(S(neutral589,"repository")=="aihallot/dw.tools" && S(neutral589,"project")=="dw.discovery" &&
        S(neutral589,"schemaBlob")==S(decisionOwner589,"schemaBlob") && S(neutral589,"fixtureBlob")==S(decisionOwner589,"fixtureBlob"),"Shared frozen authority.");
    Need(S(observation589["upstream"]!["aura"]!,"disposition")=="host-contract-not-established" &&
        S(observation589,"sourceBridgeDisposition")=="source-only-not-qualified-in-published-package" &&
        (int?)observation589["historicalNeutral"]!["neutralRefusals"]==4 &&
        (bool?)observation589["migrationAuthorized"]==false && (bool?)observation589["hostAuthorization"]==false &&
        (bool?)observation589["publication"]==false,"Bounded owner and compatibility disposition.");
    var protocol589=Read("docs/discovery/qualification/m13-discovery-observation-protocol-rs584.json");
    Need(Objects(protocol589,"sourceFiles").Count()==17 && Objects(protocol589,"bindings").Count()==4 &&
        Objects(protocol589,"fixtures").Count()==13 && Objects(protocol589,"packages").Count()==3,"Bounded protocol roster.");
    foreach(var source589 in Objects(protocol589,"sourceFiles"))
    {
        var path589=S(source589,"path");
        Need(AtBaselineText(pin589,path589).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path589).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged source "+path589);
    }
    foreach(var path589 in new[]{"docs/discovery/qualification/m13-discovery-observation-protocol-rs584.json","docs/discovery/qualification/VerifyM13DiscoveryAuthority.cs","docs/coordination/requests/MATH-XR-008-nuget-public-api-metadata-accounting.md","docs/planning/decisions/m12-bounded-inventory-owner-deferral-rs444.md"})
        Need(AtBaselineText(pin589,path589).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path589).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged authority "+path589);
    var manifest589=Read("docs/discovery/qualification/m8-discovery-manifest.json");
    Need(manifest589["brokerCandidateIds"]!.AsArray().Count==0,"No broker admission.");
    var expected589=AtBaseline(pin589,"docs/planning/backlog.json");
    Need(S(expected589,"plan_version")=="0.1.298","Canonical baseline.");
    var canonical589=Canonical(expected589).ToArray();
    var c1589=canonical589.Single(x=>S(x,"id")=="M13-W01-C01");
    var c2589=canonical589.Single(x=>S(x,"id")=="M13-W01-C02");
    Need(S(c1589,"status")=="in_progress" && S(c2589,"status")=="planned" &&
        S(canonical589.Single(x=>S(x,"id")=="M13-W01-C01-T1-B"),"status")=="done" &&
        S(canonical589.Single(x=>S(x,"id")=="M13-W01-C01-T1-C"),"status")=="in_progress","Canonical closure baseline.");
    foreach(var chunk589 in new[]{c1589,c2589})
        chunk589["files"]!.AsArray().Add(JsonValue.Create("docs/planning/decisions/m13-discovery-authority-closure-rs589.md"));
    c1589["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-discovery-authority-closure"));
    c1589["readiness"]="RS588 delivered Decision activation. RS589 targets native Decision, task and C01 closure and C02 RED readiness. Canonical closure awaits durable delivery; current package migration and host alignment remain unqualified.";
    c1589["refinement"]="Retain frozen dw.discovery/1.0.0-draft.1 schema 2, M8 producer generators, four capability identities, legacy fingerprints and historical bundles unchanged. Defer a Math-specific adapter until a concrete Math-owned gap is established. Shared protocol and inspection gaps belong to neutral Discovery and generic metadata accounting to the NuGet owner. No current consumer migration, host authorization or publication.";
    c2589["readiness"]="C02 remains canonically planned until durable C01 closure is reconciled. Native RED readiness targets the bounded provider and fixture gap observation defined in RS589; no full inventory, package compatibility or Discovery admission is claimed.";
    c2589["refinement"]="Reuse the existing NuGet PEReader/MetadataReader route first. Reobserve current owner source and exact available package identity; preserve RS438-RS443 evidence. Start with an isolated net11 consumer and independent fixtures for event declarations/accessors, generic constraints, protected/nested visibility, inheritance/overrides, forwarders, overloads and explicit unsupported/refusal accounting. Establish missing/duplicate/drift controls, bounded input/output and cancellation before GREEN. No inspected-code loading, sibling reference, competing general parser or production dependency. MATH-XR-008 remains open.";
    expected589["plan_version"]="0.1.299";
    Exact(expected589,Read("docs/planning/backlog.json"),"Only canonical decision and RED refinement.");
    var native589=AtBaseline(pin589,".aura/workflow/plan/project.json");
    var nodes589=Objects(native589,"milestones").SelectMany(Walk).ToArray();
    foreach(var id589 in new[]{"M13-W01-C01-T1-C","M13-W01-C01-T1","M13-W01-C01"})
    {
        var n589=nodes589.Single(x=>S(x,"id")==id589);
        Need(S(n589,"state")=="in-progress","Closure baseline "+id589);
        n589["state"]="done";
    }
    foreach(var id589 in new[]{"M13-W01-C02","M13-W01-C02-T1","M13-W01-C02-T1-R"})
    {
        var n589=nodes589.Single(x=>S(x,"id")==id589);
        Need(S(n589,"state")=="not-ready","RED baseline "+id589);
        n589["state"]="ready";
    }
    Exact(native589,Read(".aura/workflow/plan/project.json"),"Only C01 closure and C02 RED readiness.");
    var record589=File.ReadAllText("docs/planning/decisions/m13-discovery-authority-closure-rs589.md");
    foreach(var marker589 in new[]{"Unchanged producer reuse: selected","Math adapter: deferred","Owner-owned proposal: retain","MATH-XR-008 remains open","Current host alignment remains unknown","No new capability, migration, host authorization","e29a024f31aa273d0f15daa656f801ccbc5b6ecb"})
        Need(record589.Contains(marker589,StringComparison.Ordinal),"Decision disposition "+marker589);
    Console.WriteLine("MATH-RS589-DISCOVERY-DECISION|reuse=unchanged|adapter=deferred|sharedGaps=owner-owned|host=unknown|c01=done|c02Red=ready|migration=false|publication=false|PASS");
    return;
}

if (args is ["--m13-discovery-decision-activation"])
{
    const string pin588="9a97bfc1d692f24136fd238bb5d90cc454cc8297";
    const string receipt588=".aura/workflow/reports/RS587/attempt-001.json";
    var report588=Read(receipt588);
    Exact(AtBaseline(pin588,receipt588),report588,"Immutable Observation closure receipt.");
    Need(S(report588,"runId")=="RS587" && S(report588,"outcome")=="succeeded" &&
        (int?)report588["attempt"]==1 && S(report588["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report588["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report588["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report588["boundaryViolations"]!.AsArray().Count==0,"Observation closure lineage.");
    var transitions588=Objects(report588["progress"]!,"transitions").ToArray();
    Need(transitions588.Length==2 &&
        transitions588.Count(x=>S(x,"id")=="M13-W01-C01-T1-B" && S(x,"beforeState")=="in-progress" && S(x,"afterState")=="done" && (bool?)x["completed"]==true)==1 &&
        transitions588.Count(x=>S(x,"id")=="M13-W01-C01-T1-C" && S(x,"beforeState")=="not-ready" && S(x,"afterState")=="ready" && (bool?)x["completed"]==false)==1,"Delivered Observation closure and Decision readiness.");
    Need(Objects(report588["preparationValidationEvidence"]!,"validations").Count(x=>S(x,"id")=="math-rs587-m13-discovery-observation-closure")==1 &&
        (bool?)Read(".workflow/runs/RS587/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS587/preparation-proof.json")["rehearsedValidationCount"]==10,"Observation closure proof.");
    var expected588=AtBaseline(pin588,"docs/planning/backlog.json");
    Need(S(expected588,"plan_version")=="0.1.297","Canonical baseline.");
    var canonical588=Canonical(expected588).ToArray();
    var observation588=canonical588.Single(x=>S(x,"id")=="M13-W01-C01-T1-B");
    var decision588=canonical588.Single(x=>S(x,"id")=="M13-W01-C01-T1-C");
    Need(S(observation588,"status")=="in_progress" && observation588["evidence"]!.AsArray().Count==0 && S(decision588,"status")=="planned","Canonical baseline.");
    observation588["status"]="done";
    observation588["evidence"]!.AsArray().Add(JsonValue.Create(receipt588));
    decision588["status"]="in_progress";
    var chunk588=canonical588.Single(x=>S(x,"id")=="M13-W01-C01");
    chunk588["files"]!.AsArray().Add(JsonValue.Create("docs/planning/decisions/m13-discovery-decision-activation-rs588.md"));
    chunk588["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-discovery-decision-activation"));
    chunk588["readiness"]="RS587 durably completed native Observation and readied Decision. RS588 reconciles canonical Observation and activates Decision. Preserve frozen protocol and bounded source evidence; current package migration and host alignment remain unqualified.";
    expected588["plan_version"]="0.1.298";
    Exact(expected588,Read("docs/planning/backlog.json"),"Only canonical Observation reconciliation and Decision activation.");
    var native588=AtBaseline(pin588,".aura/workflow/plan/project.json");
    var nodes588=Objects(native588,"milestones").SelectMany(Walk).ToArray();
    Need(S(nodes588.Single(x=>S(x,"id")=="M13-W01-C01-T1-A"),"state")=="done" &&
        S(nodes588.Single(x=>S(x,"id")=="M13-W01-C01-T1-B"),"state")=="done","Native Question and Observation complete.");
    var nativeDecision588=nodes588.Single(x=>S(x,"id")=="M13-W01-C01-T1-C");
    Need(S(nativeDecision588,"state")=="ready","Decision baseline.");
    nativeDecision588["state"]="in-progress";
    Exact(native588,Read(".aura/workflow/plan/project.json"),"Only native Decision activation.");
    foreach(var source588 in Objects(Read("docs/discovery/qualification/m13-discovery-observation-protocol-rs584.json"),"sourceFiles"))
    {
        var path588=S(source588,"path");
        Need(AtBaselineText(pin588,path588).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path588).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged source "+path588);
    }
    foreach(var path588 in new[]{"docs/discovery/qualification/VerifyM13DiscoveryAuthority.cs","docs/discovery/qualification/m13-discovery-authority-observation-rs586.json","docs/discovery/qualification/m13-discovery-observation-protocol-rs584.json","docs/planning/decisions/m13-discovery-observation-closure-rs587.md"})
        Need(AtBaselineText(pin588,path588).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path588).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged observation authority "+path588);
    Need(File.Exists("docs/planning/decisions/m13-discovery-decision-activation-rs588.md"),"Decision activation document.");
    Console.WriteLine("MATH-RS588-DECISION-ACTIVATION|observation=done|decision=in-progress|host=unknown|migration=false|publication=false|PASS");
    return;
}

if (args is ["--m13-discovery-observation-closure"])
{
    const string pin587="3701f77c6a7abeed75fde0994c6e3a689b7d5267";
    const string receipt587=".aura/workflow/reports/RS586/attempt-001.json";
    var report587=Read(receipt587);
    Exact(AtBaseline(pin587,receipt587),report587,"Immutable Observation receipt.");
    Need(S(report587,"runId")=="RS586" && S(report587,"outcome")=="succeeded" &&
        (int?)report587["attempt"]==1 && S(report587["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report587["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report587["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        (bool?)report587["correctionMode"]==false && report587["boundaryViolations"]!.AsArray().Count==0,"Observation lineage.");
    var validation587=Objects(report587,"validations").Single(x=>S(x,"Id")=="math-rs586-discovery-authority");
    Need((int?)validation587["ExitCode"]==0 && (bool?)validation587["TimedOut"]==false &&
        (bool?)validation587["Cancelled"]==false,"Successful independent Observation.");
    var markers587=S(validation587,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).Where(x=>x.StartsWith("MATH-RS586-",StringComparison.Ordinal)).ToArray();
    Need(markers587.SequenceEqual(new[]{"MATH-RS586-NEGATIVE|substituted-capability-id|PASS","MATH-RS586-NEGATIVE|changed-protocol-pin|PASS","MATH-RS586-NEGATIVE|escalated-permission|PASS","MATH-RS586-AUTHORITY|mathSources=17|bindings=4|historicalFixtures=13|historicalMathPackages=3|upstreamBlobs=5|neutralHistoricalRefusals=4|negativeControls=3|schemaIdentity=match|host=unknown|packageReplay=false|migration=false|publication=false|PASS"},StringComparer.Ordinal),"Exact observation markers.");
    Need((bool?)Read(".workflow/runs/RS586/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS586/preparation-proof.json")["rehearsedValidationCount"]==2,"Observation preparation proof.");
    var expected587=AtBaseline(pin587,"docs/planning/backlog.json");
    Need(S(expected587,"plan_version")=="0.1.296","Canonical baseline.");
    var chunk587=Canonical(expected587).Single(x=>S(x,"id")=="M13-W01-C01");
    foreach(var path587 in new[]{"docs/discovery/qualification/VerifyM13DiscoveryAuthority.cs","docs/discovery/qualification/m13-discovery-authority-observation-rs586.json","docs/planning/decisions/m13-discovery-authority-observation-rs586.md",".aura/workflow/reports/RS586/attempt-001.json","docs/planning/decisions/m13-discovery-observation-closure-rs587.md"})
    {
        Need(File.Exists(path587) && !Objects(chunk587,"files").Any(x=>x.GetValue<string>()==path587),"New observation material "+path587);
        chunk587["files"]!.AsArray().Add(JsonValue.Create(path587));
    }
    foreach(var command587 in new[]{"dotnet run --file docs/discovery/qualification/VerifyM13DiscoveryAuthority.cs -- --check","dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-discovery-observation-closure"})
    {
        Need(!Objects(chunk587,"commands").Any(x=>x.GetValue<string>()==command587),"New observation command.");
        chunk587["commands"]!.AsArray().Add(JsonValue.Create(command587));
    }
    chunk587["readiness"]="RS586 independently verified the bounded Discovery authority observation first-pass. RS587 targets native Observation completion and Decision readiness; canonical Observation closure follows durable delivery. Current package migration and host alignment remain unqualified.";
    chunk587["refinement"]="Preserve the frozen schema and fixture identity across Math, Decision and neutral Discovery, four legacy binding identities, historical package identities and all three refusal controls. Distinguish the published neutral RS133 incompatibility from the current source-only bridge; compare unchanged reuse, a compatible Math adapter and an owner-owned proposal at Decision. Do not infer host authorization or migrate packages.";
    expected587["plan_version"]="0.1.297";
    Exact(expected587,Read("docs/planning/backlog.json"),"Canonical Observation evidence delta.");
    var native587=AtBaseline(pin587,".aura/workflow/plan/project.json");
    var nodes587=Objects(native587,"milestones").SelectMany(Walk).ToArray();
    var observation587=nodes587.Single(x=>S(x,"id")=="M13-W01-C01-T1-B");
    var decision587=nodes587.Single(x=>S(x,"id")=="M13-W01-C01-T1-C");
    Need(S(observation587,"state")=="in-progress" && S(decision587,"state")=="not-ready","Native Observation baseline.");
    observation587["state"]="done";decision587["state"]="ready";
    Exact(native587,Read(".aura/workflow/plan/project.json"),"Only Observation closure and Decision readiness.");
    foreach(var path587 in new[]{"docs/discovery/qualification/VerifyM13DiscoveryAuthority.cs","docs/discovery/qualification/m13-discovery-authority-observation-rs586.json","docs/discovery/qualification/m13-discovery-observation-protocol-rs584.json","docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json"})
        Need(AtBaselineText(pin587,path587).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path587).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged authority "+path587);
    Console.WriteLine("MATH-RS587-OBSERVATION-CLOSURE|sourcePins=17|bindings=4|fixtures=13|upstreamBlobs=5|negativeControls=3|observation=done|decision=ready|migration=false|publication=false|PASS");
    return;
}

if (args is ["--m13-discovery-observation-activation"])
{
    const string pin585="5277eb0c75a22892a8181c995db2a8dd900396c0";
    const string receipt585=".aura/workflow/reports/RS584/attempt-001.json";
    var report585=Read(receipt585);
    Exact(AtBaseline(pin585,receipt585),report585,"Immutable Question closure receipt.");
    Need(S(report585,"runId")=="RS584" && S(report585,"outcome")=="succeeded" &&
        (int?)report585["attempt"]==1 && S(report585["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report585["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report585["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report585["boundaryViolations"]!.AsArray().Count==0,"Question closure lineage.");
    var transitions585=Objects(report585["progress"]!,"transitions").ToArray();
    Need(transitions585.Length==2 &&
        transitions585.Count(x=>S(x,"id")=="M13-W01-C01-T1-A" && S(x,"beforeState")=="in-progress" && S(x,"afterState")=="done" && (bool?)x["completed"]==true)==1 &&
        transitions585.Count(x=>S(x,"id")=="M13-W01-C01-T1-B" && S(x,"beforeState")=="not-ready" && S(x,"afterState")=="ready" && (bool?)x["completed"]==false)==1,"Delivered closure and readiness.");
    Need(Objects(report585["preparationValidationEvidence"]!,"validations").Count(x=>S(x,"id")=="math-rs584-m13-discovery-question-closure")==1 &&
        (bool?)Read(".workflow/runs/RS584/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS584/preparation-proof.json")["rehearsedValidationCount"]==10,"Question closure proof.");
    Exact(AtBaseline(pin585,"docs/discovery/qualification/m13-discovery-observation-protocol-rs584.json"),Read("docs/discovery/qualification/m13-discovery-observation-protocol-rs584.json"),"Immutable observation protocol.");
    var expected585=AtBaseline(pin585,"docs/planning/backlog.json");
    Need(S(expected585,"plan_version")=="0.1.295","Canonical baseline.");
    var canonical585=Canonical(expected585).ToArray();
    var question585=canonical585.Single(x=>S(x,"id")=="M13-W01-C01-T1-A");
    var observation585=canonical585.Single(x=>S(x,"id")=="M13-W01-C01-T1-B");
    Need(S(question585,"status")=="in_progress" && question585["evidence"]!.AsArray().Count==0 && S(observation585,"status")=="planned","Canonical baseline.");
    question585["status"]="done";
    question585["evidence"]!.AsArray().Add(JsonValue.Create(receipt585));
    observation585["status"]="in_progress";
    var chunk585=canonical585.Single(x=>S(x,"id")=="M13-W01-C01");
    chunk585["files"]!.AsArray().Add(JsonValue.Create("docs/planning/decisions/m13-discovery-observation-activation-rs585.md"));
    chunk585["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-discovery-observation-activation"));
    chunk585["readiness"]="RS584 durably completed native Question and readied Observation. RS585 reconciles Question and activates Observation using the pinned finite protocol. Decision remains not-ready; current upstream authority and compatibility remain to be observed.";
    expected585["plan_version"]="0.1.296";
    Exact(expected585,Read("docs/planning/backlog.json"),"Only Question reconciliation and Observation activation.");
    var native585=AtBaseline(pin585,".aura/workflow/plan/project.json");
    var nodes585=Objects(native585,"milestones").SelectMany(Walk).ToArray();
    Need(S(nodes585.Single(x=>S(x,"id")=="M13-W01-C01-T1-A"),"state")=="done","Native Question complete.");
    var nativeObservation585=nodes585.Single(x=>S(x,"id")=="M13-W01-C01-T1-B");
    Need(S(nativeObservation585,"state")=="ready","Observation baseline.");
    nativeObservation585["state"]="in-progress";
    Exact(native585,Read(".aura/workflow/plan/project.json"),"Only native Observation activation.");
    foreach(var source585 in Objects(Read("docs/discovery/qualification/m13-discovery-observation-protocol-rs584.json"),"sourceFiles"))
    {
        var path585=S(source585,"path");
        Need(AtBaselineText(pin585,path585).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path585).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged source "+path585);
    }
    Need(File.Exists("docs/planning/decisions/m13-discovery-observation-activation-rs585.md"),"Activation document.");
    Console.WriteLine("MATH-RS585-OBSERVATION-ACTIVATION|question=done|observation=in-progress|decision=not-ready|upstream=pending|publication=false|PASS");
    return;
}

if (args is ["--m13-discovery-question-closure"])
{
    const string pin584="df6564b53c845e3f108f8fd2efacb3be0d6e0afc";
    const string receipt584=".aura/workflow/reports/RS583/attempt-001.json";
    var report584=Read(receipt584);
    Exact(AtBaseline(pin584,receipt584),report584,"Immutable Question activation receipt.");
    Need(S(report584,"runId")=="RS583" && S(report584,"outcome")=="succeeded" &&
        (int?)report584["attempt"]==1 && S(report584["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report584["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report584["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report584["boundaryViolations"]!.AsArray().Count==0,"Question activation lineage.");
    Need(Objects(report584["progress"]!,"transitions").Count(x=>S(x,"id")=="M13-W01-C01-T1-A" && S(x,"afterState")=="in-progress")==1 &&
        Objects(report584["preparationValidationEvidence"]!,"validations").Count(x=>S(x,"id")=="math-rs583-m13-discovery-authority-question")==1 &&
        (bool?)Read(".workflow/runs/RS583/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS583/preparation-proof.json")["rehearsedValidationCount"]==10,"Delivered Question activation.");
    var protocol584=Read("docs/discovery/qualification/m13-discovery-observation-protocol-rs584.json");
    Need((int?)protocol584["schemaVersion"]==1 && S(protocol584,"baselineCommit")==pin584 &&
        S(protocol584,"upstreamDisposition")=="pending-observation","Protocol identity.");
    string[] paths584=["docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json","docs/discovery/qualification/m8-selected-clr-bindings.json","docs/discovery/interop/decision-1.0.0-draft.1/source.json","docs/discovery/interop/decision-1.0.0-draft.1/manifest.schema.json","docs/discovery/interop/decision-1.0.0-draft.1/conformance.json","docs/discovery/qualification/m8-portable-discovery-bundle.md","docs/discovery/qualification/GenerateM8DiscoveryManifest.cs","docs/discovery/qualification/GenerateM8MathSkill.cs","docs/discovery/qualification/GenerateM8SkillReference.cs","docs/discovery/qualification/GenerateM8SkillVersion.cs","docs/discovery/qualification/ExportM8PortableDiscoverySkill.cs","docs/discovery/qualification/ValidatePortableProtocol.cs","tools/dw.tools.math.discovery-bindings/Program.cs","src/projects/dw.tools.math.composition/MathCapabilityCatalog.cs","docs/discovery/README.md","docs/discovery/agent-surface-candidates.json"];
    var files584=Objects(protocol584,"sourceFiles").ToArray();
    Need(files584.Select(x=>S(x,"path")).SequenceEqual(paths584,StringComparer.Ordinal),"Exact source roster.");
    string[] blobs584=["065d492925b67b327b28f9a8dc22620351b46bfb","c4a1b2b55a7f67c644efd314ff76c1ab24a8d717","37d3010858063d3b236f46ca48f5ec84dbe203f7","1337e7bbca97c6eeb6de688b98a391101b9ef6d5","1a64ff5bf3d11862b6f575b9aeeef0e3a905cc14","4623cc9fd34208b4ef78779ef20f306ee6e5f2a3","162d837a0f2b0199032f74c1d54ad9c5df357252","1097b04529c4d0412114e15fbeeb767a6d997a34","2f3df0582f404b386b466d32b6bcc3e933522575","444079690bf0e57a766eb7ed7625b028aeef9143","6d8bc1162811f894dcfb65ab94e57b71042d052d","5c4ec6a7c97c9c5671c0f682db125756efed0b36","cd589183991774d1560129139f903dc8112c74b3","a55ba62a4c44c02356c02bba8b3201e3274d0224","23a7b4ea85f3b234bee92b51d854515e9be2dd89","480e7e222b36e2b390706b1f13d7e4016fda0f12","e6f1a0744b50db96c49a4d0bb5ebf588acd2ba93"];
    Need(files584.Select(x=>S(x,"gitBlobSha")).SequenceEqual(blobs584,StringComparer.Ordinal),"Pinned blob roster.");
    foreach(var path584 in paths584)
        Need(AtBaselineText(pin584,path584).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path584).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged source "+path584);
    var bindings584=Objects(Read(paths584[2]),"bindings").ToArray();
    var pins584=Objects(protocol584,"bindings").ToArray();
    Need(pins584.Length==4 && bindings584.Length==4,"Binding roster.");
    for(int i584=0;i584<4;i584++)
    {
        foreach(var key584 in new[]{"capabilityId","fingerprint","exposure","brokerReady"})
            Exact(bindings584[i584][key584],pins584[i584][key584],"Binding pin "+key584);
        Need(S(pins584[i584],"exposure")=="AgentCallable" && (bool?)pins584[i584]["brokerReady"]==false,"Permission boundary.");
    }
    var fixtures584=Objects(Read(paths584[5]),"cases").ToArray();
    var cases584=Objects(protocol584,"fixtures").ToArray();
    Need(fixtures584.Length==13 && cases584.Length==13 && cases584.Count(x=>(bool?)x["accept"]==true)==2,"Fixture roster.");
    for(int i584=0;i584<13;i584++)
        foreach(var key584 in new[]{"name","accept"})Exact(fixtures584[i584][key584],cases584[i584][key584],"Fixture pin "+key584);
    var packages584=Objects(protocol584,"packages").ToArray();
    Need(packages584.Length==3 && packages584.All(x=>File.ReadAllText(paths584[6]).Contains("| `"+S(x,"id")+"` | `"+S(x,"version")+"` | `"+S(x,"sha256")+"` |",StringComparison.Ordinal)),"Historical package roster.");
    var pinProtocol584=protocol584["protocol"]!;
    Need(S(pinProtocol584,"id")=="dw.discovery" && S(pinProtocol584,"version")=="1.0.0-draft.1" &&
        (int?)pinProtocol584["manifestSchema"]==2 && S(pinProtocol584,"sourceCommit")=="5d3af8580ea984425b314d589def18e031172c2c","Protocol pin.");
    Need(Objects(protocol584,"negativeControls").Select(x=>x.GetValue<string>()).SequenceEqual(new[]{"substituted-capability-id","changed-protocol-pin","escalated-permission"},StringComparer.Ordinal),"Required Observation controls.");
    var expected584=AtBaseline(pin584,"docs/planning/backlog.json");
    Need(S(expected584,"plan_version")=="0.1.294","Canonical baseline.");
    var chunk584=Canonical(expected584).Single(x=>S(x,"id")=="M13-W01-C01");
    foreach(var path584 in new[]{"docs/planning/decisions/m13-discovery-observation-protocol-rs584.md","docs/discovery/qualification/m13-discovery-observation-protocol-rs584.json"})chunk584["files"]!.AsArray().Add(JsonValue.Create(path584));
    chunk584["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-discovery-question-closure"));
    chunk584["readiness"]="RS583 delivered Question activation and scoped authority criteria. RS584 targets native Question completion and Observation readiness using a pinned finite protocol. Canonical Question closure and Observation activation follow durable delivery; upstream compatibility is not yet established.";
    chunk584["refinement"]="Observe the 17 pinned Math source identities, four selected CLR fingerprints, 13 fixture expected outcomes, three historical private archive identities and current upstream owner evidence. Validate exact identities and three negative controls without replay, arbitrary execution or publication. Record unresolved upstream facts and compare reuse, compatible adaptation and owner-owned alternatives only after observation.";
    expected584["plan_version"]="0.1.295";
    Exact(expected584,Read("docs/planning/backlog.json"),"Canonical Question evidence delta.");
    var native584=AtBaseline(pin584,".aura/workflow/plan/project.json");
    var nodes584=Objects(native584,"milestones").SelectMany(Walk).ToArray();
    var question584=nodes584.Single(x=>S(x,"id")=="M13-W01-C01-T1-A");
    var observation584=nodes584.Single(x=>S(x,"id")=="M13-W01-C01-T1-B");
    Need(S(question584,"state")=="in-progress" && S(observation584,"state")=="not-ready","Native Question baseline.");
    question584["state"]="done";observation584["state"]="ready";
    Exact(native584,Read(".aura/workflow/plan/project.json"),"Only Question closure and Observation readiness.");
    Need(File.Exists("docs/planning/decisions/m13-discovery-observation-protocol-rs584.md"),"Observation protocol document.");
    Console.WriteLine("MATH-RS584-QUESTION-CLOSURE|sourcePins=17|bindings=4|fixtures=13|historicalPackages=3|question=done|observation=ready|upstream=pending|publication=false|PASS");
    return;
}

if (args is ["--m13-discovery-authority-question"])
{
    const string pin583="9a4a8e38747897e2de6f31cbb29b40c61f96d193";
    const string receipt583=".aura/workflow/reports/RS582/attempt-001.json";
    var report583=Read(receipt583);
    Exact(AtBaseline(pin583,receipt583),report583,"Immutable readiness receipt.");
    Need(S(report583,"runId")=="RS582" && S(report583,"outcome")=="succeeded" &&
        (int?)report583["attempt"]==1 && S(report583["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report583["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report583["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        (bool?)report583["correctionMode"]==false && report583["boundaryViolations"]!.AsArray().Count==0,"Readiness lineage.");
    string[] ids583=["M13","M13-W01","M13-W01-C01","M13-W01-C01-T1","M13-W01-C01-T1-A"];
    var transitions583=Objects(report583["progress"]!,"transitions").ToArray();
    Need(transitions583.Length==ids583.Length && ids583.All(id=>transitions583.Count(x=>S(x,"id")==id && S(x,"beforeState")=="not-ready" && S(x,"afterState")=="ready" && (bool?)x["completed"]==false)==1),"Delivered readiness.");
    Need(Objects(report583["preparationValidationEvidence"]!,"validations").Count(x=>S(x,"id")=="math-rs582-m13-discovery-authority-readiness")==1 &&
        (bool?)Read(".workflow/runs/RS582/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS582/preparation-proof.json")["rehearsedValidationCount"]==10,"Readiness proof.");
    var expected583=AtBaseline(pin583,"docs/planning/backlog.json");
    Need(S(expected583,"plan_version")=="0.1.293","Canonical baseline.");
    var canonical583=Canonical(expected583).ToArray();
    Need(S(canonical583.Single(x=>S(x,"id")=="M12"),"status")=="done","M12 canonical completion.");
    foreach(var id583 in ids583)
    {
        var node583=canonical583.Single(x=>S(x,"id")==id583);
        Need(S(node583,"status")=="planned","Canonical activation baseline "+id583);
        node583["status"]="in_progress";
    }
    var chunk583=canonical583.Single(x=>S(x,"id")=="M13-W01-C01");
    chunk583["files"]!.AsArray().Add(JsonValue.Create("docs/planning/decisions/m13-discovery-authority-question-rs583.md"));
    chunk583["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-discovery-authority-question"));
    chunk583["readiness"]="RS582 delivered native M13 Question readiness and canonical M12 completion. RS583 activates the M13/W01/C01 Question scope and records the finite inventory question and authority boundaries. Observation and Decision remain not-ready.";
    chunk583["refinement"]="Compare pinned M8 sources, protocol schema and conformance fixtures, four capability and CLR fingerprint identities, historical portable bundle/package identities and current owning dw.discovery/AURA contract evidence. Evaluate reuse unchanged, a compatible adapter, or a separately owned upstream proposal; no silent upgrade or sibling mutation. Use source and metadata-only observation, independent identity and refusal checks, and explicit unknown dispositions. Complete safe API introspection remains C02.";
    expected583["plan_version"]="0.1.294";
    Exact(expected583,Read("docs/planning/backlog.json"),"Only canonical Question activation and refinement.");
    var native583=AtBaseline(pin583,".aura/workflow/plan/project.json");
    var nodes583=Objects(native583,"milestones").SelectMany(Walk).ToArray();
    foreach(var id583 in ids583)
    {
        var node583=nodes583.Single(x=>S(x,"id")==id583);
        Need(S(node583,"state")=="ready","Native activation baseline "+id583);
        node583["state"]="in-progress";
    }
    Exact(native583,Read(".aura/workflow/plan/project.json"),"Only native Question activation.");
    foreach(var path583 in new[]{"docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json","docs/discovery/qualification/m8-selected-clr-bindings.json","docs/discovery/interop/decision-1.0.0-draft.1/source.json","docs/discovery/interop/decision-1.0.0-draft.1/manifest.schema.json","docs/discovery/interop/decision-1.0.0-draft.1/conformance.json","docs/discovery/qualification/GenerateM8DiscoveryManifest.cs","docs/discovery/qualification/GenerateM8MathSkill.cs","docs/discovery/qualification/ExportM8PortableDiscoverySkill.cs","tools/dw.tools.math.discovery-bindings/Program.cs","src/projects/dw.tools.math.composition/MathCapabilityCatalog.cs","docs/discovery/qualification/m8-portable-discovery-bundle.md"})
        Need(AtBaselineText(pin583,path583).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path583).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged authority "+path583);
    Need(File.Exists("docs/planning/decisions/m13-discovery-authority-question-rs583.md"),"Question document.");
    Console.WriteLine("MATH-RS583-M13-QUESTION|nativeQuestion=in-progress|canonicalQuestion=in_progress|observation=not-ready|decision=not-ready|productionChanged=false|publication=false|PASS");
    return;
}

if (args is ["--m13-discovery-authority-readiness"])
{
    const string pin582="9d09417d415aa9afcb52bcfcc912e1e67f787b62";
    const string receipt582=".aura/workflow/reports/RS581/attempt-001.json";
    var report582=Read(receipt582);
    Exact(AtBaseline(pin582,receipt582),report582,"Immutable M12 receipt.");
    Need(S(report582,"runId")=="RS581" && S(report582,"outcome")=="succeeded" &&
        (int?)report582["attempt"]==1 && S(report582["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report582["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report582["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        (bool?)report582["correctionMode"]==false && report582["boundaryViolations"]!.AsArray().Count==0,
        "M12 closure lineage.");
    Need(Objects(report582["progress"]!,"completions").Count(x=>S(x,"id")=="M12" && S(x,"afterState")=="done" && (bool?)x["completed"]==true)==1,"Delivered native M12 closure.");
    Need(Objects(report582["preparationValidationEvidence"]!,"validations").Count(x=>S(x,"id")=="math-rs581-m12-milestone-closure")==1 &&
        (bool?)Read(".workflow/runs/RS581/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS581/preparation-proof.json")["rehearsedValidationCount"]==10,"M12 closure proof.");
    var expected582=AtBaseline(pin582,"docs/planning/backlog.json");
    Need(S(expected582,"plan_version")=="0.1.292","Canonical baseline.");
    var canonical582=Canonical(expected582).ToArray();
    var release582=canonical582.Single(x=>S(x,"id")=="M12");
    Need(S(release582,"status")=="in_progress" && release582["evidence"]!.AsArray().Count==0,"M12 canonical baseline.");
    release582["status"]="done";
    release582["evidence"]!.AsArray().Add(JsonValue.Create(receipt582));
    var chunk582=canonical582.Single(x=>S(x,"id")=="M13-W01-C01");
    Need(S(chunk582,"status")=="planned" && chunk582["files"]!.AsArray().Count==0,"C01 planned baseline.");
    chunk582["files"]!.AsArray().Add(JsonValue.Create("docs/planning/decisions/m13-discovery-authority-readiness-rs582.md"));
    chunk582["readiness"]="M12 is durably closed by RS581. RS582 reconciles canonical M12 and targets native M13/W01/C01 Question readiness; canonical M13 remains planned until delivered readiness is reconciled. Begin with a bounded inventory and protocol authority question, not a generator rewrite or new capability admission.";
    chunk582["refinement"]="Reuse the M8 source-qualified generator, manifest, selected CLR bindings, catalog, portable exporter and existing C# validators. Pin the Decision-derived dw.discovery/1.0.0-draft.1 schema 2 and thirteen conformance fixtures, four admitted IDs and historical bundles. Compare current owning dw.discovery/AURA contract evidence by pinned repository revisions; record unresolved facts and request owner alignment without sibling mutations or inferred adoption. Complete safe API introspection remains C02, with no arbitrary execution, automatic exposure or BrokerReady escalation.";
    expected582["plan_version"]="0.1.293";
    Exact(expected582,Read("docs/planning/backlog.json"),"Only canonical M12 reconciliation and C01 refinement.");
    var native582=AtBaseline(pin582,".aura/workflow/plan/project.json");
    var nodes582=Objects(native582,"milestones").SelectMany(Walk).ToArray();
    Need(S(nodes582.Single(x=>S(x,"id")=="M12"),"state")=="done","Native M12 done.");
    foreach(var id582 in new[]{"M13","M13-W01","M13-W01-C01","M13-W01-C01-T1","M13-W01-C01-T1-A"})
    {
        var node582=nodes582.Single(x=>S(x,"id")==id582);
        Need(S(node582,"state")=="not-ready","Native readiness baseline "+id582);
        node582["state"]="ready";
    }
    Exact(native582,Read(".aura/workflow/plan/project.json"),"Only bounded M13 Question readiness.");
    foreach(var path582 in new[]{"docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json","docs/discovery/interop/decision-1.0.0-draft.1/source.json","docs/discovery/interop/decision-1.0.0-draft.1/manifest.schema.json","docs/discovery/interop/decision-1.0.0-draft.1/conformance.json","docs/discovery/qualification/GenerateM8DiscoveryManifest.cs","docs/discovery/qualification/GenerateM8MathSkill.cs","docs/discovery/qualification/ExportM8PortableDiscoverySkill.cs","tools/dw.tools.math.discovery-bindings/Program.cs","src/projects/dw.tools.math.composition/MathCapabilityCatalog.cs"})
        Need(AtBaselineText(pin582,path582).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path582).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged M8 authority "+path582);
    var manifest582=Read("docs/discovery/qualification/m8-discovery-manifest.json");
    Need(S(manifest582,"protocolId")=="dw.discovery" && S(manifest582,"protocolVersion")=="1.0.0-draft.1" &&
        (int?)manifest582["schemaVersion"]==2 &&
        Objects(manifest582,"capabilities").Select(x=>S(x,"capabilityId")).Order(StringComparer.Ordinal).SequenceEqual(
            new[]{"math.ir.canonical.encode","math.ir.hash.semantic","math.quantity.exact-pipeline.evaluate","math.replay.try-evaluate"},StringComparer.Ordinal) &&
        manifest582["brokerCandidateIds"]!.AsArray().Count==0,"Preserved selected Discovery authority.");
    Exact(manifest582,Read(".agents/skills/dw-tools-math/references/manifest.json"),"Canonical and bundled manifest parity.");
    Need(File.Exists("docs/planning/decisions/m13-discovery-authority-readiness-rs582.md"),"Readiness document.");
    Console.WriteLine("MATH-RS582-M13-READINESS|canonicalM12=done|question=ready|capabilities=4|brokerReady=0|productionChanged=false|publication=false|PASS");
    return;
}

if (args is ["--m12-milestone-closure"])
{
    const string pin581="caec219b54c14f82d1f629f90b81c627809de08d";
    const string receipt581=".aura/workflow/reports/RS580/attempt-001.json";
    foreach(var (run581,wp581,validation581,failures581) in new[]{
        ("RS476","M12-W01","math-rs476-m12-engineering-baseline-work-package-closure",1),
        ("RS580","M12-W02","math-rs580-m12-modernization-work-package-closure",0)})
    {
        var path581=".aura/workflow/reports/"+run581+"/attempt-001.json";
        var report581=Read(path581);
        Exact(AtBaseline(pin581,path581),report581,"Immutable work package receipt "+run581);
        var lineage581=report581["priorInvocationFailures"]!;
        Need(S(report581,"runId")==run581 && S(report581,"outcome")=="succeeded" &&
            (int?)report581["attempt"]==1 && S(report581["executor"]!,"toolVersion")=="0.1.82" &&
            (int?)lineage581["count"]==failures581 && (int?)lineage581["preparationFailureCount"]==failures581 &&
            (int?)lineage581["allocatedAttemptFailureCount"]==0 &&
            (bool?)lineage581["firstPassSucceeded"]==(failures581==0) &&
            (bool?)report581["correctionMode"]==false && report581["boundaryViolations"]!.AsArray().Count==0 &&
            S(report581["preparationValidationEvidence"]!,"mode")=="reused" &&
            Objects(report581["preparationValidationEvidence"]!,"validations").Count(x=>S(x,"id")==validation581)==1,
            "Work package closure lineage "+run581);
        var transition581=Objects(report581["progress"]!,"completions").Single(x=>S(x,"id")==wp581);
        Need(S(transition581,"afterState")=="done" && (bool?)transition581["completed"]==true,"Completed work package "+wp581);
        var proof581=Read(".workflow/runs/"+run581+"/preparation-proof.json");
        Need((bool?)proof581["payloadCompiled"]==true && (int?)proof581["rehearsedValidationCount"]==10,"Preparation proof "+run581);
    }
    var expected581=AtBaseline(pin581,"docs/planning/backlog.json");
    Need(S(expected581,"plan_version")=="0.1.291","Canonical baseline.");
    var canonical581=Canonical(expected581).ToArray();
    var release581=canonical581.Single(x=>S(x,"id")=="M12");
    Need(S(release581,"status")=="in_progress" && S(release581,"gate")=="G-M12","Milestone baseline.");
    Need(Objects(release581,"depends_on").Select(x=>x.GetValue<string>()).SequenceEqual(new[]{"M10","M11"},StringComparer.Ordinal),"Gate prerequisites.");
    foreach(var id581 in new[]{"M10","M11","M12-W01"})
        Need(S(canonical581.Single(x=>S(x,"id")==id581),"status")=="done","Completed prerequisite "+id581);
    var required581=Objects(release581,"required_chunks").Select(x=>x.GetValue<string>()).ToArray();
    string[] phases581=["M12-W01-C01","M12-W01-C02","M12-W01-C03","M12-W02-C01","M12-W02-C02","M12-W02-C03","M12-W02-C04"];
    string[] runs581=["RS446","RS453","RS475","RS493","RS528","RS560","RS579"];
    Need(required581.SequenceEqual(phases581,StringComparer.Ordinal),"Exact G-M12 phase roster.");
    for(int i581=0;i581<phases581.Length;i581++)
    {
        var phase581=canonical581.Single(x=>S(x,"id")==phases581[i581]);
        var path581=".aura/workflow/reports/"+runs581[i581]+"/attempt-001.json";
        Need(S(phase581,"status")=="done" && Objects(phase581,"evidence").Select(x=>x.GetValue<string>()).SequenceEqual(new[]{path581},StringComparer.Ordinal),"Phase evidence "+phases581[i581]);
        var report581=Read(path581);
        Exact(AtBaseline(pin581,path581),report581,"Immutable phase receipt "+runs581[i581]);
        Need(S(report581,"runId")==runs581[i581] && S(report581,"outcome")=="succeeded" &&
            Objects(report581["progress"]!,"completions").Count(x=>S(x,"id")==phases581[i581] && S(x,"afterState")=="done" && (bool?)x["completed"]==true)==1,"Delivered phase closure "+phases581[i581]);
    }
    var work581=canonical581.Single(x=>S(x,"id")=="M12-W02");
    Need(S(work581,"status")=="in_progress" && work581["evidence"]!.AsArray().Count==0,"Canonical work package baseline.");
    work581["status"]="done";
    work581["evidence"]!.AsArray().Add(JsonValue.Create(receipt581));
    var chunk581=canonical581.Single(x=>S(x,"id")=="M12-W02-C04");
    chunk581["files"]!.AsArray().Add(JsonValue.Create("docs/planning/decisions/m12-milestone-closure-rs581.md"));
    chunk581["readiness"]="RS580 durably completed native M12-W02; canonical work package completion is reconciled. RS581 targets native G-M12 milestone closure from both work package receipts and all seven qualified phases. Canonical release reconciliation follows durable delivery.";
    expected581["plan_version"]="0.1.292";
    Exact(expected581,Read("docs/planning/backlog.json"),"Only canonical work package reconciliation.");
    var native581=AtBaseline(pin581,".aura/workflow/plan/project.json");
    var nodes581=Objects(native581,"milestones").SelectMany(Walk).ToArray();
    foreach(var id581 in new[]{"M10","M11","M12-W01","M12-W02"}.Concat(phases581))
        Need(S(nodes581.Single(x=>S(x,"id")==id581),"state")=="done","Native gate prerequisite "+id581);
    Need(nodes581.Where(x=>S(x,"id").StartsWith("M12-",StringComparison.Ordinal)).All(x=>S(x,"state")=="done"),"All native M12 descendants complete.");
    var milestone581=nodes581.Single(x=>S(x,"id")=="M12");
    Need(S(milestone581,"state")=="in-progress" && S(nodes581.Single(x=>S(x,"id")=="M13"),"state")=="not-ready","Native milestone baseline.");
    milestone581["state"]="done";
    Exact(native581,Read(".aura/workflow/plan/project.json"),"Only native M12 closure.");
    Need(File.Exists("docs/planning/decisions/m12-milestone-closure-rs581.md"),"Closure document.");
    Console.WriteLine("MATH-RS581-M12-CLOSURE|phaseReceipts=7|workPackageReceipts=2|canonicalWorkPackage=done|nativeMilestone=done|canonicalReconciliation=pending|publication=false|PASS");
    return;
}

if (args is ["--m12-modernization-work-package-closure"])
{
    const string pin580="ece9d5cb7b697e5b1d1e3159d1992e61fb75f514";
    const string receipt580=".aura/workflow/reports/RS579/attempt-001.json";
    foreach(var (run580,phase580,validation580) in new[]{
        ("RS493","M12-W02-C01","math-rs493-m12-rational-hot-path-verification-closure"),
        ("RS528","M12-W02-C02","math-rs528-m12-kernels-verification-closure"),
        ("RS560","M12-W02-C03","math-rs560-m12-ir-codecs-language-verification-closure"),
        ("RS579","M12-W02-C04","math-rs579-m12-aot-modernized-verification-closure")})
    {
        var path580=".aura/workflow/reports/"+run580+"/attempt-001.json";
        var report580=Read(path580);
        Exact(AtBaseline(pin580,path580),report580,"Immutable closure receipt "+run580);
        Need(S(report580,"runId")==run580 && S(report580,"outcome")=="succeeded" &&
            (int?)report580["attempt"]==1 && S(report580["executor"]!,"toolVersion")=="0.1.82" &&
            (int?)report580["priorInvocationFailures"]!["count"]==0 &&
            (bool?)report580["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
            report580["boundaryViolations"]!.AsArray().Count==0 &&
            S(report580["preparationValidationEvidence"]!,"mode")=="reused" &&
            Objects(report580["preparationValidationEvidence"]!,"validations").Count(x=>S(x,"id")==validation580)==1,
            "Closure lineage "+run580);
        foreach(var id580 in new[]{phase580,phase580+"-T1",phase580+"-T1-V"})
        {
            var transition580=Objects(report580["progress"]!,"transitions").Single(x=>S(x,"id")==id580);
            Need(S(transition580,"afterState")=="done" && (bool?)transition580["completed"]==true,"Completed node "+id580);
        }
        var proof580=Read(".workflow/runs/"+run580+"/preparation-proof.json");
        Need((bool?)proof580["payloadCompiled"]==true && (int?)proof580["rehearsedValidationCount"]==10,"Preparation proof "+run580);
    }
    var expected580=AtBaseline(pin580,"docs/planning/backlog.json");
    Need(S(expected580,"plan_version")=="0.1.290","Canonical baseline.");
    var canonical580=Canonical(expected580).ToArray();
    var chunk580=canonical580.Single(x=>S(x,"id")=="M12-W02-C04");
    foreach(var id580 in new[]{"M12-W02-C04","M12-W02-C04-T1","M12-W02-C04-T1-V"})
    {
        var node580=canonical580.Single(x=>S(x,"id")==id580);
        Need(S(node580,"status")=="in_progress" && node580["evidence"]!.AsArray().Count==0,"Canonical closure baseline "+id580);
        node580["status"]="done";
        node580["evidence"]!.AsArray().Add(JsonValue.Create(receipt580));
    }
    chunk580["files"]!.AsArray().Add(JsonValue.Create("docs/planning/decisions/m12-modernization-work-package-closure-rs580.md"));
    chunk580["readiness"]="RS579 durably completed native C04; canonical C04 lifecycle is reconciled. RS580 targets native M12-W02 closure from all four phase receipts. Canonical work package reconciliation follows durable delivery; M12 milestone gate remains separate.";
    chunk580["refinement"]="Preserve the measured and bounded modernization acceptance from RS493, RS528, RS560 and RS579, including five admitted improvements, retained evidence limitations, rejected and deferred candidates, scoped API/Discovery parity and selected source-consumer AOT/trimming. No publication, complete API/ABI coverage or broader compatibility guarantee.";
    expected580["plan_version"]="0.1.291";
    Exact(expected580,Read("docs/planning/backlog.json"),"Only canonical C04 reconciliation and evidence.");
    var native580=AtBaseline(pin580,".aura/workflow/plan/project.json");
    var nodes580=Objects(native580,"milestones").SelectMany(Walk).ToArray();
    foreach(var id580 in new[]{"M12-W02-C01","M12-W02-C02","M12-W02-C03","M12-W02-C04"})
        Need(S(nodes580.Single(x=>S(x,"id")==id580),"state")=="done","Native phase completion "+id580);
    var work580=nodes580.Single(x=>S(x,"id")=="M12-W02");
    Need(S(work580,"state")=="in-progress","Native work package baseline.");
    work580["state"]="done";
    Exact(native580,Read(".aura/workflow/plan/project.json"),"Only native M12-W02 closure.");
    Need(File.Exists("docs/planning/decisions/m12-modernization-work-package-closure-rs580.md"),"Closure document.");
    Console.WriteLine("MATH-RS580-MODERNIZATION-CLOSURE|phaseReceipts=4|canonicalC04=done|nativeWorkPackage=done|milestoneGate=pending|publication=false|PASS");
    return;
}

if (args is ["--m12-aot-modernized-verification-closure"])
{
    const string pin579="dfbcd6a308f717923e523b0ca4115e694ef0b8d1";
    foreach(var (run579,attempt579,failures579,prep579,allocated579) in new[]{("RS563",1,0,0,0),("RS565",1,0,0,0),("RS568",1,0,0,0),("RS569",1,0,0,0),("RS570",1,0,0,0),("RS571",1,0,0,0),("RS572",1,0,0,0),("RS573",1,0,0,0),("RS574",2,1,0,1),("RS575",2,2,1,1),("RS576",1,0,0,0),("RS577",1,0,0,0),("RS578",2,1,0,1)})
    {
        var path579=$".aura/workflow/reports/{run579}/attempt-{attempt579:000}.json";
        var report579=Read(path579);
        Exact(AtBaseline(pin579,path579),report579,"Immutable receipt "+run579);
        var lineage579=report579["priorInvocationFailures"]!;
        Need(S(report579,"runId")==run579 && S(report579,"outcome")=="succeeded" &&
            (int?)report579["attempt"]==attempt579 && S(report579["executor"]!,"toolVersion")=="0.1.82" &&
            (int?)lineage579["count"]==failures579 && (int?)lineage579["preparationFailureCount"]==prep579 &&
            (int?)lineage579["allocatedAttemptFailureCount"]==allocated579 && (bool?)lineage579["firstPassSucceeded"]==(failures579==0) &&
            (bool?)report579["correctionMode"]==(attempt579==2) && (int?)report579["correctionSourceAttempt"]==(attempt579==2?(int?)1:null) &&
            report579["boundaryViolations"]!.AsArray().Count==0,"Receipt lineage "+run579);
    }
    var retained579=Read(".aura/workflow/reports/RS578/attempt-002.json");
    var result579=Objects(retained579,"validations").Single(x=>S(x,"Id")=="math-rs578-retained-regression");
    Need((int?)result579["ExitCode"]==0 && (bool?)result579["TimedOut"]==false && (bool?)result579["Cancelled"]==false,"Retained regression result.");
    var markers579=S(result579,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).Where(x=>x.StartsWith("MATH-RS578-",StringComparison.Ordinal)).ToArray();
    Need(markers579.SequenceEqual(new[]{"MATH-RS578-NEGATIVE|altered-assembly-digest|PASS","MATH-RS578-NEGATIVE|missing-project|PASS","MATH-RS578-NEGATIVE|altered-trx-digest|PASS","MATH-RS578-NEGATIVE|altered-test-outcome|PASS","MATH-RS578-NEGATIVE|missing-test-project|PASS","MATH-RS578-RETAINED-REGRESSION|projects=24|testProjects=11|focusedProjects=4|focusedClasses=18|focusedPassed=140|fullPassed=2755|historicalPassed=2722|trxFiles=15|negativeControls=5|rebuild=false|replay=false|publication=false|PASS"},StringComparer.Ordinal),"Exact final regression markers.");
    Need(Objects(Read(".aura/workflow/reports/RS576/attempt-001.json")["progress"]!,"completions").Count(x=>S(x,"id")=="M12-W02-C04-T1-G")==1,"GREEN closure.");
    Need(Objects(Read(".aura/workflow/reports/RS577/attempt-001.json")["progress"]!,"transitions").Count(x=>S(x,"id")=="M12-W02-C04-T1-V" && S(x,"afterState")=="in-progress")==1,"VERIFY activation.");
    var expected579=AtBaseline(pin579,"docs/planning/backlog.json");
    Need(S(expected579,"plan_version")=="0.1.289","Canonical baseline.");
    var chunk579=Canonical(expected579).Single(x=>S(x,"id")=="M12-W02-C04");
    foreach(var path579 in new string[]{".aura/workflow/reports/RS577/attempt-001.json",".aura/workflow/reports/RS578/attempt-002.json","docs/engineering/m12-modernized-regression-evidence-rs571.json","docs/planning/decisions/m12-modernized-regression-retained-verification-rs578.md","docs/planning/decisions/m12-aot-modernized-verification-closure-rs579.md"})
    {
        Need(File.Exists(path579) && !Objects(chunk579,"files").Any(x=>x.GetValue<string>()==path579),"New closure material "+path579);
        chunk579["files"]!.AsArray().Add(JsonValue.Create(path579));
    }
    foreach(var command579 in new string[]{"dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-modernized-final-regression","dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m12-aot-modernized-verification-closure"})
    {
        Need(!Objects(chunk579,"commands").Any(x=>x.GetValue<string>()==command579),"New closure command.");
        chunk579["commands"]!.AsArray().Add(JsonValue.Create(command579));
    }
    chunk579["readiness"]="RS578 independently verified retained regression evidence after one allocated failure. RS579 targets native VERIFY, task and C04 completion; canonical lifecycle reconciliation follows durable delivery.";
    chunk579["refinement"]="Preserve 24 assembly identities, 15 TRX identities, 140 focused and 2755 full passing tests, five admitted improvements, thirteen diagnostic package candidates, scoped API and Discovery parity, and bounded win-x64 source-consumer AOT/trimming observations. Preserve four failure events from RS574, RS575 and RS578, retained evidence limitations and all rejected or deferred candidates. No new measurement, replay, production change, publication or broader compatibility claim.";
    expected579["plan_version"]="0.1.290";
    Exact(expected579,Read("docs/planning/backlog.json"),"Canonical closure evidence delta.");
    var native579=AtBaseline(pin579,".aura/workflow/plan/project.json");
    var nodes579=Objects(native579,"milestones").SelectMany(Walk).ToArray();
    foreach(var id579 in new string[]{"M12-W02-C04-T1-V","M12-W02-C04-T1","M12-W02-C04"})
    {
        var node579=nodes579.Single(x=>S(x,"id")==id579);
        Need(S(node579,"state")=="in-progress","Native closure baseline "+id579);
        node579["state"]="done";
    }
    Exact(native579,Read(".aura/workflow/plan/project.json"),"Only bounded C04 closure.");
    foreach(var path579 in new[]{"docs/engineering/VerifyM12RetainedBenchmark.cs","docs/engineering/m12-modernized-regression-evidence-rs571.json","docs/engineering/ProbeM12QuantitiesCompatibility.cs","docs/engineering/m12-modernized-package-evidence-rs573.json","docs/planning/decisions/m12-aot-trimming-support-disposition-rs569.md","docs/planning/decisions/m12-modernized-performance-comparison-rs572.md","docs/planning/decisions/m12-aot-modernized-green-closure-rs576.md","docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json","docs/discovery/agent-surface-candidates.json"})
        Need(AtBaselineText(pin579,path579).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path579).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged authority "+path579);
    Console.WriteLine("MATH-RS579-C04-CLOSURE|focusedPassed=140|fullPassed=2755|assemblies=24|trxFiles=15|negativeControls=5|nativeVerification=done|nativeTask=done|nativePhase=done|canonicalReconciliation=pending|publication=false|PASS");
    return;
}

if (args is ["--m12-aot-modernized-verification-activation"])
{
    const string pin577="eeee54912d8506bb272fd27988f77f17d36f62a6";
    const string receipt577=".aura/workflow/reports/RS576/attempt-001.json";
    var report577=Read(receipt577);
    Exact(AtBaseline(pin577,receipt577),report577,"Immutable RS576 receipt.");
    Need(S(report577,"runId")=="RS576" && S(report577,"outcome")=="succeeded" &&
        (int?)report577["attempt"]==1 && S(report577["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report577["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report577["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        (int?)report577["priorInvocationFailures"]!["preparationFailureCount"]==0 && (int?)report577["priorInvocationFailures"]!["allocatedAttemptFailureCount"]==0 &&
        (bool?)report577["correctionMode"]==false && report577["boundaryViolations"]!.AsArray().Count==0,"RS576 lineage.");
    var transitions577=Objects(report577["progress"]!,"transitions").ToArray();
    Need(transitions577.Length==2 &&
        transitions577.Any(x=>S(x,"id")=="M12-W02-C04-T1-G" && S(x,"beforeState")=="in-progress" && S(x,"afterState")=="done" && (bool?)x["completed"]==true) &&
        transitions577.Any(x=>S(x,"id")=="M12-W02-C04-T1-V" && S(x,"beforeState")=="not-ready" && S(x,"afterState")=="ready" && (bool?)x["completed"]==false),"Delivered GREEN closure.");
    Need(Objects(report577["preparationValidationEvidence"]!,"validations").Any(x=>S(x,"id")=="math-rs576-m12-aot-modernized-green-closure") &&
        (bool?)Read(".workflow/runs/RS576/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS576/preparation-proof.json")["rehearsedValidationCount"]==10,"GREEN closure proof.");
    var expected577=AtBaseline(pin577,"docs/planning/backlog.json");
    Need(S(expected577,"plan_version")=="0.1.288","Canonical baseline.");
    var chunk577=Canonical(expected577).Single(x=>S(x,"id")=="M12-W02-C04");
    var red577=Canonical(expected577).Single(x=>S(x,"id")=="M12-W02-C04-T1-R");
    var green577=Canonical(expected577).Single(x=>S(x,"id")=="M12-W02-C04-T1-G");
    var verify577=Canonical(expected577).Single(x=>S(x,"id")=="M12-W02-C04-T1-V");
    Need(S(red577,"status")=="done" && S(green577,"status")=="in_progress" && S(verify577,"status")=="planned" &&
        green577["evidence"]!.AsArray().Count==0 && verify577["evidence"]!.AsArray().Count==0,"Canonical lifecycle baseline.");
    green577["status"]="done";
    green577["evidence"]!.AsArray().Add(JsonValue.Create(receipt577));
    verify577["status"]="in_progress";
    const string decision577="docs/planning/decisions/m12-aot-modernized-verification-activation-rs577.md";
    Need(File.Exists(decision577) && !Objects(chunk577,"files").Any(x=>x.GetValue<string>()==decision577),"New verification material.");
    chunk577["files"]!.AsArray().Add(JsonValue.Create(decision577));
    const string command577="dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m12-aot-modernized-verification-activation";
    Need(!Objects(chunk577,"commands").Any(x=>x.GetValue<string>()==command577),"New verification command.");
    chunk577["commands"]!.AsArray().Add(JsonValue.Create(command577));
    chunk577["readiness"]="RED and GREEN done; Verification in progress. RS577 reconciles delivered GREEN closure. Independent final acceptance and retained baseline evidence review remain pending.";
    chunk577["refinement"]="Preserve the bounded AOT/trimming disposition, modernized net11 regression, selected historical performance comparisons, diagnostic package identities and scoped API/Discovery parity. Independently verify the retained final regression and acceptance evidence without rebuilding or replaying qualified experiments. No publication or broader compatibility claim.";
    expected577["plan_version"]="0.1.289";
    Exact(expected577,Read("docs/planning/backlog.json"),"Canonical verification activation only.");
    var native577=AtBaseline(pin577,".aura/workflow/plan/project.json");
    var nodes577=Objects(native577,"milestones").SelectMany(Walk).ToArray();
    Need(S(nodes577.Single(x=>S(x,"id")=="M12-W02-C04-T1-R"),"state")=="done" &&
        S(nodes577.Single(x=>S(x,"id")=="M12-W02-C04-T1-G"),"state")=="done","Native RED and GREEN baseline.");
    var nativeVerify577=nodes577.Single(x=>S(x,"id")=="M12-W02-C04-T1-V");
    Need(S(nativeVerify577,"state")=="ready","Native verification baseline.");
    nativeVerify577["state"]="in-progress";
    Exact(native577,Read(".aura/workflow/plan/project.json"),"Only verification activation admitted.");
    foreach(var path577 in new[]{"docs/engineering/VerifyM12RetainedBenchmark.cs","docs/engineering/ProbeM12QuantitiesCompatibility.cs","docs/engineering/ProbeM12ModernizedFullRegression.cs","docs/engineering/ProbeM12ModernizedPackageCandidates.cs","docs/engineering/m12-modernized-package-evidence-rs573.json","docs/planning/decisions/m12-aot-modernized-green-closure-rs576.md","docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json"})
        Need(AtBaselineText(pin577,path577).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path577).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged authority "+path577);
    Console.WriteLine("MATH-RS577-C04-VERIFICATION-ACTIVATION|nativeRed=done|nativeGreen=done|nativeVerify=in-progress|productionChanged=false|publication=false|PASS");
    return;
}

if (args is ["--m12-aot-modernized-green-closure"])
{
    const string pin576="38dbfecd57adcce648868d0befe95544e6ff31f4";
    string[] additions576=[
        ".aura/workflow/reports/RS567/attempt-001.json",
        "docs/engineering/m12-aot-analyzer-evidence-rs567.json",
        "docs/planning/decisions/m12-aot-analyzer-retained-verification-rs568.md",
        ".aura/workflow/reports/RS568/attempt-001.json",
        "docs/planning/decisions/m12-aot-trimming-support-disposition-rs569.md",
        ".aura/workflow/reports/RS569/attempt-001.json",
        "docs/engineering/ProbeM12ModernizedFragileRegression.cs",
        "docs/planning/decisions/m12-modernized-fragile-regression-rs570.md",
        ".aura/workflow/reports/RS570/attempt-001.json",
        "docs/engineering/ProbeM12ModernizedFullRegression.cs",
        "docs/planning/decisions/m12-modernized-full-regression-rs571.md",
        ".aura/workflow/reports/RS571/attempt-001.json",
        "docs/planning/decisions/m12-modernized-performance-comparison-rs572.md",
        ".aura/workflow/reports/RS572/attempt-001.json",
        "docs/engineering/ProbeM12ModernizedPackageCandidates.cs",
        "docs/planning/decisions/m12-modernized-package-candidates-rs573.md",
        ".aura/workflow/reports/RS573/attempt-001.json",
        "docs/engineering/m12-modernized-package-evidence-rs573.json",
        "docs/planning/decisions/m12-modernized-package-retained-verification-rs574.md",
        ".aura/workflow/reports/RS574/attempt-002.json",
        "docs/engineering/ProbeM12QuantitiesCompatibility.cs",
        "docs/planning/decisions/m12-modernized-candidate-compatibility-rs575.md",
        ".aura/workflow/reports/RS575/attempt-002.json",
        "docs/planning/decisions/m12-aot-modernized-green-closure-rs576.md"
    ];
    string[] commands576=[
        "dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-aot-analyzer-observation",
        "dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-aot-support-disposition",
        "dotnet run --file docs/engineering/ProbeM12ModernizedFragileRegression.cs -- --check",
        "dotnet run --file docs/engineering/ProbeM12ModernizedFullRegression.cs -- --check",
        "dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-modernized-performance-comparison",
        "dotnet run --file docs/engineering/ProbeM12ModernizedPackageCandidates.cs -- --check",
        "dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-modernized-package-candidates",
        "dotnet run --file docs/engineering/ProbeM12QuantitiesCompatibility.cs -- --check-modernized-candidate-compatibility"
    ];
    string[] markers576=["MATH-RS567-AOT-ANALYZER-OBSERVATION|","MATH-RS568-RETAINED-AOT-ANALYZERS|",
        "MATH-RS569-AOT-SUPPORT-DISPOSITION|","MATH-RS570-FRAGILE-REGRESSION|","MATH-RS571-REGRESSION|",
        "MATH-RS572-PERFORMANCE-COMPARISON|","MATH-RS573-CANDIDATES|","MATH-RS574-RETAINED-PACKAGES|",
        "MATH-RS575-CANDIDATE-COMPATIBILITY|"];
    for(int number576=567;number576<=575;number576++)
    {
        string run576="RS"+number576;
        int attempt576=number576>=574?2:1;
        int failures576=number576==575?2:number576==574?1:0;
        string path576=$".aura/workflow/reports/{run576}/attempt-{attempt576:000}.json";
        var receipt576=Read(path576);
        Exact(AtBaseline(pin576,path576),receipt576,"Immutable receipt "+run576);
        Need(S(receipt576,"runId")==run576&&S(receipt576,"outcome")=="succeeded"&&
            (int?)receipt576["attempt"]==attempt576&&S(receipt576["executor"]!,"toolVersion")=="0.1.82"&&
            (int?)receipt576["priorInvocationFailures"]!["count"]==failures576&&
            (int?)receipt576["priorInvocationFailures"]!["preparationFailureCount"]==(number576==575?1:0)&&
            (int?)receipt576["priorInvocationFailures"]!["allocatedAttemptFailureCount"]==(number576>=574?1:0)&&
            (bool?)receipt576["priorInvocationFailures"]!["firstPassSucceeded"]==(failures576==0)&&
            (bool?)receipt576["correctionMode"]==(attempt576==2)&&
            (int?)receipt576["correctionSourceAttempt"]==(attempt576==2?(int?)1:null)&&
            receipt576["boundaryViolations"]!.AsArray().Count==0,"Exact lineage "+run576);
        var lineage576=Objects(receipt576["priorInvocationFailures"]!,"failures").ToArray();
        Need(lineage576.Length==failures576&&lineage576.All(x=>S(x,"runId")==run576&&S(x,"outcome")=="failed"),"Preserved failure lineage "+run576);
        var validations576=Objects(receipt576,"validations").ToArray();
        Need(validations576.Length>0&&validations576.All(x=>(int?)x["ExitCode"]==0&&
            (bool?)x["TimedOut"]==false&&(bool?)x["Cancelled"]==false),"Successful validations "+run576);
        Need(validations576.SelectMany(x=>S(x,"StandardOutput").Split('\n'))
            .Any(x=>x.StartsWith(markers576[number576-567],StringComparison.Ordinal)&&x.TrimEnd().EndsWith("|PASS",StringComparison.Ordinal)),
            "Qualified marker "+run576);
    }
    var prior575576=Read(".aura/workflow/reports/RS575/attempt-002.json");
    var surfaceRows576=Objects(prior575576,"validations").SelectMany(x=>S(x,"StandardOutput").Split('\n'))
        .Where(x=>x.StartsWith("MATH-RS575-SURFACE|",StringComparison.Ordinal)).ToArray();
    int Field576(string line,string key)=>int.Parse(line.Split('|').Single(x=>x.StartsWith(key+"=",StringComparison.Ordinal))[(key.Length+1)..],System.Globalization.CultureInfo.InvariantCulture);
    Need(surfaceRows576.Length==13&&surfaceRows576.Sum(x=>Field576(x,"types"))==302&&
        surfaceRows576.Sum(x=>Field576(x,"entries"))==4406&&surfaceRows576.Count(x=>x.Contains("|historical=true|",StringComparison.Ordinal))==5&&
        surfaceRows576.All(x=>x.Contains("|differences=0|PASS",StringComparison.Ordinal)),"Scoped surface totals.");
    var expected576=AtBaseline(pin576,"docs/planning/backlog.json");
    Need(S(expected576,"plan_version")=="0.1.287","Canonical baseline.");
    var chunk576=Canonical(expected576).Single(x=>S(x,"id")=="M12-W02-C04");
    void Add576(JsonArray array,string value)
    {
        if(!array.Any(x=>x!.GetValue<string>()==value))array.Add(JsonValue.Create(value));
    }
    foreach(var path576 in additions576)
    {
        Need(File.Exists(path576),"Retained file "+path576);
        if(path576!="docs/planning/decisions/m12-aot-modernized-green-closure-rs576.md")
            Need(AtBaselineText(pin576,path576).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path576).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged retained file "+path576);
        Add576(chunk576["files"]!.AsArray(),path576);
    }
    foreach(var command576 in commands576)Add576(chunk576["commands"]!.AsArray(),command576);
    chunk576["readiness"]="RS567 through RS575 qualify the bounded AOT and trimming disposition, modernized net11 baseline, retained performance, isolated package identities and scoped API/Discovery parity. RS576 targets native GREEN completion and VERIFY readiness; canonical lifecycle reconciliation follows durable delivery.";
    chunk576["refinement"]="Preserve the five admitted improvements and rejected candidates, 2755 passing regression tests, thirteen diagnostic package identities and scoped reflection parity. Keep AOT/trimming support bounded to selected win-x64 source consumers; no package-consumer or blanket annotation claim. No new measurements, production changes, publication or broader compatibility guarantee.";
    expected576["plan_version"]="0.1.288";
    Exact(expected576,Read("docs/planning/backlog.json"),"Canonical C04 closure evidence only.");
    var native576=AtBaseline(pin576,".aura/workflow/plan/project.json");
    var nodes576=Objects(native576,"milestones").SelectMany(Walk).ToArray();
    var green576=nodes576.Single(x=>S(x,"id")=="M12-W02-C04-T1-G");
    var verify576=nodes576.Single(x=>S(x,"id")=="M12-W02-C04-T1-V");
    Need(S(green576,"state")=="in-progress"&&S(verify576,"state")=="not-ready","Native baseline.");
    green576["state"]="done";verify576["state"]="ready";
    Exact(native576,Read(".aura/workflow/plan/project.json"),"Native GREEN closure only.");
    Console.WriteLine("MATH-RS576-C04-GREEN-CLOSURE|receipts=9|priorFailures=3|fullPassed=2755|packages=13|types=302|surfaceEntries=4406|nativeGreen=done|nativeVerify=ready|productionChanged=false|publication=false|PASS");
    return;
}

if (args is ["--m12-aot-analyzer-observation"])
{
    const string pin567="e22a305c39506ac041e45bf920566d58492aa83c";
    const string receipt567=".aura/workflow/reports/RS566/attempt-001.json";
    var report567=Read(receipt567);
    Exact(AtBaseline(pin567,receipt567),report567,"Immutable RS566 receipt.");
    Need(S(report567,"runId")=="RS566" && S(report567,"outcome")=="succeeded" &&
        (int?)report567["attempt"]==1 && S(report567["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report567["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report567["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report567["boundaryViolations"]!.AsArray().Count==0,"RS566 lineage.");
    var transitions567=Objects(report567["progress"]!,"transitions").ToArray();
    Need(transitions567.Length==2 &&
        transitions567.Any(x=>S(x,"id")=="M12-W02-C04-T1-R" && S(x,"beforeState")=="in-progress" && S(x,"afterState")=="done" && (bool?)x["completed"]==true) &&
        transitions567.Any(x=>S(x,"id")=="M12-W02-C04-T1-G" && S(x,"beforeState")=="not-ready" && S(x,"afterState")=="ready" && (bool?)x["completed"]==false),"Delivered RED closure.");
    Need(Objects(report567["preparationValidationEvidence"]!,"validations").Any(x=>S(x,"id")=="math-rs566-m12-aot-trimming-red-closure") &&
        (bool?)Read(".workflow/runs/RS566/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS566/preparation-proof.json")["rehearsedValidationCount"]==10,"RED closure proof.");
    var expected567=AtBaseline(pin567,"docs/planning/backlog.json");
    Need(S(expected567,"plan_version")=="0.1.286","Canonical baseline.");
    var chunk567=Canonical(expected567).Single(x=>S(x,"id")=="M12-W02-C04");
    var red567=Canonical(expected567).Single(x=>S(x,"id")=="M12-W02-C04-T1-R");
    var green567=Canonical(expected567).Single(x=>S(x,"id")=="M12-W02-C04-T1-G");
    Need(S(red567,"status")=="in_progress" && S(green567,"status")=="planned" &&
        red567["evidence"]!.AsArray().Count==0 && green567["evidence"]!.AsArray().Count==0,"Canonical lifecycle baseline.");
    red567["status"]="done";
    red567["evidence"]!.AsArray().Add(JsonValue.Create(receipt567));
    green567["status"]="in_progress";
    foreach(var path567 in new[]{"docs/planning/decisions/m12-aot-analyzer-observation-rs567.md","docs/engineering/ProbeM12AotAnalyzers.cs"})
    {
        Need(File.Exists(path567) && !Objects(chunk567,"files").Any(x=>x.GetValue<string>()==path567),"New experiment material "+path567);
        chunk567["files"]!.AsArray().Add(JsonValue.Create(path567));
    }
    const string command567="dotnet run --file docs/engineering/ProbeM12AotAnalyzers.cs -- --check";
    Need(!Objects(chunk567,"commands").Any(x=>x.GetValue<string>()==command567),"New experiment command.");
    chunk567["commands"]!.AsArray().Add(JsonValue.Create(command567));
    chunk567["readiness"]="RED done; GREEN in progress. RS567 reconciles delivered closure and observes explicit trimming, AOT and single-file analyzer diagnostics in an isolated copy of the four qualified library projects. No production annotation is admitted.";
    chunk567["refinement"]="Preserve qualified win-x64 direct-call consumer evidence. Enable analyzers explicitly on isolated library builds with audited locked restore, record complete diagnostic logs and outcomes, and distinguish analyzer findings from prerequisites or restore failures. Do not equate clean diagnostics with all-API or package compatibility. No production change, new timing or publication.";
    expected567["plan_version"]="0.1.287";
    Exact(expected567,Read("docs/planning/backlog.json"),"Canonical GREEN activation only.");
    var native567=AtBaseline(pin567,".aura/workflow/plan/project.json");
    var nodes567=Objects(native567,"milestones").SelectMany(Walk).ToArray();
    Need(S(nodes567.Single(x=>S(x,"id")=="M12-W02-C04-T1-R"),"state")=="done","Native RED baseline.");
    var nativeGreen567=nodes567.Single(x=>S(x,"id")=="M12-W02-C04-T1-G");
    Need(S(nativeGreen567,"state")=="ready","Native GREEN baseline.");
    nativeGreen567["state"]="in-progress";
    Exact(native567,Read(".aura/workflow/plan/project.json"),"Only GREEN activation admitted.");
    foreach(var path567 in new[]{"src/projects/dw.quantities/dw.quantities.csproj","src/projects/dw.tools.math.ir/dw.tools.math.ir.csproj","src/projects/dw.tools.math.codecs/dw.tools.math.codecs.csproj","src/projects/dw.tools.math.statistics/dw.tools.math.statistics.csproj","docs/engineering/VerifyM12RetainedBenchmark.cs","docs/engineering/m12-aot-ir-evidence-rs562.json","docs/engineering/m12-aot-codecs-random-evidence-rs564.json","global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"})
        Need(AtBaselineText(pin567,path567).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path567).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged authority "+path567);
    Console.WriteLine("MATH-RS567-AOT-ANALYZER-GREEN-ACTIVATION|nativeRed=done|nativeGreen=in-progress|productionChanged=false|publication=false|PASS");
    return;
}

if (args is ["--m12-aot-trimming-red-closure"])
{
    const string pin566="649ab0fe5e6fdc1ff75ca875f48496cc98dd0921";
    foreach(var (run566,id566,markers566) in new[]{("RS562","math-rs562-aot-ir-observation",new[]{"MATH-RS562-AOT-IR-OBSERVATION|workspace=build/artifacts/m12-aot-ir-red-b7e4de25fba1|reportSha256=31c3cdb8175ebc8f36fd7e4c69aa6e16f85ae6c6d1844dfcaa8c91b44db7186a|reportBytes=15326|rid=win-x64|modes=3|managedOracle=true|productionChanged=false|publication=false|PASS"}),
        ("RS563","math-rs563-retained-aot-ir",new[]{"MATH-RS563-NEGATIVE|altered-report-digest|PASS","MATH-RS563-NEGATIVE|substituted-rid|PASS","MATH-RS563-NEGATIVE|altered-log-digest|PASS","MATH-RS563-NEGATIVE|altered-managed-disposition|PASS","MATH-RS563-NEGATIVE|altered-entry-digest|PASS","MATH-RS563-MODE|mode=managed|stage=execution|outcome=qualified-observation|diagnostics=none|PASS","MATH-RS563-MODE|mode=trimmed|stage=execution|outcome=qualified-observation|diagnostics=none|PASS","MATH-RS563-MODE|mode=aot|stage=execution|outcome=qualified-observation|diagnostics=none|PASS","MATH-RS563-RETAINED-AOT-IR|rid=win-x64|modes=3|managedOracle=true|negativeControls=5|rebuild=false|replay=false|productionChanged=false|publication=false|PASS"}),
        ("RS564","math-rs564-aot-codecs-random-observation",new[]{"MATH-RS564-AOT-CODECS-RANDOM-OBSERVATION|workspace=build/artifacts/m12-aot-codecs-random-red-cc39fd90906c|reportSha256=8bda6fc50f92f73888fe6c16b426ac8373550ea2e677fe00f7567d9ff1b0d097|reportBytes=23997|rid=win-x64|modes=3|managedOracle=true|productionChanged=false|publication=false|PASS"}),
        ("RS565","math-rs565-retained-aot-codecs-random",new[]{"MATH-RS565-NEGATIVE|altered-report-digest|PASS","MATH-RS565-NEGATIVE|substituted-rid|PASS","MATH-RS565-NEGATIVE|altered-log-digest|PASS","MATH-RS565-NEGATIVE|altered-managed-disposition|PASS","MATH-RS565-NEGATIVE|altered-entry-digest|PASS","MATH-RS565-NEGATIVE|altered-lock-digest|PASS","MATH-RS565-NEGATIVE|missing-lock-entry|PASS","MATH-RS565-LOCKS|files=15|perMode=true|PASS","MATH-RS565-MODE|mode=managed|stage=execution|outcome=qualified-observation|diagnostics=none|PASS","MATH-RS565-MODE|mode=trimmed|stage=execution|outcome=qualified-observation|diagnostics=none|PASS","MATH-RS565-MODE|mode=aot|stage=execution|outcome=qualified-observation|diagnostics=none|PASS","MATH-RS565-RETAINED-AOT-CODECS-RANDOM|rid=win-x64|modes=3|managedOracle=true|negativeControls=7|rebuild=false|replay=false|productionChanged=false|publication=false|PASS"})})
    {
        var path566=".aura/workflow/reports/"+run566+"/attempt-001.json";
        var report566=Read(path566);
        Exact(AtBaseline(pin566,path566),report566,"Immutable receipt "+run566);
        Need(S(report566,"runId")==run566 && S(report566,"outcome")=="succeeded" &&
            (int?)report566["attempt"]==1 && S(report566["executor"]!,"toolVersion")=="0.1.82" &&
            (int?)report566["priorInvocationFailures"]!["count"]==0 &&
            (bool?)report566["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
            (bool?)report566["correctionMode"]==false && report566["boundaryViolations"]!.AsArray().Count==0,"Receipt lineage "+run566);
        var validation566=Objects(report566,"validations").Single(x=>S(x,"Id")==id566);
        Need((int?)validation566["ExitCode"]==0 && (bool?)validation566["TimedOut"]==false &&
            (bool?)validation566["Cancelled"]==false &&
            S(validation566,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).Where(x=>x.StartsWith("MATH-"+run566+"-",StringComparison.Ordinal)).SequenceEqual(markers566,StringComparer.Ordinal),"Exact observation markers "+run566);
        var proof566=Read(".workflow/runs/"+run566+"/preparation-proof.json");
        Need((bool?)proof566["payloadCompiled"]==true && (int?)proof566["rehearsedValidationCount"]==(run566=="RS562"?10:2),"Preparation proof "+run566);
    }
    var expected566=AtBaseline(pin566,"docs/planning/backlog.json");
    Need(S(expected566,"plan_version")=="0.1.285","Canonical baseline.");
    var chunk566=Canonical(expected566).Single(x=>S(x,"id")=="M12-W02-C04");
    foreach(var path566 in new[]{"docs/engineering/VerifyM12RetainedBenchmark.cs","docs/engineering/m12-aot-ir-evidence-rs562.json","docs/planning/decisions/m12-aot-ir-retained-verification-rs563.md","docs/engineering/ProbeM12AotCodecsRandomConsumer.cs","docs/engineering/fixtures/M12AotCodecsRandomConsumer.cs","docs/planning/decisions/m12-aot-codecs-random-red-baseline-rs564.md","docs/engineering/m12-aot-codecs-random-evidence-rs564.json","docs/planning/decisions/m12-aot-codecs-random-retained-verification-rs565.md",".aura/workflow/reports/RS562/attempt-001.json",".aura/workflow/reports/RS563/attempt-001.json",".aura/workflow/reports/RS564/attempt-001.json",".aura/workflow/reports/RS565/attempt-001.json","docs/planning/decisions/m12-aot-trimming-red-closure-rs566.md"})
    {
        Need(File.Exists(path566) && !Objects(chunk566,"files").Any(x=>x.GetValue<string>()==path566),"Closure material "+path566);
        chunk566["files"]!.AsArray().Add(JsonValue.Create(path566));
    }
    foreach(var command566 in new[]{"dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-aot-ir-observation","dotnet run --file docs/engineering/ProbeM12AotCodecsRandomConsumer.cs -- --check","dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-aot-codecs-random-observation"})
    {
        Need(!Objects(chunk566,"commands").Any(x=>x.GetValue<string>()==command566),"New command.");
        chunk566["commands"]!.AsArray().Add(JsonValue.Create(command566));
    }
    chunk566["readiness"]="RS563 and RS565 independently verified two bounded win-x64 source consumers across managed, trimmed and Native AOT modes. RS566 targets native RED completion and GREEN readiness; canonical lifecycle reconciliation follows durable delivery.";
    chunk566["refinement"]="Six deployment observations succeeded, with twelve negative controls and fifteen retained lockfile identities for RS564. Preserve the RS562 final lock provenance limitation. Qualify only selected consumer scopes; GREEN should assess explicit support disposition and package/analyzer implications before any production annotation. No blanket compatibility, fresh timing or publication claim.";
    expected566["plan_version"]="0.1.286";
    Exact(expected566,Read("docs/planning/backlog.json"),"Canonical RED closure material only.");
    var native566=AtBaseline(pin566,".aura/workflow/plan/project.json");
    var nodes566=Objects(native566,"milestones").SelectMany(Walk).ToArray();
    var red566=nodes566.Single(x=>S(x,"id")=="M12-W02-C04-T1-R");
    var green566=nodes566.Single(x=>S(x,"id")=="M12-W02-C04-T1-G");
    Need(S(red566,"state")=="in-progress" && S(green566,"state")=="not-ready","Native RED baseline.");
    red566["state"]="done";green566["state"]="ready";
    Exact(native566,Read(".aura/workflow/plan/project.json"),"Only RED closure and GREEN readiness.");
    foreach(var path566 in new[]{"docs/engineering/VerifyM12RetainedBenchmark.cs","docs/engineering/ProbeM12AotIrConsumer.cs","docs/engineering/ProbeM12AotCodecsRandomConsumer.cs","docs/engineering/fixtures/M12AotIrConsumer.cs","docs/engineering/fixtures/M12AotCodecsRandomConsumer.cs","docs/engineering/m12-aot-ir-evidence-rs562.json","docs/engineering/m12-aot-codecs-random-evidence-rs564.json","src/projects/dw.tools.math.ir/IrCanonicalJsonWire.cs","global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"})
        Need(AtBaselineText(pin566,path566).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path566).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged authority "+path566);
    Console.WriteLine("MATH-RS566-C04-RED-CLOSURE|consumers=2|qualifiedModes=6|lockIdentities=15|negativeControls=12|nativeRed=done|nativeGreen=ready|productionChanged=false|publication=false|PASS");
    return;
}

if (args is ["--m12-aot-ir-red-baseline"])
{
    const string pin562="e929627b0b8af9d1ef8a1a96b10ccdfa9e948594";
    const string receipt562=".aura/workflow/reports/RS561/attempt-001.json";
    var report562=Read(receipt562);
    Exact(AtBaseline(pin562,receipt562),report562,"Immutable RS561 receipt.");
    Need(S(report562,"runId")=="RS561" && S(report562,"outcome")=="succeeded" &&
        (int?)report562["attempt"]==1 && S(report562["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report562["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report562["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        (bool?)report562["correctionMode"]==false && report562["boundaryViolations"]!.AsArray().Count==0 &&
        Objects(report562["preparationValidationEvidence"]!,"validations").Any(x=>S(x,"id")=="math-rs561-m12-aot-trimming-red-readiness") &&
        (bool?)Read(".workflow/runs/RS561/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS561/preparation-proof.json")["rehearsedValidationCount"]==10,"RS561 lineage.");
    string[] ids562=["M12-W02-C04","M12-W02-C04-T1","M12-W02-C04-T1-R"];
    var transitions562=Objects(report562["progress"]!,"transitions").ToArray();
    Need(transitions562.Length==3 && transitions562.Select(x=>S(x,"id")).ToHashSet(StringComparer.Ordinal).SetEquals(ids562) &&
        transitions562.All(x=>S(x,"beforeState")=="not-ready" && S(x,"afterState")=="ready" && (bool?)x["completed"]==false),"Delivered C04 RED readiness.");
    var expected562=AtBaseline(pin562,"docs/planning/backlog.json");
    Need(S(expected562,"plan_version")=="0.1.284","Canonical baseline.");
    var nodes562=Canonical(expected562).ToArray();
    foreach(var id562 in ids562)
    {
        var node562=nodes562.Single(x=>S(x,"id")==id562);
        Need(S(node562,"status")=="planned" && node562["evidence"]!.AsArray().Count==0,"Canonical activation baseline "+id562);
        node562["status"]="in_progress";
    }
    Need(S(nodes562.Single(x=>S(x,"id")=="M12-W02-C03"),"status")=="done","Previous C03 closure.");
    var chunk562=nodes562.Single(x=>S(x,"id")=="M12-W02-C04");
    foreach(var path562 in new[]{"docs/planning/decisions/m12-aot-ir-red-baseline-rs562.md","docs/engineering/fixtures/M12AotIrConsumer.cs","docs/engineering/ProbeM12AotIrConsumer.cs"})
    {
        Need(File.Exists(path562) && !Objects(chunk562,"files").Any(x=>x.GetValue<string>()==path562),"Baseline material "+path562);
        chunk562["files"]!.AsArray().Add(JsonValue.Create(path562));
    }
    Need(chunk562["commands"]!.AsArray().Count==0,"Initial baseline command.");
    chunk562["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/engineering/ProbeM12AotIrConsumer.cs -- --check"));
    chunk562["readiness"]="C04 RED in progress. RS562 observes the actual host toolchain and a bounded Quantities/IR source consumer in managed, trimmed and Native AOT modes. Independent evidence review and further Codecs/random coverage remain separate.";
    chunk562["refinement"]="Reuse five historical canonical byte/hash goldens and one typed refusal with exact rational normalization. Require managed success, retain distinct restore, publish and execution failures for trimmed and Native AOT modes, pin command logs and output identities, and maintain locked audited restore. No production annotations, timing, cross-platform or package-wide compatibility claim.";
    expected562["plan_version"]="0.1.285";
    Exact(expected562,Read("docs/planning/backlog.json"),"Canonical RED activation and baseline only.");
    var native562=AtBaseline(pin562,".aura/workflow/plan/project.json");
    var n562=Objects(native562,"milestones").SelectMany(Walk).ToArray();
    foreach(var id562 in ids562)
    {
        var node562=n562.Single(x=>S(x,"id")==id562);
        Need(S(node562,"state")=="ready","Native RED baseline "+id562);
        node562["state"]="in-progress";
    }
    Exact(native562,Read(".aura/workflow/plan/project.json"),"Only native RED activation.");
    foreach(var path562 in new[]{"src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonWire.cs","src/projects/dw.tools.math.ir/IrCanonicalHashes.cs",
        "src/projects/dw.tools.math.ir/dw.tools.math.ir.csproj","src/projects/dw.tools.math.ir/packages.lock.json",
        "src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/dw.quantities.csproj","src/projects/dw.quantities/packages.lock.json",
        "docs/engineering/m12-ir-canonical-protocol-rs530.json","docs/planning/decisions/m12-aot-trimming-red-readiness-rs561.md",
        "global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"})
        Need(AtBaselineText(pin562,path562).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path562).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged baseline input "+path562);
    foreach(var path562 in new[]{"docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json",
        "docs/discovery/agent-surface-candidates.json"})
        Exact(AtBaseline(pin562,path562),Read(path562),"Unchanged Discovery authority "+path562);
    var recipe562=Read("docs/engineering/m12-ir-canonical-protocol-rs530.json");
    Need(Objects(recipe562,"goldens").Count(x=>(bool?)x["historical"]==true)==5,"Historical oracle roster.");
    Console.WriteLine("MATH-RS562-AOT-IR-RED-ACTIVATION|nativeC04Red=in-progress|goldens=5|modes=3|productionChanged=false|publication=false|PASS");
    return;
}

if (args is ["--m12-aot-trimming-red-readiness"])
{
    const string pin561="41f746577f0e36477f6f31f3c6f2f752d15121de";
    const string receipt561=".aura/workflow/reports/RS560/attempt-001.json";
    var report561=Read(receipt561);
    Exact(AtBaseline(pin561,receipt561),report561,"Immutable RS560 receipt.");
    Need(S(report561,"runId")=="RS560" && S(report561,"outcome")=="succeeded" &&
        (int?)report561["attempt"]==1 && S(report561["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report561["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report561["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        (bool?)report561["correctionMode"]==false && report561["boundaryViolations"]!.AsArray().Count==0 &&
        Objects(report561["preparationValidationEvidence"]!,"validations").Any(x=>S(x,"id")=="math-rs560-m12-ir-codecs-language-verification-closure") &&
        (bool?)Read(".workflow/runs/RS560/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS560/preparation-proof.json")["rehearsedValidationCount"]==10,
        "RS560 closure lineage.");
    string[] closed561=["M12-W02-C03","M12-W02-C03-T1","M12-W02-C03-T1-V"];
    var transitions561=Objects(report561["progress"]!,"transitions").ToArray();
    Need(transitions561.Length==3 && transitions561.Select(x=>S(x,"id")).ToHashSet(StringComparer.Ordinal).SetEquals(closed561) &&
        transitions561.All(x=>S(x,"beforeState")=="in-progress" && S(x,"afterState")=="done" && (bool?)x["completed"]==true),"Delivered C03 closure.");
    var expected561=AtBaseline(pin561,"docs/planning/backlog.json");
    Need(S(expected561,"plan_version")=="0.1.283","Canonical baseline.");
    var nodes561=Canonical(expected561).ToArray();
    foreach(var id561 in closed561)
    {
        var node561=nodes561.Single(x=>S(x,"id")==id561);
        Need(S(node561,"status")=="in_progress" && node561["evidence"]!.AsArray().Count==0,"Canonical closure baseline "+id561);
        node561["status"]="done";
        node561["evidence"]!.AsArray().Add(JsonValue.Create(receipt561));
    }
    nodes561.Single(x=>S(x,"id")=="M12-W02-C03")["readiness"]="C03 completed by durable RS560: 476 passing integrated tests, 73 exported types and 1077 matching visible surface entries, four unchanged Discovery capabilities and zero BrokerReady entries. All lifecycle levels are reconciled. Preserve record IR and integrated source-generated canonical JSON; no complete API, ABI, universal performance or publication claim.";
    var next561=nodes561.Single(x=>S(x,"id")=="M12-W02-C04");
    Need(S(next561,"status")=="planned" && next561["files"]!.AsArray().Count==0 &&
        next561["commands"]!.AsArray().Count==0 && File.Exists("docs/planning/decisions/m12-aot-trimming-red-readiness-rs561.md"),"C04 readiness baseline.");
    next561["files"]!.AsArray().Add(JsonValue.Create("docs/planning/decisions/m12-aot-trimming-red-readiness-rs561.md"));
    next561["readiness"]="RS561 reconciles C03 closure and targets native C04 RED readiness. Begin with a bounded source-consumer trimming and Native AOT toolchain observation on the actual local platform; canonical C04 lifecycle remains planned until readiness is delivered. No support claim is admitted.";
    next561["refinement"]="Reuse stable net11 project graph, retained C03 canonical-byte/hash/refusal and random oracles, and existing isolated SDK probes. First qualify the actual SDK, host RID, toolchain prerequisites, locked audited restore and small managed versus trimmed versus Native AOT consumer outputs; distinguish unavailable prerequisites, analyzer diagnostics and execution mismatches. Pin inputs and outputs, preserve negative evidence and only admit justified scoped changes. Historical fragile tests precede broader modernization verification; no cross-platform, package or blanket AOT compatibility claim.";
    expected561["plan_version"]="0.1.284";
    Exact(expected561,Read("docs/planning/backlog.json"),"Canonical C03 reconciliation and C04 readiness only.");
    var native561=AtBaseline(pin561,".aura/workflow/plan/project.json");
    var n561=Objects(native561,"milestones").SelectMany(Walk).ToArray();
    Need(closed561.All(id=>S(n561.Single(x=>S(x,"id")==id),"state")=="done"),"Native C03 closed.");
    foreach(var id561 in new[]{"M12-W02-C04","M12-W02-C04-T1","M12-W02-C04-T1-R"})
    {
        var node561=n561.Single(x=>S(x,"id")==id561);
        Need(S(node561,"state")=="not-ready","Native readiness baseline "+id561);
        node561["state"]="ready";
    }
    Exact(native561,Read(".aura/workflow/plan/project.json"),"Only C04 RED readiness admitted.");
    foreach(var path561 in new[]{"src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonWire.cs",
        "src/projects/dw.tools.math.ir/dw.tools.math.ir.csproj","src/projects/dw.tools.math.codecs/dw.tools.math.codecs.csproj",
        "src/projects/dw.tools.math.statistics/dw.tools.math.statistics.csproj","src/projects/dw.quantities/dw.quantities.csproj",
        "tests/projects/dw.tools.math.ir.tests/M12DirectGeneratedJsonTests.cs","src/projects/dw.tools.math.statistics/SplitMix64Random.cs",
        "docs/engineering/ProbeM8Net11IrSource.cs","docs/engineering/ProbeM8Net11CodecsSource.cs",
        "docs/engineering/ProbeM12StableSdkFeatures.cs","docs/engineering/ProbeM12QuantitiesCompatibility.cs",
        "docs/planning/decisions/m12-ir-codecs-language-verification-closure-rs560.md",
        "global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"})
        Need(AtBaselineText(pin561,path561).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path561).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged readiness input "+path561);
    foreach(var path561 in new[]{"docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json",
        "docs/discovery/agent-surface-candidates.json"})
        Exact(AtBaseline(pin561,path561),Read(path561),"Unchanged Discovery authority "+path561);
    Console.WriteLine("MATH-RS561-AOT-TRIMMING-RED-READINESS|canonicalC03=done|nativeC04Red=ready|candidateAdmitted=false|productionChanged=false|publication=false|PASS");
    return;
}

if (args is ["--m12-ir-codecs-language-verification-closure"])
{
    const string pin560="cc586eb38eaa3ad45ca179037cd32494143290b9";
    foreach(var run560 in new[]{"RS538","RS556","RS557","RS558","RS559"})
    {
        var path560=".aura/workflow/reports/"+run560+"/attempt-001.json";
        var report560=Read(path560);
        Exact(AtBaseline(pin560,path560),report560,"Immutable receipt "+run560);
        Need(S(report560,"runId")==run560 && S(report560,"outcome")=="succeeded" &&
            (int?)report560["attempt"]==1 && S(report560["executor"]!,"toolVersion")=="0.1.82" &&
            report560["boundaryViolations"]!.AsArray().Count==0,"Receipt lineage "+run560);
    }
    const string greenPath560=".aura/workflow/reports/RS556/attempt-001.json";
    var greenReceipt560=Read(greenPath560);
    Need((int?)greenReceipt560["priorInvocationFailures"]!["count"]==2 &&
        (int?)greenReceipt560["priorInvocationFailures"]!["preparationFailureCount"]==2 &&
        (int?)greenReceipt560["priorInvocationFailures"]!["allocatedAttemptFailureCount"]==0 &&
        (bool?)greenReceipt560["priorInvocationFailures"]!["firstPassSucceeded"]==false &&
        Objects(greenReceipt560["progress"]!,"completions").Count(x=>S(x,"id")=="M12-W02-C03-T1-G")==1,"Delivered GREEN proof.");
    var activation560=Read(".aura/workflow/reports/RS557/attempt-001.json");
    Need(Objects(activation560["progress"]!,"transitions").Count(x=>S(x,"id")=="M12-W02-C03-T1-V" && S(x,"afterState")=="in-progress")==1,"VERIFY activation proof.");
    var tests560=Read(".aura/workflow/reports/RS558/attempt-001.json");
    var api560=Read(".aura/workflow/reports/RS559/attempt-001.json");
    foreach(var report560 in new[]{tests560,api560})
        Need((int?)report560["priorInvocationFailures"]!["count"]==0 &&
            (bool?)report560["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
            (bool?)report560["correctionMode"]==false &&
            Objects(report560["progress"]!,"transitions").Count()==0,"Verification lineage.");
    Need(Objects(tests560,"validations").Count()==3,"Integrated test roster.");
    foreach(var (id560,passed560) in new[]{("math-rs558-ir-integrated",53),("math-rs558-codecs-integrated",350),("math-rs558-random-contracts",73)})
    {
        var result560=Objects(tests560,"validations").Single(x=>S(x,"Id")==id560);
        Need((int?)result560["ExitCode"]==0 && (bool?)result560["TimedOut"]==false &&
            (bool?)result560["Cancelled"]==false &&
            System.Text.RegularExpressions.Regex.IsMatch(S(result560,"StandardOutput"),$@"Passed!\s+- Failed:\s+0, Passed:\s+{passed560}, Skipped:\s+0, Total:\s+{passed560},"),
            "Integrated test count "+id560);
    }
    var compatibility560=Objects(api560,"validations").Single(x=>S(x,"Id")=="math-rs559-retained-c03-compatibility");
    Need((int?)compatibility560["ExitCode"]==0 && (bool?)compatibility560["TimedOut"]==false &&
        (bool?)compatibility560["Cancelled"]==false,"Compatibility result.");
    var actual560=S(compatibility560,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).Where(x=>x.StartsWith("MATH-RS559-",StringComparison.Ordinal)).ToArray();
    Need(actual560.SequenceEqual(new[]{"MATH-RS559-SURFACE|assembly=dw.tools.math.ir|types=19|entries=235|sha256=8f08070488cba206dc1c241de71b15e625c77d645a4a805311062262401c1cf3|differences=0|PASS","MATH-RS559-SURFACE|assembly=dw.tools.math.codecs|types=31|entries=509|sha256=63e08e114d32203dee1df842e9debea7c7dc8f616916674e88549558e705085d|differences=0|PASS","MATH-RS559-SURFACE|assembly=dw.tools.math.statistics|types=23|entries=333|sha256=dd0692b03eef7298940529d41a05fea784b1443c7d3670296e28e8202f54c02e|differences=0|PASS","MATH-RS559-NEGATIVE|altered-surface|PASS","MATH-RS559-NEGATIVE|substituted-binary|PASS","MATH-RS559-NEGATIVE|substituted-discovery-id|PASS","MATH-RS559-C03-COMPATIBILITY|contexts=6|scopedAssemblies=3|differences=0|admittedCapabilities=4|addedAgentCallable=0|brokerReady=0|deferredNumerics=3|negativeControls=3|completeApi=false|abi=false|rebuild=false|productionChanged=false|publication=false|PASS"},StringComparer.Ordinal),"Exact compatibility markers.");
    Need(new[]{"manifest-check","bundled-manifest","strict-binding","bundle-consistency","navigation"}.All(id=>Objects(api560["preparationValidationEvidence"]!,"validations").Count(x=>S(x,"id")=="math-rs559-"+id && S(x,"classification")=="structural")==1),"Discovery proof.");
    foreach(var (run560,count560) in new[]{("RS556",10),("RS557",10),("RS558",2),("RS559",7)})
    {
        var proof560=Read(".workflow/runs/"+run560+"/preparation-proof.json");
        Need((bool?)proof560["payloadCompiled"]==true && (int?)proof560["rehearsedValidationCount"]==count560,"Preparation proof "+run560);
    }
    var expected560=AtBaseline(pin560,"docs/planning/backlog.json");
    Need(S(expected560,"plan_version")=="0.1.282","Canonical baseline.");
    var chunk560=Canonical(expected560).Single(x=>S(x,"id")=="M12-W02-C03");
    var green560=Canonical(expected560).Single(x=>S(x,"id")=="M12-W02-C03-T1-G");
    var verify560=Canonical(expected560).Single(x=>S(x,"id")=="M12-W02-C03-T1-V");
    Need(S(chunk560,"status")=="in_progress" && S(green560,"status")=="done" && S(verify560,"status")=="in_progress" &&
        Objects(green560,"evidence").Select(x=>x.GetValue<string>()).SequenceEqual(new[]{greenPath560},StringComparer.Ordinal) &&
        verify560["evidence"]!.AsArray().Count==0,"Canonical lifecycle.");
    foreach(var path560 in new[]{"docs/planning/decisions/m12-integrated-codecs-random-verification-rs558.md","docs/engineering/ProbeM12QuantitiesCompatibility.cs","docs/planning/decisions/m12-ir-codecs-random-api-discovery-verification-rs559.md",".aura/workflow/reports/RS558/attempt-001.json",".aura/workflow/reports/RS559/attempt-001.json","docs/planning/decisions/m12-ir-codecs-language-verification-closure-rs560.md"})
    {
        Need(File.Exists(path560) && !Objects(chunk560,"files").Any(x=>x.GetValue<string>()==path560),"Closure material "+path560);
        chunk560["files"]!.AsArray().Add(JsonValue.Create(path560));
    }
    foreach(var cmd560 in new[]{"dotnet test tests/projects/dw.tools.math.codecs.tests/dw.tools.math.codecs.tests.csproj -c Release -p:RestoreLockedMode=true -p:NuGetAudit=true","dotnet test tests/projects/dw.tools.math.statistics.tests/dw.tools.math.statistics.tests.csproj -c Release -p:RestoreLockedMode=true -p:NuGetAudit=true --filter FullyQualifiedName~M3W02C03T1Tests.|FullyQualifiedName~M3W02C03T1RedTests.|FullyQualifiedName~M3W02C03T2Tests.|FullyQualifiedName~M3W02C03T2RedTests.|FullyQualifiedName~M9W01C01BoundedSamplingTests.","dotnet run --file docs/engineering/ProbeM12QuantitiesCompatibility.cs -- --check-retained-c03-compatibility"})
    {
        Need(!Objects(chunk560,"commands").Any(x=>x.GetValue<string>()==cmd560),"New verification command.");
        chunk560["commands"]!.AsArray().Add(JsonValue.Create(cmd560));
    }
    chunk560["readiness"]="RS558 and RS559 establish integrated contract and scoped API/Discovery verification. RS560 targets native Verification, task and C03 completion. Canonical lifecycle reconciliation follows the durable receipt; C04 Native AOT/trimming remains separate.";
    chunk560["refinement"]="Preserve the record IR and integrated source-generated canonical JSON encoder. 476 passing tests, 73 exported types and 1077 visible surface entries with zero differences are accounted for. Preserve four existing Discovery capabilities and zero BrokerReady entries. No complete API, ABI, universal performance or publication claim.";
    expected560["plan_version"]="0.1.283";
    Exact(expected560,Read("docs/planning/backlog.json"),"Canonical closure evidence delta.");
    var native560=AtBaseline(pin560,".aura/workflow/plan/project.json");
    var nodes560=Objects(native560,"milestones").SelectMany(Walk).ToArray();
    foreach(var id560 in new[]{"M12-W02-C03-T1-V","M12-W02-C03-T1","M12-W02-C03"})
    {
        var node560=nodes560.Single(x=>S(x,"id")==id560);
        Need(S(node560,"state")=="in-progress","Native closure baseline "+id560);
        node560["state"]="done";
    }
    Exact(native560,Read(".aura/workflow/plan/project.json"),"Only bounded C03 closure.");
    foreach(var path560 in new[]{"src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonWire.cs","tests/projects/dw.tools.math.ir.tests/M12DirectGeneratedJsonTests.cs","src/projects/dw.tools.math.statistics/SplitMix64Random.cs","src/projects/dw.tools.math.statistics/SplitMix64PositionCodec.cs","docs/engineering/VerifyM12RetainedBenchmark.cs","docs/engineering/ProbeM12QuantitiesCompatibility.cs","docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json","docs/discovery/agent-surface-candidates.json"})
        Need(AtBaselineText(pin560,path560).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(path560).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged authority "+path560);
    Console.WriteLine("MATH-RS560-C03-CLOSURE|tests=476|scopedTypes=73|surfaceEntries=1077|differences=0|admittedCapabilities=4|brokerReady=0|nativeVerification=done|nativeTask=done|nativePhase=done|canonicalReconciliation=pending|publication=false|PASS");
    return;
}

if (args is ["--m12-ir-codecs-language-verification-activation"])
{
    const string pin557="69d672a9fe9ce09f54f03bbd479eb74a0e0d0cfc";
    const string receipt557=".aura/workflow/reports/RS556/attempt-001.json";
    var report557=Read(receipt557);
    Exact(AtBaseline(pin557,receipt557),report557,"Immutable RS556 receipt.");
    Need(S(report557,"runId")=="RS556" && S(report557,"outcome")=="succeeded" &&
        (int?)report557["attempt"]==1 && S(report557["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report557["priorInvocationFailures"]!["count"]==2 &&
        (bool?)report557["priorInvocationFailures"]!["firstPassSucceeded"]==false &&
        (int?)report557["priorInvocationFailures"]!["preparationFailureCount"]==2 && (int?)report557["priorInvocationFailures"]!["allocatedAttemptFailureCount"]==0 &&
        (bool?)report557["correctionMode"]==false && report557["boundaryViolations"]!.AsArray().Count==0,"RS556 lineage.");
    var transitions557=Objects(report557["progress"]!,"transitions").ToArray();
    Need(transitions557.Length==2 &&
        transitions557.Any(x=>S(x,"id")=="M12-W02-C03-T1-G" && S(x,"beforeState")=="in-progress" && S(x,"afterState")=="done" && (bool?)x["completed"]==true) &&
        transitions557.Any(x=>S(x,"id")=="M12-W02-C03-T1-V" && S(x,"beforeState")=="not-ready" && S(x,"afterState")=="ready" && (bool?)x["completed"]==false),"Delivered GREEN closure.");
    Need(Objects(report557["preparationValidationEvidence"]!,"validations").Any(x=>S(x,"id")=="math-rs556-m12-ir-codecs-language-green-closure") &&
        (bool?)Read(".workflow/runs/RS556/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS556/preparation-proof.json")["rehearsedValidationCount"]==10,"GREEN closure proof.");
    var expected557=AtBaseline(pin557,"docs/planning/backlog.json");
    Need(S(expected557,"plan_version")=="0.1.281","Canonical baseline.");
    var chunk557=Canonical(expected557).Single(x=>S(x,"id")=="M12-W02-C03");
    var red557=Canonical(expected557).Single(x=>S(x,"id")=="M12-W02-C03-T1-R");
    var green557=Canonical(expected557).Single(x=>S(x,"id")=="M12-W02-C03-T1-G");
    var verify557=Canonical(expected557).Single(x=>S(x,"id")=="M12-W02-C03-T1-V");
    Need(S(red557,"status")=="done" && S(green557,"status")=="in_progress" && S(verify557,"status")=="planned" &&
        green557["evidence"]!.AsArray().Count==0 && verify557["evidence"]!.AsArray().Count==0,"Canonical lifecycle baseline.");
    green557["status"]="done";
    green557["evidence"]!.AsArray().Add(JsonValue.Create(receipt557));
    verify557["status"]="in_progress";
    const string decision557="docs/planning/decisions/m12-ir-codecs-language-verification-activation-rs557.md";
    Need(File.Exists(decision557) && !Objects(chunk557,"files").Any(x=>x.GetValue<string>()==decision557),"New verification material.");
    chunk557["files"]!.AsArray().Add(JsonValue.Create(decision557));
    const string command557="dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m12-ir-codecs-language-verification-activation";
    Need(!Objects(chunk557,"commands").Any(x=>x.GetValue<string>()==command557),"New verification command.");
    chunk557["commands"]!.AsArray().Add(JsonValue.Create(command557));
    chunk557["readiness"]="RED and GREEN done; Verification in progress. RS557 reconciles delivered GREEN closure. Final integrated compatibility, random contracts and scoped API/Discovery verification remain pending.";
    chunk557["refinement"]="Retain the record IR and integrated source-generated canonical JSON encoder; preserve exact bytes, hashes, refusal semantics, IEEE representations and splitmix64/v1. Verify the integrated graph and public compatibility without repeating qualified timing experiments. Native AOT/trimming remains C04.";
    expected557["plan_version"]="0.1.282";
    Exact(expected557,Read("docs/planning/backlog.json"),"Canonical verification activation only.");
    var native557=AtBaseline(pin557,".aura/workflow/plan/project.json");
    var nodes557=Objects(native557,"milestones").SelectMany(Walk).ToArray();
    Need(S(nodes557.Single(x=>S(x,"id")=="M12-W02-C03-T1-R"),"state")=="done" &&
        S(nodes557.Single(x=>S(x,"id")=="M12-W02-C03-T1-G"),"state")=="done","Native RED and GREEN baseline.");
    var nativeVerify557=nodes557.Single(x=>S(x,"id")=="M12-W02-C03-T1-V");
    Need(S(nativeVerify557,"state")=="ready","Native verification baseline.");
    nativeVerify557["state"]="in-progress";
    Exact(native557,Read(".aura/workflow/plan/project.json"),"Only verification activation admitted.");
    foreach(var path557 in new[]{"src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonWire.cs","tests/projects/dw.tools.math.ir.tests/M12DirectGeneratedJsonTests.cs","docs/engineering/VerifyM12RetainedBenchmark.cs","docs/engineering/m12-integrated-generated-json-evidence-rs552.json","docs/engineering/m12-integrated-generated-json-measurement-evidence-rs554.json","docs/planning/decisions/m12-ir-codecs-language-green-closure-rs556.md"})
        Need(AtBaselineText(pin557,path557).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path557).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged authority "+path557);
    Console.WriteLine("MATH-RS557-C03-VERIFICATION-ACTIVATION|nativeRed=done|nativeGreen=done|nativeVerify=in-progress|productionChanged=false|publication=false|PASS");
    return;
}

if (args is ["--m12-ir-codecs-language-green-closure"])
{
    const string pin556="f5d00f4fea0f7e2c2209175d157f039da0c1ac10";
    const string decision556="docs/planning/decisions/m12-ir-codecs-language-green-closure-rs556.md";
    const string readiness556="RS540 through RS555 independently qualify the union rejection and integrated source-generated canonical JSON encoding. RS556 targets native GREEN completion and VERIFY readiness; canonical lifecycle reconciliation follows durable delivery.";
    const string refinement556="Retain record IR; admit the qualified integrated source-generated canonical JSON encoder only. Preserve canonical bytes, hashes, refusal semantics, exact IEEE representations and splitmix64/v1 transformations and checkpoints. Closed hierarchy syntax remains rejected; Decimal and Complex remain distinct complementary domains. Integrated performance measurements are single-process diagnostics, not universal guarantees. Native AOT and trimming remain C04.";
    var expected556=AtBaseline(pin556,"docs/planning/backlog.json");
    Need(S(expected556,"plan_version")=="0.1.280","Canonical baseline.");
    var chunk556=Canonical(expected556).Single(x=>S(x,"id")=="M12-W02-C03");
    var files556=chunk556["files"]!.AsArray();
    var commands556=chunk556["commands"]!.AsArray();
    void Add556(JsonArray array,string value)
    {
        if(!array.Any(x=>x!.GetValue<string>()==value)) array.Add(JsonValue.Create(value));
    }
    for(int runNumber556=540;runNumber556<=555;runNumber556++)
    {
        var id="RS"+runNumber556;
        int attempt=runNumber556==543?3:runNumber556==542||runNumber556==548?2:1;
        string path=$".aura/workflow/reports/{id}/attempt-{attempt:000}.json";
        var receipt=Read(path);
        Exact(AtBaseline(pin556,path),receipt,"Immutable receipt "+id);
        Need(S(receipt,"runId")==id && S(receipt,"outcome")=="succeeded" &&
            (int?)receipt["attempt"]==attempt && S(receipt["executor"]!,"toolVersion")=="0.1.82" &&
            (int?)receipt["priorInvocationFailures"]!["count"]==attempt-1 &&
            (int?)receipt["priorInvocationFailures"]!["allocatedAttemptFailureCount"]==attempt-1 &&
            (bool?)receipt["priorInvocationFailures"]!["firstPassSucceeded"]==(attempt==1) &&
            receipt["boundaryViolations"]!.AsArray().Count==0,"Receipt lineage "+id);
        var failures=Objects(receipt["priorInvocationFailures"]!,"failures").ToArray();
        Need(failures.Length==attempt-1,"Failure count "+id);
        for(int a=1;a<attempt;a++)
        {
            var failure=failures.Single(x=>(int?)x["attempt"]==a);
            Need(S(failure,"runId")==id && S(failure,"outcome")=="failed" &&
                (bool?)failure["attemptAllocated"]==true &&
                S(failure,"evidencePublicationReference").StartsWith("refs/heads/workflow/evidence/"+id.ToLowerInvariant()+"/",StringComparison.Ordinal),"Failure lineage "+id);
        }
        foreach(var file in Objects(receipt,"changedPaths"))
        {
            string p=file.GetValue<string>();
            Need(File.Exists(p),"Retained file "+p);
            Add556(files556,p);
            Need(AtBaselineText(pin556,p).Replace("\r\n","\n",StringComparison.Ordinal)==File.ReadAllText(p).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged retained file "+p);
        }
        var checks=Objects(receipt,"validations").ToArray();
        Need(checks.Length>0,"Validation evidence "+id);
        foreach(var v in checks)
        {
            Need((int?)v["ExitCode"]==0 && (bool?)v["TimedOut"]==false && (bool?)v["Cancelled"]==false,"Successful validation "+id);
            var output=S(v,"StandardOutput");
            Need(runNumber556==551?output.Contains("Passed:    53",StringComparison.Ordinal) && output.Contains("Failed:     0",StringComparison.Ordinal):output.Split('\n').Any(line=>line.StartsWith("MATH-"+id+"-",StringComparison.Ordinal)&&line.TrimEnd().EndsWith("|PASS",StringComparison.Ordinal)),"Retained marker "+id);
            Add556(commands556,S(v,"FileName")+" "+string.Join(" ",Objects(v,"Arguments").Select(x=>x.GetValue<string>())));
        }
        Add556(files556,path);
    }
    Need(File.Exists(decision556),"Closure decision.");
    Add556(files556,decision556);
    chunk556["readiness"]=readiness556;
    chunk556["refinement"]=refinement556;
    expected556["plan_version"]="0.1.281";
    Exact(expected556,Read("docs/planning/backlog.json"),"Canonical C03 closure evidence only.");
    var native556=AtBaseline(pin556,".aura/workflow/plan/project.json");
    var nodes556=Objects(native556,"milestones").SelectMany(Walk).ToArray();
    var green556=nodes556.Single(x=>S(x,"id")=="M12-W02-C03-T1-G");
    var verify556=nodes556.Single(x=>S(x,"id")=="M12-W02-C03-T1-V");
    Need(S(green556,"state")=="in-progress" && S(verify556,"state")=="not-ready","Native baseline.");
    green556["state"]="done";
    verify556["state"]="ready";
    Exact(native556,Read(".aura/workflow/plan/project.json"),"Native GREEN closure only.");
    var last556=Read(".aura/workflow/reports/RS555/attempt-001.json");
    string measurements556=S(Objects(last556,"validations").Single(),"StandardOutput");
    foreach(string marker in new[]{"timingRatio=0.6449051610057345|allocationRatio=0.6417910447761194","timingRatio=0.6555902537539503|allocationRatio=0.5612302483069977","pairs=18|goldens=15|negativeControls=8|sinkVerified=true"})
        Need(measurements556.Contains(marker,StringComparison.Ordinal),"Integrated measurement "+marker);
    Console.WriteLine("MATH-RS556-C03-GREEN-CLOSURE|receipts=16|failedAttempts=4|nativeGreen=done|nativeVerify=ready|productionChanged=false|publication=false|PASS");
    return;
}

if (args is ["--m12-union-representation-experiment"])
{
    const string pin539="79548ef3b36f9304aed7579381e78fd7c8f133f1";
    const string receipt539=".aura/workflow/reports/RS538/attempt-001.json";
    var report539=Read(receipt539);
    Exact(AtBaseline(pin539,receipt539),report539,"Immutable RS538 receipt.");
    Need(S(report539,"runId")=="RS538" && S(report539,"outcome")=="succeeded" &&
        (int?)report539["attempt"]==1 && S(report539["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report539["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report539["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report539["boundaryViolations"]!.AsArray().Count==0,"RS538 lineage.");
    var transitions539=Objects(report539["progress"]!,"transitions").ToArray();
    Need(transitions539.Length==2 &&
        transitions539.Any(x=>S(x,"id")=="M12-W02-C03-T1-R" && S(x,"beforeState")=="in-progress" && S(x,"afterState")=="done" && (bool?)x["completed"]==true) &&
        transitions539.Any(x=>S(x,"id")=="M12-W02-C03-T1-G" && S(x,"beforeState")=="not-ready" && S(x,"afterState")=="ready" && (bool?)x["completed"]==false),"Delivered RED closure.");
    Need(Objects(report539["preparationValidationEvidence"]!,"validations").Any(x=>S(x,"id")=="math-rs538-m12-ir-codecs-language-red-closure") &&
        (bool?)Read(".workflow/runs/RS538/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS538/preparation-proof.json")["rehearsedValidationCount"]==10,"RED closure proof.");
    var expected539=AtBaseline(pin539,"docs/planning/backlog.json");
    Need(S(expected539,"plan_version")=="0.1.279","Canonical baseline.");
    var chunk539=Canonical(expected539).Single(x=>S(x,"id")=="M12-W02-C03");
    var red539=Canonical(expected539).Single(x=>S(x,"id")=="M12-W02-C03-T1-R");
    var green539=Canonical(expected539).Single(x=>S(x,"id")=="M12-W02-C03-T1-G");
    Need(S(red539,"status")=="in_progress" && S(green539,"status")=="planned" &&
        red539["evidence"]!.AsArray().Count==0 && green539["evidence"]!.AsArray().Count==0,"Canonical lifecycle baseline.");
    red539["status"]="done";
    red539["evidence"]!.AsArray().Add(JsonValue.Create(receipt539));
    green539["status"]="in_progress";
    foreach(var path539 in new[]{"docs/planning/decisions/m12-union-representation-experiment-rs539.md","docs/engineering/ProbeM12UnionRepresentation.cs","docs/engineering/fixtures/M12UnionRepresentationCorpus.cs"})
    {
        Need(File.Exists(path539) && !Objects(chunk539,"files").Any(x=>x.GetValue<string>()==path539),"New experiment material "+path539);
        chunk539["files"]!.AsArray().Add(JsonValue.Create(path539));
    }
    const string command539="dotnet run --file docs/engineering/ProbeM12UnionRepresentation.cs -- --check";
    Need(!Objects(chunk539,"commands").Any(x=>x.GetValue<string>()==command539),"New experiment command.");
    chunk539["commands"]!.AsArray().Add(JsonValue.Create(command539));
    chunk539["readiness"]="RED done; GREEN in progress. RS539 reconciles delivered closure and probes isolated union scalar representation feasibility. No production delta is admitted.";
    chunk539["refinement"]="Compare typed exact rational and finite binary64 scalar alternatives with the existing record model using canonical literal fixtures, typed finite/default refusal checks and actual union construction and matching. Preserve the public IR; measure and qualify only in a subsequent bounded experiment if feasibility succeeds. JSON source generation remains separate.";
    expected539["plan_version"]="0.1.280";
    Exact(expected539,Read("docs/planning/backlog.json"),"Canonical GREEN activation only.");
    var native539=AtBaseline(pin539,".aura/workflow/plan/project.json");
    var nodes539=Objects(native539,"milestones").SelectMany(Walk).ToArray();
    Need(S(nodes539.Single(x=>S(x,"id")=="M12-W02-C03-T1-R"),"state")=="done","Native RED baseline.");
    var nativeGreen539=nodes539.Single(x=>S(x,"id")=="M12-W02-C03-T1-G");
    Need(S(nativeGreen539,"state")=="ready","Native GREEN baseline.");
    nativeGreen539["state"]="in-progress";
    Exact(native539,Read(".aura/workflow/plan/project.json"),"Only GREEN activation admitted.");
    foreach(var path539 in new[]{"src/projects/dw.tools.math.ir/IrModel.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs","docs/engineering/VerifyM12RetainedBenchmark.cs","docs/engineering/m12-ir-canonical-protocol-rs530.json","docs/engineering/m12-sdk-feature-evidence-rs536.json","global.json","Directory.Build.props"})
        Need(AtBaselineText(pin539,path539).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path539).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged authority "+path539);
    Console.WriteLine("MATH-RS539-UNION-GREEN-ACTIVATION|nativeRed=done|nativeGreen=in-progress|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-ir-codecs-language-red-closure"])
{
    const string pin538="6326f588fe3b88fe210f2f47da55155a391cba06";
    foreach(var (run538,attempt538,path538,id538,marker538) in new[]{
        ("RS531",1,".aura/workflow/reports/RS531/attempt-001.json","math-rs531-retained-ir-canonical-baseline","MATH-RS531-RETAINED-IR-CANONICAL-BASELINE|inputs=32|binaryIdentities=3|focusedPassed=26|historicalFixtures=5|canonicalCases=13|recomputedDigests=26|typedRefusals=13|historicalNegativeControls=3|negativeControls=6|rebuild=false|replay=false|productionChanged=false|publication=false|PASS"),
        ("RS533",1,".aura/workflow/reports/RS533/attempt-001.json","math-rs533-retained-codecs-baseline","MATH-RS533-RETAINED-CODECS-BASELINE|inputs=52|binaryIdentities=4|focusedPassed=350|classes=16|canonicalRepresentations=8|recomputedDigests=8|typedRefusals=5|historicalNegativeControls=3|negativeControls=7|rebuild=false|replay=false|productionChanged=false|publication=false|PASS"),
        ("RS535",2,".aura/workflow/reports/RS535/attempt-002.json","math-rs535-retained-splitmix64-baseline","MATH-RS535-RETAINED-SPLITMIX64-BASELINE|inputs=46|binaryIdentities=3|focusedPassed=73|classes=5|vectors=16|rawWords=80|unitWords=80|boundedCases=32|signedCases=16|typedRefusals=10|historicalNegativeControls=4|negativeControls=8|rebuild=false|replay=false|productionChanged=false|publication=false|PASS"),
        ("RS537",1,".aura/workflow/reports/RS537/attempt-001.json","math-rs537-retained-sdk-features","MATH-RS537-RETAINED-SDK-FEATURES|cases=8|compiledAndRan=6|candidateRejected=1|historicalNegativeControls=1|negativeControls=6|rebuild=false|replay=false|productionChanged=false|publication=false|PASS")
    })
    {
        var report538=Read(path538);
        Exact(AtBaseline(pin538,path538),report538,"Immutable receipt "+run538);
        int failures538=attempt538-1;
        Need(S(report538,"runId")==run538 && S(report538,"outcome")=="succeeded" &&
            (int?)report538["attempt"]==attempt538 && S(report538["executor"]!,"toolVersion")=="0.1.82" &&
            (int?)report538["priorInvocationFailures"]!["count"]==failures538 &&
            (int?)report538["priorInvocationFailures"]!["allocatedAttemptFailureCount"]==failures538 &&
            (int?)report538["priorInvocationFailures"]!["preparationFailureCount"]==0 &&
            (bool?)report538["priorInvocationFailures"]!["firstPassSucceeded"]==(failures538==0) &&
            (bool?)report538["correctionMode"]==(failures538!=0) &&
            (int?)report538["correctionSourceAttempt"]==(failures538==0?(int?)null:1) &&
            report538["boundaryViolations"]!.AsArray().Count==0 &&
            Objects(report538["progress"]!,"transitions").Count()==0,"Verification lineage "+run538);
        var validation538=Objects(report538,"validations").Single(x=>S(x,"Id")==id538);
        Need((int?)validation538["ExitCode"]==0 && (bool?)validation538["TimedOut"]==false &&
            (bool?)validation538["Cancelled"]==false &&
            S(validation538,"StandardOutput").Split('\n').Count(x=>x.TrimEnd('\r')==marker538)==1,"Verification marker "+run538);
    }
    var expected538=AtBaseline(pin538,"docs/planning/backlog.json");
    Need(S(expected538,"plan_version")=="0.1.278","Canonical baseline.");
    var chunk538=Canonical(expected538).Single(x=>S(x,"id")=="M12-W02-C03");
    foreach(var path538 in new[]{"docs/engineering/m12-splitmix64-evidence-rs534.json","docs/planning/decisions/m12-splitmix64-retained-verification-rs535.md","docs/engineering/ProbeM12StableSdkFeatures.cs","docs/planning/decisions/m12-stable-sdk-feature-red-rs536.md","docs/engineering/m12-sdk-feature-evidence-rs536.json","docs/planning/decisions/m12-stable-sdk-retained-verification-rs537.md","docs/planning/decisions/m12-ir-codecs-language-red-closure-rs538.md"})
    {
        Need(File.Exists(path538) && !Objects(chunk538,"files").Any(x=>x.GetValue<string>()==path538),"Closure material "+path538);
        chunk538["files"]!.AsArray().Add(JsonValue.Create(path538));
    }
    foreach(var command538 in new[]{"dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-splitmix64-baseline","dotnet run --file docs/engineering/ProbeM12StableSdkFeatures.cs -- --check","dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-stable-sdk-features"})
    {
        Need(!Objects(chunk538,"commands").Any(x=>x.GetValue<string>()==command538),"New command.");
        chunk538["commands"]!.AsArray().Add(JsonValue.Create(command538));
    }
    chunk538["readiness"]="RS531, RS533, RS535 and RS537 independently verified canonical IR, codecs, SplitMix64 and stable SDK feature baselines. RS538 targets native RED completion and GREEN readiness; canonical lifecycle reconciliation follows durable delivery. No candidate is admitted.";
    chunk538["refinement"]="Investigate C# 15 union representation first in isolation with exact canonical IR bytes and hashes, scope and restrictions, typed refusals, public API and Discovery compatibility, and measured allocations and latency. Investigate source-generated JSON separately with strict guards, graph limits and canonical order unchanged. Defer closed hierarchy syntax pending precise feasibility; decimal and complex are distinct domains, IEEE bits remain unchanged, and Random inventory does not authorize replacing splitmix64/v1. Require independent evidence before integration.";
    expected538["plan_version"]="0.1.279";
    Exact(expected538,Read("docs/planning/backlog.json"),"Canonical RED closure material only.");
    var native538=AtBaseline(pin538,".aura/workflow/plan/project.json");
    var nodes538=Objects(native538,"milestones").SelectMany(Walk).ToArray();
    var red538=nodes538.Single(x=>S(x,"id")=="M12-W02-C03-T1-R");
    var green538=nodes538.Single(x=>S(x,"id")=="M12-W02-C03-T1-G");
    Need(S(red538,"state")=="in-progress" && S(green538,"state")=="not-ready","Native RED baseline.");
    red538["state"]="done";green538["state"]="ready";
    Exact(native538,Read(".aura/workflow/plan/project.json"),"Only RED closure and GREEN readiness.");
    foreach(var path538 in new[]{"docs/engineering/VerifyM12RetainedBenchmark.cs","docs/engineering/ProbeM12StableSdkFeatures.cs",
        "docs/engineering/m12-splitmix64-evidence-rs534.json","docs/engineering/m12-sdk-feature-evidence-rs536.json",
        "docs/planning/decisions/m12-splitmix64-retained-verification-rs535.md","docs/planning/decisions/m12-stable-sdk-retained-verification-rs537.md",
        "global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"})
        Need(AtBaselineText(pin538,path538).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path538).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged authority "+path538);
    Console.WriteLine("MATH-RS538-C03-RED-CLOSURE|verifiedBaselines=4|nativeRed=done|nativeGreen=ready|candidateAdmitted=false|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-splitmix64-red-baseline"])
{
    const string pin534="7cfb60a139bdd1de7f884584126c113107a42bf2";
    const string receipt534=".aura/workflow/reports/RS533/attempt-001.json";
    var report534=Read(receipt534);
    Exact(AtBaseline(pin534,receipt534),report534,"Immutable RS533 receipt.");
    Need(S(report534,"runId")=="RS533" && S(report534,"outcome")=="succeeded" &&
        (int?)report534["attempt"]==1 && S(report534["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report534["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report534["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        (bool?)report534["correctionMode"]==false && report534["boundaryViolations"]!.AsArray().Count==0 &&
        Objects(report534["progress"]!,"transitions").Count()==0,"RS533 lineage.");
    var validation534=Objects(report534,"validations").Single(x=>S(x,"Id")=="math-rs533-retained-codecs-baseline");
    Need((int?)validation534["ExitCode"]==0 && (bool?)validation534["TimedOut"]==false &&
        (bool?)validation534["Cancelled"]==false &&
        S(validation534,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries)
            .Count(x=>x.TrimEnd('\r')=="MATH-RS533-RETAINED-CODECS-BASELINE|inputs=52|binaryIdentities=4|focusedPassed=350|classes=16|canonicalRepresentations=8|recomputedDigests=8|typedRefusals=5|historicalNegativeControls=3|negativeControls=7|rebuild=false|replay=false|productionChanged=false|publication=false|PASS")==1 &&
        (bool?)Read(".workflow/runs/RS533/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS533/preparation-proof.json")["rehearsedValidationCount"]==2,
        "Independent codec baseline verification.");
    var expected534=AtBaseline(pin534,"docs/planning/backlog.json");
    Need(S(expected534,"plan_version")=="0.1.277","Canonical baseline.");
    var chunk534=Canonical(expected534).Single(x=>S(x,"id")=="M12-W02-C03");
    Need(S(Canonical(expected534).Single(x=>S(x,"id")=="M12-W02-C03-T1-R"),"status")=="in_progress" &&
        S(Canonical(expected534).Single(x=>S(x,"id")=="M12-W02-C03-T1-G"),"status")=="planned","Unchanged RED lifecycle.");
    foreach(var path534 in new[]{"docs/engineering/m12-codecs-evidence-rs532.json","docs/planning/decisions/m12-codecs-retained-verification-rs533.md","docs/planning/decisions/m12-splitmix64-red-baseline-rs534.md","docs/engineering/m12-splitmix64-protocol-rs534.json","docs/engineering/ProbeM12SplitMix64Baseline.cs"})
    {
        Need(File.Exists(path534) && !Objects(chunk534,"files").Any(x=>x.GetValue<string>()==path534),"New baseline material "+path534);
        chunk534["files"]!.AsArray().Add(JsonValue.Create(path534));
    }
    foreach(var cmd534 in new[]{"dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-codecs-baseline","dotnet run --file docs/engineering/ProbeM12SplitMix64Baseline.cs -- --check"})
    {
        Need(!Objects(chunk534,"commands").Any(x=>x.GetValue<string>()==cmd534),"New baseline command.");
        chunk534["commands"]!.AsArray().Add(JsonValue.Create(cmd534));
    }
    chunk534["readiness"]="C03 RED in progress. RS533 independently verified the display and interoperability codec baseline. RS534 qualifies the existing SplitMix64 stream, bounded transformations and portable checkpoints; stable SDK feature probes remain separate.";
    chunk534["refinement"]="Reuse 46 qualified Statistics/Quantities/build/test inputs. Require 73 focused tests in five classes, three binary identities, 16 independent vectors with 80 raw words and 80 unit-interval bit patterns, 32 bounded and 16 signed range cases, ten typed refusals and four negative controls. Preserve splitmix64/v1 and its rejection transform; no algorithm substitution.";
    expected534["plan_version"]="0.1.278";
    Exact(expected534,Read("docs/planning/backlog.json"),"Only bounded generator RED refinement.");
    Exact(AtBaseline(pin534,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"Native plan unchanged.");
    foreach(var path534 in new[]{"src/projects/dw.tools.math.statistics/SplitMix64Random.cs",
        "src/projects/dw.tools.math.statistics/SplitMix64PositionCodec.cs","src/projects/dw.tools.math.statistics/BernoulliDistribution64.cs",
        "src/projects/dw.tools.math.statistics/ContinuousUniformDistribution64.cs","src/projects/dw.tools.math.statistics/dw.tools.math.statistics.csproj",
        "src/projects/dw.tools.math.statistics/packages.lock.json","tests/projects/dw.tools.math.statistics.tests/M3W02C03T1Tests.cs",
        "tests/projects/dw.tools.math.statistics.tests/M3W02C03T1RedTests.cs","tests/projects/dw.tools.math.statistics.tests/M3W02C03T2Tests.cs",
        "tests/projects/dw.tools.math.statistics.tests/M3W02C03T2RedTests.cs","tests/projects/dw.tools.math.statistics.tests/M9W01C01BoundedSamplingTests.cs",
        "tests/projects/dw.tools.math.statistics.tests/dw.tools.math.statistics.tests.csproj","tests/projects/dw.tools.math.statistics.tests/packages.lock.json",
        "docs/engineering/VerifyM12RetainedBenchmark.cs","docs/engineering/ProbeM12CodecsBaseline.cs","docs/engineering/m12-codecs-protocol-rs532.json",
        "docs/engineering/m12-integrated-kernels-evidence-rs525.json","docs/engineering/m12-codecs-evidence-rs532.json","docs/planning/decisions/m12-codecs-retained-verification-rs533.md","global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"})
        Need(AtBaselineText(pin534,path534).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path534).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged retained authority "+path534);
    var recipe534=Read("docs/engineering/m12-splitmix64-protocol-rs534.json");
    Need(S(recipe534,"sourceCommit")==pin534 && S(recipe534,"sdk")=="11.0.100" && S(recipe534,"tfm")=="net11.0" &&
        (int?)recipe534["inputCount"]==46 && (int?)recipe534["focusedTests"]==73 &&
        recipe534["classes"]!.AsObject().Count==5 && recipe534["classes"]!.AsObject().Sum(x=>x.Value!.GetValue<int>())==73 &&
        Objects(recipe534,"seeds").Count()==4 && Objects(recipe534,"counters").Count()==4 && (int?)recipe534["drawsPerVector"]==5 &&
        Objects(recipe534,"bounds").Count()==4 && Objects(recipe534,"budgets").Count()==2 &&
        Objects(recipe534,"signedRanges").Count()==4 && recipe534["historicalVectors"]!.AsObject().Count==3 &&
        S(recipe534,"algorithm")=="splitmix64/v1" && S(recipe534,"boundedTransform")=="splitmix64-bounded-rejection/v1" &&
        (int?)recipe534["typedRefusals"]==10 && (int?)recipe534["negativeControls"]==4,"Bounded generator protocol.");
    Console.WriteLine("MATH-RS534-SPLITMIX64-RED-SCOPE|codecBaselineVerified=true|nativeRed=in-progress|inputs=46|focusedTests=73|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-codecs-red-baseline"])
{
    const string pin532="9fbe1f334022ec5198c65a4b071e34647722f09c";
    const string receipt532=".aura/workflow/reports/RS531/attempt-001.json";
    var report532=Read(receipt532);
    Exact(AtBaseline(pin532,receipt532),report532,"Immutable RS531 receipt.");
    Need(S(report532,"runId")=="RS531" && S(report532,"outcome")=="succeeded" &&
        (int?)report532["attempt"]==1 && S(report532["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report532["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report532["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        (bool?)report532["correctionMode"]==false && report532["boundaryViolations"]!.AsArray().Count==0 &&
        Objects(report532["progress"]!,"transitions").Count()==0,"RS531 lineage.");
    var validation532=Objects(report532,"validations").Single(x=>S(x,"Id")=="math-rs531-retained-ir-canonical-baseline");
    Need((int?)validation532["ExitCode"]==0 && (bool?)validation532["TimedOut"]==false &&
        (bool?)validation532["Cancelled"]==false &&
        S(validation532,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries)
            .Count(x=>x.TrimEnd('\r')=="MATH-RS531-RETAINED-IR-CANONICAL-BASELINE|inputs=32|binaryIdentities=3|focusedPassed=26|historicalFixtures=5|canonicalCases=13|recomputedDigests=26|typedRefusals=13|historicalNegativeControls=3|negativeControls=6|rebuild=false|replay=false|productionChanged=false|publication=false|PASS")==1 &&
        (bool?)Read(".workflow/runs/RS531/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS531/preparation-proof.json")["rehearsedValidationCount"]==2,
        "Independent IR baseline verification.");
    var expected532=AtBaseline(pin532,"docs/planning/backlog.json");
    Need(S(expected532,"plan_version")=="0.1.276","Canonical baseline.");
    var chunk532=Canonical(expected532).Single(x=>S(x,"id")=="M12-W02-C03");
    Need(S(Canonical(expected532).Single(x=>S(x,"id")=="M12-W02-C03-T1-R"),"status")=="in_progress" &&
        S(Canonical(expected532).Single(x=>S(x,"id")=="M12-W02-C03-T1-G"),"status")=="planned","Unchanged RED lifecycle.");
    foreach(var path532 in new[]{"docs/engineering/m12-ir-canonical-evidence-rs530.json","docs/planning/decisions/m12-ir-canonical-retained-verification-rs531.md","docs/planning/decisions/m12-codecs-red-baseline-rs532.md","docs/engineering/m12-codecs-protocol-rs532.json","docs/engineering/ProbeM12CodecsBaseline.cs"})
    {
        Need(File.Exists(path532) && !Objects(chunk532,"files").Any(x=>x.GetValue<string>()==path532),"New baseline material "+path532);
        chunk532["files"]!.AsArray().Add(JsonValue.Create(path532));
    }
    foreach(var cmd532 in new[]{"dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-ir-canonical-baseline","dotnet run --file docs/engineering/ProbeM12CodecsBaseline.cs -- --check"})
    {
        Need(!Objects(chunk532,"commands").Any(x=>x.GetValue<string>()==cmd532),"New baseline command.");
        chunk532["commands"]!.AsArray().Add(JsonValue.Create(cmd532));
    }
    chunk532["readiness"]="C03 RED in progress. RS531 independently verified the canonical IR baseline. RS532 qualifies the current-source display and interoperability codecs; SplitMix64 and stable SDK feature probes remain separate.";
    chunk532["refinement"]="Reuse 23 verified IR/Quantities/build inputs, 11 historical codec source/build inputs and 18 historical codec test inputs. Qualify 350 tests in 16 classes, four binary identities, eight literal representation cases, five typed refusals and three negative controls on an isolated locked audited net11 graph. Retain raw serialization without claiming general inverse typography.";
    expected532["plan_version"]="0.1.277";
    Exact(expected532,Read("docs/planning/backlog.json"),"Only bounded codec RED refinement.");
    Exact(AtBaseline(pin532,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"Native plan unchanged.");
    foreach(var path532 in new[]{"src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs",
        "src/projects/dw.tools.math.ir/IrCanonicalJsonGuard.cs","src/projects/dw.tools.math.ir/IrCanonicalHashes.cs",
        "src/projects/dw.tools.math.codecs/CanonicalMathNotation.cs","src/projects/dw.tools.math.codecs/BoundedLatexImporter.cs",
        "src/projects/dw.tools.math.codecs/ExactMathMlInterop.cs","src/projects/dw.tools.math.codecs/ExactOfficeOmmlCodec.cs",
        "src/projects/dw.tools.math.codecs/MarkdownUnicodeMathCodec.cs","src/projects/dw.tools.math.codecs/dw.tools.math.codecs.csproj",
        "src/projects/dw.tools.math.codecs/packages.lock.json","tests/projects/dw.tools.math.codecs.tests/dw.tools.math.codecs.tests.csproj",
        "tests/projects/dw.tools.math.codecs.tests/packages.lock.json","docs/engineering/VerifyM12RetainedBenchmark.cs",
        "docs/engineering/ProbeM12IrCanonicalBaseline.cs","docs/engineering/m12-ir-canonical-protocol-rs530.json",
        "docs/engineering/m12-ir-canonical-evidence-rs530.json","docs/planning/decisions/m12-ir-canonical-retained-verification-rs531.md","global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"})
        Need(AtBaselineText(pin532,path532).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path532).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged retained authority "+path532);
    var recipe532=Read("docs/engineering/m12-codecs-protocol-rs532.json");
    Need(S(recipe532,"sourceCommit")==pin532 && S(recipe532,"sdk")=="11.0.100" && S(recipe532,"tfm")=="net11.0" &&
        (int?)recipe532["inputCount"]==52 && (int?)recipe532["focusedTests"]==350 &&
        recipe532["classes"]!.AsObject().Count==16 && recipe532["classes"]!.AsObject().Sum(x=>x.Value!.GetValue<int>())==350 &&
        recipe532["goldens"]!.AsObject().Count==8 && recipe532["refusals"]!.AsObject().Count==5 &&
        (int?)recipe532["negativeControls"]==3,"Bounded codec protocol.");
    Console.WriteLine("MATH-RS532-CODECS-RED-SCOPE|canonicalBaselineVerified=true|nativeRed=in-progress|inputs=52|focusedTests=350|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-ir-canonical-red-baseline"])
{
    const string pin530="db2085b26fcca8f466c9160f89c439c928e18449";
    const string receipt530=".aura/workflow/reports/RS529/attempt-001.json";
    var report530=Read(receipt530);
    Exact(AtBaseline(pin530,receipt530),report530,"Immutable RS529 receipt.");
    Need(S(report530,"runId")=="RS529" && S(report530,"outcome")=="succeeded" &&
        (int?)report530["attempt"]==1 && S(report530["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report530["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report530["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        (bool?)report530["correctionMode"]==false && report530["boundaryViolations"]!.AsArray().Count==0 &&
        Objects(report530["preparationValidationEvidence"]!,"validations").Any(x=>S(x,"id")=="math-rs529-m12-ir-codecs-language-red-readiness") &&
        (bool?)Read(".workflow/runs/RS529/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS529/preparation-proof.json")["rehearsedValidationCount"]==10,"RS529 lineage.");
    string[] ids530=["M12-W02-C03","M12-W02-C03-T1","M12-W02-C03-T1-R"];
    var transitions530=Objects(report530["progress"]!,"transitions").ToArray();
    Need(transitions530.Length==3 && transitions530.Select(x=>S(x,"id")).ToHashSet(StringComparer.Ordinal).SetEquals(ids530) &&
        transitions530.All(x=>S(x,"beforeState")=="not-ready" && S(x,"afterState")=="ready" && (bool?)x["completed"]==false),"Delivered C03 RED readiness.");
    var expected530=AtBaseline(pin530,"docs/planning/backlog.json");
    Need(S(expected530,"plan_version")=="0.1.275","Canonical baseline.");
    var nodes530=Canonical(expected530).ToArray();
    foreach(var id530 in ids530)
    {
        var node530=nodes530.Single(x=>S(x,"id")==id530);
        Need(S(node530,"status")=="planned" && node530["evidence"]!.AsArray().Count==0,"Canonical activation baseline "+id530);
        node530["status"]="in_progress";
    }
    Need(S(nodes530.Single(x=>S(x,"id")=="M12-W02-C02"),"status")=="done","Previous C02 closure.");
    var chunk530=nodes530.Single(x=>S(x,"id")=="M12-W02-C03");
    foreach(var path530 in new[]{"docs/planning/decisions/m12-ir-canonical-red-baseline-rs530.md","docs/engineering/m12-ir-canonical-protocol-rs530.json","docs/engineering/ProbeM12IrCanonicalBaseline.cs"})
    {
        Need(File.Exists(path530) && !Objects(chunk530,"files").Any(x=>x.GetValue<string>()==path530),"Baseline material "+path530);
        chunk530["files"]!.AsArray().Add(JsonValue.Create(path530));
    }
    Need(chunk530["commands"]!.AsArray().Count==0,"Initial baseline command.");
    chunk530["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/engineering/ProbeM12IrCanonicalBaseline.cs -- --check"));
    chunk530["readiness"]="C03 RED in progress. RS530 qualifies the current-source math-ir/1 canonical byte, hash and typed refusal baseline. Codec, SplitMix64 and stable SDK feature probes remain separate.";
    chunk530["refinement"]="Reuse the 23 qualified IR/Quantities/build inputs and nine historical IR test inputs. Require 26 exact focused tests, three binary identities, 13 independent literal cases with five historical fixtures, 13 typed refusals and three negative controls on an isolated locked audited net11 graph. No timing, production change or candidate admission.";
    expected530["plan_version"]="0.1.276";
    Exact(expected530,Read("docs/planning/backlog.json"),"Canonical RED activation and baseline only.");
    var native530=AtBaseline(pin530,".aura/workflow/plan/project.json");
    var n530=Objects(native530,"milestones").SelectMany(Walk).ToArray();
    foreach(var id530 in ids530)
    {
        var node530=n530.Single(x=>S(x,"id")==id530);
        Need(S(node530,"state")=="ready","Native RED baseline "+id530);
        node530["state"]="in-progress";
    }
    Exact(native530,Read(".aura/workflow/plan/project.json"),"Only native RED activation.");
    foreach(var path530 in new[]{"src/projects/dw.tools.math.ir/IrModel.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs",
        "src/projects/dw.tools.math.ir/IrCanonicalJsonGuard.cs","src/projects/dw.tools.math.ir/IrCanonicalHashes.cs",
        "src/projects/dw.tools.math.ir/IrGraphLimits.cs","src/projects/dw.tools.math.ir/IrMatrix.cs",
        "src/projects/dw.tools.math.ir/dw.tools.math.ir.csproj","src/projects/dw.tools.math.ir/packages.lock.json",
        "src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactRationalBudget.cs","src/projects/dw.quantities/ExactBinaryNumber.cs",
        "tests/projects/dw.tools.math.ir.tests/M2W01C03Tests.cs","tests/projects/dw.tools.math.ir.tests/M2W01C03BoundaryTests.cs",
        "tests/projects/dw.tools.math.ir.tests/M2W01C03BoundaryRedTests.cs","tests/projects/dw.tools.math.ir.tests/M2W01C03RedTests.cs",
        "tests/projects/dw.tools.math.ir.tests/dw.tools.math.ir.tests.csproj","tests/projects/dw.tools.math.ir.tests/packages.lock.json",
        "docs/engineering/ProbeM12QuantitiesCompatibility.cs","docs/engineering/m12-ir-replay-evidence-rs460.json",
        "docs/engineering/m12-integrated-kernels-evidence-rs525.json","docs/planning/decisions/m12-ir-codecs-language-red-readiness-rs529.md",
        "global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"})
        Need(AtBaselineText(pin530,path530).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path530).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged baseline input "+path530);
    foreach(var path530 in new[]{"docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json",
        "docs/discovery/agent-surface-candidates.json"})
        Exact(AtBaseline(pin530,path530),Read(path530),"Unchanged Discovery authority "+path530);
    var recipe530=Read("docs/engineering/m12-ir-canonical-protocol-rs530.json");
    Need(S(recipe530,"sourceCommit")==pin530 && S(recipe530,"sdk")=="11.0.100" && S(recipe530,"tfm")=="net11.0" &&
        (int?)recipe530["inputCount"]==32 && (int?)recipe530["focusedTests"]==26 && (int?)recipe530["historicalFixtures"]==5 &&
        Objects(recipe530,"goldens").Count()==13 && Objects(recipe530,"refusals").Count()==13 && (int?)recipe530["negativeControls"]==3,"Bounded protocol.");
    Console.WriteLine("MATH-RS530-IR-CANONICAL-RED-ACTIVATION|nativeC03Red=in-progress|inputs=32|focusedTests=26|canonicalCases=13|typedRefusals=13|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-ir-codecs-language-red-readiness"])
{
    const string pin529="d0e64519b07e7745ce5deb104e605b1768bfc3e6";
    const string receipt529=".aura/workflow/reports/RS528/attempt-001.json";
    var report529=Read(receipt529);
    Exact(AtBaseline(pin529,receipt529),report529,"Immutable RS528 receipt.");
    Need(S(report529,"runId")=="RS528" && S(report529,"outcome")=="succeeded" &&
        (int?)report529["attempt"]==1 && S(report529["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report529["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report529["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        (bool?)report529["correctionMode"]==false && report529["boundaryViolations"]!.AsArray().Count==0 &&
        Objects(report529["preparationValidationEvidence"]!,"validations").Any(x=>S(x,"id")=="math-rs528-m12-kernels-verification-closure") &&
        (bool?)Read(".workflow/runs/RS528/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS528/preparation-proof.json")["rehearsedValidationCount"]==10,
        "RS528 closure lineage.");
    string[] closed529=["M12-W02-C02","M12-W02-C02-T1","M12-W02-C02-T1-V"];
    var transitions529=Objects(report529["progress"]!,"transitions").ToArray();
    Need(transitions529.Length==3 && transitions529.Select(x=>S(x,"id")).ToHashSet(StringComparer.Ordinal).SetEquals(closed529) &&
        transitions529.All(x=>S(x,"beforeState")=="in-progress" && S(x,"afterState")=="done" && (bool?)x["completed"]==true),"Delivered C02 closure.");
    var expected529=AtBaseline(pin529,"docs/planning/backlog.json");
    Need(S(expected529,"plan_version")=="0.1.274","Canonical baseline.");
    var nodes529=Canonical(expected529).ToArray();
    foreach(var id529 in closed529)
    {
        var node529=nodes529.Single(x=>S(x,"id")==id529);
        Need(S(node529,"status")=="in_progress" && node529["evidence"]!.AsArray().Count==0,"Canonical closure baseline "+id529);
        node529["status"]="done";
        node529["evidence"]!.AsArray().Add(JsonValue.Create(receipt529));
    }
    nodes529.Single(x=>S(x,"id")=="M12-W02-C02")["readiness"]="C02 completed by durable RS528: eight measured hypotheses, three verified integrations, four rejections and one design-only result. The combined 37 focused tests, four corpus identities and 577 scoped surface entries are qualified; all lifecycle levels are reconciled. No global performance or publication claim.";
    var next529=nodes529.Single(x=>S(x,"id")=="M12-W02-C03");
    Need(S(next529,"status")=="planned" && next529["files"]!.AsArray().Count==0 &&
        next529["commands"]!.AsArray().Count==0 && File.Exists("docs/planning/decisions/m12-ir-codecs-language-red-readiness-rs529.md"),"C03 readiness baseline.");
    next529["files"]!.AsArray().Add(JsonValue.Create("docs/planning/decisions/m12-ir-codecs-language-red-readiness-rs529.md"));
    next529["readiness"]="RS529 reconciles C02 closure and targets native C03 RED readiness. Begin with a current-source math-ir/1 canonical byte, hash and refusal baseline; canonical C03 lifecycle remains planned until readiness is delivered. No candidate is admitted.";
    next529["refinement"]="Reuse IrModel, IrCanonicalJsonCodec, IrCanonicalJsonGuard, IrCanonicalHashes and existing IR boundary tests. First pin exact canonical bytes and semantic/presentation digests, signed-zero and finite IEEE bits, exact rational and scope identity, malformed and oversized input refusals. Separately qualify codecs and SplitMix64 vectors/checkpoints, then probe stable SDK11/C#15 language and BCL features in isolated projects; admit only measured or explicitly justified compatible changes.";
    expected529["plan_version"]="0.1.275";
    Exact(expected529,Read("docs/planning/backlog.json"),"Canonical C02 reconciliation and C03 readiness only.");
    var native529=AtBaseline(pin529,".aura/workflow/plan/project.json");
    var n529=Objects(native529,"milestones").SelectMany(Walk).ToArray();
    Need(closed529.All(id=>S(n529.Single(x=>S(x,"id")==id),"state")=="done"),"Native C02 closed.");
    foreach(var id529 in new[]{"M12-W02-C03","M12-W02-C03-T1","M12-W02-C03-T1-R"})
    {
        var node529=n529.Single(x=>S(x,"id")==id529);
        Need(S(node529,"state")=="not-ready","Native readiness baseline "+id529);
        node529["state"]="ready";
    }
    Exact(native529,Read(".aura/workflow/plan/project.json"),"Only C03 RED readiness admitted.");
    foreach(var path529 in new[]{"src/projects/dw.tools.math.ir/IrModel.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs",
        "src/projects/dw.tools.math.ir/IrCanonicalJsonGuard.cs","src/projects/dw.tools.math.ir/IrCanonicalHashes.cs",
        "src/projects/dw.tools.math.ir/IrGraphLimits.cs","src/projects/dw.tools.math.ir/IrMatrix.cs",
        "src/projects/dw.tools.math.ir/dw.tools.math.ir.csproj","src/projects/dw.tools.math.ir/packages.lock.json",
        "tests/projects/dw.tools.math.ir.tests/M2W01C03Tests.cs","tests/projects/dw.tools.math.ir.tests/M2W01C03BoundaryTests.cs",
        "tests/projects/dw.tools.math.ir.tests/dw.tools.math.ir.tests.csproj","tests/projects/dw.tools.math.ir.tests/packages.lock.json",
        "src/projects/dw.tools.math.codecs/CanonicalMathNotation.cs","src/projects/dw.tools.math.codecs/ExactMathMlInterop.cs",
        "src/projects/dw.tools.math.codecs/ExactOfficeOmmlCodec.cs","src/projects/dw.tools.math.codecs/MarkdownUnicodeMathCodec.cs",
        "src/projects/dw.tools.math.statistics/SplitMix64Random.cs","src/projects/dw.tools.math.statistics/SplitMix64PositionCodec.cs",
        "tests/projects/dw.tools.math.statistics.tests/M3W02C03T1Tests.cs","tests/projects/dw.tools.math.statistics.tests/M3W02C03T2Tests.cs",
        "docs/engineering/ProbeM8Sdk11Compiler.cs","docs/engineering/ProbeM8Net11IrSource.cs","docs/engineering/ProbeM8Net11CodecsSource.cs",
        "docs/engineering/m12-ir-replay-evidence-rs460.json","docs/planning/decisions/m12-kernels-verification-closure-rs528.md",
        "global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"})
        Need(AtBaselineText(pin529,path529).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path529).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged readiness input "+path529);
    foreach(var path529 in new[]{"docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json",
        "docs/discovery/agent-surface-candidates.json"})
        Exact(AtBaseline(pin529,path529),Read(path529),"Unchanged Discovery authority "+path529);
    Console.WriteLine("MATH-RS529-IR-CODECS-LANGUAGE-RED-READINESS|canonicalC02=done|nativeC03Red=ready|candidateAdmitted=false|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-kernels-verification-closure"])
{
    const string pin528="c55e6e3b393ce44ad6f7adfbd72b8b541a5ba3fb";
    foreach(var (run528,id528,proofCount528,markers528) in new[]{
        ("RS526","math-rs526-retained-integrated-kernels",2,new[]{"MATH-RS526-NEGATIVE|altered-admitted-source|PASS","MATH-RS526-NEGATIVE|altered-binary-identity|PASS","MATH-RS526-NEGATIVE|altered-test-roster|PASS","MATH-RS526-NEGATIVE|altered-corpus-marker|PASS","MATH-RS526-NEGATIVE|altered-report-digest|PASS","MATH-RS526-RETAINED-INTEGRATED-KERNELS|historicalInputs=44|historicalTestInputs=29|newTestFiles=3|currentInputs=76|admittedSourceDeltas=3|freshBinaryIdentities=7|statisticsPassed=12|numericsPassed=25|finiteCases=1540|exactCases=672|orderedCases=168|ownershipCases=36|legacySelfTests=3|negativeControls=5|rebuild=false|replay=false|productionChanged=false|publication=false|PASS"}),
        ("RS527","math-rs527-retained-kernel-compatibility",7,new[]{"MATH-RS527-SURFACE|assembly=dw.tools.math.statistics|types=23|entries=333|sha256=dd0692b03eef7298940529d41a05fea784b1443c7d3670296e28e8202f54c02e|differences=0|PASS","MATH-RS527-SURFACE|assembly=dw.tools.math.numerics|types=18|entries=244|sha256=645a1eed87f279a22e5c1321061d7786b6085fb58a90b24777ae9ee3f6eea03e|differences=0|PASS","MATH-RS527-NEGATIVE|altered-surface|PASS","MATH-RS527-NEGATIVE|substituted-binary|PASS","MATH-RS527-API|contexts=3|scopedAssemblies=2|types=41|surfaceEntries=577|differences=0|completeApi=false|abi=false|PASS","MATH-RS527-NEGATIVE|substituted-discovery-id|PASS","MATH-RS527-KERNEL-COMPATIBILITY|contexts=3|scopedAssemblies=2|differences=0|admittedCapabilities=4|addedAgentCallable=0|brokerReady=0|deferredNumerics=3|negativeControls=3|completeApi=false|abi=false|rebuild=false|productionChanged=false|publication=false|PASS"})
    })
    {
        var path528=".aura/workflow/reports/"+run528+"/attempt-001.json";
        var report528=Read(path528);
        Exact(AtBaseline(pin528,path528),report528,"Immutable receipt "+run528);
        Need(S(report528,"runId")==run528 && S(report528,"outcome")=="succeeded" &&
            (int?)report528["attempt"]==1 && S(report528["executor"]!,"toolVersion")=="0.1.82" &&
            (int?)report528["priorInvocationFailures"]!["count"]==0 &&
            (bool?)report528["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
            (bool?)report528["correctionMode"]==false && report528["boundaryViolations"]!.AsArray().Count==0 &&
            Objects(report528["progress"]!,"transitions").Count()==0,"Verification lineage "+run528);
        var result528=Objects(report528,"validations").Single(x=>S(x,"Id")==id528);
        var actual528=S(result528,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries)
            .Select(x=>x.TrimEnd('\r')).Where(x=>x.StartsWith("MATH-"+run528+"-",StringComparison.Ordinal)).ToArray();
        Need((int?)result528["ExitCode"]==0 && (bool?)result528["TimedOut"]==false &&
            (bool?)result528["Cancelled"]==false && actual528.SequenceEqual(markers528,StringComparer.Ordinal),
            "Exact verification markers "+run528);
        var proof528=Read(".workflow/runs/"+run528+"/preparation-proof.json");
        Need((bool?)proof528["payloadCompiled"]==true && (int?)proof528["rehearsedValidationCount"]==proofCount528,
            "Verification preparation "+run528);
    }
    const string greenPath528=".aura/workflow/reports/RS524/attempt-001.json";
    var greenReceipt528=Read(greenPath528);
    Exact(AtBaseline(pin528,greenPath528),greenReceipt528,"Immutable GREEN receipt.");
    Need(S(greenReceipt528,"outcome")=="succeeded" && (bool?)greenReceipt528["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        Objects(greenReceipt528["progress"]!,"completions").Count(x=>S(x,"id")=="M12-W02-C02-T1-G")==1 &&
        Objects(greenReceipt528["preparationValidationEvidence"]!,"validations").Any(x=>S(x,"id")=="math-rs524-m12-kernels-green-closure") &&
        (bool?)Read(".workflow/runs/RS524/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS524/preparation-proof.json")["rehearsedValidationCount"]==10,"Measured GREEN closure proof.");
    const string combinedPath528=".aura/workflow/reports/RS525/attempt-001.json";
    var combined528=Read(combinedPath528);
    Exact(AtBaseline(pin528,combinedPath528),combined528,"Immutable combined qualification receipt.");
    Need(S(combined528,"outcome")=="succeeded" && (bool?)combined528["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        Objects(combined528["progress"]!,"transitions").Count(x=>S(x,"id")=="M12-W02-C02-T1-V" && S(x,"afterState")=="in-progress")==1 &&
        Objects(combined528["preparationValidationEvidence"]!,"validations").Any(x=>S(x,"id")=="math-rs525-m12-integrated-kernels-verification") &&
        (bool?)Read(".workflow/runs/RS525/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS525/preparation-proof.json")["rehearsedValidationCount"]==10,"Combined qualification activation proof.");
    var apiReceipt528=Read(".aura/workflow/reports/RS527/attempt-001.json");
    var discoveryProof528=apiReceipt528["preparationValidationEvidence"]!;
    Need(S(discoveryProof528,"mode")=="reused" && new[]{"manifest-check","bundled-manifest","strict-binding","bundle-consistency","navigation"}
        .All(id=>Objects(discoveryProof528,"validations").Count(x=>S(x,"id")=="math-rs527-"+id && S(x,"classification")=="structural")==1),
        "Five established Discovery validation receipts.");
    var expected528=AtBaseline(pin528,"docs/planning/backlog.json");
    Need(S(expected528,"plan_version")=="0.1.273","Canonical closure baseline.");
    var chunk528=Canonical(expected528).Single(x=>S(x,"id")=="M12-W02-C02");
    var red528=Canonical(expected528).Single(x=>S(x,"id")=="M12-W02-C02-T1-R");
    var green528=Canonical(expected528).Single(x=>S(x,"id")=="M12-W02-C02-T1-G");
    var verify528=Canonical(expected528).Single(x=>S(x,"id")=="M12-W02-C02-T1-V");
    Need(S(chunk528,"status")=="in_progress" && S(red528,"status")=="done" && S(green528,"status")=="done" &&
        S(verify528,"status")=="in_progress" && Objects(green528,"evidence").Select(x=>x.GetValue<string>())
        .SequenceEqual(new[]{greenPath528},StringComparer.Ordinal) && verify528["evidence"]!.AsArray().Count==0,"Canonical lifecycle.");
    foreach(var path528 in new[]{"docs/engineering/m12-integrated-kernels-evidence-rs525.json","docs/planning/decisions/m12-integrated-kernels-retained-verification-rs526.md","docs/planning/decisions/m12-kernel-api-discovery-verification-rs527.md","docs/engineering/ProbeM12QuantitiesCompatibility.cs","docs/planning/decisions/m12-kernels-verification-closure-rs528.md"})
    {
        Need(File.Exists(path528) && !Objects(chunk528,"files").Any(x=>x.GetValue<string>()==path528),"New closure material "+path528);
        chunk528["files"]!.AsArray().Add(JsonValue.Create(path528));
    }
    foreach(var cmd528 in new[]{"dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-integrated-kernels","dotnet run --file docs/engineering/ProbeM12QuantitiesCompatibility.cs -- --check-retained-kernel-compatibility"})
    {
        Need(!Objects(chunk528,"commands").Any(x=>x.GetValue<string>()==cmd528),"New verification command.");
        chunk528["commands"]!.AsArray().Add(JsonValue.Create(cmd528));
    }
    chunk528["readiness"]="RS526 and RS527 establish independent combined kernel and scoped API/Discovery verification. RS528 targets native Verification, task and C02 completion. Canonical lifecycle reconciliation follows the durable receipt; C03 IR, codecs and language modernization remains separate.";
    chunk528["refinement"]="Eight measured dispositions, three admitted source deltas, 76 combined inputs, 37 passing focused tests, 2416 corpus cases, seven binary identities, 41 exported types and 577 surface entries with zero differences are accounted for. Preserve four existing Discovery capabilities and zero BrokerReady entries. No complete API, ABI, global performance or publication claim.";
    expected528["plan_version"]="0.1.274";
    Exact(expected528,Read("docs/planning/backlog.json"),"Canonical closure evidence delta.");
    var native528=AtBaseline(pin528,".aura/workflow/plan/project.json");
    var nodes528=Objects(native528,"milestones").SelectMany(Walk).ToArray();
    foreach(var id528 in new[]{"M12-W02-C02-T1-V","M12-W02-C02-T1","M12-W02-C02"})
    {
        var node528=nodes528.Single(x=>S(x,"id")==id528);
        Need(S(node528,"state")=="in-progress","Native closure baseline "+id528);
        node528["state"]="done";
    }
    Exact(native528,Read(".aura/workflow/plan/project.json"),"Only bounded C02 closure.");
    foreach(var path528 in new[]{"docs/discovery/qualification/m8-discovery-manifest.json",
        ".agents/skills/dw-tools-math/references/manifest.json","docs/discovery/agent-surface-candidates.json","global.json",
        "docs/engineering/m12-integrated-kernels-evidence-rs525.json"})
        Exact(AtBaseline(pin528,path528),Read(path528),"Unchanged authority "+path528);
    foreach(var path528 in new[]{"src/projects/dw.tools.math.statistics/QuantileStatistics64.cs",
        "src/projects/dw.tools.math.statistics/StreamingMoments64.cs","src/projects/dw.tools.math.numerics/NumericalMatrices.cs",
        "tests/projects/dw.tools.math.statistics.tests/M12ExactQuantileSelectionIntegrationTests.cs",
        "tests/projects/dw.tools.math.numerics.tests/M12ContiguousNumericalAccessIntegrationTests.cs",
        "tests/projects/dw.tools.math.numerics.tests/M12NumericalOutputAllocationIntegrationTests.cs",
        "docs/engineering/VerifyM12RetainedBenchmark.cs","docs/engineering/ProbeM12IntegratedKernelsVerification.cs",
        "docs/engineering/ProbeM12QuantitiesCompatibility.cs","docs/planning/decisions/m12-kernel-api-discovery-verification-rs527.md","docs/planning/decisions/m12-integrated-kernels-retained-verification-rs526.md","docs/planning/decisions/m12-kernels-green-closure-rs524.md"})
        Need(AtBaselineText(pin528,path528).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path528).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged authority "+path528);
    Console.WriteLine("MATH-RS528-KERNELS-CLOSURE|experiments=8|integrated=3|rejected=4|designOnly=1|currentInputs=76|focusedPassed=37|corpusCases=2416|freshBinaryIdentities=7|scopedTypes=41|surfaceEntries=577|differences=0|admittedCapabilities=4|brokerReady=0|nativeVerification=done|nativeTask=done|nativePhase=done|canonicalReconciliation=pending|publication=false|PASS");
    return;
}
if (args is ["--m12-integrated-kernels-verification"])
{
    const string pin525="29c08e1edec98e2d791bd06a94a92ff6842dce4c";
    const string receipt525=".aura/workflow/reports/RS524/attempt-001.json";
    var report525=Read(receipt525);
    Exact(AtBaseline(pin525,receipt525),report525,"Immutable RS524 receipt.");
    Need(S(report525,"runId")=="RS524" && S(report525,"outcome")=="succeeded" &&
        (int?)report525["attempt"]==1 && S(report525["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report525["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report525["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        (bool?)report525["correctionMode"]==false && report525["boundaryViolations"]!.AsArray().Count==0,"RS524 lineage.");
    var transitions525=Objects(report525["progress"]!,"transitions").ToArray();
    Need(transitions525.Length==2 &&
        transitions525.Any(x=>S(x,"id")=="M12-W02-C02-T1-G" && S(x,"beforeState")=="in-progress" && S(x,"afterState")=="done" && (bool?)x["completed"]==true) &&
        transitions525.Any(x=>S(x,"id")=="M12-W02-C02-T1-V" && S(x,"beforeState")=="not-ready" && S(x,"afterState")=="ready" && (bool?)x["completed"]==false),"Delivered GREEN closure.");
    Need(Objects(report525["preparationValidationEvidence"]!,"validations").Any(x=>S(x,"id")=="math-rs524-m12-kernels-green-closure") &&
        (bool?)Read(".workflow/runs/RS524/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS524/preparation-proof.json")["rehearsedValidationCount"]==10,"GREEN closure proof.");
    var expected525=AtBaseline(pin525,"docs/planning/backlog.json");
    Need(S(expected525,"plan_version")=="0.1.272","Canonical baseline.");
    var chunk525=Canonical(expected525).Single(x=>S(x,"id")=="M12-W02-C02");
    var red525=Canonical(expected525).Single(x=>S(x,"id")=="M12-W02-C02-T1-R");
    var green525=Canonical(expected525).Single(x=>S(x,"id")=="M12-W02-C02-T1-G");
    var verify525=Canonical(expected525).Single(x=>S(x,"id")=="M12-W02-C02-T1-V");
    Need(S(red525,"status")=="done" && S(green525,"status")=="in_progress" && S(verify525,"status")=="planned" &&
        green525["evidence"]!.AsArray().Count==0 && verify525["evidence"]!.AsArray().Count==0,"Canonical lifecycle baseline.");
    green525["status"]="done";
    green525["evidence"]!.AsArray().Add(JsonValue.Create(receipt525));
    verify525["status"]="in_progress";
    foreach(var path525 in new[]{"docs/planning/decisions/m12-integrated-kernels-verification-rs525.md","docs/engineering/ProbeM12IntegratedKernelsVerification.cs"})
    {
        Need(File.Exists(path525) && !Objects(chunk525,"files").Any(x=>x.GetValue<string>()==path525),"New verification material "+path525);
        chunk525["files"]!.AsArray().Add(JsonValue.Create(path525));
    }
    const string command525="dotnet run --file docs/engineering/ProbeM12IntegratedKernelsVerification.cs -- --check";
    Need(!Objects(chunk525,"commands").Any(x=>x.GetValue<string>()==command525),"New verification command.");
    chunk525["commands"]!.AsArray().Add(JsonValue.Create(command525));
    chunk525["readiness"]="RED and GREEN done; Verification in progress. RS525 qualifies the combined current Statistics and Numerics graph, focused contracts and existing corpus identities. Scoped API and Discovery verification remains separate.";
    chunk525["refinement"]="Preserve the eight measured dispositions, three admitted source deltas and scalar order. Reconcile 76 current input identities, qualify 37 focused tests, four existing corpora, three legacy self-tests and seven fresh binary identities on one isolated locked audited net11 graph. No timing replay or new API.";
    expected525["plan_version"]="0.1.273";
    Exact(expected525,Read("docs/planning/backlog.json"),"Canonical verification activation only.");
    var native525=AtBaseline(pin525,".aura/workflow/plan/project.json");
    var nodes525=Objects(native525,"milestones").SelectMany(Walk).ToArray();
    Need(S(nodes525.Single(x=>S(x,"id")=="M12-W02-C02-T1-R"),"state")=="done" &&
        S(nodes525.Single(x=>S(x,"id")=="M12-W02-C02-T1-G"),"state")=="done","Native RED and GREEN baseline.");
    var nativeVerify525=nodes525.Single(x=>S(x,"id")=="M12-W02-C02-T1-V");
    Need(S(nativeVerify525,"state")=="ready","Native verification baseline.");
    nativeVerify525["state"]="in-progress";
    Exact(native525,Read(".aura/workflow/plan/project.json"),"Only verification activation admitted.");
    foreach(var path525 in new[]{"src/projects/dw.tools.math.statistics/QuantileStatistics64.cs","src/projects/dw.tools.math.statistics/StreamingMoments64.cs",
        "src/projects/dw.tools.math.numerics/NumericalMatrices.cs","tools/dw.tools.math.benchmarks/Program.cs",
        "tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj","tools/dw.tools.math.benchmarks/packages.lock.json",
        "docs/engineering/VerifyM12RetainedBenchmark.cs","docs/engineering/ProbeM12IntegratedExactQuantiles.cs","docs/engineering/ProbeM12IntegratedOutputAllocation.cs",
        "docs/planning/decisions/m12-kernels-green-closure-rs524.md","docs/engineering/fixtures/M12QuantileSelectionCorpus.cs",
        "docs/engineering/fixtures/M12ExactQuantileCorpus.cs","docs/engineering/fixtures/M12GenericMathKernelCorpus.cs","docs/engineering/fixtures/M12NumericalOutputOwnershipCorpus.cs"})
        Need(AtBaselineText(pin525,path525).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path525).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged authority "+path525);
    Console.WriteLine("MATH-RS525-KERNELS-VERIFICATION-ACTIVATION|nativeRed=done|nativeGreen=done|nativeVerify=in-progress|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-kernels-green-closure"])
{
    const string pin524="2ed79284f0943928626fe3a141a992b8f9dbfdc4";
    foreach(var (run524,id524,marker524,prepFailures524) in new[]{
        ("RS503","math-rs503-retained-quantile-selection","MATH-RS503-RETAINED-QUANTILE-SELECTION|workloads=9|pairs=3|samples=378|inputIdentities=44|binaryIdentities=10|oracleCasesPerBuild=1540|negativeControls=2|material=true|targetSafe=true|ordinarySafe=false|eligible=false|replay=false|productionChanged=false|publication=false|PASS",0),
        ("RS505","math-rs505-retained-grouped-quantiles","MATH-RS505-RETAINED-GROUPED-QUANTILES|workloads=6|pairs=3|samples=252|inputIdentities=44|binaryIdentities=5|oracleCases=1540|groups=77|groupRefusals=6|negativeControls=2|sameBinary=true|material=true|targetSafe=true|ordinarySafe=true|eligible=true|replay=false|productionChanged=false|publication=false|PASS",1),
        ("RS507","math-rs507-retained-exact-quantile-selection","MATH-RS507-RETAINED-EXACT-QUANTILE-SELECTION|workloads=6|pairs=3|samples=252|inputIdentities=44|binaryIdentities=10|oracleCasesPerBuild=672|oracleControlsPerBuild=11|negativeControls=2|material=true|targetSafe=true|ordinarySafe=true|eligible=true|replay=false|productionChanged=false|publication=false|PASS",0),
        ("RS509","math-rs509-retained-exact-quantile-integration","MATH-RS509-RETAINED-EXACT-QUANTILE-INTEGRATION|historicalInputs=44|historicalTestInputs=19|currentInputs=64|exactSourceDelta=1|newTestFiles=1|variantBinaryIdentities=10|freshBinaryIdentities=6|focusedPassed=12|oracleCases=672|oracleControls=11|negativeControls=2|rebuild=false|productionChanged=false|publication=false|PASS",0),
        ("RS511","math-rs511-retained-generic-math-kernel","MATH-RS511-RETAINED-GENERIC-MATH-KERNEL|workloads=6|pairs=3|samples=252|inputIdentities=44|binaryIdentities=10|oracleCasesPerBuild=168|oracleRefusalsPerBuild=39|admittedExactSourceDelta=1|negativeControls=2|material=false|targetSafe=true|ordinarySafe=true|eligible=false|replay=false|productionChanged=false|publication=false|PASS",0),
        ("RS513","math-rs513-retained-moments-merge","MATH-RS513-RETAINED-MOMENTS-MERGE|workloads=6|pairs=3|samples=252|inputIdentities=44|binaryIdentities=5|oracleCases=84|oracleOutcomes=252|oracleControls=8|orderDifferences=18|orderedDifferences=29|admittedExactSourceDelta=1|negativeControls=3|sameBinary=true|material=false|targetSafe=false|ordinarySafe=false|eligible=false|replay=false|productionChanged=false|publication=false|PASS",0),
        ("RS515","math-rs515-retained-contiguous-access","MATH-RS515-RETAINED-CONTIGUOUS-ACCESS|workloads=6|pairs=3|samples=252|inputIdentities=44|binaryIdentities=10|oracleCasesPerBuild=168|oracleRefusalsPerBuild=39|admittedExactSourceDelta=1|negativeControls=2|material=true|targetSafe=true|ordinarySafe=true|eligible=true|replay=false|productionChanged=false|publication=false|PASS",0),
        ("RS517","math-rs517-retained-contiguous-access-integration","MATH-RS517-RETAINED-CONTIGUOUS-ACCESS-INTEGRATION|historicalInputs=44|historicalTestInputs=10|currentInputs=55|admittedExactSourceDelta=1|contiguousSourceDelta=1|newTestFiles=1|variantBinaryIdentities=10|freshBinaryIdentities=6|focusedPassed=21|oracleCases=168|oracleRefusals=39|negativeControls=3|rebuild=false|productionChanged=false|publication=false|PASS",0),
        ("RS519","math-rs519-retained-output-allocation","MATH-RS519-RETAINED-OUTPUT-ALLOCATION|workloads=6|pairs=3|samples=252|inputIdentities=44|binaryIdentities=10|oracleCasesPerBuild=168|oracleRefusalsPerBuild=39|ownershipCasesPerBuild=36|ownershipRefusalsPerBuild=6|ownershipControlsPerBuild=8|admittedSourceDeltas=2|negativeControls=4|material=true|targetSafe=true|ordinarySafe=true|eligible=true|replay=false|productionChanged=false|publication=false|PASS",0),
        ("RS521","math-rs521-retained-integrated-output-allocation","MATH-RS521-RETAINED-OUTPUT-ALLOCATION-INTEGRATION|historicalInputs=44|historicalTestInputs=10|currentInputs=56|admittedSourceDeltas=3|priorTestFiles=1|newTestFiles=1|variantBinaryIdentities=10|freshBinaryIdentities=6|focusedPassed=25|oracleCases=168|oracleRefusals=39|ownershipCases=36|ownershipRefusals=6|ownershipControls=8|negativeControls=4|rebuild=false|productionChanged=false|publication=false|PASS",0),
        ("RS523","math-rs523-retained-elementwise-simd","MATH-RS523-RETAINED-ELEMENTWISE-SIMD|workloads=8|pairs=3|samples=336|inputIdentities=44|binaryIdentities=10|oracleCasesPerBuild=168|oracleRefusalsPerBuild=39|ownershipCasesPerBuild=36|ownershipRefusalsPerBuild=6|ownershipControlsPerBuild=8|simdCasesPerBuild=105|simdRefusalsPerBuild=45|admittedSourceDeltas=3|negativeControls=6|forcedScalar=true|hardwareAccelerated=true|material=false|targetSafe=true|ordinarySafe=true|eligible=false|replay=false|productionChanged=false|publication=false|PASS",0)
    })
    {
        var path524=".aura/workflow/reports/"+run524+"/attempt-001.json";
        var report524=Read(path524);
        Exact(AtBaseline(pin524,path524),report524,"Immutable receipt "+run524);
        Need(S(report524,"runId")==run524 && S(report524,"outcome")=="succeeded" &&
            (int?)report524["attempt"]==1 && S(report524["executor"]!,"toolVersion")=="0.1.82" &&
            (int?)report524["priorInvocationFailures"]!["count"]==prepFailures524 &&
            (int?)report524["priorInvocationFailures"]!["preparationFailureCount"]==prepFailures524 &&
            (int?)report524["priorInvocationFailures"]!["allocatedAttemptFailureCount"]==0 &&
            (bool?)report524["priorInvocationFailures"]!["firstPassSucceeded"]==(prepFailures524==0) &&
            (bool?)report524["correctionMode"]==false &&
            report524["boundaryViolations"]!.AsArray().Count==0 &&
            Objects(report524["progress"]!,"transitions").Count()==0,"Verification lineage "+run524);
        var result524=Objects(report524,"validations").Single(x=>S(x,"Id")==id524);
        Need((int?)result524["ExitCode"]==0 && (bool?)result524["TimedOut"]==false &&
            (bool?)result524["Cancelled"]==false &&
            S(result524,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries)
                .Count(x=>x.TrimEnd('\r')==marker524)==1,"Verification marker "+run524);
        var proof524=Read(".workflow/runs/"+run524+"/preparation-proof.json");
        Need((bool?)proof524["payloadCompiled"]==true && (int?)proof524["rehearsedValidationCount"]==2,"Verification preparation "+run524);
    }
    var expected524=AtBaseline(pin524,"docs/planning/backlog.json");
    Need(S(expected524,"plan_version")=="0.1.271","Canonical GREEN baseline.");
    var chunk524=Canonical(expected524).Single(x=>S(x,"id")=="M12-W02-C02");
    var red524=Canonical(expected524).Single(x=>S(x,"id")=="M12-W02-C02-T1-R");
    var green524=Canonical(expected524).Single(x=>S(x,"id")=="M12-W02-C02-T1-G");
    var verify524=Canonical(expected524).Single(x=>S(x,"id")=="M12-W02-C02-T1-V");
    Need(S(chunk524,"status")=="in_progress" && S(red524,"status")=="done" &&
        S(green524,"status")=="in_progress" && S(verify524,"status")=="planned" &&
        green524["evidence"]!.AsArray().Count==0 && verify524["evidence"]!.AsArray().Count==0,"Canonical GREEN lifecycle.");
    foreach(var path524 in new[]{"docs/engineering/m12-elementwise-simd-evidence-rs522.json","docs/planning/decisions/m12-elementwise-simd-experiment-verification-rs523.md","docs/planning/decisions/m12-kernels-green-closure-rs524.md"})
    {
        Need(File.Exists(path524) && !Objects(chunk524,"files").Any(x=>x.GetValue<string>()==path524),"New closure material "+path524);
        chunk524["files"]!.AsArray().Add(JsonValue.Create(path524));
    }
    const string command524="dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-elementwise-simd-experiment";
    Need(!Objects(chunk524,"commands").Any(x=>x.GetValue<string>()==command524),"New verification command.");
    chunk524["commands"]!.AsArray().Add(JsonValue.Create(command524));
    chunk524["readiness"]="RS523 independently verified the final elementwise SIMD rejection. RS524 targets native GREEN completion and verification readiness; canonical lifecycle reconciliation follows the durable receipt.";
    chunk524["refinement"]="Eight measured hypotheses have bounded dispositions: three independently verified integrations, four rejected candidates and one grouped-query design-only result. Preserve scalar ordered reductions, existing public APIs and all numerical contracts. Reordered SIMD/TensorPrimitives reductions are outside the ordered contract; retain scalar production paths and historical evidence. Final integrated compatibility and Discovery verification remains separate.";
    expected524["plan_version"]="0.1.272";
    Exact(expected524,Read("docs/planning/backlog.json"),"Canonical GREEN closure material only.");
    var native524=AtBaseline(pin524,".aura/workflow/plan/project.json");
    var nodes524=Objects(native524,"milestones").SelectMany(Walk).ToArray();
    var nativeGreen524=nodes524.Single(x=>S(x,"id")=="M12-W02-C02-T1-G");
    var nativeVerify524=nodes524.Single(x=>S(x,"id")=="M12-W02-C02-T1-V");
    Need(S(nativeGreen524,"state")=="in-progress" && S(nativeVerify524,"state")=="not-ready","Native GREEN baseline.");
    nativeGreen524["state"]="done";
    nativeVerify524["state"]="ready";
    Exact(native524,Read(".aura/workflow/plan/project.json"),"Only GREEN closure and verification readiness admitted.");
    static string Normalize524(string value)=>value.Replace("\r\n","\n",StringComparison.Ordinal);
    foreach(var (path524,commit524) in new[]{
        ("src/projects/dw.tools.math.statistics/QuantileStatistics64.cs","9a2c9089bfd283a300b08e8227dfe1768e55fed5"),
        ("src/projects/dw.tools.math.numerics/NumericalMatrices.cs","c821dac71d8e8bb8c947bbbc9a9a8afb6a6fdc8a"),
        ("src/projects/dw.tools.math.statistics/StreamingMoments64.cs","588544a335975d7a223e65fe165eca479f036469"),
        ("tools/dw.tools.math.benchmarks/Program.cs",pin524),
        ("tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj",pin524),
        ("tools/dw.tools.math.benchmarks/packages.lock.json",pin524),
        ("docs/engineering/VerifyM12RetainedBenchmark.cs",pin524),
        ("docs/engineering/ProbeM12IntegratedExactQuantiles.cs",pin524),
        ("docs/engineering/ProbeM12IntegratedContiguousAccess.cs",pin524),
        ("docs/engineering/ProbeM12IntegratedOutputAllocation.cs",pin524),
        ("docs/engineering/ProbeM12ElementwiseSimd.cs",pin524),
        ("docs/engineering/m12-elementwise-simd-evidence-rs522.json",pin524),
        ("docs/planning/decisions/m12-elementwise-simd-experiment-verification-rs523.md",pin524)
    })
        Need(Normalize524(AtBaselineText(commit524,path524))==Normalize524(File.ReadAllText(path524)),"Unchanged or qualified source authority "+path524);
    Console.WriteLine("MATH-RS524-KERNELS-GREEN-CLOSURE|experiments=8|workloads=53|samples=2226|verifiedIntegrations=3|rejected=4|designOnly=1|verificationReceipts=11|firstPassVerifications=10|preparationRefusals=1|nativeGreen=done|nativeVerify=ready|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-elementwise-simd-experiment"])
{
    const string pin522="b5a33079b4ad88900203ded56543a25f54829076";
    const string receipt522=".aura/workflow/reports/RS521/attempt-001.json";
    var delivered522=Read(receipt522);
    Exact(AtBaseline(pin522,receipt522),delivered522,"Immutable RS521 receipt.");
    Need(S(delivered522,"runId")=="RS521" && S(delivered522,"outcome")=="succeeded" && (int?)delivered522["attempt"]==1 &&
        S(delivered522["executor"]!,"toolVersion")=="0.1.82" && (int?)delivered522["priorInvocationFailures"]!["count"]==0 &&
        (bool?)delivered522["priorInvocationFailures"]!["firstPassSucceeded"]==true && (bool?)delivered522["correctionMode"]==false &&
        delivered522["boundaryViolations"]!.AsArray().Count==0 && delivered522["progress"]!["transitions"]!.AsArray().Count==0,"RS521 lineage.");
    var focused522=Objects(delivered522,"validations").Single(x=>S(x,"Id")=="math-rs521-retained-integrated-output-allocation");
    Need((int?)focused522["ExitCode"]==0 && S(focused522,"StandardOutput").Contains("MATH-RS521-RETAINED-OUTPUT-ALLOCATION-INTEGRATION|historicalInputs=44|historicalTestInputs=10|currentInputs=56|admittedSourceDeltas=3|priorTestFiles=1|newTestFiles=1|variantBinaryIdentities=10|freshBinaryIdentities=6|focusedPassed=25|oracleCases=168|oracleRefusals=39|ownershipCases=36|ownershipRefusals=6|ownershipControls=8|negativeControls=4|rebuild=false|productionChanged=false|publication=false|PASS",StringComparison.Ordinal) &&
        (bool?)Read(".workflow/runs/RS521/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS521/preparation-proof.json")["rehearsedValidationCount"]==2,"Independent integration evidence.");
    var expected522=AtBaseline(pin522,"docs/planning/backlog.json");
    Need(S(expected522,"plan_version")=="0.1.270","Canonical baseline.");
    var chunk522=Canonical(expected522).Single(x=>S(x,"id")=="M12-W02-C02");
    Need(S(Canonical(expected522).Single(x=>S(x,"id")=="M12-W02-C02-T1-R"),"status")=="done" &&
        S(Canonical(expected522).Single(x=>S(x,"id")=="M12-W02-C02-T1-G"),"status")=="in_progress","Unchanged lifecycle.");
    Need(Objects(chunk522,"files").Count(x=>x.GetValue<string>()=="docs/engineering/fixtures/M12GenericMathKernelCorpus.cs")==1,"Reuse existing ordered corpus.");
    foreach(var path522 in new[]{"docs/engineering/m12-integrated-output-allocation-evidence-rs520.json","docs/planning/decisions/m12-numerical-output-allocation-integration-verification-rs521.md","docs/planning/decisions/m12-elementwise-simd-experiment-rs522.md","docs/engineering/ProbeM12ElementwiseSimd.cs","docs/engineering/fixtures/M12ElementwiseSimdCorpus.cs"})
    {
        Need(File.Exists(path522) && !Objects(chunk522,"files").Any(x=>x.GetValue<string>()==path522),"New evidence or experiment material "+path522);
        chunk522["files"]!.AsArray().Add(JsonValue.Create(path522));
    }
    foreach(var cmd522 in new[]{"dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-integrated-output-allocation","dotnet run --file docs/engineering/ProbeM12ElementwiseSimd.cs -- --check-elementwise-simd"})
    {
        Need(!Objects(chunk522,"commands").Any(x=>x.GetValue<string>()==cmd522),"New command.");
        chunk522["commands"]!.AsArray().Add(JsonValue.Create(cmd522));
    }
    chunk522["readiness"]="RED done; GREEN in progress. RS521 independently verified immutable numerical output allocation integration; RS522 evaluates hardware-guarded elementwise SIMD addition in isolation.";
    chunk522["refinement"]="Preserve the three admitted source deltas, ordered reductions, immutable builders and finite checks. Reuse 168 ordered cases and 36 ownership cases with eight controls; add 105 SIMD boundary cases and forced scalar parity. Measure eight workloads with 336 paired observations and observed acceleration; correctness without material improvement remains ineligible.";
    expected522["plan_version"]="0.1.271";
    Exact(expected522,Read("docs/planning/backlog.json"),"Only bounded elementwise SIMD experiment refinement.");
    Exact(AtBaseline(pin522,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"Native plan unchanged.");
    foreach(var path522 in new[]{"src/projects/dw.tools.math.statistics/QuantileStatistics64.cs","src/projects/dw.tools.math.numerics/NumericalMatrices.cs",
        "src/projects/dw.tools.math.statistics/StreamingMoments64.cs","tools/dw.tools.math.benchmarks/Program.cs",
        "tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj","docs/engineering/ProbeM12IntegratedContiguousAccess.cs",
        "docs/engineering/fixtures/M12GenericMathKernelCorpus.cs","docs/engineering/VerifyM12RetainedBenchmark.cs",
        "docs/engineering/m12-integrated-output-allocation-evidence-rs520.json","docs/planning/decisions/m12-numerical-output-allocation-integration-verification-rs521.md","docs/engineering/ProbeM12IntegratedOutputAllocation.cs","docs/engineering/ProbeM12NumericalOutputAllocation.cs","docs/engineering/fixtures/M12NumericalOutputOwnershipCorpus.cs","tests/projects/dw.tools.math.numerics.tests/M12NumericalOutputAllocationIntegrationTests.cs"})
        Need(AtBaselineText(pin522,path522).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path522).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged retained authority "+path522);
    Console.WriteLine("MATH-RS522-SIMD-SCOPE|allocationIntegrationVerified=true|nativeGreen=in-progress|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-output-allocation-experiment"])
{
    const string pin518="569a5a5d9c22c3e640bf99bb60226653b741be9f";
    const string receipt518=".aura/workflow/reports/RS517/attempt-001.json";
    var delivered518=Read(receipt518);
    Exact(AtBaseline(pin518,receipt518),delivered518,"Immutable RS517 receipt.");
    Need(S(delivered518,"runId")=="RS517" && S(delivered518,"outcome")=="succeeded" && (int?)delivered518["attempt"]==1 &&
        S(delivered518["executor"]!,"toolVersion")=="0.1.82" && (int?)delivered518["priorInvocationFailures"]!["count"]==0 &&
        (bool?)delivered518["priorInvocationFailures"]!["firstPassSucceeded"]==true && (bool?)delivered518["correctionMode"]==false &&
        delivered518["boundaryViolations"]!.AsArray().Count==0 && delivered518["progress"]!["transitions"]!.AsArray().Count==0,"RS517 lineage.");
    var focused518=Objects(delivered518,"validations").Single(x=>S(x,"Id")=="math-rs517-retained-contiguous-access-integration");
    Need((int?)focused518["ExitCode"]==0 && S(focused518,"StandardOutput").Contains("MATH-RS517-RETAINED-CONTIGUOUS-ACCESS-INTEGRATION|historicalInputs=44|historicalTestInputs=10|currentInputs=55|admittedExactSourceDelta=1|contiguousSourceDelta=1|newTestFiles=1|variantBinaryIdentities=10|freshBinaryIdentities=6|focusedPassed=21|oracleCases=168|oracleRefusals=39|negativeControls=3|rebuild=false|productionChanged=false|publication=false|PASS",StringComparison.Ordinal) &&
        (bool?)Read(".workflow/runs/RS517/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS517/preparation-proof.json")["rehearsedValidationCount"]==2,"Independent integration evidence.");
    var expected518=AtBaseline(pin518,"docs/planning/backlog.json");
    Need(S(expected518,"plan_version")=="0.1.268","Canonical baseline.");
    var chunk518=Canonical(expected518).Single(x=>S(x,"id")=="M12-W02-C02");
    Need(S(Canonical(expected518).Single(x=>S(x,"id")=="M12-W02-C02-T1-R"),"status")=="done" &&
        S(Canonical(expected518).Single(x=>S(x,"id")=="M12-W02-C02-T1-G"),"status")=="in_progress","Unchanged lifecycle.");
    Need(Objects(chunk518,"files").Count(x=>x.GetValue<string>()=="docs/engineering/fixtures/M12GenericMathKernelCorpus.cs")==1,"Reuse existing ordered corpus.");
    foreach(var path518 in new[]{"docs/engineering/m12-integrated-contiguous-access-evidence-rs516.json","docs/planning/decisions/m12-contiguous-numerical-access-integration-verification-rs517.md","docs/planning/decisions/m12-numerical-output-allocation-experiment-rs518.md","docs/engineering/ProbeM12NumericalOutputAllocation.cs","docs/engineering/fixtures/M12NumericalOutputOwnershipCorpus.cs"})
    {
        Need(File.Exists(path518) && !Objects(chunk518,"files").Any(x=>x.GetValue<string>()==path518),"New evidence or experiment material "+path518);
        chunk518["files"]!.AsArray().Add(JsonValue.Create(path518));
    }
    foreach(var cmd518 in new[]{"dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-integrated-contiguous-access","dotnet run --file docs/engineering/ProbeM12NumericalOutputAllocation.cs -- --check-output-allocation"})
    {
        Need(!Objects(chunk518,"commands").Any(x=>x.GetValue<string>()==cmd518),"New command.");
        chunk518["commands"]!.AsArray().Add(JsonValue.Create(cmd518));
    }
    chunk518["readiness"]="RED done; GREEN in progress. RS517 independently verified contiguous numerical access integration; RS518 evaluates direct immutable result construction in isolation.";
    chunk518["refinement"]="Preserve both admitted source deltas and scalar order. Use exact-capacity immutable builders for matrix addition and matrix/vector products, retaining output validation and public input copying. Reuse 168 ordered outcomes, add 36 addition cases and eight ownership/boundary controls, and compare six workloads with 252 paired observations. Elementwise SIMD remains separate.";
    expected518["plan_version"]="0.1.269";
    Exact(expected518,Read("docs/planning/backlog.json"),"Only bounded allocation experiment refinement.");
    Exact(AtBaseline(pin518,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"Native plan unchanged.");
    foreach(var path518 in new[]{"src/projects/dw.tools.math.statistics/QuantileStatistics64.cs","src/projects/dw.tools.math.numerics/NumericalMatrices.cs",
        "src/projects/dw.tools.math.statistics/StreamingMoments64.cs","tools/dw.tools.math.benchmarks/Program.cs",
        "tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj","docs/engineering/ProbeM12IntegratedContiguousAccess.cs",
        "docs/engineering/fixtures/M12GenericMathKernelCorpus.cs","docs/engineering/VerifyM12RetainedBenchmark.cs",
        "docs/engineering/m12-integrated-contiguous-access-evidence-rs516.json","docs/planning/decisions/m12-contiguous-numerical-access-integration-verification-rs517.md"})
        Need(AtBaselineText(pin518,path518).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path518).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged retained authority "+path518);
    Console.WriteLine("MATH-RS518-ALLOCATION-SCOPE|contiguousIntegrationVerified=true|nativeGreen=in-progress|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-output-allocation-integration"])
{
    const string pin520="1f0fe53a28785c07632941438549c4144ad4a0a8";
    const string receipt520=".aura/workflow/reports/RS519/attempt-001.json";
    var delivered520=Read(receipt520);
    Exact(AtBaseline(pin520,receipt520),delivered520,"Immutable RS519 receipt.");
    Need(S(delivered520,"runId")=="RS519" && S(delivered520,"outcome")=="succeeded" && (int?)delivered520["attempt"]==1 &&
        S(delivered520["executor"]!,"toolVersion")=="0.1.82" && (int?)delivered520["priorInvocationFailures"]!["count"]==0 &&
        (bool?)delivered520["priorInvocationFailures"]!["firstPassSucceeded"]==true && (bool?)delivered520["correctionMode"]==false &&
        delivered520["boundaryViolations"]!.AsArray().Count==0 && delivered520["progress"]!["transitions"]!.AsArray().Count==0,"RS519 lineage.");
    var focused520=Objects(delivered520,"validations").Single(x=>S(x,"Id")=="math-rs519-retained-output-allocation");
    Need((int?)focused520["ExitCode"]==0 && S(focused520,"StandardOutput").Contains("MATH-RS519-RETAINED-OUTPUT-ALLOCATION|workloads=6|pairs=3|samples=252|inputIdentities=44|binaryIdentities=10|oracleCasesPerBuild=168|oracleRefusalsPerBuild=39|ownershipCasesPerBuild=36|ownershipRefusalsPerBuild=6|ownershipControlsPerBuild=8|admittedSourceDeltas=2|negativeControls=4|material=true|targetSafe=true|ordinarySafe=true|eligible=true|replay=false|productionChanged=false|publication=false|PASS",StringComparison.Ordinal) &&
        (bool?)Read(".workflow/runs/RS519/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS519/preparation-proof.json")["rehearsedValidationCount"]==2,"Independent output allocation eligibility.");
    var expected520=AtBaseline(pin520,"docs/planning/backlog.json");
    Need(S(expected520,"plan_version")=="0.1.269","Canonical baseline.");
    var chunk520=Canonical(expected520).Single(x=>S(x,"id")=="M12-W02-C02");
    Need(S(Canonical(expected520).Single(x=>S(x,"id")=="M12-W02-C02-T1-R"),"status")=="done" &&
        S(Canonical(expected520).Single(x=>S(x,"id")=="M12-W02-C02-T1-G"),"status")=="in_progress","Unchanged lifecycle.");
    foreach(var path520 in new[]{"docs/engineering/m12-output-allocation-evidence-rs518.json","docs/planning/decisions/m12-numerical-output-allocation-experiment-verification-rs519.md","docs/planning/decisions/m12-numerical-output-allocation-integration-rs520.md","docs/engineering/ProbeM12IntegratedOutputAllocation.cs","tests/projects/dw.tools.math.numerics.tests/M12NumericalOutputAllocationIntegrationTests.cs"})
    {
        Need(File.Exists(path520) && !Objects(chunk520,"files").Any(x=>x.GetValue<string>()==path520),"New evidence or integration material "+path520);
        chunk520["files"]!.AsArray().Add(JsonValue.Create(path520));
    }
    foreach(var cmd520 in new[]{"dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-output-allocation-experiment","dotnet run --file docs/engineering/ProbeM12IntegratedOutputAllocation.cs -- --check"})
    {
        Need(!Objects(chunk520,"commands").Any(x=>x.GetValue<string>()==cmd520),"New command.");
        chunk520["commands"]!.AsArray().Add(JsonValue.Create(cmd520));
    }
    chunk520["readiness"]="RED done; GREEN in progress. RS519 independently verified output allocation eligibility. RS520 integrates exactly the seven qualified patches and qualifies the fresh binary without changing ordered arithmetic or public ownership.";
    chunk520["refinement"]="Preserve the two previously admitted source deltas, scalar order, immutable storage, shape/work budgets and finite checks. Qualify 25 focused persistent tests, 168 reused bit/refusal cases, 36 ownership/addition cases with eight controls and existing numerical and quantile controls on an audited isolated build. Elementwise SIMD remains a separate hypothesis.";
    expected520["plan_version"]="0.1.270";
    Exact(expected520,Read("docs/planning/backlog.json"),"Only bounded output allocation integration refinement.");
    Exact(AtBaseline(pin520,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"Native plan unchanged.");
    static string Normalize520(string s)=>s.Replace("\r\n","\n",StringComparison.Ordinal);
    const string product520="src/projects/dw.tools.math.numerics/NumericalMatrices.cs";
    const string driver520="docs/engineering/ProbeM12NumericalOutputAllocation.cs";
    var oldSource520=Normalize520(AtBaselineText(pin520,product520));
    var driverText520=Normalize520(AtBaselineText(pin520,driver520));
    string PatchText520(string name)
    {
        var parts=driverText520.Split("const string "+name+"=\"\"\"\n",StringSplitOptions.None);
        Need(parts.Length==2,"Exact candidate patch anchor "+name);
        int end=parts[1].IndexOf("\n\"\"\";",StringComparison.Ordinal);
        Need(end>=0,"Exact patch terminator.");
        return parts[1][..end];
    }
    foreach(var name520 in new[]{"MatrixCreate","MatrixAdd","MatrixProduct","MatrixResult","VectorProduct","VectorResult","VectorCreate"})
    {
        var before520=PatchText520("original"+name520);
        var after520=PatchText520("candidate"+name520);
        Need(oldSource520.Split(before520,StringSplitOptions.None).Length==2,"Exact source patch "+name520);
        oldSource520=oldSource520.Replace(before520,after520,StringComparison.Ordinal);
    }
    Need(oldSource520==Normalize520(File.ReadAllText(product520)),"Only qualified output allocation patches integrated.");
    foreach(var path520 in new[]{"src/projects/dw.tools.math.statistics/QuantileStatistics64.cs",
        "src/projects/dw.tools.math.statistics/StreamingMoments64.cs","tools/dw.tools.math.benchmarks/Program.cs",
        "tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj","tests/projects/dw.tools.math.numerics.tests/dw.tools.math.numerics.tests.csproj",
        "tests/projects/dw.tools.math.numerics.tests/packages.lock.json","tests/projects/dw.tools.math.numerics.tests/M3W01C02Tests.cs",
        driver520,"docs/engineering/fixtures/M12GenericMathKernelCorpus.cs","docs/engineering/VerifyM12RetainedBenchmark.cs",
        "docs/engineering/m12-output-allocation-evidence-rs518.json","docs/planning/decisions/m12-numerical-output-allocation-experiment-verification-rs519.md","docs/engineering/fixtures/M12NumericalOutputOwnershipCorpus.cs","tests/projects/dw.tools.math.numerics.tests/M12ContiguousNumericalAccessIntegrationTests.cs"})
        Need(Normalize520(AtBaselineText(pin520,path520))==Normalize520(File.ReadAllText(path520)),"Unchanged retained authority "+path520);
    Console.WriteLine("MATH-RS520-OUTPUT-ALLOCATION-INTEGRATION-SCOPE|verifiedCandidate=true|exactPatches=7|nativeGreen=in-progress|publication=false|PASS");
    return;
}
if (args is ["--m12-contiguous-access-integration"])
{
    const string pin516="03be85f4c3146dbefa943b7ad83c08ef88e34eef";
    const string receipt516=".aura/workflow/reports/RS515/attempt-001.json";
    var delivered516=Read(receipt516);
    Exact(AtBaseline(pin516,receipt516),delivered516,"Immutable RS515 receipt.");
    Need(S(delivered516,"runId")=="RS515" && S(delivered516,"outcome")=="succeeded" && (int?)delivered516["attempt"]==1 &&
        S(delivered516["executor"]!,"toolVersion")=="0.1.82" && (int?)delivered516["priorInvocationFailures"]!["count"]==0 &&
        (bool?)delivered516["priorInvocationFailures"]!["firstPassSucceeded"]==true && (bool?)delivered516["correctionMode"]==false &&
        delivered516["boundaryViolations"]!.AsArray().Count==0 && delivered516["progress"]!["transitions"]!.AsArray().Count==0,"RS515 lineage.");
    var focused516=Objects(delivered516,"validations").Single(x=>S(x,"Id")=="math-rs515-retained-contiguous-access");
    Need((int?)focused516["ExitCode"]==0 && S(focused516,"StandardOutput").Contains("MATH-RS515-RETAINED-CONTIGUOUS-ACCESS|workloads=6|pairs=3|samples=252|inputIdentities=44|binaryIdentities=10|oracleCasesPerBuild=168|oracleRefusalsPerBuild=39|admittedExactSourceDelta=1|negativeControls=2|material=true|targetSafe=true|ordinarySafe=true|eligible=true|replay=false|productionChanged=false|publication=false|PASS",StringComparison.Ordinal) &&
        (bool?)Read(".workflow/runs/RS515/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS515/preparation-proof.json")["rehearsedValidationCount"]==2,"Independent contiguous access eligibility.");
    var expected516=AtBaseline(pin516,"docs/planning/backlog.json");
    Need(S(expected516,"plan_version")=="0.1.267","Canonical baseline.");
    var chunk516=Canonical(expected516).Single(x=>S(x,"id")=="M12-W02-C02");
    Need(S(Canonical(expected516).Single(x=>S(x,"id")=="M12-W02-C02-T1-R"),"status")=="done" &&
        S(Canonical(expected516).Single(x=>S(x,"id")=="M12-W02-C02-T1-G"),"status")=="in_progress","Unchanged lifecycle.");
    foreach(var path516 in new[]{"docs/engineering/m12-contiguous-access-evidence-rs514.json","docs/planning/decisions/m12-contiguous-numerical-access-verification-rs515.md","docs/planning/decisions/m12-contiguous-numerical-access-integration-rs516.md","docs/engineering/ProbeM12IntegratedContiguousAccess.cs","src/projects/dw.tools.math.numerics/NumericalMatrices.cs","tests/projects/dw.tools.math.numerics.tests/M12ContiguousNumericalAccessIntegrationTests.cs"})
    {
        Need(File.Exists(path516) && !Objects(chunk516,"files").Any(x=>x.GetValue<string>()==path516),"New evidence or integration material "+path516);
        chunk516["files"]!.AsArray().Add(JsonValue.Create(path516));
    }
    foreach(var cmd516 in new[]{"dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-contiguous-access-experiment","dotnet run --file docs/engineering/ProbeM12IntegratedContiguousAccess.cs -- --check"})
    {
        Need(!Objects(chunk516,"commands").Any(x=>x.GetValue<string>()==cmd516),"New command.");
        chunk516["commands"]!.AsArray().Add(JsonValue.Create(cmd516));
    }
    chunk516["readiness"]="RED done; GREEN in progress. RS515 independently verified contiguous numerical access eligibility. RS516 integrates exactly the four qualified patches and qualifies the fresh binary without changing the existing arithmetic or allocation contracts.";
    chunk516["refinement"]="Preserve the exact quantile source delta and unchanged scalar operation order, immutable storage, shape/work budgets and finite checks. Qualify 21 focused persistent tests, 168 reused bit/refusal cases and existing numerical and quantile controls on an audited isolated build. Output allocation reduction and elementwise SIMD remain separate hypotheses.";
    expected516["plan_version"]="0.1.268";
    Exact(expected516,Read("docs/planning/backlog.json"),"Only bounded contiguous integration refinement.");
    Exact(AtBaseline(pin516,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"Native plan unchanged.");
    static string Normalize516(string s)=>s.Replace("\r\n","\n",StringComparison.Ordinal);
    const string product516="src/projects/dw.tools.math.numerics/NumericalMatrices.cs";
    const string driver516="docs/engineering/ProbeM12ContiguousNumericalAccess.cs";
    var oldSource516=Normalize516(AtBaselineText(pin516,product516));
    var driverText516=Normalize516(AtBaselineText(pin516,driver516));
    string PatchText516(string name)
    {
        var parts=driverText516.Split("const string "+name+"=\"\"\"\n",StringSplitOptions.None);
        Need(parts.Length==2,"Exact candidate patch anchor "+name);
        int end=parts[1].IndexOf("\n\"\"\";",StringComparison.Ordinal);
        Need(end>=0,"Exact patch terminator.");
        return parts[1][..end];
    }
    foreach(var name516 in new[]{"MatrixLoop","VectorLoop","DotLoop","VectorAnchor"})
    {
        var before516=PatchText516("original"+name516);
        var after516=PatchText516("candidate"+name516);
        Need(oldSource516.Split(before516,StringSplitOptions.None).Length==2,"Exact source patch "+name516);
        oldSource516=oldSource516.Replace(before516,after516,StringComparison.Ordinal);
    }
    Need(oldSource516==Normalize516(File.ReadAllText(product516)),"Only qualified contiguous access patches integrated.");
    foreach(var path516 in new[]{"src/projects/dw.tools.math.statistics/QuantileStatistics64.cs",
        "src/projects/dw.tools.math.statistics/StreamingMoments64.cs","tools/dw.tools.math.benchmarks/Program.cs",
        "tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj","tests/projects/dw.tools.math.numerics.tests/dw.tools.math.numerics.tests.csproj",
        "tests/projects/dw.tools.math.numerics.tests/packages.lock.json","tests/projects/dw.tools.math.numerics.tests/M3W01C02Tests.cs",
        driver516,"docs/engineering/fixtures/M12GenericMathKernelCorpus.cs","docs/engineering/VerifyM12RetainedBenchmark.cs",
        "docs/engineering/m12-contiguous-access-evidence-rs514.json","docs/planning/decisions/m12-contiguous-numerical-access-verification-rs515.md"})
        Need(Normalize516(AtBaselineText(pin516,path516))==Normalize516(File.ReadAllText(path516)),"Unchanged retained authority "+path516);
    Console.WriteLine("MATH-RS516-CONTIGUOUS-INTEGRATION-SCOPE|verifiedCandidate=true|exactPatches=4|nativeGreen=in-progress|publication=false|PASS");
    return;
}
if (args is ["--m12-contiguous-access-experiment"])
{
    const string pin514="8f34e3dbff2eba71a9f98a15db8fdcc562db2888";
    const string receipt514=".aura/workflow/reports/RS513/attempt-001.json";
    var delivered514=Read(receipt514);
    Exact(AtBaseline(pin514,receipt514),delivered514,"Immutable RS513 receipt.");
    Need(S(delivered514,"runId")=="RS513" && S(delivered514,"outcome")=="succeeded" && (int?)delivered514["attempt"]==1 &&
        S(delivered514["executor"]!,"toolVersion")=="0.1.82" && (int?)delivered514["priorInvocationFailures"]!["count"]==0 &&
        (bool?)delivered514["priorInvocationFailures"]!["firstPassSucceeded"]==true && (bool?)delivered514["correctionMode"]==false &&
        delivered514["boundaryViolations"]!.AsArray().Count==0 && delivered514["progress"]!["transitions"]!.AsArray().Count==0,"RS513 lineage.");
    var focused514=Objects(delivered514,"validations").Single(x=>S(x,"Id")=="math-rs513-retained-moments-merge");
    Need((int?)focused514["ExitCode"]==0 && S(focused514,"StandardOutput").Contains("MATH-RS513-RETAINED-MOMENTS-MERGE|workloads=6|pairs=3|samples=252|inputIdentities=44|binaryIdentities=5|oracleCases=84|oracleOutcomes=252|oracleControls=8|orderDifferences=18|orderedDifferences=29|admittedExactSourceDelta=1|negativeControls=3|sameBinary=true|material=false|targetSafe=false|ordinarySafe=false|eligible=false|replay=false|productionChanged=false|publication=false|PASS",StringComparison.Ordinal) &&
        (bool?)Read(".workflow/runs/RS513/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS513/preparation-proof.json")["rehearsedValidationCount"]==2,"Independent merge disposition.");
    var expected514=AtBaseline(pin514,"docs/planning/backlog.json");
    Need(S(expected514,"plan_version")=="0.1.266","Canonical baseline.");
    var chunk514=Canonical(expected514).Single(x=>S(x,"id")=="M12-W02-C02");
    Need(S(Canonical(expected514).Single(x=>S(x,"id")=="M12-W02-C02-T1-R"),"status")=="done" &&
        S(Canonical(expected514).Single(x=>S(x,"id")=="M12-W02-C02-T1-G"),"status")=="in_progress","Unchanged lifecycle.");
    Need(Objects(chunk514,"files").Count(x=>x.GetValue<string>()=="docs/engineering/fixtures/M12GenericMathKernelCorpus.cs")==1,"Reuse existing numerical corpus.");
    foreach(var path514 in new[]{"docs/engineering/m12-moments-merge-evidence-rs512.json","docs/planning/decisions/m12-streaming-moments-merge-verification-rs513.md","docs/planning/decisions/m12-contiguous-numerical-access-experiment-rs514.md","docs/engineering/ProbeM12ContiguousNumericalAccess.cs"})
    {
        Need(File.Exists(path514) && !Objects(chunk514,"files").Any(x=>x.GetValue<string>()==path514),"New evidence or experiment material "+path514);
        chunk514["files"]!.AsArray().Add(JsonValue.Create(path514));
    }
    foreach(var cmd514 in new[]{"dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-moments-merge-experiment","dotnet run --file docs/engineering/ProbeM12ContiguousNumericalAccess.cs -- --check-contiguous-access"})
    {
        Need(!Objects(chunk514,"commands").Any(x=>x.GetValue<string>()==cmd514),"New command.");
        chunk514["commands"]!.AsArray().Add(JsonValue.Create(cmd514));
    }
    chunk514["readiness"]="RED done; GREEN in progress. RS513 independently verified the bounded streaming moments merge rejection; RS514 evaluates direct contiguous numerical access without production mutation.";
    chunk514["refinement"]="Preserve the exact quantile source delta, rejected candidates and scalar order. Isolate read-only span access in dot, matrix-vector and matrix-product kernels, retaining shape/work bounds and per-intermediate finite checks. Reuse 168 independent bit/refusal cases and six numerical workloads with 252 paired observations. Output allocation reduction and elementwise SIMD remain separate hypotheses.";
    expected514["plan_version"]="0.1.267";
    Exact(expected514,Read("docs/planning/backlog.json"),"Only bounded contiguous-access refinement.");
    Exact(AtBaseline(pin514,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"Native plan unchanged.");
    foreach(var path514 in new[]{"src/projects/dw.tools.math.statistics/StreamingMoments64.cs",
        "src/projects/dw.tools.math.statistics/QuantileStatistics64.cs","src/projects/dw.tools.math.numerics/NumericalMatrices.cs",
        "tools/dw.tools.math.benchmarks/Program.cs","tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj",
        "docs/engineering/ProbeM12MomentsMerge.cs","docs/engineering/VerifyM12RetainedBenchmark.cs",
        "docs/engineering/fixtures/M12GenericMathKernelCorpus.cs","docs/engineering/m12-moments-merge-evidence-rs512.json",
        "docs/planning/decisions/m12-streaming-moments-merge-verification-rs513.md"})
        Need(AtBaselineText(pin514,path514).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path514).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged retained authority "+path514);
    Console.WriteLine("MATH-RS514-CONTIGUOUS-SCOPE|mergeRejected=true|nativeGreen=in-progress|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-moments-merge-experiment"])
{
    const string pin512="88c014adac62eac7082a66a7b8c9b33dcd1b1386";
    const string receipt512=".aura/workflow/reports/RS511/attempt-001.json";
    var delivered512=Read(receipt512);
    Exact(AtBaseline(pin512,receipt512),delivered512,"Immutable RS511 receipt.");
    Need(S(delivered512,"runId")=="RS511" && S(delivered512,"outcome")=="succeeded" && (int?)delivered512["attempt"]==1 &&
        S(delivered512["executor"]!,"toolVersion")=="0.1.82" && (int?)delivered512["priorInvocationFailures"]!["count"]==0 &&
        (bool?)delivered512["priorInvocationFailures"]!["firstPassSucceeded"]==true && (bool?)delivered512["correctionMode"]==false &&
        delivered512["boundaryViolations"]!.AsArray().Count==0 && delivered512["progress"]!["transitions"]!.AsArray().Count==0,"RS511 lineage.");
    var focused512=Objects(delivered512,"validations").Single(x=>S(x,"Id")=="math-rs511-retained-generic-math-kernel");
    Need((int?)focused512["ExitCode"]==0 && S(focused512,"StandardOutput").Contains("MATH-RS511-RETAINED-GENERIC-MATH-KERNEL|workloads=6|pairs=3|samples=252|inputIdentities=44|binaryIdentities=10|oracleCasesPerBuild=168|oracleRefusalsPerBuild=39|admittedExactSourceDelta=1|negativeControls=2|material=false|targetSafe=true|ordinarySafe=true|eligible=false|replay=false|productionChanged=false|publication=false|PASS",StringComparison.Ordinal) &&
        (bool?)Read(".workflow/runs/RS511/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS511/preparation-proof.json")["rehearsedValidationCount"]==2,"Independent Generic Math disposition.");
    var expected512=AtBaseline(pin512,"docs/planning/backlog.json");
    Need(S(expected512,"plan_version")=="0.1.265","Canonical baseline.");
    var chunk512=Canonical(expected512).Single(x=>S(x,"id")=="M12-W02-C02");
    Need(S(Canonical(expected512).Single(x=>S(x,"id")=="M12-W02-C02-T1-R"),"status")=="done" &&
        S(Canonical(expected512).Single(x=>S(x,"id")=="M12-W02-C02-T1-G"),"status")=="in_progress","Unchanged lifecycle.");
    foreach(var path512 in new[]{"docs/engineering/m12-generic-math-kernel-evidence-rs510.json","docs/planning/decisions/m12-generic-math-kernel-verification-rs511.md","docs/planning/decisions/m12-streaming-moments-merge-experiment-rs512.md","docs/engineering/ProbeM12MomentsMerge.cs","docs/engineering/fixtures/M12MomentsMergeCorpus.cs"})
    {
        Need(File.Exists(path512) && !Objects(chunk512,"files").Any(x=>x.GetValue<string>()==path512),"New evidence or experiment material "+path512);
        chunk512["files"]!.AsArray().Add(JsonValue.Create(path512));
    }
    foreach(var cmd512 in new[]{"dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-generic-math-kernel-experiment","dotnet run --file docs/engineering/ProbeM12MomentsMerge.cs -- --check-moments-merge"})
    {
        Need(!Objects(chunk512,"commands").Any(x=>x.GetValue<string>()==cmd512),"New command.");
        chunk512["commands"]!.AsArray().Add(JsonValue.Create(cmd512));
    }
    chunk512["readiness"]="RED done; GREEN in progress. RS511 independently rejected the bounded Generic Math candidate. RS512 evaluates a separate partition-and-merge moments operation without changing the streaming contract.";
    chunk512["refinement"]="Preserve the verified exact quantile source delta and existing scalar kernels. Compare sequential independent partial moments and bounded private merges with ordered Add and integer sufficient-statistics references. Retain 84 corpus cases, 252 numerical outcomes, eight boundary controls, order-sensitivity evidence and 252 paired timing/allocation observations. No public merge, checkpoint change or parallelism is admitted.";
    expected512["plan_version"]="0.1.266";
    Exact(expected512,Read("docs/planning/backlog.json"),"Only bounded merge experiment refinement.");
    Exact(AtBaseline(pin512,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"Native plan unchanged.");
    foreach(var path512 in new[]{"src/projects/dw.tools.math.statistics/StreamingMoments64.cs",
        "src/projects/dw.tools.math.statistics/QuantileStatistics64.cs","src/projects/dw.tools.math.numerics/NumericalMatrices.cs",
        "tools/dw.tools.math.benchmarks/Program.cs","tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj",
        "docs/engineering/ProbeM12GenericMathKernel.cs","docs/engineering/VerifyM12RetainedBenchmark.cs",
        "docs/engineering/m12-generic-math-kernel-evidence-rs510.json","docs/planning/decisions/m12-generic-math-kernel-verification-rs511.md"})
        Need(AtBaselineText(pin512,path512).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path512).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged retained authority "+path512);
    Console.WriteLine("MATH-RS512-MERGE-SCOPE|genericRejected=true|nativeGreen=in-progress|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-generic-math-kernel-experiment"])
{
    const string pin510="d6c839ae5e3758bf43e61ab2c67ed0f75d9b5e2c";
    const string receipt510=".aura/workflow/reports/RS509/attempt-001.json";
    var delivered510=Read(receipt510);
    Exact(AtBaseline(pin510,receipt510),delivered510,"Immutable RS509 receipt.");
    Need(S(delivered510,"runId")=="RS509" && S(delivered510,"outcome")=="succeeded" && (int?)delivered510["attempt"]==1 &&
        S(delivered510["executor"]!,"toolVersion")=="0.1.82" && (int?)delivered510["priorInvocationFailures"]!["count"]==0 &&
        (bool?)delivered510["priorInvocationFailures"]!["firstPassSucceeded"]==true && (bool?)delivered510["correctionMode"]==false &&
        delivered510["boundaryViolations"]!.AsArray().Count==0 && delivered510["progress"]!["transitions"]!.AsArray().Count==0,"RS509 lineage.");
    var focused510=Objects(delivered510,"validations").Single(x=>S(x,"Id")=="math-rs509-retained-exact-quantile-integration");
    Need((int?)focused510["ExitCode"]==0 && S(focused510,"StandardOutput").Contains("MATH-RS509-RETAINED-EXACT-QUANTILE-INTEGRATION|historicalInputs=44|historicalTestInputs=19|currentInputs=64|exactSourceDelta=1|newTestFiles=1|variantBinaryIdentities=10|freshBinaryIdentities=6|focusedPassed=12|oracleCases=672|oracleControls=11|negativeControls=2|rebuild=false|productionChanged=false|publication=false|PASS",StringComparison.Ordinal) &&
        (bool?)Read(".workflow/runs/RS509/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS509/preparation-proof.json")["rehearsedValidationCount"]==2,"Independent integration evidence.");
    var expected510=AtBaseline(pin510,"docs/planning/backlog.json");
    Need(S(expected510,"plan_version")=="0.1.264","Canonical baseline.");
    var chunk510=Canonical(expected510).Single(x=>S(x,"id")=="M12-W02-C02");
    Need(S(Canonical(expected510).Single(x=>S(x,"id")=="M12-W02-C02-T1-R"),"status")=="done" &&
        S(Canonical(expected510).Single(x=>S(x,"id")=="M12-W02-C02-T1-G"),"status")=="in_progress","Unchanged lifecycle.");
    foreach(var path510 in new[]{"docs/engineering/m12-integrated-exact-quantile-evidence-rs508.json","docs/planning/decisions/m12-exact-quantile-selection-integration-verification-rs509.md","docs/planning/decisions/m12-generic-math-kernel-experiment-rs510.md","docs/engineering/ProbeM12GenericMathKernel.cs","docs/engineering/fixtures/M12GenericMathKernelCorpus.cs"})
    {
        Need(File.Exists(path510) && !Objects(chunk510,"files").Any(x=>x.GetValue<string>()==path510),"New evidence or experiment material "+path510);
        chunk510["files"]!.AsArray().Add(JsonValue.Create(path510));
    }
    foreach(var cmd510 in new[]{"dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-integrated-exact-quantiles","dotnet run --file docs/engineering/ProbeM12GenericMathKernel.cs -- --check-generic-math-kernel"})
    {
        Need(!Objects(chunk510,"commands").Any(x=>x.GetValue<string>()==cmd510),"New command.");
        chunk510["commands"]!.AsArray().Add(JsonValue.Create(cmd510));
    }
    chunk510["readiness"]="RED done; GREEN in progress. RS509 independently verified the integrated exact rational quantile method; RS510 evaluates a separate ordered Generic Math binary64 accumulation helper without production mutation.";
    chunk510["refinement"]="Preserve the admitted exact quantile source delta and historical graph evidence. Compare one shared static generic multiply-accumulate helper with the existing scalar ordered binary64 kernels on six workloads, with 168 independent bit/refusal cases per build and existing numerical controls. Preserve index access, allocation, finite checks and scalar order; no SIMD, new numeric type or API is admitted.";
    expected510["plan_version"]="0.1.265";
    Exact(expected510,Read("docs/planning/backlog.json"),"Only bounded Generic Math experiment refinement.");
    Exact(AtBaseline(pin510,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"Native plan unchanged.");
    foreach(var path510 in new[]{"src/projects/dw.tools.math.statistics/QuantileStatistics64.cs","src/projects/dw.tools.math.numerics/NumericalMatrices.cs",
        "src/projects/dw.tools.math.statistics/StreamingMoments64.cs","tools/dw.tools.math.benchmarks/Program.cs",
        "tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj","docs/engineering/ProbeM12ExactQuantileSelection.cs",
        "docs/engineering/ProbeM12IntegratedExactQuantiles.cs","docs/engineering/VerifyM12RetainedBenchmark.cs",
        "docs/engineering/m12-integrated-exact-quantile-evidence-rs508.json","docs/planning/decisions/m12-exact-quantile-selection-integration-verification-rs509.md"})
        Need(AtBaselineText(pin510,path510).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path510).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged retained authority "+path510);
    Console.WriteLine("MATH-RS510-GENERIC-SCOPE|exactIntegrationVerified=true|nativeGreen=in-progress|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-exact-quantile-selection-integration"])
{
    const string pin508="8a5eadb55a0786bfa65b4ac8256fa9896b0f4adb";
    const string receipt508=".aura/workflow/reports/RS507/attempt-001.json";
    var delivered508=Read(receipt508);
    Exact(AtBaseline(pin508,receipt508),delivered508,"Immutable RS507 receipt.");
    Need(S(delivered508,"runId")=="RS507" && S(delivered508,"outcome")=="succeeded" && (int?)delivered508["attempt"]==1 &&
        S(delivered508["executor"]!,"toolVersion")=="0.1.82" && (int?)delivered508["priorInvocationFailures"]!["count"]==0 &&
        (bool?)delivered508["priorInvocationFailures"]!["firstPassSucceeded"]==true && (bool?)delivered508["correctionMode"]==false &&
        delivered508["boundaryViolations"]!.AsArray().Count==0 && delivered508["progress"]!["transitions"]!.AsArray().Count==0,"RS507 lineage.");
    var focused508=Objects(delivered508,"validations").Single(x=>S(x,"Id")=="math-rs507-retained-exact-quantile-selection");
    Need((int?)focused508["ExitCode"]==0 && S(focused508,"StandardOutput").Contains("MATH-RS507-RETAINED-EXACT-QUANTILE-SELECTION|workloads=6|pairs=3|samples=252|inputIdentities=44|binaryIdentities=10|oracleCasesPerBuild=672|oracleControlsPerBuild=11|negativeControls=2|material=true|targetSafe=true|ordinarySafe=true|eligible=true|replay=false|productionChanged=false|publication=false|PASS",StringComparison.Ordinal) &&
        (bool?)Read(".workflow/runs/RS507/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS507/preparation-proof.json")["rehearsedValidationCount"]==2,"Independent exact eligibility evidence.");
    var expected508=AtBaseline(pin508,"docs/planning/backlog.json");
    Need(S(expected508,"plan_version")=="0.1.263","Canonical baseline.");
    var chunk508=Canonical(expected508).Single(x=>S(x,"id")=="M12-W02-C02");
    Need(S(Canonical(expected508).Single(x=>S(x,"id")=="M12-W02-C02-T1-R"),"status")=="done" &&
        S(Canonical(expected508).Single(x=>S(x,"id")=="M12-W02-C02-T1-G"),"status")=="in_progress","Unchanged lifecycle.");
    foreach(var path508 in new[]{"docs/engineering/m12-exact-quantile-selection-evidence-rs506.json","docs/planning/decisions/m12-exact-quantile-selection-verification-rs507.md","docs/planning/decisions/m12-exact-quantile-selection-integration-rs508.md","docs/engineering/ProbeM12IntegratedExactQuantiles.cs","src/projects/dw.tools.math.statistics/QuantileStatistics64.cs","tests/projects/dw.tools.math.statistics.tests/M12ExactQuantileSelectionIntegrationTests.cs"})
    {
        Need(File.Exists(path508) && !Objects(chunk508,"files").Any(x=>x.GetValue<string>()==path508),"New evidence or integration material "+path508);
        chunk508["files"]!.AsArray().Add(JsonValue.Create(path508));
    }
    foreach(var cmd508 in new[]{"dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-exact-quantile-selection-experiment","dotnet run --file docs/engineering/ProbeM12IntegratedExactQuantiles.cs -- --check"})
    {
        Need(!Objects(chunk508,"commands").Any(x=>x.GetValue<string>()==cmd508),"New command.");
        chunk508["commands"]!.AsArray().Add(JsonValue.Create(cmd508));
    }
    chunk508["readiness"]="RED done; GREEN in progress. RS507 independently verified exact rational selection eligibility. RS508 integrates only the qualified exact method and checks the fresh binary; finite selection and grouped API dispositions remain unchanged.";
    chunk508["refinement"]="Preserve the exact retained candidate, unchanged finite binary64 method, bit-budget and enumeration semantics. Qualify a fresh isolated audited build with the 672-case corpus, eleven boundary controls, existing quantile self-tests and twelve targeted persistent tests. Historical experiments remain pinned to their prior graph; generic math, moments and numerical alternatives remain open.";
    expected508["plan_version"]="0.1.264";
    Exact(expected508,Read("docs/planning/backlog.json"),"Only bounded exact integration refinement.");
    Exact(AtBaseline(pin508,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"Native plan unchanged.");
    static string Normalize508(string s)=>s.Replace("\r\n","\n",StringComparison.Ordinal);
    const string product508="src/projects/dw.tools.math.statistics/QuantileStatistics64.cs";
    const string driver508="docs/engineering/ProbeM12ExactQuantileSelection.cs";
    var oldSource508=Normalize508(AtBaselineText(pin508,product508));
    var driverText508=Normalize508(AtBaselineText(pin508,driver508));
    string Method508(string name)
    {
        var parts=driverText508.Split("const string "+name+"=\"\"\"\n",StringSplitOptions.None);
        Need(parts.Length==2,"Exact candidate method anchor "+name);
        int end=parts[1].IndexOf("\n\"\"\";",StringComparison.Ordinal);
        Need(end>=0,"Exact method terminator.");
        return parts[1][..end];
    }
    var before508=Method508("originalMethod");
    var after508=Method508("candidateMethod");
    Need(oldSource508.Split(before508,StringSplitOptions.None).Length==2 &&
        oldSource508.Replace(before508,after508,StringComparison.Ordinal)==Normalize508(File.ReadAllText(product508)),"Only qualified exact method integrated.");
    foreach(var path508 in new[]{"src/projects/dw.quantities/ExactRational.cs","tools/dw.tools.math.benchmarks/Program.cs",
        "tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj","tests/projects/dw.tools.math.statistics.tests/dw.tools.math.statistics.tests.csproj",
        "tests/projects/dw.tools.math.statistics.tests/packages.lock.json","docs/engineering/ProbeM12KernelExperiment.cs",
        "docs/engineering/ProbeM12GroupedQuantiles.cs",driver508,"docs/engineering/fixtures/M12ExactQuantileCorpus.cs",
        "docs/engineering/VerifyM12RetainedBenchmark.cs","docs/engineering/m12-exact-quantile-selection-evidence-rs506.json",
        "docs/planning/decisions/m12-exact-quantile-selection-verification-rs507.md"})
        Need(Normalize508(AtBaselineText(pin508,path508))==Normalize508(File.ReadAllText(path508)),"Unchanged retained authority "+path508);
    Console.WriteLine("MATH-RS508-EXACT-INTEGRATION-SCOPE|verifiedCandidate=true|exactMethodOnly=true|nativeGreen=in-progress|publication=false|PASS");
    return;
}
if (args is ["--m12-exact-quantile-selection-experiment"])
{
    const string pin506="24c3b9783aab2d845c1bca3dfff75a85d626e43c";
    const string receipt506=".aura/workflow/reports/RS505/attempt-001.json";
    var delivered506=Read(receipt506);
    Exact(AtBaseline(pin506,receipt506),delivered506,"Immutable RS505 receipt.");
    Need(S(delivered506,"runId")=="RS505" && S(delivered506,"outcome")=="succeeded" && (int?)delivered506["attempt"]==1 &&
        S(delivered506["executor"]!,"toolVersion")=="0.1.82" && (int?)delivered506["priorInvocationFailures"]!["count"]==1 &&
        (int?)delivered506["priorInvocationFailures"]!["preparationFailureCount"]==1 &&
        (int?)delivered506["priorInvocationFailures"]!["allocatedAttemptFailureCount"]==0 &&
        (bool?)delivered506["priorInvocationFailures"]!["firstPassSucceeded"]==false && (bool?)delivered506["correctionMode"]==false &&
        delivered506["boundaryViolations"]!.AsArray().Count==0 && delivered506["progress"]!["transitions"]!.AsArray().Count==0,"RS505 lineage.");
    var focused506=Objects(delivered506,"validations").Single(x=>S(x,"Id")=="math-rs505-retained-grouped-quantiles");
    Need((int?)focused506["ExitCode"]==0 && S(focused506,"StandardOutput").Contains("MATH-RS505-RETAINED-GROUPED-QUANTILES|workloads=6|pairs=3|samples=252|inputIdentities=44|binaryIdentities=5|oracleCases=1540|groups=77|groupRefusals=6|negativeControls=2|sameBinary=true|material=true|targetSafe=true|ordinarySafe=true|eligible=true|replay=false|productionChanged=false|publication=false|PASS",StringComparison.Ordinal) &&
        (bool?)Read(".workflow/runs/RS505/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS505/preparation-proof.json")["rehearsedValidationCount"]==2,"Independent grouped design evidence.");
    var expected506=AtBaseline(pin506,"docs/planning/backlog.json");
    Need(S(expected506,"plan_version")=="0.1.262","Canonical baseline.");
    var chunk506=Canonical(expected506).Single(x=>S(x,"id")=="M12-W02-C02");
    Need(S(Canonical(expected506).Single(x=>S(x,"id")=="M12-W02-C02-T1-R"),"status")=="done" &&
        S(Canonical(expected506).Single(x=>S(x,"id")=="M12-W02-C02-T1-G"),"status")=="in_progress","Unchanged lifecycle.");
    foreach(var path506 in new[]{"docs/engineering/m12-grouped-quantile-evidence-rs504.json","docs/planning/decisions/m12-grouped-quantile-verification-rs505.md","docs/planning/decisions/m12-exact-quantile-selection-experiment-rs506.md","docs/engineering/ProbeM12ExactQuantileSelection.cs","docs/engineering/fixtures/M12ExactQuantileCorpus.cs"})
    {
        Need(File.Exists(path506) && !Objects(chunk506,"files").Any(x=>x.GetValue<string>()==path506),"New evidence or experiment material "+path506);
        chunk506["files"]!.AsArray().Add(JsonValue.Create(path506));
    }
    foreach(var cmd506 in new[]{"dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-grouped-quantile-experiment","dotnet run --file docs/engineering/ProbeM12ExactQuantileSelection.cs -- --check-exact-quantile-selection"})
    {
        Need(!Objects(chunk506,"commands").Any(x=>x.GetValue<string>()==cmd506),"New command.");
        chunk506["commands"]!.AsArray().Add(JsonValue.Create(cmd506));
    }
    chunk506["readiness"]="RED done; GREEN in progress. RS505 independently verified grouped finite quantile design interest; no API is admitted. RS506 isolates bounded exact rational selection against the existing full sort.";
    chunk506["refinement"]="Keep finite selection rejected and grouped-query API design separate. Preserve exact rational validation and intermediate bit budgets, compare six exact workloads with 672 independent reference cases and eleven boundary controls per build, and independently verify retained measurements. Generic math, moments and numerical candidates remain open.";
    expected506["plan_version"]="0.1.263";
    Exact(expected506,Read("docs/planning/backlog.json"),"Only bounded exact experiment refinement.");
    Exact(AtBaseline(pin506,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"Native plan unchanged.");
    foreach(var path506 in new[]{"src/projects/dw.tools.math.statistics/QuantileStatistics64.cs","src/projects/dw.quantities/ExactRational.cs",
        "tools/dw.tools.math.benchmarks/Program.cs","tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj",
        "docs/engineering/ProbeM12KernelExperiment.cs","docs/engineering/ProbeM12GroupedQuantiles.cs","docs/engineering/fixtures/M12GroupedQuantileCorpus.cs",
        "docs/engineering/VerifyM12RetainedBenchmark.cs","docs/engineering/m12-grouped-quantile-evidence-rs504.json","docs/planning/decisions/m12-grouped-quantile-verification-rs505.md"})
        Need(AtBaselineText(pin506,path506).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path506).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged retained authority "+path506);
    Console.WriteLine("MATH-RS506-EXACT-SCOPE|groupedDesignInterest=true|nativeGreen=in-progress|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-grouped-quantile-experiment"])
{
    const string pin504="f4d71e37a0fda66c3e0da503678fe4cdda6aa3d0";
    const string receipt504=".aura/workflow/reports/RS503/attempt-001.json";
    var delivered504=Read(receipt504);
    Exact(AtBaseline(pin504,receipt504),delivered504,"Immutable RS503 receipt.");
    Need(S(delivered504,"runId")=="RS503" && S(delivered504,"outcome")=="succeeded" && (int?)delivered504["attempt"]==1 &&
        S(delivered504["executor"]!,"toolVersion")=="0.1.82" && (int?)delivered504["priorInvocationFailures"]!["count"]==0 &&
        (bool?)delivered504["priorInvocationFailures"]!["firstPassSucceeded"]==true && delivered504["boundaryViolations"]!.AsArray().Count==0 &&
        delivered504["progress"]!["transitions"]!.AsArray().Count==0,"RS503 lineage.");
    var focused504=Objects(delivered504,"validations").Single(x=>S(x,"Id")=="math-rs503-retained-quantile-selection");
    Need((int?)focused504["ExitCode"]==0 && S(focused504,"StandardOutput").Contains("MATH-RS503-RETAINED-QUANTILE-SELECTION|workloads=9|pairs=3|samples=378|inputIdentities=44|binaryIdentities=10|oracleCasesPerBuild=1540|negativeControls=2|material=true|targetSafe=true|ordinarySafe=false|eligible=false|replay=false|productionChanged=false|publication=false|PASS",StringComparison.Ordinal) &&
        (bool?)Read(".workflow/runs/RS503/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS503/preparation-proof.json")["rehearsedValidationCount"]==2,"Independent rejection evidence.");
    var expected504=AtBaseline(pin504,"docs/planning/backlog.json");
    Need(S(expected504,"plan_version")=="0.1.261","Canonical baseline.");
    var chunk504=Canonical(expected504).Single(x=>S(x,"id")=="M12-W02-C02");
    Need(S(Canonical(expected504).Single(x=>S(x,"id")=="M12-W02-C02-T1-R"),"status")=="done" &&
        S(Canonical(expected504).Single(x=>S(x,"id")=="M12-W02-C02-T1-G"),"status")=="in_progress","Unchanged lifecycle.");
    foreach(var path504 in new[]{"docs/engineering/m12-quantile-selection-evidence-rs502.json","docs/planning/decisions/m12-quantile-selection-verification-rs503.md","docs/planning/decisions/m12-grouped-quantile-experiment-rs504.md","docs/engineering/ProbeM12GroupedQuantiles.cs","docs/engineering/fixtures/M12GroupedQuantileCorpus.cs"})
    {
        Need(File.Exists(path504) && !Objects(chunk504,"files").Any(x=>x.GetValue<string>()==path504),"New evidence or experiment material "+path504);
        chunk504["files"]!.AsArray().Add(JsonValue.Create(path504));
    }
    foreach(var cmd504 in new[]{"dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-quantile-selection-experiment","dotnet run --file docs/engineering/ProbeM12GroupedQuantiles.cs -- --check-grouped-quantiles"})
    {
        Need(!Objects(chunk504,"commands").Any(x=>x.GetValue<string>()==cmd504),"New command.");
        chunk504["commands"]!.AsArray().Add(JsonValue.Create(cmd504));
    }
    chunk504["readiness"]="RED done; GREEN in progress. RS503 independently rejected the isolated finite selection candidate; RS504 evaluates grouped finite quantile queries against independent calls without a public API change.";
    chunk504["refinement"]="Retain the full-sort production path and predeclared rejection. Compare stable finite sample groups with valid ordered queries, including signed zeros and typed interpolation refusal; measure six distinct group workloads with a single shared binary and 252 paired samples. Independently verify the group-specific disposition; exact quantiles, generic math, moments and numerical alternatives remain open.";
    expected504["plan_version"]="0.1.262";
    Exact(expected504,Read("docs/planning/backlog.json"),"Only bounded group experiment refinement.");
    Exact(AtBaseline(pin504,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"Native plan unchanged.");
    foreach(var path504 in new[]{"src/projects/dw.tools.math.statistics/QuantileStatistics64.cs","tools/dw.tools.math.benchmarks/Program.cs",
        "tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj","docs/engineering/ProbeM12KernelExperiment.cs",
        "docs/engineering/fixtures/M12QuantileSelectionCorpus.cs","docs/engineering/VerifyM12RetainedBenchmark.cs",
        "docs/engineering/m12-quantile-selection-evidence-rs502.json","docs/planning/decisions/m12-quantile-selection-verification-rs503.md"})
        Need(AtBaselineText(pin504,path504).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path504).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged retained authority "+path504);
    Console.WriteLine("MATH-RS504-GROUPED-SCOPE|selectionRejected=true|nativeGreen=in-progress|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-quantile-selection-experiment"])
{
    const string pin502="9ef84031c5aa2696888c27563ea0d8d490179b2a";
    const string receipt502=".aura/workflow/reports/RS501/attempt-001.json";
    var report502=Read(receipt502);
    Exact(AtBaseline(pin502,receipt502),report502,"Immutable RS501 receipt.");
    Need(S(report502,"runId")=="RS501" && S(report502,"outcome")=="succeeded" &&
        (int?)report502["attempt"]==1 && S(report502["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report502["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report502["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report502["boundaryViolations"]!.AsArray().Count==0,"RS501 lineage.");
    var transitions502=Objects(report502["progress"]!,"transitions").ToArray();
    Need(transitions502.Length==2 &&
        transitions502.Any(x=>S(x,"id")=="M12-W02-C02-T1-R" && S(x,"beforeState")=="in-progress" && S(x,"afterState")=="done" && (bool?)x["completed"]==true) &&
        transitions502.Any(x=>S(x,"id")=="M12-W02-C02-T1-G" && S(x,"beforeState")=="not-ready" && S(x,"afterState")=="ready" && (bool?)x["completed"]==false),"Delivered RED closure.");
    Need(Objects(report502["preparationValidationEvidence"]!,"validations").Any(x=>S(x,"id")=="math-rs501-m12-kernels-red-closure") &&
        (bool?)Read(".workflow/runs/RS501/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS501/preparation-proof.json")["rehearsedValidationCount"]==10,"RED closure proof.");
    var expected502=AtBaseline(pin502,"docs/planning/backlog.json");
    Need(S(expected502,"plan_version")=="0.1.260","Canonical baseline.");
    var chunk502=Canonical(expected502).Single(x=>S(x,"id")=="M12-W02-C02");
    var red502=Canonical(expected502).Single(x=>S(x,"id")=="M12-W02-C02-T1-R");
    var green502=Canonical(expected502).Single(x=>S(x,"id")=="M12-W02-C02-T1-G");
    Need(S(red502,"status")=="in_progress" && S(green502,"status")=="planned" &&
        red502["evidence"]!.AsArray().Count==0 && green502["evidence"]!.AsArray().Count==0,"Canonical lifecycle baseline.");
    red502["status"]="done";
    red502["evidence"]!.AsArray().Add(JsonValue.Create(receipt502));
    green502["status"]="in_progress";
    foreach(var path502 in new[]{"docs/planning/decisions/m12-quantile-selection-experiment-rs502.md","docs/engineering/ProbeM12KernelExperiment.cs","docs/engineering/fixtures/M12QuantileSelectionCorpus.cs"})
    {
        Need(File.Exists(path502) && !Objects(chunk502,"files").Any(x=>x.GetValue<string>()==path502),"New experiment material "+path502);
        chunk502["files"]!.AsArray().Add(JsonValue.Create(path502));
    }
    const string command502="dotnet run --file docs/engineering/ProbeM12KernelExperiment.cs -- --check-quantile-selection";
    Need(!Objects(chunk502,"commands").Any(x=>x.GetValue<string>()==command502),"New experiment command.");
    chunk502["commands"]!.AsArray().Add(JsonValue.Create(command502));
    chunk502["readiness"]="RED done; GREEN in progress. RS502 targets the isolated finite quantile selection experiment using the existing full-sort control and verified kernel input graph. No production delta is admitted.";
    chunk502["refinement"]="Preserve existing finite validation, exact overloads, interpolation and signed-zero semantics. Compare bounded three-way selection with small-sample/mixed-zero and exhausted-work sort fallbacks against the existing sort on nine workloads; require 1540 independent oracle cases per build, 378 paired samples and predeclared eligibility. Independently verify before integration or rejection.";
    expected502["plan_version"]="0.1.261";
    Exact(expected502,Read("docs/planning/backlog.json"),"Canonical GREEN activation only.");
    var native502=AtBaseline(pin502,".aura/workflow/plan/project.json");
    var nodes502=Objects(native502,"milestones").SelectMany(Walk).ToArray();
    Need(S(nodes502.Single(x=>S(x,"id")=="M12-W02-C02-T1-R"),"state")=="done","Native RED baseline.");
    var nativeGreen502=nodes502.Single(x=>S(x,"id")=="M12-W02-C02-T1-G");
    Need(S(nativeGreen502,"state")=="ready","Native GREEN baseline.");
    nativeGreen502["state"]="in-progress";
    Exact(native502,Read(".aura/workflow/plan/project.json"),"Only GREEN activation admitted.");
    foreach(var path502 in new[]{"src/projects/dw.tools.math.statistics/QuantileStatistics64.cs","src/projects/dw.tools.math.statistics/StreamingMoments64.cs",
        "src/projects/dw.tools.math.numerics/NumericalMatrices.cs","tools/dw.tools.math.benchmarks/Program.cs",
        "tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj","tools/dw.tools.math.benchmarks/packages.lock.json",
        "docs/engineering/ProbeM12BenchmarkMeasurements.cs","docs/engineering/VerifyM12RetainedBenchmark.cs",
        "docs/engineering/m12-quantile-protocol-rs495.json","docs/engineering/m12-numerical-kernels-evidence-rs499.json"})
        Need(AtBaselineText(pin502,path502).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path502).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged authority "+path502);
    Console.WriteLine("MATH-RS502-QUANTILE-GREEN-ACTIVATION|nativeRed=done|nativeGreen=in-progress|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-kernels-red-closure"])
{
    const string pin501="588544a335975d7a223e65fe165eca479f036469";
    foreach(var (run501,id501,marker501) in new[]{
        ("RS496","math-rs496-retained-quantile-baseline","MATH-RS496-RETAINED-QUANTILES|workloads=9|samples=189|startupSamples=3|negativeControls=2|inputIdentities=31|binaryIdentities=3|replay=false|optimization=false|publication=false|PASS"),
        ("RS498","math-rs498-retained-moments-baseline","MATH-RS498-RETAINED-MOMENTS|workloads=6|samples=126|startupSamples=3|negativeControls=2|inputIdentities=31|binaryIdentities=3|replay=false|optimization=false|publication=false|PASS"),
        ("RS500","math-rs500-retained-numerical-baseline","MATH-RS500-RETAINED-NUMERICAL|workloads=6|samples=126|startupSamples=3|negativeControls=2|inputIdentities=44|binaryIdentities=5|replay=false|optimization=false|publication=false|PASS")
    })
    {
        var path501=".aura/workflow/reports/"+run501+"/attempt-001.json";
        var report501=Read(path501);
        Exact(AtBaseline(pin501,path501),report501,"Immutable receipt "+run501);
        Need(S(report501,"runId")==run501 && S(report501,"outcome")=="succeeded" &&
            (int?)report501["attempt"]==1 && S(report501["executor"]!,"toolVersion")=="0.1.82" &&
            (int?)report501["priorInvocationFailures"]!["count"]==0 &&
            (bool?)report501["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
            report501["boundaryViolations"]!.AsArray().Count==0 &&
            Objects(report501["progress"]!,"transitions").Count()==0,"Verification lineage "+run501);
        var result501=Objects(report501,"validations").Single(x=>S(x,"Id")==id501);
        Need((int?)result501["ExitCode"]==0 && (bool?)result501["TimedOut"]==false &&
            (bool?)result501["Cancelled"]==false &&
            S(result501,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries)
                .Count(x=>x.TrimEnd('\r')==marker501)==1,"Verification marker "+run501);
        var proof501=Read(".workflow/runs/"+run501+"/preparation-proof.json");
        Need((bool?)proof501["payloadCompiled"]==true && (int?)proof501["rehearsedValidationCount"]==2,"Verification preparation "+run501);
    }
    var expected501=AtBaseline(pin501,"docs/planning/backlog.json");
    Need(S(expected501,"plan_version")=="0.1.259","Canonical RED baseline.");
    var chunk501=Canonical(expected501).Single(x=>S(x,"id")=="M12-W02-C02");
    var red501=Canonical(expected501).Single(x=>S(x,"id")=="M12-W02-C02-T1-R");
    var green501=Canonical(expected501).Single(x=>S(x,"id")=="M12-W02-C02-T1-G");
    Need(S(chunk501,"status")=="in_progress" && S(red501,"status")=="in_progress" &&
        S(green501,"status")=="planned" && red501["evidence"]!.AsArray().Count==0 &&
        green501["evidence"]!.AsArray().Count==0,"Canonical RED lifecycle.");
    foreach(var path501 in new[]{"docs/engineering/m12-numerical-kernels-evidence-rs499.json","docs/planning/decisions/m12-numerical-kernels-baseline-verification-rs500.md","docs/planning/decisions/m12-kernels-red-closure-rs501.md"})
    {
        Need(File.Exists(path501) && !Objects(chunk501,"files").Any(x=>x.GetValue<string>()==path501),"New closure material "+path501);
        chunk501["files"]!.AsArray().Add(JsonValue.Create(path501));
    }
    const string command501="dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-numerical-baseline";
    Need(!Objects(chunk501,"commands").Any(x=>x.GetValue<string>()==command501),"New verification command.");
    chunk501["commands"]!.AsArray().Add(JsonValue.Create(command501));
    chunk501["readiness"]="RS496, RS498 and RS500 independently verified the quantile, moments and finite numerical kernel baselines. RS501 targets native RED completion and GREEN readiness; canonical lifecycle reconciliation follows the durable receipt. Candidate experiments remain isolated.";
    chunk501["refinement"]="Evaluate finite quantile selection first with bounded fallback to the current sort, including mixed signed zeros and fixed interpolation semantics. Separately compare repeated-query sorting, ordered contiguous numerical access, independent elementwise SIMD and moments merging; retain explicit decisions for all remaining hypotheses. Admit only exact contract parity and predeclared paired material-gain and non-regression criteria.";
    expected501["plan_version"]="0.1.260";
    Exact(expected501,Read("docs/planning/backlog.json"),"Canonical RED closure material only.");
    var native501=AtBaseline(pin501,".aura/workflow/plan/project.json");
    var nodes501=Objects(native501,"milestones").SelectMany(Walk).ToArray();
    var nativeRed501=nodes501.Single(x=>S(x,"id")=="M12-W02-C02-T1-R");
    var nativeGreen501=nodes501.Single(x=>S(x,"id")=="M12-W02-C02-T1-G");
    Need(S(nativeRed501,"state")=="in-progress" && S(nativeGreen501,"state")=="not-ready","Native RED baseline.");
    nativeRed501["state"]="done";
    nativeGreen501["state"]="ready";
    Exact(native501,Read(".aura/workflow/plan/project.json"),"Only RED closure and GREEN readiness admitted.");
    foreach(var path501 in new[]{"src/projects/dw.tools.math.statistics/QuantileStatistics64.cs",
        "src/projects/dw.tools.math.statistics/StreamingMoments64.cs","src/projects/dw.tools.math.numerics/NumericalMatrices.cs",
        "tools/dw.tools.math.benchmarks/Program.cs","tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj",
        "tools/dw.tools.math.benchmarks/packages.lock.json","docs/engineering/ProbeM12BenchmarkMeasurements.cs","docs/engineering/VerifyM12RetainedBenchmark.cs",
        "docs/engineering/m12-quantile-evidence-rs495.json","docs/engineering/m12-streaming-moments-evidence-rs497.json","docs/engineering/m12-numerical-kernels-evidence-rs499.json","docs/planning/decisions/m12-numerical-kernels-baseline-verification-rs500.md"})
        Need(AtBaselineText(pin501,path501).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path501).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged authority "+path501);
    Console.WriteLine("MATH-RS501-KERNELS-RED-CLOSURE|verifiedBaselines=3|workloads=21|samples=441|startupSamples=9|negativeControls=6|nativeRed=done|nativeGreen=ready|optimization=false|publication=false|PASS");
    return;
}
if (args is ["--m12-numerical-kernels-red-baseline"])
{
    const string pin499="f75812220598c9ec98377414c0e6926ef59bcc44";
    const string receipt499=".aura/workflow/reports/RS498/attempt-001.json";
    var report499=Read(receipt499);
    Exact(AtBaseline(pin499,receipt499),report499,"Immutable RS498 receipt.");
    Need(S(report499,"runId")=="RS498" && S(report499,"outcome")=="succeeded" &&
        (int?)report499["attempt"]==1 && S(report499["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report499["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report499["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report499["boundaryViolations"]!.AsArray().Count==0,"RS498 lineage.");
    var result499=Objects(report499,"validations").Single(x=>S(x,"Id")=="math-rs498-retained-moments-baseline");
    Need((int?)result499["ExitCode"]==0 && S(result499,"StandardOutput").Split('\n').Count(x=>x.TrimEnd('\r')==
        "MATH-RS498-RETAINED-MOMENTS|workloads=6|samples=126|startupSamples=3|negativeControls=2|inputIdentities=31|binaryIdentities=3|replay=false|optimization=false|publication=false|PASS")==1,"Independent moments evidence.");
    var expected499=AtBaseline(pin499,"docs/planning/backlog.json");
    Need(S(expected499,"plan_version")=="0.1.258","Canonical baseline.");
    var chunk499=Canonical(expected499).Single(x=>S(x,"id")=="M12-W02-C02");
    Need(S(chunk499,"status")=="in_progress" &&
        S(Canonical(expected499).Single(x=>S(x,"id")=="M12-W02-C02-T1-R"),"status")=="in_progress","RED stays active.");
    foreach(var path499 in new[]{"docs/engineering/m12-streaming-moments-evidence-rs497.json","docs/planning/decisions/m12-streaming-moments-baseline-verification-rs498.md","docs/planning/decisions/m12-numerical-kernels-red-baseline-rs499.md","docs/engineering/m12-numerical-kernels-protocol-rs499.json","tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj","tools/dw.tools.math.benchmarks/packages.lock.json"})
    {
        Need(File.Exists(path499) && !Objects(chunk499,"files").Any(x=>x.GetValue<string>()==path499),"Baseline material "+path499);
        chunk499["files"]!.AsArray().Add(JsonValue.Create(path499));
    }
    foreach(var command499 in new[]{"dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-moments-baseline","dotnet run --file docs/engineering/ProbeM12BenchmarkMeasurements.cs -- --check-numerical-kernels"})
    {
        Need(!Objects(chunk499,"commands").Any(x=>x.GetValue<string>()==command499),"New command.");
        chunk499["commands"]!.AsArray().Add(JsonValue.Create(command499));
    }
    chunk499["readiness"]="C02 RED in progress. RS498 independently verified the streaming moments baseline. RS499 measures current finite vector and matrix kernels with independent exact integer oracles and floating-order controls. Candidate selection remains separate.";
    chunk499["refinement"]="Reconcile RS498 retained moments evidence. Extend only the benchmark tool graph with existing Numerics and IR projects; measure six scalar-kernel workloads under the existing three-launch protocol. Preserve row-major immutable storage, scalar order, signed-zero bits, finite intermediates and cell/work budgets. SIMD, contiguous access and other candidates require independent bounded evidence before admission.";
    expected499["plan_version"]="0.1.259";
    Exact(expected499,Read("docs/planning/backlog.json"),"Canonical numerical baseline only.");
    Exact(AtBaseline(pin499,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No lifecycle transition.");
    foreach(var path499 in new[]{"src/projects/dw.tools.math.numerics/NumericalMatrices.cs",
        "src/projects/dw.tools.math.numerics/BoundedLinearAlgebra64.cs",
        "src/projects/dw.tools.math.numerics/dw.tools.math.numerics.csproj",
        "src/projects/dw.tools.math.numerics/packages.lock.json",
        "src/projects/dw.tools.math.ir/dw.tools.math.ir.csproj","src/projects/dw.tools.math.ir/packages.lock.json",
        "tests/projects/dw.tools.math.numerics.tests/M3W01C02Tests.cs",
        "docs/engineering/VerifyM12RetainedBenchmark.cs","docs/engineering/m12-streaming-moments-evidence-rs497.json"})
        Need(AtBaselineText(pin499,path499).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path499).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged input "+path499);
    var recipe499=Read("docs/engineering/m12-numerical-kernels-protocol-rs499.json");
    Need(S(recipe499,"sourceCommit")==pin499 && S(recipe499,"sdk")=="11.0.100" &&
        Objects(recipe499,"workloads").Count()==6 && (int?)recipe499["measurement"]!["processLaunches"]==3,"Bounded protocol.");
    Console.WriteLine("MATH-RS499-NUMERICAL-RED-ADMISSION|nativeRed=in-progress|workloads=6|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-streaming-moments-red-baseline"])
{
    const string pin497="ab3cac1326c747cb846b14c3bc7bb6f2f0621623";
    const string receipt497=".aura/workflow/reports/RS496/attempt-001.json";
    var report497=Read(receipt497);
    Exact(AtBaseline(pin497,receipt497),report497,"Immutable RS496 receipt.");
    Need(S(report497,"runId")=="RS496" && S(report497,"outcome")=="succeeded" &&
        (int?)report497["attempt"]==1 && S(report497["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report497["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report497["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report497["boundaryViolations"]!.AsArray().Count==0,"RS496 lineage.");
    var result497=Objects(report497,"validations").Single(x=>S(x,"Id")=="math-rs496-retained-quantile-baseline");
    Need((int?)result497["ExitCode"]==0 && S(result497,"StandardOutput").Split('\n').Count(x=>x.TrimEnd('\r')==
        "MATH-RS496-RETAINED-QUANTILES|workloads=9|samples=189|startupSamples=3|negativeControls=2|inputIdentities=31|binaryIdentities=3|replay=false|optimization=false|publication=false|PASS")==1,"Independent quantile evidence.");
    var expected497=AtBaseline(pin497,"docs/planning/backlog.json");
    Need(S(expected497,"plan_version")=="0.1.257","Canonical baseline.");
    var chunk497=Canonical(expected497).Single(x=>S(x,"id")=="M12-W02-C02");
    Need(S(chunk497,"status")=="in_progress" &&
        S(Canonical(expected497).Single(x=>S(x,"id")=="M12-W02-C02-T1-R"),"status")=="in_progress","RED stays active.");
    foreach(var path497 in new[]{"docs/engineering/m12-quantile-evidence-rs495.json","docs/planning/decisions/m12-quantile-baseline-verification-rs496.md","docs/engineering/VerifyM12RetainedBenchmark.cs","docs/planning/decisions/m12-streaming-moments-red-baseline-rs497.md","docs/engineering/m12-streaming-moments-protocol-rs497.json"})
    {
        Need(File.Exists(path497) && !Objects(chunk497,"files").Any(x=>x.GetValue<string>()==path497),"Baseline material "+path497);
        chunk497["files"]!.AsArray().Add(JsonValue.Create(path497));
    }
    foreach(var command497 in new[]{"dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-quantile-baseline","dotnet run --file docs/engineering/ProbeM12BenchmarkMeasurements.cs -- --check-streaming-moments"})
    {
        Need(!Objects(chunk497,"commands").Any(x=>x.GetValue<string>()==command497),"New command.");
        chunk497["commands"]!.AsArray().Add(JsonValue.Create(command497));
    }
    chunk497["readiness"]="C02 RED in progress. RS496 independently verified the quantile baseline. RS497 measures the existing streaming moments implementation against independent exact integer sufficient statistics and same-order checkpoint controls. Candidate selection remains separate.";
    chunk497["refinement"]="Reconcile RS496 retained quantile evidence. Measure six moments workloads with the same isolated three-launch protocol, fixed order, signed-zero and atomic refusal controls, exact sufficient-statistics reference and declared finite error limits. Preserve the versioned shifted Welford checkpoint; merging, vectorization and other kernels are not yet admitted.";
    expected497["plan_version"]="0.1.258";
    Exact(expected497,Read("docs/planning/backlog.json"),"Canonical moments baseline only.");
    Exact(AtBaseline(pin497,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No lifecycle transition.");
    foreach(var path497 in new[]{"src/projects/dw.tools.math.statistics/QuantileStatistics64.cs",
        "src/projects/dw.tools.math.statistics/StreamingMoments64.cs",
        "tests/projects/dw.tools.math.statistics.tests/M11StreamingMomentsTests.cs",
        "tests/projects/dw.tools.math.statistics.tests/M11StreamingMomentsVerificationTests.cs",
        "docs/engineering/VerifyM12RetainedBenchmark.cs","docs/engineering/m12-quantile-evidence-rs495.json"})
        Need(AtBaselineText(pin497,path497).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path497).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged input "+path497);
    var recipe497=Read("docs/engineering/m12-streaming-moments-protocol-rs497.json");
    Need(S(recipe497,"sourceCommit")==pin497 && S(recipe497,"sdk")=="11.0.100" &&
        Objects(recipe497,"workloads").Count()==6 && (int?)recipe497["measurement"]!["processLaunches"]==3,"Bounded protocol.");
    Console.WriteLine("MATH-RS497-MOMENTS-RED-ADMISSION|nativeRed=in-progress|workloads=6|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-quantile-red-baseline"])
{
    const string pin495="5667623c128d64217ebf459eed3f7fedeb944dc8";
    const string receipt495=".aura/workflow/reports/RS494/attempt-001.json";
    var report495=Read(receipt495);
    Exact(AtBaseline(pin495,receipt495),report495,"Immutable RS494 receipt.");
    Need(S(report495,"runId")=="RS494" && S(report495,"outcome")=="succeeded" &&
        (int?)report495["attempt"]==1 && S(report495["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report495["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report495["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report495["boundaryViolations"]!.AsArray().Count==0,"RS494 lineage.");
    string[] ids495=["M12-W02-C02","M12-W02-C02-T1","M12-W02-C02-T1-R"];
    var transitions495=Objects(report495["progress"]!,"transitions").ToArray();
    Need(transitions495.Length==3 && transitions495.Select(x=>S(x,"id")).ToHashSet(StringComparer.Ordinal).SetEquals(ids495) &&
        transitions495.All(x=>S(x,"beforeState")=="not-ready" && S(x,"afterState")=="ready" && (bool?)x["completed"]==false),"Delivered C02 RED readiness.");
    var expected495=AtBaseline(pin495,"docs/planning/backlog.json");
    Need(S(expected495,"plan_version")=="0.1.256","Canonical baseline.");
    var nodes495=Canonical(expected495).ToArray();
    foreach(var id495 in ids495)
    {
        var node495=nodes495.Single(x=>S(x,"id")==id495);
        Need(S(node495,"status")=="planned" && node495["evidence"]!.AsArray().Count==0,"Canonical activation baseline "+id495);
        node495["status"]="in_progress";
    }
    var chunk495=nodes495.Single(x=>S(x,"id")=="M12-W02-C02");
    foreach(var path495 in new[]{"docs/planning/decisions/m12-quantile-red-baseline-rs495.md","docs/engineering/m12-quantile-protocol-rs495.json","tools/dw.tools.math.benchmarks/Program.cs","docs/engineering/ProbeM12BenchmarkMeasurements.cs"})
    {
        Need(File.Exists(path495) && !Objects(chunk495,"files").Any(x=>x.GetValue<string>()==path495),"Baseline material "+path495);
        chunk495["files"]!.AsArray().Add(JsonValue.Create(path495));
    }
    Need(chunk495["commands"]!.AsArray().Count==0,"Initial baseline command.");
    chunk495["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/engineering/ProbeM12BenchmarkMeasurements.cs -- --check-quantiles"));
    chunk495["readiness"]="C02 RED in progress. RS495 measures the current-source finite and exact quantile baseline with independent oracles, boundary controls and retained raw samples. Candidate selection and remaining kernels stay separate.";
    chunk495["refinement"]="Use the existing benchmark laboratory with nine fixed quantile workloads, three process launches, three warmups and seven measured batches per launch. Preserve Type7/NearestRank definitions, signed zeros, exact arithmetic, refusal and enumeration contracts; authenticate current input deltas, isolated binaries and the retained report. No production change or speed claim.";
    expected495["plan_version"]="0.1.257";
    Exact(expected495,Read("docs/planning/backlog.json"),"Canonical RED activation and baseline only.");
    var native495=AtBaseline(pin495,".aura/workflow/plan/project.json");
    var n495=Objects(native495,"milestones").SelectMany(Walk).ToArray();
    foreach(var id495 in ids495)
    {
        var node495=n495.Single(x=>S(x,"id")==id495);
        Need(S(node495,"state")=="ready","Native RED baseline "+id495);
        node495["state"]="in-progress";
    }
    Exact(native495,Read(".aura/workflow/plan/project.json"),"Only native RED activation.");
    foreach(var path495 in new[]{"src/projects/dw.tools.math.statistics/QuantileStatistics64.cs",
        "src/projects/dw.tools.math.statistics/StreamingMoments64.cs",
        "tests/projects/dw.tools.math.statistics.tests/M11LargerSampleQuantilesTests.cs",
        "tests/projects/dw.tools.math.statistics.tests/M11LargerSampleQuantilesVerificationTests.cs",
        "src/projects/dw.quantities/ExactBinaryNumber.cs"})
        Need(AtBaselineText(pin495,path495).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path495).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged baseline input "+path495);
    var recipe495=Read("docs/engineering/m12-quantile-protocol-rs495.json");
    Need(S(recipe495,"sourceCommit")==pin495 && S(recipe495,"sdk")=="11.0.100" &&
        Objects(recipe495,"workloads").Count()==9 && (int?)recipe495["measurement"]!["processLaunches"]==3,"Bounded protocol.");
    Console.WriteLine("MATH-RS495-QUANTILE-RED-ACTIVATION|nativeC02Red=in-progress|workloads=9|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-statistical-kernels-red-readiness"])
{
    const string pin494="61ab162203747d08a485bc2631ab9ebdcba19459";
    const string receipt494=".aura/workflow/reports/RS493/attempt-001.json";
    var report494=Read(receipt494);
    Exact(AtBaseline(pin494,receipt494),report494,"Immutable RS493 receipt.");
    Need(S(report494,"runId")=="RS493" && S(report494,"outcome")=="succeeded" &&
        (int?)report494["attempt"]==1 && S(report494["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report494["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report494["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report494["boundaryViolations"]!.AsArray().Count==0 &&
        Objects(report494["preparationValidationEvidence"]!,"validations").Any(x=>S(x,"id")=="math-rs493-m12-rational-hot-path-verification-closure") &&
        (bool?)Read(".workflow/runs/RS493/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS493/preparation-proof.json")["rehearsedValidationCount"]==10,
        "RS493 closure lineage.");
    string[] closed494=["M12-W02-C01","M12-W02-C01-T1","M12-W02-C01-T1-V"];
    var transitions494=Objects(report494["progress"]!,"transitions").ToArray();
    Need(transitions494.Length==3 && transitions494.Select(x=>S(x,"id")).ToHashSet(StringComparer.Ordinal).SetEquals(closed494) &&
        transitions494.All(x=>S(x,"beforeState")=="in-progress" && S(x,"afterState")=="done" && (bool?)x["completed"]==true),"Delivered C01 closure.");
    var expected494=AtBaseline(pin494,"docs/planning/backlog.json");
    Need(S(expected494,"plan_version")=="0.1.255","Canonical baseline.");
    var nodes494=Canonical(expected494).ToArray();
    foreach(var id494 in closed494)
    {
        var node494=nodes494.Single(x=>S(x,"id")==id494);
        Need(S(node494,"status")=="in_progress" && node494["evidence"]!.AsArray().Count==0,"Canonical closure baseline "+id494);
        node494["status"]="done";
        node494["evidence"]!.AsArray().Add(JsonValue.Create(receipt494));
    }
    nodes494.Single(x=>S(x,"id")=="M12-W02-C01")["readiness"]="C01 completed by durable RS493: eight baseline workloads, three rejected candidates and one qualified exact decoder. All lifecycle levels are reconciled; no global performance or publication claim.";
    var next494=nodes494.Single(x=>S(x,"id")=="M12-W02-C02");
    Need(S(next494,"status")=="planned" && next494["files"]!.AsArray().Count==0 &&
        next494["commands"]!.AsArray().Count==0 && File.Exists("docs/planning/decisions/m12-statistical-kernels-red-readiness-rs494.md"),"C02 readiness baseline.");
    next494["files"]!.AsArray().Add(JsonValue.Create("docs/planning/decisions/m12-statistical-kernels-red-readiness-rs494.md"));
    next494["readiness"]="RS494 reconciles C01 closure and targets native C02 RED readiness. Begin with a current-source finite and exact quantile baseline; canonical C02 lifecycle remains planned until readiness is delivered. No candidate is admitted.";
    next494["refinement"]="Reuse QuantileStatistics64 and existing M11 quantile tests. Measure single and repeated Type7/NearestRank queries across small and large samples with independent sorting oracles, exact rational checks, signed-zero bit identity, typed refusals and input preservation. Separately refine moments and other numerical kernels before selection; no new API or production delta.";
    expected494["plan_version"]="0.1.256";
    Exact(expected494,Read("docs/planning/backlog.json"),"Canonical C01 reconciliation and C02 readiness only.");
    var native494=AtBaseline(pin494,".aura/workflow/plan/project.json");
    var n494=Objects(native494,"milestones").SelectMany(Walk).ToArray();
    Need(closed494.All(id=>S(n494.Single(x=>S(x,"id")==id),"state")=="done"),"Native C01 closed.");
    foreach(var id494 in new[]{"M12-W02-C02","M12-W02-C02-T1","M12-W02-C02-T1-R"})
    {
        var node494=n494.Single(x=>S(x,"id")==id494);
        Need(S(node494,"state")=="not-ready","Native readiness baseline "+id494);
        node494["state"]="ready";
    }
    Exact(native494,Read(".aura/workflow/plan/project.json"),"Only C02 RED readiness admitted.");
    foreach(var path494 in new[]{"src/projects/dw.tools.math.statistics/QuantileStatistics64.cs",
        "src/projects/dw.tools.math.statistics/StreamingMoments64.cs",
        "tests/projects/dw.tools.math.statistics.tests/M11LargerSampleQuantilesTests.cs",
        "tests/projects/dw.tools.math.statistics.tests/M11LargerSampleQuantilesVerificationTests.cs",
        "tools/dw.tools.math.benchmarks/Program.cs",
        "src/projects/dw.quantities/ExactBinaryNumber.cs"})
        Need(AtBaselineText(pin494,path494).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path494).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged readiness input "+path494);
    Console.WriteLine("MATH-RS494-STATISTICAL-KERNELS-RED-READINESS|canonicalC01=done|nativeC02Red=ready|optimization=false|publication=false|PASS");
    return;
}
if (args is ["--m12-rational-hot-path-verification-closure"])
{
    const string pin493="469f25e0a9ffe61ca22597f17a8819e4cf6e0a77";
    foreach(var (run493,id493,marker493) in new[]{
        ("RS479","math-rs479-retained-rational-red","MATH-RS479-RETAINED-RED|workloads=8|samples=168|startupSamples=3|negativeControls=2|inputIdentities=31|binaryIdentities=3|replay=false|optimization=false|publication=false|PASS"),
        ("RS490","math-rs490-retained-integrated-decoder","MATH-RS490-RETAINED-INTEGRATION|historicalInputs=294|currentInputs=295|priorDeltas=2|decoderDelta=1|newTestFiles=1|binaryCopies=7|focusedPassed=16|forwardMarkers=30|oracleSha256=f40bb537178a4981106f32ee259a1f7a3bb83272b1c916aff901a307d03c9b06|rebuild=false|productionChanged=false|publication=false|PASS"),
        ("RS492","math-rs492-retained-decoder-compatibility","MATH-RS492-RETAINED-DECODER-COMPATIBILITY|contexts=2|types=19|surfaceEntries=225|surfaceSha256=45f237b95101a51db076224d8c75daecada0774165e74a2e8cfac9efc120a778|exactReplayCases=8|replaySha256=76d152517e272a9c0b48a1caa61d40fcf4c5fb14c4fd2bf95f6c6d09b8a55b47|forwardMarkers=30|oracleSha256=f40bb537178a4981106f32ee259a1f7a3bb83272b1c916aff901a307d03c9b06|differences=0|completeApi=false|rebuild=false|publication=false|PASS")
    })
    {
        var path493=".aura/workflow/reports/"+run493+"/attempt-001.json";
        var report493=Read(path493);
        Exact(AtBaseline(pin493,path493),report493,"Immutable receipt "+run493);
        Need(S(report493,"runId")==run493 && S(report493,"outcome")=="succeeded" &&
            (int?)report493["attempt"]==1 && S(report493["executor"]!,"toolVersion")=="0.1.82" &&
            (int?)report493["priorInvocationFailures"]!["count"]==0 &&
            (bool?)report493["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
            report493["boundaryViolations"]!.AsArray().Count==0,"Verification lineage "+run493);
        var result493=Objects(report493,"validations").Single(x=>S(x,"Id")==id493);
        Need((int?)result493["ExitCode"]==0 && (bool?)result493["TimedOut"]==false &&
            (bool?)result493["Cancelled"]==false &&
            S(result493,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries)
                .Count(x=>x.TrimEnd('\r')==marker493)==1,"Verification marker "+run493);
    }
    const string closure493=".aura/workflow/reports/RS491/attempt-001.json";
    var greenReceipt493=Read(closure493);
    Exact(AtBaseline(pin493,closure493),greenReceipt493,"Immutable GREEN receipt.");
    Need(S(greenReceipt493,"outcome")=="succeeded" &&
        (bool?)greenReceipt493["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        Objects(greenReceipt493["progress"]!,"completions").Count(x=>S(x,"id")=="M12-W02-C01-T1-G")==1 &&
        Objects(greenReceipt493["preparationValidationEvidence"]!,"validations").Any(x=>S(x,"id")=="math-rs491-m12-rational-hot-path-green-closure" && S(x,"classification")=="structural") &&
        (bool?)Read(".workflow/runs/RS491/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS491/preparation-proof.json")["rehearsedValidationCount"]==10,
        "Consolidated rejection and integration proof.");
    var verifyReceipt493=Read(".aura/workflow/reports/RS492/attempt-001.json");
    Need(Objects(verifyReceipt493["preparationValidationEvidence"]!,"validations").Any(x=>S(x,"id")=="math-rs492-m12-rational-hot-path-verification-activation" && S(x,"classification")=="structural") &&
        (bool?)Read(".workflow/runs/RS492/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS492/preparation-proof.json")["rehearsedValidationCount"]==10,"Discovery and activation proof.");
    var expected493=AtBaseline(pin493,"docs/planning/backlog.json");
    Need(S(expected493,"plan_version")=="0.1.254","Canonical closure baseline.");
    var chunk493=Canonical(expected493).Single(x=>S(x,"id")=="M12-W02-C01");
    Need(S(chunk493,"status")=="in_progress" &&
        S(Canonical(expected493).Single(x=>S(x,"id")=="M12-W02-C01-T1-V"),"status")=="in_progress" &&
        S(Canonical(expected493).Single(x=>S(x,"id")=="M12-W02-C01-T1-G"),"status")=="done","Canonical lifecycle.");
    Need(File.Exists("docs/planning/decisions/m12-rational-hot-path-verification-closure-rs493.md") && !Objects(chunk493,"files").Any(x=>x.GetValue<string>()=="docs/planning/decisions/m12-rational-hot-path-verification-closure-rs493.md"),"Closure material.");
    chunk493["files"]!.AsArray().Add(JsonValue.Create("docs/planning/decisions/m12-rational-hot-path-verification-closure-rs493.md"));
    chunk493["readiness"]="RS479 and RS481-RS492 establish bounded C01 acceptance. RS493 targets native Verification, task and C01 completion. Canonical lifecycle reconciliation awaits its durable receipt; C02 numerical and statistical kernels remain separate.";
    chunk493["refinement"]="Eight baseline workloads, three rejected candidates and one qualified exact decoder are accounted for. RS490 verified 295 inputs, seven binary identities and 16 passing tests; RS492 confirmed 225 signatures, eight exact replay cases, 30 forward markers and unchanged admitted Discovery. No global performance, complete API, ABI or publication claim.";
    expected493["plan_version"]="0.1.255";
    Exact(expected493,Read("docs/planning/backlog.json"),"Canonical closure evidence delta.");
    var native493=AtBaseline(pin493,".aura/workflow/plan/project.json");
    var nodes493=Objects(native493,"milestones").SelectMany(Walk).ToArray();
    foreach(var id493 in new[]{"M12-W02-C01-T1-V","M12-W02-C01-T1","M12-W02-C01"})
    {
        var node493=nodes493.Single(x=>S(x,"id")==id493);
        Need(S(node493,"state")=="in-progress","Native closure baseline "+id493);
        node493["state"]="done";
    }
    Exact(native493,Read(".aura/workflow/plan/project.json"),"Only bounded C01 closure.");
    foreach(var path493 in new[]{"docs/discovery/qualification/m12-developer-facing-alias-disposition-rs468.json","docs/discovery/qualification/m8-discovery-manifest.json",
        ".agents/skills/dw-tools-math/references/manifest.json","docs/discovery/agent-surface-candidates.json","global.json"})
        Exact(AtBaseline(pin493,path493),Read(path493),"Unchanged authority "+path493);
    foreach(var path493 in new[]{"src/projects/dw.quantities/ExactBinaryNumber.cs","tests/projects/dw.quantities.tests/M12Binary64DecodeIntegrationTests.cs",
        "docs/engineering/ProbeM12QuantitiesCompatibility.cs","docs/engineering/VerifyM12IntegratedBinary64Decoder.cs"})
        Need(AtBaselineText(pin493,path493).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path493).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged authority "+path493);
    Console.WriteLine("MATH-RS493-RATIONAL-CLOSURE|baselineWorkloads=8|rejected=3|integrated=1|focusedPassed=16|surfaceEntries=225|exactReplayCases=8|forwardMarkers=30|nativeVerification=done|nativeTask=done|nativePhase=done|canonicalReconciliation=pending|publication=false|PASS");
    return;
}
if (args is ["--m12-rational-hot-path-verification"])
{
    const string pin492="8948026ee1856f442dcb1c34a981eaa8f155cf95";
    const string receipt492=".aura/workflow/reports/RS491/attempt-001.json";
    var report492=Read(receipt492);
    Exact(AtBaseline(pin492,receipt492),report492,"Immutable RS491 receipt.");
    Need(S(report492,"runId")=="RS491" && S(report492,"outcome")=="succeeded" &&
        (int?)report492["attempt"]==1 && S(report492["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report492["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report492["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report492["boundaryViolations"]!.AsArray().Count==0,"RS491 lineage.");
    var transitions492=Objects(report492["progress"]!,"transitions").ToArray();
    Need(transitions492.Length==2 &&
        transitions492.Any(x=>S(x,"id")=="M12-W02-C01-T1-G" && S(x,"beforeState")=="in-progress" && S(x,"afterState")=="done" && (bool?)x["completed"]==true) &&
        transitions492.Any(x=>S(x,"id")=="M12-W02-C01-T1-V" && S(x,"beforeState")=="not-ready" && S(x,"afterState")=="ready" && (bool?)x["completed"]==false),"Exact delivered GREEN transition.");
    Need(Objects(report492["preparationValidationEvidence"]!,"validations").Any(x=>S(x,"id")=="math-rs491-m12-rational-hot-path-green-closure" && S(x,"classification")=="structural") &&
        (bool?)Read(".workflow/runs/RS491/preparation-proof.json")["payloadCompiled"]==true &&
        (int?)Read(".workflow/runs/RS491/preparation-proof.json")["rehearsedValidationCount"]==10,"Closure proof.");
    var expected492=AtBaseline(pin492,"docs/planning/backlog.json");
    Need(S(expected492,"plan_version")=="0.1.253","Canonical baseline.");
    var chunk492=Canonical(expected492).Single(x=>S(x,"id")=="M12-W02-C01");
    var green492=Canonical(expected492).Single(x=>S(x,"id")=="M12-W02-C01-T1-G");
    var verify492=Canonical(expected492).Single(x=>S(x,"id")=="M12-W02-C01-T1-V");
    Need(S(green492,"status")=="in_progress" && S(verify492,"status")=="planned" &&
        green492["evidence"]!.AsArray().Count==0 && verify492["evidence"]!.AsArray().Count==0,"Canonical reconciliation boundary.");
    green492["status"]="done";
    green492["evidence"]!.AsArray().Add(JsonValue.Create(receipt492));
    verify492["status"]="in_progress";
    Need(File.Exists("docs/planning/decisions/m12-rational-hot-path-verification-rs492.md") && !Objects(chunk492,"files").Any(x=>x.GetValue<string>()=="docs/planning/decisions/m12-rational-hot-path-verification-rs492.md"),"New verification evidence.");
    chunk492["files"]!.AsArray().Add(JsonValue.Create("docs/planning/decisions/m12-rational-hot-path-verification-rs492.md"));
    Need(Objects(chunk492,"files").Count(x=>x.GetValue<string>()=="docs/engineering/ProbeM12QuantitiesCompatibility.cs")==1,"Reuse existing oracle.");
    chunk492["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/engineering/ProbeM12QuantitiesCompatibility.cs -- --check-retained-integrated-decoder-compatibility"));
    chunk492["readiness"]="GREEN done; Verification in progress. RS492 targets retained integrated Quantities surface, exact rational replay, forward conversion and unchanged admitted Discovery evidence. Final C01 closure remains separate.";
    chunk492["refinement"]="RS491 closed native GREEN and readied Verification. RS492 reconciles its durable receipt and compares the retained RS440 and RS489 Quantities assemblies against the historical RS459 surface and exact replay digests; replay the RS462 forward oracle on the retained RS489 integrated graph. No rebuild, benchmark replay, publication or complete API claim.";
    expected492["plan_version"]="0.1.254";
    Exact(expected492,Read("docs/planning/backlog.json"),"Canonical verification activation delta only.");
    var native492=AtBaseline(pin492,".aura/workflow/plan/project.json");
    var nodes492=Objects(native492,"milestones").SelectMany(Walk).ToArray();
    Need(S(nodes492.Single(x=>S(x,"id")=="M12-W02-C01-T1-G"),"state")=="done","Native GREEN baseline.");
    var nativeVerify492=nodes492.Single(x=>S(x,"id")=="M12-W02-C01-T1-V");
    Need(S(nativeVerify492,"state")=="ready","Native verification baseline.");
    nativeVerify492["state"]="in-progress";
    Exact(native492,Read(".aura/workflow/plan/project.json"),"Only Verification activation admitted.");
    foreach(var path492 in new[]{"docs/discovery/qualification/m8-discovery-manifest.json",
        ".agents/skills/dw-tools-math/references/manifest.json","docs/discovery/qualification/m12-developer-facing-alias-disposition-rs468.json"})
    {
        Exact(AtBaseline("d40470daa9df75a15d857ea0864e95d2971aab06",path492),Read(path492),"Unchanged C01 Discovery authority "+path492);
        Exact(AtBaseline(pin492,path492),Read(path492),"Unchanged current authority "+path492);
    }
    var manifest492=Read("docs/discovery/qualification/m8-discovery-manifest.json");
    Need(Objects(manifest492,"capabilities").Select(x=>S(x,"capabilityId")).ToHashSet(StringComparer.Ordinal)
        .SetEquals(new[]{"math.quantity.exact-pipeline.evaluate","math.replay.try-evaluate","math.ir.canonical.encode","math.ir.hash.semantic"}) &&
        Objects(manifest492,"capabilities").Count()==4,"Existing admitted capability roster.");
    foreach(var path492 in new[]{"src/projects/dw.quantities/ExactBinaryNumber.cs",
        "tests/projects/dw.quantities.tests/M12Binary64DecodeIntegrationTests.cs",
        "docs/engineering/VerifyM12IntegratedBinary64Decoder.cs"})
        Need(AtBaselineText(pin492,path492).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path492).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged authority "+path492);
    Console.WriteLine("MATH-RS492-VERIFICATION-ACTIVATION|nativeGreen=done|nativeVerification=in-progress|discoveryCapabilities=4|addedAgentCallable=0|addedBrokerReady=0|publication=false|PASS");
    return;
}
if (args is ["--m12-rational-hot-path-green-closure"])
{
    const string pin491="3097ab6f0efa082d6199134128215b2ce9eb4a31";
    void Check491(int number,int attempt,int failures,string id,string prefix,string[] required)
    {
        var run="RS"+number.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var receipt=".aura/workflow/reports/"+run+"/attempt-"+attempt.ToString("D3",System.Globalization.CultureInfo.InvariantCulture)+".json";
        var report=Read(receipt);
        Exact(AtBaseline(pin491,receipt),report,"Immutable receipt "+run);
        Need(S(report,"runId")==run && S(report,"outcome")=="succeeded" &&
            (int?)report["attempt"]==attempt && S(report["executor"]!,"toolVersion")=="0.1.82" &&
            (int?)report["priorInvocationFailures"]!["count"]==failures &&
            (bool?)report["priorInvocationFailures"]!["firstPassSucceeded"]==(failures==0) &&
            report["boundaryViolations"]!.AsArray().Count==0,"Receipt lineage "+run);
        var result=Objects(report,"validations").Single(x=>S(x,"Id")==id);
        Need((int?)result["ExitCode"]==0 && (bool?)result["TimedOut"]==false &&
            (bool?)result["Cancelled"]==false,"Focused success "+id);
        var marker=S(result,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries)
            .Select(x=>x.TrimEnd('\r')).Single(x=>x.StartsWith(prefix,StringComparison.Ordinal));
        Need(marker.EndsWith("|PASS",StringComparison.Ordinal) &&
            required.All(x=>marker.Contains(x,StringComparison.Ordinal)),"Bounded evidence "+prefix);
    }
    Check491(481,1,2,"math-rs481-retained-cross-cancellation","MATH-RS481-RETAINED-CROSS-CANCEL|",["|workloads=8|pairs=3|samples=336|","|smallSafe=false|ordinarySafe=false|eligible=false|productionChanged=false|publication=false|PASS"]);
    Check491(483,2,1,"math-rs483-retained-span-parsing","MATH-RS483-RETAINED-SPAN-PARSE|",["|oracleCasesPerBuild=1578|","|decimalSafe=false|eligible=false|productionChanged=false|publication=false|PASS"]);
    Check491(485,1,0,"math-rs485-retained-comparison","MATH-RS485-RETAINED-COMPARE|",["|oracleCasesPerBuild=1089|","|smallSafe=false|ordinarySafe=false|eligible=false|productionChanged=false|publication=false|PASS"]);
    Check491(487,1,0,"math-rs487-retained-binary64-decode","MATH-RS487-RETAINED-DECODE|",["|oracleFinitePerBuild=24564|oracleRefusedPerBuild=6|","|material=true|targetSafe=true|smallSafe=true|subnormalSafe=true|integerSafe=true|eligible=true|productionChanged=false|publication=false|PASS"]);
    Check491(488,1,0,"math-rs488-binary64-forward-qualified","MATH-RS488-FORWARD-QUALIFICATION|",["|finiteCasesPerBuild=20|typedRefusalsPerBuild=9|matrixCasesPerBuild=4|exactMarkerParity=true|","|rebuild=false|productionChanged=false|publication=false|PASS"]);
    Check491(489,1,0,"math-rs489-integrated-decoder-focused","MATH-RS489-INTEGRATED-DECODER|",["|sourceSha256=3833347cd7d2f246a122e1c764ebeb758ec00ce8a0743c4a6a5da343fb0281fe|candidateSourceSha256=3833347cd7d2f246a122e1c764ebeb758ec00ce8a0743c4a6a5da343fb0281fe|","|historicalInputs=294|currentInputs=295|priorDeltas=2|decoderDelta=1|newTestFiles=1|focusedPassed=16|forwardMarkers=30|lockedRestore=true|audit=true|publication=false|PASS"]);
    Check491(490,1,0,"math-rs490-retained-integrated-decoder","MATH-RS490-RETAINED-INTEGRATION|",["|historicalInputs=294|currentInputs=295|priorDeltas=2|decoderDelta=1|newTestFiles=1|binaryCopies=7|focusedPassed=16|forwardMarkers=30|","|oracleSha256=f40bb537178a4981106f32ee259a1f7a3bb83272b1c916aff901a307d03c9b06|rebuild=false|productionChanged=false|publication=false|PASS"]);
    var expected491=AtBaseline(pin491,"docs/planning/backlog.json");
    Need(S(expected491,"plan_version")=="0.1.252","Canonical closure baseline.");
    var chunk491=Canonical(expected491).Single(x=>S(x,"id")=="M12-W02-C01");
    var green491=Canonical(expected491).Single(x=>S(x,"id")=="M12-W02-C01-T1-G");
    var verify491=Canonical(expected491).Single(x=>S(x,"id")=="M12-W02-C01-T1-V");
    Need(S(green491,"status")=="in_progress" && S(verify491,"status")=="planned" &&
        green491["evidence"]!.AsArray().Count==0 && verify491["evidence"]!.AsArray().Count==0,"Canonical GREEN boundary.");
    foreach(var path491 in new[]{"docs/engineering/VerifyM12IntegratedBinary64Decoder.cs","docs/planning/decisions/m12-binary64-decode-verification-rs490.md","docs/planning/decisions/m12-rational-hot-path-green-closure-rs491.md"})
    {
        Need(File.Exists(path491) && !Objects(chunk491,"files").Any(x=>x.GetValue<string>()==path491),"Closure material "+path491);
        chunk491["files"]!.AsArray().Add(JsonValue.Create(path491));
    }
    const string command491="dotnet run --file docs/engineering/VerifyM12IntegratedBinary64Decoder.cs";
    Need(!Objects(chunk491,"commands").Any(x=>x.GetValue<string>()==command491),"New verification command.");
    chunk491["commands"]!.AsArray().Add(JsonValue.Create(command491));
    chunk491["readiness"]="RS490 independently verified the retained RS489 decoder integration. RS491 targets native GREEN completion and Verification readiness, with canonical lifecycle reconciliation pending its durable receipt. Final bounded acceptance and API/Discovery disposition remain separate.";
    chunk491["refinement"]="Retain the cross-cancellation, span-parsing and rational comparison rejections; admit only the qualified exact binary64 decoder. Preserve all 295 integrated inputs, seven binary identities, 16 focused tests and 30 historical forward markers. No benchmark replay, global performance claim, publication or complete API claim.";
    expected491["plan_version"]="0.1.253";
    Exact(expected491,Read("docs/planning/backlog.json"),"Canonical evidence delta only.");
    var native491=AtBaseline(pin491,".aura/workflow/plan/project.json");
    var nodes491=Objects(native491,"milestones").SelectMany(Walk).ToArray();
    var nativeGreen491=nodes491.Single(x=>S(x,"id")=="M12-W02-C01-T1-G");
    var nativeVerify491=nodes491.Single(x=>S(x,"id")=="M12-W02-C01-T1-V");
    Need(S(nativeGreen491,"state")=="in-progress" && S(nativeVerify491,"state")=="not-ready","Native closure baseline.");
    nativeGreen491["state"]="done";
    nativeVerify491["state"]="ready";
    Exact(native491,Read(".aura/workflow/plan/project.json"),"Only GREEN closure and Verification readiness admitted.");
    foreach(var path491 in new[]{"src/projects/dw.quantities/ExactBinaryNumber.cs",
        "tests/projects/dw.quantities.tests/M12Binary64DecodeIntegrationTests.cs",
        "docs/engineering/VerifyM12IntegratedBinary64Decoder.cs","docs/planning/decisions/m12-binary64-decode-verification-rs490.md",
        "docs/discovery/qualification/m8-discovery-manifest.json",
        ".agents/skills/dw-tools-math/references/manifest.json","global.json"})
        Need(AtBaselineText(pin491,path491).Replace("\r\n","\n",StringComparison.Ordinal)==
            File.ReadAllText(path491).Replace("\r\n","\n",StringComparison.Ordinal),"Unchanged authority "+path491);
    Console.WriteLine("MATH-RS491-RATIONAL-GREEN-CLOSURE|rejected=3|integrated=1|retainedReceipts=7|nativeGreen=done|nativeVerification=ready|finalVerification=false|publication=false|PASS");
    return;
}
if (args is ["--m12-binary64-decode-integration"])
{
    const string pin489="94cd1b58af3a6ef57446af03684b3a4e3ff52249";
    const string receipt489=".aura/workflow/reports/RS488/attempt-001.json";
    var report489=Read(receipt489);
    Exact(AtBaseline(pin489,receipt489),report489,"Immutable RS488 receipt.");
    Need(S(report489,"runId")=="RS488" && S(report489,"outcome")=="succeeded" &&
        (int?)report489["attempt"]==1 && S(report489["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report489["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report489["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report489["boundaryViolations"]!.AsArray().Count==0,"RS488 lineage.");
    var result489=Objects(report489,"validations").Single(x=>S(x,"Id")=="math-rs488-binary64-forward-qualified");
    Need((int?)result489["ExitCode"]==0 && S(result489,"StandardOutput").Contains(
        "MATH-RS488-FORWARD-QUALIFICATION|contexts=2|finiteCasesPerBuild=20|typedRefusalsPerBuild=9|matrixCasesPerBuild=4|exactMarkerParity=true|inputs=294|deltas=2|artifacts=17|rebuild=false|productionChanged=false|publication=false|PASS",StringComparison.Ordinal),"Forward qualification.");
    foreach(var evidence489 in new[]{"MATH-RS488-FORWARD|variant=baseline|quantitiesSha256=e61d178fff5996f4d58dbcce1b9933be34729a72c9e164b56ea645814961070d|irSha256=88861dbe16aef8ab4a8a0681d01a2efbb3f6aaace9a2c692ee59c9c6d6c9e362|numericsSha256=5ee722313bc095a3cc24efc0bf18ec134bb7b6d84b106c13d0b85a116b8ebf63|oracleSha256=f40bb537178a4981106f32ee259a1f7a3bb83272b1c916aff901a307d03c9b06|markers=30|finiteCases=20|typedRefusals=9|matrixCases=4|PASS","MATH-RS488-FORWARD|variant=candidate|quantitiesSha256=feaa15f7b39bd5935b08b7ce4c4dd383c16fe7cc4a6ea83a597141b67af17d30|irSha256=88861dbe16aef8ab4a8a0681d01a2efbb3f6aaace9a2c692ee59c9c6d6c9e362|numericsSha256=5ee722313bc095a3cc24efc0bf18ec134bb7b6d84b106c13d0b85a116b8ebf63|oracleSha256=f40bb537178a4981106f32ee259a1f7a3bb83272b1c916aff901a307d03c9b06|markers=30|finiteCases=20|typedRefusals=9|matrixCases=4|PASS"})
        Need(S(result489,"StandardOutput").Contains(evidence489,StringComparison.Ordinal),"Exact forward identity.");
    const string decoder489="src/projects/dw.quantities/ExactBinaryNumber.cs";
    string Normalize489(string value)=>value.Replace("\r\n","\n",StringComparison.Ordinal);
    var driver489=Normalize489(AtBaselineText(pin489,"docs/engineering/ProbeM12Binary64Decode.cs"));
    Need(Normalize489(File.ReadAllText("docs/engineering/ProbeM12Binary64Decode.cs"))==driver489,"Immutable experiment driver.");
    string Method489(string name)
    {
        var parts=driver489.Split("const string "+name+"=\"\"\"\n",StringSplitOptions.None);
        Need(parts.Length==2,"Pinned method declaration.");
        var end=parts[1].IndexOf("\n\"\"\";",StringComparison.Ordinal);
        Need(end>=0,"Pinned method terminator.");
        return parts[1][..end];
    }
    var original489=Normalize489(AtBaselineText(pin489,decoder489));
    var oldMethod489=Method489("originalMethod");
    var newMethod489=Method489("candidateMethod");
    Need(original489.Split(oldMethod489,StringSplitOptions.None).Length==2 &&
        Normalize489(File.ReadAllText(decoder489))==original489.Replace(oldMethod489,newMethod489,StringComparison.Ordinal),
        "Only the qualified decoder method delta is admitted.");
    var expected489=AtBaseline(pin489,"docs/planning/backlog.json");
    Need(S(expected489,"plan_version")=="0.1.251","Canonical baseline.");
    var chunk489=Canonical(expected489).Single(x=>S(x,"id")=="M12-W02-C01");
    Need(File.Exists("docs/engineering/ProbeM12QuantitiesCompatibility.cs") && Objects(chunk489,"files").Count(x=>x.GetValue<string>()=="docs/engineering/ProbeM12QuantitiesCompatibility.cs")==1,"Existing oracle reference.");
    foreach(var path489 in new[]{"docs/planning/decisions/m12-binary64-decode-integration-rs489.md","src/projects/dw.quantities/ExactBinaryNumber.cs","tests/projects/dw.quantities.tests/M12Binary64DecodeIntegrationTests.cs"})
    {
        Need(File.Exists(path489) && !Objects(chunk489,"files").Any(x=>x.GetValue<string>()==path489),"New integration material "+path489);
        chunk489["files"]!.AsArray().Add(JsonValue.Create(path489));
    }
    const string command489="dotnet run --file docs/engineering/ProbeM12QuantitiesCompatibility.cs -- --check-integrated-binary64-decoder";
    Need(!Objects(chunk489,"commands").Any(x=>x.GetValue<string>()==command489),"New integration command.");
    chunk489["commands"]!.AsArray().Add(JsonValue.Create(command489));
    chunk489["readiness"]="RS488 qualified the exact retained decoder candidate against the historical forward-conversion oracle. RS489 integrates only that decoder method, adds focused persistent tests and qualifies the fresh isolated build; GREEN remains in progress.";
    chunk489["refinement"]="Preserve the exact RS486 candidate method and all previous numerical contracts. Reconcile the 294 historical inputs and two earlier admitted deltas with only the decoder source delta and one new test file; require 16 focused tests and all 30 forward-oracle markers on the fresh assembly context. Historical probes retain their pinned checkout scope. No global performance or publication claim.";
    expected489["plan_version"]="0.1.252";
    Exact(expected489,Read("docs/planning/backlog.json"),"Canonical decoder integration scope only.");
    Exact(AtBaseline(pin489,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No lifecycle transition.");
    Console.WriteLine("MATH-RS489-DECODER-INTEGRATION-ADMISSION|nativeGreen=in-progress|decoderDelta=1|newTestFiles=1|publication=false|PASS");
    return;
}
if (args is ["--m12-binary64-decode-forward-qualification"])
{
    const string pin488="f8035b49a9fa0c7ea59149ec10842923d66f6694";
    const string receipt488=".aura/workflow/reports/RS487/attempt-001.json";
    var report488=Read(receipt488);
    Exact(AtBaseline(pin488,receipt488),report488,"Immutable RS487 receipt.");
    Need(S(report488,"runId")=="RS487" && S(report488,"outcome")=="succeeded" &&
        (int?)report488["attempt"]==1 && S(report488["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report488["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report488["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report488["boundaryViolations"]!.AsArray().Count==0,"RS487 lineage.");
    var result488=Objects(report488,"validations").Single(x=>S(x,"Id")=="math-rs487-retained-binary64-decode");
    Need((int?)result488["ExitCode"]==0 && S(result488,"StandardOutput").Contains(
        "MATH-RS487-RETAINED-DECODE|workloads=12|pairs=3|samples=504|inputIdentities=31|binaryIdentities=6|oracleFinitePerBuild=24564|oracleRefusedPerBuild=6|negativeControls=2|material=true|targetSafe=true|smallSafe=true|subnormalSafe=true|integerSafe=true|eligible=true|productionChanged=false|publication=false|PASS",StringComparison.Ordinal),"Verified decoder eligibility.");
    var expected488=AtBaseline(pin488,"docs/planning/backlog.json");
    Need(S(expected488,"plan_version")=="0.1.250","Canonical baseline.");
    var chunk488=Canonical(expected488).Single(x=>S(x,"id")=="M12-W02-C01");
    foreach(var path488 in new[]{"docs/planning/decisions/m12-binary64-decode-forward-qualification-rs488.md","docs/engineering/ProbeM12QuantitiesCompatibility.cs"})
    {
        Need(File.Exists(path488) && !Objects(chunk488,"files").Any(x=>x.GetValue<string>()==path488),"New forward qualification material "+path488);
        chunk488["files"]!.AsArray().Add(JsonValue.Create(path488));
    }
    const string command488="dotnet run --file docs/engineering/ProbeM12QuantitiesCompatibility.cs -- --check-binary64-decode-forward";
    Need(!Objects(chunk488,"commands").Any(x=>x.GetValue<string>()==command488),"New qualification command.");
    chunk488["commands"]!.AsArray().Add(JsonValue.Create(command488));
    chunk488["readiness"]="RS487 independently verified retained decoder eligibility. RS488 qualifies forward scalar and atomic matrix conversion against the exact retained experimental assemblies; production source remains unchanged and GREEN remains in progress.";
    chunk488["refinement"]="Replay the qualified RS462 forward oracle against the exact RS486 baseline and candidate Quantities DLLs with pinned IR and Numerics dependencies. Require all 30 historical markers to match per build, preserving 20 finite scalar cases, nine typed refusals and four matrix controls. No rebuild, production integration or global performance claim.";
    expected488["plan_version"]="0.1.251";
    Exact(expected488,Read("docs/planning/backlog.json"),"Canonical decoder forward qualification scope only.");
    Exact(AtBaseline(pin488,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No lifecycle transition.");
    Console.WriteLine("MATH-RS488-FORWARD-ACTIVATION|nativeGreen=in-progress|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-binary64-decode-eligibility"])
{
    const string pin487="e5955f882094763542189765d32269a0b5fe0021";
    const string receipt487=".aura/workflow/reports/RS486/attempt-001.json";
    var report487=Read(receipt487);
    Exact(AtBaseline(pin487,receipt487),report487,"Immutable RS486 receipt.");
    Need(S(report487,"runId")=="RS486" && S(report487,"outcome")=="succeeded" &&
        (int?)report487["attempt"]==1 && S(report487["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report487["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report487["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report487["boundaryViolations"]!.AsArray().Count==0,"RS486 lineage.");
    var result487=Objects(report487,"validations").Single(x=>S(x,"Id")=="math-rs486-binary64-decode-paired");
    Need((int?)result487["ExitCode"]==0 && S(result487,"StandardOutput").Contains(
        "MATH-RS486-DECODE|workspace=build/artifacts/m12-binary64-decode-c3ea7bff5563|reportSha256=22cedfef52c1329489f459592141955cfac760ef7de3a9aa07981e9b2e38b643|reportBytes=140831|pairs=3|samples=504|oracleFinitePerBuild=24564|oracleRefusedPerBuild=6|material=true|targetSafe=true|smallSafe=true|subnormalSafe=true|integerSafe=true|eligible=true|productionChanged=false|audit=true|publication=false|PASS",StringComparison.Ordinal),"Retained decoder eligibility.");
    var expected487=AtBaseline(pin487,"docs/planning/backlog.json");
    Need(S(expected487,"plan_version")=="0.1.249","Canonical baseline.");
    var chunk487=Canonical(expected487).Single(x=>S(x,"id")=="M12-W02-C01");
    const string existing487="docs/engineering/VerifyM12RetainedBenchmark.cs";
    Need(File.Exists(existing487) && Objects(chunk487,"files").Count(x=>x.GetValue<string>()==existing487)==1,"Existing verifier reference.");
    foreach(var path487 in new[]{"docs/planning/decisions/m12-binary64-decode-eligibility-rs487.md","docs/engineering/m12-binary64-decode-evidence-rs486.json"})
    {
        Need(File.Exists(path487) && !Objects(chunk487,"files").Any(x=>x.GetValue<string>()==path487),"New disposition material "+path487);
        chunk487["files"]!.AsArray().Add(JsonValue.Create(path487));
    }
    const string command487="dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-decode-experiment";
    Need(!Objects(chunk487,"commands").Any(x=>x.GetValue<string>()==command487),"New verification command.");
    chunk487["commands"]!.AsArray().Add(JsonValue.Create(command487));
    chunk487["readiness"]="RS486 completed an eligible isolated exact binary64 decoder experiment. RS487 independently verifies retained measurements, identities and eligibility; production source remains unchanged and GREEN remains in progress.";
    chunk487["refinement"]="Retain the decoder candidate without integration. Next qualify the forward exact-to-binary64 scalar and atomic matrix contracts against the exact candidate Quantities binary, preserving RS462 rounding, error, refusal and budget evidence. No global performance claim.";
    expected487["plan_version"]="0.1.250";
    Exact(expected487,Read("docs/planning/backlog.json"),"Canonical decoder eligibility evidence only.");
    Exact(AtBaseline(pin487,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No lifecycle transition.");
    Console.WriteLine("MATH-RS487-DECODE-DISPOSITION|nativeGreen=in-progress|eligible=true|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-binary64-decode-experiment"])
{
    const string pin486="4de3381c91c393be74d2b7bea0f2d8ccf0ef2ac1";
    const string receipt486=".aura/workflow/reports/RS485/attempt-001.json";
    var report486=Read(receipt486);
    Exact(AtBaseline(pin486,receipt486),report486,"Immutable RS485 receipt.");
    Need(S(report486,"runId")=="RS485" && S(report486,"outcome")=="succeeded" &&
        (int?)report486["attempt"]==1 && S(report486["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report486["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report486["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report486["boundaryViolations"]!.AsArray().Count==0,"RS485 lineage.");
    var result486=Objects(report486,"validations").Single(x=>S(x,"Id")=="math-rs485-retained-comparison");
    Need((int?)result486["ExitCode"]==0 && S(result486,"StandardOutput").Contains(
        "MATH-RS485-RETAINED-COMPARE|workloads=10|pairs=3|samples=420|inputIdentities=31|binaryIdentities=6|oracleCasesPerBuild=1089|negativeControls=2|material=true|smallSafe=false|ordinarySafe=false|eligible=false|productionChanged=false|publication=false|PASS",StringComparison.Ordinal),"Retained comparison rejection.");
    var expected486=AtBaseline(pin486,"docs/planning/backlog.json");
    Need(S(expected486,"plan_version")=="0.1.248","Canonical baseline.");
    var chunk486=Canonical(expected486).Single(x=>S(x,"id")=="M12-W02-C01");
    foreach(var path486 in new[]{"docs/planning/decisions/m12-binary64-decode-experiment-rs486.md","docs/engineering/ProbeM12Binary64Decode.cs","docs/engineering/fixtures/M12Binary64DecodeCorpus.cs"})
    {
        Need(File.Exists(path486) && !Objects(chunk486,"files").Any(x=>x.GetValue<string>()==path486),"New decoder experiment material "+path486);
        chunk486["files"]!.AsArray().Add(JsonValue.Create(path486));
    }
    const string command486="dotnet run --file docs/engineering/ProbeM12Binary64Decode.cs -- --check";
    Need(!Objects(chunk486,"commands").Any(x=>x.GetValue<string>()==command486),"New experiment command.");
    chunk486["commands"]!.AsArray().Add(JsonValue.Create(command486));
    chunk486["readiness"]="RS485 independently verified the rejected comparison candidate. RS486 measures an isolated exact binary64 decoder candidate; production source remains unchanged and GREEN remains in progress.";
    chunk486["refinement"]="Compare isolated builds with eight pinned workloads and four added decoder workloads, 24564 finite cases and six nonfinite refusals per build, and three alternating process pairs. Require material improvement on long dyadic decoding and no unacceptable ordinary decoder regression. Forward rounding and error contracts require separate qualification before integration.";
    expected486["plan_version"]="0.1.249";
    Exact(expected486,Read("docs/planning/backlog.json"),"Canonical experiment evidence only.");
    Exact(AtBaseline(pin486,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No lifecycle transition.");
    Console.WriteLine("MATH-RS486-DECODE-ACTIVATION|nativeGreen=in-progress|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-comparison-rejection"])
{
    const string pin485="c892a1b2369a41864afbb63ad76a10b0f632b190";
    const string receipt485=".aura/workflow/reports/RS484/attempt-001.json";
    var report485=Read(receipt485);
    Exact(AtBaseline(pin485,receipt485),report485,"Immutable RS484 receipt.");
    Need(S(report485,"runId")=="RS484" && S(report485,"outcome")=="succeeded" &&
        (int?)report485["attempt"]==1 && S(report485["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report485["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report485["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report485["boundaryViolations"]!.AsArray().Count==0,"RS484 lineage.");
    var result485=Objects(report485,"validations").Single(x=>S(x,"Id")=="math-rs484-comparison-paired");
    Need((int?)result485["ExitCode"]==0 && S(result485,"StandardOutput").Contains(
        "MATH-RS484-COMPARE|workspace=build/artifacts/m12-rational-compare-b63a73c113f6|reportSha256=49642668e03566efe2796992b4e350e7c4fab98d22d0d9eec0d1aebd78b8dfcc|reportBytes=118515|pairs=3|samples=420|oracleCasesPerBuild=1089|material=true|targetSafe=true|smallSafe=false|ordinarySafe=false|eligible=false|productionChanged=false|audit=true|publication=false|PASS",StringComparison.Ordinal),"Retained comparison rejection.");
    var expected485=AtBaseline(pin485,"docs/planning/backlog.json");
    Need(S(expected485,"plan_version")=="0.1.247","Canonical baseline.");
    var chunk485=Canonical(expected485).Single(x=>S(x,"id")=="M12-W02-C01");
    const string existing485="docs/engineering/VerifyM12RetainedBenchmark.cs";
    Need(File.Exists(existing485) && Objects(chunk485,"files").Count(x=>x.GetValue<string>()==existing485)==1,"Existing verifier reference.");
    foreach(var path485 in new[]{"docs/planning/decisions/m12-comparison-rejection-rs485.md","docs/engineering/m12-comparison-evidence-rs484.json"})
    {
        Need(File.Exists(path485) && !Objects(chunk485,"files").Any(x=>x.GetValue<string>()==path485),"New disposition material "+path485);
        chunk485["files"]!.AsArray().Add(JsonValue.Create(path485));
    }
    const string command485="dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-comparison-experiment";
    Need(!Objects(chunk485,"commands").Any(x=>x.GetValue<string>()==command485),"New verification command.");
    chunk485["commands"]!.AsArray().Add(JsonValue.Create(command485));
    chunk485["readiness"]="RS484 completed a correct but ineligible isolated rational comparison experiment. RS485 independently verifies the retained measurements and rejection; production source remains unchanged and GREEN remains in progress.";
    chunk485["refinement"]="Reject the comparison candidate under the unchanged ordinary comparison safety gates. Next assess conversion hot paths against exact loss and rounding contracts. Any reconsidered comparison candidate requires a distinct bounded protocol.";
    expected485["plan_version"]="0.1.248";
    Exact(expected485,Read("docs/planning/backlog.json"),"Canonical rejection evidence only.");
    Exact(AtBaseline(pin485,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No lifecycle transition.");
    Console.WriteLine("MATH-RS485-COMPARE-DISPOSITION|nativeGreen=in-progress|eligible=false|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-comparison-experiment"])
{
    const string pin484="2449fb4edda1fdb032ca99690c93700065160359";
    const string receipt484=".aura/workflow/reports/RS483/attempt-002.json";
    var report484=Read(receipt484);
    Exact(AtBaseline(pin484,receipt484),report484,"Immutable RS483 receipt.");
    Need(S(report484,"runId")=="RS483" && S(report484,"outcome")=="succeeded" &&
        (int?)report484["attempt"]==2 && S(report484["executor"]!,"toolVersion")=="0.1.82" &&
        (bool?)report484["correctionMode"]==true && (int?)report484["correctionSourceAttempt"]==1 &&
        (int?)report484["priorInvocationFailures"]!["count"]==1 &&
        (int?)report484["priorInvocationFailures"]!["preparationFailureCount"]==0 &&
        (int?)report484["priorInvocationFailures"]!["allocatedAttemptFailureCount"]==1 &&
        (bool?)report484["priorInvocationFailures"]!["firstPassSucceeded"]==false &&
        report484["boundaryViolations"]!.AsArray().Count==0,"RS483 corrected lineage.");
    var result484=Objects(report484,"validations").Single(x=>S(x,"Id")=="math-rs483-retained-span-parsing");
    Need((int?)result484["ExitCode"]==0 && S(result484,"StandardOutput").Contains(
        "MATH-RS483-RETAINED-SPAN-PARSE|workloads=8|pairs=3|samples=336|inputIdentities=31|binaryIdentities=6|oracleCasesPerBuild=1578|negativeControls=2|fractionMaterial=true|mixedMaterial=true|fractionSafe=true|mixedSafe=true|decimalSafe=false|eligible=false|productionChanged=false|publication=false|PASS",StringComparison.Ordinal),"Retained span parsing rejection.");
    var expected484=AtBaseline(pin484,"docs/planning/backlog.json");
    Need(S(expected484,"plan_version")=="0.1.246","Canonical baseline.");
    var chunk484=Canonical(expected484).Single(x=>S(x,"id")=="M12-W02-C01");
    foreach(var path484 in new[]{"docs/planning/decisions/m12-comparison-experiment-rs484.md","docs/engineering/ProbeM12RationalComparison.cs","docs/engineering/fixtures/M12RationalComparisonCorpus.cs"})
    {
        Need(File.Exists(path484) && !Objects(chunk484,"files").Any(x=>x.GetValue<string>()==path484),"New comparison experiment material "+path484);
        chunk484["files"]!.AsArray().Add(JsonValue.Create(path484));
    }
    const string command484="dotnet run --file docs/engineering/ProbeM12RationalComparison.cs -- --check";
    Need(!Objects(chunk484,"commands").Any(x=>x.GetValue<string>()==command484),"New experiment command.");
    chunk484["commands"]!.AsArray().Add(JsonValue.Create(command484));
    chunk484["readiness"]="RS483 independently verified the rejected span parsing candidate. RS484 measures an isolated exact rational comparison candidate; production source remains unchanged and GREEN remains in progress.";
    chunk484["refinement"]="Compare isolated builds with the original eight pinned workloads and two added ordinary comparison workloads, 1089 exact ordered pairs per build, and three alternating process pairs. Require a material gain on the long near-unit target and no allocation or latency regression beyond the declared ordinary comparison gates.";
    expected484["plan_version"]="0.1.247";
    Exact(expected484,Read("docs/planning/backlog.json"),"Canonical experiment evidence only.");
    Exact(AtBaseline(pin484,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No lifecycle transition.");
    Console.WriteLine("MATH-RS484-COMPARE-ACTIVATION|nativeGreen=in-progress|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-span-parsing-rejection"])
{
    const string pin483="25181944464e03288dc5e5bed916acae907c25ce";
    const string receipt483=".aura/workflow/reports/RS482/attempt-001.json";
    var report483=Read(receipt483);
    Exact(AtBaseline(pin483,receipt483),report483,"Immutable RS482 receipt.");
    Need(S(report483,"runId")=="RS482" && S(report483,"outcome")=="succeeded" &&
        (int?)report483["attempt"]==1 && S(report483["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report483["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report483["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report483["boundaryViolations"]!.AsArray().Count==0,"RS482 lineage.");
    var result483=Objects(report483,"validations").Single(x=>S(x,"Id")=="math-rs482-span-parsing-paired");
    Need((int?)result483["ExitCode"]==0 && S(result483,"StandardOutput").Contains(
        "MATH-RS482-SPAN-PARSE|workspace=build/artifacts/m12-rational-span-parse-877bcfed0c4c|reportSha256=7e5c434f7fdf5b8f6e0e1e4e87fb724ccb696ce97352d56cf728a8061934af78|reportBytes=96288|pairs=3|samples=336|oracleCasesPerBuild=1578|fractionMaterial=true|mixedMaterial=true|fractionSafe=true|mixedSafe=true|decimalSafe=false|eligible=false|productionChanged=false|audit=true|publication=false|PASS",StringComparison.Ordinal),"Retained span parsing rejection.");
    var expected483=AtBaseline(pin483,"docs/planning/backlog.json");
    Need(S(expected483,"plan_version")=="0.1.245","Canonical baseline.");
    var chunk483=Canonical(expected483).Single(x=>S(x,"id")=="M12-W02-C01");
    const string existing483="docs/engineering/VerifyM12RetainedBenchmark.cs";
    Need(File.Exists(existing483) && Objects(chunk483,"files").Count(x=>x.GetValue<string>()==existing483)==1,"Existing verifier reference.");
    foreach(var path483 in new[]{"docs/planning/decisions/m12-span-parsing-rejection-rs483.md","docs/engineering/m12-span-parsing-evidence-rs482.json"})
    {
        Need(File.Exists(path483) && !Objects(chunk483,"files").Any(x=>x.GetValue<string>()==path483),"New disposition material "+path483);
        chunk483["files"]!.AsArray().Add(JsonValue.Create(path483));
    }
    const string command483="dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-span-parsing";
    Need(!Objects(chunk483,"commands").Any(x=>x.GetValue<string>()==command483),"New verification command.");
    chunk483["commands"]!.AsArray().Add(JsonValue.Create(command483));
    chunk483["readiness"]="RS482 completed a correct but ineligible isolated span parsing experiment. RS483 independently verifies its retained paired measurements and rejection; production source remains unchanged and GREEN remains in progress.";
    chunk483["refinement"]="Reject the span parsing candidate under the unchanged decimal latency safety gate. Next evaluate an isolated exact comparison candidate with predeclared acceptance, preserving order and budgeted contracts. Parsing reconsideration requires a distinct candidate and protocol.";
    expected483["plan_version"]="0.1.246";
    Exact(expected483,Read("docs/planning/backlog.json"),"Canonical rejection evidence only.");
    Exact(AtBaseline(pin483,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No lifecycle transition.");
    Console.WriteLine("MATH-RS483-SPAN-PARSE-DISPOSITION|nativeGreen=in-progress|eligible=false|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-span-parsing-experiment"])
{
    const string pin482="5fe5eed25820a11c82869324c2bc9c1f6a83d1b4";
    const string receipt482=".aura/workflow/reports/RS481/attempt-001.json";
    var report482=Read(receipt482);
    Exact(AtBaseline(pin482,receipt482),report482,"Immutable RS481 receipt.");
    Need(S(report482,"runId")=="RS481" && S(report482,"outcome")=="succeeded" &&
        (int?)report482["attempt"]==1 && S(report482["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report482["priorInvocationFailures"]!["count"]==2 &&
        (int?)report482["priorInvocationFailures"]!["preparationFailureCount"]==2 &&
        (int?)report482["priorInvocationFailures"]!["allocatedAttemptFailureCount"]==0 &&
        (bool?)report482["priorInvocationFailures"]!["firstPassSucceeded"]==false &&
        report482["boundaryViolations"]!.AsArray().Count==0,"RS481 lineage.");
    var result482=Objects(report482,"validations").Single(x=>S(x,"Id")=="math-rs481-retained-cross-cancellation");
    Need((int?)result482["ExitCode"]==0 && S(result482,"StandardOutput").Contains(
        "MATH-RS481-RETAINED-CROSS-CANCEL|workloads=8|pairs=3|samples=336|inputIdentities=31|binaryIdentities=6|negativeControls=2|material=true|smallSafe=false|ordinarySafe=false|eligible=false|productionChanged=false|publication=false|PASS",StringComparison.Ordinal),"Retained cross-cancellation rejection.");
    var expected482=AtBaseline(pin482,"docs/planning/backlog.json");
    Need(S(expected482,"plan_version")=="0.1.244","Canonical baseline.");
    var chunk482=Canonical(expected482).Single(x=>S(x,"id")=="M12-W02-C01");
    foreach(var path482 in new[]{"docs/planning/decisions/m12-span-parsing-experiment-rs482.md","docs/engineering/ProbeM12RationalSpanParsing.cs","docs/engineering/fixtures/M12RationalSpanParsingCorpus.cs"})
    {
        Need(File.Exists(path482) && !Objects(chunk482,"files").Any(x=>x.GetValue<string>()==path482),"New experiment material "+path482);
        chunk482["files"]!.AsArray().Add(JsonValue.Create(path482));
    }
    const string command482="dotnet run --file docs/engineering/ProbeM12RationalSpanParsing.cs -- --check";
    Need(!Objects(chunk482,"commands").Any(x=>x.GetValue<string>()==command482),"New experiment command.");
    chunk482["commands"]!.AsArray().Add(JsonValue.Create(command482));
    chunk482["readiness"]="RS481 independently verified the rejected multiplication experiment. RS482 qualifies an isolated invariant fraction and mixed-number span parsing candidate; production source remains unchanged and GREEN remains in progress.";
    chunk482["refinement"]="Compare isolated baseline and candidate builds using the pinned RS478 workloads, 1578 exact legacy parser differential cases per build and three alternating process pairs. Require at least 25% median allocation reduction for both parsing targets and no material latency or allocation regression in either target or the two decimal workloads.";
    expected482["plan_version"]="0.1.245";
    Exact(expected482,Read("docs/planning/backlog.json"),"Canonical experiment evidence only.");
    Exact(AtBaseline(pin482,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No lifecycle transition.");
    Console.WriteLine("MATH-RS482-SPAN-PARSE-ACTIVATION|nativeGreen=in-progress|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-cross-cancellation-rejection"])
{
    const string pin481="2b8a9e99ea091b33455107f7b755582caf341ebe";
    const string receipt481=".aura/workflow/reports/RS480/attempt-001.json";
    var report481=Read(receipt481);
    Exact(AtBaseline(pin481,receipt481),report481,"Immutable RS480 receipt.");
    Need(S(report481,"runId")=="RS480" && S(report481,"outcome")=="succeeded" &&
        (int?)report481["attempt"]==1 && S(report481["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report481["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report481["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report481["boundaryViolations"]!.AsArray().Count==0,"RS480 lineage.");
    var result481=Objects(report481,"validations").Single(x=>S(x,"Id")=="math-rs480-cross-cancellation-paired");
    var ledger481=Read("docs/engineering/m12-cross-cancellation-evidence-rs480.json");
    Need((int?)result481["ExitCode"]==0 && S(ledger481,"sourceResultCommit")==pin481 &&
        S(ledger481,"reportSha256")=="b4c6d96db617fae682460254bd0b852173f4f24c8606b301d12ad1c7b1198efa" &&
        (bool?)ledger481["eligible"]==false &&
        S(result481,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r'))
            .Where(x=>x.StartsWith("MATH-RS480-",StringComparison.Ordinal))
            .SequenceEqual(Objects(ledger481,"markers").Select(x=>x.GetValue<string>()),StringComparer.Ordinal),"RS480 durable projection.");
    var expected481=AtBaseline(pin481,"docs/planning/backlog.json");
    Need(S(expected481,"plan_version")=="0.1.243","Canonical baseline.");
    var chunk481=Canonical(expected481).Single(x=>S(x,"id")=="M12-W02-C01");
    const string verifier481="docs/engineering/VerifyM12RetainedBenchmark.cs";
    Need(File.Exists(verifier481) && Objects(chunk481,"files").Count(x=>x.GetValue<string>()==verifier481)==1,"Existing verifier reference.");
    foreach(var path481 in new[]{"docs/planning/decisions/m12-cross-cancellation-rejection-rs481.md","docs/engineering/m12-cross-cancellation-evidence-rs480.json"})
    {
        Need(File.Exists(path481),"Experiment disposition material "+path481);
        chunk481["files"]!.AsArray().Add(JsonValue.Create(path481));
    }
    chunk481["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-cross-cancellation"));
    chunk481["readiness"]="RS480 completed a correct but ineligible isolated multiplication experiment. RS481 independently verifies the paired measurements and records rejection without production change. GREEN remains in progress.";
    chunk481["refinement"]="Reject cross-cancellation under the predeclared ordinary-product latency gates; do not relax thresholds. Next evaluate allocation reduction in invariant fraction and mixed parsing using spans, preserving whitespace, sign and refusal behavior. The already integrated RS343 decimal span optimization is unchanged.";
    expected481["plan_version"]="0.1.244";
    Exact(expected481,Read("docs/planning/backlog.json"),"Canonical evidence only.");
    Exact(AtBaseline(pin481,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No lifecycle transition.");
    Console.WriteLine("MATH-RS481-CROSS-CANCEL-DISPOSITION|nativeGreen=in-progress|eligible=false|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-cross-cancellation-experiment"])
{
    const string pin480="b8faeefa286ad3081f067cd2d07e2477b1f17cba";
    const string receipt480=".aura/workflow/reports/RS479/attempt-001.json";
    var report480=Read(receipt480);
    Exact(AtBaseline(pin480,receipt480),report480,"Immutable RS479 receipt.");
    Need(S(report480,"runId")=="RS479" && S(report480,"outcome")=="succeeded" &&
        (int?)report480["attempt"]==1 && S(report480["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report480["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report480["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report480["boundaryViolations"]!.AsArray().Count==0,"RS479 lineage.");
    var result480=Objects(report480,"validations").Single(x=>S(x,"Id")=="math-rs479-retained-rational-red");
    Need((int?)result480["ExitCode"]==0 && S(result480,"StandardOutput").Contains(
        "MATH-RS479-RETAINED-RED|workloads=8|samples=168|startupSamples=3|negativeControls=2|inputIdentities=31|binaryIdentities=3|replay=false|optimization=false|publication=false|PASS",StringComparison.Ordinal),"Retained RED verification.");
    var expected480=AtBaseline(pin480,"docs/planning/backlog.json");
    Need(S(expected480,"plan_version")=="0.1.242","Canonical baseline.");
    var canonical480=Canonical(expected480).ToArray();
    var chunk480=canonical480.Single(x=>S(x,"id")=="M12-W02-C01");
    var red480=canonical480.Single(x=>S(x,"id")=="M12-W02-C01-T1-R");
    var green480=canonical480.Single(x=>S(x,"id")=="M12-W02-C01-T1-G");
    Need(S(red480,"status")=="in_progress" && S(green480,"status")=="planned" &&
        red480["evidence"]!.AsArray().Count==0 && green480["evidence"]!.AsArray().Count==0,"Canonical lifecycle baseline.");
    red480["status"]="done";
    red480["evidence"]!.AsArray().Add(JsonValue.Create(receipt480));
    green480["status"]="in_progress";
    foreach(var path480 in new[]{"docs/planning/decisions/m12-cross-cancellation-experiment-rs480.md","docs/engineering/ProbeM12RationalCrossCancellation.cs","docs/engineering/fixtures/M12RationalCrossCancellationCorpus.cs"})
    {
        Need(File.Exists(path480),"Experiment material "+path480);
        chunk480["files"]!.AsArray().Add(JsonValue.Create(path480));
    }
    chunk480["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/engineering/ProbeM12RationalCrossCancellation.cs -- --check"));
    chunk480["readiness"]="RS479 closed RED and readied GREEN; RS480 reconciles RED and activates GREEN for a bounded isolated cross-cancellation experiment. Candidate admission depends on measured material gain and ordinary-product non-regression. Production source remains unchanged.";
    chunk480["refinement"]="Compare two isolated builds from the verified RS478 input roster, with only one candidate multiplication method delta, 440 extra exact multiplication cases per build and three alternating measurement pairs. Retain all eight workload observations and accept or reject the candidate using the declared paired rules.";
    expected480["plan_version"]="0.1.243";
    Exact(expected480,Read("docs/planning/backlog.json"),"Canonical RED reconciliation and GREEN activation.");
    var native480=AtBaseline(pin480,".aura/workflow/plan/project.json");
    var nodes480=Objects(native480,"milestones").SelectMany(Walk).ToArray();
    Need(S(nodes480.Single(x=>S(x,"id")=="M12-W02-C01-T1-R"),"state")=="done","Native RED closure.");
    var nativeGreen480=nodes480.Single(x=>S(x,"id")=="M12-W02-C01-T1-G");
    Need(S(nativeGreen480,"state")=="ready","GREEN baseline.");
    nativeGreen480["state"]="in-progress";
    Exact(native480,Read(".aura/workflow/plan/project.json"),"Only GREEN activation.");
    Console.WriteLine("MATH-RS480-CROSS-CANCEL-ACTIVATION|nativeGreen=in-progress|productionChanged=false|publication=false|PASS");
    return;
}
if (args is ["--m12-rational-hot-path-red-closure"])
{
    const string pin479="d40470daa9df75a15d857ea0864e95d2971aab06";
    const string receipt479=".aura/workflow/reports/RS478/attempt-001.json";
    var report479=Read(receipt479);
    Exact(AtBaseline(pin479,receipt479),report479,"Immutable RS478 receipt.");
    Need(S(report479,"runId")=="RS478" && S(report479,"outcome")=="succeeded" &&
        (int?)report479["attempt"]==1 && S(report479["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report479["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report479["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report479["boundaryViolations"]!.AsArray().Count==0,"RS478 lineage.");
    var result479=Objects(report479,"validations").Single(x=>S(x,"Id")=="math-rs478-rational-hot-path-measurements");
    Need((int?)result479["ExitCode"]==0 && (bool?)result479["TimedOut"]==false &&
        (bool?)result479["Cancelled"]==false,"RS478 focused result.");
    var ledger479=Read("docs/engineering/m12-rational-hot-path-evidence-rs478.json");
    Need(S(ledger479,"sourceResultCommit")==pin479 && S(ledger479,"reportSha256")=="2d9ba912d9720a3049a2cee1782802f7be7161e31ed7661a9da7dceaa7675fdc" &&
        (int?)ledger479["samples"]==168 &&
        S(result479,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r'))
            .Where(x=>x.StartsWith("MATH-RS478-",StringComparison.Ordinal))
            .SequenceEqual(Objects(ledger479,"markers").Select(x=>x.GetValue<string>()),StringComparer.Ordinal),"RS478 durable projection.");
    var expected479=AtBaseline(pin479,"docs/planning/backlog.json");
    Need(S(expected479,"plan_version")=="0.1.241","Canonical baseline.");
    var chunk479=Canonical(expected479).Single(x=>S(x,"id")=="M12-W02-C01");
    foreach(var path479 in new[]{"docs/planning/decisions/m12-rational-hot-path-red-closure-rs479.md","docs/engineering/m12-rational-hot-path-evidence-rs478.json","docs/engineering/VerifyM12RetainedBenchmark.cs"})
    {
        Need(File.Exists(path479),"RED closure material "+path479);
        chunk479["files"]!.AsArray().Add(JsonValue.Create(path479));
    }
    chunk479["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-rational-hot-paths"));
    chunk479["readiness"]="RS478 measured the current net11 rational hot paths; RS479 independently verifies the retained reference and targets native RED closure and GREEN readiness. Canonical lifecycle reconciliation awaits delivery. Candidate experiments remain isolated.";
    chunk479["refinement"]="Evaluate cross-cancellation before multiplication only in unbudgeted ExactRational operator *, preserving small-operand behavior and raw-intermediate budgeted operations. Compare isolated baseline/candidate on the same host and workload protocol; admit only a material allocation or latency gain without unacceptable ordinary-case regression. Parsing and other candidate dispositions remain pending.";
    expected479["plan_version"]="0.1.242";
    Exact(expected479,Read("docs/planning/backlog.json"),"Canonical evidence only.");
    var native479=AtBaseline(pin479,".aura/workflow/plan/project.json");
    var nodes479=Objects(native479,"milestones").SelectMany(Walk).ToArray();
    var red479=nodes479.Single(x=>S(x,"id")=="M12-W02-C01-T1-R");
    var green479=nodes479.Single(x=>S(x,"id")=="M12-W02-C01-T1-G");
    Need(S(red479,"state")=="in-progress" && S(green479,"state")=="not-ready","RED closure baseline.");
    red479["state"]="done";
    green479["state"]="ready";
    Exact(native479,Read(".aura/workflow/plan/project.json"),"Only RED closure and GREEN readiness.");
    Console.WriteLine("MATH-RS479-RATIONAL-RED-CLOSURE|nativeRed=done|nativeGreen=ready|optimization=false|publication=false|PASS");
    return;
}
if (args is ["--m12-rational-hot-path-red-baseline"])
{
    const string pin478="d3c0f9c6ceb5677a8664dbb54159941edb5e869b";
    const string receipt478=".aura/workflow/reports/RS477/attempt-001.json";
    var report478=Read(receipt478);
    Exact(AtBaseline(pin478,receipt478),report478,"Immutable RS477 receipt.");
    Need(S(report478,"runId")=="RS477" && S(report478,"outcome")=="succeeded" &&
        (int?)report478["attempt"]==1 && S(report478["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report478["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report478["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report478["boundaryViolations"]!.AsArray().Count==0 &&
        S(report478["preparationValidationEvidence"]!,"mode")=="reused" &&
        Objects(report478["preparationValidationEvidence"]!,"validations").Count(x=>S(x,"id")=="math-rs477-m12-modernization-red-readiness")==1,
        "RS477 readiness lineage.");
    var expected478=AtBaseline(pin478,"docs/planning/backlog.json");
    Need(S(expected478,"plan_version")=="0.1.240","Canonical baseline.");
    var canonical478=Canonical(expected478).ToArray();
    foreach(var id478 in new[]{"M12-W02","M12-W02-C01","M12-W02-C01-T1","M12-W02-C01-T1-R"})
    {
        var node478=canonical478.Single(x=>S(x,"id")==id478);
        Need(S(node478,"status")=="planned" && node478["evidence"]!.AsArray().Count==0,"Canonical activation baseline "+id478);
        node478["status"]="in_progress";
    }
    var chunk478=canonical478.Single(x=>S(x,"id")=="M12-W02-C01");
    foreach(var path478 in new[]{"docs/planning/decisions/m12-rational-hot-path-red-baseline-rs478.md","docs/engineering/m12-rational-hot-paths-protocol-rs478.json","docs/engineering/ProbeM12BenchmarkMeasurements.cs","tools/dw.tools.math.benchmarks/Program.cs"})
    {
        Need(File.Exists(path478),"Baseline material "+path478);
        chunk478["files"]!.AsArray().Add(JsonValue.Create(path478));
    }
    chunk478["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/engineering/ProbeM12BenchmarkMeasurements.cs -- --check-rational-hot-paths"));
    chunk478["readiness"]="M12-W02 and C01 RED activated. RS478 targets a measured current net11 baseline with eight workloads, independent exact and refusal oracles, three process launches and retained raw observations. No production optimization is admitted yet.";
    chunk478["refinement"]="Reuse the M12 benchmark laboratory and RS343 integrated span parsing. Observe small and long rational multiplication, comparison, decimal/fraction/mixed parsing and raw budget refusals; select changes only after durable measured evidence.";
    expected478["plan_version"]="0.1.241";
    Exact(expected478,Read("docs/planning/backlog.json"),"Canonical RED activation only.");
    var native478=AtBaseline(pin478,".aura/workflow/plan/project.json");
    var nodes478=Objects(native478,"milestones").SelectMany(Walk).ToArray();
    foreach(var id478 in new[]{"M12-W02","M12-W02-C01","M12-W02-C01-T1","M12-W02-C01-T1-R"})
    {
        var node478=nodes478.Single(x=>S(x,"id")==id478);
        Need(S(node478,"state")=="ready","Native activation baseline "+id478);
        node478["state"]="in-progress";
    }
    Exact(native478,Read(".aura/workflow/plan/project.json"),"Only native first RED activation.");
    Console.WriteLine("MATH-RS478-RATIONAL-RED-ACTIVATION|nativeRed=in-progress|optimization=false|publication=false|PASS");
    return;
}
if (args is ["--m12-modernization-red-readiness"])
{
    const string pin477="346f9f1ad1cb25e6d3a6d2fcaa5c84eec0282271";
    const string receipt477=".aura/workflow/reports/RS476/attempt-001.json";
    var report477=Read(receipt477);
    Exact(AtBaseline(pin477,receipt477),report477,"Immutable RS476 receipt.");
    Need(S(report477,"runId")=="RS476" && S(report477,"outcome")=="succeeded" &&
        (int?)report477["attempt"]==1 && S(report477["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report477["priorInvocationFailures"]!["count"]==1 &&
        (int?)report477["priorInvocationFailures"]!["preparationFailureCount"]==1 &&
        (int?)report477["priorInvocationFailures"]!["allocatedAttemptFailureCount"]==0 &&
        (bool?)report477["priorInvocationFailures"]!["firstPassSucceeded"]==false &&
        report477["boundaryViolations"]!.AsArray().Count==0 &&
        S(report477["preparationValidationEvidence"]!,"mode")=="reused" &&
        Objects(report477["preparationValidationEvidence"]!,"validations").Count(x=>S(x,"id")=="math-rs476-m12-engineering-baseline-work-package-closure")==1,
        "RS476 corrected closure lineage.");
    var transition477=Objects(report477["progress"]!,"transitions").Single(x=>S(x,"id")=="M12-W01");
    Need(S(transition477,"afterState")=="done" && (bool?)transition477["completed"]==true,"Engineering baseline closure.");
    var expected477=AtBaseline(pin477,"docs/planning/backlog.json");
    Need(S(expected477,"plan_version")=="0.1.239","Canonical baseline.");
    var canonical477=Canonical(expected477).ToArray();
    var work477=canonical477.Single(x=>S(x,"id")=="M12-W01");
    Need(S(work477,"status")=="in_progress" && work477["evidence"]!.AsArray().Count==0,"Canonical work baseline.");
    work477["status"]="done";
    work477["evidence"]!.AsArray().Add(JsonValue.Create(receipt477));
    var chunk477=canonical477.Single(x=>S(x,"id")=="M12-W02-C01");
    Need(S(chunk477,"status")=="planned" && chunk477["files"]!.AsArray().Count==0,"Modernization canonical baseline.");
    chunk477["files"]!.AsArray().Add(JsonValue.Create("docs/planning/decisions/m12-modernization-red-readiness-rs477.md"));
    chunk477["readiness"]="M12-W01 has durable closure. RS477 targets native W02 and C01 RED readiness; canonical W02 lifecycle remains planned until reconciled. Begin with a bounded read-only exact rational and parsing baseline; no production delta is yet admitted.";
    chunk477["refinement"]="Reuse the integrated RS343 span parsing delta rather than reintroducing it. Inspect ExactRational arithmetic, comparison and invariant parsing, and ExactRationalBudget raw-intermediate rules; measure current net11 allocation and timing on fixed small and long operands with independent exact and refusal oracles before selecting a change.";
    expected477["plan_version"]="0.1.240";
    Exact(expected477,Read("docs/planning/backlog.json"),"Canonical reconciliation and readiness only.");
    var native477=AtBaseline(pin477,".aura/workflow/plan/project.json");
    var nodes477=Objects(native477,"milestones").SelectMany(Walk).ToArray();
    Need(S(nodes477.Single(x=>S(x,"id")=="M12-W01"),"state")=="done","Native W01 closed.");
    foreach(var id477 in new[]{"M12-W02","M12-W02-C01","M12-W02-C01-T1","M12-W02-C01-T1-R"})
    {
        var node477=nodes477.Single(x=>S(x,"id")==id477);
        Need(S(node477,"state")=="not-ready","Native readiness baseline "+id477);
        node477["state"]="ready";
    }
    Exact(native477,Read(".aura/workflow/plan/project.json"),"Only native first RED readiness.");
    Need(File.Exists("docs/planning/decisions/m12-modernization-red-readiness-rs477.md"),"Readiness document.");
    Console.WriteLine("MATH-RS477-MODERNIZATION-RED-READINESS|canonicalW01=done|nativeW02=ready|nativeC01Red=ready|optimization=false|publication=false|PASS");
    return;
}
if (args is ["--m12-engineering-baseline-work-package-closure"])
{
    const string pin476="b7cfadf8839f6d4893bab9e35640bd8e0b93e98f";
    foreach(var (run476,phase476,validation476) in new[]{
        ("RS446","M12-W01-C01","math-rs446-m12-inventory-closure"),
        ("RS453","M12-W01-C02","math-rs453-m12-benchmark-verification-closure"),
        ("RS475","M12-W01-C03","math-rs475-m12-compatibility-verification-closure")})
    {
        var path476=".aura/workflow/reports/"+run476+"/attempt-001.json";
        var report476=Read(path476);
        Exact(AtBaseline(pin476,path476),report476,"Immutable closure receipt "+run476);
        Need(S(report476,"runId")==run476 && S(report476,"outcome")=="succeeded" &&
            (int?)report476["attempt"]==1 && S(report476["executor"]!,"toolVersion")=="0.1.82" &&
            (int?)report476["priorInvocationFailures"]!["count"]==0 &&
            (bool?)report476["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
            report476["boundaryViolations"]!.AsArray().Count==0 &&
            S(report476["preparationValidationEvidence"]!,"mode")=="reused" &&
            Objects(report476["preparationValidationEvidence"]!,"validations").Count(x=>S(x,"id")==validation476)==1,
            "Closure lineage "+run476);
        var transition476=Objects(report476["progress"]!,"transitions").Single(x=>S(x,"id")==phase476);
        Need(S(transition476,"afterState")=="done" && (bool?)transition476["completed"]==true,"Phase closure "+phase476);
    }
    var expected476=AtBaseline(pin476,"docs/planning/backlog.json");
    Need(S(expected476,"plan_version")=="0.1.238","Canonical baseline.");
    var canonical476=Canonical(expected476).ToArray();
    var chunk476=canonical476.Single(x=>S(x,"id")=="M12-W01-C03");
    foreach(var id476 in new[]{"M12-W01-C03","M12-W01-C03-T1","M12-W01-C03-T1-V"})
    {
        var node476=canonical476.Single(x=>S(x,"id")==id476);
        Need(S(node476,"status")=="in_progress" && node476["evidence"]!.AsArray().Count==0,"Canonical closure baseline "+id476);
        node476["status"]="done";
        node476["evidence"]!.AsArray().Add(JsonValue.Create(".aura/workflow/reports/RS475/attempt-001.json"));
    }
    chunk476["files"]!.AsArray().Add(JsonValue.Create("docs/planning/decisions/m12-engineering-baseline-work-package-closure-rs476.md"));
    chunk476["readiness"]="RS475 durably completed native C03; canonical C03 lifecycle is reconciled. RS476 targets native M12-W01 closure only; canonical work package closure awaits its durable receipt. M12-W02 modernization remains planned.";
    chunk476["refinement"]="All three M12-W01 phases have durable closure receipts: RS446 inventory, RS453 benchmark and coverage laboratory, and RS475 bounded compatibility verification. No optimization, full API accounting or package publication is claimed.";
    expected476["plan_version"]="0.1.239";
    Exact(expected476,Read("docs/planning/backlog.json"),"Only canonical C03 reconciliation and evidence.");
    var native476=AtBaseline(pin476,".aura/workflow/plan/project.json");
    var nodes476=Objects(native476,"milestones").SelectMany(Walk).ToArray();
    foreach(var id476 in new[]{"M12-W01-C01","M12-W01-C02","M12-W01-C03"})
        Need(S(nodes476.Single(x=>S(x,"id")==id476),"state")=="done","Native phase completion "+id476);
    var work476=nodes476.Single(x=>S(x,"id")=="M12-W01");
    Need(S(work476,"state")=="in-progress","Native work package baseline.");
    work476["state"]="done";
    Exact(native476,Read(".aura/workflow/plan/project.json"),"Only native M12-W01 closure.");
    Need(File.Exists("docs/planning/decisions/m12-engineering-baseline-work-package-closure-rs476.md"),"Closure document.");
    Console.WriteLine("MATH-RS476-ENGINEERING-BASELINE-CLOSURE|phaseReceipts=3|canonicalC03=done|nativeWorkPackage=done|modernization=planned|publication=false|PASS");
    return;
}
if (args is ["--m12-compatibility-verification-closure"])
{
    const string pin475="c0022972639119c5df6c1a760fef3397098fe240";
    foreach(var (run475,id475,marker475) in new[]{
        ("RS471","math-rs471-retained-compatibility-artifacts","MATH-RS471-ARTIFACTS|workspaces=4|identities=16|recordedPassed=329|rebuild=false|publication=false|PASS"),
        ("RS472","math-rs472-exact-replay-fingerprints","MATH-RS472-EXACT-REPLAY|rationalCases=8|irDigests=10|recordedReplayKeys=3|independentReplayValues=3|labelControls=1|surfaceEntriesRecorded=225|keyReconstruction=false|productReplay=false|publication=false|PASS"),
        ("RS473","math-rs473-numerical-budgets","MATH-RS473-NUMERICAL-BUDGETS|streamingErrors=27|linearErrors=51|scalarErrors=20|recordedConversionRefusals=9|recordedMatrixControls=4|recordedStreamingRefusals=8|recordedLinearRefusals=11|recordedThresholdControls=2|boundaryControls=2|productReplay=false|publication=false|PASS"),
        ("RS474","math-rs474-alias-discovery","MATH-RS474-ALIAS-DISCOVERY|legacyTypes=59|addedTypes=4|signatures=6|directForwarders=6|documented=6|agentCallable=4|brokerReady=0|operationalDocs=3|recordedTests=302|completeApi=false|productReplay=false|publication=false|PASS")
    })
    {
        var path475=".aura/workflow/reports/"+run475+"/attempt-001.json";
        var report475=Read(path475);
        Exact(AtBaseline(pin475,path475),report475,"Immutable receipt "+run475);
        Need(S(report475,"runId")==run475 && S(report475,"outcome")=="succeeded" &&
            (int?)report475["attempt"]==1 && S(report475["executor"]!,"toolVersion")=="0.1.82" &&
            (int?)report475["priorInvocationFailures"]!["count"]==0 &&
            (bool?)report475["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
            report475["boundaryViolations"]!.AsArray().Count==0,"Verification lineage "+run475);
        var result475=Objects(report475,"validations").Single(x=>S(x,"Id")==id475);
        Need((int?)result475["ExitCode"]==0 && (bool?)result475["TimedOut"]==false &&
            (bool?)result475["Cancelled"]==false &&
            S(result475,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries)
                .Count(x=>x.TrimEnd('\r')==marker475)==1,"Verification marker "+run475);
    }
    var expected475=AtBaseline(pin475,"docs/planning/backlog.json");
    Need(S(expected475,"plan_version")=="0.1.237","Canonical baseline.");
    var chunk475=Canonical(expected475).Single(x=>S(x,"id")=="M12-W01-C03");
    Need(S(chunk475,"status")=="in_progress" &&
        S(Canonical(expected475).Single(x=>S(x,"id")=="M12-W01-C03-T1-V"),"status")=="in_progress","Canonical lifecycle.");
    chunk475["files"]!.AsArray().Add(JsonValue.Create("docs/planning/decisions/m12-compatibility-verification-closure-rs475.md"));
    chunk475["readiness"]="RS471-RS474 independently verified bounded C03 acceptance. RS475 targets native Verification, task and C03 completion. Canonical closure awaits the durable RS475 receipt. Work package closure, M13 API accounting and M11 distribution remain separate.";
    chunk475["refinement"]="RS471 verified 16 retained file identities and 329 recorded passing outcomes. RS472 independently recomputed eight rational cases and ten IR digests; RS473 checked 98 numerical errors; RS474 verified six direct forwarding bodies, four admitted Discovery capabilities and three operational documents. No full API, ABI, production replay or publication claim.";
    expected475["plan_version"]="0.1.238";
    Exact(expected475,Read("docs/planning/backlog.json"),"Canonical closure evidence delta.");
    var native475=AtBaseline(pin475,".aura/workflow/plan/project.json");
    var nodes475=Objects(native475,"milestones").SelectMany(Walk).ToArray();
    foreach(var id475 in new[]{"M12-W01-C03-T1-V","M12-W01-C03-T1","M12-W01-C03"})
    {
        var node475=nodes475.Single(x=>S(x,"id")==id475);
        Need(S(node475,"state")=="in-progress","Native closure baseline "+id475);
        node475["state"]="done";
    }
    Exact(native475,Read(".aura/workflow/plan/project.json"),"Only bounded C03 closure.");
    foreach(var path475 in new[]{"docs/discovery/qualification/m12-developer-facing-alias-disposition-rs468.json","docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json","docs/discovery/agent-surface-candidates.json","global.json"})
        Exact(AtBaseline(pin475,path475),Read(path475),"Unchanged authority "+path475);
    Need(File.Exists("docs/planning/decisions/m12-compatibility-verification-closure-rs475.md"),"Closure document.");
    Console.WriteLine("MATH-RS475-COMPATIBILITY-CLOSURE|verificationReceipts=4|nativeVerification=done|nativeTask=done|nativePhase=done|canonicalReconciliation=pending|publication=false|PASS");
    return;
}
if (args is ["--m12-alias-discovery-verification"])
{
    const string pin474="12eda72cb868c8c8f31f12a5ca5278cbf5be10c5";
    const string receipt474=".aura/workflow/reports/RS473/attempt-001.json";
    var report474=Read(receipt474);
    Exact(AtBaseline(pin474,receipt474),report474,"RS473 immutable report.");
    Need(S(report474,"runId")=="RS473" && S(report474,"outcome")=="succeeded" &&
        (int?)report474["attempt"]==1 && S(report474["executor"]!,"toolVersion")=="0.1.82" &&
        (bool?)report474["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report474["boundaryViolations"]!.AsArray().Count==0,"RS473 lineage.");
    var result474=Objects(report474,"validations").Single(x=>S(x,"Id")=="math-rs473-numerical-budgets");
    Need((int?)result474["ExitCode"]==0 && S(result474,"StandardOutput").Contains("MATH-RS473-NUMERICAL-BUDGETS|streamingErrors=27|linearErrors=51|scalarErrors=20|recordedConversionRefusals=9|recordedMatrixControls=4|recordedStreamingRefusals=8|recordedLinearRefusals=11|recordedThresholdControls=2|boundaryControls=2|productReplay=false|publication=false|PASS",StringComparison.Ordinal),"Numerical budget receipt.");
    var expected474=AtBaseline(pin474,"docs/planning/backlog.json");
    Need(S(expected474,"plan_version")=="0.1.236","Canonical baseline.");
    var chunk474=Canonical(expected474).Single(x=>S(x,"id")=="M12-W01-C03");
    chunk474["files"]!.AsArray().Add(JsonValue.Create("docs/planning/decisions/m12-alias-discovery-verification-rs474.md"));
    chunk474["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/engineering/VerifyM12RetainedCompatibility.cs -- --check-alias-discovery"));
    chunk474["readiness"]="GREEN done; Verification in progress. RS471-RS473 verified retained artifacts, exact/replay and numerical budgets. RS474 targets retained alias signatures and direct forwarding, admitted Discovery and operational documentation. C03 closure remains pending. No publication.";
    chunk474["refinement"]="RS474 independently inspects the pinned historical and final Scientific binaries for six legacy/alias signatures and six direct forwarding bodies; verifies the six Documented dispositions, four unchanged AgentCallable bindings and three current operational documents.";
    expected474["plan_version"]="0.1.237";
    Exact(expected474,Read("docs/planning/backlog.json"),"Canonical evidence delta.");
    Exact(AtBaseline(pin474,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No lifecycle transition.");
    foreach(var path474 in new[]{"docs/discovery/qualification/m12-developer-facing-alias-disposition-rs468.json","docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json","docs/discovery/agent-surface-candidates.json","global.json"})
        Exact(AtBaseline(pin474,path474),Read(path474),"Unchanged authority "+path474);
    Need(File.Exists("docs/planning/decisions/m12-alias-discovery-verification-rs474.md") && File.Exists("docs/engineering/VerifyM12RetainedCompatibility.cs"),"Verification material.");
    Console.WriteLine("MATH-RS474-ALIAS-DISCOVERY-ACTIVATION|nativeVerification=in-progress|publication=false|PASS");
    return;
}
if (args is ["--m12-numerical-budget-verification"])
{
    const string pin473="5a63be793045b4f85b1236a6764bf7733a852adc";
    const string receipt473=".aura/workflow/reports/RS472/attempt-001.json";
    var report473=Read(receipt473);
    Exact(AtBaseline(pin473,receipt473),report473,"RS472 immutable report.");
    Need(S(report473,"runId")=="RS472" && S(report473,"outcome")=="succeeded" &&
        (int?)report473["attempt"]==1 && S(report473["executor"]!,"toolVersion")=="0.1.82" &&
        (bool?)report473["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report473["boundaryViolations"]!.AsArray().Count==0,"RS472 lineage.");
    var result473=Objects(report473,"validations").Single(x=>S(x,"Id")=="math-rs472-exact-replay-fingerprints");
    Need((int?)result473["ExitCode"]==0 && S(result473,"StandardOutput").Contains("MATH-RS472-EXACT-REPLAY|rationalCases=8|irDigests=10|recordedReplayKeys=3|independentReplayValues=3|labelControls=1|surfaceEntriesRecorded=225|keyReconstruction=false|productReplay=false|publication=false|PASS",StringComparison.Ordinal),"Exact/replay receipt.");
    var expected473=AtBaseline(pin473,"docs/planning/backlog.json");
    Need(S(expected473,"plan_version")=="0.1.235","Canonical baseline.");
    var chunk473=Canonical(expected473).Single(x=>S(x,"id")=="M12-W01-C03");
    chunk473["files"]!.AsArray().Add(JsonValue.Create("docs/planning/decisions/m12-numerical-budget-verification-rs473.md"));
    chunk473["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/engineering/VerifyM12RetainedCompatibility.cs -- --check-numerical-budgets"));
    chunk473["readiness"]="GREEN done; Verification in progress. RS471 verified retained artifacts and RS472 verified bounded exact/replay evidence. RS473 targets independent checks of recorded operation-specific numerical errors and refusals. Alias and Discovery verification remain pending. No publication.";
    chunk473["refinement"]="RS473 checks 27 streaming errors and 51 linear-algebra error bounds using exact integer comparisons, independently checks 20 binary64 conversion errors and nearest-even choices, and reconciles recorded refusal and matrix controls from RS461-RS463.";
    expected473["plan_version"]="0.1.236";
    Exact(expected473,Read("docs/planning/backlog.json"),"Canonical evidence delta.");
    Exact(AtBaseline(pin473,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No lifecycle transition.");
    foreach(var path473 in new[]{"docs/discovery/qualification/m12-developer-facing-alias-disposition-rs468.json","docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json","global.json"})
        Exact(AtBaseline(pin473,path473),Read(path473),"Unchanged authority "+path473);
    Need(File.Exists("docs/planning/decisions/m12-numerical-budget-verification-rs473.md") && File.Exists("docs/engineering/VerifyM12RetainedCompatibility.cs"),"Verification material.");
    Console.WriteLine("MATH-RS473-NUMERICAL-BUDGET-ACTIVATION|nativeVerification=in-progress|publication=false|PASS");
    return;
}
if (args is ["--m12-exact-replay-verification"])
{
    const string pin472="1290e15d9905ab05736e54ee701509db99c041b2";
    const string receipt472=".aura/workflow/reports/RS471/attempt-001.json";
    var report472=Read(receipt472);
    Exact(AtBaseline(pin472,receipt472),report472,"RS471 immutable report.");
    Need(S(report472,"runId")=="RS471" && S(report472,"outcome")=="succeeded" &&
        (int?)report472["attempt"]==1 && S(report472["executor"]!,"toolVersion")=="0.1.82" &&
        (bool?)report472["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report472["boundaryViolations"]!.AsArray().Count==0,"RS471 lineage.");
    var result472=Objects(report472,"validations").Single(x=>S(x,"Id")=="math-rs471-retained-compatibility-artifacts");
    Need((int?)result472["ExitCode"]==0 && S(result472,"StandardOutput").Contains("MATH-RS471-ARTIFACTS|workspaces=4|identities=16|recordedPassed=329|rebuild=false|publication=false|PASS",StringComparison.Ordinal),"Retained artifact receipt.");
    var expected472=AtBaseline(pin472,"docs/planning/backlog.json");
    Need(S(expected472,"plan_version")=="0.1.234","Canonical baseline.");
    var chunk472=Canonical(expected472).Single(x=>S(x,"id")=="M12-W01-C03");
    chunk472["files"]!.AsArray().Add(JsonValue.Create("docs/planning/decisions/m12-exact-replay-verification-rs472.md"));
    chunk472["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/engineering/VerifyM12RetainedCompatibility.cs -- --check-exact-replay"));
    chunk472["readiness"]="GREEN done; Verification in progress. RS471 verified retained artifacts. RS472 targets independent rational and IR reference fingerprints and bounded replay evidence. Numerical budgets, aliases and Discovery verification remain pending. No publication.";
    chunk472["refinement"]="RS471 verified 16 retained artifact identities and 329 recorded passing outcomes. RS472 recomputes the eight-case rational fingerprint and ten IR digests and reconciles three recorded replay keys and independently derived speed values.";
    expected472["plan_version"]="0.1.235";
    Exact(expected472,Read("docs/planning/backlog.json"),"Canonical evidence delta.");
    Exact(AtBaseline(pin472,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No lifecycle transition.");
    foreach(var path472 in new[]{"docs/discovery/qualification/m12-developer-facing-alias-disposition-rs468.json","docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json","global.json"})
        Exact(AtBaseline(pin472,path472),Read(path472),"Unchanged authority "+path472);
    Need(File.Exists("docs/planning/decisions/m12-exact-replay-verification-rs472.md") && File.Exists("docs/engineering/VerifyM12RetainedCompatibility.cs"),"Verification material.");
    Console.WriteLine("MATH-RS472-EXACT-REPLAY-ACTIVATION|nativeVerification=in-progress|publication=false|PASS");
    return;
}
if (args is ["--m12-compatibility-verification-artifacts"])
{
    const string pin471="9002ac4f61b343aab8c05f4517fcae2c083b2daf";
    const string receiptPath471=".aura/workflow/reports/RS470/attempt-001.json";
    var receipt471=Read(receiptPath471);
    Exact(AtBaseline(pin471,receiptPath471),receipt471,"RS470 immutable receipt.");
    Need(S(receipt471,"runId")=="RS470" && S(receipt471,"outcome")=="succeeded" &&
        (int?)receipt471["attempt"]==1 && S(receipt471["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)receipt471["priorInvocationFailures"]!["count"]==0 &&
        (bool?)receipt471["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        receipt471["boundaryViolations"]!.AsArray().Count==0,"RS470 lineage.");
    var old471=AtBaseline(pin471,"docs/planning/backlog.json");
    Need(S(old471,"plan_version")=="0.1.233","Canonical baseline.");
    var chunk471=Canonical(old471).Single(x=>S(x,"id")=="M12-W01-C03");
    var green471=Canonical(old471).Single(x=>S(x,"id")=="M12-W01-C03-T1-G");
    var verify471=Canonical(old471).Single(x=>S(x,"id")=="M12-W01-C03-T1-V");
    Need(S(green471,"status")=="in_progress" && S(verify471,"status")=="planned" &&
        green471["evidence"]!.AsArray().Count==0 && verify471["evidence"]!.AsArray().Count==0,"Canonical reconciliation boundary.");
    green471["status"]="done";
    green471["evidence"]!.AsArray().Add(JsonValue.Create(receiptPath471));
    verify471["status"]="in_progress";
    chunk471["files"]!.AsArray().Add(JsonValue.Create("docs/planning/decisions/m12-compatibility-verification-artifacts-rs471.md"));
    chunk471["files"]!.AsArray().Add(JsonValue.Create("docs/engineering/VerifyM12RetainedCompatibility.cs"));
    chunk471["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/engineering/VerifyM12RetainedCompatibility.cs -- --check"));
    chunk471["readiness"]="GREEN done; Verification in progress. RS471 targets read-only independent verification of four retained build/test workspaces; exact/replay, scoped alias and Discovery acceptance remain to be reconciled. No publication.";
    chunk471["refinement"]="RS470 closed native GREEN and readied Verification. RS471 reconciles the durable GREEN receipt, activates Verification and checks four retained corrected-rational and alias build/test artifact identities and TRX outcomes without rebuilding.";
    old471["plan_version"]="0.1.234";
    Exact(old471,Read("docs/planning/backlog.json"),"Canonical verification activation delta only.");
    var native471=AtBaseline(pin471,".aura/workflow/plan/project.json");
    var nodes471=Objects(native471,"milestones").SelectMany(Walk).ToArray();
    Need(S(nodes471.Single(x=>S(x,"id")=="M12-W01-C03-T1-G"),"state")=="done","Native GREEN baseline.");
    var nativeVerify471=nodes471.Single(x=>S(x,"id")=="M12-W01-C03-T1-V");
    Need(S(nativeVerify471,"state")=="ready","Native Verification baseline.");
    nativeVerify471["state"]="in-progress";
    Exact(native471,Read(".aura/workflow/plan/project.json"),"Only Verification activation admitted.");
    foreach(var path471 in new[]{"docs/discovery/qualification/m12-developer-facing-alias-disposition-rs468.json","docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json","global.json"})
        Exact(AtBaseline(pin471,path471),Read(path471),"Unchanged authority "+path471);
    Need(File.Exists("docs/planning/decisions/m12-compatibility-verification-artifacts-rs471.md") && File.Exists("docs/engineering/VerifyM12RetainedCompatibility.cs"),"Verification material.");
    Console.WriteLine("MATH-RS471-VERIFICATION-ACTIVATION|nativeGreen=done|nativeVerification=in-progress|publication=false|PASS");
    return;
}
if (args is ["--m12-compatibility-green-closure"])
{
    const string pin470="19cfd5e191ab167bab1e9fe42915621e9f49ee09";
    JsonObject Receipt470(int number,int attempt)
    {
        string run="RS"+number.ToString(System.Globalization.CultureInfo.InvariantCulture);
        string path=".aura/workflow/reports/"+run+"/attempt-"+attempt.ToString("D3",System.Globalization.CultureInfo.InvariantCulture)+".json";
        var report=Read(path);
        Exact(AtBaseline(pin470,path),report,"Immutable receipt "+run);
        var proof=Read(".workflow/runs/"+run+"/preparation-proof.json");
        Need(S(report,"runId")==run && S(report,"outcome")=="succeeded" &&
            (int?)report["attempt"]==attempt && S(report["executor"]!,"toolVersion")=="0.1.82" &&
            (int?)report["priorInvocationFailures"]!["count"]==(attempt==2?1:0) &&
            (bool?)report["priorInvocationFailures"]!["firstPassSucceeded"]==(attempt==1) &&
            report["boundaryViolations"]!.AsArray().Count==0 &&
            (bool?)proof["payloadCompiled"]==true && (int?)proof["rehearsedValidationCount"]==(number==468?15:10),
            "Receipt lineage "+run);
        return report;
    }
    void CheckFocused470(int number,int attempt,string id,string prefix,string[] required)
    {
        var report=Receipt470(number,attempt);
        var result=Objects(report,"validations").Single(x=>S(x,"Id")==id);
        Need((int?)result["ExitCode"]==0 && (bool?)result["TimedOut"]==false &&
            (bool?)result["Cancelled"]==false,"Focused success "+id);
        var marker=S(result,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries)
            .Select(x=>x.TrimEnd('\r')).Single(x=>x.StartsWith(prefix,StringComparison.Ordinal));
        Need(marker.EndsWith("|PASS",StringComparison.Ordinal) &&
            required.All(x=>marker.Contains(x,StringComparison.Ordinal)),"Bounded evidence "+prefix);
    }
    CheckFocused470(456,2,"math-rs456-multiply-budget-focused","MATH-RS456-MULTIPLY-GREEN|",["|passed=12|","|generatedCases=7776|","|lockedRestore=true|audit=true|publication=false|PASS"]);
    CheckFocused470(457,1,"math-rs457-add-budget-focused","MATH-RS457-ADD-OBSERVATION|",["|gaps=2|","|addPositive=3|","|addRefusals=4|","|publication=false|PASS"]);
    CheckFocused470(458,1,"math-rs458-add-budget-focused","MATH-RS458-ADD-GREEN|",["|passed=15|","|addCases=7776|multiplyCases=7776|","|lockedRestore=true|audit=true|publication=false|PASS"]);
    CheckFocused470(459,1,"math-rs459-quantities-compatibility-focused","MATH-RS459-QUANTITIES-SURFACE|",["|types=19|entries=225|","|differences=0|completeApi=false|PASS"]);
    CheckFocused470(459,1,"math-rs459-quantities-compatibility-focused","MATH-RS459-EXACT-REPLAY|",["|cases=8|","|oracle=true|","|publication=false|PASS"]);
    CheckFocused470(460,1,"math-rs460-ir-replay-compatibility-focused","MATH-RS460-IR-REPLAY|",["|contexts=2|irFixtures=5|irRefusals=3|replayKeys=3|cacheHit=true|","|differences=0|","|publication=false|PASS"]);
    CheckFocused470(461,1,"math-rs461-streaming-budget-focused","MATH-RS461-STREAMING-BUDGET|",["|sequences=9|","|errorChecks=27|checkpointComparisons=9|addRefusals=6|constructorRefusals=2|","|publication=false|PASS"]);
    CheckFocused470(462,1,"math-rs462-binary64-conversion-budget-focused","MATH-RS462-BINARY64-BUDGET|",["|finiteCases=20|typedRefusals=9|matrixCases=4|","|publication=false|PASS"]);
    CheckFocused470(463,1,"math-rs463-linear-algebra-budget-focused","MATH-RS463-LINEAR-BUDGET|",["|solveCases=6|luCases=6|qrCases=6|spectrumCases=3|typedRefusals=8|exceptionRefusals=3|thresholdControls=2|","|publication=false|PASS"]);
    CheckFocused470(465,1,"math-rs465-financial-naming-focused","MATH-RS465-FINANCIAL-NAMING|",["|legacyTypes=2|methods=4|constants=10|candidateNamesAbsent=2|successes=4|refusals=4|cancellations=4|","|publication=false|PASS"]);
    CheckFocused470(466,1,"math-rs466-financial-aliases-focused","MATH-RS466-FINANCIAL-ALIASES|",["|oldPublicTypes=59|addedTypes=2|addedMethods=4|legacyTests=156|aliasTests=4|passed=160|","|lockedRestore=true|audit=true|publication=false|PASS"]);
    CheckFocused470(467,1,"math-rs467-scientific-aggregate-aliases-focused","MATH-RS467-SCIENTIFIC-AGGREGATE-ALIASES|",["|oldPublicTypes=61|addedTypes=2|addedMethods=2|legacyAggregateTests=134|retainedFinancialAliasTests=4|aggregateAliasTests=4|passed=142|","|lockedRestore=true|audit=true|publication=false|PASS"]);
    foreach(var (number,id) in new[]{(464,"math-rs464-m12-numerical-budget-vocabulary"),
        (468,"math-rs468-m12-alias-discovery-boundary"),(469,"math-rs469-m12-current-operational-documentation")})
    {
        var report=Receipt470(number,1);
        var preparation=report["preparationValidationEvidence"]!;
        Need(S(preparation,"mode")=="reused" && report["validations"]!.AsArray().Count==0 &&
            Objects(preparation,"validations").Any(x=>S(x,"id")==id && S(x,"classification")=="structural"),
            "Structural evidence "+id);
    }
    var oldBacklog470=AtBaseline(pin470,"docs/planning/backlog.json");
    Need(S(oldBacklog470,"plan_version")=="0.1.232","RS469 canonical pin.");
    var chunk470=Canonical(oldBacklog470).Single(x=>S(x,"id")=="M12-W01-C03");
    var green470=Canonical(oldBacklog470).Single(x=>S(x,"id")=="M12-W01-C03-T1-G");
    var verify470=Canonical(oldBacklog470).Single(x=>S(x,"id")=="M12-W01-C03-T1-V");
    Need(S(green470,"status")=="in_progress" && S(verify470,"status")=="planned" &&
        green470["evidence"]!.AsArray().Count==0 && verify470["evidence"]!.AsArray().Count==0,"Canonical GREEN boundary.");
    const string document470="docs/planning/decisions/m12-compatibility-green-closure-rs470.md";
    Need(File.Exists(document470) && !Objects(chunk470,"files").Any(x=>x.GetValue<string>()==document470),"Closure material.");
    chunk470["files"]!.AsArray().Add(JsonValue.Create(document470));
    chunk470["readiness"]="GREEN evidence delivered by RS456 through RS469. RS470 targets native GREEN completion and Verification readiness; canonical lifecycle reconciliation awaits its durable receipt. Independent retained-artifact and bounded acceptance verification remain pending; no publication.";
    chunk470["refinement"]="RS456 corrected Multiply and RS458 qualified Add with 7776 independent comparisons each. RS459-RS469 qualified bounded compatibility, numerical budgets, six forwarding methods, unchanged admitted Discovery and three current operational documents. RS470 consolidates their durable evidence without replay or wider certification.";
    oldBacklog470["plan_version"]="0.1.233";
    Exact(oldBacklog470,Read("docs/planning/backlog.json"),"Canonical evidence delta only.");
    var native470=AtBaseline(pin470,".aura/workflow/plan/project.json");
    var nodes470=Objects(native470,"milestones").SelectMany(Walk).ToArray();
    var nativeGreen470=nodes470.Single(x=>S(x,"id")=="M12-W01-C03-T1-G");
    var nativeVerify470=nodes470.Single(x=>S(x,"id")=="M12-W01-C03-T1-V");
    Need(S(nativeGreen470,"state")=="in-progress" && S(nativeVerify470,"state")=="not-ready","Native closure baseline.");
    nativeGreen470["state"]="done";
    nativeVerify470["state"]="ready";
    Exact(native470,Read(".aura/workflow/plan/project.json"),"Only GREEN closure and Verification readiness admitted.");
    foreach(var path470 in new[]{"docs/discovery/qualification/m12-developer-facing-alias-disposition-rs468.json","docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json","global.json"})
        Exact(AtBaseline(pin470,path470),Read(path470),"Unchanged authority "+path470);
    Console.WriteLine("MATH-RS470-COMPATIBILITY-GREEN-CLOSURE|focusedMarkers=12|structuralReceipts=3|nativeGreen=done|nativeVerification=ready|independentVerification=false|publication=false|PASS");
    return;
}
if (args is ["--m12-current-operational-documentation"])
{
    const string pin469="1e384a784012fd06a19602c9e2317a9a3d728324";
    const string reportPath469=".aura/workflow/reports/RS468/attempt-001.json";
    var report469=Read(reportPath469);
    var proof469=Read(".workflow/runs/RS468/preparation-proof.json");
    Need(S(report469,"runId")=="RS468" && S(report469,"outcome")=="succeeded" &&
        (int?)report469["attempt"]==1 && S(report469["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report469["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report469["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report469["boundaryViolations"]!.AsArray().Count==0 &&
        report469["progress"]!["transitions"]!.AsArray().Count==0 &&
        (bool?)proof469["payloadCompiled"]==true && (int?)proof469["rehearsedValidationCount"]==15,"RS468 lineage.");
    Exact(AtBaseline(pin469,reportPath469),report469,"RS468 immutable report.");
    var rehearsed469=Objects(report469["preparationValidationEvidence"]!,"validations").ToArray();
    Need(S(report469["preparationValidationEvidence"]!,"mode")=="reused" &&
        rehearsed469.Length==15 && rehearsed469.All(x=>S(x,"classification")=="structural") &&
        report469["validations"]!.AsArray().Count==0,"RS468 structural preparation evidence.");
    string[] discoveryChecks469=["math-rs468-m12-alias-discovery-boundary","math-rs468-manifest-check","math-rs468-bundled-manifest","math-rs468-strict-binding","math-rs468-bundle-consistency","math-rs468-navigation"];
    Need(discoveryChecks469.All(id=>rehearsed469.Count(x=>S(x,"id")==id)==1),"RS468 Discovery checks.");
    foreach(var path469 in new[]{"docs/discovery/qualification/m12-developer-facing-alias-disposition-rs468.json","docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json","docs/discovery/agent-surface-candidates.json","global.json"})
        Exact(AtBaseline(pin469,path469),Read(path469),"Unchanged authority: "+path469);
    var sdk469=Read("global.json")["sdk"]!;
    Need(S(sdk469,"version")=="11.0.100" && S(sdk469,"rollForward")=="disable" &&
        (bool?)sdk469["allowPrerelease"]==false,"Current SDK policy.");
    var props469=System.Xml.Linq.XDocument.Load("Directory.Build.props");
    foreach(var (name469,value469) in new[]{("TargetFramework","net11.0"),("LangVersion","15.0"),("Nullable","enable"),("TreatWarningsAsErrors","true"),("EnableNETAnalyzers","true"),("Deterministic","true")})
        Need(props469.Descendants(name469).Single().Value==value469,"Current project policy: "+name469);
    var readme469=File.ReadAllText("README.md");
    var guide469=File.ReadAllText("docs/distribution/current-local-consumption.md");
    var checklist469=File.ReadAllText("docs/engineering/dotnet-authoring-checklist.md");
    const string auditedRestore469="dotnet restore dw.tools.math.slnx --locked-mode -p:NuGetAudit=true -p:NuGetAuditMode=all";
    foreach(var content469 in new[]{readme469,guide469})
        Need(content469.Contains("11.0.100",StringComparison.Ordinal) &&
            content469.Contains("net11.0",StringComparison.Ordinal) &&
            content469.Contains("C# 15",StringComparison.Ordinal) &&
            content469.Contains("dwf run next",StringComparison.Ordinal) &&
            content469.Contains("dotnet --version",StringComparison.Ordinal) &&
            content469.Contains(auditedRestore469,StringComparison.Ordinal) &&
            content469.Contains("10.0.402",StringComparison.Ordinal),"Operational recipe and historical evidence.");
    Need(readme469.Contains("At that checkpoint, `global.json` requested `10.0.401` with `latestPatch`",StringComparison.Ordinal) &&
        !readme469.Contains("Use the repository's **existing** .NET 10 SDK policy",StringComparison.Ordinal) &&
        guide469.Contains("historical evidence only, not an instruction for current candidate promotion or qualification",StringComparison.Ordinal) &&
        guide469.Contains("RS127 freshly packed and SHA/nuspec/net10-inspected",StringComparison.Ordinal) &&
        !guide469.Contains("and .NET 10 installed:",StringComparison.Ordinal) &&
        checklist469.Contains("Planning uses executable .NET 11 C#",StringComparison.Ordinal) &&
        checklist469.Contains("SDK 11.0.100",StringComparison.Ordinal) &&
        checklist469.Contains("net11.0",StringComparison.Ordinal) &&
        checklist469.Contains("C# 15",StringComparison.Ordinal) &&
        checklist469.Contains("locked audited package restore remains mandatory",StringComparison.Ordinal) &&
        checklist469.Contains("historical M0-W01-C01 checkpoint",StringComparison.Ordinal),"Current versus historical documentation.");
    var expected469=AtBaseline(pin469,"docs/planning/backlog.json");
    Need(S(expected469,"plan_version")=="0.1.231","RS469 baseline version.");
    var chunk469=Objects(expected469,"chunks").Single(x=>S(x,"id")=="M12-W01-C03");
    foreach(var path469 in new[]{"docs/distribution/current-local-consumption.md","docs/engineering/dotnet-authoring-checklist.md","docs/planning/decisions/m12-current-operational-documentation-rs469.md"})
    {
        Need(!Objects(chunk469,"files").Any(x=>x.GetValue<string>()==path469) && File.Exists(path469),"RS469 material.");
        chunk469["files"]!.AsArray().Add(JsonValue.Create(path469));
    }
    chunk469["readiness"]="GREEN in progress; RS468 scoped alias Discovery classification and unchanged admitted boundary qualified. RS469 targets current .NET 11 operational documentation; independent C03 verification remains pending; no publication.";
    chunk469["refinement"]="RS468 first-pass qualified six Documented forwarding methods and the four unchanged admitted Discovery capabilities with 15 structural checks. RS469 corrects three current operational documents while retaining historical .NET 10 evidence, distinguishes audited current restores and the ordinary DWF loop, and checks the live SDK and project policy.";
    expected469["plan_version"]="0.1.232";
    Exact(expected469,Read("docs/planning/backlog.json"),"RS469 canonical reconciliation.");
    Exact(AtBaseline(pin469,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No native lifecycle transition.");
    Console.WriteLine("MATH-RS469-OPERATIONAL-DOCS|documents=3|sdk=11.0.100|tfm=net11.0|language=15.0|audit=true|historicalEvidence=preserved|GREEN=in-progress|PASS");
    return;
}
if (args is ["--m12-alias-discovery-boundary"])
{
    const string pin468="58f6c15e8af57946f3f6b24247443333dae33c7f";
    const string reportPath468=".aura/workflow/reports/RS467/attempt-001.json";
    var report468=Read(reportPath468);
    var proof468=Read(".workflow/runs/RS467/preparation-proof.json");
    Need(S(report468,"runId")=="RS467" && S(report468,"outcome")=="succeeded" &&
        (int?)report468["attempt"]==1 && S(report468["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report468["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report468["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report468["boundaryViolations"]!.AsArray().Count==0 &&
        report468["progress"]!["transitions"]!.AsArray().Count==0 &&
        (bool?)proof468["payloadCompiled"]==true && (int?)proof468["rehearsedValidationCount"]==10,"RS467 lineage.");
    Exact(AtBaseline(pin468,reportPath468),report468,"RS467 immutable report.");
    var focused468=Objects(report468,"validations").Single(x=>S(x,"Id")=="math-rs467-scientific-aggregate-aliases-focused");
    Need((int?)focused468["ExitCode"]==0 && (bool?)focused468["TimedOut"]==false &&
        (bool?)focused468["Cancelled"]==false,"RS467 focused success.");
    var markers468=S(focused468,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries)
        .Select(x=>x.TrimEnd('\r')).Where(x=>x.StartsWith("MATH-RS467-",StringComparison.Ordinal)).ToArray();
    var ledger468=Read("docs/engineering/m12-scientific-aggregate-alias-evidence-rs467.json");
    Need(S(ledger468,"sourceResultCommit")==pin468 && S(ledger468,"reportPath")==reportPath468 &&
        S(ledger468,"validationId")=="math-rs467-scientific-aggregate-aliases-focused" &&
        S(ledger468,"executor")=="0.1.82" && (int?)ledger468["attempt"]==1 && (bool?)ledger468["firstPass"]==true &&
        markers468.Length==1 && markers468.SequenceEqual(Objects(ledger468,"markers").Select(x=>x.GetValue<string>()),StringComparer.Ordinal) &&
        markers468[0].EndsWith("|lockedRestore=true|audit=true|publication=false|PASS",StringComparison.Ordinal),"RS467 exact ledger.");
    var fields468=markers468[0].Split('|').Skip(1).SkipLast(1).Select(x=>x.Split('=',2))
        .ToDictionary(x=>x[0],x=>x[1],StringComparer.Ordinal);
    foreach(var key468 in new[]{"workspace","dllSha256","testDllSha256","trxSha256"})
        Need(fields468[key468]==S(ledger468,key468),"RS467 artifact identity "+key468);
    foreach(var (key468,value468) in new[]{("oldPublicTypes",61),("addedTypes",2),("addedMethods",2),("legacyAggregateTests",134),("retainedFinancialAliasTests",4),("aggregateAliasTests",4),("passed",142)})
        Need((int?)ledger468[key468]==value468 && fields468[key468]==value468.ToString(System.Globalization.CultureInfo.InvariantCulture),"RS467 count "+key468);
    Need((bool?)ledger468["publication"]==false,"No publication.");
    var classified468=Read("docs/discovery/qualification/m12-developer-facing-alias-disposition-rs468.json");
    var entries468=Objects(classified468,"entries").ToArray();
    var expectedEntries468=new[]{
        ("Dw.Tools.Math.Scientific.BoundedFinancialMath64","Discount","Dw.Tools.Math.Scientific.M6W02C04Contract","RS466"),
        ("Dw.Tools.Math.Scientific.BoundedFinancialMath64","SolveIrr","Dw.Tools.Math.Scientific.M6W02C04Contract","RS466"),
        ("Dw.Tools.Math.Scientific.BoundedDatedFinancialMath64","DiscountDated","Dw.Tools.Math.Scientific.M6W02C04Boundary64","RS466"),
        ("Dw.Tools.Math.Scientific.BoundedDatedFinancialMath64","SolveDatedIrr","Dw.Tools.Math.Scientific.M6W02C04Boundary64","RS466"),
        ("Dw.Tools.Math.Scientific.BoundedScientificAggregate64","Evaluate","Dw.Tools.Math.Scientific.M6W02C03Contract","RS467"),
        ("Dw.Tools.Math.Scientific.BoundedScientificBoundaryAggregate64","Evaluate","Dw.Tools.Math.Scientific.M6W02C03BoundaryAggregate64","RS467")
    };
    Need((int?)classified468["schemaVersion"]==1 && S(classified468,"kind")=="scoped-developer-facing-alias-disposition" &&
        S(classified468,"sourceResultCommit")==pin468 && entries468.Length==6 &&
        (int?)classified468["addedAgentCallable"]==0 && (int?)classified468["addedBrokerReady"]==0 &&
        (bool?)classified468["completeApiAccounting"]==false && (bool?)classified468["publication"]==false,"Scoped disposition.");
    foreach(var (type468,member468,legacy468,run468) in expectedEntries468)
    {
        var entry468=entries468.Single(x=>S(x,"type")==type468 && S(x,"member")==member468);
        Need(S(entry468,"legacyType")==legacy468 && S(entry468,"legacyMember")==member468 &&
            S(entry468,"sourceRun")==run468 && S(entry468,"exposure")=="Documented" &&
            (bool?)entry468["agentCallable"]==false && (bool?)entry468["brokerReady"]==false,"Alias exposure.");
    }
    string[] ids468=["math.quantity.exact-pipeline.evaluate","math.replay.try-evaluate","math.ir.canonical.encode","math.ir.hash.semantic"];
    Need(Objects(classified468,"admittedCapabilityIds").Select(x=>x.GetValue<string>()).SequenceEqual(ids468,StringComparer.Ordinal),"Disposition admitted IDs.");
    foreach(var path468 in new[]{"docs/discovery/qualification/m8-discovery-manifest.json",".agents/skills/dw-tools-math/references/manifest.json","docs/discovery/agent-surface-candidates.json"})
        Exact(AtBaseline(pin468,path468),Read(path468),"Existing Discovery authority unchanged.");
    var manifest468=Read(".agents/skills/dw-tools-math/references/manifest.json");
    var caps468=Objects(manifest468,"capabilities").ToArray();
    Need(caps468.Select(x=>S(x,"capabilityId")).ToHashSet(StringComparer.Ordinal).SetEquals(ids468) &&
        caps468.Length==4 && caps468.All(x=>S(x,"exposure")=="AgentCallable" &&
        !S(x["binding"]!,"type").StartsWith("Dw.Tools.Math.Scientific.",StringComparison.Ordinal) &&
        x["legacyIds"]!.AsArray().Count==0) && manifest468["brokerCandidateIds"]!.AsArray().Count==0,"Existing selected boundary.");
    var expected468=AtBaseline(pin468,"docs/planning/backlog.json");
    Need(S(expected468,"plan_version")=="0.1.230","RS468 baseline version.");
    var chunk468=Objects(expected468,"chunks").Single(x=>S(x,"id")=="M12-W01-C03");
    foreach(var path468 in new[]{"docs/planning/decisions/m12-alias-discovery-boundary-rs468.md","docs/engineering/m12-scientific-aggregate-alias-evidence-rs467.json","docs/discovery/qualification/m12-developer-facing-alias-disposition-rs468.json"})
    {
        Need(!Objects(chunk468,"files").Any(x=>x.GetValue<string>()==path468) && File.Exists(path468),"RS468 material.");
        chunk468["files"]!.AsArray().Add(JsonValue.Create(path468));
    }
    chunk468["readiness"]="GREEN in progress; RS467 scientific aggregate aliases qualified and reconciled. RS468 classifies all six new forwarding methods as developer-facing and checks the existing admitted Discovery boundary; current operational documentation remains pending; no publication.";
    chunk468["refinement"]="RS467 first-pass preserved 61 prior public types and qualified two aggregate forwarding methods with 142 tests. RS468 reconciles the exact report and records six Documented methods without changing the four admitted capabilities or adding AgentCallable or BrokerReady exposure.";
    expected468["plan_version"]="0.1.231";
    Exact(expected468,Read("docs/planning/backlog.json"),"RS468 canonical reconciliation.");
    Exact(AtBaseline(pin468,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No native lifecycle transition.");
    Console.WriteLine("MATH-RS468-ALIAS-DISCOVERY|documented=6|selected=4|newAgentCallable=0|brokerReady=0|GREEN=in-progress|PASS");
    return;
}
if (args is ["--m12-scientific-aggregate-aliases"])
{
    const string pin467="212be84c2e6dc80073bcf256715c2026d345e284";
    const string reportPath467=".aura/workflow/reports/RS466/attempt-001.json";
    var report467=Read(reportPath467);
    var proof467=Read(".workflow/runs/RS466/preparation-proof.json");
    Need(S(report467,"runId")=="RS466" && S(report467,"outcome")=="succeeded" &&
        (int?)report467["attempt"]==1 && S(report467["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report467["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report467["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report467["boundaryViolations"]!.AsArray().Count==0 &&
        report467["progress"]!["transitions"]!.AsArray().Count==0 &&
        (bool?)proof467["payloadCompiled"]==true && (int?)proof467["rehearsedValidationCount"]==10,"RS466 lineage.");
    Exact(AtBaseline(pin467,reportPath467),report467,"RS466 immutable report.");
    var focused467=Objects(report467,"validations").Single(x=>S(x,"Id")=="math-rs466-financial-aliases-focused");
    Need((int?)focused467["ExitCode"]==0 && (bool?)focused467["TimedOut"]==false &&
        (bool?)focused467["Cancelled"]==false,"RS466 focused success.");
    var markers467=S(focused467,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries)
        .Select(x=>x.TrimEnd('\r')).Where(x=>x.StartsWith("MATH-RS466-",StringComparison.Ordinal)).ToArray();
    var ledger467=Read("docs/engineering/m12-financial-alias-evidence-rs466.json");
    Need(S(ledger467,"sourceResultCommit")==pin467 && S(ledger467,"reportPath")==reportPath467 &&
        S(ledger467,"validationId")=="math-rs466-financial-aliases-focused" &&
        S(ledger467,"executor")=="0.1.82" && (int?)ledger467["attempt"]==1 && (bool?)ledger467["firstPass"]==true &&
        markers467.Length==1 && markers467.SequenceEqual(Objects(ledger467,"markers").Select(x=>x.GetValue<string>()),StringComparer.Ordinal) &&
        markers467[0].EndsWith("|lockedRestore=true|audit=true|publication=false|PASS",StringComparison.Ordinal) &&
        (int?)ledger467["oldPublicTypes"]==59 && (int?)ledger467["addedTypes"]==2 && (int?)ledger467["addedMethods"]==4 &&
        (int?)ledger467["legacyTests"]==156 && (int?)ledger467["aliasTests"]==4 && (int?)ledger467["passed"]==160 &&
        (bool?)ledger467["publication"]==false,"RS466 exact ledger.");
    var fields467=markers467[0].Split('|').Skip(1).SkipLast(1).Select(x=>x.Split('=',2))
        .ToDictionary(x=>x[0],x=>x[1],StringComparer.Ordinal);
    foreach(var key467 in new[]{"workspace","dllSha256","testDllSha256","trxSha256"})
        Need(fields467[key467]==S(ledger467,key467),"RS466 artifact identity "+key467);
    foreach(var (path467,key467) in new[]{
        ("src/projects/dw.tools.math.scientific/BoundedFinancialMath64.cs","sourceSha256"),
        ("tests/projects/dw.tools.math.scientific.tests/BoundedFinancialMath64AliasTests.cs","testSourceSha256")})
    {
        var operation467=Objects(report467["payloadObservation"]!,"Operations").Single(x=>S(x,"Path")==path467 && S(x,"Operation")=="replace-from-staged");
        Need(S(operation467,"AfterSha256")==S(ledger467,key467),"RS466 added source identity.");
    }
    var expected467=AtBaseline(pin467,"docs/planning/backlog.json");
    Need(S(expected467,"plan_version")=="0.1.229","RS467 baseline version.");
    var chunk467=Objects(expected467,"chunks").Single(x=>S(x,"id")=="M12-W01-C03");
    foreach(var path467 in new[]{"src/projects/dw.tools.math.scientific/BoundedScientificAggregate64.cs","tests/projects/dw.tools.math.scientific.tests/BoundedScientificAggregate64AliasTests.cs","docs/planning/decisions/m12-scientific-aggregate-aliases-rs467.md","docs/engineering/m12-financial-alias-evidence-rs466.json"})
    {
        Need(!Objects(chunk467,"files").Any(x=>x.GetValue<string>()==path467) && File.Exists(path467),"RS467 material.");
        chunk467["files"]!.AsArray().Add(JsonValue.Create(path467));
    }
    const string command467="dotnet run --file docs/engineering/ProbeM12FinancialAliases.cs -- --check-scientific-aggregate";
    Need(!Objects(chunk467,"commands").Any(x=>x.GetValue<string>()==command467),"RS467 command baseline.");
    chunk467["commands"]!.AsArray().Add(JsonValue.Create(command467));
    chunk467["readiness"]="GREEN in progress; RS466 financial aliases qualified and reconciled. RS467 targets two additive scientific aggregate entry aliases; scoped Discovery consistency and operational documentation remain pending; no publication.";
    chunk467["refinement"]="RS466 first-pass preserved 59 historical public types and qualified four forwarding methods with 160 tests. RS467 reuses the Scientific alias verifier to preserve all 61 RS466 public types and qualify two aggregate forwarding methods with 142 focused tests.";
    expected467["plan_version"]="0.1.230";
    Exact(expected467,Read("docs/planning/backlog.json"),"RS467 canonical reconciliation.");
    Exact(AtBaseline(pin467,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No native lifecycle transition.");
    Exact(AtBaseline(pin467,".agents/skills/dw-tools-math/references/manifest.json"),Read(".agents/skills/dw-tools-math/references/manifest.json"),"No Discovery change.");
    Console.WriteLine("MATH-RS467-AGGREGATE-RECONCILIATION|GREEN=in-progress|qualification=pending|nativeTransitions=0|PASS");
    return;
}
if (args is ["--m12-financial-aliases"])
{
    const string pin466="cc289ed2de99f916542b34a4683124230ff536c2";
    const string reportPath466=".aura/workflow/reports/RS465/attempt-001.json";
    var report466=Read(reportPath466);
    var proof466=Read(".workflow/runs/RS465/preparation-proof.json");
    Need(S(report466,"runId")=="RS465" && S(report466,"outcome")=="succeeded" &&
        (int?)report466["attempt"]==1 && S(report466["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report466["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report466["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report466["boundaryViolations"]!.AsArray().Count==0 &&
        report466["progress"]!["transitions"]!.AsArray().Count==0 &&
        (bool?)proof466["payloadCompiled"]==true && (int?)proof466["rehearsedValidationCount"]==10,"RS465 lineage.");
    Exact(AtBaseline(pin466,reportPath466),report466,"RS465 immutable report.");
    var focused466=Objects(report466,"validations").Single(x=>S(x,"Id")=="math-rs465-financial-naming-focused");
    Need((int?)focused466["ExitCode"]==0 && (bool?)focused466["TimedOut"]==false &&
        (bool?)focused466["Cancelled"]==false,"RS465 focused success.");
    var markers466=S(focused466,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries)
        .Select(x=>x.TrimEnd('\r')).Where(x=>x.StartsWith("MATH-RS465-",StringComparison.Ordinal)).ToArray();
    var ledger466=Read("docs/engineering/m12-financial-naming-evidence-rs465.json");
    Need(S(ledger466,"sourceResultCommit")==pin466 && S(ledger466,"reportPath")==reportPath466 &&
        S(ledger466,"validationId")=="math-rs465-financial-naming-focused" &&
        S(ledger466,"executor")=="0.1.82" && (int?)ledger466["attempt"]==1 && (bool?)ledger466["firstPass"]==true &&
        markers466.Length==13 && markers466.SequenceEqual(Objects(ledger466,"markers").Select(x=>x.GetValue<string>()),StringComparer.Ordinal) &&
        markers466.All(x=>x.EndsWith("|PASS",StringComparison.Ordinal)) &&
        markers466[^1]=="MATH-RS465-FINANCIAL-NAMING|legacyTypes=2|methods=4|constants=10|candidateNamesAbsent=2|successes=4|refusals=4|cancellations=4|discoveryIds=4|inputs=294|deltas=2|artifacts=9|rebuild=false|publication=false|PASS" &&
        (int?)ledger466["legacyTypes"]==2 && (int?)ledger466["methods"]==4 && (int?)ledger466["constants"]==10 &&
        (int?)ledger466["candidateNamesAbsent"]==2 && (int?)ledger466["successes"]==4 &&
        (int?)ledger466["refusals"]==4 && (int?)ledger466["cancellations"]==4 &&
        (int?)ledger466["discoveryIds"]==4 && (int?)ledger466["inputs"]==294 && (int?)ledger466["deltas"]==2 &&
        (int?)ledger466["artifacts"]==9 && (bool?)ledger466["rebuild"]==false && (bool?)ledger466["publication"]==false,"RS465 exact ledger.");
    var expected466=AtBaseline(pin466,"docs/planning/backlog.json");
    Need(S(expected466,"plan_version")=="0.1.228","RS466 baseline version.");
    var chunk466=Objects(expected466,"chunks").Single(x=>S(x,"id")=="M12-W01-C03");
    foreach(var path466 in new[]{"src/projects/dw.tools.math.scientific/BoundedFinancialMath64.cs","tests/projects/dw.tools.math.scientific.tests/BoundedFinancialMath64AliasTests.cs","docs/engineering/ProbeM12FinancialAliases.cs","docs/planning/decisions/m12-financial-aliases-rs466.md","docs/engineering/m12-financial-naming-evidence-rs465.json"})
    {
        Need(!Objects(chunk466,"files").Any(x=>x.GetValue<string>()==path466) && File.Exists(path466),"RS466 material.");
        chunk466["files"]!.AsArray().Add(JsonValue.Create(path466));
    }
    const string command466="dotnet run --file docs/engineering/ProbeM12FinancialAliases.cs -- --check";
    Need(!Objects(chunk466,"commands").Any(x=>x.GetValue<string>()==command466),"RS466 command baseline.");
    chunk466["commands"]!.AsArray().Add(JsonValue.Create(command466));
    chunk466["readiness"]="GREEN in progress; RS465 historical financial API naming baseline reconciled. RS466 targets additive developer-facing financial aliases and scoped legacy compatibility; further alias review, admitted Discovery consistency and operational documentation remain pending; no publication.";
    chunk466["refinement"]="RS465 first-pass qualified two historical entry types, four methods, ten constants and twelve outcome controls. RS466 adds two forwarding entry types and four methods, with isolated audited build, retained Scientific public member comparison and 160 focused tests.";
    expected466["plan_version"]="0.1.229";
    Exact(expected466,Read("docs/planning/backlog.json"),"RS466 canonical reconciliation.");
    Exact(AtBaseline(pin466,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No native lifecycle transition.");
    Exact(AtBaseline(pin466,".agents/skills/dw-tools-math/references/manifest.json"),Read(".agents/skills/dw-tools-math/references/manifest.json"),"No Discovery change.");
    Console.WriteLine("MATH-RS466-ALIAS-RECONCILIATION|priorMarkers=13|GREEN=in-progress|qualification=pending|nativeTransitions=0|PASS");
    return;
}
if (args is ["--m12-financial-naming-baseline"])
{
    const string pin465="0df9e6630d71a44314916a53398da06d6b5727da";
    var report465=Read(".aura/workflow/reports/RS464/attempt-001.json");
    var proof465=Read(".workflow/runs/RS464/preparation-proof.json");
    Need(S(report465,"runId")=="RS464" && S(report465,"outcome")=="succeeded" &&
        (int?)report465["attempt"]==1 && S(report465["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report465["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report465["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report465["boundaryViolations"]!.AsArray().Count==0 &&
        report465["progress"]!["transitions"]!.AsArray().Count==0 &&
        (bool?)proof465["payloadCompiled"]==true && (int?)proof465["rehearsedValidationCount"]==10,"RS464 lineage.");
    Exact(AtBaseline(pin465,".aura/workflow/reports/RS464/attempt-001.json"),report465,"RS464 immutable report.");
    var expected465=AtBaseline(pin465,"docs/planning/backlog.json");
    Need(S(expected465,"plan_version")=="0.1.227","RS465 baseline version.");
    var chunk465=Objects(expected465,"chunks").Single(x=>S(x,"id")=="M12-W01-C03");
    const string path465="docs/planning/decisions/m12-financial-api-naming-baseline-rs465.md";
    Need(!Objects(chunk465,"files").Any(x=>x.GetValue<string>()==path465) && File.Exists(path465),"RS465 material.");
    chunk465["files"]!.AsArray().Add(JsonValue.Create(path465));
    const string command465="dotnet run --file docs/engineering/ProbeM12QuantitiesCompatibility.cs -- --check-financial-naming-baseline";
    Need(!Objects(chunk465,"commands").Any(x=>x.GetValue<string>()==command465),"RS465 command baseline.");
    chunk465["commands"]!.AsArray().Add(JsonValue.Create(command465));
    chunk465["readiness"]="GREEN in progress; scoped numerical budget vocabulary reconciled. RS465 targets the selected legacy financial API and prospective stable-name baseline; alias implementation, admitted Discovery consistency and operational documentation remain pending; no publication.";
    chunk465["refinement"]="RS464 first-pass consolidated the scoped budget and refusal vocabulary without production changes. RS465 observes two legacy financial entry types, four method signatures and twelve selected success, refusal and cancellation controls against the pinned Scientific assembly; candidate stable names are not yet implemented.";
    expected465["plan_version"]="0.1.228";
    Exact(expected465,Read("docs/planning/backlog.json"),"RS465 canonical reconciliation.");
    Exact(AtBaseline(pin465,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No native lifecycle transition.");
    Exact(AtBaseline(pin465,".agents/skills/dw-tools-math/references/manifest.json"),Read(".agents/skills/dw-tools-math/references/manifest.json"),"No Discovery change.");
    Console.WriteLine("MATH-RS465-NAMING-RECONCILIATION|GREEN=in-progress|qualification=pending|nativeTransitions=0|PASS");
    return;
}
if (args is ["--m12-numerical-budget-vocabulary"])
{
    const string pin464="f15a495f7a75f99be4192d76743397bbc3ecd7e9";
    const string reportPath464=".aura/workflow/reports/RS463/attempt-001.json";
    var report464=Read(reportPath464);
    var proof464=Read(".workflow/runs/RS463/preparation-proof.json");
    Need(S(report464,"runId")=="RS463" && S(report464,"outcome")=="succeeded" &&
        (int?)report464["attempt"]==1 && S(report464["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report464["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report464["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report464["boundaryViolations"]!.AsArray().Count==0 &&
        report464["progress"]!["transitions"]!.AsArray().Count==0 &&
        (bool?)proof464["payloadCompiled"]==true && (int?)proof464["rehearsedValidationCount"]==10,"RS463 lineage.");
    Exact(AtBaseline(pin464,reportPath464),report464,"RS463 immutable report.");
    var focused464=Objects(report464,"validations").Single(x=>S(x,"Id")=="math-rs463-linear-algebra-budget-focused");
    Need((int?)focused464["ExitCode"]==0 && (bool?)focused464["TimedOut"]==false &&
        (bool?)focused464["Cancelled"]==false,"RS463 focused success.");
    var markers464=S(focused464,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries)
        .Select(x=>x.TrimEnd('\r')).Where(x=>x.StartsWith("MATH-RS463-",StringComparison.Ordinal)).ToArray();
    var ledger464=Read("docs/engineering/m12-linear-algebra-budget-evidence-rs463.json");
    Need(S(ledger464,"sourceResultCommit")==pin464 && S(ledger464,"reportPath")==reportPath464 &&
        S(ledger464,"validationId")=="math-rs463-linear-algebra-budget-focused" &&
        S(ledger464,"executor")=="0.1.82" && (int?)ledger464["attempt"]==1 && (bool?)ledger464["firstPass"]==true &&
        markers464.Length==17 && markers464.SequenceEqual(Objects(ledger464,"markers").Select(x=>x.GetValue<string>()),StringComparer.Ordinal) &&
        markers464.Count(x=>x.StartsWith("MATH-RS463-SOLVE-LU|",StringComparison.Ordinal))==6 &&
        markers464.Count(x=>x.StartsWith("MATH-RS463-QR|",StringComparison.Ordinal))==6 &&
        markers464.Count(x=>x.StartsWith("MATH-RS463-SPECTRUM|",StringComparison.Ordinal))==3 &&
        markers464.All(x=>x.EndsWith("|PASS",StringComparison.Ordinal)) &&
        markers464.Contains("MATH-RS463-REFUSALS|typed=8|exceptions=3|thresholdControls=2|noPartial=true|PASS",StringComparer.Ordinal) &&
        markers464[^1]=="MATH-RS463-LINEAR-BUDGET|solveCases=6|luCases=6|qrCases=6|spectrumCases=3|typedRefusals=8|exceptionRefusals=3|thresholdControls=2|inputs=294|deltas=2|artifacts=10|rebuild=false|publication=false|PASS" &&
        (int?)ledger464["solveCases"]==6 && (int?)ledger464["luCases"]==6 && (int?)ledger464["qrCases"]==6 &&
        (int?)ledger464["spectrumCases"]==3 && (int?)ledger464["typedRefusals"]==8 &&
        (int?)ledger464["exceptionRefusals"]==3 && (int?)ledger464["thresholdControls"]==2 &&
        (int?)ledger464["inputs"]==294 && (int?)ledger464["deltas"]==2 && (int?)ledger464["artifacts"]==10 &&
        (bool?)ledger464["rebuild"]==false && (bool?)ledger464["publication"]==false,"RS463 exact ledger.");
    var expected464=AtBaseline(pin464,"docs/planning/backlog.json");
    Need(S(expected464,"plan_version")=="0.1.226","RS464 baseline version.");
    var chunk464=Objects(expected464,"chunks").Single(x=>S(x,"id")=="M12-W01-C03");
    foreach(var path464 in new[]{"docs/planning/decisions/m12-numerical-budget-vocabulary-rs464.md","docs/engineering/m12-linear-algebra-budget-evidence-rs463.json"})
    {
        Need(!Objects(chunk464,"files").Any(x=>x.GetValue<string>()==path464) && File.Exists(path464),"RS464 material.");
        chunk464["files"]!.AsArray().Add(JsonValue.Create(path464));
    }
    var vocabulary464=File.ReadAllText("docs/planning/decisions/m12-numerical-budget-vocabulary-rs464.md");
    foreach(var token464 in new[]{"Resource budget","Numerical error budget","Typed refusal","Threshold","Atomicity","RequireExact","AllowRounded","2^-40","2^-38","1e-12","1e-6","4096-bit","No global epsilon","GREEN is not closed"})
        Need(vocabulary464.Contains(token464,StringComparison.Ordinal),"RS464 vocabulary: "+token464);
    chunk464["readiness"]="GREEN in progress; RS463 bounded linear algebra qualification reconciled and scoped numerical budget, precision and refusal vocabulary consolidated. Alias compatibility, admitted Discovery and operational documentation remain pending; no publication.";
    chunk464["refinement"]="RS463 first-pass qualified six solves, six LU reconstructions, six QR reconstructions and orthogonality checks, three spectra, eight typed refusals, three invalid-request exceptions and two explicit threshold controls. RS464 records the exact observed markers and distinguishes runtime policies from finite-corpus error bounds.";
    expected464["plan_version"]="0.1.227";
    Exact(expected464,Read("docs/planning/backlog.json"),"RS464 canonical reconciliation.");
    Exact(AtBaseline(pin464,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No native lifecycle transition.");
    Console.WriteLine("MATH-RS464-BUDGET-VOCABULARY|markers=17|solve=6|lu=6|qr=6|spectrum=3|refusals=11|GREEN=in-progress|nativeTransitions=0|PASS");
    return;
}
if (args is ["--m12-linear-algebra-budget"])
{
    const string pin463="59a75a12cd74a18a6ff78d2e0d9e28cff1688f3e";
    var report463=Read(".aura/workflow/reports/RS462/attempt-001.json");
    var proof463=Read(".workflow/runs/RS462/preparation-proof.json");
    Need(S(report463,"runId")=="RS462" && S(report463,"outcome")=="succeeded" &&
        (int?)report463["attempt"]==1 && S(report463["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report463["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report463["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report463["boundaryViolations"]!.AsArray().Count==0 &&
        report463["progress"]!["transitions"]!.AsArray().Count==0 &&
        (bool?)proof463["payloadCompiled"]==true && (int?)proof463["rehearsedValidationCount"]==10,"RS462 lineage.");
    var focused463=Objects(report463,"validations").Single(x=>S(x,"Id")=="math-rs462-binary64-conversion-budget-focused");
    Need((int?)focused463["ExitCode"]==0 && (bool?)focused463["TimedOut"]==false &&
        (bool?)focused463["Cancelled"]==false,"RS462 focused success.");
    var markers463=S(focused463,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r'))
        .Where(x=>x.StartsWith("MATH-RS462-",StringComparison.Ordinal)).ToArray();
    var ledger463=Read("docs/engineering/m12-binary64-conversion-evidence-rs462.json");
    Need(S(ledger463,"sourceResultCommit")==pin463 && S(ledger463,"reportPath")==".aura/workflow/reports/RS462/attempt-001.json" &&
        S(ledger463,"validationId")=="math-rs462-binary64-conversion-budget-focused" &&
        markers463.Length==31 && markers463.SequenceEqual(Objects(ledger463,"markers").Select(x=>x.GetValue<string>()),StringComparer.Ordinal) &&
        (int?)ledger463["finiteCases"]==20 && (int?)ledger463["typedRefusals"]==9 && (int?)ledger463["matrixCases"]==4 &&
        (bool?)ledger463["rebuild"]==false && (bool?)ledger463["publication"]==false,"RS462 exact ledger.");
    var expected463=AtBaseline(pin463,"docs/planning/backlog.json");
    Need(S(expected463,"plan_version")=="0.1.225","RS463 baseline version.");
    var chunk463=Objects(expected463,"chunks").Single(x=>S(x,"id")=="M12-W01-C03");
    foreach(var path463 in new[]{"docs/planning/decisions/m12-linear-algebra-budget-rs463.md","docs/engineering/m12-binary64-conversion-evidence-rs462.json"})
    {
        Need(!Objects(chunk463,"files").Any(x=>x.GetValue<string>()==path463) && File.Exists(path463),"RS463 material.");
        chunk463["files"]!.AsArray().Add(JsonValue.Create(path463));
    }
    Need(Objects(chunk463,"files").Count(x=>x.GetValue<string>()=="docs/engineering/ProbeM12QuantitiesCompatibility.cs")==1 && File.Exists("docs/engineering/ProbeM12QuantitiesCompatibility.cs"),"Reuse compatibility verifier.");
    chunk463["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/engineering/ProbeM12QuantitiesCompatibility.cs -- --check-linear-algebra-budget"));
    chunk463["readiness"]="GREEN in progress; RS462 rational binary64 rounding and loss budgets reconciled. RS463 targets scaled bounded solve, LU, QR and 2x2 spectrum error and refusal contracts. Shared budget vocabulary, aliases, Discovery and operational documentation remain pending; no publication.";
    chunk463["refinement"]="RS462 first-pass qualified 20 finite scalar cases, nine typed refusals and four explicit matrix-policy controls. RS463 reuses pinned Numerics and IR with repaired Quantities and independent dyadic reconstruction and residual oracles on a bounded well-conditioned corpus.";
    expected463["plan_version"]="0.1.226";
    Exact(expected463,Read("docs/planning/backlog.json"),"RS463 canonical reconciliation.");
    Exact(AtBaseline(pin463,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No native lifecycle transition.");
    Console.WriteLine("MATH-RS463-LINEAR-RECONCILIATION|GREEN=in-progress|priorScalarCases=20|qualification=pending|nativeTransitions=0|PASS");
    return;
}
if (args is ["--m12-binary64-conversion-budget"])
{
    const string pin462="74dfedd4c1c3475fe1b00b8660a05f38744821cf";
    var report462=Read(".aura/workflow/reports/RS461/attempt-001.json");
    var proof462=Read(".workflow/runs/RS461/preparation-proof.json");
    Need(S(report462,"runId")=="RS461" && S(report462,"outcome")=="succeeded" &&
        (int?)report462["attempt"]==1 && S(report462["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report462["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report462["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report462["boundaryViolations"]!.AsArray().Count==0 &&
        report462["progress"]!["transitions"]!.AsArray().Count==0 &&
        (bool?)proof462["payloadCompiled"]==true && (int?)proof462["rehearsedValidationCount"]==10,"RS461 lineage.");
    var focused462=Objects(report462,"validations").Single(x=>S(x,"Id")=="math-rs461-streaming-budget-focused");
    Need((int?)focused462["ExitCode"]==0 && (bool?)focused462["TimedOut"]==false &&
        (bool?)focused462["Cancelled"]==false,"RS461 focused success.");
    var markers462=S(focused462,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r'))
        .Where(x=>x.StartsWith("MATH-RS461-",StringComparison.Ordinal)).ToArray();
    var ledger462=Read("docs/engineering/m12-streaming-budget-evidence-rs461.json");
    Need(S(ledger462,"sourceResultCommit")==pin462 && S(ledger462,"reportPath")==".aura/workflow/reports/RS461/attempt-001.json" &&
        S(ledger462,"validationId")=="math-rs461-streaming-budget-focused" &&
        markers462.Length==10 && markers462.SequenceEqual(Objects(ledger462,"markers").Select(x=>x.GetValue<string>()),StringComparer.Ordinal) &&
        (int?)ledger462["sequences"]==9 && (int?)ledger462["observations"]==2313 && (int?)ledger462["errorChecks"]==27 &&
        (int?)ledger462["checkpointComparisons"]==9 && (int?)ledger462["addRefusals"]==6 &&
        (bool?)ledger462["rebuild"]==false && (bool?)ledger462["publication"]==false,"RS461 exact ledger.");
    var expected462=AtBaseline(pin462,"docs/planning/backlog.json");
    Need(S(expected462,"plan_version")=="0.1.224","RS462 baseline version.");
    var chunk462=Objects(expected462,"chunks").Single(x=>S(x,"id")=="M12-W01-C03");
    foreach(var path462 in new[]{"docs/planning/decisions/m12-binary64-conversion-budget-rs462.md","docs/engineering/m12-streaming-budget-evidence-rs461.json"})
    {
        Need(!Objects(chunk462,"files").Any(x=>x.GetValue<string>()==path462) && File.Exists(path462),"RS462 material.");
        chunk462["files"]!.AsArray().Add(JsonValue.Create(path462));
    }
    Need(Objects(chunk462,"files").Count(x=>x.GetValue<string>()=="docs/engineering/ProbeM12QuantitiesCompatibility.cs")==1 && File.Exists("docs/engineering/ProbeM12QuantitiesCompatibility.cs"),"Reuse compatibility verifier.");
    chunk462["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/engineering/ProbeM12QuantitiesCompatibility.cs -- --check-binary64-conversion"));
    chunk462["readiness"]="GREEN in progress; RS461 streaming moments error budgets reconciled. RS462 targets scalar rational-to-binary64 rounding, exact error reports, typed refusal and atomic explicit matrix conversion. Other approximate families, aliases, Discovery and operational documentation remain pending; no publication.";
    chunk462["refinement"]="RS461 first-pass qualified nine dyadic sequences, 27 exact error comparisons, nine checkpoint comparisons and eight refusal controls. RS462 reuses pinned Numerics and IR with repaired Quantities and compares expected IEEE bits, neighboring dyadic errors and matrix loss reports.";
    expected462["plan_version"]="0.1.225";
    Exact(expected462,Read("docs/planning/backlog.json"),"RS462 canonical reconciliation.");
    Exact(AtBaseline(pin462,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No native lifecycle transition.");
    Console.WriteLine("MATH-RS462-BINARY64-RECONCILIATION|GREEN=in-progress|priorErrorChecks=27|qualification=pending|nativeTransitions=0|PASS");
    return;
}
if (args is ["--m12-streaming-budget"])
{
    const string pin461="e0e061327652b5ac457bdcbf9a8f0a414b23fbc0";
    var report461=Read(".aura/workflow/reports/RS460/attempt-001.json");
    var proof461=Read(".workflow/runs/RS460/preparation-proof.json");
    Need(S(report461,"runId")=="RS460" && S(report461,"outcome")=="succeeded" &&
        (int?)report461["attempt"]==1 && S(report461["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report461["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report461["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report461["boundaryViolations"]!.AsArray().Count==0 &&
        report461["progress"]!["transitions"]!.AsArray().Count==0 &&
        (bool?)proof461["payloadCompiled"]==true && (int?)proof461["rehearsedValidationCount"]==10,"RS460 lineage.");
    var focused461=Objects(report461,"validations").Single(x=>S(x,"Id")=="math-rs460-ir-replay-compatibility-focused");
    Need((int?)focused461["ExitCode"]==0 && (bool?)focused461["TimedOut"]==false &&
        (bool?)focused461["Cancelled"]==false,"RS460 focused success.");
    var markers461=S(focused461,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r'))
        .Where(x=>x.StartsWith("MATH-RS460-",StringComparison.Ordinal)).ToArray();
    var ledger461=Read("docs/engineering/m12-ir-replay-evidence-rs460.json");
    Need(S(ledger461,"sourceResultCommit")==pin461 && S(ledger461,"reportPath")==".aura/workflow/reports/RS460/attempt-001.json" &&
        S(ledger461,"validationId")=="math-rs460-ir-replay-compatibility-focused" &&
        markers461.Length==7 && markers461.SequenceEqual(Objects(ledger461,"markers").Select(x=>x.GetValue<string>()),StringComparer.Ordinal) &&
        (int?)ledger461["irFixtures"]==5 && (int?)ledger461["irDigests"]==10 && (int?)ledger461["replayKeys"]==3 &&
        (int?)ledger461["differences"]==0 && (bool?)ledger461["rebuild"]==false && (bool?)ledger461["publication"]==false,"RS460 exact ledger.");
    var expected461=AtBaseline(pin461,"docs/planning/backlog.json");
    Need(S(expected461,"plan_version")=="0.1.223","RS461 baseline version.");
    var chunk461=Objects(expected461,"chunks").Single(x=>S(x,"id")=="M12-W01-C03");
    foreach(var path461 in new[]{"docs/planning/decisions/m12-streaming-moments-budget-rs461.md","docs/engineering/m12-ir-replay-evidence-rs460.json"})
    {
        Need(!Objects(chunk461,"files").Any(x=>x.GetValue<string>()==path461) && File.Exists(path461),"RS461 material.");
        chunk461["files"]!.AsArray().Add(JsonValue.Create(path461));
    }
    Need(Objects(chunk461,"files").Count(x=>x.GetValue<string>()=="docs/engineering/ProbeM12QuantitiesCompatibility.cs")==1 && File.Exists("docs/engineering/ProbeM12QuantitiesCompatibility.cs"),"Reuse compatibility verifier.");
    chunk461["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/engineering/ProbeM12QuantitiesCompatibility.cs -- --check-streaming-budget"));
    chunk461["readiness"]="GREEN in progress; RS460 selected IR and replay fingerprints reconciled. RS461 targets bounded operation-specific streaming mean and variance error budgets and atomic refusals. Other approximate families, aliases, Discovery and operational documentation remain pending; no publication.";
    chunk461["refinement"]="RS460 first-pass qualified five canonical IR fixtures, ten IR digests, three refusal controls and three replay keys in two contexts. RS461 reuses the pinned Statistics DLL with the repaired Quantities dependency and checks exact rational sufficient statistics across a finite dyadic corpus.";
    expected461["plan_version"]="0.1.224";
    Exact(expected461,Read("docs/planning/backlog.json"),"RS461 canonical reconciliation.");
    Exact(AtBaseline(pin461,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No native lifecycle transition.");
    Console.WriteLine("MATH-RS461-STREAMING-RECONCILIATION|GREEN=in-progress|priorIrFixtures=5|qualification=pending|nativeTransitions=0|PASS");
    return;
}
if (args is ["--m12-ir-replay-compatibility"])
{
    const string pin460="1eab511c801353ca1ba07e2c7a0d79c6f2831886";
    var report460=Read(".aura/workflow/reports/RS459/attempt-001.json");
    var proof460=Read(".workflow/runs/RS459/preparation-proof.json");
    Need(S(report460,"runId")=="RS459" && S(report460,"outcome")=="succeeded" &&
        (int?)report460["attempt"]==1 && S(report460["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report460["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report460["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report460["boundaryViolations"]!.AsArray().Count==0 &&
        report460["progress"]!["transitions"]!.AsArray().Count==0 &&
        (bool?)proof460["payloadCompiled"]==true && (int?)proof460["rehearsedValidationCount"]==10,"RS459 lineage.");
    var focused460=Objects(report460,"validations").Single(x=>S(x,"Id")=="math-rs459-quantities-compatibility-focused");
    Need((int?)focused460["ExitCode"]==0 && (bool?)focused460["TimedOut"]==false &&
        (bool?)focused460["Cancelled"]==false,"RS459 focused success.");
    var markers460=S(focused460,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r'))
        .Where(x=>x.StartsWith("MATH-RS459-",StringComparison.Ordinal)).ToArray();
    var ledger460=Read("docs/engineering/m12-quantities-compatibility-evidence-rs459.json");
    Need(S(ledger460,"sourceResultCommit")==pin460 && S(ledger460,"reportPath")==".aura/workflow/reports/RS459/attempt-001.json" &&
        S(ledger460,"validationId")=="math-rs459-quantities-compatibility-focused" &&
        markers460.Length==2 && markers460.SequenceEqual(Objects(ledger460,"markers").Select(x=>x.GetValue<string>()),StringComparer.Ordinal) &&
        (int?)ledger460["types"]==19 && (int?)ledger460["entries"]==225 && (int?)ledger460["differences"]==0 &&
        (int?)ledger460["exactCases"]==8 && (bool?)ledger460["completeApi"]==false && (bool?)ledger460["publication"]==false,"RS459 exact ledger.");
    var expected460=AtBaseline(pin460,"docs/planning/backlog.json");
    Need(S(expected460,"plan_version")=="0.1.222","RS460 baseline version.");
    var chunk460=Objects(expected460,"chunks").Single(x=>S(x,"id")=="M12-W01-C03");
    foreach(var path460 in new[]{"docs/planning/decisions/m12-ir-replay-compatibility-rs460.md","docs/engineering/m12-quantities-compatibility-evidence-rs459.json"})
    {
        Need(!Objects(chunk460,"files").Any(x=>x.GetValue<string>()==path460) && File.Exists(path460),"RS460 material.");
        chunk460["files"]!.AsArray().Add(JsonValue.Create(path460));
    }
    Need(Objects(chunk460,"files").Count(x=>x.GetValue<string>()=="docs/engineering/ProbeM12QuantitiesCompatibility.cs")==1 && File.Exists("docs/engineering/ProbeM12QuantitiesCompatibility.cs"),"Reuse compatibility verifier.");
    chunk460["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/engineering/ProbeM12QuantitiesCompatibility.cs -- --check-ir-replay"));
    chunk460["readiness"]="GREEN in progress; RS459 bounded Quantities signature and exact replay evidence reconciled. RS460 targets selected canonical IR and exact quantity replay golden fingerprints with historical and repaired Quantities dependencies. Approximate budgets, aliases, Discovery and operational documentation remain pending; no publication.";
    chunk460["refinement"]="RS459 first-pass compared 19 types and 225 signatures with zero differences and eight independent exact controls. RS460 reuses the retained RS440 IR and Composition assemblies against the original and RS458 Quantities DLLs, verifying bounded canonical bytes and replay fingerprints without rebuild.";
    expected460["plan_version"]="0.1.223";
    Exact(expected460,Read("docs/planning/backlog.json"),"RS460 canonical reconciliation.");
    Exact(AtBaseline(pin460,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No native lifecycle transition.");
    Console.WriteLine("MATH-RS460-IR-REPLAY-RECONCILIATION|GREEN=in-progress|priorSignatures=225|qualification=pending|nativeTransitions=0|PASS");
    return;
}
if (args is ["--m12-quantities-compatibility"])
{
    const string pin459="8eca0341521bdffc34f694eb7b8c5b22b4960f10";
    var report459=Read(".aura/workflow/reports/RS458/attempt-001.json");
    var proof459=Read(".workflow/runs/RS458/preparation-proof.json");
    Need(S(report459,"runId")=="RS458" && S(report459,"outcome")=="succeeded" &&
        (int?)report459["attempt"]==1 && S(report459["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report459["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report459["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report459["boundaryViolations"]!.AsArray().Count==0 &&
        report459["progress"]!["transitions"]!.AsArray().Count==0 &&
        (bool?)proof459["payloadCompiled"]==true && (int?)proof459["rehearsedValidationCount"]==10,"RS458 lineage.");
    var focused459=Objects(report459,"validations").Single(x=>S(x,"Id")=="math-rs458-add-budget-focused");
    Need((int?)focused459["ExitCode"]==0 && (bool?)focused459["TimedOut"]==false &&
        (bool?)focused459["Cancelled"]==false,"RS458 focused success.");
    var markers459=S(focused459,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r'))
        .Where(x=>x.StartsWith("MATH-RS458-",StringComparison.Ordinal)).ToArray();
    var ledger459=Read("docs/engineering/m12-add-budget-evidence-rs458.json");
    Need(S(ledger459,"sourceResultCommit")==pin459 && S(ledger459,"reportPath")==".aura/workflow/reports/RS458/attempt-001.json" &&
        S(ledger459,"validationId")=="math-rs458-add-budget-focused" &&
        markers459.Length==4 && markers459.SequenceEqual(Objects(ledger459,"markers").Select(x=>x.GetValue<string>()),StringComparer.Ordinal) &&
        (int?)ledger459["passed"]==15 && (int?)ledger459["addCases"]==7776 && (int?)ledger459["multiplyCases"]==7776 &&
        (bool?)ledger459["publication"]==false,"RS458 exact ledger.");
    var expected459=AtBaseline(pin459,"docs/planning/backlog.json");
    Need(S(expected459,"plan_version")=="0.1.221","RS459 baseline version.");
    var chunk459=Objects(expected459,"chunks").Single(x=>S(x,"id")=="M12-W01-C03");
    foreach(var path459 in new[]{"docs/planning/decisions/m12-quantities-compatibility-rs459.md","docs/engineering/m12-add-budget-evidence-rs458.json","docs/engineering/ProbeM12QuantitiesCompatibility.cs"})
    {
        Need(!Objects(chunk459,"files").Any(x=>x.GetValue<string>()==path459) && File.Exists(path459),"RS459 material.");
        chunk459["files"]!.AsArray().Add(JsonValue.Create(path459));
    }
    chunk459["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/engineering/ProbeM12QuantitiesCompatibility.cs -- --check"));
    chunk459["readiness"]="GREEN in progress; exact Add and Multiply budget repair evidence reconciled. RS459 targets a bounded public/protected signature comparison and independent exact rational replay on retained binaries. IR replay, approximate budgets, aliases, Discovery and operational documentation remain pending; no publication.";
    chunk459["refinement"]="RS458 first-pass qualified the exact Add repair with 15 passing tests and 7776 comparisons for each operation. RS459 compares the pinned RS440 and RS458 Quantities binary surfaces and bounded exact rational controls without rebuilding or claiming complete API accounting.";
    expected459["plan_version"]="0.1.222";
    Exact(expected459,Read("docs/planning/backlog.json"),"RS459 canonical reconciliation.");
    Exact(AtBaseline(pin459,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"No native lifecycle transition.");
    Console.WriteLine("MATH-RS459-COMPATIBILITY-RECONCILIATION|GREEN=in-progress|priorTests=15|qualification=pending|nativeTransitions=0|PASS");
    return;
}
if (args is ["--m12-add-budget-green"])
{
    const string pin458="4291af47616dde17cfcf83507faad4c81297289f";
    var report458=Read(".aura/workflow/reports/RS457/attempt-001.json");
    var proof458=Read(".workflow/runs/RS457/preparation-proof.json");
    Need(S(report458,"runId")=="RS457" && S(report458,"outcome")=="succeeded" &&
        (int?)report458["attempt"]==1 && S(report458["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report458["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report458["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report458["boundaryViolations"]!.AsArray().Count==0 &&
        (bool?)proof458["payloadCompiled"]==true && (int?)proof458["rehearsedValidationCount"]==10 &&
        report458["progress"]!["transitions"]!.AsArray().Count==0,"RS457 observation lineage.");
    var focused458=Objects(report458,"validations").Single(x=>S(x,"Id")=="math-rs457-add-budget-focused");
    Need((int?)focused458["ExitCode"]==0 && (bool?)focused458["TimedOut"]==false &&
        (bool?)focused458["Cancelled"]==false,"RS457 focused success.");
    var markers458=S(focused458,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r'))
        .Where(x=>x.StartsWith("MATH-RS457-",StringComparison.Ordinal)).ToArray();
    var ledger458=Read("docs/engineering/m12-add-budget-evidence-rs457.json");
    Need(S(ledger458,"sourceResultCommit")==pin458 && S(ledger458,"reportPath")==".aura/workflow/reports/RS457/attempt-001.json" &&
        S(ledger458,"validationId")=="math-rs457-add-budget-focused" &&
        markers458.Length==3 && markers458.SequenceEqual(Objects(ledger458,"markers").Select(x=>x.GetValue<string>()),StringComparer.Ordinal),
        "Exact addition evidence projection.");
    Need(markers458[0]=="MATH-RS457-ADD-GAP|left=1/7|right=1/5|budget=5|rawDenominator=35|result=12/35|expected=refusal|observed=accepted|PASS" &&
        markers458[1]=="MATH-RS457-ADD-GAP|left=1/7|right=1/7|budget=5|rawDenominator=49|result=2/7|expected=refusal|observed=accepted|PASS" &&
        markers458[2]=="MATH-RS457-ADD-OBSERVATION|gaps=2|addPositive=3|addRefusals=4|multiplyControls=2|historicalInputs=294|currentChanges=2|artifactHashes=12|dllSha256=dfc2cb6708cec8299d7fa36f409eebef17b91c101e34bd322418fe59465738e8|rebuild=false|sourceMutation=false|publication=false|PASS",
        "Exact observed denominator gaps.");
    Need((int?)ledger458["gaps"]==2 && (bool?)ledger458["repairQualified"]==false &&
        (bool?)ledger458["sourceMutation"]==false && (bool?)ledger458["publication"]==false,"Observation boundary.");
    static JsonArray Strings458(params string[] values)=>new JsonArray(values.Select(x=>(JsonNode?)JsonValue.Create(x)).ToArray());
    var doc=AtBaseline(pin458,"docs/planning/backlog.json");
    var c458=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03")!;
    var task458=c458["tasks"]!.AsArray().Single()!;
    var green458=task458["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03-T1-G")!;
    bool target458=(string?)doc["plan_version"]=="0.1.221";
    if(!target458 && (string?)doc["plan_version"]!="0.1.220") throw new InvalidOperationException("RS458 canonical version.");
    if((string?)c458["status"]!="in_progress" || (string?)task458["status"]!="in_progress" ||
        (string?)green458["status"]!="in_progress" || green458["evidence"]!.AsArray().Count!=0)
        throw new InvalidOperationException("RS458 lifecycle baseline.");
    var prior458=c458["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var additions458=new[]{"docs/planning/decisions/m12-add-budget-green-rs458.md","docs/engineering/m12-add-budget-evidence-rs457.json","docs/engineering/ProbeM12AddBudgetGreen.cs"};
    var commands458=c458["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(target458)
    {
        if(additions458.Any(x=>prior458.Count(y=>y==x)!=1) || commands458.Count(x=>x=="dotnet run --file docs/engineering/ProbeM12AddBudgetGreen.cs -- --check")!=1 ||
            (string?)c458["refinement"]!="RS457 first-pass observation confirmed both Add raw denominator defects on the qualified RS456 binary. RS458 targets the minimum repair using the existing RequireWithin check before normalization, preserving the conservative sum policy, prior Multiply repair and typed Int64 controls. Historical and current input identities remain distinct." || (string?)c458["readiness"]!="GREEN in progress; Add denominator observation reconciled. RS458 targets focused repair qualification with 7776 new addition comparisons and all twelve previous focused tests. Remaining replay/API, approximate budgets, alias and documentation obligations await qualification; no publication.")
            throw new InvalidOperationException("RS458 canonical target.");
    }
    else
    {
        if(additions458.Any(x=>prior458.Contains(x,StringComparer.Ordinal)) || commands458.Contains("dotnet run --file docs/engineering/ProbeM12AddBudgetGreen.cs -- --check",StringComparer.Ordinal))
            throw new InvalidOperationException("RS458 unexpected preexisting material.");
        c458["files"]=Strings458(prior458.Concat(additions458).ToArray());
        c458["commands"]=Strings458(commands458.Append("dotnet run --file docs/engineering/ProbeM12AddBudgetGreen.cs -- --check").ToArray());
        c458["refinement"]="RS457 first-pass observation confirmed both Add raw denominator defects on the qualified RS456 binary. RS458 targets the minimum repair using the existing RequireWithin check before normalization, preserving the conservative sum policy, prior Multiply repair and typed Int64 controls. Historical and current input identities remain distinct.";
        c458["readiness"]="GREEN in progress; Add denominator observation reconciled. RS458 targets focused repair qualification with 7776 new addition comparisons and all twelve previous focused tests. Remaining replay/API, approximate budgets, alias and documentation obligations await qualification; no publication.";
        doc["plan_version"]="0.1.221";
    }
    Exact(doc,Read("docs/planning/backlog.json"),"RS458 canonical reconciliation.");
    var native458=AtBaseline(pin458,".aura/workflow/plan/project.json");
    var nodes458=Objects(native458,"milestones").SelectMany(Walk).ToArray();
    Need(nodes458.Length==949 && S(nodes458.Single(x=>S(x,"id")=="M12-W01-C03-T1-G"),"state")=="in-progress" &&
        S(nodes458.Single(x=>S(x,"id")=="M12-W01-C03-T1-R"),"state")=="done" &&
        S(nodes458.Single(x=>S(x,"id")=="M12-W01-C03-T1-V"),"state")=="not-ready","Native GREEN boundary.");
    Exact(native458,Read(".aura/workflow/plan/project.json"),"No native lifecycle transition.");
    Need(S(Canonical(doc).Single(x=>S(x,"id")=="M13-W01-C02"),"acceptance").Contains("Resolve MATH-XR-008",StringComparison.Ordinal),"M13 gate.");
    foreach(var path458 in new[]{"docs/planning/decisions/m12-add-budget-green-rs458.md","docs/engineering/m12-add-budget-evidence-rs457.json","docs/engineering/ProbeM12AddBudgetGreen.cs","src/projects/dw.quantities/ExactRationalBudget.cs","tests/projects/dw.quantities.tests/M1W01C01BudgetTests.cs"}) Need(File.Exists(path458),"Missing GREEN material.");
    Console.WriteLine("MATH-RS458-GREEN-RECONCILIATION|GREEN=in-progress|addGaps=2|qualification=pending|nativeTransitions=0|PASS");
    return;
}
if (args is ["--m12-add-budget-observation"])
{
    const string pin457="c5841bc8e10b1f90ec99ff7bef48c172cffd2220";
    var report457=Read(".aura/workflow/reports/RS456/attempt-002.json");
    var proof457=Read(".workflow/runs/RS456/preparation-proof.json");
    var failures457=report457["priorInvocationFailures"]!;
    Need(S(report457,"runId")=="RS456" && S(report457,"outcome")=="succeeded" &&
        (int?)report457["attempt"]==2 && S(report457["executor"]!,"toolVersion")=="0.1.82" &&
        (bool?)report457["correctionMode"]==true && (int?)report457["correctionSourceAttempt"]==1 &&
        (int?)failures457["count"]==1 && (int?)failures457["preparationFailureCount"]==0 &&
        (int?)failures457["allocatedAttemptFailureCount"]==1 && (bool?)failures457["firstPassSucceeded"]==false &&
        report457["boundaryViolations"]!.AsArray().Count==0 && (bool?)proof457["payloadCompiled"]==true &&
        (int?)proof457["rehearsedValidationCount"]==10,"Corrected RS456 lineage.");
    var transitions457=Objects(report457["progress"]!,"transitions").ToArray();
    Need(transitions457.Length==1 && S(transitions457[0],"id")=="M12-W01-C03-T1-G" &&
        S(transitions457[0],"beforeState")=="ready" && S(transitions457[0],"afterState")=="in-progress","RS456 exact activation.");
    var focused457=Objects(report457,"validations").Single(x=>S(x,"Id")=="math-rs456-multiply-budget-focused");
    Need((int?)focused457["ExitCode"]==0 && (bool?)focused457["TimedOut"]==false &&
        (bool?)focused457["Cancelled"]==false,"RS456 focused success.");
    var markers457=S(focused457,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r'))
        .Where(x=>x.StartsWith("MATH-RS456-",StringComparison.Ordinal)).ToArray();
    var ledger457=Read("docs/engineering/m12-multiply-budget-evidence-rs456.json");
    Need(S(ledger457,"sourceResultCommit")==pin457 && S(ledger457,"reportPath")==".aura/workflow/reports/RS456/attempt-002.json" &&
        S(ledger457,"validationId")=="math-rs456-multiply-budget-focused" && markers457.Length==4 &&
        markers457.SequenceEqual(Objects(ledger457,"markers").Select(x=>x.GetValue<string>()),StringComparer.Ordinal),
        "Exact multiplication evidence projection.");
    Need(markers457[2]=="MATH-RS456-HISTORICAL|retainedInputs=294|changedCurrentInputs=2|unchangedCurrentInputs=292|historicalArtifacts=8|historicalReplay=false|lexicalCallerPaths=0|PASS" &&
        markers457[3].Contains("|passed=12|generatedCases=7776|newTests=3|historicalTests=9|",StringComparison.Ordinal) &&
        markers457[3].EndsWith("|lockedRestore=true|audit=true|publication=false|PASS",StringComparison.Ordinal) &&
        (int?)ledger457["passed"]==12 && (int?)ledger457["generatedCases"]==7776 &&
        (int?)ledger457["historicalInputs"]==294 && (bool?)ledger457["publication"]==false,"RS456 bounded result.");
    static JsonArray Strings457(params string[] values)=>new JsonArray(values.Select(x=>(JsonNode?)JsonValue.Create(x)).ToArray());
    var doc=AtBaseline(pin457,"docs/planning/backlog.json");
    var c457=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03")!;
    var task457=c457["tasks"]!.AsArray().Single()!;
    var red457=task457["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03-T1-R")!;
    var green457=task457["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03-T1-G")!;
    bool target457=(string?)doc["plan_version"]=="0.1.220";
    if(!target457 && (string?)doc["plan_version"]!="0.1.219") throw new InvalidOperationException("RS457 canonical version.");
    if((string?)c457["status"]!="in_progress" || (string?)task457["status"]!="in_progress" ||
        (string?)red457["status"]!="done" || !red457["evidence"]!.AsArray().Select(x=>(string)x!).SequenceEqual(new[]{".aura/workflow/reports/RS455/attempt-001.json"},StringComparer.Ordinal) ||
        (string?)green457["status"]!=(target457?"in_progress":"ready") || green457["evidence"]!.AsArray().Count!=0)
        throw new InvalidOperationException("RS457 lifecycle reconciliation.");
    green457["status"]="in_progress";
    var prior457=c457["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var additions457=new[]{"docs/planning/decisions/m12-add-budget-observation-rs457.md","docs/engineering/m12-multiply-budget-evidence-rs456.json","docs/engineering/ProbeM12AddBudgetBoundary.cs"};
    var commands457=c457["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(target457)
    {
        if(additions457.Any(x=>prior457.Count(y=>y==x)!=1) || commands457.Count(x=>x=="dotnet run --file docs/engineering/ProbeM12AddBudgetBoundary.cs -- --check")!=1 ||
            (string?)c457["refinement"]!="RS456 attempt 002 qualified the multiplication repair with twelve tests, 7776 independent comparisons and exactly two current pinned input changes; the original allocated validation failure is preserved. RS457 reconciles GREEN activation and independently observes the separate Add raw denominator boundary on the exact retained corrected Quantities binary. Do not repair Add before its actual observation." || (string?)c457["readiness"]!="GREEN in progress; corrected multiplication evidence delivered and reconciled. RS457 targets read-only Add denominator-boundary observation, including preserved conservative sum refusal. Remaining exact/approximate, replay/API, aliases and documentation obligations are pending; no publication.")
            throw new InvalidOperationException("RS457 canonical target.");
    }
    else
    {
        if(additions457.Any(x=>prior457.Contains(x,StringComparer.Ordinal)) || commands457.Contains("dotnet run --file docs/engineering/ProbeM12AddBudgetBoundary.cs -- --check",StringComparer.Ordinal))
            throw new InvalidOperationException("RS457 unexpected preexisting material.");
        c457["files"]=Strings457(prior457.Concat(additions457).ToArray());
        c457["commands"]=Strings457(commands457.Append("dotnet run --file docs/engineering/ProbeM12AddBudgetBoundary.cs -- --check").ToArray());
        c457["refinement"]="RS456 attempt 002 qualified the multiplication repair with twelve tests, 7776 independent comparisons and exactly two current pinned input changes; the original allocated validation failure is preserved. RS457 reconciles GREEN activation and independently observes the separate Add raw denominator boundary on the exact retained corrected Quantities binary. Do not repair Add before its actual observation.";
        c457["readiness"]="GREEN in progress; corrected multiplication evidence delivered and reconciled. RS457 targets read-only Add denominator-boundary observation, including preserved conservative sum refusal. Remaining exact/approximate, replay/API, aliases and documentation obligations are pending; no publication.";
        doc["plan_version"]="0.1.220";
    }
    Exact(doc,Read("docs/planning/backlog.json"),"RS457 exact canonical reconciliation.");
    var native457=AtBaseline(pin457,".aura/workflow/plan/project.json");
    var nodes457=Objects(native457,"milestones").SelectMany(Walk).ToArray();
    Need(nodes457.Length==949 && S(nodes457.Single(x=>S(x,"id")=="M12-W01-C03-T1-R"),"state")=="done" &&
        S(nodes457.Single(x=>S(x,"id")=="M12-W01-C03-T1-G"),"state")=="in-progress" &&
        S(nodes457.Single(x=>S(x,"id")=="M12-W01-C03-T1-V"),"state")=="not-ready","RS457 native scope.");
    Exact(native457,Read(".aura/workflow/plan/project.json"),"No native transition in observation.");
    Need(S(Canonical(doc).Single(x=>S(x,"id")=="M13-W01-C02"),"acceptance").Contains("Resolve MATH-XR-008",StringComparison.Ordinal),"M13 gate.");
    foreach(var path457 in new[]{"docs/planning/decisions/m12-add-budget-observation-rs457.md","docs/engineering/m12-multiply-budget-evidence-rs456.json","docs/engineering/ProbeM12AddBudgetBoundary.cs"}) Need(File.Exists(path457),"Missing observation material.");
    Console.WriteLine("MATH-RS457-CANONICAL-RECONCILIATION|GREEN=in-progress|multiply=qualified|addObservation=pending|nativeTransitions=0|PASS");
    return;
}
if (args is ["--m12-multiply-budget-green"])
{
    const string pin456="a7504f8bdc24d83e276a76560620ef8667e60dd3";
    var report456=Read(".aura/workflow/reports/RS455/attempt-001.json");
    var proof456=Read(".workflow/runs/RS455/preparation-proof.json");
    Need(S(report456,"runId")=="RS455" && S(report456,"outcome")=="succeeded" &&
        (int?)report456["attempt"]==1 && S(report456["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report456["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report456["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report456["boundaryViolations"]!.AsArray().Count==0 && (bool?)proof456["payloadCompiled"]==true &&
        (int?)proof456["rehearsedValidationCount"]==10,"RS455 durable closure.");
    var transitions456=Objects(report456["progress"]!,"transitions").ToArray();
    Need(transitions456.Length==2 && transitions456.Any(x=>S(x,"id")=="M12-W01-C03-T1-R" && S(x,"afterState")=="done") &&
        transitions456.Any(x=>S(x,"id")=="M12-W01-C03-T1-G" && S(x,"afterState")=="ready"),"RS455 exact transition.");
    static JsonArray Strings456(params string[] values)=>new JsonArray(values.Select(x=>(JsonNode?)JsonValue.Create(x)).ToArray());
    var doc=AtBaseline(pin456,"docs/planning/backlog.json");
    var c456=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03")!;
    var task456=c456["tasks"]!.AsArray().Single()!;
    var red456=task456["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03-T1-R")!;
    var green456=task456["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03-T1-G")!;
    const string receipt456=".aura/workflow/reports/RS455/attempt-001.json";
    bool target456=(string?)doc["plan_version"]=="0.1.219";
    if(!target456 && (string?)doc["plan_version"]!="0.1.218") throw new InvalidOperationException("RS456 canonical version.");
    if((string?)c456["status"]!="in_progress" || (string?)task456["status"]!="in_progress" ||
        (string?)red456["status"]!=(target456?"done":"in_progress") ||
        !red456["evidence"]!.AsArray().Select(x=>(string)x!).SequenceEqual(target456?new[]{receipt456}:Array.Empty<string>(),StringComparer.Ordinal) ||
        (string?)green456["status"]!=(target456?"ready":"planned") || green456["evidence"]!.AsArray().Count!=0)
        throw new InvalidOperationException("RS456 lifecycle reconciliation.");
    red456["status"]="done";
    red456["evidence"]=Strings456(receipt456);
    green456["status"]="ready";
    var prior456=c456["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var additions456=new[]{"docs/planning/decisions/m12-multiply-budget-green-rs456.md","docs/engineering/ProbeM12MultiplyBudgetGreen.cs","src/projects/dw.quantities/ExactRationalBudget.cs","tests/projects/dw.quantities.tests/M1W01C01BudgetTests.cs"};
    var commands456=c456["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(target456)
    {
        if(additions456.Any(x=>prior456.Count(y=>y==x)!=1) || commands456.Count(x=>x=="dotnet run --file docs/engineering/ProbeM12MultiplyBudgetGreen.cs -- --check")!=1 ||
            (string?)c456["refinement"]!="RS455 durable RED closure reconciled. RS456 activates GREEN and targets a minimal exact Multiply repair: check both actual raw products after the existing preflight and before normalization. Extend the existing budget suite with independent magnitude/reduction comparisons and preserve typed Int64 controls; explicitly distinguish the two current source changes from immutable historical inputs." || (string?)c456["readiness"]!="RED done, GREEN ready reconciled from RS455. RS456 targets native GREEN activation and focused multiplication repair qualification; remaining checked operations, approximate/replay/API and documentation obligations are pending. No budget widening or package publication.")
            throw new InvalidOperationException("RS456 canonical target.");
    }
    else
    {
        if(additions456.Any(x=>prior456.Contains(x,StringComparer.Ordinal)) || commands456.Contains("dotnet run --file docs/engineering/ProbeM12MultiplyBudgetGreen.cs -- --check",StringComparer.Ordinal))
            throw new InvalidOperationException("RS456 unexpected preexisting material.");
        c456["files"]=Strings456(prior456.Concat(additions456).ToArray());
        c456["commands"]=Strings456(commands456.Append("dotnet run --file docs/engineering/ProbeM12MultiplyBudgetGreen.cs -- --check").ToArray());
        c456["refinement"]="RS455 durable RED closure reconciled. RS456 activates GREEN and targets a minimal exact Multiply repair: check both actual raw products after the existing preflight and before normalization. Extend the existing budget suite with independent magnitude/reduction comparisons and preserve typed Int64 controls; explicitly distinguish the two current source changes from immutable historical inputs.";
        c456["readiness"]="RED done, GREEN ready reconciled from RS455. RS456 targets native GREEN activation and focused multiplication repair qualification; remaining checked operations, approximate/replay/API and documentation obligations are pending. No budget widening or package publication.";
        doc["plan_version"]="0.1.219";
    }
    Exact(doc,Read("docs/planning/backlog.json"),"RS456 canonical reconciliation.");
    var native456=AtBaseline(pin456,".aura/workflow/plan/project.json");
    var nodes456=Objects(native456,"milestones").SelectMany(Walk).ToArray();
    var greenNode456=nodes456.Single(x=>S(x,"id")=="M12-W01-C03-T1-G");
    Need(nodes456.Length==949 && S(greenNode456,"state")=="ready" &&
        S(nodes456.Single(x=>S(x,"id")=="M12-W01-C03-T1-R"),"state")=="done" &&
        S(nodes456.Single(x=>S(x,"id")=="M12-W01-C03-T1-V"),"state")=="not-ready","Native GREEN baseline.");
    greenNode456["state"]="in-progress";
    Exact(native456,Read(".aura/workflow/plan/project.json"),"RS456 native activation only.");
    Need(S(Canonical(doc).Single(x=>S(x,"id")=="M13-W01-C02"),"acceptance").Contains("Resolve MATH-XR-008",StringComparison.Ordinal),"M13 gate.");
    foreach(var path456 in new[]{"docs/planning/decisions/m12-multiply-budget-green-rs456.md","docs/engineering/ProbeM12MultiplyBudgetGreen.cs","src/projects/dw.quantities/ExactRationalBudget.cs","tests/projects/dw.quantities.tests/M1W01C01BudgetTests.cs"})
        Need(File.Exists(path456),"Missing GREEN material.");
    Console.WriteLine("MATH-RS456-GREEN-ACTIVATION|RED=done|GREEN=in-progress|repairQualification=pending|publication=false|PASS");
    return;
}
if (args is ["--m12-compatibility-red-closure"])
{
    const string pin455="a601c639005d16c2530a4a0e4c5eede11a056c4b";
    const string receipt455=".aura/workflow/reports/RS454/attempt-001.json";
    var report455=Read(receipt455);
    var proof455=Read(".workflow/runs/RS454/preparation-proof.json");
    Need(S(report455,"runId")=="RS454" && S(report455,"outcome")=="succeeded" &&
        (int?)report455["attempt"]==1 && S(report455["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)report455["priorInvocationFailures"]!["count"]==0 &&
        (bool?)report455["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        report455["boundaryViolations"]!.AsArray().Count==0 &&
        (bool?)proof455["payloadCompiled"]==true && (int?)proof455["rehearsedValidationCount"]==10,
        "RS454 first-pass RED.");
    string[] ids455=["M12-W01-C03","M12-W01-C03-T1","M12-W01-C03-T1-R"];
    var transitions455=Objects(report455["progress"]!,"transitions").ToArray();
    Need(transitions455.Length==3 && ids455.All(id=>transitions455.Any(x=>S(x,"id")==id &&
        S(x,"beforeState")=="ready" && S(x,"afterState")=="in-progress")),"RS454 native activation.");
    var focused455=Objects(report455,"validations").Single(x=>S(x,"Id")=="math-rs454-compatibility-red-oracles");
    Need((int?)focused455["ExitCode"]==0 && (bool?)focused455["TimedOut"]==false &&
        (bool?)focused455["Cancelled"]==false,"RS454 focused result.");
    var actualMarkers455=S(focused455,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r'))
        .Where(x=>x.StartsWith("MATH-RS454-",StringComparison.Ordinal)).ToArray();
    var ledger455=Read("docs/engineering/m12-compatibility-red-evidence-rs454.json");
    Need(S(ledger455,"sourceResultCommit")==pin455 && S(ledger455,"reportPath")==receipt455 &&
        S(ledger455,"validationId")=="math-rs454-compatibility-red-oracles" &&
        actualMarkers455.Length==4 && actualMarkers455.SequenceEqual(Objects(ledger455,"markers").Select(x=>x.GetValue<string>()),StringComparer.Ordinal),
        "Exact RED marker projection.");
    Need(actualMarkers455.Contains("MATH-RS454-MULTIPLY-RED|budget=5|maxMagnitude=31|numerator=49|denominator=49|expected=refusal|observed=accepted|gaps=2|PASS") &&
        actualMarkers455.Contains("MATH-RS454-PRESERVED-CONTROLS|exactInBudget=3|strictRefusals=3|unbudgetedExact=2|typedScale=4|streamingOracle=1|atomicRefusals=2|PASS") &&
        actualMarkers455.Contains("MATH-RS454-BINARY-ORACLE|quantitiesSha256=7dcbe41c68ac6829b47bcfdd665b1953043c90a3e2cddc40cc32f582276e4c48|statisticsSha256=6cf679152c9f004824b6253fd8a3f21c7d68892f3e70868b58d6c53837438b8b|rid=win-x64|PASS") &&
        actualMarkers455.Contains("MATH-RS454-COMPATIBILITY-RED|workspace=build/artifacts/m12-compatibility-red-84e3abe7d8e5|sdk=11.0.100|pinnedInputs=294|gaps=2|consumerLockSha256=cede08d375a6b412b026cd3a06c711daa6808045098246abac7657674971ecb9|sourceMutation=false|publication=false|PASS"),
        "Exact observed defect and preserved controls.");
    Need((int?)ledger455["gaps"]==2 && (int?)ledger455["maxBits"]==5 && (int?)ledger455["maxMagnitude"]==31 &&
        (int?)ledger455["observedMagnitude"]==49 && (int?)ledger455["pinnedInputs"]==294 &&
        (bool?)ledger455["sourceMutation"]==false && (bool?)ledger455["publication"]==false &&
        (bool?)ledger455["repairQualified"]==false,"RED boundary.");
    static JsonArray Strings455(params string[] values)=>new JsonArray(values.Select(x=>(JsonNode?)JsonValue.Create(x)).ToArray());
    var doc=AtBaseline(pin455,"docs/planning/backlog.json");
    var c455=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03")!;
    var task455=c455["tasks"]!.AsArray().Single()!;
    var red455=task455["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03-T1-R")!;
    var green455=task455["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03-T1-G")!;
    bool target455=(string?)doc["plan_version"]=="0.1.218";
    if(!target455 && (string?)doc["plan_version"]!="0.1.217") throw new InvalidOperationException("RS455 canonical version.");
    foreach(var entry455 in new[]{c455,task455,red455})
    {
        if((string?)entry455["status"]!=(target455?"in_progress":"ready") || entry455["evidence"]!.AsArray().Count!=0)
            throw new InvalidOperationException("RS455 activation reconciliation.");
        entry455["status"]="in_progress";
    }
    if((string?)green455["status"]!="planned" || green455["evidence"]!.AsArray().Count!=0)
        throw new InvalidOperationException("RS455 GREEN canonical baseline.");
    var prior455=c455["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var additions455=new[]{"docs/planning/decisions/m12-compatibility-red-closure-rs455.md","docs/engineering/m12-compatibility-red-evidence-rs454.json"};
    if(target455)
    {
        if(additions455.Any(x=>prior455.Count(y=>y==x)!=1) ||
            (string?)c455["refinement"]!="RS454 first-pass binary oracle confirmed two exact multiplication budget defects: magnitude 49 is accepted at maxBits=5 where the limit is 31, for both numerator and denominator. Existing in-budget exact arithmetic, typed Int64 and finite streaming refusal controls passed. RS455 reconciles RED activation and targets RED closure and GREEN readiness. GREEN must repair the minimum bounded multiplication path and qualify compatibility without widening budgets." || (string?)c455["readiness"]!="RS454 durable RED evidence reconciled. RS455 targets native RED completion and GREEN readiness; canonical lifecycle reconciliation awaits its durable receipt. Product repair, broader compatibility, API and documentation consolidation remain pending.")
            throw new InvalidOperationException("RS455 canonical target.");
    }
    else
    {
        if(additions455.Any(x=>prior455.Contains(x,StringComparer.Ordinal)))
            throw new InvalidOperationException("RS455 unexpected preexisting material.");
        c455["files"]=Strings455(prior455.Concat(additions455).ToArray());
        c455["refinement"]="RS454 first-pass binary oracle confirmed two exact multiplication budget defects: magnitude 49 is accepted at maxBits=5 where the limit is 31, for both numerator and denominator. Existing in-budget exact arithmetic, typed Int64 and finite streaming refusal controls passed. RS455 reconciles RED activation and targets RED closure and GREEN readiness. GREEN must repair the minimum bounded multiplication path and qualify compatibility without widening budgets.";
        c455["readiness"]="RS454 durable RED evidence reconciled. RS455 targets native RED completion and GREEN readiness; canonical lifecycle reconciliation awaits its durable receipt. Product repair, broader compatibility, API and documentation consolidation remain pending.";
        doc["plan_version"]="0.1.218";
    }
    Exact(doc,Read("docs/planning/backlog.json"),"RS455 exact canonical RED reconciliation.");
    var native455=AtBaseline(pin455,".aura/workflow/plan/project.json");
    var nodes455=Objects(native455,"milestones").SelectMany(Walk).ToArray();
    var nativeRed455=nodes455.Single(x=>S(x,"id")=="M12-W01-C03-T1-R");
    var nativeGreen455=nodes455.Single(x=>S(x,"id")=="M12-W01-C03-T1-G");
    Need(nodes455.Length==949 && S(nativeRed455,"state")=="in-progress" &&
        S(nativeGreen455,"state")=="not-ready" &&
        S(nodes455.Single(x=>S(x,"id")=="M12-W01-C03-T1-V"),"state")=="not-ready","RS455 native RED baseline.");
    nativeRed455["state"]="done";
    nativeGreen455["state"]="ready";
    Exact(native455,Read(".aura/workflow/plan/project.json"),"RS455 only RED closure and GREEN readiness.");
    Need(S(Canonical(doc).Single(x=>S(x,"id")=="M13-W01-C02"),"acceptance").Contains("Resolve MATH-XR-008",StringComparison.Ordinal),"M13 gate.");
    Need(File.Exists("docs/planning/decisions/m12-compatibility-red-closure-rs455.md") && File.Exists("docs/engineering/m12-compatibility-red-evidence-rs454.json"),"Missing RED closure material.");
    Console.WriteLine("MATH-RS455-COMPATIBILITY-RED-CLOSURE|gaps=2|pinnedInputs=294|RED=done|GREEN=ready|repair=false|publication=false|PASS");
    return;
}
if (args is ["--m12-compatibility-red"])
{
    const string pin454="b3de36960b4ede932bf32f273dbe482b9e0a0bdf";
    var report454=Read(".aura/workflow/reports/RS453/attempt-001.json");
    var proof454=Read(".workflow/runs/RS453/preparation-proof.json");
    Need(S(report454,"runId")=="RS453" && S(report454,"outcome")=="succeeded" &&
        (int?)report454["attempt"]==1 && S(report454["executor"]!,"toolVersion")=="0.1.82" &&
        (bool?)report454["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        (int?)report454["priorInvocationFailures"]!["count"]==0 &&
        report454["boundaryViolations"]!.AsArray().Count==0 && (bool?)proof454["payloadCompiled"]==true &&
        (int?)proof454["rehearsedValidationCount"]==10,"RS453 durable closure.");
    string[] done454=["M12-W01-C02","M12-W01-C02-T1","M12-W01-C02-T1-V"];
    string[] ready454=["M12-W01-C03","M12-W01-C03-T1","M12-W01-C03-T1-R"];
    var transitions454=Objects(report454["progress"]!,"transitions").ToArray();
    Need(transitions454.Length==6 && done454.All(id=>transitions454.Any(x=>S(x,"id")==id && S(x,"beforeState")=="in-progress" && S(x,"afterState")=="done")) &&
        ready454.All(id=>transitions454.Any(x=>S(x,"id")==id && S(x,"beforeState")=="not-ready" && S(x,"afterState")=="ready")),"RS453 transitions.");
    static JsonArray Strings454(params string[] values) => new JsonArray(values.Select(x=>(JsonNode?)JsonValue.Create(x)).ToArray());
    var doc=AtBaseline(pin454,"docs/planning/backlog.json");
    JsonNode Find454(JsonNode parent454,string key454,string id454) => parent454[key454]!.AsArray().Single(x=>(string?)x?["id"]==id454)!;
    var lab454=Find454(doc,"chunks","M12-W01-C02");
    var oldTask454=Find454(lab454,"tasks","M12-W01-C02-T1");
    var oldVerify454=Find454(oldTask454,"subtasks","M12-W01-C02-T1-V");
    var next454=Find454(doc,"chunks","M12-W01-C03");
    var task454=Find454(next454,"tasks","M12-W01-C03-T1");
    var red454=Find454(task454,"subtasks","M12-W01-C03-T1-R");
    const string receipt454=".aura/workflow/reports/RS453/attempt-001.json";
    bool target454=(string?)doc["plan_version"]=="0.1.217";
    if(!target454 && (string?)doc["plan_version"]!="0.1.216") throw new InvalidOperationException("RS454 canonical version.");
    foreach(var entry454 in new[]{lab454,oldTask454,oldVerify454})
    {
        var evidence454=entry454["evidence"]!.AsArray().Select(x=>(string)x!).ToArray();
        if((string?)entry454["status"]!=(target454?"done":"in_progress") ||
            !evidence454.SequenceEqual(target454?new[]{receipt454}:Array.Empty<string>(),StringComparer.Ordinal))
            throw new InvalidOperationException("RS454 closure reconciliation.");
        entry454["status"]="done";
        entry454["evidence"]=Strings454(receipt454);
    }
    foreach(var entry454 in new[]{next454,task454,red454})
    {
        if((string?)entry454["status"]!=(target454?"ready":"planned") || entry454["evidence"]!.AsArray().Count!=0)
            throw new InvalidOperationException("RS454 readiness reconciliation.");
        entry454["status"]="ready";
    }
    var priorFiles454=next454["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var additions454=new[]{"docs/planning/decisions/m12-compatibility-budget-red-rs454.md","docs/engineering/ProbeM12CompatibilityRed.cs","docs/engineering/fixtures/M12CompatibilityOracleConsumer.cs"};
    var commands454=next454["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(target454)
    {
        if(additions454.Any(x=>priorFiles454.Count(y=>y==x)!=1) || commands454.Count(x=>x=="dotnet run --file docs/engineering/ProbeM12CompatibilityRed.cs -- --check")!=1 ||
            (string?)lab454["readiness"]!="RS453 durable closure reconciled: RED, GREEN, bounded Verification, task and C02 done. Root coverage evidence is retained with incomplete independent line/branch detail; no optimization or full-solution claim." || (string?)next454["refinement"]!="Reuse the pinned RS440 Quantities and Statistics binaries and the existing isolated locked net11 consumer recipe. Test the ambiguous multiplication product bit boundary against an independent integer oracle, with exact in-budget controls, existing typed Int64 refusal precedence and finite streaming moment/atomic overflow controls. Preserve historical replay and Discovery obligations." ||
            (string?)next454["readiness"]!="RS453 C03/T1/RED readiness reconciled; RS454 activates native RED and targets the suspected multiplication boundary observation. No repair, new API, budget widening or compatibility certification before actual evidence.")
            throw new InvalidOperationException("RS454 canonical target.");
    }
    else
    {
        if(additions454.Any(x=>priorFiles454.Contains(x,StringComparer.Ordinal)) || commands454.Contains("dotnet run --file docs/engineering/ProbeM12CompatibilityRed.cs -- --check",StringComparer.Ordinal))
            throw new InvalidOperationException("RS454 unexpected preexisting RED material.");
        next454["files"]=Strings454(priorFiles454.Concat(additions454).ToArray());
        next454["commands"]=Strings454(commands454.Append("dotnet run --file docs/engineering/ProbeM12CompatibilityRed.cs -- --check").ToArray());
        lab454["readiness"]="RS453 durable closure reconciled: RED, GREEN, bounded Verification, task and C02 done. Root coverage evidence is retained with incomplete independent line/branch detail; no optimization or full-solution claim.";
        next454["refinement"]="Reuse the pinned RS440 Quantities and Statistics binaries and the existing isolated locked net11 consumer recipe. Test the ambiguous multiplication product bit boundary against an independent integer oracle, with exact in-budget controls, existing typed Int64 refusal precedence and finite streaming moment/atomic overflow controls. Preserve historical replay and Discovery obligations.";
        next454["readiness"]="RS453 C03/T1/RED readiness reconciled; RS454 activates native RED and targets the suspected multiplication boundary observation. No repair, new API, budget widening or compatibility certification before actual evidence.";
        doc["plan_version"]="0.1.217";
    }
    Exact(doc,Read("docs/planning/backlog.json"),"RS454 canonical reconciliation.");
    var native454=AtBaseline(pin454,".aura/workflow/plan/project.json");
    var nodes454=Objects(native454,"milestones").SelectMany(Walk).ToArray();
    Need(nodes454.Length==949 && done454.All(id=>S(nodes454.Single(x=>S(x,"id")==id),"state")=="done"),"C02 remains done.");
    foreach(var id454 in ready454)
    {
        var node454=nodes454.Single(x=>S(x,"id")==id454);
        Need(S(node454,"state")=="ready","C03 native readiness.");
        node454["state"]="in-progress";
    }
    Exact(native454,Read(".aura/workflow/plan/project.json"),"RS454 exact native activation.");
    Need(S(Canonical(doc).Single(x=>S(x,"id")=="M13-W01-C02"),"acceptance").Contains("Resolve MATH-XR-008",StringComparison.Ordinal),"Full API accounting remains deferred.");
    foreach(var path454 in new[]{"docs/planning/decisions/m12-compatibility-budget-red-rs454.md","docs/engineering/ProbeM12CompatibilityRed.cs","docs/engineering/fixtures/M12CompatibilityOracleConsumer.cs"}) Need(File.Exists(path454),"Missing compatibility RED material.");
    Console.WriteLine("MATH-RS454-COMPATIBILITY-ACTIVATION|C02=done|C03RED=in-progress|oracleObservation=pending|publication=false|PASS");
    return;
}
if (args is ["--m12-benchmark-verification-closure"])
{
    const string pin453="505f92ebea0fb5bccde880a88e7d00717da4cc03";
    const string receipt453=".aura/workflow/reports/RS452/attempt-001.json";
    var report453=Read(receipt453);
    var proof453=Read(".workflow/runs/RS452/preparation-proof.json");
    var failures453=report453["priorInvocationFailures"]!;
    Need(S(report453,"runId")=="RS452" && S(report453,"outcome")=="succeeded" &&
        (int?)report453["attempt"]==1 && S(report453["executor"]!,"toolVersion")=="0.1.82" &&
        (bool?)report453["correctionMode"]==false && (int?)failures453["count"]==1 &&
        (int?)failures453["preparationFailureCount"]==1 && (int?)failures453["allocatedAttemptFailureCount"]==0 &&
        (bool?)failures453["firstPassSucceeded"]==false && report453["boundaryViolations"]!.AsArray().Count==0 &&
        (bool?)proof453["payloadCompiled"]==true && (int?)proof453["rehearsedValidationCount"]==10,
        "RS452 corrected preselection lineage.");
    var transitions453=Objects(report453["progress"]!,"transitions").ToArray();
    Need(transitions453.Length==1 && S(transitions453[0],"id")=="M12-W01-C02-T1-V" &&
        S(transitions453[0],"beforeState")=="ready" && S(transitions453[0],"afterState")=="in-progress","RS452 activation only.");
    var focused453=Objects(report453,"validations").Single(x=>S(x,"Id")=="math-rs452-retained-benchmark-verification");
    Need((int?)focused453["ExitCode"]==0 && (bool?)focused453["TimedOut"]==false &&
        (bool?)focused453["Cancelled"]==false,"RS452 focused success.");
    var markers453=S(focused453,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r'))
        .Where(x=>x.StartsWith("MATH-RS452-",StringComparison.Ordinal)).ToArray();
    var ledger453=Read("docs/engineering/m12-benchmark-verification-evidence-rs452.json");
    Need(S(ledger453,"sourceResultCommit")==pin453 && S(ledger453,"reportPath")==receipt453 &&
        S(ledger453,"validationId")=="math-rs452-retained-benchmark-verification" &&
        markers453.Length==13 && markers453.SequenceEqual(Objects(ledger453,"markers").Select(x=>x.GetValue<string>()),StringComparer.Ordinal),
        "Exact verification marker projection.");
    Need(markers453.Count(x=>x.StartsWith("MATH-RS452-NEGATIVE|",StringComparison.Ordinal) && x.EndsWith("|PASS",StringComparison.Ordinal))==10 &&
        markers453.Contains("MATH-RS452-COVERAGE|assembly=dw.quantities|passed=9|physicalCopies=2|trxLinks=1|rootCounts=verified|uniqueClassLines=365|coveredClassLines=70|lineDetail=reconciled|classBranchCovered=0|classBranchTotal=0|branchDetail=limited-branch-mapping|PASS") &&
        markers453.Contains("MATH-RS452-COVERAGE|assembly=dw.tools.math.statistics|passed=26|physicalCopies=2|trxLinks=1|rootCounts=verified|uniqueClassLines=521|coveredClassLines=185|lineDetail=limited-overlap-or-method-only|classBranchCovered=0|classBranchTotal=0|branchDetail=limited-branch-mapping|PASS") &&
        markers453.Contains("MATH-RS452-RETAINED-VERIFICATION|samples=63|startupSamples=3|passed=35|coverageReports=2|lineDetailReconciled=1|branchDetailReconciled=0|negativeControls=10|artifactHashes=944|replay=false|publication=false|PASS"),"Bounded verification and limitations.");
    Need((int?)ledger453["lineDetailReconciled"]==1 && (int?)ledger453["branchDetailReconciled"]==0 &&
        (int?)ledger453["artifactHashes"]==944 && (bool?)ledger453["fullSolutionCoverage"]==false &&
        (bool?)ledger453["performanceImprovementClaimed"]==false && (bool?)ledger453["publication"]==false,
        "Nonclaims and limits.");
    var canonical453=AtBaseline(pin453,"docs/planning/backlog.json");
    Need(S(canonical453,"plan_version")=="0.1.215","Canonical source pin.");
    var lab453=Canonical(canonical453).Single(x=>S(x,"id")=="M12-W01-C02");
    var successor453=Canonical(canonical453).Single(x=>S(x,"id")=="M12-W01-C03");
    var verification453=Canonical(canonical453).Single(x=>S(x,"id")=="M12-W01-C02-T1-V");
    Need(S(lab453,"status")=="in_progress" && S(verification453,"status")=="in_progress" &&
        verification453["evidence"]!.AsArray().Count==0 && S(successor453,"status")=="planned","Lifecycle baseline.");
    foreach(var item453 in new[]{"docs/planning/decisions/m12-benchmark-verification-closure-rs453.md","docs/engineering/m12-benchmark-verification-evidence-rs452.json"})
    {
        Need(File.Exists(item453),"Missing closure evidence.");
        lab453["files"]!.AsArray().Add((JsonNode?)JsonValue.Create(item453));
    }
    successor453["files"]!.AsArray().Add((JsonNode?)JsonValue.Create("docs/planning/decisions/m12-benchmark-verification-closure-rs453.md"));
    lab453["refinement"]="RS452 independently qualified retained benchmark and coverage identities, 63 samples, three startups, 35 selected tests and ten negative controls. Coverage root counts are verified for both assemblies; Quantities line detail reconciles, Statistics has a one-line denominator discrepancy with overlap or method-only limitations, and branch detail is not independently reconstructable. RS453 targets bounded C02 closure without widening the accepted scope.";
    lab453["readiness"]="Verification evidence delivered by RS452; RS453 targets native Verification, task and C02 completion. Canonical closure awaits its durable receipt. No independent branch reconstruction, full-solution coverage, optimization or complete API claim.";
    successor453["refinement"]="Reuse existing exact and approximate numerical contracts, golden fingerprints, negative budget/overflow cases and historical API/Discovery witnesses. Establish the bounded compatibility baseline before changing any production hot path.";
    successor453["readiness"]="C03 remains canonically planned until durable RS453 closure is reconciled. Native readiness targets only C03 RED; author a focused compatibility and budget inventory/oracle in the next run.";
    canonical453["plan_version"]="0.1.216";
    Exact(canonical453,Read("docs/planning/backlog.json"),"RS453 canonical evidence delta only.");
    var native453=AtBaseline(pin453,".aura/workflow/plan/project.json");
    var nodes453=Objects(native453,"milestones").SelectMany(Walk).ToArray();
    Need(nodes453.Length==949,"Native node roster.");
    foreach(var id453 in new[]{"M12-W01-C02-T1-V","M12-W01-C02-T1","M12-W01-C02"})
    {
        var node453=nodes453.Single(x=>S(x,"id")==id453);
        Need(S(node453,"state")=="in-progress","Closure baseline "+id453);
        node453["state"]="done";
    }
    foreach(var id453 in new[]{"M12-W01-C03","M12-W01-C03-T1","M12-W01-C03-T1-R"})
    {
        var node453=nodes453.Single(x=>S(x,"id")==id453);
        Need(S(node453,"state")=="not-ready","Successor baseline "+id453);
        node453["state"]="ready";
    }
    Exact(native453,Read(".aura/workflow/plan/project.json"),"RS453 exact closure and readiness.");
    Need(S(Canonical(canonical453).Single(x=>S(x,"id")=="M13-W01-C02"),"acceptance").Contains("Resolve MATH-XR-008",StringComparison.Ordinal),"M13 full inventory gate.");
    Console.WriteLine("MATH-RS453-BOUNDED-CLOSURE|C02=done|C03RED=ready|samples=63|tests=35|rootReports=2|lineDetail=1|branchDetail=0|negativeControls=10|hashes=944|publication=false|PASS");
    return;
}
if (args is ["--m12-benchmark-verification"])
{
    const string result = "b148dac72aba76b21a198282612e9d81b835ec35";
    const string receipt = ".aura/workflow/reports/RS451/attempt-001.json";
    var delivered = Read(receipt);
    var proof = Read(".workflow/runs/RS451/preparation-proof.json");
    Need(S(delivered,"outcome")=="succeeded" && (int?)delivered["attempt"]==1 &&
        S(delivered["executor"]!,"toolVersion")=="0.1.82" &&
        (bool?)delivered["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        delivered["boundaryViolations"]!.AsArray().Count==0 &&
        (bool?)proof["payloadCompiled"]==true && (int?)proof["rehearsedValidationCount"]==10,
        "RS451 durable GREEN closure.");
    var transitions=Objects(delivered["progress"]!,"transitions").ToArray();
    Need(transitions.Length==2 && transitions.Any(x=>S(x,"id")=="M12-W01-C02-T1-G" && S(x,"afterState")=="done") &&
        transitions.Any(x=>S(x,"id")=="M12-W01-C02-T1-V" && S(x,"afterState")=="ready"),"RS451 exact scope.");
    var doc=AtBaseline(result,"docs/planning/backlog.json");
    var lab = doc["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M12-W01-C02")!;
    var task = lab["tasks"]!.AsArray().Single()!;
    var green = task["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M12-W01-C02-T1-G")!;
    var verify = task["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M12-W01-C02-T1-V")!;
    if ((string?)doc["plan_version"] == "0.1.214")
    {
        if ((string?)doc["plan_version"] != "0.1.214" || (string?)green["status"] != "in_progress" || (string?)verify["status"] != "planned" ||
            green["evidence"]!.AsArray().Count != 0 || verify["evidence"]!.AsArray().Count != 0)
            throw new InvalidOperationException("RS452 canonical baseline differs.");
        green["status"] = "done";
        green["evidence"]!.AsArray().Add(JsonValue.Create(".aura/workflow/reports/RS451/attempt-001.json"));
        verify["status"] = "in_progress";
        lab["files"]!.AsArray().Add(JsonValue.Create("docs/planning/decisions/m12-benchmark-verification-rs452.md"));
        lab["files"]!.AsArray().Add(JsonValue.Create("docs/engineering/VerifyM12RetainedBenchmark.cs"));
        lab["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check"));
        lab["refinement"] = "RS451 closed native GREEN and readied Verification. RS452 reconciles canonical GREEN evidence, activates Verification, and independently inspects retained raw measurements, source/lock/binary identity, coverage reports and focused TRX results. No replay, production changes or publication.";
        lab["readiness"] = "GREEN done; Verification in progress. Independent read-only qualification awaits the RS452 durable receipt. Complete API accounting remains M13-W01-C02; no optimization or solution-wide coverage claim.";
        doc["plan_version"] = "0.1.215";
    }
    else if ((string?)doc["plan_version"] != "0.1.215" || (string?)green["status"] != "done" ||
        green["evidence"]!.AsArray().Count != 1 || (string?)green["evidence"]![0] != ".aura/workflow/reports/RS451/attempt-001.json" ||
        (string?)verify["status"] != "in_progress" || verify["evidence"]!.AsArray().Count != 0 ||
        (string?)lab["refinement"] != "RS451 closed native GREEN and readied Verification. RS452 reconciles canonical GREEN evidence, activates Verification, and independently inspects retained raw measurements, source/lock/binary identity, coverage reports and focused TRX results. No replay, production changes or publication." || (string?)lab["readiness"] != "GREEN done; Verification in progress. Independent read-only qualification awaits the RS452 durable receipt. Complete API accounting remains M13-W01-C02; no optimization or solution-wide coverage claim." ||
        lab["files"]!.AsArray().Count(x => (string?)x == "docs/planning/decisions/m12-benchmark-verification-rs452.md") != 1 ||
        lab["files"]!.AsArray().Count(x => (string?)x == "docs/engineering/VerifyM12RetainedBenchmark.cs") != 1 ||
        lab["commands"]!.AsArray().Count(x => (string?)x == "dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check") != 1)
        throw new InvalidOperationException("RS452 canonical target differs.");
    Exact(doc,Read("docs/planning/backlog.json"),"RS452 canonical delta only.");
    var native452=AtBaseline(result,".aura/workflow/plan/project.json");
    var nodes=Objects(native452,"milestones").SelectMany(Walk).ToArray();
    var verifyNode=nodes.Single(x=>S(x,"id")=="M12-W01-C02-T1-V");
    Need(nodes.Length==949 && S(verifyNode,"state")=="ready" &&
        S(nodes.Single(x=>S(x,"id")=="M12-W01-C02-T1-G"),"state")=="done","Native baseline.");
    verifyNode["state"]="in-progress";
    Exact(native452,Read(".aura/workflow/plan/project.json"),"RS452 Verification activation only.");
    Need(S(Canonical(doc).Single(x=>S(x,"id")=="M13-W01-C02"),"acceptance").Contains("Resolve MATH-XR-008",StringComparison.Ordinal),"M13 gate.");
    foreach(var path in new[]{"docs/engineering/VerifyM12RetainedBenchmark.cs","docs/planning/decisions/m12-benchmark-verification-rs452.md"}) Need(File.Exists(path),"Missing verification material.");
    Console.WriteLine("MATH-RS452-VERIFICATION-ACTIVATION|green=done|verification=in-progress|artifactQualification=pending|publication=false|PASS");
    return;
}
if (args is ["--m12-benchmark-green-closure"])
{
    const string resultPin451="f6dd19cef9ecf9ad3480470e11dde78aa32b84c9";
    const string receipt451=".aura/workflow/reports/RS450/attempt-002.json";
    var expectedBacklog451=AtBaseline(resultPin451,"docs/planning/backlog.json");
    Need(S(expectedBacklog451,"plan_version")=="0.1.213","RS450 canonical pin.");
    var lab451=Canonical(expectedBacklog451).Single(x=>S(x,"id")=="M12-W01-C02");
    var green451=Canonical(expectedBacklog451).Single(x=>S(x,"id")=="M12-W01-C02-T1-G");
    var verification451=Canonical(expectedBacklog451).Single(x=>S(x,"id")=="M12-W01-C02-T1-V");
    Need(S(green451,"status")=="in_progress" && S(verification451,"status")=="planned" &&
        green451["evidence"]!.AsArray().Count==0 && verification451["evidence"]!.AsArray().Count==0,"Canonical GREEN boundary.");
    foreach(var path451 in new[]{"docs/planning/decisions/m12-benchmark-green-closure-rs451.md","docs/engineering/m12-benchmark-coverage-evidence-rs450.json"})
    {
        Need(File.Exists(path451),"Closure input missing.");
        lab451["files"]!.AsArray().Add(JsonValue.Create(path451));
    }
    lab451["refinement"]="RS449 qualified the bounded 63-sample timing/allocation and startup/memory baseline; RS450 attempt 002 qualified the 35 targeted tests, two actual line/branch coverage reports and exact measurement rehash. RS451 consolidates their durable evidence and targets native GREEN closure and Verification readiness. Independent retained-artifact, compatibility and boundary checks remain pending.";
    lab451["readiness"]="GREEN evidence delivered by RS449 and corrected RS450. RS451 targets native GREEN completion and Verification readiness; canonical lifecycle reconciliation awaits its durable receipt. No full-solution coverage, performance improvement or complete API claim.";
    expectedBacklog451["plan_version"]="0.1.214";
    Exact(expectedBacklog451,Read("docs/planning/backlog.json"),"RS451 canonical delta.");
    var expectedNative451=AtBaseline(resultPin451,".aura/workflow/plan/project.json");
    var nativeNodes451=Objects(expectedNative451,"milestones").SelectMany(Walk).ToArray();
    var nativeGreen451=nativeNodes451.Single(x=>S(x,"id")=="M12-W01-C02-T1-G");
    var nativeVerify451=nativeNodes451.Single(x=>S(x,"id")=="M12-W01-C02-T1-V");
    Need(nativeNodes451.Length==949 && S(nativeGreen451,"state")=="in-progress" &&
        S(nativeVerify451,"state")=="not-ready","Native closure baseline.");
    nativeGreen451["state"]="done";
    nativeVerify451["state"]="ready";
    Exact(expectedNative451,Read(".aura/workflow/plan/project.json"),"Only GREEN closure and Verification readiness admitted.");
    var delivered451=Read(receipt451);
    var proof451=Read(".workflow/runs/RS450/preparation-proof.json");
    var failures451=delivered451["priorInvocationFailures"]!;
    Need(S(delivered451,"runId")=="RS450" && S(delivered451,"outcome")=="succeeded" &&
        (int?)delivered451["attempt"]==2 && S(delivered451["executor"]!,"toolVersion")=="0.1.82" &&
        (bool?)delivered451["correctionMode"]==true && (int?)delivered451["correctionSourceAttempt"]==1 &&
        (int?)failures451["count"]==1 && (int?)failures451["preparationFailureCount"]==0 &&
        (int?)failures451["allocatedAttemptFailureCount"]==1 && (bool?)failures451["firstPassSucceeded"]==false &&
        delivered451["boundaryViolations"]!.AsArray().Count==0 &&
        delivered451["progress"]!["transitions"]!.AsArray().Count==0 &&
        (bool?)proof451["payloadCompiled"]==true && (int?)proof451["rehearsedValidationCount"]==10,"RS450 corrected durable lineage.");
    var focused451=delivered451["validations"]!.AsArray().Single(x=>S(x!,"Id")=="math-rs450-benchmark-coverage")!;
    Need((int?)focused451["ExitCode"]==0 && (bool?)focused451["TimedOut"]==false &&
        (bool?)focused451["Cancelled"]==false,"RS450 focused result.");
    var lines451=S(focused451,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries)
        .Select(x=>x.TrimEnd('\r')).Where(x=>x.StartsWith("MATH-RS450-",StringComparison.Ordinal)).ToArray();
    var evidence451=Read("docs/engineering/m12-benchmark-coverage-evidence-rs450.json");
    Need(lines451.Length==6 && lines451.SequenceEqual(evidence451["markers"]!.AsArray().Select(x=>(string)x!),StringComparer.Ordinal) &&
        S(evidence451,"sourceResultCommit")==resultPin451 && S(evidence451,"reportPath")==receipt451 &&
        (int?)evidence451["attempt"]==2 && (bool?)evidence451["firstPass"]==false &&
        (int?)evidence451["passed"]==35 && (int?)evidence451["assemblies"]==2 &&
        (bool?)evidence451["coverageQualified"]==true && (bool?)evidence451["measurementReplayed"]==false &&
        (bool?)evidence451["performanceImprovementClaimed"]==false && (bool?)evidence451["publication"]==false,
        "Coverage evidence projection.");
    var rows451=lines451.Where(x=>x.StartsWith("MATH-RS450-COVERAGE|",StringComparison.Ordinal))
        .Select(x=>JsonNode.Parse(x["MATH-RS450-COVERAGE|".Length..])!).ToArray();
    var ledgerRows451=evidence451["witnesses"]!.AsArray();
    Need(rows451.Length==2 && ledgerRows451.Count==2 &&
        rows451.Select((row,index)=>JsonNode.DeepEquals(row,ledgerRows451[index])).All(x=>x),"Exact coverage row projection.");
    var quantities451=rows451.Single(x=>S(x,"Assembly")=="dw.quantities");
    var statistics451=rows451.Single(x=>S(x,"Assembly")=="dw.tools.math.statistics");
    Need((int?)quantities451["Passed"]==9 && (int?)quantities451["LinesCovered"]==70 &&
        (int?)quantities451["LinesValid"]==365 && (int?)quantities451["BranchesCovered"]==20 &&
        (int?)quantities451["BranchesValid"]==204 &&
        (int?)statistics451["Passed"]==26 && (int?)statistics451["LinesCovered"]==185 &&
        (int?)statistics451["LinesValid"]==522 && (int?)statistics451["BranchesCovered"]==129 &&
        (int?)statistics451["BranchesValid"]==306,"Exact observed coverage counts.");
    Need(lines451.Count(x=>x.StartsWith("MATH-RS450-COVERAGE-ATTACHMENT|",StringComparison.Ordinal) &&
        x.Contains("physicalCopies=2|trxLinks=1|selected=vstest-announcement",StringComparison.Ordinal) &&
        x.EndsWith("|logicalReports=1|PASS",StringComparison.Ordinal))==2 &&
        lines451.Any(x=>x.Contains("recomputed=true|replayed=false|PASS",StringComparison.Ordinal)) &&
        lines451.Any(x=>x.Contains("assemblies=2|passed=35|lineBranchDenominators=observed|measurementReplayed=false|audit=true|publication=false|PASS",StringComparison.Ordinal)),
        "Coverage attachment and measurement evidence.");
    var measurements451=Read("docs/engineering/m12-benchmark-measurement-evidence-rs449.json");
    Need(S(measurements451,"reportSha256")==S(evidence451,"measurementReportSha256") &&
        (int?)measurements451["samples"]==63 && (int?)measurements451["startupSamples"]==3 &&
        (bool?)measurements451["performanceImprovementClaimed"]==false,"Measurement evidence retained.");
    Need(S(Canonical(expectedBacklog451).Single(x=>S(x,"id")=="M13-W01-C02"),"acceptance")
        .Contains("Resolve MATH-XR-008",StringComparison.Ordinal),"Full inventory gate retained.");
    Console.WriteLine("MATH-RS451-GREEN-CLOSURE|measurementSamples=63|startupSamples=3|passed=35|coverageReports=2|nativeGreen=done|nativeVerification=ready|independentVerification=false|PASS");
    return;
}
if (args is ["--m12-benchmark-coverage-green"])
{
    const string resultPin450="6d82ca8b6f336a9bdb785f63647b5425fc719b0e";
    const string receipt450=".aura/workflow/reports/RS449/attempt-001.json";
    var expectedBacklog450=AtBaseline(resultPin450,"docs/planning/backlog.json");
    Need(S(expectedBacklog450,"plan_version")=="0.1.212","RS449 canonical pin.");
    var lab450=Canonical(expectedBacklog450).Single(x=>S(x,"id")=="M12-W01-C02");
    var green450=Canonical(expectedBacklog450).Single(x=>S(x,"id")=="M12-W01-C02-T1-G");
    Need(S(green450,"status")=="ready" && green450["evidence"]!.AsArray().Count==0,"GREEN reconciliation baseline.");
    green450["status"]="in_progress";
    foreach(var path450 in new[]{"docs/planning/decisions/m12-benchmark-coverage-green-rs450.md","docs/engineering/m12-benchmark-measurement-evidence-rs449.json","docs/engineering/ProbeM12BenchmarkCoverage.cs"})
    {
        Need(File.Exists(path450),"Coverage input missing.");
        lab450["files"]!.AsArray().Add(JsonValue.Create(path450));
    }
    lab450["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/engineering/ProbeM12BenchmarkCoverage.cs -- --check"));
    lab450["refinement"]="RS449 delivered the first bounded repeated timing/allocation and startup/memory baseline after one preparation correction. RS450 reconciles GREEN activation, preserves and rehashes the exact retained measurement report, and targets focused collector execution against the pinned Quantities/Statistics test graph. Independent verification and GREEN closure remain pending.";
    lab450["readiness"]="GREEN in progress; RS449 measurement evidence reconciled, coverage measurement awaits actual RS450 focused validation. No speed improvement, full solution coverage, or complete API claim.";
    expectedBacklog450["plan_version"]="0.1.213";
    Exact(expectedBacklog450,Read("docs/planning/backlog.json"),"RS450 canonical delta.");
    Exact(AtBaseline(resultPin450,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"Native GREEN remains active.");
    var delivered450=Read(receipt450);
    var proof450=Read(".workflow/runs/RS449/preparation-proof.json");
    var failures450=delivered450["priorInvocationFailures"]!;
    var moves450=delivered450["progress"]!["transitions"]!.AsArray();
    Need(S(delivered450,"runId")=="RS449" && S(delivered450,"outcome")=="succeeded" &&
        (int?)delivered450["attempt"]==1 && S(delivered450["executor"]!,"toolVersion")=="0.1.82" &&
        (bool?)delivered450["correctionMode"]==false && (int?)failures450["count"]==1 &&
        (int?)failures450["preparationFailureCount"]==1 && (int?)failures450["allocatedAttemptFailureCount"]==0 &&
        (bool?)failures450["firstPassSucceeded"]==false && delivered450["boundaryViolations"]!.AsArray().Count==0 &&
        (bool?)proof450["payloadCompiled"]==true && (int?)proof450["rehearsedValidationCount"]==10 &&
        moves450.Count==1 && S(moves450[0]!,"id")=="M12-W01-C02-T1-G" &&
        S(moves450[0]!,"beforeState")=="ready" && S(moves450[0]!,"afterState")=="in-progress","RS449 durable lineage.");
    var focused450=delivered450["validations"]!.AsArray().Single(x=>S(x!,"Id")=="math-rs449-benchmark-measurements")!;
    Need((int?)focused450["ExitCode"]==0 && (bool?)focused450["TimedOut"]==false &&
        (bool?)focused450["Cancelled"]==false,"RS449 focused measurement success.");
    var lines450=S(focused450,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r'))
        .Where(x=>x.StartsWith("MATH-RS449-",StringComparison.Ordinal)).ToArray();
    var ledger450=Read("docs/engineering/m12-benchmark-measurement-evidence-rs449.json");
    Need(S(ledger450,"sourceResultCommit")==resultPin450 && S(ledger450,"reportPath")==receipt450 &&
        lines450.Length==5 && lines450.SequenceEqual(ledger450["markers"]!.AsArray().Select(x=>(string)x!),StringComparer.Ordinal) &&
        (int?)ledger450["samples"]==63 && (int?)ledger450["startupSamples"]==3 &&
        ledger450["summaries"]!.AsArray().Count==3 && (bool?)ledger450["coverageQualified"]==false &&
        (bool?)ledger450["performanceImprovementClaimed"]==false && (bool?)ledger450["publication"]==false &&
        lines450.Any(x=>x.Contains("samples=63|startupSamples=3|audit=true|coverageQualified=false|publication=false|PASS",StringComparison.Ordinal)),
        "Measurement evidence projection.");
    Console.WriteLine("MATH-RS450-GREEN-COVERAGE|measurements=retained|samples=63|nativeGreen=in-progress|coverage=pending-focused|PASS");
    return;
}
if (args is ["--m12-benchmark-green-measurement"])
{
    const string resultPin449="b5cbbfa7c117bdb58a973b0bc3669f2632d789dc";
    const string receipt449=".aura/workflow/reports/RS448/attempt-001.json";
    var expectedBacklog449=AtBaseline(resultPin449,"docs/planning/backlog.json");
    Need(S(expectedBacklog449,"plan_version")=="0.1.211","RS448 canonical pin.");
    var lab449=Canonical(expectedBacklog449).Single(x=>S(x,"id")=="M12-W01-C02");
    var red449=Canonical(expectedBacklog449).Single(x=>S(x,"id")=="M12-W01-C02-T1-R");
    var green449=Canonical(expectedBacklog449).Single(x=>S(x,"id")=="M12-W01-C02-T1-G");
    Need(S(red449,"status")=="in_progress" && S(green449,"status")=="planned" &&
        red449["evidence"]!.AsArray().Count==0 && green449["evidence"]!.AsArray().Count==0,"Canonical lifecycle baseline.");
    red449["status"]="done";
    red449["evidence"]=new JsonArray(JsonValue.Create(receipt449));
    green449["status"]="ready";
    foreach(var path449 in new[]{"docs/planning/decisions/m12-benchmark-measurement-green-rs449.md","tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj","tools/dw.tools.math.benchmarks/Program.cs","tools/dw.tools.math.benchmarks/packages.lock.json","docs/engineering/ProbeM12BenchmarkMeasurements.cs"})
    {
        Need(File.Exists(path449),"Benchmark input missing.");
        lab449["files"]!.AsArray().Add(JsonValue.Create(path449));
    }
    lab449["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/engineering/ProbeM12BenchmarkMeasurements.cs -- --check"));
    lab449["refinement"]="RS448 RED closure is reconciled. RS449 activates GREEN and delivers an isolated locked nonpackable benchmark project plus focused measurement validation for exact rational multiplication, finite Type7 median and streaming moments. Coverage execution and independent verification remain separate.";
    lab449["readiness"]="RED done, GREEN ready reconciled from RS448; native GREEN activation and actual benchmark measurements require the RS449 durable receipt. No performance improvement or coverage qualification claimed.";
    expectedBacklog449["plan_version"]="0.1.212";
    Exact(expectedBacklog449,Read("docs/planning/backlog.json"),"RS449 canonical delta.");
    var expectedNative449=AtBaseline(resultPin449,".aura/workflow/plan/project.json");
    var nodes449=Objects(expectedNative449,"milestones").SelectMany(Walk).ToArray();
    Need(nodes449.Length==949 && S(nodes449.Single(x=>S(x,"id")=="M12-W01-C02-T1-R"),"state")=="done","Native RED closure.");
    var nativeGreen449=nodes449.Single(x=>S(x,"id")=="M12-W01-C02-T1-G");
    Need(S(nativeGreen449,"state")=="ready","GREEN readiness baseline.");
    nativeGreen449["state"]="in-progress";
    Exact(expectedNative449,Read(".aura/workflow/plan/project.json"),"Only GREEN activation admitted.");
    var delivered449=Read(receipt449);
    var proof449=Read(".workflow/runs/RS448/preparation-proof.json");
    var moves449=delivered449["progress"]!["transitions"]!.AsArray();
    Need(S(delivered449,"runId")=="RS448" && S(delivered449,"outcome")=="succeeded" &&
        (int?)delivered449["attempt"]==1 && S(delivered449["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)delivered449["priorInvocationFailures"]!["count"]==0 &&
        (bool?)delivered449["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        delivered449["boundaryViolations"]!.AsArray().Count==0 &&
        (bool?)proof449["payloadCompiled"]==true && (int?)proof449["rehearsedValidationCount"]==10 &&
        moves449.Count==2,"RS448 durable result.");
    var redMove449=moves449.Single(x=>S(x!,"id")=="M12-W01-C02-T1-R")!;
    var greenMove449=moves449.Single(x=>S(x!,"id")=="M12-W01-C02-T1-G")!;
    Need(S(redMove449,"beforeState")=="in-progress" && S(redMove449,"afterState")=="done" &&
        (bool?)redMove449["completed"]==true && S(greenMove449,"beforeState")=="not-ready" &&
        S(greenMove449,"afterState")=="ready" && (bool?)greenMove449["completed"]==false,"RS448 transition lineage.");
    var toolProject449=System.Xml.Linq.XDocument.Load("tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj");
    Need(toolProject449.Descendants("IsPackable").Single().Value=="false" &&
        toolProject449.Descendants("RestorePackagesWithLockFile").Single().Value=="true" &&
        toolProject449.Descendants("NuGetAudit").Single().Value=="true" &&
        !toolProject449.Descendants("PackageReference").Any() &&
        toolProject449.Descendants("ProjectReference").Select(x=>(string)x.Attribute("Include")!).ToHashSet(StringComparer.Ordinal)
            .SetEquals(new[]{"../../src/projects/dw.quantities/dw.quantities.csproj","../../src/projects/dw.tools.math.statistics/dw.tools.math.statistics.csproj"}),"Tool project boundary.");
    var toolLock449=Read("tools/dw.tools.math.benchmarks/packages.lock.json")["dependencies"]!["net11.0"]!.AsObject();
    Need(toolLock449.Count==2 && toolLock449.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal)
        .SetEquals(new[]{"dw.quantities","dw.tools.math.statistics"}) &&
        toolLock449.All(x=>S(x.Value!,"type")=="Project"),"Tool project-only lock.");
    Need(!File.ReadAllText("dw.tools.math.slnx").Contains("dw.tools.math.benchmarks",StringComparison.Ordinal),"Maintained solution must not include benchmark tool.");
    Console.WriteLine("MATH-RS449-GREEN-ACTIVE|nativeRed=done|nativeGreen=in-progress|tool=nonpackable|projectReferences=2|measurements=pending-focused|coverageQualified=false|PASS");
    return;
}
if (args is ["--m12-benchmark-red-closure"])
{
    const string resultPin448="ebb33a5aa6538cc86fb6066ca843d2a30fa0b632";
    const string receipt448=".aura/workflow/reports/RS447/attempt-002.json";
    var expectedBacklog448=AtBaseline(resultPin448,"docs/planning/backlog.json");
    Need(S(expectedBacklog448,"plan_version")=="0.1.210","RS447 canonical pin.");
    var nodes448=Canonical(expectedBacklog448).ToArray();
    var activeIds448=new[]{"M12-W01-C02","M12-W01-C02-T1","M12-W01-C02-T1-R"};
    foreach(var id448 in activeIds448)
    {
        var entry448=nodes448.Single(x=>S(x,"id")==id448);
        Need(S(entry448,"status")=="ready" && entry448["evidence"]!.AsArray().Count==0,"Canonical activation baseline.");
        entry448["status"]="in_progress";
    }
    var lab448=nodes448.Single(x=>S(x,"id")=="M12-W01-C02");
    foreach(var path448 in new[]{"docs/planning/decisions/m12-benchmark-red-closure-rs448.md","docs/engineering/m12-benchmark-red-evidence-rs447.json"})
    {
        Need(File.Exists(path448),"Closure input missing.");
        lab448["files"]!.AsArray().Add(JsonValue.Create(path448));
    }
    lab448["refinement"]="RS447 attempt 002 qualifies three independent numerical oracles, five negative controls and exact retained signed collector package identity via NuGet contentHash and locked audited restore. RS448 reconciles RED activation and targets RED closure and GREEN readiness. Actual measurements and line/branch coverage remain pending.";
    lab448["readiness"]="RS447 corrected durable oracle and collector intake evidence reconciled. RS448 targets native RED completion and GREEN readiness; canonical lifecycle reconciliation awaits the durable receipt. No benchmark or coverage qualification claimed.";
    expectedBacklog448["plan_version"]="0.1.211";
    Exact(expectedBacklog448,Read("docs/planning/backlog.json"),"RS448 canonical delta.");
    var expectedNative448=AtBaseline(resultPin448,".aura/workflow/plan/project.json");
    var nativeNodes448=Objects(expectedNative448,"milestones").SelectMany(Walk).ToArray();
    var red448=nativeNodes448.Single(x=>S(x,"id")=="M12-W01-C02-T1-R");
    var green448=nativeNodes448.Single(x=>S(x,"id")=="M12-W01-C02-T1-G");
    Need(nativeNodes448.Length==949 && S(red448,"state")=="in-progress" && S(green448,"state")=="not-ready","Native closure baseline.");
    red448["state"]="done";
    green448["state"]="ready";
    Exact(expectedNative448,Read(".aura/workflow/plan/project.json"),"Only RED closure and GREEN readiness admitted.");
    var delivered448=Read(receipt448);
    var proof448=Read(".workflow/runs/RS447/preparation-proof.json");
    var failures448=delivered448["priorInvocationFailures"]!;
    var moves448=delivered448["progress"]!["transitions"]!.AsArray();
    Need(S(delivered448,"runId")=="RS447" && S(delivered448,"outcome")=="succeeded" &&
        (int?)delivered448["attempt"]==2 && S(delivered448["executor"]!,"toolVersion")=="0.1.82" &&
        (bool?)delivered448["correctionMode"]==true && (int?)delivered448["correctionSourceAttempt"]==1 &&
        (int?)failures448["count"]==1 && (int?)failures448["preparationFailureCount"]==0 &&
        (int?)failures448["allocatedAttemptFailureCount"]==1 && (bool?)failures448["firstPassSucceeded"]==false &&
        delivered448["boundaryViolations"]!.AsArray().Count==0 &&
        (bool?)proof448["payloadCompiled"]==true && (int?)proof448["rehearsedValidationCount"]==10 &&
        moves448.Count==3 && moves448.Select(x=>S(x!,"id")).ToHashSet(StringComparer.Ordinal).SetEquals(activeIds448) &&
        moves448.All(x=>S(x!,"beforeState")=="ready" && S(x!,"afterState")=="in-progress" && (bool?)x!["completed"]==false),"RS447 corrected result.");
    var focused448=delivered448["validations"]!.AsArray().Single(x=>S(x!,"Id")=="math-rs447-benchmark-red-oracles")!;
    Need((int?)focused448["ExitCode"]==0 && (bool?)focused448["TimedOut"]==false &&
        (bool?)focused448["Cancelled"]==false,"RS447 focused success.");
    var lines448=S(focused448,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r'))
        .Where(x=>x.StartsWith("MATH-RS447-",StringComparison.Ordinal)).ToArray();
    var evidence448=Read("docs/engineering/m12-benchmark-red-evidence-rs447.json");
    Need(S(evidence448,"sourceResultCommit")==resultPin448 && S(evidence448,"reportPath")==receipt448 &&
        (int?)evidence448["attempt"]==2 && (bool?)evidence448["firstPass"]==false &&
        (int?)evidence448["oracles"]==3 && (int?)evidence448["negativeControls"]==5 &&
        lines448.Length==6 && lines448.SequenceEqual(evidence448["markers"]!.AsArray().Select(x=>(string)x!),StringComparer.Ordinal) &&
        lines448.Any(x=>x.Contains("oracles=3|negativeControls=5|PASS",StringComparison.Ordinal)) &&
        lines448.Any(x=>x.Contains("rawEqualsContent=false|signatureEntry=present",StringComparison.Ordinal) &&
            x.Contains("restoredBytes=PASS|lockedRestore=PASS|audit=true|PASS",StringComparison.Ordinal)) &&
        lines448.Any(x=>x.Contains("archive=nuget-content-hash-matched",StringComparison.Ordinal) &&
            x.Contains("collectOption=observed|settingsOption=observed|collectorExecuted=false|coverageQualified=false|PASS",StringComparison.Ordinal)) &&
        (bool?)evidence448["coverageQualified"]==false && (bool?)evidence448["benchmarksExecuted"]==false &&
        (bool?)evidence448["publication"]==false,"RED evidence projection.");
    Need(S(nodes448.Single(x=>S(x,"id")=="M13-W01-C02"),"acceptance").Contains("Resolve MATH-XR-008",StringComparison.Ordinal),"M13 gate retained.");
    Console.WriteLine("MATH-RS448-RED-CLOSURE|oracles=3|negativeControls=5|collectorIdentity=qualified|nativeRed=done|nativeGreen=ready|benchmarksExecuted=false|coverageQualified=false|PASS");
    return;
}
if (args is ["--m12-benchmark-red-active"])
{
    const string resultPin447="5657b3a69075226d51f2b92ba892e360a45998d0";
    const string receipt447=".aura/workflow/reports/RS446/attempt-001.json";
    var expectedBacklog447=AtBaseline(resultPin447,"docs/planning/backlog.json");
    Need(S(expectedBacklog447,"plan_version")=="0.1.209","RS446 canonical pin.");
    var canonical447=Canonical(expectedBacklog447).ToArray();
    var closedIds447=new[]{"M12-W01-C01","M12-W01-C01-T1","M12-W01-C01-T1-C"};
    var readyIds447=new[]{"M12-W01-C02","M12-W01-C02-T1","M12-W01-C02-T1-R"};
    foreach(var id447 in closedIds447)
    {
        var item447=canonical447.Single(x=>S(x,"id")==id447);
        Need(S(item447,"status")=="in_progress" && item447["evidence"]!.AsArray().Count==0,"Closure reconciliation baseline.");
        item447["status"]="done";
        item447["evidence"]=new JsonArray(JsonValue.Create(receipt447));
    }
    foreach(var id447 in readyIds447)
    {
        var item447=canonical447.Single(x=>S(x,"id")==id447);
        Need(S(item447,"status")=="planned" && item447["evidence"]!.AsArray().Count==0,"Readiness reconciliation baseline.");
        item447["status"]="ready";
    }
    var inventory447=canonical447.Single(x=>S(x,"id")=="M12-W01-C01");
    var lab447=canonical447.Single(x=>S(x,"id")=="M12-W01-C02");
    inventory447["readiness"]="RS446 durable closure reconciled: Question, bounded Observation, Decision, task and C01 are done. Full externally visible API accounting remains deferred to M13-W01-C02.";
    foreach(var path447 in new[]{"docs/planning/decisions/m12-benchmark-oracle-red-rs447.md","docs/engineering/ProbeM12BenchmarkLaboratoryRed.cs","docs/engineering/fixtures/M12BenchmarkOracleConsumer.cs"})
    {
        Need(File.Exists(path447),"RED input absent.");
        lab447["files"]!.AsArray().Add(JsonValue.Create(path447));
    }
    lab447["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/engineering/ProbeM12BenchmarkLaboratoryRed.cs -- --check"));
    lab447["refinement"]="Reuse exact retained RS440 Quantities and Statistics assemblies with independently rehashed pinned inputs and an isolated locked net11 engineering consumer. Qualify positive exact/approximate oracles, wrong-result rejection and bounded refusals; observe existing collector and runner availability without claiming coverage. GREEN measurement instrumentation and branch evidence remain pending.";
    lab447["readiness"]="RS446 C02/T1/RED readiness reconciled. RS447 activates native RED and targets independent numerical oracle, refusal and collector intake evidence; no measurement or coverage success claimed before the focused result.";
    expectedBacklog447["plan_version"]="0.1.210";
    Exact(expectedBacklog447,Read("docs/planning/backlog.json"),"RS447 canonical delta.");
    var expectedNative447=AtBaseline(resultPin447,".aura/workflow/plan/project.json");
    var nodes447=Objects(expectedNative447,"milestones").SelectMany(Walk).ToArray();
    Need(nodes447.Length==949 && closedIds447.All(id447=>S(nodes447.Single(x=>S(x,"id")==id447),"state")=="done"),"Native closure baseline.");
    foreach(var id447 in readyIds447)
    {
        var item447=nodes447.Single(x=>S(x,"id")==id447);
        Need(S(item447,"state")=="ready","Native readiness baseline.");
        item447["state"]="in-progress";
    }
    Exact(expectedNative447,Read(".aura/workflow/plan/project.json"),"Only C02 RED activation admitted.");
    var delivered447=Read(receipt447);
    var proof447=Read(".workflow/runs/RS446/preparation-proof.json");
    var moves447=delivered447["progress"]!["transitions"]!.AsArray();
    Need(S(delivered447,"runId")=="RS446" && S(delivered447,"outcome")=="succeeded" &&
        (int?)delivered447["attempt"]==1 && S(delivered447["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)delivered447["priorInvocationFailures"]!["count"]==0 &&
        (bool?)delivered447["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        delivered447["boundaryViolations"]!.AsArray().Count==0 &&
        (bool?)proof447["payloadCompiled"]==true && (int?)proof447["rehearsedValidationCount"]==10 &&
        moves447.Count==6,"RS446 durable result.");
    foreach(var id447 in closedIds447.Concat(readyIds447))
    {
        var move447=moves447.Single(x=>S(x!,"id")==id447)!;
        bool completed447=closedIds447.Contains(id447,StringComparer.Ordinal);
        Need(S(move447,"beforeState")== (completed447?"in-progress":"not-ready") &&
            S(move447,"afterState")== (completed447?"done":"ready") &&
            (bool?)move447["completed"]==completed447,"RS446 exact transition.");
    }
    var protocol447=Read("docs/engineering/m12-benchmark-laboratory-protocol-rs445.json");
    Need(S(protocol447,"status")=="specified-not-executed" && S(protocol447,"fullInventoryDeferredTo")=="M13-W01-C02" &&
        protocol447["workloads"]!.AsArray().Count==3 && !Directory.Exists("tools/dw.tools.math.benchmarks"),"RED missing harness and protocol boundary.");
    var evaluated447=Read("docs/engineering/m12-evaluated-project-evidence-rs439.json");
    var buildPin447=Read("docs/engineering/m12-pinned-assembly-evidence-rs440.json");
    Need(evaluated447["buildInputs"]!.AsArray().Count==294 && buildPin447["assemblies"]!.AsArray().Count==13 &&
        S(evaluated447,"sourceCommit")==S(buildPin447,"sourceCommit"),"Source and assembly pin.");
    Console.WriteLine("MATH-RS447-RED-ACTIVE|canonicalClosed=3|canonicalReadied=3|nativeActivated=3|oracles=pending-focused|coverageQualified=false|PASS");
    return;
}
if (args is ["--m12-inventory-closure"])
{
    const string resultPin446="337ffa1898646651530d90e4be3acfb17766b0fb";
    const string receipt446=".aura/workflow/reports/RS445/attempt-001.json";
    const string closure446="docs/planning/decisions/m12-bounded-inventory-closure-and-benchmark-red-rs446.md";
    var expectedBacklog446=AtBaseline(resultPin446,"docs/planning/backlog.json");
    Need(S(expectedBacklog446,"plan_version")=="0.1.208","RS445 canonical pin.");
    var inventory446=Canonical(expectedBacklog446).Single(x=>S(x,"id")=="M12-W01-C01");
    var decision446=Canonical(expectedBacklog446).Single(x=>S(x,"id")=="M12-W01-C01-T1-C");
    var observation446=Canonical(expectedBacklog446).Single(x=>S(x,"id")=="M12-W01-C01-T1-B");
    var lab446=Canonical(expectedBacklog446).Single(x=>S(x,"id")=="M12-W01-C02");
    Need(S(decision446,"status")=="ready" && decision446["evidence"]!.AsArray().Count==0 &&
        S(observation446,"status")=="done" && S(lab446,"status")=="planned" &&
        File.Exists(closure446),"Canonical Decision activation baseline.");
    decision446["status"]="in_progress";
    foreach(var chunk446 in new[]{inventory446,lab446})
        chunk446["files"]!.AsArray().Add(JsonValue.Create(closure446));
    inventory446["refinement"]="RS437-RS445 provide the bounded engineering inventory and successor decision. Complete externally visible API accounting remains an explicit M13-W01-C02 acceptance condition. Preserve the original incomplete evidence and all historical qualifications.";
    inventory446["readiness"]="RS445 Decision activation reconciled; RS446 targets closure of Decision, T1 and C01 under the owner-approved bounded baseline, then native C02 RED readiness. Canonical closure and successor readiness await durable RS446 evidence.";
    lab446["refinement"]="First RED slice: establish the missing harness boundary and qualify independent numerical positive/refusal and deliberately wrong-result oracles against the three existing API families using an isolated, locked net11 engineering consumer. Inspect actual coverage collector support separately; GREEN delivers measurement instrumentation and coverage qualification, then independent Verification. No production changes.";
    lab446["readiness"]="C02 remains canonically planned until RS446 delivery is reconciled. Native RED readiness targets the exact bounded engineering recipe in the RS446 closure record; the next controlled run must author and execute that RED probe, without claiming benchmark or coverage success.";
    expectedBacklog446["plan_version"]="0.1.209";
    Exact(expectedBacklog446,Read("docs/planning/backlog.json"),"RS446 canonical delta.");
    var expectedNative446=AtBaseline(resultPin446,".aura/workflow/plan/project.json");
    var nodes446=Objects(expectedNative446,"milestones").SelectMany(Walk).ToArray();
    Need(nodes446.Length==949,"Native roster.");
    foreach(var id446 in new[]{"M12-W01-C01-T1-C","M12-W01-C01-T1","M12-W01-C01"})
    {
        var closing446=nodes446.Single(x=>S(x,"id")==id446);
        Need(S(closing446,"state")=="in-progress","Closure baseline "+id446);
        closing446["state"]="done";
    }
    foreach(var id446 in new[]{"M12-W01-C02","M12-W01-C02-T1","M12-W01-C02-T1-R"})
    {
        var opening446=nodes446.Single(x=>S(x,"id")==id446);
        Need(S(opening446,"state")=="not-ready","Successor readiness baseline "+id446);
        opening446["state"]="ready";
    }
    Exact(expectedNative446,Read(".aura/workflow/plan/project.json"),"Only C01 closure and C02 RED readiness admitted.");
    var delivered446=Read(receipt446);
    var proof446=Read(".workflow/runs/RS445/preparation-proof.json");
    var moves446=delivered446["progress"]!["transitions"]!.AsArray();
    Need(S(delivered446,"runId")=="RS445" && S(delivered446,"outcome")=="succeeded" &&
        (int?)delivered446["attempt"]==1 && S(delivered446["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)delivered446["priorInvocationFailures"]!["count"]==0 &&
        (bool?)delivered446["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        delivered446["boundaryViolations"]!.AsArray().Count==0 &&
        (bool?)proof446["payloadCompiled"]==true && (int?)proof446["rehearsedValidationCount"]==10 &&
        moves446.Count==1 && S(moves446[0]!,"id")=="M12-W01-C01-T1-C" &&
        S(moves446[0]!,"beforeState")=="ready" && S(moves446[0]!,"afterState")=="in-progress" &&
        (bool?)moves446[0]!["completed"]==false,"RS445 durable Decision activation.");
    var baseline446=Read("docs/engineering/m12-inventory-frontier-rs443.json");
    var declarations446=Read("docs/engineering/m12-bounded-declaration-evidence-rs441.json");
    var protocol446=Read("docs/engineering/m12-benchmark-laboratory-protocol-rs445.json");
    Need(baseline446["assemblies"]!.AsArray().Count==13 && baseline446["dispositions"]!.AsArray().Count==13 &&
        (bool?)baseline446["completeInventory"]==false &&
        (int?)declarations446["totals"]!["reportedTypes"]==367 &&
        (int?)declarations446["totals"]!["publicMethods"]==2531 &&
        (int?)declarations446["totals"]!["publicMembers"]==1526 &&
        S(protocol446,"status")=="specified-not-executed" &&
        S(protocol446,"destination")=="M12-W01-C02" && S(protocol446,"fullInventoryDeferredTo")=="M13-W01-C02" &&
        protocol446["workloads"]!.AsArray().Count==3,"Bounded inventory and successor protocol.");
    var deferral446=Canonical(expectedBacklog446).Single(x=>S(x,"id")=="M13-W01-C02");
    Need(S(deferral446,"status")=="planned" && S(deferral446,"acceptance").Contains("Resolve MATH-XR-008",StringComparison.Ordinal) &&
        S(deferral446,"acceptance").Contains("before Discovery admission",StringComparison.Ordinal),"M13 full inventory gate preserved.");
    var closureText446=File.ReadAllText(closure446);
    Need(closureText446.Contains("dotnet run --file docs/engineering/ProbeM12BenchmarkLaboratoryRed.cs -- --check",StringComparison.Ordinal) &&
        closureText446.Contains("Microsoft.CodeCoverage 18.10.1",StringComparison.Ordinal) &&
        closureText446.Contains("20480/4095",StringComparison.Ordinal),"Exact successor recipe.");
    Console.WriteLine("MATH-RS446-INVENTORY-CLOSURE|nativeClosed=3|nativeReadied=3|benchmarkRed=ready|completeInventory=false|benchmarksExecuted=false|PASS");
    return;
}
if (args is ["--m12-benchmark-direction"])
{
    const string resultPin445="74fc068e65f7e025e83c2296648a098fbaa7916e";
    const string receipt445=".aura/workflow/reports/RS444/attempt-001.json";
    const string decisionPath445="docs/planning/decisions/m12-engineering-baseline-and-benchmark-direction-rs445.md";
    const string protocolPath445="docs/engineering/m12-benchmark-laboratory-protocol-rs445.json";
    var expectedBacklog445=AtBaseline(resultPin445,"docs/planning/backlog.json");
    Need(S(expectedBacklog445,"plan_version")=="0.1.207","RS444 canonical pin.");
    var inv445=Canonical(expectedBacklog445).Single(x=>S(x,"id")=="M12-W01-C01");
    var obs445=Canonical(expectedBacklog445).Single(x=>S(x,"id")=="M12-W01-C01-T1-B");
    var dec445=Canonical(expectedBacklog445).Single(x=>S(x,"id")=="M12-W01-C01-T1-C");
    var lab445=Canonical(expectedBacklog445).Single(x=>S(x,"id")=="M12-W01-C02");
    Need(S(obs445,"status")=="in_progress" && S(dec445,"status")=="planned" &&
        obs445["evidence"]!.AsArray().Count==0 && dec445["evidence"]!.AsArray().Count==0 &&
        S(lab445,"status")=="planned","Canonical lifecycle baseline.");
    obs445["status"]="done";
    obs445["evidence"]=new JsonArray(JsonValue.Create(receipt445));
    dec445["status"]="ready";
    foreach(var chunk445 in new[]{inv445,lab445})
        foreach(var path445 in new[]{decisionPath445,protocolPath445})
        {
            Need(File.Exists(path445),"Missing decision input "+path445);
            chunk445["files"]!.AsArray().Add(JsonValue.Create(path445));
        }
    inv445["refinement"]="RS444 closes native Observation under the owner-approved bounded M12 acceptance. RS445 reconciles that evidence, activates Decision and records a reuse-first benchmark and quality protocol for the existing M12-W01-C02 laboratory. Full API accounting remains deferred to M13-W01-C02.";
    inv445["readiness"]="Observation done and Decision ready are reconciled from RS444. RS445 activates native Decision only; canonical activation awaits its durable report. C02 remains planned until C01 closes and the executable RED contract is refined.";
    lab445["refinement"]="Start with an isolated net11/C# 15 engineering harness for exact rational multiplication, finite Type7 quantiles and streaming moments, reusing existing independent numerical fixtures. Qualify actual timing, allocation, startup and coverage evidence and a deliberate oracle failure before expanding; no production dependency or optimization.";
    lab445["readiness"]="Planned only; the RS445 protocol is a candidate executable specification, not a qualified harness. Refine actual commands, project/lock and mutation paths, existing test collector compatibility, RED oracle and resource budgets before readiness. Preserve C01 dependency.";
    expectedBacklog445["plan_version"]="0.1.208";
    Exact(expectedBacklog445,Read("docs/planning/backlog.json"),"RS445 canonical delta.");
    var expectedNative445=AtBaseline(resultPin445,".aura/workflow/plan/project.json");
    var nodes445=Objects(expectedNative445,"milestones").SelectMany(Walk).ToArray();
    Need(nodes445.Length==949 && S(nodes445.Single(x=>S(x,"id")=="M12-W01-C01-T1-B"),"state")=="done","Native Observation closure.");
    var nativeDecision445=nodes445.Single(x=>S(x,"id")=="M12-W01-C01-T1-C");
    Need(S(nativeDecision445,"state")=="ready","Native Decision baseline.");
    nativeDecision445["state"]="in-progress";
    Exact(expectedNative445,Read(".aura/workflow/plan/project.json"),"Only native Decision activation admitted.");
    var delivered445=Read(receipt445);
    var proof445=Read(".workflow/runs/RS444/preparation-proof.json");
    var transitions445=delivered445["progress"]!["transitions"]!.AsArray();
    Need(S(delivered445,"runId")=="RS444" && S(delivered445,"outcome")=="succeeded" &&
        (int?)delivered445["attempt"]==1 && S(delivered445["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)delivered445["priorInvocationFailures"]!["count"]==0 &&
        (bool?)delivered445["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        delivered445["boundaryViolations"]!.AsArray().Count==0 &&
        (bool?)proof445["payloadCompiled"]==true && (int?)proof445["rehearsedValidationCount"]==10 &&
        transitions445.Count==2,"RS444 durable qualification.");
    var observedMove445=transitions445.Single(x=>S(x!,"id")=="M12-W01-C01-T1-B")!;
    var decisionMove445=transitions445.Single(x=>S(x!,"id")=="M12-W01-C01-T1-C")!;
    Need(S(observedMove445,"beforeState")=="in-progress" && S(observedMove445,"afterState")=="done" &&
        (bool?)observedMove445["completed"]==true && S(decisionMove445,"beforeState")=="not-ready" &&
        S(decisionMove445,"afterState")=="ready" && (bool?)decisionMove445["completed"]==false,"RS444 exact native moves.");
    var protocol445=Read(protocolPath445);
    Need(S(protocol445,"status")=="specified-not-executed" && S(protocol445,"sourceCommit")==resultPin445 &&
        S(protocol445,"priorResult")==receipt445 && S(protocol445,"destination")=="M12-W01-C02" &&
        S(protocol445,"fullInventoryDeferredTo")=="M13-W01-C02" && S(protocol445,"ownerRequest")=="MATH-XR-008" &&
        S(protocol445,"sdk")=="11.0.100" && S(protocol445,"targetFramework")=="net11.0" &&
        S(protocol445,"languageVersion")=="15.0","Protocol pin and status.");
    var cases445=Objects(protocol445,"workloads").ToArray();
    Need(cases445.Length==3 && cases445.Select(x=>S(x,"id")).ToHashSet(StringComparer.Ordinal).SetEquals(
        new[]{"exact-rational-product","finite-type7-median","streaming-moments"}) &&
        cases445.All(x=>(int)x["operationsPerBatch"]!>0 && !string.IsNullOrWhiteSpace(S(x,"oracle"))),"Bounded workload specification.");
    var measure445=protocol445["measurement"]!;
    Need((int?)measure445["warmupBatches"]==3 && (int?)measure445["measuredBatches"]==7 &&
        (int?)measure445["processLaunches"]==3 && (int?)measure445["maxMeasurementSeconds"]==180 &&
        S(protocol445["candidateHarness"]!,"status")=="not-implemented","Measurement bounds.");
    foreach(var anchor445 in Objects(protocol445,"sourceAnchors"))
        Need(File.ReadAllText(S(anchor445,"path")).Contains(S(anchor445,"contains"),StringComparison.Ordinal),"Source anchor absent.");
    var coverage445=protocol445["coverage"]!;
    Need(S(coverage445,"providerCandidate")=="Microsoft.CodeCoverage" && S(coverage445,"version")=="18.10.1" &&
        S(coverage445,"status")=="locked-transitive-not-qualified-collector" &&
        coverage445["lockPaths"]!.AsArray().Count==2,"Coverage candidate only.");
    foreach(var lockPath445 in coverage445["lockPaths"]!.AsArray())
    {
        var lock445=Read((string)lockPath445!)["dependencies"]!["net11.0"]!["Microsoft.CodeCoverage"]!;
        Need(S(lock445,"type")=="Transitive" && S(lock445,"resolved")=="18.10.1","Locked coverage candidate drift.");
    }
    Console.WriteLine("MATH-RS445-BENCHMARK-DIRECTION|nativeDecision=in-progress|observation=done|workloads=3|coverageCandidate=locked-not-qualified|benchmarksExecuted=false|completeInventory=false|PASS");
    return;
}
if (args is ["--m12-owner-bounded-deferral"])
{
    const string resultPin444 = "2cbd12d09ec2c3c0f8c540b884662f2ac560b83d";
    const string receipt444 = ".aura/workflow/reports/RS443/attempt-001.json";
    const string decision444 = "docs/planning/decisions/m12-bounded-inventory-owner-deferral-rs444.md";
    var expectedBacklog444 = AtBaseline(resultPin444,"docs/planning/backlog.json");
    Need(S(expectedBacklog444,"plan_version")=="0.1.206","RS443 canonical pin.");
    var inventory444 = Canonical(expectedBacklog444).Single(x=>S(x,"id")=="M12-W01-C01");
    var fullInventory444 = Canonical(expectedBacklog444).Single(x=>S(x,"id")=="M13-W01-C02");
    Need(S(inventory444,"acceptance")=="Reconcile public API and project/dependency roster to pinned assemblies and source; identify existing reusable tools, stale documentation and live vs historical validators; no new test/coverage claims without evidence." &&
        S(fullInventory444,"acceptance")=="Independent assembly roster and synthetic fixture with overloaded, inherited, unsupported and malformed cases; exact classification completeness, deterministic order and source/binary drift refusals." &&
        S(fullInventory444,"status")=="planned" && File.Exists(decision444),"Owner scope baseline.");
    inventory444["files"]!.AsArray().Add(JsonValue.Create(decision444));
    fullInventory444["files"]!.AsArray().Add(JsonValue.Create(decision444));
    inventory444["deliverables"]="Pin source and package inventory, all 13 libraries, 24 maintained projects, historical consumers and existing API/qualification owners; distinguish current facts from RS429 audit claims. M12 accepts the measured bounded API baseline; M13-W01-C02 owns the deferred complete externally visible API inventory.";
    inventory444["acceptance"]="Reconcile the bounded observed public API subset and project/dependency roster to pinned assemblies and source; identify existing reusable tools, stale documentation and live vs historical validators; no new test/coverage claims without evidence. Full externally visible API accounting and unresolved metadata categories are deferred by the owner to M13-W01-C02; no completeness claim in M12.";
    inventory444["refinement"]="Owner approves the bounded M12 engineering baseline supported by RS437-RS443 and explicitly defers complete externally visible API accounting to existing M13-W01-C02. Preserve the exact measured subset and unresolved generic metadata gaps; no API completeness or Discovery admission.";
    inventory444["readiness"]="Question done; RS444 targets native Observation closure against the owner-approved bounded baseline and Decision readiness. Canonical lifecycle reconciliation awaits the durable RS444 receipt; M13-W01-C02 retains the full accounting gate.";
    fullInventory444["deliverables"]="Implement reusable build-time metadata inspection across selected source/assembly/package API surfaces; include overloads, instances, generics, nullability and signatures; no arbitrary assembly execution or ambient loading. Carry the owner-approved deferred M12 API accounting and remaining MATH-XR-008 requirements into this existing gate, before downstream Discovery admission.";
    fullInventory444["acceptance"]="Independent assembly roster and synthetic fixture with overloaded, inherited, unsupported and malformed cases; exact classification completeness, deterministic order and source/binary drift refusals. Resolve MATH-XR-008 or independently qualify an equivalent shared metadata-only route; explicitly account for externally visible types/members, event declarations/accessors, generic identities and constraints, protected visibility, declaring/nested identity, inheritance/base/interface and override relationships, forwarders, unsupported shapes and missing/duplicate/drift controls before Discovery admission. Reobserve the then-current source and binary roster; preserve the RS438-RS443 bounded historical evidence.";
    fullInventory444["readiness"]="Planned only. Owner-approved deferred M12 API accounting is required here before downstream Discovery work. Refine the shared reader contract, exact then-current inputs, independent fixtures, bounded commands and acceptance before readiness; MATH-XR-008 remains open.";
    foreach(var scopedChunk444 in new[]{inventory444,fullInventory444})
    {
        var scopedTask444 = Objects(scopedChunk444,"tasks").Single();
        scopedTask444["behavior"]=S(scopedChunk444,"deliverables");
        scopedTask444["test_case"]=S(scopedChunk444,"acceptance");
        var scopedRequirement444=Objects(expectedBacklog444,"requirements").Single(x=>S(x,"owner")==S(scopedChunk444,"id"));
        scopedRequirement444["acceptance"]=S(scopedChunk444,"acceptance");
    }
    expectedBacklog444["plan_version"]="0.1.207";
    Exact(expectedBacklog444,Read("docs/planning/backlog.json"),"RS444 authorized canonical delta.");
    var expectedNative444=AtBaseline(resultPin444,".aura/workflow/plan/project.json");
    var nativeNodes444=Objects(expectedNative444,"milestones").SelectMany(Walk).ToArray();
    var observation444=nativeNodes444.Single(x=>S(x,"id")=="M12-W01-C01-T1-B");
    var decisionNode444=nativeNodes444.Single(x=>S(x,"id")=="M12-W01-C01-T1-C");
    Need(nativeNodes444.Length==949 && S(observation444,"state")=="in-progress" &&
        S(decisionNode444,"state")=="not-ready","Native closure baseline.");
    observation444["state"]="done";
    decisionNode444["state"]="ready";
    Exact(expectedNative444,Read(".aura/workflow/plan/project.json"),"Only Observation closure and Decision readiness admitted.");
    var delivered444=Read(receipt444);
    var proof444=Read(".workflow/runs/RS443/preparation-proof.json");
    Need(S(delivered444,"runId")=="RS443" && S(delivered444,"outcome")=="succeeded" &&
        (int?)delivered444["attempt"]==1 && S(delivered444["executor"]!,"toolVersion")=="0.1.82" &&
        (int?)delivered444["priorInvocationFailures"]!["count"]==1 &&
        (int?)delivered444["priorInvocationFailures"]!["preparationFailureCount"]==1 &&
        (int?)delivered444["priorInvocationFailures"]!["allocatedAttemptFailureCount"]==0 &&
        (bool?)delivered444["priorInvocationFailures"]!["firstPassSucceeded"]==false &&
        delivered444["boundaryViolations"]!.AsArray().Count==0 &&
        delivered444["progress"]!["transitions"]!.AsArray().Count==0 &&
        (bool?)proof444["payloadCompiled"]==true && (int?)proof444["rehearsedValidationCount"]==10 &&
        proof444["preparationValidationIds"]!.AsArray().Any(x=>(string?)x=="math-rs443-m12-inventory-frontier"),"RS443 corrected durable qualification.");
    var evidence444=Read("docs/engineering/m12-inventory-frontier-rs443.json");
    Need(evidence444["assemblies"]!.AsArray().Count==13 && evidence444["dispositions"]!.AsArray().Count==13 &&
        (bool?)evidence444["completeInventory"]==false && (bool?)evidence444["publication"]==false &&
        S(evidence444,"ownerRequestDisposition")=="draft-not-transmitted","Bounded inventory only.");
    var document444=File.ReadAllText(decision444);
    Need(document444.Contains("je valide",StringComparison.Ordinal) && document444.Contains("M13-W01-C02",StringComparison.Ordinal) &&
        document444.Contains("Transmission is not evidenced",StringComparison.Ordinal),"Owner decision record.");
    Console.WriteLine("MATH-RS444-OWNER-DEFERRAL|boundedBaseline=accepted|fullInventory=false|destination=M13-W01-C02|nativeObservation=done|nativeDecision=ready|publication=false|PASS");
    return;
}
if (args is ["--m12-inventory-frontier"])
{
    const string pin="fb2fb8696d2866b84386e6003bfa4e4f816246c5";
    const string receipt=".aura/workflow/reports/RS442/attempt-001.json";
    var expectedBacklog=AtBaseline(pin,"docs/planning/backlog.json");
    Need(S(expectedBacklog,"plan_version")=="0.1.205","RS442 canonical pin.");
    var inventory=Canonical(expectedBacklog).Single(x=>S(x,"id")=="M12-W01-C01");
    foreach(var path in new[]{ "docs/planning/decisions/m12-inventory-frontier-rs443.md", "docs/engineering/m12-inventory-frontier-rs443.json" })
    {
        Need(File.Exists(path),"Missing RS443 input "+path);
        inventory["files"]!.AsArray().Add(JsonValue.Create(path));
    }
    inventory["refinement"]="RS442 verifies retained declaration identity, six negative controls and raw metadata gap counts. RS443 reconciles those witnesses and classifies selected operational guides and reusable versus historical validators against the pinned net11 baseline. Generic API accounting remains incomplete pending MATH-XR-008 or explicit owner deferral.";
    inventory["readiness"]="Question done; Observation in progress. RS442 gap evidence reconciled and selected documentation/validator dispositions recorded. Await durable RS443 structural validation and owner disposition; no native transition, publication or Decision activation.";
    expectedBacklog["plan_version"]="0.1.206";
    Exact(expectedBacklog,Read("docs/planning/backlog.json"),"RS443 canonical delta.");
    Exact(AtBaseline(pin,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"RS443 native plan unchanged.");
    var delivered=Read(receipt);
    var proof=Read(".workflow/runs/RS442/preparation-proof.json");
    Need(S(delivered,"runId")=="RS442" && S(delivered,"outcome")=="succeeded" &&
        (int?)delivered["attempt"]==1 && S(delivered["executor"]!,"toolVersion")=="0.1.82" &&
        (bool?)delivered["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        (int?)delivered["priorInvocationFailures"]!["count"]==0 && delivered["boundaryViolations"]!.AsArray().Count==0 &&
        delivered["progress"]!["transitions"]!.AsArray().Count==0 &&
        (bool?)proof["payloadCompiled"]==true && (int?)proof["rehearsedValidationCount"]==10,"RS442 durable qualification.");
    var focused=delivered["validations"]!.AsArray().Single(x=>S(x!,"Id")=="math-rs442-declaration-gap-controls")!;
    Need((int?)focused["ExitCode"]==0 && (bool?)focused["TimedOut"]==false && (bool?)focused["Cancelled"]==false,"RS442 focused outcome.");
    var lines=S(focused,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r')).ToArray();
    const string prefix="MATH-RS442-GAP-ROWS|";
    var rows=lines.Where(x=>x.StartsWith(prefix,StringComparison.Ordinal)).Select(x=>JsonNode.Parse(x[prefix.Length..])).ToArray();
    var markers=lines.Where(x=>x.StartsWith("MATH-RS442-",StringComparison.Ordinal) && !x.StartsWith(prefix,StringComparison.Ordinal)).ToArray();
    var evidence=Read("docs/engineering/m12-inventory-frontier-rs443.json");
    Need(S(evidence,"sourceResultCommit")==pin && S(evidence,"reviewedAtCommit")==pin && S(evidence,"reportPath")==receipt &&
        rows.Length==13 && evidence["assemblies"]!.AsArray().Count==13 &&
        markers.Length==2 && markers.SequenceEqual(evidence["markers"]!.AsArray().Select(x=>(string)x!),StringComparer.Ordinal) &&
        markers.Any(x=>x.Contains("negativeControls=6|completeInventory=false|publication=false|PASS",StringComparison.Ordinal)) &&
        (bool?)evidence["completeInventory"]==false && (bool?)evidence["publication"]==false &&
        S(evidence,"ownerRequestDisposition")=="draft-not-transmitted","RS442 projected evidence.");
    for(var i=0;i<rows.Length;i++) Exact(rows[i],evidence["assemblies"]![i],"Gap witness differs.");
    foreach(var pair in evidence["totals"]!.AsObject())
        Need(rows.Sum(x=>(int)x![pair.Key]!)==(int)pair.Value!,"Gap aggregate differs.");
    Need((int)evidence["totals"]!["genericParameterRows"]! == 20 &&
        (int)evidence["totals"]!["genericConstraintRows"]! == 3 &&
        (int)evidence["totals"]!["methodImplementationRows"]! == 223 &&
        (int)evidence["totals"]!["interfaceImplementationRows"]! == 188 &&
        (int)evidence["totals"]!["protectedMethodRows"]! == 29,"Observed gap totals differ.");
    var sdk=Read("global.json")["sdk"]!;
    var props=System.Xml.Linq.XDocument.Load("Directory.Build.props");
    Need(S(sdk,"version")==S(evidence,"currentSdk") && S(sdk,"rollForward")=="disable" &&
        props.Descendants("TargetFramework").Single().Value==S(evidence,"currentTfm") &&
        props.Descendants("LangVersion").Single().Value==S(evidence,"currentLangVersion"),"Live target pin differs.");
    string GitText(params string[] arguments)
    {
        using var p=new Process { StartInfo=new ProcessStartInfo
        {
            FileName="git",UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true,
            StandardOutputEncoding=System.Text.Encoding.UTF8
        }};
        foreach(var arg in arguments) p.StartInfo.ArgumentList.Add(arg);
        Need(p.Start(),"Git unavailable.");
        var stdout=p.StandardOutput.ReadToEndAsync();
        var stderr=p.StandardError.ReadToEndAsync();
        if(!p.WaitForExit(30000)) { p.Kill(entireProcessTree:true); throw new TimeoutException("Git pin check timed out."); }
        Need(p.ExitCode==0,"Git pin check failed: "+stderr.GetAwaiter().GetResult());
        return stdout.GetAwaiter().GetResult();
    }
    var dispositions=evidence["dispositions"]!.AsArray();
    Need(dispositions.Count==13 && dispositions.Select(x=>S(x!,"path")).Distinct(StringComparer.Ordinal).Count()==13,"Review roster differs.");
    foreach(var item in dispositions)
    {
        var path=S(item!,"path");
        Need(path.StartsWith("docs/",StringComparison.Ordinal) && !path.Split('/').Any(x=>x is "" or "." or ".."),"Unsafe review path.");
        Need(GitText("rev-parse",pin+":"+path).Trim()==S(item!,"blob"),"Reviewed blob differs: "+path);
        var original=GitText("show",pin+":"+path).Replace("\r\n","\n",StringComparison.Ordinal);
        var reviewedCurrentText=File.ReadAllText(path).Replace("\r\n","\n",StringComparison.Ordinal);
        Need(original==reviewedCurrentText,"Reviewed source drift: "+path);
        var anchors=item!["anchors"]!.AsArray();
        Need(anchors.Count==2 && anchors.All(x=>reviewedCurrentText.Contains((string)x!,StringComparison.Ordinal)) &&
            !string.IsNullOrWhiteSpace(S(item!,"disposition")) && !string.IsNullOrWhiteSpace(S(item!,"nextAction")),"Review anchor differs: "+path);
    }
    Console.WriteLine("MATH-RS443-INVENTORY-FRONTIER|assemblies=13|negativeControls=6|reviewedPaths=13|nativeUnchanged=true|ownerRequest=draft|completeInventory=false|PASS");
    return;
}
if (args is ["--m12-declaration-evidence"])
{
    const string pin = "4f9e6381b132671a46ce91dd608700ba0714f8f6";
    const string receipt = ".aura/workflow/reports/RS441/attempt-001.json";
    var expectedBacklog = AtBaseline(pin,"docs/planning/backlog.json");
    Need(S(expectedBacklog,"plan_version")=="0.1.204","RS441 canonical pin.");
    var inventory=Canonical(expectedBacklog).Single(x=>S(x,"id")=="M12-W01-C01");
    foreach(var path in new[]{ "docs/planning/decisions/m12-declaration-evidence-and-gap-controls-rs442.md", "docs/engineering/m12-bounded-declaration-evidence-rs441.json", "docs/engineering/VerifyM12RetainedDeclarationEvidence.cs" })
    {
        Need(File.Exists(path),"Missing RS442 input "+path);
        inventory["files"]!.AsArray().Add(JsonValue.Create(path));
    }
    inventory["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/engineering/VerifyM12RetainedDeclarationEvidence.cs -- --check"));
    inventory["refinement"]="RS441 independently rehashes all 13 retained production assemblies and observes 367 reported types, 2531 public methods and 1526 public fields/properties, with no reader refusals. RS442 reconciles the durable observations, checks exact retained declaration reports and exercises missing, duplicate and digest-drift controls. Raw metadata-table counts characterize unresolved shapes without a second API parser.";
    inventory["readiness"]="Question done; Observation in progress. RS441 bounded reader evidence reconciled; RS442 integrity and gap controls require durable focused evidence. Complete externally visible API accounting remains open; no native transition, publication or Decision activation.";
    expectedBacklog["plan_version"]="0.1.205";
    Exact(expectedBacklog,Read("docs/planning/backlog.json"),"RS442 canonical delta.");
    Exact(AtBaseline(pin,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"RS442 native plan unchanged.");
    var delivered=Read(receipt);
    var proof=Read(".workflow/runs/RS441/preparation-proof.json");
    Need(S(delivered,"runId")=="RS441" && S(delivered,"outcome")=="succeeded" &&
        (int?)delivered["attempt"]==1 && S(delivered["executor"]!,"toolVersion")=="0.1.82" &&
        (bool?)delivered["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        (int?)delivered["priorInvocationFailures"]!["count"]==0 && delivered["boundaryViolations"]!.AsArray().Count==0 &&
        delivered["progress"]!["transitions"]!.AsArray().Count==0 &&
        (bool?)proof["payloadCompiled"]==true && (int?)proof["rehearsedValidationCount"]==10,"RS441 durable qualification.");
    var focused=delivered["validations"]!.AsArray().Single(x=>S(x!,"Id")=="math-rs441-retained-metadata-observation")!;
    Need((int?)focused["ExitCode"]==0 && (bool?)focused["TimedOut"]==false && (bool?)focused["Cancelled"]==false,"RS441 focused outcome.");
    var lines=S(focused,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r')).ToArray();
    const string prefix="MATH-RS441-DECLARATIONS|";
    var rows=lines.Where(x=>x.StartsWith(prefix,StringComparison.Ordinal)).Select(x=>JsonNode.Parse(x[prefix.Length..])).ToArray();
    var markers=lines.Where(x=>x.StartsWith("MATH-RS441-",StringComparison.Ordinal) && !x.StartsWith(prefix,StringComparison.Ordinal)).ToArray();
    var evidence=Read("docs/engineering/m12-bounded-declaration-evidence-rs441.json");
    Need(S(evidence,"sourceResultCommit")==pin && S(evidence,"reportPath")==receipt &&
        S(evidence,"workspace")=="build/artifacts/m12-rs441-metadata-f30272a7d625" &&
        rows.Length==13 && evidence["assemblies"]!.AsArray().Count==13 &&
        markers.SequenceEqual(evidence["markers"]!.AsArray().Select(x=>(string)x!),StringComparer.Ordinal) &&
        markers.Length==3 && markers.Any(x=>x.Contains("assemblies=13|success=13|refused=0|reportBytes=1274295|completeInventory=false|publication=false|PASS",StringComparison.Ordinal)) &&
        (bool?)evidence["completeInventory"]==false && (bool?)evidence["publication"]==false,"RS441 projected evidence.");
    for(var i=0;i<rows.Length;i++) Exact(rows[i],evidence["assemblies"]![i],"Declaration witness differs.");
    foreach(var key in new[]{"reportedTypes","publicMethods","publicMembers","reportBytes"})
        Need(rows.Sum(x=>(long)x![key]!)==(long)evidence["totals"]![key]!,"Projection aggregate differs.");
    Console.WriteLine("MATH-RS442-M12-DECLARATION-RECONCILIATION|assemblies=13|nativeUnchanged=true|gapControls=pending-focused|PASS");
    return;
}
if (args is ["--m12-retained-metadata"])
{
    const string pin = "5231f20c8157615fe306b53910706e810dba6a18";
    const string receipt = ".aura/workflow/reports/RS440/attempt-001.json";
    var expectedBacklog = AtBaseline(pin,"docs/planning/backlog.json");
    Need(S(expectedBacklog,"plan_version") == "0.1.203","RS440 canonical pin.");
    var inventory = Canonical(expectedBacklog).Single(x=>S(x,"id")=="M12-W01-C01");
    foreach (var path in new[] { "docs/planning/decisions/m12-retained-metadata-observation-rs441.md", "docs/engineering/m12-pinned-assembly-evidence-rs440.json", "docs/engineering/ProbeM12RetainedMetadata.cs", "docs/engineering/fixtures/M12RetainedMetadataConsumer.cs" })
    {
        Need(File.Exists(path),"Missing RS441 input " + path);
        inventory["files"]!.AsArray().Add(JsonValue.Create(path));
    }
    inventory["commands"]!.AsArray().Add(JsonValue.Create("dotnet run --file docs/engineering/ProbeM12RetainedMetadata.cs -- --check"));
    inventory["refinement"] = "RS440 delivered one locked isolated net11 Release build of all 24 maintained projects and exact identities for 13 production assemblies. RS441 reconciles those witnesses and targets independent retained-byte verification and bounded observation with the exact RS438 shared metadata reader. Explicit gaps and refusals remain incomplete evidence.";
    inventory["readiness"] = "Question done; Observation in progress. RS440 build and assembly identities reconciled; RS441 retained-artifact and bounded reader results require durable focused evidence. No complete API inventory, native transition, package publication or Decision activation.";
    expectedBacklog["plan_version"] = "0.1.204";
    Exact(expectedBacklog,Read("docs/planning/backlog.json"),"RS441 canonical delta.");
    Exact(AtBaseline(pin,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"RS441 native plan unchanged.");
    var delivered = Read(receipt);
    var proof = Read(".workflow/runs/RS440/preparation-proof.json");
    Need(S(delivered,"runId")=="RS440" && S(delivered,"outcome")=="succeeded" &&
        (int?)delivered["attempt"]==1 && S(delivered["executor"]!,"toolVersion")=="0.1.82" &&
        (bool?)delivered["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
        (int?)delivered["priorInvocationFailures"]!["count"]==0 && delivered["boundaryViolations"]!.AsArray().Count==0 &&
        delivered["progress"]!["transitions"]!.AsArray().Count==0 &&
        (bool?)proof["payloadCompiled"]==true && (int?)proof["rehearsedValidationCount"]==10,"RS440 durable qualification.");
    var focused = delivered["validations"]!.AsArray().Single(x=>S(x!,"Id")=="math-rs440-pinned-assembly-observation")!;
    Need((int?)focused["ExitCode"]==0 && (bool?)focused["TimedOut"]==false && (bool?)focused["Cancelled"]==false,"RS440 focused outcome.");
    var lines = S(focused,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r')).ToArray();
    const string prefix = "MATH-RS440-ASSEMBLY|";
    var rows = lines.Where(x=>x.StartsWith(prefix,StringComparison.Ordinal)).Select(x=>JsonNode.Parse(x[prefix.Length..])).ToArray();
    var evidence = Read("docs/engineering/m12-pinned-assembly-evidence-rs440.json");
    Need(S(evidence,"sourceResultCommit")==pin && S(evidence,"reportPath")==receipt &&
        S(evidence,"snapshot")==lines.Single(x=>x.StartsWith("MATH-RS440-SOURCE-SNAPSHOT|",StringComparison.Ordinal)) &&
        S(evidence,"summary")==lines.Single(x=>x.StartsWith("MATH-RS440-ASSEMBLY-OBSERVATION|",StringComparison.Ordinal)) &&
        S(evidence,"workspace")=="build/artifacts/m12-rs440-f592afe88f61" &&
        S(evidence,"sourceSnapshotSha256")=="6b12fb91c37494d9185ed2074e85ad0b6cf5ab19343de4870b277284d202f40e" &&
        S(evidence,"identityReportSha256")=="d1e2328544af37a821d153134126e1283c4abb8805c2dc4e270b20e00002a4ba" &&
        rows.Length==13 && evidence["assemblies"]!.AsArray().Count==13 &&
        (bool?)evidence["apiComplete"]==false && (bool?)evidence["publication"]==false,"RS440 projected evidence.");
    for (var i=0;i<rows.Length;i++) Exact(rows[i],evidence["assemblies"]![i],"Assembly witness differs.");
    Console.WriteLine("MATH-RS441-M12-ASSEMBLY-RECONCILIATION|assemblies=13|nativeUnchanged=true|metadataObservation=pending-focused|PASS");
    return;
}
if (args is ["--m12-pinned-assemblies"])
{
    const string pin = "e43293e1668be44c2a1c89dbb73cce6f68e5fc65";
    const string receipt = ".aura/workflow/reports/RS439/attempt-001.json";
    var expectedBacklog = AtBaseline(pin,"docs/planning/backlog.json");
    Need(S(expectedBacklog,"plan_version") == "0.1.202","RS439 canonical pin.");
    var inventory = Canonical(expectedBacklog).Single(x => S(x,"id") == "M12-W01-C01");
    foreach (var path in new[] { "docs/planning/decisions/m12-pinned-assembly-observation-rs440.md", "docs/engineering/m12-evaluated-project-evidence-rs439.json", "docs/engineering/ProbeM12PinnedAssemblies.cs" })
    {
        Need(File.Exists(path),"Missing RS440 input " + path);
        inventory["files"]!.AsArray().Add((JsonNode?)JsonValue.Create(path));
    }
    inventory["commands"]!.AsArray().Add((JsonNode?)JsonValue.Create("dotnet run --file docs/engineering/ProbeM12PinnedAssemblies.cs -- --check"));
    inventory["refinement"] = "RS439 evaluates all 24 maintained projects and confirms 239 Compile inputs, 16 production edges, 23 test edges, 33 direct package references and 24 locks. RS440 reconciles that evidence and targets one locked isolated Release build of pinned inputs with exact metadata-only assembly identity witnesses. No complete API inventory or modernization.";
    inventory["readiness"] = "Question done; Observation in progress. RS439 evaluated project evidence is reconciled; RS440 build and assembly identities require durable focused evidence. No native transition, package publication or Decision activation.";
    expectedBacklog["plan_version"] = "0.1.203";
    Exact(expectedBacklog,Read("docs/planning/backlog.json"),"RS440 canonical delta.");
    Exact(AtBaseline(pin,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"RS440 native plan must remain unchanged.");
    var delivered = Read(receipt);
    var evaluatedProof = Read(".workflow/runs/RS439/preparation-proof.json");
    Need(S(delivered,"runId") == "RS439" && S(delivered,"outcome") == "succeeded" &&
        (int?)delivered["attempt"] == 1 && S(delivered["executor"]!,"toolVersion") == "0.1.82" &&
        (bool?)delivered["priorInvocationFailures"]!["firstPassSucceeded"] == true &&
        (int?)delivered["priorInvocationFailures"]!["count"] == 0 && delivered["boundaryViolations"]!.AsArray().Count == 0 &&
        delivered["progress"]!["transitions"]!.AsArray().Count == 0 &&
        (bool?)evaluatedProof["payloadCompiled"] == true && (int?)evaluatedProof["rehearsedValidationCount"] == 10,"RS439 durable qualification.");
    var focused = delivered["validations"]!.AsArray().Single(x => S(x!,"Id") == "math-rs439-evaluated-maintained-projects")!;
    Need((int?)focused["ExitCode"] == 0 && (bool?)focused["TimedOut"] == false && (bool?)focused["Cancelled"] == false,"RS439 focused outcome.");
    const string prefix = "MATH-RS439-PROJECT|";
    var lines = S(focused,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x => x.TrimEnd('\r')).ToArray();
    var rawRows = lines.Where(x => x.StartsWith(prefix,StringComparison.Ordinal)).Select(x => x[prefix.Length..]).ToArray();
    var projection = Read("docs/engineering/m12-evaluated-project-evidence-rs439.json");
    var projected = projection["projects"]!.AsArray();
    Need(S(projection,"sourceResultCommit") == pin && S(projection,"reportPath") == receipt &&
        S(projection,"sourceCommit") == "155d0d9aa2c3b2237c5a2b30e44a504a710cc366" && rawRows.Length == 24 && projected.Count == 24 &&
        S(projection,"projectRowsSha256") == "ecfe678307f7cd3a2a10154dce37865dd9165c183fcde4ac7f47f0b00afcb4bc" &&
        Convert.ToHexStringLower(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(string.Join("\n",rawRows)))) == "ecfe678307f7cd3a2a10154dce37865dd9165c183fcde4ac7f47f0b00afcb4bc" &&
        S(projection,"summary") == lines.Single(x => x.StartsWith("MATH-RS439-EVALUATED|",StringComparison.Ordinal)) &&
        (bool?)projection["buildObserved"] == false && (bool?)projection["apiComplete"] == false &&
        (bool?)projection["publication"] == false,"Evaluated evidence identity differs.");
    for (var i = 0; i < rawRows.Length; i++) Exact(JsonNode.Parse(rawRows[i]),projected[i],"Evaluated project row differs.");
    Need(projection["buildInputs"]!.AsArray().Count == 294,"Build input roster size differs.");
    Console.WriteLine("MATH-RS440-M12-EVALUATED-RECONCILIATION|projects=24|compile=239|nativeUnchanged=true|assemblyObservation=pending-focused|PASS");
    return;
}
if (args is ["--m12-evaluated-projects"])
{
    const string pin = "b21b3f786b3225a0f87e84a432ac19f269a1ad3b";
    const string receipt = ".aura/workflow/reports/RS438/attempt-001.json";
    var expectedBacklog = AtBaseline(pin,"docs/planning/backlog.json");
    Need(S(expectedBacklog,"plan_version") == "0.1.201","RS438 canonical pin.");
    var inventory = Canonical(expectedBacklog).Single(x => S(x,"id") == "M12-W01-C01");
    foreach (var path in new[] { "docs/planning/decisions/m12-provider-disposition-and-evaluated-projects-rs439.md", "docs/engineering/m12-nuget-metadata-provider-evidence-rs438.json", "docs/coordination/requests/MATH-XR-008-nuget-public-api-metadata-accounting.md", "docs/coordination/requests/README.md", "docs/engineering/InspectM12EvaluatedProjects.cs" })
    {
        Need(File.Exists(path),"Missing RS439 input " + path);
        inventory["files"]!.AsArray().Add((JsonNode?)JsonValue.Create(path));
    }
    inventory["commands"]!.AsArray().Add((JsonNode?)JsonValue.Create("dotnet run --file docs/engineering/InspectM12EvaluatedProjects.cs -- --check"));
    inventory["refinement"] = "RS438 qualifies the exact released shared metadata reader for bounded public declarations in an isolated net11 Windows consumer. RS439 records its measured capabilities and explicit gaps, drafts an owner request for missing generic metadata accounting, and targets evaluated project/compile/package-reference evidence without building Math.";
    inventory["readiness"] = "Question done; Observation in progress. RS438 provider evidence is reconciled; RS439 evaluated-project results require its durable focused report. No complete API inventory, new production dependency, package publication or Decision activation.";
    expectedBacklog["plan_version"] = "0.1.202";
    Exact(expectedBacklog,Read("docs/planning/backlog.json"),"RS439 canonical delta.");
    Exact(AtBaseline(pin,".aura/workflow/plan/project.json"),Read(".aura/workflow/plan/project.json"),"RS439 native plan must remain unchanged.");
    var delivered = Read(receipt);
    var proof = Read(".workflow/runs/RS438/preparation-proof.json");
    Need(S(delivered,"runId") == "RS438" && S(delivered,"outcome") == "succeeded" &&
        (int?)delivered["attempt"] == 1 && S(delivered["executor"]!,"toolVersion") == "0.1.82" &&
        (bool?)delivered["priorInvocationFailures"]!["firstPassSucceeded"] == true &&
        (int?)delivered["priorInvocationFailures"]!["count"] == 0 && delivered["boundaryViolations"]!.AsArray().Count == 0 &&
        delivered["progress"]!["transitions"]!.AsArray().Count == 0 &&
        (bool?)proof["payloadCompiled"] == true && (int?)proof["rehearsedValidationCount"] == 10,"RS438 durable qualification.");
    var focused = delivered["validations"]!.AsArray().Single(x => S(x!,"Id") == "math-rs438-exact-nuget-metadata-provider")!;
    Need((int?)focused["ExitCode"] == 0 && (bool?)focused["TimedOut"] == false && (bool?)focused["Cancelled"] == false,"RS438 focused outcome.");
    var markerLines = S(focused,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries)
        .Select(x => x.TrimEnd('\r')).Where(x => x.StartsWith("MATH-RS438-PROVIDER",StringComparison.Ordinal)).ToArray();
    var projection = Read("docs/engineering/m12-nuget-metadata-provider-evidence-rs438.json");
    Need(S(projection,"sourceResultCommit") == pin && S(projection,"reportPath") == receipt &&
        S(projection,"validationId") == "math-rs438-exact-nuget-metadata-provider" &&
        S(projection,"archiveSha256") == "60836cc1feb3b468f8e9c991059458d79f3f575789da5a7a81042327427972bf" &&
        S(projection,"dllSha256") == "b16d2e96f45862fbb0feb11d85b58d4a3a452555cd06444e3d6d53285de9bb61" &&
        S(projection,"fixtureSha256") == "b74bd03d13e7e9d22baea4ee39e32bb5763cf81991bebe987aab97c49d666df9" &&
        S(projection,"lockSha256") == "8946584bdc58718aaea22302dacf953db61928f5469daad76eaba3b3e9699e49" &&
        markerLines.Length == 11 &&
        markerLines.SequenceEqual(projection["markers"]!.AsArray().Select(x => (string)x!),StringComparer.Ordinal) &&
        markerLines.Any(x => x.Contains("eventDeclaration=not-represented|eventAccessors=2|genericConstraints=not-exposed-by-reviewed-contract|protectedMembers=excluded|forwarders=not-tested|completeInventory=false",StringComparison.Ordinal)) &&
        (bool?)projection["fullMathInventory"] == false && (bool?)projection["publication"] == false,"Provider evidence projection differs.");
    Need(File.ReadAllText("docs/coordination/requests/MATH-XR-008-nuget-public-api-metadata-accounting.md").Contains("Transmission: none from Math",StringComparison.Ordinal),"Request must remain an untransmitted draft.");
    Console.WriteLine("MATH-RS439-M12-PROVIDER-DISPOSITION|boundedQualified=true|completeInventory=false|ownerRequest=draft|nativeUnchanged=true|PASS");
    return;
}
if (args is ["--m12-provider-intake"])
{
    const string pin = "20750fdee7d61d2432c55b841e91396d43a0a772";
    const string receipt = ".aura/workflow/reports/RS437/attempt-001.json";
    var expectedBacklog = AtBaseline(pin,"docs/planning/backlog.json");
    Need(S(expectedBacklog,"plan_version") == "0.1.200", "RS437 canonical pin.");
    var canonicalNodes = Canonical(expectedBacklog).ToArray();
    var questionNode = canonicalNodes.Single(x => S(x,"id") == "M12-W01-C01-T1-A");
    var observationNode = canonicalNodes.Single(x => S(x,"id") == "M12-W01-C01-T1-B");
    Need(S(questionNode,"status") == "done" && S(observationNode,"status") == "ready" &&
        observationNode["evidence"]!.AsArray().Count == 0, "RS437 canonical frontier.");
    observationNode["status"] = "in_progress";
    var inventory = canonicalNodes.Single(x => S(x,"id") == "M12-W01-C01");
    foreach (var path in new[] { "docs/planning/decisions/m12-nuget-metadata-provider-intake-rs438.md", "docs/engineering/ProbeM12NuGetMetadataProvider.cs", "docs/engineering/fixtures/M12MetadataProviderFixture.cs", "docs/engineering/fixtures/M12MetadataProviderConsumer.cs" })
    {
        Need(File.Exists(path), "Missing provider intake input " + path);
        inventory["files"]!.AsArray().Add((JsonNode?)JsonValue.Create(path));
    }
    inventory["commands"]!.AsArray().Add((JsonNode?)JsonValue.Create("dotnet run --file docs/engineering/ProbeM12NuGetMetadataProvider.cs -- --check"));
    inventory["refinement"] = "RS437 Observation activation and tracked-source qualification are reconciled. RS438 targets exact archive and net11 isolated NuGet metadata-provider qualification on bounded independent fixtures, recording represented and unrepresented shapes without claiming a complete Math API inventory.";
    inventory["readiness"] = "RS437 delivered native Observation activation; RS438 reconciles it into canonical in_progress. Question stays done, Observation stays in progress, Decision stays unstarted; provider results require durable RS438 evidence.";
    expectedBacklog["plan_version"] = "0.1.201";
    Exact(expectedBacklog, Read("docs/planning/backlog.json"), "RS438 canonical delta.");
    Exact(AtBaseline(pin,".aura/workflow/plan/project.json"), Read(".aura/workflow/plan/project.json"), "RS438 must preserve native plan.");
    var delivered = Read(receipt);
    var deliveredProof = Read(".workflow/runs/RS437/preparation-proof.json");
    var moves = delivered["progress"]!["transitions"]!.AsArray();
    Need(S(delivered,"runId") == "RS437" && S(delivered,"outcome") == "succeeded" &&
        (int?)delivered["attempt"] == 1 && S(delivered["executor"]!,"toolVersion") == "0.1.82" &&
        (bool?)delivered["priorInvocationFailures"]!["firstPassSucceeded"] == true &&
        (int?)delivered["priorInvocationFailures"]!["count"] == 0 && delivered["boundaryViolations"]!.AsArray().Count == 0 &&
        (bool?)deliveredProof["payloadCompiled"] == true && (int?)deliveredProof["rehearsedValidationCount"] == 12 &&
        moves.Count == 1 && S(moves[0]!,"id") == "M12-W01-C01-T1-B" && S(moves[0]!,"beforeState") == "ready" &&
        S(moves[0]!,"afterState") == "in-progress" && (bool?)moves[0]!["completed"] == false, "RS437 durable evidence.");
    Console.WriteLine("MATH-RS438-M12-PROVIDER-INTAKE|canonicalObservation=in_progress|nativeUnchanged=true|providerQualification=pending-focused|PASS");
    return;
}
if (args is ["--m12-observation-active"])
{
    const string resultPin = "ac1066c52d83b86e80c58e0278e800e03eee4021";
    const string sourcePin = "155d0d9aa2c3b2237c5a2b30e44a504a710cc366";
    const string receipt = ".aura/workflow/reports/RS436/attempt-001.json";
    const string decisionPath = "docs/planning/decisions/m12-source-inventory-and-nuget-reuse-rs437.md";
    const string rosterPath = "docs/engineering/m12-tracked-source-inventory-rs437.json";
    var expectedBacklog = AtBaseline(resultPin, "docs/planning/backlog.json");
    Need(S(expectedBacklog,"plan_version") == "0.1.199", "RS436 canonical pin.");
    var canonicalNodes = Canonical(expectedBacklog).ToArray();
    var questionNode = canonicalNodes.Single(x => S(x,"id") == "M12-W01-C01-T1-A");
    var observationNode = canonicalNodes.Single(x => S(x,"id") == "M12-W01-C01-T1-B");
    Need(S(questionNode,"status") == "in_progress" && questionNode["evidence"]!.AsArray().Count == 0 &&
        S(observationNode,"status") == "planned" && observationNode["evidence"]!.AsArray().Count == 0, "RS436 canonical baseline.");
    questionNode["status"] = "done";
    questionNode["evidence"] = new JsonArray(JsonValue.Create(receipt));
    observationNode["status"] = "ready";
    var inventory = canonicalNodes.Single(x => S(x,"id") == "M12-W01-C01");
    inventory["files"]!.AsArray().Add((JsonNode?)JsonValue.Create(decisionPath));
    inventory["files"]!.AsArray().Add((JsonNode?)JsonValue.Create(rosterPath));
    inventory["refinement"] = "RS436 Question completion is reconciled. RS437 activates Observation and pins the tracked source/project roster, corroborating declared package and test-reference graphs. The shared NuGet metadata reader is a reuse candidate, not yet admitted as a complete API inventory; evaluated inputs, binary identities and independent metadata controls remain pending.";
    inventory["readiness"] = "RS436 delivered native Question closure and Observation readiness. RS437 projects that durable completion and readiness and activates native Observation; canonical activation awaits its report. Decision remains unstarted.";
    expectedBacklog["plan_version"] = "0.1.200";
    Exact(expectedBacklog, Read("docs/planning/backlog.json"), "RS437 canonical delta.");
    var expectedPlan = AtBaseline(resultPin, ".aura/workflow/plan/project.json");
    var nativeNodes = Objects(expectedPlan,"milestones").SelectMany(Walk).ToArray();
    Need(nativeNodes.Length == 949 && S(nativeNodes.Single(x => S(x,"id") == "M12-W01-C01-T1-A"),"state") == "done", "Native Question closure.");
    var activeObservation = nativeNodes.Single(x => S(x,"id") == "M12-W01-C01-T1-B");
    Need(S(activeObservation,"state") == "ready", "Native Observation baseline.");
    activeObservation["state"] = "in-progress";
    Exact(expectedPlan, Read(".aura/workflow/plan/project.json"), "Only Observation activation is admitted.");
    var delivered = Read(receipt);
    var deliveredProof = Read(".workflow/runs/RS436/preparation-proof.json");
    var moves = delivered["progress"]!["transitions"]!.AsArray();
    Need(S(delivered,"runId") == "RS436" && S(delivered,"outcome") == "succeeded" &&
        (int?)delivered["attempt"] == 1 && S(delivered["executor"]!,"toolVersion") == "0.1.81" &&
        (bool?)delivered["priorInvocationFailures"]!["firstPassSucceeded"] == true &&
        (int?)delivered["priorInvocationFailures"]!["count"] == 0 && delivered["boundaryViolations"]!.AsArray().Count == 0 &&
        (bool?)deliveredProof["payloadCompiled"] == true && (int?)deliveredProof["rehearsedValidationCount"] == 10 &&
        moves.Count == 2 && S(moves[0]!,"id") == "M12-W01-C01-T1-A" && S(moves[0]!,"beforeState") == "in-progress" &&
        S(moves[0]!,"afterState") == "done" && (bool?)moves[0]!["completed"] == true &&
        S(moves[1]!,"id") == "M12-W01-C01-T1-B" && S(moves[1]!,"beforeState") == "not-ready" &&
        S(moves[1]!,"afterState") == "ready" && (bool?)moves[1]!["completed"] == false, "RS436 durable evidence.");
    static string GitOutput(params string[] arguments)
    {
        using var git = new Process { StartInfo = new ProcessStartInfo
        {
            FileName = "git", UseShellExecute = false, RedirectStandardOutput = true,
            RedirectStandardError = true, StandardOutputEncoding = System.Text.Encoding.UTF8,
            WorkingDirectory = Directory.GetCurrentDirectory()
        }};
        foreach (var argument in arguments) git.StartInfo.ArgumentList.Add(argument);
        Need(git.Start(), "Git source observation unavailable.");
        var output = git.StandardOutput.ReadToEndAsync();
        var errors = git.StandardError.ReadToEndAsync();
        if (!git.WaitForExit(30000)) { git.Kill(entireProcessTree: true); throw new TimeoutException("Git source observation timed out."); }
        Need(git.ExitCode == 0, "Git source observation failed: " + errors.GetAwaiter().GetResult());
        return output.GetAwaiter().GetResult();
    }
    static bool Selected(string path)
    {
        if (path.StartsWith(".workflow/",StringComparison.Ordinal) || path.StartsWith(".aura/",StringComparison.Ordinal)) return false;
        if (path.EndsWith(".csproj",StringComparison.Ordinal)) return true;
        var maintained = path.StartsWith("src/projects/",StringComparison.Ordinal) || path.StartsWith("tests/projects/",StringComparison.Ordinal);
        return (maintained && (path.EndsWith(".cs",StringComparison.Ordinal) || path.EndsWith("/packages.lock.json",StringComparison.Ordinal))) ||
            path is "Directory.Build.props" or "Directory.Packages.props" or "NuGet.config" or "dw.tools.math.slnx" or "global.json";
    }
    var sourceRoster = Read(rosterPath);
    Need(S(sourceRoster,"sourceCommit") == sourcePin && S(sourceRoster,"corroboratingRemoteCommit") == resultPin &&
        S(sourceRoster,"status") == "pinned-tree-snapshot", "Source snapshot identity.");
    var actualBlobs = new Dictionary<string,string>(StringComparer.Ordinal);
    foreach (var row in GitOutput("ls-tree","-rz","--full-tree",sourcePin).Split('\0',StringSplitOptions.RemoveEmptyEntries))
    {
        var separator = row.IndexOf('\t');
        Need(separator > 0, "Malformed tree row.");
        var path = row[(separator+1)..];
        if (!Selected(path)) continue;
        var header = row[..separator].Split(' ');
        Need(header.Length == 3 && header[1] == "blob" && actualBlobs.TryAdd(path,header[2]), "Duplicate or unsupported selected Git entry.");
    }
    var recordedBlobs = Objects(sourceRoster,"entries").ToDictionary(x => S(x,"path"), x => S(x,"blob"),StringComparer.Ordinal);
    Need(actualBlobs.Count == 391 && recordedBlobs.Count == 391 && actualBlobs.All(x => recordedBlobs.TryGetValue(x.Key,out var hash) && hash == x.Value), "Exact pinned source roster differs.");
    Need(!GitOutput("diff","--name-only","-z",sourcePin,"--").Split('\0',StringSplitOptions.RemoveEmptyEntries).Any(Selected),
        "Tracked source drift from Question pin.");
    Need(!GitOutput("ls-files","--others","--exclude-standard","-z").Split('\0',StringSplitOptions.RemoveEmptyEntries).Any(Selected),
        "Unexpected untracked selected source.");
    var sourcePaths = actualBlobs.Keys.ToArray();
    Need(sourcePaths.Count(x => x.EndsWith(".csproj",StringComparison.Ordinal)) == 123 &&
        sourcePaths.Count(x => x.StartsWith("src/projects/",StringComparison.Ordinal) && x.EndsWith(".cs",StringComparison.Ordinal)) == 88 &&
        sourcePaths.Count(x => x.StartsWith("tests/projects/",StringComparison.Ordinal) && x.EndsWith(".cs",StringComparison.Ordinal)) == 151 &&
        sourcePaths.Count(x => x.StartsWith("tests/consumers/",StringComparison.Ordinal) && x.EndsWith(".csproj",StringComparison.Ordinal)) == 49 &&
        sourcePaths.Count(x => x.EndsWith("/packages.lock.json",StringComparison.Ordinal)) == 24, "Source roster cardinalities.");
    var maintainedProjects = System.Xml.Linq.XDocument.Load("dw.tools.math.slnx").Descendants("Project").Select(x => (string)x.Attribute("Path")!).ToArray();
    Need(maintainedProjects.Length == 24 && maintainedProjects.Distinct(StringComparer.Ordinal).Count() == 24 &&
        maintainedProjects.All(x => actualBlobs.ContainsKey(x) && actualBlobs.ContainsKey(Path.GetDirectoryName(x)!.Replace('\\','/') + "/packages.lock.json")), "Maintained source/lock roster.");
    var provider = sourceRoster["providerCandidate"]!;
    Need(S(provider,"repository") == "aihallot/dw.tools" && S(provider,"sourceRevision") == "96fbad542ec63e275a9712e44ff1bfcb4bab53f2" &&
        S(provider,"ownerRecordedVersion") == "20260.20261026.1010" &&
        (bool?)provider["physicalAvailabilityVerified"] == false && (bool?)provider["binaryParityVerified"] == false &&
        (bool?)provider["net11ConsumerQualified"] == false && File.Exists(decisionPath), "Reuse disposition must not claim provider admission.");
    Console.WriteLine("MATH-RS437-M12-SOURCE|trackedBlobs=391|projects=123|maintained=24|sourceCs=88|testCs=151|consumerProjects=49|locks=24|nativeObservation=in-progress|apiObserved=false|PASS");
    return;
}
if (args is ["--m12-question-complete"])
{
    const string pin = "155d0d9aa2c3b2237c5a2b30e44a504a710cc366";
    const string decisionPath = "docs/planning/decisions/m12-source-api-evidence-inventory-protocol-rs436.md";
    const string protocolPath = "docs/engineering/m12-source-api-inventory-protocol-rs436.json";
    var expectedCanonical = AtBaseline(pin, "docs/planning/backlog.json");
    Need(S(expectedCanonical, "plan_version") == "0.1.198", "RS435 canonical pin.");
    string[] activeIds = ["M12", "M12-W01", "M12-W01-C01", "M12-W01-C01-T1", "M12-W01-C01-T1-A"];
    var ids = activeIds.ToHashSet(StringComparer.Ordinal);
    var active = Canonical(expectedCanonical).Where(x => ids.Contains(S(x,"id"))).ToArray();
    Need(active.Length == ids.Count && active.All(x => S(x,"status") == "ready" && x["evidence"]!.AsArray().Count == 0), "RS435 canonical readiness frontier.");
    foreach (var node in active) node["status"] = "in_progress";
    var inventory = active.Single(x => S(x,"id") == "M12-W01-C01");
    inventory["files"]!.AsArray().Add((JsonNode?)JsonValue.Create(decisionPath));
    inventory["files"]!.AsArray().Add((JsonNode?)JsonValue.Create(protocolPath));
    inventory["refinement"] = "RS435 durable activation reconciled. RS436 specifies pinned source, project, metadata and evidence observation with an exact roster, independent negative controls and resource limits. Observation must qualify or reuse the missing metadata reader and gather real evidence before modernization.";
    inventory["readiness"] = "RS435 delivered five native Question activation transitions; RS436 reconciles those statuses as in_progress and targets native Question closure and Observation readiness. Canonical closure and Observation readiness await durable RS436 evidence.";
    expectedCanonical["plan_version"] = "0.1.199";
    Exact(expectedCanonical, Read("docs/planning/backlog.json"), "RS436 canonical delta differs from pinned RS435.");
    var expectedNative = AtBaseline(pin, ".aura/workflow/plan/project.json");
    var nativeNodes = Objects(expectedNative, "milestones").SelectMany(Walk).ToArray();
    Need(nativeNodes.Length == 949, "Native roster.");
    var question = nativeNodes.Single(x => S(x,"id") == "M12-W01-C01-T1-A");
    var observation = nativeNodes.Single(x => S(x,"id") == "M12-W01-C01-T1-B");
    Need(S(question,"state") == "in-progress" && S(observation,"state") == "not-ready", "RS435 native baseline.");
    question["state"] = "done";
    observation["state"] = "ready";
    Exact(expectedNative, Read(".aura/workflow/plan/project.json"), "Only Question closure and Observation readiness are admitted.");
    var prior = Read(".aura/workflow/reports/RS435/attempt-001.json");
    var priorProof = Read(".workflow/runs/RS435/preparation-proof.json");
    var transitions = prior["progress"]!["transitions"]!.AsArray();
    Need(S(prior,"runId") == "RS435" && S(prior,"outcome") == "succeeded" && (int?)prior["attempt"] == 1 &&
        S(prior["executor"]!,"toolVersion") == "0.1.81" && (bool?)prior["priorInvocationFailures"]!["firstPassSucceeded"] == true &&
        (int?)prior["priorInvocationFailures"]!["count"] == 0 && prior["boundaryViolations"]!.AsArray().Count == 0 &&
        transitions.Count == ids.Count && transitions.Select(x => S(x!,"id")).ToHashSet(StringComparer.Ordinal).SetEquals(ids) &&
        transitions.All(x => S(x!,"beforeState") == "ready" && S(x!,"afterState") == "in-progress" && (bool?)x!["completed"] == false) &&
        (bool?)priorProof["payloadCompiled"] == true && (int?)priorProof["rehearsedValidationCount"] == 10, "RS435 durable activation evidence differs.");
    var recipe = Read(protocolPath);
    Need((int?)recipe["schemaVersion"] == 1 && S(recipe,"status") == "specified-not-observed" &&
        S(recipe,"sourceCommit") == pin && S(recipe,"sdk") == "11.0.100" &&
        S(recipe,"targetFramework") == "net11.0" && S(recipe,"languageVersion") == "15.0", "Protocol pin.");
    var projectRoster = System.Xml.Linq.XDocument.Load("dw.tools.math.slnx").Descendants("Project").Select(x => (string)x.Attribute("Path")!).ToArray();
    var recordedRoster = recipe["maintainedProjects"]!.AsArray().Select(x => (string)x!).ToArray();
    Need(projectRoster.Length == 24 && recordedRoster.Length == 24 && projectRoster.Distinct(StringComparer.Ordinal).Count() == 24 &&
        projectRoster.ToHashSet(StringComparer.Ordinal).SetEquals(recordedRoster) && projectRoster.Count(x => x.StartsWith("src/projects/", StringComparison.Ordinal)) == 13 &&
        projectRoster.Count(x => x.StartsWith("tests/projects/", StringComparison.Ordinal)) == 11 &&
        projectRoster.All(x => File.Exists(x) && File.Exists(Path.Combine(Path.GetDirectoryName(x)!, "packages.lock.json"))), "Maintained project roster or locks.");
    var controlIds = recipe["negativeControls"]!.AsArray().Select(x => (string)x!).ToArray();
    Need(controlIds.Length == 6 && controlIds.ToHashSet(StringComparer.Ordinal).SetEquals(new[] { "missing-maintained-project", "duplicate-project-or-member-key", "source-or-assembly-digest-drift", "unsupported-or-malformed-metadata", "nonpublic-member-excluded", "overloads-distinct" }), "Independent control specification.");
    var observationSpec = recipe["observation"]!;
    var reportFields = recipe["reportContract"]!["requiredRootFields"]!.AsArray().Select(x => (string)x!).ToArray();
    Need(S(observationSpec,"implementationStatus") == "not-yet-implemented-or-qualified" &&
        S(observationSpec,"implementation") == "docs/engineering/InspectM12SourceApiInventory.cs" && S(observationSpec,"reportPath") == "docs/engineering/m12-source-api-inventory-observation.json" &&
        observationSpec["commands"]!.AsArray().Count == 5 &&
        (int?)recipe["limits"]!["maxObservationSeconds"] == 1200 &&
        reportFields.Length == 14 && reportFields.ToHashSet(StringComparer.Ordinal).SetEquals(new[] { "schemaVersion", "sourceCommit", "sdk", "targetFramework", "configuration", "trackedRoster", "projects", "assemblies", "apiMembers", "historicalEvidence", "toolDispositions", "negativeControls", "limits", "status" }) &&
        File.Exists(decisionPath), "Observation recipe or bounds missing.");
    Console.WriteLine("MATH-RS436-M12-QUESTION|canonicalActive=5|nativeQuestion=done|nativeObservation=ready|maintainedProjects=24|controlsSpecified=6|observed=false|PASS");
    return;
}
if (args.Length > 1 || (args.Length == 1 && args[0] is not ("--m12-ready" or "--m12-question-active")))
    throw new ArgumentException("Expected historical admission, --m12-ready or --m12-question-active.");
var readiness = args.Length == 1;
var questionActive = args.Length == 1 && args[0] == "--m12-question-active";
var readyIds = new HashSet<string>(StringComparer.Ordinal) { "M12", "M12-W01", "M12-W01-C01", "M12-W01-C01-T1", "M12-W01-C01-T1-A" };
var old=AtBaseline(Baseline, "docs/planning/backlog.json");
var oldNative=AtBaseline(Baseline, ".aura/workflow/plan/project.json");
var current=Read("docs/planning/backlog.json");
var native=Read(".aura/workflow/plan/project.json");
var proposal=Read(Proposal);
Need(S(old,"plan_version")=="0.1.196" && S(old,"status")=="done","Historical version.");
Need(S(current,"plan_version")==(questionActive ? "0.1.198" : "0.1.197") && S(current,"status")=="in_progress","Target version.");
Need(S(proposal["baseline"]!,"commit")==Baseline && S(proposal,"target_plan_version")=="0.1.197","Proposal identity.");
var expectedNewCanonical=proposal.DeepClone().AsObject();
if (questionActive)
{
    var projected=Canonical(expectedNewCanonical).Where(x=>readyIds.Contains(S(x,"id"))).ToArray();
    Need(projected.Length==readyIds.Count && projected.All(x=>S(x,"status")=="planned" && x["evidence"]!.AsArray().Count==0),"Canonical readiness baseline differs.");
    foreach(var item in projected) item["status"]="ready";
    var inventory=projected.Single(x=>S(x,"id")=="M12-W01-C01");
    inventory["files"]=new JsonArray(JsonValue.Create("dw.tools.math.slnx"), JsonValue.Create("global.json"), JsonValue.Create("Directory.Build.props"), JsonValue.Create("Directory.Packages.props"), JsonValue.Create("NuGet.config"), JsonValue.Create("docs/engineering/m10-cutover-readiness-verification-rs409.json"), JsonValue.Create("docs/engineering/VerifyM10ProductionCutover.cs"), JsonValue.Create("docs/engineering/InspectM10ProjectDispositions.cs"), JsonValue.Create("docs/engineering/InspectM8Net11PackageGraph.cs"), JsonValue.Create("docs/engineering/InspectM8W02TestCoverage.cs"), JsonValue.Create("docs/engineering/InspectM8Net11NumericApiSignals.cs"), JsonValue.Create("tools/dw.tools.math.discovery-bindings/Program.cs"), JsonValue.Create("tools/dw.tools.math.nuget-preflight/Program.cs"), JsonValue.Create("docs/discovery/qualification/GenerateM8MathSkill.cs"), JsonValue.Create("docs/planning/decisions/m12-source-api-evidence-inventory-question-rs435.md"));
    inventory["commands"]=new JsonArray(JsonValue.Create("dotnet run --file docs/engineering/VerifyM10ProductionCutover.cs -- --target"), JsonValue.Create("dotnet run --file docs/engineering/InspectM8Net11PackageGraph.cs -- --check"), JsonValue.Create("dotnet run --file docs/engineering/InspectM8W02TestCoverage.cs -- --check"), JsonValue.Create("dotnet run --file docs/engineering/InspectM8Net11NumericApiSignals.cs -- --check"), JsonValue.Create("dotnet run --file docs/planning/ValidatePlan.cs -- --check"));
    inventory["refinement"]="Reconcile the exact RS431 readiness evidence; activate only the Question chain. Reuse historical M10 cutover/roster receipts, current source graph and project-reference inspectors; distinguish lexical signals, declared test references, actual code coverage, selected CLR fingerprints and a complete metadata-only inventory. Specify bounded observation outputs and negative oracles before any new helper or locked build.";
    inventory["readiness"]="RS431 delivered five native readiness transitions; RS435 projects those five statuses as ready and requests native Question activation. Observation and Decision remain unstarted. No new inventory execution or benchmark claim.";
}
foreach(var key in new[]{"releases","work_packages","chunks","requirements","source_coverage"})
    CheckAppend(old[key]!.AsArray(),expectedNewCanonical[key]!.AsArray(),current[key]!.AsArray(),key);
foreach(var key in old.Select(x=>x.Key).Except(new[]{"releases","work_packages","chunks","requirements","source_coverage","plan_version","status"}))
    Exact(old[key],current[key],"Changed historical authority "+key);
Need(current.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(old.Select(x=>x.Key)),"Canonical root fields.");
Exact(oldNative["project"],native["project"],"Native identity.");
Exact(oldNative["schemaVersion"],native["schemaVersion"],"Native schema.");
Need(native.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(oldNative.Select(x=>x.Key)),"Native root fields.");
var expectedNewNative = proposal["native_milestones"]!.AsArray().DeepClone().AsArray();
if (readiness)
{
    var candidates = expectedNewNative.SelectMany(x=>Walk(x!)).Where(x=>readyIds.Contains(S(x,"id"))).ToArray();
    Need(candidates.Length==readyIds.Count && candidates.All(x=>S(x,"state")=="not-ready"),"Readiness baseline differs.");
    foreach (var candidate in candidates) candidate["state"]=questionActive ? "in-progress" : "ready";
}
CheckAppend(oldNative["milestones"]!.AsArray(),expectedNewNative,native["milestones"]!.AsArray(),"milestones");
var oldC=Canonical(old).ToArray();
var oldN=Objects(oldNative,"milestones").SelectMany(Walk).ToArray();
var c=Canonical(current).ToArray();
var n=Objects(native,"milestones").SelectMany(Walk).ToArray();
Need(oldC.Length==636 && oldN.Length==630 && oldC.All(x=>S(x,"status")=="done") && oldN.All(x=>S(x,"state")=="done"),"Historical completion boundary.");
Need(c.Length==955 && n.Length==949,"Target cardinality.");
var oldCIds=oldC.Select(x=>S(x,"id")).ToHashSet(StringComparer.Ordinal);
var oldNIds=oldN.Select(x=>S(x,"id")).ToHashSet(StringComparer.Ordinal);
var newC=c.Where(x=>!oldCIds.Contains(S(x,"id"))).ToArray();
var newN=n.Where(x=>!oldNIds.Contains(S(x,"id"))).ToArray();
Need(newC.Length==319 && newN.Length==319 && newC.All(x=>S(x,"status")== (questionActive && readyIds.Contains(S(x,"id")) ? "ready" : "planned") && x["evidence"]!.AsArray().Count==0) && newN.All(x=>S(x,"state")== (readiness && readyIds.Contains(S(x,"id")) ? (questionActive ? "in-progress" : "ready") : "not-ready")),"New scope must match the exact readiness frontier.");
Need(newC.Select(x=>S(x,"id")).ToHashSet(StringComparer.Ordinal).SetEquals(newN.Select(x=>S(x,"id"))),"New ID parity.");
Need(c.Select(x=>S(x,"id")).Distinct(StringComparer.OrdinalIgnoreCase).Count()==c.Length && n.Select(x=>S(x,"id")).Distinct(StringComparer.OrdinalIgnoreCase).Count()==n.Length,"Duplicate node.");
Need(oldCIds.Except(oldNIds).OrderBy(x=>x,StringComparer.Ordinal).SequenceEqual(c.Select(x=>S(x,"id")).Except(n.Select(x=>S(x,"id"))).OrderBy(x=>x,StringComparer.Ordinal)),"Historical omissions changed.");
Need(proposal["releases"]!.AsArray().Count==9 && proposal["work_packages"]!.AsArray().Count==15 && proposal["chunks"]!.AsArray().Count==59 && proposal["requirements"]!.AsArray().Count==59,"Admitted scope roster.");
Need(Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(System.Text.Encoding.UTF8.GetString(File.ReadAllBytes(Audit)).Replace("\r\n","\n",StringComparison.Ordinal)))).ToLowerInvariant()=="c0968488df8ecf89dc913f03b5c92c58c8bb6a81dfb11cd2ccdb271f07602272","Audit byte identity.");
Need(File.Exists("docs/planning/math-2.0/discovery-generation.md") && File.Exists("docs/planning/math-2.0/roadmap.md"),"Missing source documents.");
var rs429=Read(".aura/workflow/reports/RS429/attempt-001.json");
Need(S(rs429,"outcome")=="succeeded" && (int?)rs429["attempt"]==1 && (bool?)rs429["priorInvocationFailures"]?["firstPassSucceeded"]==true && (int?)rs429["priorInvocationFailures"]?["count"]==0 && S(rs429["executor"]!,"toolVersion")=="0.1.81" && rs429["boundaryViolations"]!.AsArray().Count==0,"RS429 evidence.");
if (readiness)
{
    const string admitted = "3805e8b69416081a9030371917f9586f167b09b6";
    if (!questionActive)
        Exact(AtBaseline(admitted,"docs/planning/backlog.json"),current,"Canonical readiness reconciliation must await durable native evidence.");
    var rs430=Read(".aura/workflow/reports/RS430/attempt-001.json");
    var proof=Read(".workflow/runs/RS430/preparation-proof.json");
    Need(S(rs430,"outcome")=="succeeded" && (int?)rs430["attempt"]==1 && (bool?)rs430["priorInvocationFailures"]?["firstPassSucceeded"]==true && (int?)rs430["priorInvocationFailures"]?["count"]==0 && S(rs430["executor"]!,"toolVersion")=="0.1.81" && rs430["boundaryViolations"]!.AsArray().Count==0 && rs430["progress"]!["transitions"]!.AsArray().Count==0 && (bool?)proof["payloadCompiled"]==true && (int?)proof["rehearsedValidationCount"]==10,"RS430 durable admission differs.");
    Need(File.Exists("docs/planning/decisions/m12-source-api-evidence-inventory-readiness-rs431.md"),"Missing inventory scope decision.");
    if (questionActive)
    {
        var rs431=Read(".aura/workflow/reports/RS431/attempt-001.json");
        var moves=rs431["progress"]!["transitions"]!.AsArray();
        Need(S(rs431,"runId")=="RS431" && S(rs431,"outcome")=="succeeded" &&
            (int?)rs431["attempt"]==1 && (bool?)rs431["priorInvocationFailures"]?["firstPassSucceeded"]==true &&
            (int?)rs431["priorInvocationFailures"]?["count"]==0 &&
            S(rs431["executor"]!,"toolVersion")=="0.1.81" &&
            rs431["boundaryViolations"]!.AsArray().Count==0 && moves.Count==readyIds.Count &&
            moves.Select(x=>S(x!,"id")).ToHashSet(StringComparer.Ordinal).SetEquals(readyIds) &&
            moves.All(x=>S(x!,"beforeState")=="not-ready" && S(x!,"afterState")=="ready" && (bool?)x!["completed"]==false),
            "RS431 durable readiness transition differs.");
        Need(File.Exists("docs/planning/decisions/m12-source-api-evidence-inventory-question-rs435.md"),"Question scope record missing.");
        Console.WriteLine("MATH-RS435-M12-QUESTION|canonicalReady=5|nativeActive=5|newNativeNotReady=314|historicalDone=630|canonicalPlan=0.1.198|publication=false|PASS");
    }
    else
        Console.WriteLine("MATH-RS431-M12-READINESS|ready=5|newNativeNotReady=314|historicalDone=630|canonicalPlan=0.1.197|publication=false|PASS");
}
else
    Console.WriteLine("MATH-RS430-ADMISSION|oldCanonicalDone=636|oldNativeDone=630|newPlanned=319|newNativeNotReady=319|phases=59|publication=false|PASS");
