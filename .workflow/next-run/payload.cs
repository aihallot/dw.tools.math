using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS961",1,"docs: close bounded estimation GREEN and ready VERIFY","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS961/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS961/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.628"),JsonValue.Create("0.1.629"));
foreach(var path in new[]{ "tests/projects/dw.tools.math.statistics.tests/M17EstimationReferenceVerifyTests.cs","docs/planning/decisions/m17-estimation-reference-verify-rs962.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C02")!;
 var green=chunk["tasks"]!.AsArray()[0]!["subtasks"]!.AsArray()[1]!;
 var verify=chunk["tasks"]!.AsArray()[0]!["subtasks"]!.AsArray()[2]!;
 if((string?)root["plan_version"]!="0.1.629"){
 if((string?)green["status"]!="done"||(string?)verify["status"]!="ready")throw new InvalidOperationException("VERIFY baseline mismatch.");
 verify["status"]="in_progress";
 chunk["files"]=p.Json.StringArray(chunk["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new[]{"tests/projects/dw.tools.math.statistics.tests/M17EstimationReferenceVerifyTests.cs","docs/planning/decisions/m17-estimation-reference-verify-rs962.md",".aura/workflow/reports/RS961/attempt-001.json",".workflow/runs/RS961/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 var commands=chunk["commands"]!.AsArray().Select(x=>x!.GetValue<string>()).ToArray();
 chunk["commands"]=p.Json.StringArray(commands.Select(command=>command.Contains("FullyQualifiedName~M17DistributionApiDispositionTests",StringComparison.Ordinal) ? command.Replace("FullyQualifiedName~M17DistributionApiDispositionTests","FullyQualifiedName~M17DistributionApiDispositionTests|FullyQualifiedName~M17EstimationReferenceVerifyTests",StringComparison.Ordinal) : command).ToArray());
 chunk["readiness"]="VERIFY active; first independent estimation references staged; API and Discovery disposition open.";
 chunk["refinement"]=(string?)chunk["refinement"]+" RS961 closed GREEN; RS962 activates VERIFY and stages independent references.";
 root["plan_version"]="0.1.629";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C02-T1-R","done");
p.ProjectPlan.RequireNodeState("M17-W01-C02-T1-G","done");
p.ProjectPlan.TransitionNode("M17-W01-C02-T1-V","ready","in-progress");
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
