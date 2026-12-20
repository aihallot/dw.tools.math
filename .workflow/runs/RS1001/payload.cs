using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS1000",1,"docs: ready bounded FFT and signal processing RED","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS1000/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS1000/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.667"),JsonValue.Create("0.1.668"));
foreach(var path in new string[]{"docs/planning/decisions/m17-signal-red-observation-rs1001.md","docs/planning/evidence/m17-signal-oracles-rs1001.json","tests/projects/dw.tools.math.scientific.tests/M17SignalObservationTests.cs","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var wp=root["work_packages"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W02")!;
 var prior=root["work_packages"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01")!;
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W02-C01")!;
 var task=chunk["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 bool target=(string?)root["plan_version"]=="0.1.668";
 if((string?)prior["status"]!="done"||new[]{wp,chunk,task,red}.Any(x=>(string?)x["status"]!=(target?"in_progress":"ready")))throw new InvalidOperationException("Signal RED baseline mismatch.");
 if(!target){
 foreach(var x in new[]{wp,chunk,task,red})x["status"]="in_progress";
 chunk["files"]=p.Json.StringArray(chunk["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{"docs/planning/decisions/m17-signal-red-observation-rs1001.md","docs/planning/evidence/m17-signal-oracles-rs1001.json","tests/projects/dw.tools.math.scientific.tests/M17SignalObservationTests.cs",".aura/workflow/reports/RS1000/attempt-001.json",".workflow/runs/RS1000/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 chunk["commands"]=p.Json.StringArray(chunk["commands"]!.AsArray().Select(x=>x!.GetValue<string>().Replace("FullyQualifiedName~M6W02C03S02T2Tests","FullyQualifiedName~M6W02C03S02T2Tests|FullyQualifiedName~M17SignalObservationTests",StringComparison.Ordinal)).ToArray());
 chunk["readiness"]="RED active: independent direct-signal references and prospective FIR, spectrum and autocorrelation fixtures staged; FFT contracts and performance evidence remain open.";
 chunk["refinement"]=(string?)chunk["refinement"]+" RS1000 delivered 552 focused tests first pass. RS1001 stages seven signal observation tests without production changes.";
 root["plan_version"]="0.1.668";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01","done");
foreach(var id in new string[]{"M17-W02","M17-W02-C01","M17-W02-C01-T1","M17-W02-C01-T1-R"})p.ProjectPlan.TransitionNode(id,"ready","in-progress");
foreach(var id in new string[]{"M17-W02","M17-W02-C01","M17-W02-C01-T1","M17-W02-C01-T1-R"})p.ProjectPlan.RequireNodeState(id,"in-progress");
foreach(var id in new[]{"M17-W02-C01-T1-G","M17-W02-C01-T1-V","M17-W02-C02","M17-W02-C03"})p.ProjectPlan.RequireNodeState(id,"not-ready");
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
