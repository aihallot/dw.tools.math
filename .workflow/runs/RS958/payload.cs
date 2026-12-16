using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS957",1,"feat: add bounded robust median and raw MAD","0.1.83",2,2,0,false,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS957/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS957/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.624"),JsonValue.Create("0.1.625"));
foreach(var path in new string[]{"docs/planning/decisions/m17-likelihood-green-rs958.md","src/projects/dw.tools.math.statistics/LikelihoodStatistics64.cs","tests/projects/dw.tools.math.statistics.tests/M17LikelihoodGreenTests.cs","tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs","tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var current=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C01")!;
 var next=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C02")!;
 var task=next["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 var green=task["subtasks"]!.AsArray()[1]!;
 bool target=(string?)root["plan_version"]=="0.1.625";
 if((string?)red["status"]!="done"||(string?)green["status"]!="in_progress")throw new InvalidOperationException("GREEN baseline mismatch.");
 if(!target){
 green["status"]="in_progress";
 next["files"]=p.Json.StringArray(next["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{"docs/planning/decisions/m17-likelihood-green-rs958.md","src/projects/dw.tools.math.statistics/LikelihoodStatistics64.cs","tests/projects/dw.tools.math.statistics.tests/M17LikelihoodGreenTests.cs","tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs","tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs",".aura/workflow/reports/RS957/attempt-001.json",".workflow/runs/RS957/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 next["commands"]=p.Json.StringArray(next["commands"]!.AsArray().Select(x=>x!.GetValue<string>().Replace("FullyQualifiedName~M17RobustStatisticsGreenTests","FullyQualifiedName~M17RobustStatisticsGreenTests|FullyQualifiedName~M17LikelihoodGreenTests")).ToArray());
 next["readiness"]="GREEN active: likelihood slice staged; intervals and comparison remain open.";
 next["refinement"]=(string?)next["refinement"]+" RS957 succeeded after two preparation corrections; RS958 stages likelihood GREEN.";
 root["plan_version"]="0.1.625";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C01","done");
foreach(var id in new string[]{"M17-W01-C02","M17-W01-C02-T1"})p.ProjectPlan.RequireNodeState(id,"in-progress");
p.ProjectPlan.RequireNodeState("M17-W01-C02-T1-R","done");
p.ProjectPlan.RequireNodeState("M17-W01-C02-T1-G","in-progress");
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
