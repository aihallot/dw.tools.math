using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS926",1,"docs: close bounded distribution RED and ready exponential GREEN","0.1.82",0,0,0,true);
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.593"),JsonValue.Create("0.1.594"));
foreach(var path in new string[]{"src/projects/dw.tools.math.statistics/ExponentialDistribution64.cs","tests/projects/dw.tools.math.statistics.tests/M17ExponentialRedTests.cs","docs/planning/decisions/m17-exponential-evaluation-green-rs927.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C01")!;
 var green=chunk["tasks"]!.AsArray()[0]!["subtasks"]!.AsArray()[1]!;
 bool target=(string?)root["plan_version"]=="0.1.594";
 if((string?)green["status"]!=(target?"in_progress":"ready"))throw new InvalidOperationException("GREEN baseline mismatch.");
 if(!target){
 green["status"]="in_progress";
 foreach(var path in new string[]{"src/projects/dw.tools.math.statistics/ExponentialDistribution64.cs","docs/planning/decisions/m17-exponential-evaluation-green-rs927.md",".aura/workflow/reports/RS926/attempt-001.json",".workflow/runs/RS926/preparation-proof.json"})chunk["files"]!.AsArray().Add(JsonValue.Create(path));
 chunk["readiness"]="GREEN active: bounded exponential evaluation staged; sampling and remaining distributions open.";
 chunk["refinement"]=(string?)chunk["refinement"]+" RS927 stages first bounded exponential evaluation with independent product checks; local qualification pending.";
 root["plan_version"]="0.1.594";
 }
});
p.ProjectPlan.TransitionNode("M17-W01-C01-T1-G","ready","in-progress");
p.ProjectPlan.RequireNodeState("M17-W01-C01-T1-R","done");
p.ProjectPlan.RequireNodeState("M17-W01-C01-T1-G","in-progress");
p.ProjectPlan.RequireNodeState("M17-W01-C01-T1-V","not-ready");
foreach(var id in new[]{"M13","M14","M14-W02","M15","M16"})p.ProjectPlan.RequireNodeState(id,"blocked");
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
