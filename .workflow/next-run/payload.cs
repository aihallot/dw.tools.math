using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS956",1,"docs: close bounded estimation RED and ready GREEN","0.1.83",1,1,0,false,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS956/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS956/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.623"),JsonValue.Create("0.1.624"));
foreach(var path in new string[]{"docs/planning/decisions/m17-robust-statistics-green-rs957.md","src/projects/dw.tools.math.statistics/RobustStatistics64.cs","tests/projects/dw.tools.math.statistics.tests/M17RobustStatisticsGreenTests.cs","tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs","tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var current=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C01")!;
 var next=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C02")!;
 var task=next["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 var green=task["subtasks"]!.AsArray()[1]!;
 bool target=(string?)root["plan_version"]=="0.1.624";
 if((string?)red["status"]!="done"||(string?)green["status"]!=(target?"in_progress":"ready"))throw new InvalidOperationException("GREEN baseline mismatch.");
 if(!target){
 green["status"]="in_progress";
 next["files"]=p.Json.StringArray(next["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{"docs/planning/decisions/m17-robust-statistics-green-rs957.md","src/projects/dw.tools.math.statistics/RobustStatistics64.cs","tests/projects/dw.tools.math.statistics.tests/M17RobustStatisticsGreenTests.cs","tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs","tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs",".aura/workflow/reports/RS956/attempt-001.json",".workflow/runs/RS956/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 next["commands"]=p.Json.StringArray(next["commands"]!.AsArray().Select(x=>x!.GetValue<string>().Replace("FullyQualifiedName~M17RobustStatisticsRedTests","FullyQualifiedName~M17RobustStatisticsRedTests|FullyQualifiedName~M17RobustStatisticsGreenTests")).ToArray());
 next["readiness"]="GREEN active: robust statistics first slice staged; likelihood, intervals and comparison remain open.";
 next["refinement"]=(string?)next["refinement"]+" RS956 succeeded after preparation correction; RS957 stages robust statistics GREEN.";
 root["plan_version"]="0.1.624";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C01","done");
foreach(var id in new string[]{"M17-W01-C02","M17-W01-C02-T1"})p.ProjectPlan.RequireNodeState(id,"in-progress");
p.ProjectPlan.TransitionNode("M17-W01-C02-T1-G","ready","in-progress");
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
