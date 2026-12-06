using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS643",1,"docs: close minimal exact wire RED and ready GREEN","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12","done");
p.ProjectPlan.RequireNodeState("M13","blocked");
p.ProjectPlan.RequireNodeState("M13-W01-C03-T1-V","blocked");
p.ProjectPlan.RequireNodeState("M13-W02-C05","not-ready");
foreach(var id in new[]{"M15","M15-W01","M15-W01-C05","M15-W01-C05-T1"})p.ProjectPlan.RequireNodeState(id,"in-progress");
foreach(var id in new[]{"M15-W01-C01","M15-W01-C01-T1","M15-W01-C01-T1-C","M15-W01-C05-T1-R"})p.ProjectPlan.RequireNodeState(id,"done");
foreach(var id in new[]{"M15-W01-C02","M15-W01-C03","M15-W01-C04","M15-W01-C05-T1-V","M15-W01-C05-T2"})p.ProjectPlan.RequireNodeState(id,"not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.322"),JsonValue.Create("0.1.323"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m15-minimal-wire-green-implementation-rs644.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("src/projects/dw.quantities/ExactRationalWireCodec.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("src/projects/dw.quantities.standard/ExactQuantityWireCodec.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("tests/projects/dw.quantities.tests/M15WireRedTests.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("tests/projects/dw.quantities.tests/M15WireGreenTests.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("tests/projects/dw.quantities.tests/dw.quantities.tests.csproj"));
string[] beforeFiles=["docs/planning/decisions/m15-quantity-architecture-adr-rs640.md","docs/planning/evidence/m15-minimal-wire-oracles-rs640.json","docs/coordination/handovers/dt-math-pkg-id-001-rs637.md","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactBinaryNumber.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities.standard/StandardUnitCatalog.cs","src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/StandardExpressionUnitResolver.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonGuard.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.quantities.tests/M15WireRedTests.cs","src/projects/dw.quantities/ExactRationalWireCodec.cs","src/projects/dw.quantities.standard/ExactQuantityWireCodec.cs",".aura/workflow/reports/RS640/attempt-001.json","docs/planning/decisions/m15-architecture-closure-and-wire-readiness-rs641.md",".aura/workflow/reports/RS641/attempt-001.json","docs/planning/decisions/m15-minimal-wire-red-observation-rs642.md",".aura/workflow/reports/RS642/attempt-002.json","docs/planning/decisions/m15-minimal-wire-red-closure-rs643.md"];
string[] afterFiles=["docs/planning/decisions/m15-quantity-architecture-adr-rs640.md","docs/planning/evidence/m15-minimal-wire-oracles-rs640.json","docs/coordination/handovers/dt-math-pkg-id-001-rs637.md","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactBinaryNumber.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities.standard/StandardUnitCatalog.cs","src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/StandardExpressionUnitResolver.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonGuard.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.quantities.tests/M15WireRedTests.cs","src/projects/dw.quantities/ExactRationalWireCodec.cs","src/projects/dw.quantities.standard/ExactQuantityWireCodec.cs",".aura/workflow/reports/RS640/attempt-001.json","docs/planning/decisions/m15-architecture-closure-and-wire-readiness-rs641.md",".aura/workflow/reports/RS641/attempt-001.json","docs/planning/decisions/m15-minimal-wire-red-observation-rs642.md",".aura/workflow/reports/RS642/attempt-002.json","docs/planning/decisions/m15-minimal-wire-red-closure-rs643.md",".aura/workflow/reports/RS643/attempt-001.json","docs/planning/decisions/m15-minimal-wire-green-implementation-rs644.md","tests/projects/dw.quantities.tests/M15WireGreenTests.cs"];
string[] beforeCommands=["dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter FullyQualifiedName~M15WireRedTests -p:RestoreLockedMode=true -p:NuGetAudit=true"];
string[] afterCommands=["dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter FullyQualifiedName~M15WireRedTests -p:RestoreLockedMode=true -p:NuGetAudit=true","dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter \"FullyQualifiedName~M15WireRedTests|FullyQualifiedName~M15WireGreenTests\" -p:RestoreLockedMode=true -p:NuGetAudit=true"];
string[] redEvidence=[".aura/workflow/reports/RS642/attempt-002.json","docs/planning/decisions/m15-minimal-wire-red-observation-rs642.md","docs/planning/decisions/m15-minimal-wire-red-closure-rs643.md"];
const string beforeReadiness="RS643 reconciles the actual RS642 attempt 002 six-test observation, closes RED and readies GREEN only. The new wire API remains absent and all 51 wire vectors remain expected-only until implementation.";
const string afterReadiness="RS644 activates GREEN and adds the two minimal wire codecs, sealed value record, compiled API observations, five retained compatibility controls and independent pinned-vector tests. Actual GREEN evidence is required before closure or VERIFY; package availability remains separate.";
const string beforeRefinement="T1 RED: observe missing proposed ExactRationalWireCodec, ExactQuantityWireCodec and ExactQuantityWireValue in the actual compiled core/Standard surface, with existing exact decimal/binary/normalization, mass conversion, profile ambiguity and IR compatibility controls. Reuse existing quantity MSTest project and the pinned expected-only corpus; no production mutation in RED. GREEN: implement in the two existing projects, nested versioned exact rational envelope, explicit stable catalogue/version/profile/unit and unknown/explicit mass kind, strict canonical UTF-8, independent 256-digit/16 KiB/depth/ID/exponent bounds. Refuse unsupported transforms and identities; do not change legacy Quantity or math-ir/1. VERIFY: qualify canonical byte positives/negatives, replay and historical API/IR compatibility. T2 separately audits coherent exact package pins and qualified immutable package-only availability; new publication requires separate authorization. C05 depends only on C01; no provider, generator, Discovery, expanded catalogue or full typed model dependency. RS641 reconciles the delivered C01 ADR and readies this phase, T1 and RED only. The 12 positive, 35 negative and four byte-boundary fixtures are expectations, not executed results. Keep GREEN, VERIFY and package-only T2 planned until their actual predecessor evidence. RS642 activates the three ready nodes and adds six focused test-only observations. The strict absence assertion will be replaced by positive API contract checks during GREEN; the retained compatibility controls remain. No new-wire vector result or package availability is claimed. RS643 closes RED from the actual corrected six-test report, preserves the five compatibility controls for GREEN, and readies only the bounded source implementation. VERIFY and immutable package-only T2 remain separate.";
const string afterRefinement="T1 RED: observe missing proposed ExactRationalWireCodec, ExactQuantityWireCodec and ExactQuantityWireValue in the actual compiled core/Standard surface, with existing exact decimal/binary/normalization, mass conversion, profile ambiguity and IR compatibility controls. Reuse existing quantity MSTest project and the pinned expected-only corpus; no production mutation in RED. GREEN: implement in the two existing projects, nested versioned exact rational envelope, explicit stable catalogue/version/profile/unit and unknown/explicit mass kind, strict canonical UTF-8, independent 256-digit/16 KiB/depth/ID/exponent bounds. Refuse unsupported transforms and identities; do not change legacy Quantity or math-ir/1. VERIFY: qualify canonical byte positives/negatives, replay and historical API/IR compatibility. T2 separately audits coherent exact package pins and qualified immutable package-only availability; new publication requires separate authorization. C05 depends only on C01; no provider, generator, Discovery, expanded catalogue or full typed model dependency. RS641 reconciles the delivered C01 ADR and readies this phase, T1 and RED only. The 12 positive, 35 negative and four byte-boundary fixtures are expectations, not executed results. Keep GREEN, VERIFY and package-only T2 planned until their actual predecessor evidence. RS642 activates the three ready nodes and adds six focused test-only observations. The strict absence assertion will be replaced by positive API contract checks during GREEN; the retained compatibility controls remain. No new-wire vector result or package availability is claimed. RS643 closes RED from the actual corrected six-test report, preserves the five compatibility controls for GREEN, and readies only the bounded source implementation. VERIFY and immutable package-only T2 remain separate. RS644 implements the bounded source candidate in the two existing projects; embeds the unchanged oracle resource in the existing test project; replaces only the historical absence assertion and adds positive, negative, byte, encode, shape/depth and culture controls. No production dependency or package admission.";
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.323";
    if(!target&&(string?)root["plan_version"]!="0.1.322")throw new InvalidOperationException("RS644 version.");
    var chunk=Find(root,"chunks","M15-W01-C05");
    var task=Find(chunk,"tasks","M15-W01-C05-T1");
    var red=Find(task,"subtasks","M15-W01-C05-T1-R");
    var green=Find(task,"subtasks","M15-W01-C05-T1-G");
    var verify=Find(task,"subtasks","M15-W01-C05-T1-V");
    var package=Find(chunk,"tasks","M15-W01-C05-T2");
    if((string?)Find(root,"chunks","M15-W01-C01")["status"]!="done"||
       new[]{chunk,task}.Any(x=>(string?)x["status"]!="in_progress"||Strings(x,"evidence").Length!=0)||
       (string?)red["status"]!="done"||!Strings(red,"evidence").SequenceEqual(redEvidence,StringComparer.Ordinal)||
       (string?)green["status"]!=(target?"in_progress":"ready")||Strings(green,"evidence").Length!=0||
       new[]{verify,package}.Any(x=>(string?)x["status"]!="planned")||
       !Strings(chunk,"depends_on").SequenceEqual(["M15-W01-C01"],StringComparer.Ordinal)||
       !Strings(chunk,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
       !Strings(chunk,"commands").SequenceEqual(target?afterCommands:beforeCommands,StringComparer.Ordinal)||
       (string?)chunk["readiness"]!=(target?afterReadiness:beforeReadiness)||
       (string?)chunk["refinement"]!=(target?afterRefinement:beforeRefinement))
        throw new InvalidOperationException("RS644 canonical baseline or target mismatch.");
    if(!target)
    {
        green["status"]="in_progress";
        chunk["files"]=p.Json.StringArray(afterFiles);chunk["commands"]=p.Json.StringArray(afterCommands);
        chunk["readiness"]=afterReadiness;chunk["refinement"]=afterRefinement;
        root["plan_version"]="0.1.323";
    }
});
p.ProjectPlan.TransitionNode("M15-W01-C05-T1-G","ready","in-progress");
p.ProjectPlan.RequireNodeState("M15-W01-C05-T1-G","in-progress");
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
