using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS1083",1,"docs: dispose bounded M18 larger matrix capacity","0.1.85",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS1083/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS1083/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(8));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.747"),JsonValue.Create("0.1.748"));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/chunks/115/tasks/1/status",JsonValue.Create("in_progress"),JsonValue.Create("done"));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/chunks/115/tasks/1/subtasks/0/status",JsonValue.Create("done"),JsonValue.Create("done"));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/chunks/115/tasks/1/subtasks/1/status",JsonValue.Create("done"),JsonValue.Create("done"));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/chunks/115/tasks/1/subtasks/2/status",JsonValue.Create("done"),JsonValue.Create("done"));
foreach(var path in new[]{"docs/planning/decisions/m18-bounded-linear-algebra-task-closure-rs1084.md","docs/planning/ValidateM18BoundedLinearAlgebraTaskClosure.cs"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M18-W01-C03")!;
 var task=chunk["tasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M18-W01-C03-T2")!;
 if((string?)task["status"]!="in_progress"||task["subtasks"]!.AsArray().Any(x=>(string?)x?["status"]!="done"))throw new InvalidOperationException("T2 closure baseline changed");
 task["status"]="done";
 var ev=task["evidence"]!.AsArray();
 foreach(var path in new[]{"docs/planning/decisions/m18-larger-matrix-capacity-disposition-rs1083.md",".aura/workflow/reports/RS1083/attempt-001.json",".workflow/runs/RS1083/preparation-proof.json","docs/planning/decisions/m18-bounded-linear-algebra-task-closure-rs1084.md",".aura/workflow/reports/RS1084/attempt-001.json",".workflow/runs/RS1084/preparation-proof.json"})if(!ev.Any(x=>(string?)x==path))ev.Add(path);
 root["plan_version"]="0.1.748";
});
p.ProjectPlan.RequireNodeState("M18-W01-C03-T2-R","done");
p.ProjectPlan.RequireNodeState("M18-W01-C03-T2-G","done");
p.ProjectPlan.RequireNodeState("M18-W01-C03-T2-V","done");
p.ProjectPlan.RequireNodeState("M18-W01-C03-T2","done");
foreach(var id in new[]{"M18","M18-W01","M18-W01-C03"})p.ProjectPlan.RequireNodeState(id,"in-progress");
foreach(var id in new[]{"M17","M17-W02","M13","M14","M15","M16"})p.ProjectPlan.RequireNodeState(id,"blocked");
foreach(var id in new[]{"M17-W02-C01","M17-W02-C02","M14-W02-C03","M18-W01-C01","M3-W01-C02","M3-W01-C03","M18-W01-C03-T1","M18-W01-C03-T1-R","M18-W01-C03-T1-G","M18-W01-C03-T1-V"})p.ProjectPlan.RequireNodeState(id,"done");
foreach(var id in new[]{"M17-W02-C03","M14-W02-C04","M13-W02-C05","M18-W01-C02","M18-W01-C02-T1","M18-W01-C02-T1-R","M18-W01-C02-T1-G","M18-W01-C02-T1-V","M18-W01-C04","M18-W01-C05"})p.ProjectPlan.RequireNodeState(id,"not-ready");
foreach(var id in new[]{"M18-W01-C03-T3","M18-W01-C03-T4","M18-W01-C03-T5"}){p.ProjectPlan.RequireNodeState(id,"not-ready");foreach(var s in new[]{"-R","-G","-V"})p.ProjectPlan.RequireNodeState(id+s,"not-ready");}
using(var r=new Process{StartInfo=new ProcessStartInfo{FileName="dotnet",WorkingDirectory=p.RepositoryRoot,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true}}){
 foreach(var a in new[]{"run","--file","docs/planning/ValidatePlan.cs","--","--write"})r.StartInfo.ArgumentList.Add(a);
 if(!r.Start())throw new InvalidOperationException("Planning renderer unavailable");
 var o=r.StandardOutput.ReadToEndAsync();var e=r.StandardError.ReadToEndAsync();
 if(!r.WaitForExit(240000)){r.Kill(true);throw new TimeoutException("Planning renderer timeout");}
 var output=o.GetAwaiter().GetResult()+"\n"+e.GetAwaiter().GetResult();Console.WriteLine(output);
 if(r.ExitCode!=0)throw new InvalidOperationException("Planning renderer failed: "+output);
}
return p.Complete();
