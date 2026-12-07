using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS674",1,"docs: close bounded nominal C03 and ready metrology RED","0.1.82",0,0,0,true);
p.Require.JsonValueEquals(".aura/workflow/reports/RS674/attempt-001.json","/boundaryViolations",new JsonArray());
p.ProjectPlan.RequireNodeState("M12","done");
p.ProjectPlan.RequireNodeState("M13","blocked");
p.ProjectPlan.RequireNodeState("M13-W01","blocked");
p.ProjectPlan.RequireNodeState("M13-W01-C03","blocked");
p.ProjectPlan.RequireNodeState("M13-W02-C05","not-ready");
p.ProjectPlan.RequireNodeState("M15","blocked");
p.ProjectPlan.RequireNodeState("M15-W01","blocked");
p.ProjectPlan.RequireNodeState("M15-W01-C01","done");
p.ProjectPlan.RequireNodeState("M15-W01-C02","done");
p.ProjectPlan.RequireNodeState("M15-W01-C03","done");
p.ProjectPlan.RequireNodeState("M15-W01-C03-T1","done");
p.ProjectPlan.RequireNodeState("M15-W01-C03-T1-V","done");
p.ProjectPlan.RequireNodeState("M15-W01-C04","not-ready");
p.ProjectPlan.RequireNodeState("M15-W01-C05","blocked");
p.ProjectPlan.RequireNodeState("M15-W01-C05-T2","blocked");
p.ProjectPlan.RequireNodeState("M15-W01-C05-T2-V","blocked");
p.ProjectPlan.RequireNodeState("M16-W01-C01-T1-G","not-ready");
p.ProjectPlan.RequireNodeState("M16-W01-C01-T1-V","not-ready");
p.ProjectPlan.RequireNodeState("M16-W01-C02","not-ready");
p.ProjectPlan.RequireNodeState("M16-W02","not-ready");
p.ProjectPlan.RequireNodeState("M16-W02-C04","not-ready");
p.ProjectPlan.RequireNodeState("M14","not-ready");
p.ProjectPlan.RequireNodeState("M17","not-ready");
p.ProjectPlan.RequireNodeState("M18","not-ready");
p.ProjectPlan.RequireNodeState("M19","not-ready");
p.ProjectPlan.RequireNodeState("M20","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.353"),JsonValue.Create("0.1.354"));
foreach(var path in new string[]{"README.md","docs/planning/decisions/m16-metrology-core-red-observation-rs675.md","tests/projects/dw.quantities.tests/M16MetrologyRedTests.cs"})
    p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
string[] beforeFiles=new string[]{"docs/planning/decisions/m15-nominal-closure-and-m16-metrology-red-readiness-rs674.md","docs/planning/decisions/math-2.0-independent-domain-replan-rs632.md","docs/planning/decisions/m15-nominal-independent-verification-rs673.md",".aura/workflow/reports/RS673/attempt-001.json",".workflow/runs/RS673/preparation-proof.json","docs/discovery/qualification/m15-nominal-api-disposition-rs672.json","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactBinaryNumber.cs","src/projects/dw.quantities/ExactDecimalFormatter.cs","src/projects/dw.quantities/ApproximateEquivalence.cs","src/projects/dw.quantities/ExactComparisonPolicy.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/Voltage.cs","src/projects/dw.quantities/PlaneAngle.cs","src/projects/dw.quantities.standard/ExactTemperatureUnitCatalog.cs","src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj","src/projects/dw.tools.math.statistics/CorrelationStatistics64.cs","tests/projects/dw.tools.math.statistics.tests/M3W02C02T2Tests.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.quantities.tests/M1W01C02Tests.cs","tests/projects/dw.quantities.tests/M1W01C04RedTests.cs","tests/projects/dw.quantities.tests/M1W01C04Tests.cs","tests/projects/dw.quantities.tests/M16MetrologyRedTests.cs"};
string[] afterFiles=new string[]{"docs/planning/decisions/m15-nominal-closure-and-m16-metrology-red-readiness-rs674.md","docs/planning/decisions/math-2.0-independent-domain-replan-rs632.md","docs/planning/decisions/m15-nominal-independent-verification-rs673.md",".aura/workflow/reports/RS673/attempt-001.json",".workflow/runs/RS673/preparation-proof.json","docs/discovery/qualification/m15-nominal-api-disposition-rs672.json","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactBinaryNumber.cs","src/projects/dw.quantities/ExactDecimalFormatter.cs","src/projects/dw.quantities/ApproximateEquivalence.cs","src/projects/dw.quantities/ExactComparisonPolicy.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/Voltage.cs","src/projects/dw.quantities/PlaneAngle.cs","src/projects/dw.quantities.standard/ExactTemperatureUnitCatalog.cs","src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj","src/projects/dw.tools.math.statistics/CorrelationStatistics64.cs","tests/projects/dw.tools.math.statistics.tests/M3W02C02T2Tests.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.quantities.tests/M1W01C02Tests.cs","tests/projects/dw.quantities.tests/M1W01C04RedTests.cs","tests/projects/dw.quantities.tests/M1W01C04Tests.cs","tests/projects/dw.quantities.tests/M16MetrologyRedTests.cs",".aura/workflow/reports/RS674/attempt-001.json",".workflow/runs/RS674/preparation-proof.json","docs/planning/decisions/m16-metrology-core-red-observation-rs675.md"};
string[] commands=new string[]{"dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter \"FullyQualifiedName~M16MetrologyRedTests|FullyQualifiedName~M1W01C02Tests|FullyQualifiedName~M1W01C04\" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true"};
const string beforeReadiness="RS674 readies M16/W01/C01/T1/RED after bounded C03 closure under the owner-approved RS632 independent-domain plan. First test-only RED observes existing exact formatter, quantity comparison, nominal/dynamic and tagged-temperature boundaries; no new metrology implementation. Full constants, uncertainty, significant-figure/error, covariance propagation and invalid-covariance acceptance remain open.";
const string afterReadiness="RS675 activates M16/W01/C01/T1/RED and stages six first legacy metrology observations with 16 retained controls (22 expected). Constants/provenance, measurement uncertainty and significant figures, errors and covariance propagation RED evidence remain open. No production mutation or GREEN readiness.";
const string beforeRefinement="RED: inspect existing core ExactRational, ExactBinaryNumber, ExactDecimalFormatter, ApproximateEquivalence, ExactQuantityComparison/QuantityTolerance, ExactTemperatureComparison, tagged TemperatureMeasurement and already qualified nominal/standard contracts; retain the actual source and tests. The scientific assembly currently has no ProjectReference to core; do not introduce a project or dependency during observation. The existing statistics covariance estimates describe paired samples, not declared measurement uncertainty propagation. First bounded test-only slice in existing quantity tests: observe exact decimal normalization and formatter trimming (1.2300 and 1.23 equal rational; formatting 123/100 at four places returns 1.23), rounding tie and retained exact input; distinguish binary-exact 0.1 from decimal 1/10; compare dimension-compatible values 100 and 102 with absolute tolerance 1 and relative tolerance 1/50 (legacy symmetric max bound accepts), 100 and 103 refuses, wrong dimensions and negative tolerances refuse; confirm tagged absolute/interval temperature policy including refusal to compare a point with an interval or to use a point as absolute tolerance. Observe actual compiled nominal/legacy types and absence of a *selected proposed* explicit measurement-uncertainty/significant-figure contract on those inspected types only, without claiming absence throughout Math. Use existing test project, one focused test invocation including M1W01C02Tests and M1W01C04 controls; verify exact runner count before staging. No duplicate test-only implementation of the eventual metrology engine. Subsequent RED slices inspect existing scientific and statistics APIs and source inventory, establish authoritative version-pinned physical constant values/provenance (SI/BIPM and CODATA as appropriate) and independent expected covariance fixtures before choosing architecture. Expected-only first-order two-input variance cases for sensitivities (1,1), standard uncertainties (2,3) and covariance 0,+3,-3 are 13,19,7; |covariance|>6 refuses for that pair. General covariance needs symmetric PSD and declared dimensions/units, explicit budgets, precision and domain, not only pairwise bounds. Distinguish measurement uncertainty, numerical error and interval enclosure; no implicit distribution/confidence claim, no new provider or generator without evidence, no source/publishing changes in RED. Full accepted C01 scope remains open; refine subsequent implementation and independent scientific oracles from actual observations.";
const string afterRefinement="RED: inspect existing core ExactRational, ExactBinaryNumber, ExactDecimalFormatter, ApproximateEquivalence, ExactQuantityComparison/QuantityTolerance, ExactTemperatureComparison, tagged TemperatureMeasurement and already qualified nominal/standard contracts; retain the actual source and tests. The scientific assembly currently has no ProjectReference to core; do not introduce a project or dependency during observation. The existing statistics covariance estimates describe paired samples, not declared measurement uncertainty propagation. First bounded test-only slice in existing quantity tests: observe exact decimal normalization and formatter trimming (1.2300 and 1.23 equal rational; formatting 123/100 at four places returns 1.23), rounding tie and retained exact input; distinguish binary-exact 0.1 from decimal 1/10; compare dimension-compatible values 100 and 102 with absolute tolerance 1 and relative tolerance 1/50 (legacy symmetric max bound accepts), 100 and 103 refuses, wrong dimensions and negative tolerances refuse; confirm tagged absolute/interval temperature policy including refusal to compare a point with an interval or to use a point as absolute tolerance. Observe actual compiled nominal/legacy types and absence of a *selected proposed* explicit measurement-uncertainty/significant-figure contract on those inspected types only, without claiming absence throughout Math. Use existing test project, one focused test invocation including M1W01C02Tests and M1W01C04 controls; verify exact runner count before staging. No duplicate test-only implementation of the eventual metrology engine. Subsequent RED slices inspect existing scientific and statistics APIs and source inventory, establish authoritative version-pinned physical constant values/provenance (SI/BIPM and CODATA as appropriate) and independent expected covariance fixtures before choosing architecture. Expected-only first-order two-input variance cases for sensitivities (1,1), standard uncertainties (2,3) and covariance 0,+3,-3 are 13,19,7; |covariance|>6 refuses for that pair. General covariance needs symmetric PSD and declared dimensions/units, explicit budgets, precision and domain, not only pairwise bounds. Distinguish measurement uncertainty, numerical error and interval enclosure; no implicit distribution/confidence claim, no new provider or generator without evidence, no source/publishing changes in RED. Full accepted C01 scope remains open; refine subsequent implementation and independent scientific oracles from actual observations. RS675 activates the M16 C01 RED chain and stages six test-only observations: decimal lexical normalization/display trimming, four independent rounding ties and exact input preservation, distinct decimal and received binary64 (exact difference 1/180143985094819840), existing symmetric quantity comparison and domain refusals, tagged temperature point/interval conversion and comparison/refusal, and six scoped compiled property rosters with selected absent measurement metadata and explicit kind bridges. Retain the inspected 16 formatter/comparison cases; 22 focused cases expected. No scientific constant admission, new uncertainty implementation or global absence claim. Keep RED open for subsequent source-inventory, authoritative constant and independent propagation fixtures.";
const string m15Blocker="M15 remaining gates: C05 exact immutable wire promotion and recipient availability are blocked (MATH-XR-007 G1 HOLD); C04 requires both C05 and M13-W02-C05. Resume the admitted existing leaves after independent delivery evidence and separate owner authority; C01-C03 remain done.";
const string wireBlocker="MATH-XR-007 G1 HOLD: RS654 confirms two ordinary per-ID ordinal mismatches; stable G1 admission, actual destination and separate owner authorization, exact whole-group promotion, independent feed readback and recipient readiness are outstanding.";
const string discoveryBlocker="MATH-XR-009: qualified shared metadata-only method attribute facts and independent Math intake are outstanding. Resume at the existing C03 VERIFY leaf after delivery and source-delta review.";
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.354";
    if(!target&&(string?)root["plan_version"]!="0.1.353")
        throw new InvalidOperationException("RS675 version.");
    var release=Find(root,"releases","M16");
    var work=Find(root,"work_packages","M16-W01");
    var chunk=Find(root,"chunks","M16-W01-C01");
    var task=Find(chunk,"tasks","M16-W01-C01-T1");
    var red=Find(task,"subtasks","M16-W01-C01-T1-R");
    var green=Find(task,"subtasks","M16-W01-C01-T1-G");
    var verify=Find(task,"subtasks","M16-W01-C01-T1-V");
    var m15=Find(root,"releases","M15");
    var w15=Find(root,"work_packages","M15-W01");
    var m13=Find(root,"releases","M13");
    var c03=Find(root,"chunks","M15-W01-C03");
    var c04=Find(root,"chunks","M15-W01-C04");
    var wire=Find(root,"chunks","M15-W01-C05");
    var wireTask=Find(wire,"tasks","M15-W01-C05-T2");
    var wireVerify=Find(wireTask,"subtasks","M15-W01-C05-T2-V");
    if(new[]{release,work,chunk,task,red}.Any(n=>(string?)n["status"]!=(target?"in_progress":"ready")||Strings(n,"evidence").Length!=0)||
       new[]{green,verify}.Any(n=>(string?)n["status"]!="planned"||Strings(n,"evidence").Length!=0)||
       new[]{m15,w15}.Any(n=>(string?)n["status"]!="blocked"||(string?)n["blocker"]!=m15Blocker)||
       (string?)m13["status"]!="blocked"||(string?)m13["blocker"]!=discoveryBlocker||
       (string?)c03["status"]!="done"||(string?)c04["status"]!="planned"||
       new[]{wire,wireTask,wireVerify}.Any(n=>(string?)n["status"]!="blocked"||(string?)n["blocker"]!=wireBlocker)||
       !Strings(chunk,"depends_on").SequenceEqual(new[]{"M15-W01-C03"},StringComparer.Ordinal)||
       !Strings(release,"depends_on").SequenceEqual(new[]{"M12"},StringComparer.Ordinal)||
       Strings(chunk,"external_dependencies").Length!=0||
       !Strings(chunk,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
       !Strings(chunk,"commands").SequenceEqual(commands,StringComparer.Ordinal)||
       (string?)chunk["readiness"]!=(target?afterReadiness:beforeReadiness)||
       (string?)chunk["refinement"]!=(target?afterRefinement:beforeRefinement))
        throw new InvalidOperationException("RS675 canonical baseline or target mismatch.");
    if(!target)
    {
        foreach(var n in new[]{release,work,chunk,task,red})n["status"]="in_progress";
        chunk["files"]=p.Json.StringArray(afterFiles);
        chunk["readiness"]=afterReadiness;
        chunk["refinement"]=afterRefinement;
        root["plan_version"]="0.1.354";
    }
});
foreach(var id in new string[]{"M16","M16-W01","M16-W01-C01","M16-W01-C01-T1","M16-W01-C01-T1-R"})p.ProjectPlan.TransitionNode(id,"ready","in-progress");
foreach(var id in new string[]{"M16","M16-W01","M16-W01-C01","M16-W01-C01-T1","M16-W01-C01-T1-R"})p.ProjectPlan.RequireNodeState(id,"in-progress");
using(var renderer=new Process{StartInfo=new ProcessStartInfo
{
    FileName="dotnet",WorkingDirectory=p.RepositoryRoot,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true
}})
{
    foreach(var arg in new[]{"run","--file","docs/planning/ValidatePlan.cs","--","--write"})renderer.StartInfo.ArgumentList.Add(arg);
    if(!renderer.Start())throw new InvalidOperationException("Renderer unavailable.");
    var stdout=renderer.StandardOutput.ReadToEndAsync();var stderr=renderer.StandardError.ReadToEndAsync();
    if(!renderer.WaitForExit(240000)){renderer.Kill(entireProcessTree:true);throw new TimeoutException("Renderer timed out.");}
    var renderOutput=stdout.GetAwaiter().GetResult()+"\n"+stderr.GetAwaiter().GetResult();
    Console.WriteLine(renderOutput);
    if(renderer.ExitCode!=0)throw new InvalidOperationException("Renderer failed: "+renderOutput);
}
return p.Complete();
