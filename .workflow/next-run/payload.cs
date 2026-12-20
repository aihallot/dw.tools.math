using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS989",1,"feat: add bounded streaming histogram and rank certificate","0.1.83",1,1,0,false,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS989/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS989/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Workflow.RequirePriorSuccess("RS990",1,"feat: add bounded streaming count windows","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS990/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS990/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Workflow.RequirePriorSuccess("RS991",1,"feat: add bounded streaming moment combination","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS991/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS991/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Workflow.RequirePriorSuccess("RS992",1,"feat: add bounded finite Markov propagation and replay","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS992/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS992/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.659"),JsonValue.Create("0.1.660"));
foreach(var path in new string[]{"docs/planning/decisions/m17-streaming-stochastic-green-closure-rs993.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C04")!;
 var task=chunk["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 var green=task["subtasks"]!.AsArray()[1]!;
 var verify=task["subtasks"]!.AsArray()[2]!;
 bool target=(string?)root["plan_version"]=="0.1.660";
 if((string?)chunk["status"]!="in_progress"||(string?)task["status"]!="in_progress"||(string?)red["status"]!="done"||(string?)green["status"]!=(target?"done":"in_progress")||(string?)verify["status"]!=(target?"ready":"planned"))throw new InvalidOperationException("GREEN closure baseline mismatch.");
 if(!target){
 green["status"]="done";
 green["evidence"]=p.Json.StringArray(new string[]{"docs/planning/decisions/m17-streaming-stochastic-red-closure-rs988.md","docs/planning/decisions/m17-streaming-histogram-green-rs989.md","src/projects/dw.tools.math.statistics/StreamingHistogram64.cs","tests/projects/dw.tools.math.statistics.tests/M17StreamingHistogramGreenTests.cs",".aura/workflow/reports/RS988/attempt-001.json",".workflow/runs/RS988/preparation-proof.json","docs/planning/decisions/m17-streaming-window-green-rs990.md","src/projects/dw.tools.math.statistics/StreamingCountWindow64.cs","tests/projects/dw.tools.math.statistics.tests/M17StreamingCountWindowGreenTests.cs",".aura/workflow/reports/RS989/attempt-001.json",".workflow/runs/RS989/preparation-proof.json","docs/planning/decisions/m17-streaming-moment-combination-green-rs991.md","src/projects/dw.tools.math.statistics/StreamingMomentCombination64.cs","tests/projects/dw.tools.math.statistics.tests/M17StreamingMomentCombinationGreenTests.cs",".aura/workflow/reports/RS990/attempt-001.json",".workflow/runs/RS990/preparation-proof.json","docs/planning/decisions/m17-finite-markov-green-rs992.md","src/projects/dw.tools.math.statistics/FiniteMarkovChain64.cs","tests/projects/dw.tools.math.statistics.tests/M17FiniteMarkovGreenTests.cs",".aura/workflow/reports/RS991/attempt-001.json",".workflow/runs/RS991/preparation-proof.json",".aura/workflow/reports/RS992/attempt-001.json",".workflow/runs/RS992/preparation-proof.json","docs/planning/decisions/m17-streaming-stochastic-green-closure-rs993.md"});
 verify["status"]="ready";
 chunk["files"]=p.Json.StringArray(chunk["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{".aura/workflow/reports/RS992/attempt-001.json",".workflow/runs/RS992/preparation-proof.json","docs/planning/decisions/m17-streaming-stochastic-green-closure-rs993.md"}).Distinct(StringComparer.Ordinal).ToArray());
 chunk["readiness"]="GREEN closed; independent VERIFY ready; no admission or release.";
 chunk["refinement"]=(string?)chunk["refinement"]+" RS992 delivered 414 tests first pass. RS993 closes GREEN on four durable implementation results and readies independent VERIFY.";
 root["plan_version"]="0.1.660";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C03","done");
p.ProjectPlan.RequireNodeState("M17-W01-C04","in-progress");
p.ProjectPlan.RequireNodeState("M17-W01-C04-T1","in-progress");
p.ProjectPlan.RequireNodeState("M17-W01-C04-T1-R","done");
p.ProjectPlan.ConvergeNodeToDone("M17-W01-C04-T1-G");
p.ProjectPlan.TransitionNode("M17-W01-C04-T1-V","not-ready","ready");
p.ProjectPlan.RequireNodeState("M17-W01-C04-T1-G","done");
p.ProjectPlan.RequireNodeState("M17-W01-C04-T1-V","ready");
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
