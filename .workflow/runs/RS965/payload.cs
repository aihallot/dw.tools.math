using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS964",1,"docs: qualify bounded estimation API and Discovery disposition","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS964/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS964/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.631"),JsonValue.Create("0.1.632"));
foreach(var path in new string[]{"docs/planning/decisions/m17-estimation-verify-closure-rs965.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C02")!;
 var task=chunk["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 var green=task["subtasks"]!.AsArray()[1]!;
 var verify=task["subtasks"]!.AsArray()[2]!;
 bool target=(string?)root["plan_version"]=="0.1.632";
 if((string?)red["status"]!="done"||(string?)green["status"]!="done"||new[]{chunk,task,verify}.Any(n=>(string?)n["status"]!=(target?"done":"in_progress")))throw new InvalidOperationException("VERIFY baseline or target mismatch.");
 if(!target){
 foreach(var n in new[]{chunk,task,verify}){n["status"]="done";n["evidence"]=p.Json.StringArray(new string[]{"tests/projects/dw.tools.math.statistics.tests/M17EstimationReferenceVerifyTests.cs","tests/projects/dw.tools.math.statistics.tests/M17EstimationInvariantVerifyTests.cs","tests/projects/dw.tools.math.statistics.tests/M17EstimationApiDispositionTests.cs","docs/discovery/qualification/m17-estimation-api-disposition-rs964.json","docs/planning/decisions/m17-estimation-reference-verify-rs962.md","docs/planning/decisions/m17-estimation-invariant-verify-rs963.md","docs/planning/decisions/m17-estimation-api-disposition-rs964.md",".aura/workflow/reports/RS961/attempt-001.json",".workflow/runs/RS961/preparation-proof.json",".aura/workflow/reports/RS962/attempt-001.json",".workflow/runs/RS962/preparation-proof.json",".aura/workflow/reports/RS963/attempt-001.json",".workflow/runs/RS963/preparation-proof.json",".aura/workflow/reports/RS964/attempt-001.json",".workflow/runs/RS964/preparation-proof.json","docs/planning/decisions/m17-estimation-verify-closure-rs965.md"});}
 chunk["files"]=p.Json.StringArray(chunk["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{".aura/workflow/reports/RS964/attempt-001.json",".workflow/runs/RS964/preparation-proof.json","docs/planning/decisions/m17-estimation-verify-closure-rs965.md"}).Distinct(StringComparer.Ordinal).ToArray());
 chunk["readiness"]="Bounded estimation VERIFY closed; C03 requires separate RED readiness refinement.";
 chunk["refinement"]=(string?)chunk["refinement"]+" RS964 delivered 249 tests first pass and ten Documented-only types; RS965 closes bounded C02 without new admission.";
 root["plan_version"]="0.1.632";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C02-T1-R","done");
p.ProjectPlan.RequireNodeState("M17-W01-C02-T1-G","done");
foreach(var id in new string[]{"M17-W01-C02-T1-V","M17-W01-C02-T1","M17-W01-C02"})p.ProjectPlan.ConvergeNodeToDone(id);
foreach(var id in new string[]{"M17-W01-C02-T1-V","M17-W01-C02-T1","M17-W01-C02"})p.ProjectPlan.RequireNodeState(id,"done");
p.ProjectPlan.RequireNodeState("M17-W01-C03","not-ready");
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
