using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
const string priorReceipt=".aura/workflow/reports/RS646/attempt-001.json";
p.Workflow.RequirePriorSuccess("RS646",1,"test: verify minimal exact rational and quantity wire","0.1.82",0,0,0,true);
p.Require.JsonValueEquals(priorReceipt,"/validations/0/Id",JsonValue.Create("math-rs646-independent-wire-verify"));
p.Require.JsonValueEquals(priorReceipt,"/validations/0/ExitCode",JsonValue.Create(0));
p.Require.JsonValueEquals(priorReceipt,"/validations/1/Id",JsonValue.Create("math-rs646-quantity-regression"));
p.Require.JsonValueEquals(priorReceipt,"/validations/1/ExitCode",JsonValue.Create(0));
p.Require.JsonValueEquals(priorReceipt,"/validations/2/Id",JsonValue.Create("math-rs646-ir-regression"));
p.Require.JsonValueEquals(priorReceipt,"/validations/2/ExitCode",JsonValue.Create(0));
p.Require.JsonValueEquals(priorReceipt,"/boundaryViolations",new JsonArray());
p.ProjectPlan.RequireNodeState("M12","done");
p.ProjectPlan.RequireNodeState("M13","blocked");
p.ProjectPlan.RequireNodeState("M13-W01-C03-T1-V","blocked");
p.ProjectPlan.RequireNodeState("M13-W02-C05","not-ready");
foreach(var id in new[]{"M15","M15-W01","M15-W01-C05"})p.ProjectPlan.RequireNodeState(id,"in-progress");
foreach(var id in new[]{"M15-W01-C01","M15-W01-C01-T1","M15-W01-C01-T1-C","M15-W01-C05-T1-R","M15-W01-C05-T1-G"})p.ProjectPlan.RequireNodeState(id,"done");
foreach(var id in new[]{"M15-W01-C02","M15-W01-C03","M15-W01-C04","M15-W01-C05-T2-G","M15-W01-C05-T2-V"})p.ProjectPlan.RequireNodeState(id,"not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.325"),JsonValue.Create("0.1.326"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m15-minimal-wire-source-closure-rs647.md"));
string[] verifyEvidence=[".aura/workflow/reports/RS646/attempt-001.json","docs/planning/decisions/m15-minimal-wire-independent-verification-rs646.md","docs/planning/decisions/m15-minimal-wire-source-closure-rs647.md"];
string[] taskEvidence=[".aura/workflow/reports/RS642/attempt-002.json","docs/planning/decisions/m15-minimal-wire-red-observation-rs642.md","docs/planning/decisions/m15-minimal-wire-red-closure-rs643.md",".aura/workflow/reports/RS644/attempt-001.json","docs/planning/decisions/m15-minimal-wire-green-implementation-rs644.md","docs/planning/decisions/m15-minimal-wire-green-closure-rs645.md",".aura/workflow/reports/RS646/attempt-001.json","docs/planning/decisions/m15-minimal-wire-independent-verification-rs646.md","docs/planning/decisions/m15-minimal-wire-source-closure-rs647.md"];
string[] redEvidence=[".aura/workflow/reports/RS642/attempt-002.json","docs/planning/decisions/m15-minimal-wire-red-observation-rs642.md","docs/planning/decisions/m15-minimal-wire-red-closure-rs643.md"];
string[] greenEvidence=[".aura/workflow/reports/RS644/attempt-001.json","docs/planning/decisions/m15-minimal-wire-green-implementation-rs644.md","docs/planning/decisions/m15-minimal-wire-green-closure-rs645.md"];
string[] beforeFiles=["docs/planning/decisions/m15-quantity-architecture-adr-rs640.md","docs/planning/evidence/m15-minimal-wire-oracles-rs640.json","docs/coordination/handovers/dt-math-pkg-id-001-rs637.md","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactBinaryNumber.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities.standard/StandardUnitCatalog.cs","src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/StandardExpressionUnitResolver.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonGuard.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.quantities.tests/M15WireRedTests.cs","src/projects/dw.quantities/ExactRationalWireCodec.cs","src/projects/dw.quantities.standard/ExactQuantityWireCodec.cs",".aura/workflow/reports/RS640/attempt-001.json","docs/planning/decisions/m15-architecture-closure-and-wire-readiness-rs641.md",".aura/workflow/reports/RS641/attempt-001.json","docs/planning/decisions/m15-minimal-wire-red-observation-rs642.md",".aura/workflow/reports/RS642/attempt-002.json","docs/planning/decisions/m15-minimal-wire-red-closure-rs643.md",".aura/workflow/reports/RS643/attempt-001.json","docs/planning/decisions/m15-minimal-wire-green-implementation-rs644.md","tests/projects/dw.quantities.tests/M15WireGreenTests.cs",".aura/workflow/reports/RS644/attempt-001.json","docs/planning/decisions/m15-minimal-wire-green-closure-rs645.md","tests/projects/dw.quantities.tests/M15WireVerifyTests.cs",".aura/workflow/reports/RS645/attempt-001.json","docs/planning/decisions/m15-minimal-wire-independent-verification-rs646.md",".aura/workflow/reports/RS635/attempt-001.json"];
string[] afterFiles=["docs/planning/decisions/m15-quantity-architecture-adr-rs640.md","docs/planning/evidence/m15-minimal-wire-oracles-rs640.json","docs/coordination/handovers/dt-math-pkg-id-001-rs637.md","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactBinaryNumber.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities.standard/StandardUnitCatalog.cs","src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/StandardExpressionUnitResolver.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonGuard.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.quantities.tests/M15WireRedTests.cs","src/projects/dw.quantities/ExactRationalWireCodec.cs","src/projects/dw.quantities.standard/ExactQuantityWireCodec.cs",".aura/workflow/reports/RS640/attempt-001.json","docs/planning/decisions/m15-architecture-closure-and-wire-readiness-rs641.md",".aura/workflow/reports/RS641/attempt-001.json","docs/planning/decisions/m15-minimal-wire-red-observation-rs642.md",".aura/workflow/reports/RS642/attempt-002.json","docs/planning/decisions/m15-minimal-wire-red-closure-rs643.md",".aura/workflow/reports/RS643/attempt-001.json","docs/planning/decisions/m15-minimal-wire-green-implementation-rs644.md","tests/projects/dw.quantities.tests/M15WireGreenTests.cs",".aura/workflow/reports/RS644/attempt-001.json","docs/planning/decisions/m15-minimal-wire-green-closure-rs645.md","tests/projects/dw.quantities.tests/M15WireVerifyTests.cs",".aura/workflow/reports/RS645/attempt-001.json","docs/planning/decisions/m15-minimal-wire-independent-verification-rs646.md",".aura/workflow/reports/RS635/attempt-001.json",".aura/workflow/reports/RS646/attempt-001.json","docs/planning/decisions/m15-minimal-wire-source-closure-rs647.md","docs/distribution/exact-math-packages.md","docs/distribution/electrochemical-nuget-candidate.md","docs/distribution/nuget-federation-f10-standard-published.md","docs/distribution/nuget-federation-f4-quantities-published-qualified.json","docs/distribution/nuget-federation-f7-expression-published-qualified.json","docs/distribution/nuget-federation-f10-standard-published-qualified.json","docs/planning/evidence/M0-W02-C01-owner-rights-attestation.json","docs/coordination/handovers/dt-math-pkg-id-001-rs637.json"];
const string beforeReadiness="RS646 activates independent VERIFY against the retained RS635 finite catalogue roster, exact canonical/refusal bounds and local API/dependency disposition. Focused wire checks precede selected quantity/IR regressions. Actual evidence is required before T1 closure or T2 readiness.";
const string afterReadiness="RS647 reconciles actual 105/105 RS646 tests and independent 78-identity source evidence, closes VERIFY and T1, and readies only immutable package T2 RED. Source contract qualified within its bounded scope; EXT-MATH-WIRE remains HOLD pending independent package availability.";
const string beforeRefinement="T1 RED: observe missing proposed ExactRationalWireCodec, ExactQuantityWireCodec and ExactQuantityWireValue in the actual compiled core/Standard surface, with existing exact decimal/binary/normalization, mass conversion, profile ambiguity and IR compatibility controls. Reuse existing quantity MSTest project and the pinned expected-only corpus; no production mutation in RED. GREEN: implement in the two existing projects, nested versioned exact rational envelope, explicit stable catalogue/version/profile/unit and unknown/explicit mass kind, strict canonical UTF-8, independent 256-digit/16 KiB/depth/ID/exponent bounds. Refuse unsupported transforms and identities; do not change legacy Quantity or math-ir/1. VERIFY: qualify canonical byte positives/negatives, replay and historical API/IR compatibility. T2 separately audits coherent exact package pins and qualified immutable package-only availability; new publication requires separate authorization. C05 depends only on C01; no provider, generator, Discovery, expanded catalogue or full typed model dependency. RS641 reconciles the delivered C01 ADR and readies this phase, T1 and RED only. The 12 positive, 35 negative and four byte-boundary fixtures are expectations, not executed results. Keep GREEN, VERIFY and package-only T2 planned until their actual predecessor evidence. RS642 activates the three ready nodes and adds six focused test-only observations. The strict absence assertion will be replaced by positive API contract checks during GREEN; the retained compatibility controls remain. No new-wire vector result or package availability is claimed. RS643 closes RED from the actual corrected six-test report, preserves the five compatibility controls for GREEN, and readies only the bounded source implementation. VERIFY and immutable package-only T2 remain separate. RS644 implements the bounded source candidate in the two existing projects; embeds the unchanged oracle resource in the existing test project; replaces only the historical absence assertion and adds positive, negative, byte, encode, shape/depth and culture controls. No production dependency or package admission. RS645 closes GREEN from the delivered actual 12-test report: 12 positive, 35 negative, four byte vectors in both codecs, 18 encode refusals and five retained compatibility tests. VERIFY independently accounts for the complete finite catalogue/identity/profile roster, canonical/refusal bounds and public API disposition, then replays relevant quantity and IR regressions. T2 remains separate. RS646 adds test-only independent catalogue rows from RS635, canonical base replay and two-way identity refusals, simultaneous/asymmetric numeric limits, nested lexical/byte boundaries, explicit public record member accounting and non-BCL assembly closure. Retains the GREEN corpus and runs selected quantity and IR regressions. No production mutation or package admission.";
const string afterRefinement="T1 RED: observe missing proposed ExactRationalWireCodec, ExactQuantityWireCodec and ExactQuantityWireValue in the actual compiled core/Standard surface, with existing exact decimal/binary/normalization, mass conversion, profile ambiguity and IR compatibility controls. Reuse existing quantity MSTest project and the pinned expected-only corpus; no production mutation in RED. GREEN: implement in the two existing projects, nested versioned exact rational envelope, explicit stable catalogue/version/profile/unit and unknown/explicit mass kind, strict canonical UTF-8, independent 256-digit/16 KiB/depth/ID/exponent bounds. Refuse unsupported transforms and identities; do not change legacy Quantity or math-ir/1. VERIFY: qualify canonical byte positives/negatives, replay and historical API/IR compatibility. T2 separately audits coherent exact package pins and qualified immutable package-only availability; new publication requires separate authorization. C05 depends only on C01; no provider, generator, Discovery, expanded catalogue or full typed model dependency. RS641 reconciles the delivered C01 ADR and readies this phase, T1 and RED only. The 12 positive, 35 negative and four byte-boundary fixtures are expectations, not executed results. Keep GREEN, VERIFY and package-only T2 planned until their actual predecessor evidence. RS642 activates the three ready nodes and adds six focused test-only observations. The strict absence assertion will be replaced by positive API contract checks during GREEN; the retained compatibility controls remain. No new-wire vector result or package availability is claimed. RS643 closes RED from the actual corrected six-test report, preserves the five compatibility controls for GREEN, and readies only the bounded source implementation. VERIFY and immutable package-only T2 remain separate. RS644 implements the bounded source candidate in the two existing projects; embeds the unchanged oracle resource in the existing test project; replaces only the historical absence assertion and adds positive, negative, byte, encode, shape/depth and culture controls. No production dependency or package admission. RS645 closes GREEN from the delivered actual 12-test report: 12 positive, 35 negative, four byte vectors in both codecs, 18 encode refusals and five retained compatibility tests. VERIFY independently accounts for the complete finite catalogue/identity/profile roster, canonical/refusal bounds and public API disposition, then replays relevant quantity and IR regressions. T2 remains separate. RS646 adds test-only independent catalogue rows from RS635, canonical base replay and two-way identity refusals, simultaneous/asymmetric numeric limits, nested lexical/byte boundaries, explicit public record member accounting and non-BCL assembly closure. Retains the GREEN corpus and runs selected quantity and IR regressions. No production mutation or package admission. RS647 closes T1 from actual 105/105 tests, 229 independent round trips, 821 identity substitutions refused in both directions, numeric/lexical boundaries and compiled API/dependency accounting. T2 RED audits the existing release route, exact historical archive identities and coherent new package graph before candidate build; do not mix old exact core pins or select unbuilt versions. Independent locked package-only evidence and separate owner authorization for exact immutable publication remain mandatory.";
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.326";
    if(!target&&(string?)root["plan_version"]!="0.1.325")throw new InvalidOperationException("RS647 version.");
    var chunk=Find(root,"chunks","M15-W01-C05");
    var task=Find(chunk,"tasks","M15-W01-C05-T1");
    var red=Find(task,"subtasks","M15-W01-C05-T1-R");
    var green=Find(task,"subtasks","M15-W01-C05-T1-G");
    var verify=Find(task,"subtasks","M15-W01-C05-T1-V");
    var package=Find(chunk,"tasks","M15-W01-C05-T2");
    var packageRed=Find(package,"subtasks","M15-W01-C05-T2-R");
    var packageGreen=Find(package,"subtasks","M15-W01-C05-T2-G");
    var packageVerify=Find(package,"subtasks","M15-W01-C05-T2-V");
    if((string?)Find(root,"chunks","M15-W01-C01")["status"]!="done"||
       (string?)chunk["status"]!="in_progress"||Strings(chunk,"evidence").Length!=0||
       (string?)red["status"]!="done"||!Strings(red,"evidence").SequenceEqual(redEvidence,StringComparer.Ordinal)||
       (string?)green["status"]!="done"||!Strings(green,"evidence").SequenceEqual(greenEvidence,StringComparer.Ordinal)||
       (string?)verify["status"]!=(target?"done":"in_progress")||
       !Strings(verify,"evidence").SequenceEqual(target?verifyEvidence:Array.Empty<string>(),StringComparer.Ordinal)||
       (string?)task["status"]!=(target?"done":"in_progress")||
       !Strings(task,"evidence").SequenceEqual(target?taskEvidence:Array.Empty<string>(),StringComparer.Ordinal)||
       new[]{package,packageRed}.Any(x=>(string?)x["status"]!=(target?"ready":"planned")||Strings(x,"evidence").Length!=0)||
       new[]{packageGreen,packageVerify}.Any(x=>(string?)x["status"]!="planned")||
       !Strings(chunk,"depends_on").SequenceEqual(["M15-W01-C01"],StringComparer.Ordinal)||
       !Strings(chunk,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
       (string?)chunk["readiness"]!=(target?afterReadiness:beforeReadiness)||
       (string?)chunk["refinement"]!=(target?afterRefinement:beforeRefinement))
        throw new InvalidOperationException("RS647 canonical baseline or target mismatch.");
    if(!target)
    {
        verify["status"]="done";verify["evidence"]=p.Json.StringArray(verifyEvidence);
        task["status"]="done";task["evidence"]=p.Json.StringArray(taskEvidence);
        package["status"]="ready";packageRed["status"]="ready";
        chunk["files"]=p.Json.StringArray(afterFiles);
        chunk["readiness"]=afterReadiness;
        chunk["refinement"]=afterRefinement;
        root["plan_version"]="0.1.326";
    }
});
p.ProjectPlan.ConvergeNodeToDone("M15-W01-C05-T1-V");
p.ProjectPlan.ConvergeNodeToDone("M15-W01-C05-T1");
p.ProjectPlan.TransitionNode("M15-W01-C05-T2","not-ready","ready");
p.ProjectPlan.TransitionNode("M15-W01-C05-T2-R","not-ready","ready");
foreach(var id in new[]{"M15-W01-C05-T1-V","M15-W01-C05-T1"})p.ProjectPlan.RequireNodeState(id,"done");
foreach(var id in new[]{"M15-W01-C05-T2","M15-W01-C05-T2-R"})p.ProjectPlan.RequireNodeState(id,"ready");
using(var renderer=new Process{StartInfo=new ProcessStartInfo
{
    FileName="dotnet",WorkingDirectory=p.RepositoryRoot,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true
}})
{
    foreach(var arg in new[]{"run","--file","docs/planning/ValidatePlan.cs","--","--write"})renderer.StartInfo.ArgumentList.Add(arg);
    if(!renderer.Start())throw new InvalidOperationException("Renderer unavailable.");
    var stdout=renderer.StandardOutput.ReadToEndAsync();var stderr=renderer.StandardError.ReadToEndAsync();
    if(!renderer.WaitForExit(240000)){renderer.Kill(entireProcessTree:true);throw new TimeoutException("Renderer timed out.");}
    var output=stdout.GetAwaiter().GetResult()+"\n"+stderr.GetAwaiter().GetResult();
    Console.WriteLine(output);
    if(renderer.ExitCode!=0)throw new InvalidOperationException("Renderer failed: "+output);
}
return p.Complete();
