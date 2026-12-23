using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Require.JsonValueEquals(".aura/workflow/reports/RS1039/attempt-001.json","/outcome",JsonValue.Create("succeeded"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS1039/attempt-001.json","/priorInvocationFailures/preparationFailureCount",JsonValue.Create(0));
p.Require.JsonValueEquals(".workflow/runs/RS1039/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS1039/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.706"),JsonValue.Create("0.1.707"));
foreach(var path in new string[]{"docs/planning/decisions/m13-xr009-side-effect-rs1040.md","docs/discovery/qualification/ProbeM13Xr009RetainedCandidate.cs","docs/discovery/qualification/fixtures/M13Xr009SemanticConsumer.cs","docs/discovery/qualification/fixtures/M13Xr009SideEffectAttribute.cs","docs/discovery/qualification/fixtures/M13Xr009SideEffectTarget.cs"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C03")!;
 if((string?)chunk["status"]!="blocked")throw new InvalidOperationException("M13 C03 must remain blocked.");
 if((string?)root["plan_version"]!="0.1.707"){
 chunk["files"]=p.Json.StringArray(chunk["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new[]{"docs/planning/decisions/m13-xr009-side-effect-rs1040.md","docs/discovery/qualification/ProbeM13Xr009RetainedCandidate.cs","docs/discovery/qualification/fixtures/M13Xr009SemanticConsumer.cs","docs/discovery/qualification/fixtures/M13Xr009SideEffectAttribute.cs","docs/discovery/qualification/fixtures/M13Xr009SideEffectTarget.cs",".aura/workflow/reports/RS1039/attempt-001.json",".workflow/runs/RS1039/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 chunk["readiness"]="Blocked: bounded observable constructor control; historical MA18 parity and Math source-delta review required.";
 chunk["refinement"]=(string?)chunk["refinement"]+" RS1040 independently exercises observable constructor non-execution with a separate synthetic positive control; historical MA18 parity and Math source-delta review remain outstanding without admission or HOLD release.";
 root["plan_version"]="0.1.707";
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
