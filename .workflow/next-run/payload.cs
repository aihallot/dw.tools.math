using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS977",1,"docs: close bounded regression and resampling GREEN","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS977/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS977/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.644"),JsonValue.Create("0.1.645"));
foreach(var path in new[]{ "tests/projects/dw.tools.math.statistics.tests/M17RegressionResamplingReferenceVerifyTests.cs","docs/planning/decisions/m17-regression-resampling-reference-verify-rs978.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C03")!;
 var task=chunk["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 var green=task["subtasks"]!.AsArray()[1]!;
 var verify=task["subtasks"]!.AsArray()[2]!;
 bool target=(string?)root["plan_version"]=="0.1.645";
 if((string?)chunk["status"]!="in_progress"||(string?)task["status"]!="in_progress"||(string?)red["status"]!="done"||(string?)green["status"]!="done"||(string?)verify["status"]!=(target?"in_progress":"ready"))throw new InvalidOperationException("VERIFY baseline mismatch.");
 if(!target){
 verify["status"]="in_progress";
 chunk["files"]=p.Json.StringArray(chunk["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new[]{"tests/projects/dw.tools.math.statistics.tests/M17RegressionResamplingReferenceVerifyTests.cs","docs/planning/decisions/m17-regression-resampling-reference-verify-rs978.md",".aura/workflow/reports/RS977/attempt-001.json",".workflow/runs/RS977/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 var commands=chunk["commands"]!.AsArray().Select(x=>x!.GetValue<string>()).ToArray();
 chunk["commands"]=p.Json.StringArray(commands.Select(command=>command.Replace("FullyQualifiedName~M17RegressionResamplingObservationTests","FullyQualifiedName~M17RegressionResamplingObservationTests|FullyQualifiedName~M17RegressionLinearPolynomialGreenTests|FullyQualifiedName~M17LogisticRegressionGreenTests|FullyQualifiedName~M17ResamplingGreenTests|FullyQualifiedName~M17RegressionResamplingReferenceVerifyTests",StringComparison.Ordinal)).Concat(new[]{"dotnet test tests/projects/dw.tools.math.temporal.statistics.tests/dw.tools.math.temporal.statistics.tests.csproj --configuration Release --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror"}).Distinct(StringComparer.Ordinal).ToArray());
 chunk["readiness"]="VERIFY active; independent analytic and frozen-word references staged; invariants, refusals, replay, current package-only consumer and API/Discovery disposition open.";
 chunk["refinement"]=(string?)chunk["refinement"]+" RS977 closed GREEN with 343 tests first pass. RS978 activates VERIFY and stages nine independent references; aligns the recorded test recipe with the GREEN and temporal consumer controls.";
 root["plan_version"]="0.1.645";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C02","done");
p.ProjectPlan.RequireNodeState("M17-W01-C03","in-progress");
p.ProjectPlan.RequireNodeState("M17-W01-C03-T1","in-progress");
p.ProjectPlan.RequireNodeState("M17-W01-C03-T1-R","done");
p.ProjectPlan.RequireNodeState("M17-W01-C03-T1-G","done");
p.ProjectPlan.TransitionNode("M17-W01-C03-T1-V","ready","in-progress");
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
