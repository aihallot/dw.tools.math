using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS580",1,"chore: reconcile C04 and close modernization work package","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M10","done");
p.ProjectPlan.RequireNodeState("M11","done");
p.ProjectPlan.RequireNodeState("M12-W01","done");
p.ProjectPlan.RequireNodeState("M12-W02","done");
p.ProjectPlan.RequireNodeState("M12-W01-C01","done");
p.ProjectPlan.RequireNodeState("M12-W01-C02","done");
p.ProjectPlan.RequireNodeState("M12-W01-C03","done");
p.ProjectPlan.RequireNodeState("M12-W02-C01","done");
p.ProjectPlan.RequireNodeState("M12-W02-C02","done");
p.ProjectPlan.RequireNodeState("M12-W02-C03","done");
p.ProjectPlan.RequireNodeState("M12-W02-C04","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.291"),JsonValue.Create("0.1.292"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-milestone-closure-rs581.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    JsonNode Find(string key,string id)=>doc[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
    var wp=Find("work_packages","M12-W02");
    var release=Find("releases","M12");
    var chunk=Find("chunks","M12-W02-C04");
    const string receipt=".aura/workflow/reports/RS580/attempt-001.json";
    const string addition="docs/planning/decisions/m12-milestone-closure-rs581.md";
    const string readiness="RS580 durably completed native M12-W02; canonical work package completion is reconciled. RS581 targets native G-M12 milestone closure from both work package receipts and all seven qualified phases. Canonical release reconciliation follows durable delivery.";
    var target=(string?)doc["plan_version"]=="0.1.292";
    if(!target&&(string?)doc["plan_version"]!="0.1.291")throw new InvalidOperationException("RS581 version.");
    var evidence=wp["evidence"]!.AsArray();
    if((string?)release["status"]!="in_progress" || (string?)release["gate"]!="G-M12" ||
        (string?)wp["status"]!=(target?"done":"in_progress") ||
        (target?evidence.Count!=1 || (string?)evidence[0]!=receipt:evidence.Count!=0) ||
        (string?)Find("work_packages","M12-W01")["status"]!="done" ||
        release["required_chunks"]!.AsArray().Any(id=>(string?)Find("chunks",(string)id!)["status"]!="done"))
        throw new InvalidOperationException("RS581 canonical gate baseline.");
    var paths=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(paths.Contains(addition,StringComparer.Ordinal))throw new InvalidOperationException("RS581 baseline path.");
        wp["status"]="done";
        wp["evidence"]=p.Json.StringArray(new[]{receipt});
        chunk["files"]=p.Json.StringArray(paths.Append(addition).ToArray());
        chunk["readiness"]=readiness;
        doc["plan_version"]="0.1.292";
    }
    else if(paths.Count(x=>x==addition)!=1 || (string?)chunk["readiness"]!=readiness)
        throw new InvalidOperationException("RS581 canonical target mismatch.");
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
p.ProjectPlan.ConvergeNodeToDone("M12");
return p.Complete();
