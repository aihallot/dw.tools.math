using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS988",1,"docs: close bounded streaming stochastic RED","0.1.83",1,1,0,false,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS988/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS988/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.655"),JsonValue.Create("0.1.656"));
foreach(var path in new string[]{"docs/planning/decisions/m17-streaming-histogram-green-rs989.md","src/projects/dw.tools.math.statistics/StreamingHistogram64.cs","tests/projects/dw.tools.math.statistics.tests/M17StreamingHistogramGreenTests.cs","tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs","tests/projects/dw.tools.math.statistics.tests/M17EstimationApiDispositionTests.cs","tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs","tests/projects/dw.tools.math.statistics.tests/M17RegressionResamplingApiDispositionTests.cs","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var current=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C03")!;
 var next=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C04")!;
 var task=next["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 var green=task["subtasks"]!.AsArray()[1]!;
 bool target=(string?)root["plan_version"]=="0.1.656";
 if((string?)red["status"]!="done"||(string?)green["status"]!=(target?"in_progress":"ready"))throw new InvalidOperationException("GREEN baseline mismatch.");
 if(!target){
 green["status"]="in_progress";
 next["commands"]=p.Json.StringArray(next["commands"]!.AsArray().Select(x=>x!.GetValue<string>().Replace("FullyQualifiedName~M17FiniteMarkovRedTests","FullyQualifiedName~M17FiniteMarkovRedTests|FullyQualifiedName~M17StreamingHistogramGreenTests",StringComparison.Ordinal)).ToArray());
 next["files"]=p.Json.StringArray(next["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{"docs/planning/decisions/m17-streaming-histogram-green-rs989.md","src/projects/dw.tools.math.statistics/StreamingHistogram64.cs","tests/projects/dw.tools.math.statistics.tests/M17StreamingHistogramGreenTests.cs","tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs","tests/projects/dw.tools.math.statistics.tests/M17EstimationApiDispositionTests.cs","tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs","tests/projects/dw.tools.math.statistics.tests/M17RegressionResamplingApiDispositionTests.cs",".aura/workflow/reports/RS988/attempt-001.json",".workflow/runs/RS988/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 next["readiness"]="GREEN active: fixed-edge histogram and rank certificate staged; windows, merge and Markov remain open."; isolated package qualification remains open before fit implementation.";
 next["refinement"]=(string?)next["refinement"]+" RS988 closed RED with 402 tests. RS989 stages histogram and rank certificate implementation."; 
 root["plan_version"]="0.1.656";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C03","done");
foreach(var id in new string[]{"M17-W01-C04","M17-W01-C04-T1"})p.ProjectPlan.RequireNodeState(id,"in-progress");
p.ProjectPlan.TransitionNode("M17-W01-C04-T1-G","ready","in-progress");
p.ProjectPlan.RequireNodeState("M17-W01-C04-T1-R","done");
p.ProjectPlan.RequireNodeState("M17-W01-C04-T1-G","in-progress");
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
