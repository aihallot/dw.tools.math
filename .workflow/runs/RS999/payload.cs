using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS998",1,"docs: close bounded streaming stochastic VERIFY","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS998/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS998/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.665"),JsonValue.Create("0.1.666"));
foreach(var path in new[]{"docs/planning/decisions/m17-statistics-stochastic-work-package-closure-rs999.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var wp=root["work_packages"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01")!;
 var chunks=root["chunks"]!.AsArray().Where(x=>((string?)x?["id"])?.StartsWith("M17-W01-",StringComparison.Ordinal)==true).ToArray();
 if(chunks.Length!=4||chunks.Any(x=>(string?)x?["status"]!="done"))throw new InvalidOperationException("Four closed phases required.");
 bool target=(string?)root["plan_version"]=="0.1.666";
 if((string?)wp["status"]!=(target?"done":"in_progress"))throw new InvalidOperationException("Work package baseline mismatch.");
 if(!target){
 wp["status"]="done";
 wp["evidence"]=p.Json.StringArray(new string[]{".aura/workflow/reports/RS945/attempt-001.json",".workflow/runs/RS945/preparation-proof.json",".aura/workflow/reports/RS946/attempt-001.json",".workflow/runs/RS946/preparation-proof.json",".aura/workflow/reports/RS947/attempt-001.json",".workflow/runs/RS947/preparation-proof.json",".aura/workflow/reports/RS948/attempt-001.json",".workflow/runs/RS948/preparation-proof.json","docs/planning/decisions/m17-distribution-verify-closure-rs949.md",".aura/workflow/reports/RS961/attempt-001.json",".workflow/runs/RS961/preparation-proof.json",".aura/workflow/reports/RS962/attempt-001.json",".workflow/runs/RS962/preparation-proof.json",".aura/workflow/reports/RS963/attempt-001.json",".workflow/runs/RS963/preparation-proof.json",".aura/workflow/reports/RS964/attempt-001.json",".workflow/runs/RS964/preparation-proof.json","docs/planning/decisions/m17-estimation-verify-closure-rs965.md",".aura/workflow/reports/RS977/attempt-001.json",".workflow/runs/RS977/preparation-proof.json",".aura/workflow/reports/RS978/attempt-001.json",".workflow/runs/RS978/preparation-proof.json",".aura/workflow/reports/RS979/attempt-001.json",".workflow/runs/RS979/preparation-proof.json",".aura/workflow/reports/RS980/attempt-001.json",".workflow/runs/RS980/preparation-proof.json",".aura/workflow/reports/RS981/attempt-001.json",".workflow/runs/RS981/preparation-proof.json","docs/planning/decisions/m17-regression-resampling-verify-closure-rs982.md","docs/planning/decisions/m17-streaming-stochastic-green-closure-rs993.md",".aura/workflow/reports/RS993/attempt-001.json",".workflow/runs/RS993/preparation-proof.json",".aura/workflow/reports/RS994/attempt-001.json",".workflow/runs/RS994/preparation-proof.json",".aura/workflow/reports/RS995/attempt-001.json",".workflow/runs/RS995/preparation-proof.json",".aura/workflow/reports/RS996/attempt-001.json",".workflow/runs/RS996/preparation-proof.json",".aura/workflow/reports/RS997/attempt-001.json",".workflow/runs/RS997/preparation-proof.json","docs/planning/decisions/m17-streaming-stochastic-verify-closure-rs998.md",".aura/workflow/reports/RS998/attempt-001.json",".workflow/runs/RS998/preparation-proof.json","docs/planning/decisions/m17-statistics-stochastic-work-package-closure-rs999.md"});
 root["plan_version"]="0.1.666";
 }
});
foreach(var id in new[]{"M17-W01-C01","M17-W01-C02","M17-W01-C03","M17-W01-C04"})p.ProjectPlan.RequireNodeState(id,"done");
p.ProjectPlan.ConvergeNodeToDone("M17-W01");
p.ProjectPlan.RequireNodeState("M17-W01","done");
p.ProjectPlan.RequireNodeState("M17-W02","not-ready");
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
