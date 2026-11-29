using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS476",1,"chore: close M12 engineering baseline","0.1.82",1,1,0,false);
p.ProjectPlan.RequireNodeState("M12-W01","done");
p.ProjectPlan.RequireNodeState("M12-W01-C03","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.239"),JsonValue.Create("0.1.240"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-modernization-red-readiness-rs477.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var work=doc["work_packages"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01")!;
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C01")!;
    const string receipt=".aura/workflow/reports/RS476/attempt-001.json";
    const string addition="docs/planning/decisions/m12-modernization-red-readiness-rs477.md";
    const string readiness="M12-W01 has durable closure. RS477 targets native W02 and C01 RED readiness; canonical W02 lifecycle remains planned until reconciled. Begin with a bounded read-only exact rational and parsing baseline; no production delta is yet admitted.";
    const string refinement="Reuse the integrated RS343 span parsing delta rather than reintroducing it. Inspect ExactRational arithmetic, comparison and invariant parsing, and ExactRationalBudget raw-intermediate rules; measure current net11 allocation and timing on fixed small and long operands with independent exact and refusal oracles before selecting a change.";
    var target=(string?)doc["plan_version"]=="0.1.240";
    if(!target && (string?)doc["plan_version"]!="0.1.239")throw new InvalidOperationException("RS477 version.");
    var evidence=work["evidence"]!.AsArray();
    if((string?)work["status"]!=(target?"done":"in_progress") ||
       (target?evidence.Count!=1 || (string?)evidence[0]!=receipt:evidence.Count!=0) ||
       (string?)chunk["status"]!="planned")throw new InvalidOperationException("RS477 lifecycle baseline.");
    var paths=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(paths.Length!=0)throw new InvalidOperationException("RS477 baseline paths.");
        work["status"]="done";
        work["evidence"]=p.Json.StringArray(new[]{receipt});
        chunk["files"]=p.Json.StringArray(new[]{addition});
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.240";
    }
    else if(paths.Length!=1 || paths[0]!=addition || (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS477 canonical target mismatch.");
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
p.ProjectPlan.TransitionNode("M12-W02","not-ready","ready");
p.ProjectPlan.TransitionNode("M12-W02-C01","not-ready","ready");
p.ProjectPlan.TransitionNode("M12-W02-C01-T1","not-ready","ready");
p.ProjectPlan.TransitionNode("M12-W02-C01-T1-R","not-ready","ready");
return p.Complete();
