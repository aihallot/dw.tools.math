using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Require.JsonValueEquals(".aura/workflow/reports/RS1046/attempt-001.json","/outcome",JsonValue.Create("succeeded"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS1046/attempt-001.json","/priorInvocationFailures/preparationFailureCount",JsonValue.Create(0));
p.Require.JsonValueEquals(".workflow/runs/RS1046/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS1046/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.713"),JsonValue.Create("0.1.714"));
foreach(var path in new string[]{"docs/planning/decisions/m18-independent-hierarchy-rs1047.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M18-W01-C01")!;
 if((string?)chunk["status"] is not ("planned" or "ready"))throw new InvalidOperationException("M18 refinement must remain planned.");
 if((string?)root["plan_version"]!="0.1.714"){
 chunk["files"]=p.Json.StringArray(chunk["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new[]{"docs/planning/decisions/m18-independent-hierarchy-rs1047.md",".aura/workflow/reports/RS1046/attempt-001.json",".workflow/runs/RS1046/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 chunk["commands"]=p.Json.StringArray(new[]{"dotnet run --file docs/planning/ValidatePlan.cs -- --check"});
 chunk["readiness"]="Ready: Question leaf only; bounded BCL-first observation remains separate.";
 chunk["refinement"]=(string?)chunk["refinement"]+" RS1047 suspends M17 at its blocked dependency frontier and opens M18 Question only.";
 foreach(var node in root["releases"]!.AsArray().Concat(root["work_packages"]!.AsArray()))
 {
 var id=(string?)node?["id"];
 if(id is "M17" or "M17-W02"){node!["status"]="blocked";node["blocker"]="M17-W02-C03 requires M14-W02-C04 and M13-W02-C05.";}
 if(id is "M18" or "M18-W01")node!["status"]="ready";
 }
 chunk["status"]="ready";
 var task=chunk["tasks"]!.AsArray().Single()!;
 task["status"]="ready";
 task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M18-W01-C01-T1-A")!["status"]="ready";
 root["plan_version"]="0.1.714";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01","done");
p.ProjectPlan.TransitionNode("M17-W02","in-progress","blocked");
p.ProjectPlan.TransitionNode("M17","in-progress","blocked");
foreach(var id in new[]{"M18","M18-W01","M18-W01-C01","M18-W01-C01-T1","M18-W01-C01-T1-A"})p.ProjectPlan.TransitionNode(id,"not-ready","ready");
foreach(var id in new[]{"M17-W02-C01","M17-W02-C02","M17-W02-C02-T1","M17-W02-C02-T1-V","M14-W02-C03"})p.ProjectPlan.RequireNodeState(id,"done");
foreach(var id in new[]{"M17-W02-C03","M14-W02-C04","M13-W02-C05"})p.ProjectPlan.RequireNodeState(id,"not-ready");
foreach(var id in new[]{"M13","M13-W01-C03","M14","M14-W02","M15","M16"})p.ProjectPlan.RequireNodeState(id,"blocked");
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
