using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Require.JsonValueEquals(".aura/workflow/reports/RS1002/attempt-001.json","/outcome",JsonValue.Create("succeeded"));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.669"),JsonValue.Create("0.1.670"));
foreach(var path in new string[]{"docs/planning/decisions/m17-filter-spectrum-correlation-red-rs1003.md","tests/projects/dw.tools.math.scientific.tests/M17FilterSpectrumCorrelationRedTests.cs"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var wp=root["work_packages"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W02")!;
 var prior=root["work_packages"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01")!;
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W02-C01")!;
 var task=chunk["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 bool target=(string?)root["plan_version"]=="0.1.670";
 if((string?)prior["status"]!="done"||new[]{wp,chunk,task,red}.Any(x=>(string?)x["status"]!="in_progress"))throw new InvalidOperationException("Signal RED baseline mismatch.");
 if(!target){
 chunk["files"]=p.Json.StringArray(chunk["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{"docs/planning/decisions/m17-filter-spectrum-correlation-red-rs1003.md","tests/projects/dw.tools.math.scientific.tests/M17FilterSpectrumCorrelationRedTests.cs",".aura/workflow/reports/RS1002/attempt-001.json",".workflow/runs/RS1002/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 chunk["commands"]=p.Json.StringArray(chunk["commands"]!.AsArray().Select(x=>x!.GetValue<string>().Replace("FullyQualifiedName~M17FftRedContractTests","FullyQualifiedName~M17FftRedContractTests|FullyQualifiedName~M17FilterSpectrumCorrelationRedTests",StringComparison.Ordinal)).ToArray());
 chunk["readiness"]="RED active: bounded FFT, FIR, spectrum and autocorrelation candidate references; measurement protocol and closure review open.";
 chunk["refinement"]=(string?)chunk["refinement"]+" RS1002 passed 562 tests first pass. RS1003 refines FIR, raw spectrum and autocorrelation candidate contracts.";
 root["plan_version"]="0.1.670";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01","done");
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
