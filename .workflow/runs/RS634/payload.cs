using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS633",1,"docs: activate typed quantity model question","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12","done");
p.ProjectPlan.RequireNodeState("M13","blocked");
p.ProjectPlan.RequireNodeState("M13-W01-C03-T1-V","blocked");
p.ProjectPlan.RequireNodeState("M13-W02-C05","not-ready");
p.ProjectPlan.RequireNodeState("M15","in-progress");
p.ProjectPlan.RequireNodeState("M15-W01","in-progress");
p.ProjectPlan.RequireNodeState("M15-W01-C01","in-progress");
p.ProjectPlan.RequireNodeState("M15-W01-C01-T1","in-progress");
p.ProjectPlan.RequireNodeState("M15-W01-C01-T1-C","not-ready");
p.ProjectPlan.RequireNodeState("M15-W01-C04","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.314"),JsonValue.Create("0.1.315"));
const string priorReceipt=".aura/workflow/reports/RS633/attempt-001.json";
const string questionDoc="docs/planning/decisions/m15-quantity-model-question-rs633.md";
// Verify durable receipt authority through the typed SDK, not raw workflow JSON traversal.
p.Require.JsonValueEquals(priorReceipt,"/validations/0/Id",JsonValue.Create("math-rs633-electrochemical-baseline"));
p.Require.JsonValueEquals(priorReceipt,"/validations/0/ExitCode",JsonValue.Create(0));
p.Require.JsonValueEquals(priorReceipt,"/validations/0/StandardOutput",JsonValue.Create("[dwf-validation] strategy=declared-authority stdoutPresent=true stderrPresent=false nugetDiagnosticObserved=false compilerOrMsbuildDiagnosticObserved=false Process status: timedOut=false cancelled=false exitCode=0 workflowExitCode=0 terminationAttempted=false terminationErrorPresent=false timeoutMilliseconds=600000 durationMilliseconds=8165\r\n  Determining projects to restore...\r\n  Restored D:\\data.dev\\github\\ai@hallot.net\\dw.tools.math\\src\\projects\\dw.quantities.expression\\dw.quantities.expression.csproj (in 127 ms).\r\n  Restored D:\\data.dev\\github\\ai@hallot.net\\dw.tools.math\\src\\projects\\dw.quantities.standard\\dw.quantities.standard.csproj (in 127 ms).\r\n  Restored D:\\data.dev\\github\\ai@hallot.net\\dw.tools.math\\src\\projects\\dw.quantities\\dw.quantities.csproj (in 126 ms).\r\n  Restored D:\\data.dev\\github\\ai@hallot.net\\dw.tools.math\\src\\projects\\dw.tools.math.ir\\dw.tools.math.ir.csproj (in 127 ms).\r\n  Restored D:\\data.dev\\github\\ai@hallot.net\\dw.tools.math\\tests\\projects\\dw.quantities.tests\\dw.quantities.tests.csproj (in 281 ms).\r\n  dw.quantities -> D:\\data.dev\\github\\ai@hallot.net\\dw.tools.math\\build\\artifacts\\bin\\dw.quantities\\Release\\net11.0\\dw.quantities.dll\r\n  dw.quantities.expression -> D:\\data.dev\\github\\ai@hallot.net\\dw.tools.math\\build\\artifacts\\bin\\dw.quantities.expression\\Release\\net11.0\\dw.quantities.expression.dll\r\n  dw.tools.math.ir -> D:\\data.dev\\github\\ai@hallot.net\\dw.tools.math\\build\\artifacts\\bin\\dw.tools.math.ir\\Release\\net11.0\\dw.tools.math.ir.dll\r\n  dw.quantities.standard -> D:\\data.dev\\github\\ai@hallot.net\\dw.tools.math\\build\\artifacts\\bin\\dw.quantities.standard\\Release\\net11.0\\dw.quantities.standard.dll\r\n  dw.quantities.tests -> D:\\data.dev\\github\\ai@hallot.net\\dw.tools.math\\build\\artifacts\\bin\\dw.quantities.tests\\Release\\net11.0\\dw.quantities.tests.dll\r\nTest run for D:\\data.dev\\github\\ai%40hallot.net\\dw.tools.math\\build\\artifacts\\bin\\dw.quantities.tests\\Release\\net11.0\\dw.quantities.tests.dll (.NETCoreApp,Version=v11.0)\r\nA total of 1 test files matched the specified pattern.\r\n\r\nPassed!  - Failed:     0, Passed:    12, Skipped:     0, Total:    12, Duration: 59 ms - dw.quantities.tests.dll (net11.0)\r\n"));
p.Require.JsonValueEquals(priorReceipt,"/boundaryViolations",new JsonArray());
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m15-quantity-observation-protocol-rs634.md"));
string[] beforeFiles=["docs/planning/decisions/math-2.0-independent-domain-replan-rs632.md","docs/planning/ValidateIndependentDomainReplan.cs","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities.standard/StandardUnitCatalog.cs","src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/PureUnitConverter.cs","tests/projects/dw.quantities.tests/ElectrochemicalUnitProfileTests.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","docs/planning/decisions/m15-quantity-model-question-rs633.md","src/projects/dw.quantities.standard/ExplicitProfileExpressionUnitResolver.cs","src/projects/dw.quantities.standard/StandardExpressionUnitResolver.cs","src/projects/dw.quantities.expression/ExpressionParser.cs","src/projects/dw.quantities/dw.quantities.csproj","src/projects/dw.quantities.standard/dw.quantities.standard.csproj","tests/projects/dw.quantities.tests/M1W01C03Tests.cs","tests/projects/dw.quantities.tests/M1W02C02Tests.cs","docs/distribution/electrochemical-unit-profile-source-qualified.json","docs/planning/evidence/M1-W02-C01-source-parity-qualified.json","docs/planning/evidence/M1-W01-C03-boundary-qualified.json","docs/planning/evidence/M0-W02-C01-owner-rights-attestation.json","docs/engineering/m12-quantities-compatibility-evidence-rs459.json"];
string[] afterFiles=["docs/planning/decisions/math-2.0-independent-domain-replan-rs632.md","docs/planning/ValidateIndependentDomainReplan.cs","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities.standard/StandardUnitCatalog.cs","src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/PureUnitConverter.cs","tests/projects/dw.quantities.tests/ElectrochemicalUnitProfileTests.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","docs/planning/decisions/m15-quantity-model-question-rs633.md","src/projects/dw.quantities.standard/ExplicitProfileExpressionUnitResolver.cs","src/projects/dw.quantities.standard/StandardExpressionUnitResolver.cs","src/projects/dw.quantities.expression/ExpressionParser.cs","src/projects/dw.quantities/dw.quantities.csproj","src/projects/dw.quantities.standard/dw.quantities.standard.csproj","tests/projects/dw.quantities.tests/M1W01C03Tests.cs","tests/projects/dw.quantities.tests/M1W02C02Tests.cs","docs/distribution/electrochemical-unit-profile-source-qualified.json","docs/planning/evidence/M1-W02-C01-source-parity-qualified.json","docs/planning/evidence/M1-W01-C03-boundary-qualified.json","docs/planning/evidence/M0-W02-C01-owner-rights-attestation.json","docs/engineering/m12-quantities-compatibility-evidence-rs459.json",".aura/workflow/reports/RS633/attempt-001.json","docs/planning/decisions/m15-quantity-observation-protocol-rs634.md"];
string[] completedEvidence=[priorReceipt,questionDoc];
const string beforeReadiness="RS633 activates only M15-W01-C01-T1-A (Question) and pins the existing source, historical evidence and finite decision criteria. No architecture/provider or new API is admitted.";
const string afterReadiness="RS634 closes the Question using the delivered RS633 source pin and 12/12 focused baseline; Observation is ready for finite catalog, kind/transform and design comparison, not implementation.";
const string beforeRefinement="M15 starts with an inventory and contract question, not provider or implementation admission. Reuse ExactRational, Quantity, DimensionVector, UnitDefinition and TemperatureMeasurement, both standard catalogues, the existing explicit electrochemical profile and converter. Compare quantity kind versus dimension (energy/torque, Hz/Bq, angle/scalar), numeric representation, absolute versus interval temperature, affine/log policies and external catalog provenance. Independently define finite positive and negative oracle criteria and evaluate provider/code-generation alternatives before deciding. Preserve existing exact and approximate contracts, six electrochemical identities and historical catalogues. The existing filtered source test is a retained baseline for later observation, not an RS632 test result. Subsequent observation and decision leaves remain planned. No new project, API, package or Discovery admission. RS633 defines the bounded question and alternative comparison, with the exact source corpus and independent numerical and type-system criteria. Existing electrochemical focused source tests are replayed as a baseline only. Observation will compare actual catalogues and qualified external authorities and exercise kind/transform/precision gaps before the Decision leaf.";
const string afterRefinement="M15 starts with an inventory and contract question, not provider or implementation admission. Reuse ExactRational, Quantity, DimensionVector, UnitDefinition and TemperatureMeasurement, both standard catalogues, the existing explicit electrochemical profile and converter. Compare quantity kind versus dimension (energy/torque, Hz/Bq, angle/scalar), numeric representation, absolute versus interval temperature, affine/log policies and external catalog provenance. Independently define finite positive and negative oracle criteria and evaluate provider/code-generation alternatives before deciding. Preserve existing exact and approximate contracts, six electrochemical identities and historical catalogues. The existing filtered source test is a retained baseline for later observation, not an RS632 test result. Subsequent observation and decision leaves remain planned. No new project, API, package or Discovery admission. RS633 defines the bounded question and alternative comparison, with the exact source corpus and independent numerical and type-system criteria. Existing electrochemical focused source tests are replayed as a baseline only. Observation will compare actual catalogues and qualified external authorities and exercise kind/transform/precision gaps before the Decision leaf. RS634 pins the Observation protocol: inventory the three existing catalogues separately, compare exact definition identities and cross-profile collisions, demonstrate the dimensional/kind boundary and existing affine arithmetic, and evaluate bounded external/reference and type-system alternatives before an ADR. The 12/12 RS633 electrochemical source regression is retained evidence; it does not qualify new typed behavior.";
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.315";
    if(!target&&(string?)root["plan_version"]!="0.1.314")throw new InvalidOperationException("RS634 version.");
    var chunk=Find(root,"chunks","M15-W01-C01");
    var task=Find(chunk,"tasks","M15-W01-C01-T1");
    var question=Find(task,"subtasks","M15-W01-C01-T1-A");
    var observation=Find(task,"subtasks","M15-W01-C01-T1-B");
    var decisionLeaf=Find(task,"subtasks","M15-W01-C01-T1-C");
    if((string?)chunk["status"]!="in_progress"||(string?)task["status"]!="in_progress"||
        (string?)question["status"]!=(target?"done":"in_progress")||
        (string?)observation["status"]!=(target?"ready":"planned")||(string?)decisionLeaf["status"]!="planned"||
        !Strings(question,"evidence").SequenceEqual(target?completedEvidence:Array.Empty<string>(),StringComparer.Ordinal)||
        Strings(observation,"evidence").Length!=0||
        !Strings(chunk,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
        (string?)chunk["readiness"]!=(target?afterReadiness:beforeReadiness)||
        (string?)chunk["refinement"]!=(target?afterRefinement:beforeRefinement))
        throw new InvalidOperationException("RS634 canonical baseline or target mismatch.");
    if(!target)
    {
        question["status"]="done";question["evidence"]=p.Json.StringArray(completedEvidence);
        observation["status"]="ready";
        chunk["files"]=p.Json.StringArray(afterFiles);chunk["readiness"]=afterReadiness;chunk["refinement"]=afterRefinement;
        root["plan_version"]="0.1.315";
    }
});
p.ProjectPlan.ConvergeNodeToDone("M15-W01-C01-T1-A");
p.ProjectPlan.TransitionNode("M15-W01-C01-T1-B","not-ready","ready");
p.ProjectPlan.RequireNodeState("M15-W01-C01-T1-A","done");
p.ProjectPlan.RequireNodeState("M15-W01-C01-T1-B","ready");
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
