using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS641",1,"docs: close quantity architecture and ready minimal wire RED","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12","done");
p.ProjectPlan.RequireNodeState("M13","blocked");
p.ProjectPlan.RequireNodeState("M13-W01-C03-T1-V","blocked");
p.ProjectPlan.RequireNodeState("M13-W02-C05","not-ready");
p.ProjectPlan.RequireNodeState("M15","in-progress");
p.ProjectPlan.RequireNodeState("M15-W01","in-progress");
foreach(var id in new[]{"M15-W01-C01","M15-W01-C01-T1","M15-W01-C01-T1-C"})p.ProjectPlan.RequireNodeState(id,"done");
foreach(var id in new[]{"M15-W01-C02","M15-W01-C03","M15-W01-C04","M15-W01-C05-T1-G","M15-W01-C05-T1-V","M15-W01-C05-T2"})p.ProjectPlan.RequireNodeState(id,"not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.320"),JsonValue.Create("0.1.321"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m15-minimal-wire-red-observation-rs642.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("tests/projects/dw.quantities.tests/M15WireRedTests.cs"));
string[] beforeFiles=["docs/planning/decisions/m15-quantity-architecture-adr-rs640.md","docs/planning/evidence/m15-minimal-wire-oracles-rs640.json","docs/coordination/handovers/dt-math-pkg-id-001-rs637.md","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactBinaryNumber.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities.standard/StandardUnitCatalog.cs","src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/StandardExpressionUnitResolver.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonGuard.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.quantities.tests/M15WireRedTests.cs","src/projects/dw.quantities/ExactRationalWireCodec.cs","src/projects/dw.quantities.standard/ExactQuantityWireCodec.cs",".aura/workflow/reports/RS640/attempt-001.json","docs/planning/decisions/m15-architecture-closure-and-wire-readiness-rs641.md"];
string[] afterFiles=["docs/planning/decisions/m15-quantity-architecture-adr-rs640.md","docs/planning/evidence/m15-minimal-wire-oracles-rs640.json","docs/coordination/handovers/dt-math-pkg-id-001-rs637.md","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactBinaryNumber.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities.standard/StandardUnitCatalog.cs","src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/StandardExpressionUnitResolver.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonGuard.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.quantities.tests/M15WireRedTests.cs","src/projects/dw.quantities/ExactRationalWireCodec.cs","src/projects/dw.quantities.standard/ExactQuantityWireCodec.cs",".aura/workflow/reports/RS640/attempt-001.json","docs/planning/decisions/m15-architecture-closure-and-wire-readiness-rs641.md",".aura/workflow/reports/RS641/attempt-001.json","docs/planning/decisions/m15-minimal-wire-red-observation-rs642.md"];
const string beforeReadiness="RS641 readies only C05 T1 RED after C01 closure. Observe the actual missing proposed wire APIs and retained exact/catalogue/IR controls against the pinned expected-only corpus, with the existing quantity MSTest runner. No production mutation or package release.";
const string afterReadiness="RS642 activates C05, T1 and RED and adds six focused observations of missing proposed wire APIs and retained exact, mass, catalogue, affine and IR behavior. Actual RED evidence is required before closure or GREEN; the expected wire corpus remains unexecuted.";
const string beforeRefinement="T1 RED: observe missing proposed ExactRationalWireCodec, ExactQuantityWireCodec and ExactQuantityWireValue in the actual compiled core/Standard surface, with existing exact decimal/binary/normalization, mass conversion, profile ambiguity and IR compatibility controls. Reuse existing quantity MSTest project and the pinned expected-only corpus; no production mutation in RED. GREEN: implement in the two existing projects, nested versioned exact rational envelope, explicit stable catalogue/version/profile/unit and unknown/explicit mass kind, strict canonical UTF-8, independent 256-digit/16 KiB/depth/ID/exponent bounds. Refuse unsupported transforms and identities; do not change legacy Quantity or math-ir/1. VERIFY: qualify canonical byte positives/negatives, replay and historical API/IR compatibility. T2 separately audits coherent exact package pins and qualified immutable package-only availability; new publication requires separate authorization. C05 depends only on C01; no provider, generator, Discovery, expanded catalogue or full typed model dependency. RS641 reconciles the delivered C01 ADR and readies this phase, T1 and RED only. The 12 positive, 35 negative and four byte-boundary fixtures are expectations, not executed results. Keep GREEN, VERIFY and package-only T2 planned until their actual predecessor evidence.";
const string afterRefinement="T1 RED: observe missing proposed ExactRationalWireCodec, ExactQuantityWireCodec and ExactQuantityWireValue in the actual compiled core/Standard surface, with existing exact decimal/binary/normalization, mass conversion, profile ambiguity and IR compatibility controls. Reuse existing quantity MSTest project and the pinned expected-only corpus; no production mutation in RED. GREEN: implement in the two existing projects, nested versioned exact rational envelope, explicit stable catalogue/version/profile/unit and unknown/explicit mass kind, strict canonical UTF-8, independent 256-digit/16 KiB/depth/ID/exponent bounds. Refuse unsupported transforms and identities; do not change legacy Quantity or math-ir/1. VERIFY: qualify canonical byte positives/negatives, replay and historical API/IR compatibility. T2 separately audits coherent exact package pins and qualified immutable package-only availability; new publication requires separate authorization. C05 depends only on C01; no provider, generator, Discovery, expanded catalogue or full typed model dependency. RS641 reconciles the delivered C01 ADR and readies this phase, T1 and RED only. The 12 positive, 35 negative and four byte-boundary fixtures are expectations, not executed results. Keep GREEN, VERIFY and package-only T2 planned until their actual predecessor evidence. RS642 activates the three ready nodes and adds six focused test-only observations. The strict absence assertion will be replaced by positive API contract checks during GREEN; the retained compatibility controls remain. No new-wire vector result or package availability is claimed.";
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.321";
    if(!target&&(string?)root["plan_version"]!="0.1.320")throw new InvalidOperationException("RS642 version.");
    var chunk=Find(root,"chunks","M15-W01-C05");
    var task=Find(chunk,"tasks","M15-W01-C05-T1");
    var red=Find(task,"subtasks","M15-W01-C05-T1-R");
    var green=Find(task,"subtasks","M15-W01-C05-T1-G");
    var verify=Find(task,"subtasks","M15-W01-C05-T1-V");
    var package=Find(chunk,"tasks","M15-W01-C05-T2");
    if((string?)Find(root,"chunks","M15-W01-C01")["status"]!="done"||
       new[]{chunk,task,red}.Any(x=>(string?)x["status"]!=(target?"in_progress":"ready")||Strings(x,"evidence").Length!=0)||
       new[]{green,verify,package}.Any(x=>(string?)x["status"]!="planned")||
       !Strings(chunk,"depends_on").SequenceEqual(["M15-W01-C01"],StringComparer.Ordinal)||
       !Strings(chunk,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
       (string?)chunk["readiness"]!=(target?afterReadiness:beforeReadiness)||
       (string?)chunk["refinement"]!=(target?afterRefinement:beforeRefinement))
        throw new InvalidOperationException("RS642 canonical baseline or target mismatch.");
    if(!target)
    {
        foreach(var node in new[]{chunk,task,red})node["status"]="in_progress";
        chunk["files"]=p.Json.StringArray(afterFiles);
        chunk["readiness"]=afterReadiness;
        chunk["refinement"]=afterRefinement;
        root["plan_version"]="0.1.321";
    }
});
string[] ids=["M15-W01-C05","M15-W01-C05-T1","M15-W01-C05-T1-R"];
foreach(var id in ids)p.ProjectPlan.TransitionNode(id,"ready","in-progress");
foreach(var id in ids)p.ProjectPlan.RequireNodeState(id,"in-progress");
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
