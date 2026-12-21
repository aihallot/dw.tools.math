using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Require.JsonValueEquals(".aura/workflow/reports/RS1012/attempt-001.json","/outcome",JsonValue.Create("succeeded"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS1012/attempt-001.json","/priorInvocationFailures/preparationFailureCount",JsonValue.Create(0));
p.Require.JsonValueEquals(".workflow/runs/RS1012/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS1012/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.679"),JsonValue.Create("0.1.680"));
foreach(var path in new string[]{"tests/projects/dw.tools.math.scientific.tests/M17SignalApiDispositionTests.cs","docs/discovery/qualification/m17-signal-api-disposition-rs1013.json","docs/planning/decisions/m17-signal-api-disposition-rs1013.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W02-C01")!;
 var task=chunk["tasks"]!.AsArray()[0]!;
 var green=task["subtasks"]!.AsArray()[1]!;
 var verify=task["subtasks"]!.AsArray()[2]!;
 bool target=(string?)root["plan_version"]=="0.1.680";
 if((string?)green["status"]!="done"||(string?)verify["status"]!="in_progress")throw new InvalidOperationException("Signal VERIFY baseline mismatch.");
 if(!target){
 chunk["files"]=p.Json.StringArray(chunk["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{"tests/projects/dw.tools.math.scientific.tests/M17SignalApiDispositionTests.cs","docs/discovery/qualification/m17-signal-api-disposition-rs1013.json","docs/planning/decisions/m17-signal-api-disposition-rs1013.md",".aura/workflow/reports/RS1012/attempt-001.json",".workflow/runs/RS1012/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 chunk["readiness"]="VERIFY active: compiled API and Documented-only disposition staged.";
 chunk["refinement"]=(string?)chunk["refinement"]+" RS1012 passed 598 tests first pass; RS1013 stages bounded signal API disposition.";
 root["plan_version"]="0.1.680";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01","done");
foreach(var id in new[]{"M17-W02","M17-W02-C01","M17-W02-C01-T1"})p.ProjectPlan.RequireNodeState(id,"in-progress");
p.ProjectPlan.RequireNodeState("M17-W02-C01-T1-G","done");
p.ProjectPlan.RequireNodeState("M17-W02-C01-T1-V","in-progress");
foreach(var id in new[]{"M17-W02-C02","M17-W02-C03"})p.ProjectPlan.RequireNodeState(id,"not-ready");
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
