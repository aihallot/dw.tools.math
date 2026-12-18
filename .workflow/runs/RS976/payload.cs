using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS975",1,"feat: add bounded binary logistic regression","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS975/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS975/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.642"),JsonValue.Create("0.1.643"));
foreach(var path in new string[]{"docs/planning/decisions/m17-resampling-green-rs976.md","src/projects/dw.tools.math.statistics/ResamplingStatistics64.cs","tests/projects/dw.tools.math.statistics.tests/M17ResamplingGreenTests.cs","tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs","tests/projects/dw.tools.math.statistics.tests/M17EstimationApiDispositionTests.cs","tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var next=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C03")!;
 var task=next["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 var green=task["subtasks"]!.AsArray()[1]!;
 if((string?)red["status"]!="done"||(string?)green["status"]!="in_progress")throw new InvalidOperationException("GREEN baseline mismatch.");
 if((string?)root["plan_version"]!="0.1.643"){
 next["files"]=p.Json.StringArray(next["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{"docs/planning/decisions/m17-resampling-green-rs976.md","src/projects/dw.tools.math.statistics/ResamplingStatistics64.cs","tests/projects/dw.tools.math.statistics.tests/M17ResamplingGreenTests.cs","tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs","tests/projects/dw.tools.math.statistics.tests/M17EstimationApiDispositionTests.cs","tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs",".aura/workflow/reports/RS975/attempt-001.json",".workflow/runs/RS975/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 next["readiness"]="GREEN active: multiple, polynomial and logistic regression qualified; bounded bootstrap and permutation index batches staged for qualification before GREEN closure.";
 next["refinement"]=(string?)next["refinement"]+" RS975 succeeded first pass (333 tests). RS976 stages RS970 private-checkpoint resampling with global raw-draw accounting and exact index provenance.";
 root["plan_version"]="0.1.643";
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
