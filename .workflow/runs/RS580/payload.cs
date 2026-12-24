using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS579",1,"chore: close bounded modernized baseline verification","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12-W02-C01","done");
p.ProjectPlan.RequireNodeState("M12-W02-C02","done");
p.ProjectPlan.RequireNodeState("M12-W02-C03","done");
p.ProjectPlan.RequireNodeState("M12-W02-C04","done");
p.ProjectPlan.RequireNodeState("M12-W02-C04-T1","done");
p.ProjectPlan.RequireNodeState("M12-W02-C04-T1-R","done");
p.ProjectPlan.RequireNodeState("M12-W02-C04-T1-G","done");
p.ProjectPlan.RequireNodeState("M12-W02-C04-T1-V","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.290"),JsonValue.Create("0.1.291"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-modernization-work-package-closure-rs580.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C04")!;
    var task=chunk["tasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C04-T1")!;
    var verification=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C04-T1-V")!;
    const string receipt=".aura/workflow/reports/RS579/attempt-001.json";
    const string addition="docs/planning/decisions/m12-modernization-work-package-closure-rs580.md";
    const string readiness="RS579 durably completed native C04; canonical C04 lifecycle is reconciled. RS580 targets native M12-W02 closure from all four phase receipts. Canonical work package reconciliation follows durable delivery; M12 milestone gate remains separate.";
    const string refinement="Preserve the measured and bounded modernization acceptance from RS493, RS528, RS560 and RS579, including five admitted improvements, retained evidence limitations, rejected and deferred candidates, scoped API/Discovery parity and selected source-consumer AOT/trimming. No publication, complete API/ABI coverage or broader compatibility guarantee.";
    var target=(string?)doc["plan_version"]=="0.1.291";
    if(!target && (string?)doc["plan_version"]!="0.1.290")throw new InvalidOperationException("RS580 version.");
    foreach(var node in new[]{chunk,task,verification})
    {
        var evidence=node["evidence"]!.AsArray();
        if((string?)node["status"]!=(target?"done":"in_progress") ||
            (target?evidence.Count!=1 || (string?)evidence[0]!=receipt:evidence.Count!=0))
            throw new InvalidOperationException("RS580 lifecycle reconciliation.");
        if(!target)
        {
            node["status"]="done";
            node["evidence"]=p.Json.StringArray(new[]{receipt});
        }
    }
    var paths=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(paths.Contains(addition,StringComparer.Ordinal))throw new InvalidOperationException("RS580 baseline path.");
        chunk["files"]=p.Json.StringArray(paths.Append(addition).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.291";
    }
    else if(paths.Count(x=>x==addition)!=1 || (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS580 canonical target mismatch.");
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
p.ProjectPlan.ConvergeNodeToDone("M12-W02");
return p.Complete();
