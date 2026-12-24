using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Require.JsonValueEquals(".aura/workflow/reports/RS1044/attempt-001.json","/outcome",JsonValue.Create("succeeded"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS1044/attempt-001.json","/priorInvocationFailures/preparationFailureCount",JsonValue.Create(0));
p.Require.JsonValueEquals(".workflow/runs/RS1044/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS1044/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.711"),JsonValue.Create("0.1.712"));
foreach(var path in new string[]{"docs/coordination/requests/README.md","docs/planning/decisions/m13-capacity-owner-relay-rs1045.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C03")!;
 if((string?)chunk["status"]!="blocked")throw new InvalidOperationException("M13 C03 must remain blocked.");
 if((string?)root["plan_version"]!="0.1.712"){
 chunk["files"]=p.Json.StringArray(chunk["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new[]{"docs/coordination/requests/README.md","docs/planning/decisions/m13-capacity-owner-relay-rs1045.md",".aura/workflow/reports/RS1044/attempt-001.json",".workflow/runs/RS1044/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 chunk["readiness"]="Blocked: MATH-XR-010 ready for owner relay; scientific output ceiling and VERIFY reconciliation outstanding.";
 chunk["refinement"]=(string?)chunk["refinement"]+" RS1045 indexes MATH-XR-010 for owner relay and preserves the independent domain eligibility review without admission.";
 root["plan_version"]="0.1.712";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01","done");
p.ProjectPlan.RequireNodeState("M17-W02","in-progress");
foreach(var id in new[]{"M17-W02-C01","M17-W02-C02","M17-W02-C02-T1","M17-W02-C02-T1-V","M14-W02-C03"})p.ProjectPlan.RequireNodeState(id,"done");
foreach(var id in new[]{"M17-W02-C03","M14-W02-C04","M13-W02-C05"})p.ProjectPlan.RequireNodeState(id,"not-ready");
foreach(var id in new[]{"M13","M13-W01-C03","M14","M14-W02","M15","M16"})p.ProjectPlan.RequireNodeState(id,"blocked");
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
