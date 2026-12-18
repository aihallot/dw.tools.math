using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS981",1,"docs: qualify bounded regression resampling API and Discovery disposition","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS981/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS981/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.648"),JsonValue.Create("0.1.649"));
foreach(var path in new string[]{"docs/planning/decisions/m17-regression-resampling-verify-closure-rs982.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C03")!;
 var task=chunk["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 var green=task["subtasks"]!.AsArray()[1]!;
 var verify=task["subtasks"]!.AsArray()[2]!;
 bool target=(string?)root["plan_version"]=="0.1.649";
 if((string?)red["status"]!="done"||(string?)green["status"]!="done"||new[]{chunk,task,verify}.Any(n=>(string?)n["status"]!=(target?"done":"in_progress")))throw new InvalidOperationException("VERIFY baseline or target mismatch.");
 if(!target){
 foreach(var n in new[]{chunk,task,verify}){n["status"]="done";n["evidence"]=p.Json.StringArray(new string[]{"docs/planning/validate-m17-regression-package-graph.cs","tests/projects/dw.tools.math.statistics.tests/M17RegressionResamplingReferenceVerifyTests.cs","docs/planning/decisions/m17-regression-resampling-reference-verify-rs978.md",".aura/workflow/reports/RS977/attempt-001.json",".workflow/runs/RS977/preparation-proof.json","tests/projects/dw.tools.math.statistics.tests/M17RegressionResamplingInvariantVerifyTests.cs","docs/planning/decisions/m17-regression-resampling-invariant-verify-rs979.md",".aura/workflow/reports/RS978/attempt-001.json",".workflow/runs/RS978/preparation-proof.json","docs/planning/decisions/m17-regression-resampling-package-verify-rs980.md",".aura/workflow/reports/RS979/attempt-001.json",".workflow/runs/RS979/preparation-proof.json","tests/projects/dw.tools.math.statistics.tests/M17RegressionResamplingApiDispositionTests.cs","docs/discovery/qualification/m17-regression-resampling-api-disposition-rs981.json","docs/planning/decisions/m17-regression-resampling-api-disposition-rs981.md",".aura/workflow/reports/RS980/attempt-001.json",".workflow/runs/RS980/preparation-proof.json",".aura/workflow/reports/RS981/attempt-001.json",".workflow/runs/RS981/preparation-proof.json","docs/planning/decisions/m17-regression-resampling-verify-closure-rs982.md"});}
 chunk["files"]=p.Json.StringArray(chunk["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{".aura/workflow/reports/RS981/attempt-001.json",".workflow/runs/RS981/preparation-proof.json","docs/planning/decisions/m17-regression-resampling-verify-closure-rs982.md"}).Distinct(StringComparer.Ordinal).ToArray());
 chunk["readiness"]="Bounded regression and resampling VERIFY closed; C04 requires separate RED readiness refinement.";
 chunk["refinement"]=(string?)chunk["refinement"]+" RS981 delivered 364 tests first pass and five Documented-only types; RS982 closes bounded C03 without new admission.";
 root["plan_version"]="0.1.649";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C03-T1-R","done");
p.ProjectPlan.RequireNodeState("M17-W01-C03-T1-G","done");
foreach(var id in new string[]{"M17-W01-C03-T1-V","M17-W01-C03-T1","M17-W01-C03"})p.ProjectPlan.ConvergeNodeToDone(id);
foreach(var id in new string[]{"M17-W01-C03-T1-V","M17-W01-C03-T1","M17-W01-C03"})p.ProjectPlan.RequireNodeState(id,"done");
p.ProjectPlan.RequireNodeState("M17-W01-C04","not-ready");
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
