using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS997",1,"docs: qualify bounded streaming stochastic API disposition","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS997/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS997/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.664"),JsonValue.Create("0.1.665"));
foreach(var path in new string[]{"docs/planning/decisions/m17-streaming-stochastic-verify-closure-rs998.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C04")!;
 var task=chunk["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 var green=task["subtasks"]!.AsArray()[1]!;
 var verify=task["subtasks"]!.AsArray()[2]!;
 bool target=(string?)root["plan_version"]=="0.1.665";
 if((string?)red["status"]!="done"||(string?)green["status"]!="done"||new[]{chunk,task,verify}.Any(n=>(string?)n["status"]!=(target?"done":"in_progress")))throw new InvalidOperationException("VERIFY baseline or target mismatch.");
 if(!target){
 foreach(var n in new[]{chunk,task,verify}){n["status"]="done";n["evidence"]=p.Json.StringArray(new string[]{"docs/planning/decisions/m17-streaming-stochastic-green-closure-rs993.md","tests/projects/dw.tools.math.statistics.tests/M17StreamingStochasticReferenceVerifyTests.cs","docs/planning/decisions/m17-streaming-stochastic-reference-verify-rs994.md",".aura/workflow/reports/RS993/attempt-001.json",".workflow/runs/RS993/preparation-proof.json","tests/projects/dw.tools.math.statistics.tests/M17StreamingStochasticInvariantVerifyTests.cs","docs/planning/decisions/m17-streaming-stochastic-invariant-verify-rs995.md",".aura/workflow/reports/RS994/attempt-001.json",".workflow/runs/RS994/preparation-proof.json","docs/planning/validate-m17-regression-package-graph.cs","docs/planning/decisions/m17-streaming-stochastic-package-verify-rs996.md",".aura/workflow/reports/RS995/attempt-001.json",".workflow/runs/RS995/preparation-proof.json","tests/projects/dw.tools.math.statistics.tests/M17StreamingStochasticApiDispositionTests.cs","docs/discovery/qualification/m17-streaming-stochastic-api-disposition-rs997.json","docs/planning/decisions/m17-streaming-stochastic-api-disposition-rs997.md",".aura/workflow/reports/RS996/attempt-001.json",".workflow/runs/RS996/preparation-proof.json",".aura/workflow/reports/RS997/attempt-001.json",".workflow/runs/RS997/preparation-proof.json","docs/planning/decisions/m17-streaming-stochastic-verify-closure-rs998.md"});}
 chunk["files"]=p.Json.StringArray(chunk["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{".aura/workflow/reports/RS997/attempt-001.json",".workflow/runs/RS997/preparation-proof.json","docs/planning/decisions/m17-streaming-stochastic-verify-closure-rs998.md"}).Distinct(StringComparer.Ordinal).ToArray());
 chunk["readiness"]="Bounded streaming and stochastic VERIFY closed; separate work-package consolidation remains open.";
 chunk["refinement"]=(string?)chunk["refinement"]+" RS997 delivered 425 tests first pass and seven Documented-only types; RS998 closes bounded C04 without new admission.";
 root["plan_version"]="0.1.665";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C04-T1-R","done");
p.ProjectPlan.RequireNodeState("M17-W01-C04-T1-G","done");
foreach(var id in new string[]{"M17-W01-C04-T1-V","M17-W01-C04-T1","M17-W01-C04"})p.ProjectPlan.ConvergeNodeToDone(id);
foreach(var id in new string[]{"M17-W01-C04-T1-V","M17-W01-C04-T1","M17-W01-C04"})p.ProjectPlan.RequireNodeState(id,"done");
p.ProjectPlan.RequireNodeState("M17-W01-C03","done");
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
