using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS954",1,"test: refine bounded known variance confidence interval contracts","0.1.83",0,0,0,true);
p.Require.JsonValueEquals(".workflow/runs/RS954/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS954/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.621"),JsonValue.Create("0.1.622"));
foreach(var path in new string[]{"docs/planning/decisions/m17-comparison-pearson-contract-rs955.md","docs/planning/evidence/m17-comparison-pearson-oracles-rs955.json","tests/projects/dw.tools.math.statistics.tests/M17ComparisonPearsonRedTests.cs","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var current=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C01")!;
 var next=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C02")!;
 var task=next["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 if((string?)current["status"]!="done"||new[]{next,task,red}.Any(n=>(string?)n["status"]!="in_progress"))throw new InvalidOperationException("C02 RED baseline mismatch.");
 if((string?)root["plan_version"]!="0.1.622"){
 next["files"]=p.Json.StringArray(next["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{"docs/planning/decisions/m17-comparison-pearson-contract-rs955.md","docs/planning/evidence/m17-comparison-pearson-oracles-rs955.json","tests/projects/dw.tools.math.statistics.tests/M17ComparisonPearsonRedTests.cs",".aura/workflow/reports/RS954/attempt-001.json",".workflow/runs/RS954/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 next["commands"]=p.Json.StringArray(next["commands"]!.AsArray().Select(x=>x!.GetValue<string>().Replace("FullyQualifiedName~M17ConfidenceIntervalRedTests","FullyQualifiedName~M17ConfidenceIntervalRedTests|FullyQualifiedName~M17ComparisonPearsonRedTests")).ToArray());
 next["readiness"]="RED active: bounded comparison and Pearson contracts staged; RED consolidation remains open.";
 next["refinement"]=(string?)next["refinement"]+" RS954 succeeded. RS955 stages comparison and Pearson reference and refusal contracts; local qualification pending.";
 root["plan_version"]="0.1.622";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C01","done");
foreach(var id in new string[]{"M17-W01-C02","M17-W01-C02-T1","M17-W01-C02-T1-R"})p.ProjectPlan.RequireNodeState(id,"in-progress");
p.ProjectPlan.RequireNodeState("M17-W01-C02-T1-G","not-ready");
p.ProjectPlan.RequireNodeState("M17-W01-C02-T1-V","not-ready");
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
