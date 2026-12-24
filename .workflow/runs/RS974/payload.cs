using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS973",1,"test: qualify isolated statistics numerics package graph","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS973/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS973/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.640"),JsonValue.Create("0.1.641"));
foreach(var path in new string[]{"docs/planning/decisions/m17-regression-linear-polynomial-green-rs974.md","src/projects/dw.tools.math.statistics/RegressionStatistics64.cs","tests/projects/dw.tools.math.statistics.tests/M17RegressionLinearPolynomialGreenTests.cs","tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs","tests/projects/dw.tools.math.statistics.tests/M17EstimationApiDispositionTests.cs","tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var next=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C03")!;
 var task=next["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 var green=task["subtasks"]!.AsArray()[1]!;
 if((string?)red["status"]!="done"||(string?)green["status"]!="in_progress")throw new InvalidOperationException("GREEN baseline mismatch.");
 if((string?)root["plan_version"]!="0.1.641"){
 next["files"]=p.Json.StringArray(next["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{"docs/planning/decisions/m17-regression-linear-polynomial-green-rs974.md","src/projects/dw.tools.math.statistics/RegressionStatistics64.cs","tests/projects/dw.tools.math.statistics.tests/M17RegressionLinearPolynomialGreenTests.cs","tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs","tests/projects/dw.tools.math.statistics.tests/M17EstimationApiDispositionTests.cs",".aura/workflow/reports/RS973/attempt-001.json",".workflow/runs/RS973/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 next["readiness"]="GREEN active: isolated net11 package graph qualified; bounded multiple and polynomial regression staged; logistic and resampling remain open.";
 next["refinement"]=(string?)next["refinement"]+" RS973 qualified six candidate packages and two source-free consumers with locked replay and 313 retained tests first pass. RS974 stages the RS968 bounded QR/solve facade and its product/refusal controls.";
 root["plan_version"]="0.1.641";
 }
 // Preserve the expanded test inventory even on retained-target correction entry.
 next["files"]=p.Json.StringArray(next["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Append("tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs").Distinct(StringComparer.Ordinal).ToArray());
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
