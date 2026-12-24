using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS795",1,"docs: close bounded temporal decision and ready core RED","0.1.82",0,0,0,true);
p.Require.JsonValueEquals(".workflow/runs/RS795/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".aura/workflow/reports/RS795/attempt-001.json","/progress/completions/0/id",JsonValue.Create("M14-W01-C01"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS795/attempt-001.json","/progress/completions/0/afterState",JsonValue.Create("done"));
p.Workflow.RequirePriorSuccess("RS811",1,"docs: close bounded temporal VERIFY and ready representation RED","0.1.82",0,0,0,true);
p.Require.JsonValueEquals(".workflow/runs/RS811/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".aura/workflow/reports/RS811/attempt-001.json","/progress/completions/0/id",JsonValue.Create("M14-W01-C02"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS811/attempt-001.json","/progress/completions/0/afterState",JsonValue.Create("done"));
p.Workflow.RequirePriorSuccess("RS835",1,"docs: close bounded representation VERIFY and ready zone RED","0.1.82",0,0,0,true);
p.Require.JsonValueEquals(".workflow/runs/RS835/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".aura/workflow/reports/RS835/attempt-001.json","/progress/completions/0/id",JsonValue.Create("M14-W01-C03"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS835/attempt-001.json","/progress/completions/0/afterState",JsonValue.Create("done"));
p.Workflow.RequirePriorSuccess("RS863",1,"docs: close bounded versioned zone VERIFY and C04 phase","0.1.82",0,0,0,true);
p.Require.JsonValueEquals(".workflow/runs/RS863/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".aura/workflow/reports/RS863/attempt-001.json","/progress/completions/0/id",JsonValue.Create("M14-W01-C04"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS863/attempt-001.json","/progress/completions/0/afterState",JsonValue.Create("done"));
p.Require.JsonValueEquals(".workflow/runs/RS863/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.530"),JsonValue.Create("0.1.531"));
foreach(var path in new string[]{"docs/planning/decisions/m14-temporal-foundations-work-package-closure-rs864.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
string[] evidence=new string[]{".aura/workflow/reports/RS795/attempt-001.json",".aura/workflow/reports/RS811/attempt-001.json",".aura/workflow/reports/RS835/attempt-001.json",".aura/workflow/reports/RS863/attempt-001.json",".workflow/runs/RS795/preparation-proof.json",".workflow/runs/RS811/preparation-proof.json",".workflow/runs/RS835/preparation-proof.json",".workflow/runs/RS863/preparation-proof.json","docs/planning/decisions/m14-temporal-decision-closure-and-core-red-readiness-rs795.md","docs/planning/decisions/m14-temporal-core-verify-closure-and-representation-red-readiness-rs811.md","docs/planning/decisions/m14-representation-verify-closure-and-zone-red-readiness-rs835.md","docs/planning/decisions/m14-versioned-zone-verify-closure-rs863.md","docs/planning/decisions/m14-temporal-foundations-work-package-closure-rs864.md"};
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.531";
    if(!target&&(string?)root["plan_version"]!="0.1.530")throw new InvalidOperationException("RS864 version.");
    var current=Find(root,"work_packages","M14-W01");
    var next=Find(root,"work_packages","M14-W02");
    if((string?)current["status"]!=(target?"done":"in_progress")||
       !Strings(current,"evidence").SequenceEqual(target?evidence:Array.Empty<string>(),StringComparer.Ordinal)||
       (string?)next["status"]!="planned"||Strings(next,"evidence").Length!=0||
       new string[]{"M14-W01-C01","M14-W01-C02","M14-W01-C03","M14-W01-C04"}.Any(id=>(string?)Find(root,"chunks",id)["status"]!="done")||
       new string[]{"M14-W02-C01","M14-W02-C02","M14-W02-C03","M14-W02-C04"}.Any(id=>(string?)Find(root,"chunks",id)["status"]!="planned"))
        throw new InvalidOperationException("RS864 canonical baseline or target mismatch.");
    if(!target)
    {
        current["status"]="done";current["evidence"]=p.Json.StringArray(evidence);
        root["plan_version"]="0.1.531";
    }
});
p.ProjectPlan.ConvergeNodeToDone("M14-W01");
foreach(var id in new string[]{"M12","M14-W01","M14-W01-C01","M14-W01-C02","M14-W01-C03","M14-W01-C04","M16-W02-C03"})p.ProjectPlan.RequireNodeState(id,"done");
foreach(var id in new string[]{"M13","M13-W01-C03","M15","M15-W01-C05","M16","M16-W02"})p.ProjectPlan.RequireNodeState(id,"blocked");
foreach(var id in new string[]{"M13-W02-C05","M15-W01-C04","M16-W02-C04","M14-W02","M14-W02-C01","M14-W02-C01-T1","M14-W02-C01-T1-R","M17","M20"})p.ProjectPlan.RequireNodeState(id,"not-ready");
p.ProjectPlan.RequireNodeState("M14","in-progress");

using(var renderer=new Process{StartInfo=new ProcessStartInfo
{
    FileName="dotnet",WorkingDirectory=p.RepositoryRoot,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true
}})
{
    foreach(var arg in new[]{"run","--file","docs/planning/ValidatePlan.cs","--","--write"})renderer.StartInfo.ArgumentList.Add(arg);
    if(!renderer.Start())throw new InvalidOperationException("Renderer unavailable.");
    var stdout=renderer.StandardOutput.ReadToEndAsync();var stderr=renderer.StandardError.ReadToEndAsync();
    if(!renderer.WaitForExit(240000)){renderer.Kill(entireProcessTree:true);throw new TimeoutException("Renderer timed out.");}
    var output=stdout.GetAwaiter().GetResult()+"\n"+stderr.GetAwaiter().GetResult();
    Console.WriteLine(output);
    if(renderer.ExitCode!=0)throw new InvalidOperationException("Renderer failed: "+output);
}
return p.Complete();
