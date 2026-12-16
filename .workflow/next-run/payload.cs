using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS950",1,"docs: ready bounded estimation and robust statistics RED","0.1.83",0,0,0,true);
p.Require.JsonValueEquals(".workflow/runs/RS950/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS950/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.617"),JsonValue.Create("0.1.618"));
foreach(var path in new string[]{"docs/planning/decisions/m17-estimation-red-observation-rs951.md","docs/planning/evidence/m17-estimation-oracles-rs951.json","tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var current=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C01")!;
 var next=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C02")!;
 var task=next["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 bool target=(string?)root["plan_version"]=="0.1.618";
 if((string?)current["status"]!="done"||new[]{next,task,red}.Any(n=>(string?)n["status"]!=(target?"in_progress":"ready")))throw new InvalidOperationException("C02 RED baseline mismatch.");
 if(!target){
 foreach(var n in new[]{next,task,red})n["status"]="in_progress";
 next["files"]=p.Json.StringArray(next["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{"docs/planning/decisions/m17-estimation-red-observation-rs951.md","docs/planning/evidence/m17-estimation-oracles-rs951.json","tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs",".aura/workflow/reports/RS950/attempt-001.json",".workflow/runs/RS950/preparation-proof.json","src/projects/dw.tools.math.statistics/BernoulliDistribution64.cs"}).Distinct(StringComparer.Ordinal).ToArray());
 next["commands"]=p.Json.StringArray(next["commands"]!.AsArray().Select(x=>x!.GetValue<string>().Replace("FullyQualifiedName~M17DistributionObservationTests","FullyQualifiedName~M17DistributionObservationTests|FullyQualifiedName~M17EstimationObservationTests")).ToArray());
 next["readiness"]="RED active: source-pinned reused kernels, compiled observation and independent analytic candidates staged.";
 next["refinement"]=(string?)next["refinement"]+" RS951 activates RED, stages twelve independent analytic references and six observation tests; local qualification pending.";
 root["plan_version"]="0.1.618";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C01","done");
foreach(var id in new string[]{"M17-W01-C02","M17-W01-C02-T1","M17-W01-C02-T1-R"})p.ProjectPlan.TransitionNode(id,"ready","in-progress");
foreach(var id in new string[]{"M17-W01-C02","M17-W01-C02-T1","M17-W01-C02-T1-R"})p.ProjectPlan.RequireNodeState(id,"in-progress");
p.ProjectPlan.RequireNodeState("M17-W01-C02-T1-G","not-ready");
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
