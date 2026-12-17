using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS966",1,"docs: ready bounded regression and resampling RED","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS966/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS966/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Workflow.RequirePriorSuccess("RS967",1,"test: freeze bounded regression and resampling references","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS967/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS967/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Workflow.RequirePriorSuccess("RS968",1,"docs: bind bounded regression contracts to existing QR","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS968/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS968/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Workflow.RequirePriorSuccess("RS969",1,"docs: bind bounded logistic regression convergence contract","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS969/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS969/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Workflow.RequirePriorSuccess("RS970",1,"docs: bind bounded resampling replay and budget contracts","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS970/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS970/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.637"),JsonValue.Create("0.1.638"));
foreach(var path in new string[]{"docs/planning/decisions/m17-regression-resampling-red-closure-rs971.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var current=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C02")!;
 var next=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C03")!;
 var task=next["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 var green=task["subtasks"]!.AsArray()[1]!;
 bool target=(string?)root["plan_version"]=="0.1.638";
 if((string?)current["status"]!="done"||new[]{next,task}.Any(n=>(string?)n["status"]!="in_progress")||(string?)red["status"]!=(target?"done":"in_progress")||(string?)green["status"]!=(target?"ready":"planned"))throw new InvalidOperationException("RED closure baseline mismatch.");
 if(!target){
 red["status"]="done";red["evidence"]=p.Json.StringArray(new string[]{"docs/planning/decisions/m17-regression-resampling-red-readiness-rs966.md",".aura/workflow/reports/RS965/attempt-001.json",".workflow/runs/RS965/preparation-proof.json","docs/planning/decisions/m17-regression-resampling-red-observation-rs967.md","docs/planning/evidence/m17-regression-resampling-oracles-rs967.json","tests/projects/dw.tools.math.statistics.tests/M17RegressionResamplingObservationTests.cs",".aura/workflow/reports/RS966/attempt-001.json",".workflow/runs/RS966/preparation-proof.json","docs/planning/decisions/m17-regression-linear-polynomial-contract-rs968.md","tests/projects/dw.tools.math.numerics.tests/M17RegressionQrRedTests.cs",".aura/workflow/reports/RS967/attempt-001.json",".workflow/runs/RS967/preparation-proof.json","docs/planning/decisions/m17-logistic-regression-contract-rs969.md",".aura/workflow/reports/RS968/attempt-001.json",".workflow/runs/RS968/preparation-proof.json","docs/planning/decisions/m17-resampling-contract-rs970.md",".aura/workflow/reports/RS969/attempt-001.json",".workflow/runs/RS969/preparation-proof.json",".aura/workflow/reports/RS970/attempt-001.json",".workflow/runs/RS970/preparation-proof.json","docs/planning/decisions/m17-regression-resampling-red-closure-rs971.md"});green["status"]="ready";
 next["files"]=p.Json.StringArray(next["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{"docs/planning/decisions/m17-regression-resampling-red-closure-rs971.md",".aura/workflow/reports/RS970/attempt-001.json",".workflow/runs/RS970/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 next["readiness"]="RED done; GREEN ready for internal Statistics-to-Numerics dependency reconciliation first; VERIFY remains not-ready.";
 next["refinement"]=(string?)next["refinement"]+" RS970 delivered 270 tests first pass. RS971 consolidates RED evidence and readies GREEN only; no new API qualification.";
 root["plan_version"]="0.1.638";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C02","done");
foreach(var id in new string[]{"M17-W01-C03","M17-W01-C03-T1"})p.ProjectPlan.RequireNodeState(id,"in-progress");
p.ProjectPlan.ConvergeNodeToDone("M17-W01-C03-T1-R");
p.ProjectPlan.TransitionNode("M17-W01-C03-T1-G","not-ready","ready");
p.ProjectPlan.RequireNodeState("M17-W01-C03-T1-R","done");
p.ProjectPlan.RequireNodeState("M17-W01-C03-T1-G","ready");
p.ProjectPlan.RequireNodeState("M17-W01-C03-T1-V","not-ready");
foreach(var id in new[]{"M13","M14","M14-W02","M15","M16"})p.ProjectPlan.RequireNodeState(id,"blocked");
p.ProjectPlan.RequireNodeState("M14-W02-C04","not-ready");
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
