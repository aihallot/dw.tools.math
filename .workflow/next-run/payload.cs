using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS974",2,"feat: add bounded multiple and polynomial regression","0.1.83",1,0,1,false,true,1);
p.Require.JsonValueEquals(".workflow/runs/RS974/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS974/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.641"),JsonValue.Create("0.1.642"));
foreach(var path in new string[]{"docs/planning/decisions/m17-logistic-regression-green-rs975.md","src/projects/dw.tools.math.statistics/RegressionStatistics64.cs","tests/projects/dw.tools.math.statistics.tests/M17LogisticRegressionGreenTests.cs","tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs","tests/projects/dw.tools.math.statistics.tests/M17EstimationApiDispositionTests.cs","tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var next=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C03")!;
 var task=next["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 var green=task["subtasks"]!.AsArray()[1]!;
 if((string?)red["status"]!="done"||(string?)green["status"]!="in_progress")throw new InvalidOperationException("GREEN baseline mismatch.");
 if((string?)root["plan_version"]!="0.1.642"){
 next["files"]=p.Json.StringArray(next["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{"docs/planning/decisions/m17-logistic-regression-green-rs975.md","src/projects/dw.tools.math.statistics/RegressionStatistics64.cs","tests/projects/dw.tools.math.statistics.tests/M17LogisticRegressionGreenTests.cs","tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs","tests/projects/dw.tools.math.statistics.tests/M17EstimationApiDispositionTests.cs","tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs",".aura/workflow/reports/RS974/attempt-002.json",".workflow/runs/RS974/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 next["readiness"]="GREEN active: multiple and polynomial regression qualified; bounded binary logistic regression staged; resampling remains open.";
 next["refinement"]=(string?)next["refinement"]+" RS974 succeeded at attempt 2 (323 tests, one allocated observation-roster failure). RS975 stages the RS969 bounded logistic fit with shared QR/solve and explicit stationarity and refusal controls.";
 root["plan_version"]="0.1.642";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C02","done");
foreach(var id in new string[]{"M17-W01-C03","M17-W01-C03-T1"})p.ProjectPlan.RequireNodeState(id,"in-progress");
p.ProjectPlan.RequireNodeState("M17-W01-C03-T1-R","done");
p.ProjectPlan.RequireNodeState("M17-W01-C03-T1-G","in-progress");
p.ProjectPlan.RequireNodeState("M17-W01-C03-T1-V","not-ready");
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
