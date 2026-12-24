using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS983",1,"docs: ready bounded streaming stochastic RED","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS983/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS983/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Workflow.RequirePriorSuccess("RS984",1,"test: freeze bounded streaming stochastic RED references","0.1.83",1,1,0,false,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS984/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS984/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Workflow.RequirePriorSuccess("RS985",1,"test: refine bounded streaming rank and histogram RED contracts","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS985/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS985/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Workflow.RequirePriorSuccess("RS986",1,"test: refine bounded streaming window and merge RED contracts","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS986/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS986/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Workflow.RequirePriorSuccess("RS987",2,"test: refine bounded finite Markov RED contracts","0.1.83",1,0,1,false,true,1);
p.Require.JsonValueEquals(".workflow/runs/RS987/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS987/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.654"),JsonValue.Create("0.1.655"));
foreach(var path in new string[]{"docs/planning/decisions/m17-streaming-stochastic-red-closure-rs988.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var current=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C03")!;
 var next=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C04")!;
 var task=next["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 var green=task["subtasks"]!.AsArray()[1]!;
 bool target=(string?)root["plan_version"]=="0.1.655";
 if((string?)current["status"]!="done"||new[]{next,task}.Any(n=>(string?)n["status"]!="in_progress")||(string?)red["status"]!=(target?"done":"in_progress")||(string?)green["status"]!=(target?"ready":"planned"))throw new InvalidOperationException("RED closure baseline mismatch.");
 if(!target){
 red["status"]="done";red["evidence"]=p.Json.StringArray(new string[]{"docs/planning/decisions/m17-streaming-stochastic-red-readiness-rs983.md","docs/planning/decisions/m17-streaming-stochastic-red-observation-rs984.md","docs/planning/evidence/m17-streaming-stochastic-oracles-rs984.json","tests/projects/dw.tools.math.statistics.tests/M17StreamingStochasticObservationTests.cs",".aura/workflow/reports/RS983/attempt-001.json",".workflow/runs/RS983/preparation-proof.json","docs/planning/decisions/m17-streaming-rank-histogram-red-rs985.md","tests/projects/dw.tools.math.statistics.tests/M17StreamingRankHistogramRedTests.cs",".aura/workflow/reports/RS984/attempt-001.json",".workflow/runs/RS984/preparation-proof.json","docs/planning/decisions/m17-streaming-window-merge-red-rs986.md","tests/projects/dw.tools.math.statistics.tests/M17StreamingWindowMergeRedTests.cs",".aura/workflow/reports/RS985/attempt-001.json",".workflow/runs/RS985/preparation-proof.json","docs/planning/decisions/m17-finite-markov-red-rs987.md","tests/projects/dw.tools.math.statistics.tests/M17FiniteMarkovRedTests.cs",".aura/workflow/reports/RS986/attempt-001.json",".workflow/runs/RS986/preparation-proof.json",".aura/workflow/reports/RS987/attempt-002.json",".workflow/runs/RS987/preparation-proof.json","docs/planning/decisions/m17-streaming-stochastic-red-closure-rs988.md"});green["status"]="ready";
 next["files"]=p.Json.StringArray(next["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{"docs/planning/decisions/m17-streaming-stochastic-red-closure-rs988.md",".aura/workflow/reports/RS987/attempt-002.json",".workflow/runs/RS987/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 next["readiness"]="RED done; GREEN ready for fixed-edge histogram and rank certificate first; VERIFY remains not-ready.";
 next["refinement"]=(string?)next["refinement"]+" RS987 delivered 402 tests on attempt 2. RS988 consolidates RED evidence and readies GREEN only; no new API qualification.";
 root["plan_version"]="0.1.655";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C03","done");
foreach(var id in new string[]{"M17-W01-C04","M17-W01-C04-T1"})p.ProjectPlan.RequireNodeState(id,"in-progress");
p.ProjectPlan.ConvergeNodeToDone("M17-W01-C04-T1-R");
p.ProjectPlan.TransitionNode("M17-W01-C04-T1-G","not-ready","ready");
p.ProjectPlan.RequireNodeState("M17-W01-C04-T1-R","done");
p.ProjectPlan.RequireNodeState("M17-W01-C04-T1-G","ready");
p.ProjectPlan.RequireNodeState("M17-W01-C04-T1-V","not-ready");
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
