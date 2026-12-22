using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Require.JsonValueEquals(".aura/workflow/reports/RS1019/attempt-001.json","/outcome",JsonValue.Create("succeeded"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS1019/attempt-001.json","/priorInvocationFailures/preparationFailureCount",JsonValue.Create(0));
p.Require.JsonValueEquals(".workflow/runs/RS1019/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS1019/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.686"),JsonValue.Create("0.1.687"));
foreach(var path in new string[]{"src/projects/dw.tools.math.temporal.statistics/ResampledSeriesPoint64.cs","src/projects/dw.tools.math.temporal.statistics/SeriesPointProvenance.cs","src/projects/dw.tools.math.temporal.statistics/PointResampling64.cs","tests/projects/dw.tools.math.temporal.statistics.tests/M17ExactPointResamplingGreenTests.cs","tests/projects/dw.tools.math.temporal.statistics.tests/M14WindowedSeriesTests.cs","tests/projects/dw.tools.math.temporal.statistics.tests/M14IndependentFinancialSeriesDispositionTests.cs","docs/planning/decisions/m17-exact-point-resampling-green-rs1020.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W02-C02")!;
 var task=chunk["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 var green=task["subtasks"]!.AsArray()[1]!;
 bool target=(string?)root["plan_version"]=="0.1.687";
 if((string?)red["status"]!="done"||(string?)green["status"]!=(target?"in_progress":"ready"))throw new InvalidOperationException("Exact resampling GREEN baseline mismatch.");
 if(!target){
 green["status"]="in_progress";
 chunk["files"]=p.Json.StringArray(chunk["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{"src/projects/dw.tools.math.temporal.statistics/ResampledSeriesPoint64.cs","src/projects/dw.tools.math.temporal.statistics/SeriesPointProvenance.cs","src/projects/dw.tools.math.temporal.statistics/PointResampling64.cs","tests/projects/dw.tools.math.temporal.statistics.tests/M17ExactPointResamplingGreenTests.cs","tests/projects/dw.tools.math.temporal.statistics.tests/M14WindowedSeriesTests.cs","tests/projects/dw.tools.math.temporal.statistics.tests/M14IndependentFinancialSeriesDispositionTests.cs","docs/planning/decisions/m17-exact-point-resampling-green-rs1020.md",".aura/workflow/reports/RS1019/attempt-001.json",".workflow/runs/RS1019/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 chunk["readiness"]="GREEN active: exact point resampling staged; linear interpolation, distance and seasonal decomposition remain open.";
 chunk["refinement"]=(string?)chunk["refinement"]+" RS1019 passed 627 tests first pass; RS1020 stages exact point resampling, pending local qualification.";
 root["plan_version"]="0.1.687";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01","done");
foreach(var id in new[]{"M17-W02","M17-W02-C02","M17-W02-C02-T1"})p.ProjectPlan.RequireNodeState(id,"in-progress");
p.ProjectPlan.TransitionNode("M17-W02-C02-T1-G","ready","in-progress");
p.ProjectPlan.RequireNodeState("M17-W02-C02-T1-R","done");
p.ProjectPlan.RequireNodeState("M17-W02-C02-T1-G","in-progress");
foreach(var id in new[]{"M17-W02-C02-T1-V","M17-W02-C03"})p.ProjectPlan.RequireNodeState(id,"not-ready");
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
