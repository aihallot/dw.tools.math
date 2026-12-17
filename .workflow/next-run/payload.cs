using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS963",1,"test: verify bounded estimation invariants and refusals","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS963/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS963/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.630"),JsonValue.Create("0.1.631"));
foreach(var path in new[]{ "tests/projects/dw.tools.math.statistics.tests/M17EstimationApiDispositionTests.cs","docs/planning/decisions/m17-estimation-api-disposition-rs964.md","docs/discovery/qualification/m17-estimation-api-disposition-rs964.json","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C02")!;
 var green=chunk["tasks"]!.AsArray()[0]!["subtasks"]!.AsArray()[1]!;
 var verify=chunk["tasks"]!.AsArray()[0]!["subtasks"]!.AsArray()[2]!;
 if((string?)green["status"]!="done"||(string?)verify["status"]!="in_progress")throw new InvalidOperationException("VERIFY state mismatch.");
 if((string?)root["plan_version"]!="0.1.631"){
 chunk["files"]=p.Json.StringArray(chunk["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new[]{"tests/projects/dw.tools.math.statistics.tests/M17EstimationApiDispositionTests.cs","docs/planning/decisions/m17-estimation-api-disposition-rs964.md","docs/discovery/qualification/m17-estimation-api-disposition-rs964.json",".aura/workflow/reports/RS963/attempt-001.json",".workflow/runs/RS963/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 var commands=chunk["commands"]!.AsArray().Select(x=>x!.GetValue<string>()).ToArray();
 chunk["commands"]=p.Json.StringArray(commands.Select(command=>command.Contains("FullyQualifiedName~M17EstimationInvariantVerifyTests",StringComparison.Ordinal) ? command.Replace("FullyQualifiedName~M17EstimationInvariantVerifyTests","FullyQualifiedName~M17EstimationInvariantVerifyTests|FullyQualifiedName~M17EstimationApiDispositionTests",StringComparison.Ordinal) : command).ToArray());
 chunk["readiness"]="VERIFY active; bounded estimation compiled API and Documented-only Discovery disposition staged; final closure open.";
 chunk["refinement"]=(string?)chunk["refinement"]+" RS963 delivered 246 tests first pass; RS964 stages compiled estimation API and Discovery disposition.";
 root["plan_version"]="0.1.631";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C02-T1-R","done");
p.ProjectPlan.RequireNodeState("M17-W01-C02-T1-G","done");
p.ProjectPlan.RequireNodeState("M17-W01-C02-T1-V","in-progress");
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
