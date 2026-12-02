using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS561",1,"chore: ready Native AOT and trimming RED","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12-W02","in-progress");
p.ProjectPlan.RequireNodeState("M12-W02-C03","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.284"),JsonValue.Create("0.1.285"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12AotIrConsumer.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/fixtures/M12AotIrConsumer.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-aot-ir-red-baseline-rs562.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C04")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var red=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C04-T1-R")!;
    string[] additions=["docs/planning/decisions/m12-aot-ir-red-baseline-rs562.md","docs/engineering/fixtures/M12AotIrConsumer.cs","docs/engineering/ProbeM12AotIrConsumer.cs"];
    const string command="dotnet run --file docs/engineering/ProbeM12AotIrConsumer.cs -- --check";
    const string readiness="C04 RED in progress. RS562 observes the actual host toolchain and a bounded Quantities/IR source consumer in managed, trimmed and Native AOT modes. Independent evidence review and further Codecs/random coverage remain separate.";
    const string refinement="Reuse five historical canonical byte/hash goldens and one typed refusal with exact rational normalization. Require managed success, retain distinct restore, publish and execution failures for trimmed and Native AOT modes, pin command logs and output identities, and maintain locked audited restore. No production annotations, timing, cross-platform or package-wide compatibility claim.";
    var target=(string?)doc["plan_version"]=="0.1.285";
    if(!target && (string?)doc["plan_version"]!="0.1.284")throw new InvalidOperationException("RS562 version.");
    foreach(var node in new[]{chunk,task,red})
    {
        if((string?)node["status"]!=(target?"in_progress":"planned") || node["evidence"]!.AsArray().Count!=0)
            throw new InvalidOperationException("RS562 lifecycle.");
        if(!target)node["status"]="in_progress";
    }
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(additions.Any(x=>files.Contains(x,StringComparer.Ordinal)) || commands.Length!=0)
            throw new InvalidOperationException("RS562 baseline files.");
        chunk["files"]=p.Json.StringArray(files.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(new[]{command});
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.285";
    }
    else if(additions.Any(x=>files.Count(y=>y==x)!=1) || commands.Length!=1 || commands[0]!=command ||
        (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS562 target mismatch.");
});
using(var process=new Process{StartInfo=new ProcessStartInfo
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
p.ProjectPlan.TransitionNode("M12-W02-C04","ready","in-progress");
p.ProjectPlan.TransitionNode("M12-W02-C04-T1","ready","in-progress");
p.ProjectPlan.TransitionNode("M12-W02-C04-T1-R","ready","in-progress");
return p.Complete();
