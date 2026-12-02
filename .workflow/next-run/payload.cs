using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS584",1,"docs: pin Discovery observation protocol and close question","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M13-W01-C01-T1-A","done");
p.ProjectPlan.RequireNodeState("M13-W01-C01-T1-C","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.295"),JsonValue.Create("0.1.296"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m13-discovery-observation-activation-rs585.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C01")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var question=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C01-T1-A")!;
    var observation=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C01-T1-B")!;
    const string receipt=".aura/workflow/reports/RS584/attempt-001.json";
    const string addition="docs/planning/decisions/m13-discovery-observation-activation-rs585.md";
    const string command="dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-discovery-observation-activation";
    const string readiness="RS584 durably completed native Question and readied Observation. RS585 reconciles Question and activates Observation using the pinned finite protocol. Decision remains not-ready; current upstream authority and compatibility remain to be observed.";
    var target=(string?)doc["plan_version"]=="0.1.296";
    if(!target&&(string?)doc["plan_version"]!="0.1.295")throw new InvalidOperationException("RS585 version.");
    var evidence=question["evidence"]!.AsArray();
    if((string?)question["status"]!=(target?"done":"in_progress") ||
        (target?evidence.Count!=1 || (string?)evidence[0]!=receipt:evidence.Count!=0) ||
        (string?)observation["status"]!=(target?"in_progress":"planned"))
        throw new InvalidOperationException("RS585 lifecycle baseline.");
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(files.Contains(addition,StringComparer.Ordinal)||commands.Contains(command,StringComparer.Ordinal))throw new InvalidOperationException("RS585 baseline paths.");
        question["status"]="done";
        question["evidence"]=p.Json.StringArray(new[]{receipt});
        observation["status"]="in_progress";
        chunk["files"]=p.Json.StringArray(files.Append(addition).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Append(command).ToArray());
        chunk["readiness"]=readiness;
        doc["plan_version"]="0.1.296";
    }
    else if(files.Count(x=>x==addition)!=1 || commands.Count(x=>x==command)!=1 || (string?)chunk["readiness"]!=readiness)
        throw new InvalidOperationException("RS585 canonical target mismatch.");
});
using (var process=new Process{StartInfo=new ProcessStartInfo
{
    FileName="dotnet",WorkingDirectory=p.RepositoryRoot,UseShellExecute=false,
    RedirectStandardOutput=true,RedirectStandardError=true
}})
{
    foreach(var arg in new[]{"run","--file","docs/planning/ValidatePlan.cs","--","--write"}) process.StartInfo.ArgumentList.Add(arg);
    if(!process.Start()) throw new InvalidOperationException("Renderer unavailable.");
    var stdout=process.StandardOutput.ReadToEndAsync();
    var stderr=process.StandardError.ReadToEndAsync();
    if(!process.WaitForExit(240000)){process.Kill(entireProcessTree:true);throw new TimeoutException("Renderer timed out.");}
    var output=stdout.GetAwaiter().GetResult()+"\n"+stderr.GetAwaiter().GetResult();
    Console.WriteLine(output);
    if(process.ExitCode!=0) throw new InvalidOperationException("Renderer failed: "+output);
}
p.ProjectPlan.TransitionNode("M13-W01-C01-T1-B","ready","in-progress");
return p.Complete();
