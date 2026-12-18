using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS980",1,"test: qualify current regression resampling candidate packages","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS980/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS980/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.647"),JsonValue.Create("0.1.648"));
foreach(var path in new[]{ "tests/projects/dw.tools.math.statistics.tests/M17RegressionResamplingApiDispositionTests.cs","docs/discovery/qualification/m17-regression-resampling-api-disposition-rs981.json","docs/planning/decisions/m17-regression-resampling-api-disposition-rs981.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C03")!;
 var task=chunk["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 var green=task["subtasks"]!.AsArray()[1]!;
 var verify=task["subtasks"]!.AsArray()[2]!;
 bool target=(string?)root["plan_version"]=="0.1.648";
 if((string?)chunk["status"]!="in_progress"||(string?)task["status"]!="in_progress"||(string?)red["status"]!="done"||(string?)green["status"]!="done"||(string?)verify["status"]!="in_progress")throw new InvalidOperationException("VERIFY baseline mismatch.");
 if(!target){
 chunk["files"]=p.Json.StringArray(chunk["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new[]{"tests/projects/dw.tools.math.statistics.tests/M17RegressionResamplingApiDispositionTests.cs","docs/discovery/qualification/m17-regression-resampling-api-disposition-rs981.json","docs/planning/decisions/m17-regression-resampling-api-disposition-rs981.md",".aura/workflow/reports/RS980/attempt-001.json",".workflow/runs/RS980/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 var commands=chunk["commands"]!.AsArray().Select(x=>x!.GetValue<string>()).ToArray();
 chunk["commands"]=p.Json.StringArray(commands.Select(command=>command.Contains("FullyQualifiedName~M17RegressionResamplingInvariantVerifyTests",StringComparison.Ordinal) ? command.Replace("FullyQualifiedName~M17RegressionResamplingInvariantVerifyTests","FullyQualifiedName~M17RegressionResamplingInvariantVerifyTests|FullyQualifiedName~M17RegressionResamplingApiDispositionTests",StringComparison.Ordinal) : command).ToArray());
 chunk["readiness"]="VERIFY active; analytic and package qualification delivered; compiled API and Documented-only Discovery disposition staged; final closure open.";
 chunk["refinement"]=(string?)chunk["refinement"]+" RS980 delivered 359 tests and six candidate packages through two isolated consumers first pass. RS981 stages five Documented-only types and compiled API disposition.";
 root["plan_version"]="0.1.648";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C02","done");
p.ProjectPlan.RequireNodeState("M17-W01-C03","in-progress");
p.ProjectPlan.RequireNodeState("M17-W01-C03-T1","in-progress");
p.ProjectPlan.RequireNodeState("M17-W01-C03-T1-R","done");
p.ProjectPlan.RequireNodeState("M17-W01-C03-T1-G","done");
p.ProjectPlan.RequireNodeState("M17-W01-C03-T1-V","in-progress");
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
