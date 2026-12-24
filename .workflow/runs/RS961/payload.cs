using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS957",1,"feat: add bounded robust median and raw MAD","0.1.83",2,2,0,false,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS957/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS957/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Workflow.RequirePriorSuccess("RS958",1,"feat: add bounded Bernoulli and Normal likelihood","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS958/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS958/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Workflow.RequirePriorSuccess("RS959",1,"feat: add bounded known variance normal mean confidence intervals","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS959/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS959/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Workflow.RequirePriorSuccess("RS960",1,"feat: add bounded normal mean comparison and Pearson tests","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS960/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS960/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.627"),JsonValue.Create("0.1.628"));
foreach(var path in new string[]{"docs/planning/decisions/m17-estimation-green-closure-rs961.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C02")!;
 var task=chunk["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 var green=task["subtasks"]!.AsArray()[1]!;
 var verify=task["subtasks"]!.AsArray()[2]!;
 bool target=(string?)root["plan_version"]=="0.1.628";
 if((string?)chunk["status"]!="in_progress"||(string?)task["status"]!="in_progress"||(string?)red["status"]!="done"||(string?)green["status"]!=(target?"done":"in_progress")||(string?)verify["status"]!=(target?"ready":"planned"))throw new InvalidOperationException("GREEN closure baseline mismatch.");
 if(!target){
 green["status"]="done";
 green["evidence"]=p.Json.StringArray(new string[]{"tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs","docs/planning/decisions/m17-robust-statistics-green-rs957.md","src/projects/dw.tools.math.statistics/RobustStatistics64.cs","tests/projects/dw.tools.math.statistics.tests/M17RobustStatisticsGreenTests.cs","tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs","docs/planning/decisions/m17-likelihood-green-rs958.md","src/projects/dw.tools.math.statistics/LikelihoodStatistics64.cs","tests/projects/dw.tools.math.statistics.tests/M17LikelihoodGreenTests.cs","docs/planning/decisions/m17-confidence-interval-green-rs959.md","src/projects/dw.tools.math.statistics/ConfidenceIntervalStatistics64.cs","tests/projects/dw.tools.math.statistics.tests/M17ConfidenceIntervalGreenTests.cs","src/projects/dw.tools.math.statistics/ComparisonStatistics64.cs","src/projects/dw.tools.math.statistics/PearsonStatistics64.cs","tests/projects/dw.tools.math.statistics.tests/M17ComparisonPearsonGreenTests.cs","docs/planning/decisions/m17-comparison-pearson-green-rs960.md",".aura/workflow/reports/RS957/attempt-001.json",".workflow/runs/RS957/preparation-proof.json",".aura/workflow/reports/RS958/attempt-001.json",".workflow/runs/RS958/preparation-proof.json",".aura/workflow/reports/RS959/attempt-001.json",".workflow/runs/RS959/preparation-proof.json",".aura/workflow/reports/RS960/attempt-001.json",".workflow/runs/RS960/preparation-proof.json","docs/planning/decisions/m17-estimation-green-closure-rs961.md"});
 verify["status"]="ready";
 chunk["files"]=p.Json.StringArray(chunk["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{".aura/workflow/reports/RS960/attempt-001.json",".workflow/runs/RS960/preparation-proof.json","docs/planning/decisions/m17-estimation-green-closure-rs961.md"}).Distinct(StringComparer.Ordinal).ToArray());
 chunk["readiness"]="GREEN closed; independent VERIFY ready; no admission or release.";
 chunk["refinement"]=(string?)chunk["refinement"]+" RS960 delivered 234 tests first pass; RS961 closes GREEN and readies independent VERIFY.";
 root["plan_version"]="0.1.628";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C01","done");
p.ProjectPlan.RequireNodeState("M17-W01-C02","in-progress");
p.ProjectPlan.RequireNodeState("M17-W01-C02-T1","in-progress");
p.ProjectPlan.RequireNodeState("M17-W01-C02-T1-R","done");
p.ProjectPlan.ConvergeNodeToDone("M17-W01-C02-T1-G");
p.ProjectPlan.TransitionNode("M17-W01-C02-T1-V","not-ready","ready");
p.ProjectPlan.RequireNodeState("M17-W01-C02-T1-G","done");
p.ProjectPlan.RequireNodeState("M17-W01-C02-T1-V","ready");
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
