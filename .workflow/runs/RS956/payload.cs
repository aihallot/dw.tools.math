using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS955",1,"test: refine bounded comparison and Pearson contracts","0.1.83",0,0,0,true);
p.Require.JsonValueEquals(".workflow/runs/RS955/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS955/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.622"),JsonValue.Create("0.1.623"));
foreach(var path in new string[]{"docs/planning/decisions/m17-estimation-red-closure-rs956.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var current=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C01")!;
 var next=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C02")!;
 var task=next["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 var green=task["subtasks"]!.AsArray()[1]!;
 bool target=(string?)root["plan_version"]=="0.1.623";
 if((string?)current["status"]!="done"||new[]{next,task}.Any(n=>(string?)n["status"]!="in_progress")||(string?)red["status"]!=(target?"done":"in_progress")||(string?)green["status"]!=(target?"ready":"planned"))throw new InvalidOperationException("RED closure baseline mismatch.");
 if(!target){
 red["status"]="done";red["evidence"]=p.Json.StringArray(new string[]{"docs/planning/decisions/m17-estimation-red-readiness-rs950.md","docs/planning/decisions/m17-estimation-red-observation-rs951.md","docs/planning/evidence/m17-estimation-oracles-rs951.json","tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs",".aura/workflow/reports/RS950/attempt-001.json",".workflow/runs/RS950/preparation-proof.json","docs/planning/decisions/m17-robust-statistics-contract-rs952.md","docs/planning/evidence/m17-robust-statistics-oracles-rs952.json","tests/projects/dw.tools.math.statistics.tests/M17RobustStatisticsRedTests.cs",".aura/workflow/reports/RS951/attempt-001.json",".workflow/runs/RS951/preparation-proof.json","docs/planning/decisions/m17-likelihood-contract-rs953.md","docs/planning/evidence/m17-likelihood-oracles-rs953.json","tests/projects/dw.tools.math.statistics.tests/M17LikelihoodRedTests.cs",".aura/workflow/reports/RS952/attempt-001.json",".workflow/runs/RS952/preparation-proof.json","docs/planning/decisions/m17-confidence-interval-contract-rs954.md","docs/planning/evidence/m17-confidence-interval-oracles-rs954.json","tests/projects/dw.tools.math.statistics.tests/M17ConfidenceIntervalRedTests.cs",".aura/workflow/reports/RS953/attempt-001.json",".workflow/runs/RS953/preparation-proof.json","docs/planning/decisions/m17-comparison-pearson-contract-rs955.md","docs/planning/evidence/m17-comparison-pearson-oracles-rs955.json","tests/projects/dw.tools.math.statistics.tests/M17ComparisonPearsonRedTests.cs",".aura/workflow/reports/RS954/attempt-001.json",".workflow/runs/RS954/preparation-proof.json",".aura/workflow/reports/RS955/attempt-001.json",".workflow/runs/RS955/preparation-proof.json","docs/planning/decisions/m17-estimation-red-closure-rs956.md"});green["status"]="ready";
 next["files"]=p.Json.StringArray(next["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{"docs/planning/decisions/m17-estimation-red-closure-rs956.md",".aura/workflow/reports/RS955/attempt-001.json",".workflow/runs/RS955/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 next["readiness"]="RED done; GREEN ready for bounded robust statistics first; VERIFY remains not-ready.";
 next["refinement"]=(string?)next["refinement"]+" RS955 succeeded. RS956 consolidates RED evidence and readies GREEN only; no new API qualification.";
 root["plan_version"]="0.1.623";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C01","done");
foreach(var id in new string[]{"M17-W01-C02","M17-W01-C02-T1"})p.ProjectPlan.RequireNodeState(id,"in-progress");
p.ProjectPlan.ConvergeNodeToDone("M17-W01-C02-T1-R");
p.ProjectPlan.TransitionNode("M17-W01-C02-T1-G","not-ready","ready");
p.ProjectPlan.RequireNodeState("M17-W01-C02-T1-R","done");
p.ProjectPlan.RequireNodeState("M17-W01-C02-T1-G","ready");
p.ProjectPlan.RequireNodeState("M17-W01-C02-T1-V","not-ready");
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
