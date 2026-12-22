using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Require.JsonValueEquals(".aura/workflow/reports/RS1027/attempt-001.json","/outcome",JsonValue.Create("succeeded"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS1027/attempt-001.json","/priorInvocationFailures/preparationFailureCount",JsonValue.Create(0));
p.Require.JsonValueEquals(".workflow/runs/RS1027/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS1027/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.694"),JsonValue.Create("0.1.695"));
foreach(var path in new string[]{"docs/planning/decisions/m17-irregular-series-verify-closure-rs1028.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W02-C02")!;
 var task=chunk["tasks"]!.AsArray()[0]!;
 var green=task["subtasks"]!.AsArray()[1]!;
 var verify=task["subtasks"]!.AsArray()[2]!;
 bool target=(string?)root["plan_version"]=="0.1.695";
 if((string?)green["status"]!="done"||new[]{chunk,task,verify}.Any(n=>(string?)n["status"]!=(target?"done":"in_progress")))throw new InvalidOperationException("Irregular series VERIFY baseline mismatch.");
 if(!target){
 foreach(var n in new[]{chunk,task,verify}){n["status"]="done";n["evidence"]=p.Json.StringArray(chunk["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new[]{"docs/planning/decisions/m17-irregular-series-verify-closure-rs1028.md",".aura/workflow/reports/RS1027/attempt-001.json",".workflow/runs/RS1027/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());}
 chunk["files"]=p.Json.StringArray(chunk["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{"docs/planning/decisions/m17-irregular-series-verify-closure-rs1028.md",".aura/workflow/reports/RS1027/attempt-001.json",".workflow/runs/RS1027/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 chunk["readiness"]="Bounded irregular series VERIFY closed; C03 readiness remains separate and subject to retained prerequisites.";
 chunk["refinement"]=(string?)chunk["refinement"]+" RS1027 passed 663 tests first pass; RS1028 closes bounded irregular series VERIFY.";
 root["plan_version"]="0.1.695";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01","done");
p.ProjectPlan.RequireNodeState("M17-W02-C01","done");
p.ProjectPlan.RequireNodeState("M14-W02-C03","done");
p.ProjectPlan.RequireNodeState("M17-W02-C02-T1-R","done");
p.ProjectPlan.RequireNodeState("M17-W02","in-progress");
foreach(var id in new[]{"M17-W02-C02-T1-V","M17-W02-C02-T1","M17-W02-C02"})p.ProjectPlan.ConvergeNodeToDone(id);
p.ProjectPlan.RequireNodeState("M17-W02-C02-T1-G","done");
foreach(var id in new[]{"M17-W02-C02-T1-V","M17-W02-C02-T1","M17-W02-C02"})p.ProjectPlan.RequireNodeState(id,"done");
foreach(var id in new[]{"M17-W02-C03"})p.ProjectPlan.RequireNodeState(id,"not-ready");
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
