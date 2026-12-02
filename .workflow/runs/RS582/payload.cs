using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS581",1,"chore: close bounded M12 modernization milestone","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12","done");
p.ProjectPlan.RequireNodeState("M12-W01","done");
p.ProjectPlan.RequireNodeState("M12-W02","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.292"),JsonValue.Create("0.1.293"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m13-discovery-authority-readiness-rs582.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var release=doc["releases"]!.AsArray().Single(x=>(string?)x?["id"]=="M12")!;
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C01")!;
    const string receipt=".aura/workflow/reports/RS581/attempt-001.json";
    const string addition="docs/planning/decisions/m13-discovery-authority-readiness-rs582.md";
    const string readiness="M12 is durably closed by RS581. RS582 reconciles canonical M12 and targets native M13/W01/C01 Question readiness; canonical M13 remains planned until delivered readiness is reconciled. Begin with a bounded inventory and protocol authority question, not a generator rewrite or new capability admission.";
    const string refinement="Reuse the M8 source-qualified generator, manifest, selected CLR bindings, catalog, portable exporter and existing C# validators. Pin the Decision-derived dw.discovery/1.0.0-draft.1 schema 2 and thirteen conformance fixtures, four admitted IDs and historical bundles. Compare current owning dw.discovery/AURA contract evidence by pinned repository revisions; record unresolved facts and request owner alignment without sibling mutations or inferred adoption. Complete safe API introspection remains C02, with no arbitrary execution, automatic exposure or BrokerReady escalation.";
    var target=(string?)doc["plan_version"]=="0.1.293";
    if(!target&&(string?)doc["plan_version"]!="0.1.292")throw new InvalidOperationException("RS582 version.");
    var evidence=release["evidence"]!.AsArray();
    if((string?)release["status"]!=(target?"done":"in_progress") ||
        (target?evidence.Count!=1 || (string?)evidence[0]!=receipt:evidence.Count!=0) ||
        (string?)chunk["status"]!="planned")throw new InvalidOperationException("RS582 lifecycle baseline.");
    var paths=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(paths.Length!=0)throw new InvalidOperationException("RS582 baseline paths.");
        release["status"]="done";
        release["evidence"]=p.Json.StringArray(new[]{receipt});
        chunk["files"]=p.Json.StringArray(new[]{addition});
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.293";
    }
    else if(paths.Length!=1 || paths[0]!=addition || (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS582 canonical target mismatch.");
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
p.ProjectPlan.TransitionNode("M13","not-ready","ready");
p.ProjectPlan.TransitionNode("M13-W01","not-ready","ready");
p.ProjectPlan.TransitionNode("M13-W01-C01","not-ready","ready");
p.ProjectPlan.TransitionNode("M13-W01-C01-T1","not-ready","ready");
p.ProjectPlan.TransitionNode("M13-W01-C01-T1-A","not-ready","ready");
return p.Complete();
