using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
const string priorReceipt=".aura/workflow/reports/RS642/attempt-002.json";
p.Workflow.RequirePriorSuccess("RS642",2,"test: observe minimal exact quantity wire RED","0.1.82",1,0,1,false,true,1);
p.Require.JsonValueEquals(priorReceipt,"/validations/0/Id",JsonValue.Create("math-rs642-wire-red-observation"));
p.Require.JsonValueEquals(priorReceipt,"/validations/0/ExitCode",JsonValue.Create(0));
p.Require.JsonValueEquals(priorReceipt,"/validations/0/StandardOutput",JsonValue.Create("[dwf-validation] strategy=declared-authority stdoutPresent=true stderrPresent=false nugetDiagnosticObserved=false compilerOrMsbuildDiagnosticObserved=false Process status: timedOut=false cancelled=false exitCode=0 workflowExitCode=0 terminationAttempted=false terminationErrorPresent=false timeoutMilliseconds=600000 durationMilliseconds=9263\r\n  Determining projects to restore...\r\n  All projects are up-to-date for restore.\r\n  dw.quantities -> D:\\data.dev\\github\\ai@hallot.net\\dw.tools.math\\build\\artifacts\\bin\\dw.quantities\\Release\\net11.0\\dw.quantities.dll\r\n  dw.quantities.expression -> D:\\data.dev\\github\\ai@hallot.net\\dw.tools.math\\build\\artifacts\\bin\\dw.quantities.expression\\Release\\net11.0\\dw.quantities.expression.dll\r\n  dw.tools.math.ir -> D:\\data.dev\\github\\ai@hallot.net\\dw.tools.math\\build\\artifacts\\bin\\dw.tools.math.ir\\Release\\net11.0\\dw.tools.math.ir.dll\r\n  dw.quantities.standard -> D:\\data.dev\\github\\ai@hallot.net\\dw.tools.math\\build\\artifacts\\bin\\dw.quantities.standard\\Release\\net11.0\\dw.quantities.standard.dll\r\n  dw.quantities.tests -> D:\\data.dev\\github\\ai@hallot.net\\dw.tools.math\\build\\artifacts\\bin\\dw.quantities.tests\\Release\\net11.0\\dw.quantities.tests.dll\r\nTest run for D:\\data.dev\\github\\ai%40hallot.net\\dw.tools.math\\build\\artifacts\\bin\\dw.quantities.tests\\Release\\net11.0\\dw.quantities.tests.dll (.NETCoreApp,Version=v11.0)\r\nA total of 1 test files matched the specified pattern.\r\nD:\\data.dev\\github\\ai@hallot.net\\dw.tools.math\\build\\artifacts\\bin\\dw.quantities.tests\\Release\\net11.0\\dw.quantities.tests.dll\r\n  Passed ObserveMissingProposedWireTypesInCompiledAssemblies [18 ms]\r\n  Standard Output Messages:\r\n MATH-RS642-WIRE-API|type=dw.quantities.ExactRationalWireCodec|present=false\r\n MATH-RS642-WIRE-API|type=dw.quantities.standard.ExactQuantityWireCodec|present=false\r\n MATH-RS642-WIRE-API|type=dw.quantities.standard.ExactQuantityWireValue|present=false\r\n MATH-RS642-WIRE-API|missing=3|wireQualified=false|PASS\r\n\r\n\r\n  Passed ObserveNormalizedRationalAndExactNumericControls [13 ms]\r\n  Standard Output Messages:\r\n MATH-RS642-EXACT|normalized=1/2|zero=0/1|decimal=1/10|binary64=3602879701896397/36028797018963968|core257Digits=true|PASS\r\n\r\n\r\n  Passed ObserveExactMassAndLegacyDimensionalBoundary [22 ms]\r\n  Standard Output Messages:\r\n MATH-RS642-MASS|unit=si.gram|base=1/4|profile=Si|legacyDimensionOnly=true|wireKindQualified=false|PASS\r\n\r\n\r\n  Passed ObserveCatalogueIdentityAndCupAmbiguity [9 ms]\r\n  Standard Output Messages:\r\n MATH-RS642-CATALOGUE|bareCupRefused=true|strict=au-metric-cup|inherited=au.cup|identityMerge=false|PASS\r\n\r\n\r\n  Passed ObserveTaggedAffineTemperatureWithoutAdmittingTemperatureWire [4 ms]\r\n  Standard Output Messages:\r\n MATH-RS642-AFFINE|absolute=27315/100|interval=1|temperatureWireQualified=false|PASS\r\n\r\n\r\n  Passed ObserveHistoricalIrCanonicalBytesAndLexicalCompatibility [27 ms]\r\n  Standard Output Messages:\r\n MATH-RS642-IR|version=math-ir/1|lexicalAlternativeAccepted=true|1024CharactersAccepted=true|1025CharactersRefused=true|newWireQualified=false|PASS\r\n\r\n\r\n\r\nTest Run Successful.\r\nTotal tests: 6\r\n     Passed: 6\r\n Total time: 3,3911 Seconds\r\n"));
p.Require.JsonValueEquals(priorReceipt,"/boundaryViolations",new JsonArray());
p.ProjectPlan.RequireNodeState("M12","done");
p.ProjectPlan.RequireNodeState("M13","blocked");
p.ProjectPlan.RequireNodeState("M13-W01-C03-T1-V","blocked");
p.ProjectPlan.RequireNodeState("M13-W02-C05","not-ready");
foreach(var id in new[]{"M15","M15-W01","M15-W01-C05","M15-W01-C05-T1"})p.ProjectPlan.RequireNodeState(id,"in-progress");
foreach(var id in new[]{"M15-W01-C01","M15-W01-C01-T1","M15-W01-C01-T1-C"})p.ProjectPlan.RequireNodeState(id,"done");
foreach(var id in new[]{"M15-W01-C02","M15-W01-C03","M15-W01-C04","M15-W01-C05-T1-V","M15-W01-C05-T2"})p.ProjectPlan.RequireNodeState(id,"not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.321"),JsonValue.Create("0.1.322"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m15-minimal-wire-red-closure-rs643.md"));
string[] completedEvidence=[".aura/workflow/reports/RS642/attempt-002.json","docs/planning/decisions/m15-minimal-wire-red-observation-rs642.md","docs/planning/decisions/m15-minimal-wire-red-closure-rs643.md"];
string[] beforeFiles=["docs/planning/decisions/m15-quantity-architecture-adr-rs640.md","docs/planning/evidence/m15-minimal-wire-oracles-rs640.json","docs/coordination/handovers/dt-math-pkg-id-001-rs637.md","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactBinaryNumber.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities.standard/StandardUnitCatalog.cs","src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/StandardExpressionUnitResolver.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonGuard.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.quantities.tests/M15WireRedTests.cs","src/projects/dw.quantities/ExactRationalWireCodec.cs","src/projects/dw.quantities.standard/ExactQuantityWireCodec.cs",".aura/workflow/reports/RS640/attempt-001.json","docs/planning/decisions/m15-architecture-closure-and-wire-readiness-rs641.md",".aura/workflow/reports/RS641/attempt-001.json","docs/planning/decisions/m15-minimal-wire-red-observation-rs642.md"];
string[] afterFiles=["docs/planning/decisions/m15-quantity-architecture-adr-rs640.md","docs/planning/evidence/m15-minimal-wire-oracles-rs640.json","docs/coordination/handovers/dt-math-pkg-id-001-rs637.md","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactBinaryNumber.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities.standard/StandardUnitCatalog.cs","src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/StandardExpressionUnitResolver.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonGuard.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.quantities.tests/M15WireRedTests.cs","src/projects/dw.quantities/ExactRationalWireCodec.cs","src/projects/dw.quantities.standard/ExactQuantityWireCodec.cs",".aura/workflow/reports/RS640/attempt-001.json","docs/planning/decisions/m15-architecture-closure-and-wire-readiness-rs641.md",".aura/workflow/reports/RS641/attempt-001.json","docs/planning/decisions/m15-minimal-wire-red-observation-rs642.md",".aura/workflow/reports/RS642/attempt-002.json","docs/planning/decisions/m15-minimal-wire-red-closure-rs643.md"];
const string beforeReadiness="RS642 activates C05, T1 and RED and adds six focused observations of missing proposed wire APIs and retained exact, mass, catalogue, affine and IR behavior. Actual RED evidence is required before closure or GREEN; the expected wire corpus remains unexecuted.";
const string afterReadiness="RS643 reconciles the actual RS642 attempt 002 six-test observation, closes RED and readies GREEN only. The new wire API remains absent and all 51 wire vectors remain expected-only until implementation.";
const string beforeRefinement="T1 RED: observe missing proposed ExactRationalWireCodec, ExactQuantityWireCodec and ExactQuantityWireValue in the actual compiled core/Standard surface, with existing exact decimal/binary/normalization, mass conversion, profile ambiguity and IR compatibility controls. Reuse existing quantity MSTest project and the pinned expected-only corpus; no production mutation in RED. GREEN: implement in the two existing projects, nested versioned exact rational envelope, explicit stable catalogue/version/profile/unit and unknown/explicit mass kind, strict canonical UTF-8, independent 256-digit/16 KiB/depth/ID/exponent bounds. Refuse unsupported transforms and identities; do not change legacy Quantity or math-ir/1. VERIFY: qualify canonical byte positives/negatives, replay and historical API/IR compatibility. T2 separately audits coherent exact package pins and qualified immutable package-only availability; new publication requires separate authorization. C05 depends only on C01; no provider, generator, Discovery, expanded catalogue or full typed model dependency. RS641 reconciles the delivered C01 ADR and readies this phase, T1 and RED only. The 12 positive, 35 negative and four byte-boundary fixtures are expectations, not executed results. Keep GREEN, VERIFY and package-only T2 planned until their actual predecessor evidence. RS642 activates the three ready nodes and adds six focused test-only observations. The strict absence assertion will be replaced by positive API contract checks during GREEN; the retained compatibility controls remain. No new-wire vector result or package availability is claimed.";
const string afterRefinement="T1 RED: observe missing proposed ExactRationalWireCodec, ExactQuantityWireCodec and ExactQuantityWireValue in the actual compiled core/Standard surface, with existing exact decimal/binary/normalization, mass conversion, profile ambiguity and IR compatibility controls. Reuse existing quantity MSTest project and the pinned expected-only corpus; no production mutation in RED. GREEN: implement in the two existing projects, nested versioned exact rational envelope, explicit stable catalogue/version/profile/unit and unknown/explicit mass kind, strict canonical UTF-8, independent 256-digit/16 KiB/depth/ID/exponent bounds. Refuse unsupported transforms and identities; do not change legacy Quantity or math-ir/1. VERIFY: qualify canonical byte positives/negatives, replay and historical API/IR compatibility. T2 separately audits coherent exact package pins and qualified immutable package-only availability; new publication requires separate authorization. C05 depends only on C01; no provider, generator, Discovery, expanded catalogue or full typed model dependency. RS641 reconciles the delivered C01 ADR and readies this phase, T1 and RED only. The 12 positive, 35 negative and four byte-boundary fixtures are expectations, not executed results. Keep GREEN, VERIFY and package-only T2 planned until their actual predecessor evidence. RS642 activates the three ready nodes and adds six focused test-only observations. The strict absence assertion will be replaced by positive API contract checks during GREEN; the retained compatibility controls remain. No new-wire vector result or package availability is claimed. RS643 closes RED from the actual corrected six-test report, preserves the five compatibility controls for GREEN, and readies only the bounded source implementation. VERIFY and immutable package-only T2 remain separate.";
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.322";
    if(!target&&(string?)root["plan_version"]!="0.1.321")throw new InvalidOperationException("RS643 version.");
    var chunk=Find(root,"chunks","M15-W01-C05");
    var task=Find(chunk,"tasks","M15-W01-C05-T1");
    var red=Find(task,"subtasks","M15-W01-C05-T1-R");
    var green=Find(task,"subtasks","M15-W01-C05-T1-G");
    var verify=Find(task,"subtasks","M15-W01-C05-T1-V");
    var package=Find(chunk,"tasks","M15-W01-C05-T2");
    if((string?)Find(root,"chunks","M15-W01-C01")["status"]!="done"||
       new[]{chunk,task}.Any(x=>(string?)x["status"]!="in_progress"||Strings(x,"evidence").Length!=0)||
       (string?)red["status"]!=(target?"done":"in_progress")||
       !Strings(red,"evidence").SequenceEqual(target?completedEvidence:Array.Empty<string>(),StringComparer.Ordinal)||
       (string?)green["status"]!=(target?"ready":"planned")||Strings(green,"evidence").Length!=0||
       new[]{verify,package}.Any(x=>(string?)x["status"]!="planned")||
       !Strings(chunk,"depends_on").SequenceEqual(["M15-W01-C01"],StringComparer.Ordinal)||
       !Strings(chunk,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
       (string?)chunk["readiness"]!=(target?afterReadiness:beforeReadiness)||
       (string?)chunk["refinement"]!=(target?afterRefinement:beforeRefinement))
        throw new InvalidOperationException("RS643 canonical baseline or target mismatch.");
    if(!target)
    {
        red["status"]="done";red["evidence"]=p.Json.StringArray(completedEvidence);
        green["status"]="ready";
        chunk["files"]=p.Json.StringArray(afterFiles);
        chunk["readiness"]=afterReadiness;
        chunk["refinement"]=afterRefinement;
        root["plan_version"]="0.1.322";
    }
});
p.ProjectPlan.ConvergeNodeToDone("M15-W01-C05-T1-R");
p.ProjectPlan.TransitionNode("M15-W01-C05-T1-G","not-ready","ready");
p.ProjectPlan.RequireNodeState("M15-W01-C05-T1-R","done");
p.ProjectPlan.RequireNodeState("M15-W01-C05-T1-G","ready");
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
