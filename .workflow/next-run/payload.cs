using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS983",1,"docs: ready bounded streaming stochastic RED","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS983/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS983/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.650"),JsonValue.Create("0.1.651"));
foreach(var path in new string[]{"docs/planning/decisions/m17-streaming-stochastic-red-observation-rs984.md","docs/planning/evidence/m17-streaming-stochastic-oracles-rs984.json","tests/projects/dw.tools.math.statistics.tests/M17StreamingStochasticObservationTests.cs","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var current=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C03")!;
 var next=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C04")!;
 var task=next["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 bool target=(string?)root["plan_version"]=="0.1.651";
 if((string?)current["status"]!="done"||new[]{next,task,red}.Any(x=>(string?)x["status"]!=(target?"in_progress":"ready")))throw new InvalidOperationException("C04 RED baseline mismatch.");
 if(!target){
 foreach(var x in new[]{next,task,red})x["status"]="in_progress";
 next["files"]=p.Json.StringArray(next["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{"docs/planning/decisions/m17-streaming-stochastic-red-observation-rs984.md","docs/planning/evidence/m17-streaming-stochastic-oracles-rs984.json","tests/projects/dw.tools.math.statistics.tests/M17StreamingStochasticObservationTests.cs",".aura/workflow/reports/RS983/attempt-001.json",".workflow/runs/RS983/preparation-proof.json","src/projects/dw.tools.math.statistics/StreamingMoments64.cs","src/projects/dw.tools.math.statistics/QuantileStatistics64.cs","src/projects/dw.tools.math.statistics/SplitMix64Random.cs","src/projects/dw.tools.math.statistics/SplitMix64PositionCodec.cs","src/projects/dw.tools.math.temporal.statistics/WindowedSeriesOperations64.cs"}).Distinct(StringComparer.Ordinal).ToArray());
 next["commands"]=p.Json.StringArray(next["commands"]!.AsArray().Select(x=>x!.GetValue<string>().Replace("FullyQualifiedName~M12ExactQuantileSelectionIntegrationTests","FullyQualifiedName~M12ExactQuantileSelectionIntegrationTests|FullyQualifiedName~M17StreamingStochasticObservationTests",StringComparison.Ordinal)).ToArray());
 next["readiness"]="RED active: pinned reusable sources and independent streaming and finite stochastic process reference candidates staged; guarantees, budgets and precise API contracts remain open.";
 next["refinement"]=(string?)next["refinement"]+" RS983 delivered 384 tests first pass; RS984 activates RED and stages five reference families and six observation tests.";
 root["plan_version"]="0.1.651";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C03","done");
foreach(var id in new string[]{"M17-W01-C04","M17-W01-C04-T1","M17-W01-C04-T1-R"})p.ProjectPlan.TransitionNode(id,"ready","in-progress");
foreach(var id in new string[]{"M17-W01-C04","M17-W01-C04-T1","M17-W01-C04-T1-R"})p.ProjectPlan.RequireNodeState(id,"in-progress");
p.ProjectPlan.RequireNodeState("M17-W01-C04-T1-G","not-ready");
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
