using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS1015",1,"docs: ready bounded irregular series RED","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS1015/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS1015/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.682"),JsonValue.Create("0.1.683"));
foreach(var path in new[]{"docs/planning/decisions/m17-irregular-series-red-observation-rs1016.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var wp=root["work_packages"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W02")!;
 var prior=root["work_packages"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01")!;
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W02-C02")!;
 var task=chunk["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 bool target=(string?)root["plan_version"]=="0.1.683";
 if((string?)prior["status"]!="done"||(string?)wp["status"]!="in_progress"||new[]{chunk,task,red}.Any(x=>(string?)x["status"]!=(target?"in_progress":"ready")))throw new InvalidOperationException("Irregular series RED baseline mismatch.");
 if(!target){
 foreach(var x in new[]{chunk,task,red})x["status"]="in_progress";
 chunk["files"]=p.Json.StringArray(chunk["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new[]{"docs/planning/decisions/m17-irregular-series-red-observation-rs1016.md","tests/projects/dw.tools.math.temporal.statistics.tests/M14IndependentIrregularSeriesTests.cs","tests/projects/dw.tools.math.temporal.statistics.tests/M14WindowedSeriesTests.cs","tests/projects/dw.tools.math.temporal.zones.tests/M14IndependentCalendarWindowTests.cs",".aura/workflow/reports/RS1015/attempt-001.json",".workflow/runs/RS1015/preparation-proof.json"}).Distinct(StringComparer.Ordinal).ToArray());
 chunk["commands"]=p.Json.StringArray(chunk["commands"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new[]{"dotnet test tests/projects/dw.tools.math.temporal.zones.tests/dw.tools.math.temporal.zones.tests.csproj --configuration Release --filter \"FullyQualifiedName~M14IndependentCalendarWindowTests\" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror"}).Distinct(StringComparer.Ordinal).ToArray());
 chunk["readiness"]="RED active: exact timestamp, irregular window and calendar reference suites reused; point resampling, distance and seasonal contracts remain open.";
 chunk["refinement"]=(string?)chunk["refinement"]+" RS1015 passed 600 focused tests; RS1016 activates RED and reuses independent calendar and irregular window references without production changes.";
 root["plan_version"]="0.1.683";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01","done");
p.ProjectPlan.RequireNodeState("M17-W02","in-progress");
p.ProjectPlan.RequireNodeState("M17-W02-C01","done");
p.ProjectPlan.RequireNodeState("M14-W02-C03","done");
foreach(var id in new[]{"M17-W02-C02","M17-W02-C02-T1","M17-W02-C02-T1-R"})p.ProjectPlan.TransitionNode(id,"ready","in-progress");
foreach(var id in new[]{"M17-W02-C02","M17-W02-C02-T1","M17-W02-C02-T1-R"})p.ProjectPlan.RequireNodeState(id,"in-progress");
foreach(var id in new[]{"M17-W02-C02-T1-G","M17-W02-C02-T1-V","M17-W02-C03"})p.ProjectPlan.RequireNodeState(id,"not-ready");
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
