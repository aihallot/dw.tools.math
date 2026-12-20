using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS986",1,"test: refine bounded streaming window and merge RED contracts","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS986/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS986/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.653"),JsonValue.Create("0.1.654"));
foreach(var path in new string[]{"docs/planning/decisions/m17-finite-markov-red-rs987.md","tests/projects/dw.tools.math.statistics.tests/M17FiniteMarkovRedTests.cs","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var next=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C04")!;
 var task=next["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 if(new[]{next,task,red}.Any(x=>(string?)x["status"]!="in_progress"))throw new InvalidOperationException("C04 RED baseline mismatch.");
 if((string?)root["plan_version"]=="0.1.653"){
 next["files"]=p.Json.StringArray(next["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new[]{"docs/planning/decisions/m17-finite-markov-red-rs987.md","tests/projects/dw.tools.math.statistics.tests/M17FiniteMarkovRedTests.cs",".aura/workflow/reports/RS986/attempt-001.json",".workflow/runs/RS986/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 next["commands"]=p.Json.StringArray(next["commands"]!.AsArray().Select(x=>x!.GetValue<string>().Replace("FullyQualifiedName~M17StreamingWindowMergeRedTests","FullyQualifiedName~M17StreamingWindowMergeRedTests|FullyQualifiedName~M17FiniteMarkovRedTests",StringComparison.Ordinal)).ToArray());
 next["readiness"]="RED active: finite Markov exact propagation and replay contracts refined; precise API and refusal reconciliation remains open.";
 next["refinement"]=(string?)next["refinement"]+" RS986 delivered 398 tests first pass; RS987 stages finite Markov reference fixtures without production admission.";
 root["plan_version"]="0.1.654";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C03","done");
foreach(var id in new string[]{"M17-W01-C04","M17-W01-C04-T1","M17-W01-C04-T1-R"})p.ProjectPlan.RequireNodeState(id,"in-progress");
p.ProjectPlan.RequireNodeState("M17-W01-C04-T1-G","not-ready");
p.ProjectPlan.RequireNodeState("M17-W01-C04-T1-V","not-ready");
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
