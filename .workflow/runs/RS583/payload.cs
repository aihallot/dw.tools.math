using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS582",1,"chore: reconcile M12 and ready Discovery authority question","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12","done");
p.ProjectPlan.RequireNodeState("M13-W01-C01-T1-B","not-ready");
p.ProjectPlan.RequireNodeState("M13-W01-C01-T1-C","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.293"),JsonValue.Create("0.1.294"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m13-discovery-authority-question-rs583.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var release=doc["releases"]!.AsArray().Single(x=>(string?)x?["id"]=="M13")!;
    var work=doc["work_packages"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01")!;
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C01")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var question=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C01-T1-A")!;
    const string addition="docs/planning/decisions/m13-discovery-authority-question-rs583.md";
    const string command="dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-discovery-authority-question";
    const string readiness="RS582 delivered native M13 Question readiness and canonical M12 completion. RS583 activates the M13/W01/C01 Question scope and records the finite inventory question and authority boundaries. Observation and Decision remain not-ready.";
    const string refinement="Compare pinned M8 sources, protocol schema and conformance fixtures, four capability and CLR fingerprint identities, historical portable bundle/package identities and current owning dw.discovery/AURA contract evidence. Evaluate reuse unchanged, a compatible adapter, or a separately owned upstream proposal; no silent upgrade or sibling mutation. Use source and metadata-only observation, independent identity and refusal checks, and explicit unknown dispositions. Complete safe API introspection remains C02.";
    var target=(string?)doc["plan_version"]=="0.1.294";
    if(!target&&(string?)doc["plan_version"]!="0.1.293")throw new InvalidOperationException("RS583 version.");
    foreach(var node in new[]{release,work,chunk,task,question})
    {
        if((string?)node["status"]!=(target?"in_progress":"planned"))throw new InvalidOperationException("RS583 lifecycle baseline.");
        if(!target)node["status"]="in_progress";
    }
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(files.Contains(addition,StringComparer.Ordinal)||commands.Contains(command,StringComparer.Ordinal))throw new InvalidOperationException("RS583 baseline paths.");
        chunk["files"]=p.Json.StringArray(files.Append(addition).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Append(command).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.294";
    }
    else if(files.Count(x=>x==addition)!=1 || commands.Count(x=>x==command)!=1 || (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS583 canonical target mismatch.");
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
p.ProjectPlan.TransitionNode("M13","ready","in-progress");
p.ProjectPlan.TransitionNode("M13-W01","ready","in-progress");
p.ProjectPlan.TransitionNode("M13-W01-C01","ready","in-progress");
p.ProjectPlan.TransitionNode("M13-W01-C01-T1","ready","in-progress");
p.ProjectPlan.TransitionNode("M13-W01-C01-T1-A","ready","in-progress");
return p.Complete();
