using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS971",1,"docs: close bounded regression and resampling RED","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS971/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS971/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.638"),JsonValue.Create("0.1.639"));
foreach(var path in new string[]{"docs/planning/decisions/m17-regression-dependency-graph-rs972.md","docs/planning/validate-m17-regression-dependency-graph.cs","src/projects/dw.tools.math.statistics/dw.tools.math.statistics.csproj","src/projects/dw.tools.math.statistics/packages.lock.json","tests/projects/dw.tools.math.statistics.tests/packages.lock.json","src/projects/dw.tools.math.temporal.statistics/packages.lock.json","tests/projects/dw.tools.math.temporal.statistics.tests/packages.lock.json","tools/dw.tools.math.benchmarks/packages.lock.json","tests/projects/dw.tools.math.temporal.statistics.tests/M14WindowedSeriesTests.cs","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var current=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C02")!;
 var next=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C03")!;
 var task=next["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 var green=task["subtasks"]!.AsArray()[1]!;
 bool target=(string?)root["plan_version"]=="0.1.639";
 if((string?)red["status"]!="done"||(string?)green["status"]!=(target?"in_progress":"ready"))throw new InvalidOperationException("GREEN baseline mismatch.");
 if(!target){
 green["status"]="in_progress";
 next["files"]=p.Json.StringArray(next["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{"docs/planning/decisions/m17-regression-dependency-graph-rs972.md","docs/planning/validate-m17-regression-dependency-graph.cs","src/projects/dw.tools.math.statistics/dw.tools.math.statistics.csproj","src/projects/dw.tools.math.statistics/packages.lock.json","tests/projects/dw.tools.math.statistics.tests/packages.lock.json","src/projects/dw.tools.math.temporal.statistics/packages.lock.json","tests/projects/dw.tools.math.temporal.statistics.tests/packages.lock.json","tools/dw.tools.math.benchmarks/packages.lock.json","tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj","tests/providers/m3-w02-c01/ManagedStatisticsSmoke.csproj",".aura/workflow/reports/RS971/attempt-001.json",".workflow/runs/RS971/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 next["readiness"]="GREEN active: source dependency edge and affected locks staged; isolated package qualification remains open before fit implementation.";
 next["refinement"]=(string?)next["refinement"]+" RS971 closed RED with 270 tests first pass. RS972 stages source dependency reconciliation only; preselection evidence identified the out-of-solution benchmark lock and retained historical provider fixture.";
 root["plan_version"]="0.1.639";
 }
 // Same-run correction must account for the reconciled consumer contract even on retained-target re-entry.
 next["files"]=p.Json.StringArray(next["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Append("tests/projects/dw.tools.math.temporal.statistics.tests/M14WindowedSeriesTests.cs").Distinct(StringComparer.Ordinal).ToArray());
});
p.ProjectPlan.RequireNodeState("M17-W01-C02","done");
foreach(var id in new string[]{"M17-W01-C03","M17-W01-C03-T1"})p.ProjectPlan.RequireNodeState(id,"in-progress");
p.ProjectPlan.TransitionNode("M17-W01-C03-T1-G","ready","in-progress");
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
