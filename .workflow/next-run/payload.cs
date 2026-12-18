using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS972",2,"build: reconcile statistics numerics project dependency","0.1.83",2,1,1,false,true,1);
p.Require.JsonValueEquals(".workflow/runs/RS972/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS972/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(7));
p.Workflow.RequirePriorSuccess("RS973",1,"test: qualify isolated statistics numerics package graph","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS973/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS973/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Workflow.RequirePriorSuccess("RS974",2,"feat: add bounded multiple and polynomial regression","0.1.83",1,0,1,false,true,1);
p.Require.JsonValueEquals(".workflow/runs/RS974/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS974/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Workflow.RequirePriorSuccess("RS975",1,"feat: add bounded binary logistic regression","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS975/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS975/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Workflow.RequirePriorSuccess("RS976",1,"feat: add bounded reproducible resampling index batches","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS976/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS976/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.643"),JsonValue.Create("0.1.644"));
foreach(var path in new string[]{"docs/planning/decisions/m17-regression-resampling-green-closure-rs977.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C03")!;
 var task=chunk["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 var green=task["subtasks"]!.AsArray()[1]!;
 var verify=task["subtasks"]!.AsArray()[2]!;
 bool target=(string?)root["plan_version"]=="0.1.644";
 if((string?)chunk["status"]!="in_progress"||(string?)task["status"]!="in_progress"||(string?)red["status"]!="done"||(string?)green["status"]!=(target?"done":"in_progress")||(string?)verify["status"]!=(target?"ready":"planned"))throw new InvalidOperationException("GREEN closure baseline mismatch.");
 if(!target){
 green["status"]="done";
 green["evidence"]=p.Json.StringArray(new string[]{"docs/planning/decisions/m17-regression-dependency-graph-rs972.md","docs/planning/validate-m17-regression-dependency-graph.cs","docs/planning/decisions/m17-regression-package-graph-rs973.md","docs/planning/validate-m17-regression-package-graph.cs","docs/planning/decisions/m17-regression-linear-polynomial-green-rs974.md","docs/planning/decisions/m17-logistic-regression-green-rs975.md","docs/planning/decisions/m17-resampling-green-rs976.md","src/projects/dw.tools.math.statistics/RegressionStatistics64.cs","src/projects/dw.tools.math.statistics/ResamplingStatistics64.cs","tests/projects/dw.tools.math.statistics.tests/M17RegressionLinearPolynomialGreenTests.cs","tests/projects/dw.tools.math.statistics.tests/M17LogisticRegressionGreenTests.cs","tests/projects/dw.tools.math.statistics.tests/M17ResamplingGreenTests.cs","tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs","tests/projects/dw.tools.math.statistics.tests/M17EstimationApiDispositionTests.cs","tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs","tests/projects/dw.tools.math.temporal.statistics.tests/M14WindowedSeriesTests.cs",".aura/workflow/reports/RS972/attempt-002.json",".workflow/runs/RS972/preparation-proof.json",".aura/workflow/reports/RS973/attempt-001.json",".workflow/runs/RS973/preparation-proof.json",".aura/workflow/reports/RS974/attempt-002.json",".workflow/runs/RS974/preparation-proof.json",".aura/workflow/reports/RS975/attempt-001.json",".workflow/runs/RS975/preparation-proof.json",".aura/workflow/reports/RS976/attempt-001.json",".workflow/runs/RS976/preparation-proof.json","docs/planning/decisions/m17-regression-resampling-green-closure-rs977.md"});
 verify["status"]="ready";
 chunk["files"]=p.Json.StringArray(chunk["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{".aura/workflow/reports/RS976/attempt-001.json",".workflow/runs/RS976/preparation-proof.json","docs/planning/decisions/m17-regression-resampling-green-closure-rs977.md"}).Distinct(StringComparer.Ordinal).ToArray());
 chunk["readiness"]="GREEN closed; independent VERIFY ready; no admission or release.";
 chunk["refinement"]=(string?)chunk["refinement"]+" RS976 delivered 343 tests first pass. RS977 closes GREEN on the five durable results and readies independent VERIFY.";
 root["plan_version"]="0.1.644";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C02","done");
p.ProjectPlan.RequireNodeState("M17-W01-C03","in-progress");
p.ProjectPlan.RequireNodeState("M17-W01-C03-T1","in-progress");
p.ProjectPlan.RequireNodeState("M17-W01-C03-T1-R","done");
p.ProjectPlan.ConvergeNodeToDone("M17-W01-C03-T1-G");
p.ProjectPlan.TransitionNode("M17-W01-C03-T1-V","not-ready","ready");
p.ProjectPlan.RequireNodeState("M17-W01-C03-T1-G","done");
p.ProjectPlan.RequireNodeState("M17-W01-C03-T1-V","ready");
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
