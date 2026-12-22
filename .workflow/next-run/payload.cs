using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Require.JsonValueEquals(".aura/workflow/reports/RS1023/attempt-001.json","/outcome",JsonValue.Create("succeeded"));
p.Require.JsonValueEquals(".workflow/runs/RS1023/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS1023/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.690"),JsonValue.Create("0.1.691"));
foreach(var path in new string[]{"docs/planning/decisions/m17-irregular-series-green-closure-rs1024.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var wp=root["work_packages"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W02")!;
 var prior=root["work_packages"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01")!;
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W02-C02")!;
 var task=chunk["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[1]!;
 bool target=(string?)root["plan_version"]=="0.1.691";
 if((string?)prior["status"]!="done"||new[]{wp,chunk,task}.Any(x=>(string?)x["status"]!="in_progress"))throw new InvalidOperationException("Irregular series GREEN baseline mismatch.");
 var green=task["subtasks"]!.AsArray()[2]!;
 if((string?)red["status"]!=(target?"done":"in_progress")||(string?)green["status"]!=(target?"ready":"planned"))throw new InvalidOperationException("GREEN closure state mismatch.");
 if(!target){
 red["status"]="done"; green["status"]="ready";
 red["evidence"]=p.Json.StringArray(chunk["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new[]{"docs/planning/decisions/m17-irregular-series-green-closure-rs1024.md",".aura/workflow/reports/RS1023/attempt-001.json",".workflow/runs/RS1023/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 chunk["files"]=p.Json.StringArray(chunk["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{"docs/planning/decisions/m17-irregular-series-green-closure-rs1024.md",".aura/workflow/reports/RS1023/attempt-001.json",".workflow/runs/RS1023/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());

 chunk["readiness"]="VERIFY ready: bounded irregular series GREEN closed; independent references and API disposition remain open.";
 chunk["refinement"]=(string?)chunk["refinement"]+" RS1023 passed 651 tests first pass. RS1024 reviews all four implementation slices and closes bounded GREEN; VERIFY ready.";
 root["plan_version"]="0.1.691";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01","done");
p.ProjectPlan.RequireNodeState("M17-W02-C01","done");
p.ProjectPlan.RequireNodeState("M14-W02-C03","done");
p.ProjectPlan.RequireNodeState("M17-W02-C02-T1-R","done");
foreach(var id in new string[]{"M17-W02","M17-W02-C02","M17-W02-C02-T1"})p.ProjectPlan.RequireNodeState(id,"in-progress");
p.ProjectPlan.ConvergeNodeToDone("M17-W02-C02-T1-G");
p.ProjectPlan.TransitionNode("M17-W02-C02-T1-V","not-ready","ready");
p.ProjectPlan.RequireNodeState("M17-W02-C02-T1-G","done");
p.ProjectPlan.RequireNodeState("M17-W02-C02-T1-V","ready");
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
