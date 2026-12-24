using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS576",1,"chore: close modernized baseline GREEN and ready verification","0.1.82",priorInvocationFailureCount:0,preparationFailureCount:0,allocatedAttemptFailureCount:0,firstPassSucceeded:true,expectedCorrectionMode:false,expectedCorrectionSourceAttempt:null);
p.ProjectPlan.RequireNodeState("M12-W02-C04","in-progress");
p.ProjectPlan.RequireNodeState("M12-W02-C04-T1","in-progress");
p.ProjectPlan.RequireNodeState("M12-W02-C04-T1-R","done");
p.ProjectPlan.RequireNodeState("M12-W02-C04-T1-G","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.288"),JsonValue.Create("0.1.289"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-aot-modernized-verification-activation-rs577.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C04")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var green=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C04-T1-G")!;
    var verify=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C04-T1-V")!;
    string[] additions=["docs/planning/decisions/m12-aot-modernized-verification-activation-rs577.md"];
    const string receipt=".aura/workflow/reports/RS576/attempt-001.json";
    const string command="dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m12-aot-modernized-verification-activation";
    const string readiness="RED and GREEN done; Verification in progress. RS577 reconciles delivered GREEN closure. Independent final acceptance and retained baseline evidence review remain pending.";
    const string refinement="Preserve the bounded AOT/trimming disposition, modernized net11 regression, selected historical performance comparisons, diagnostic package identities and scoped API/Discovery parity. Independently verify the retained final regression and acceptance evidence without rebuilding or replaying qualified experiments. No publication or broader compatibility claim.";
    var target=(string?)doc["plan_version"]=="0.1.289";
    if(!target && (string?)doc["plan_version"]!="0.1.288")throw new InvalidOperationException("RS577 version.");
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    var evidence=green["evidence"]!.AsArray();
    if((string?)green["status"]!=(target?"done":"in_progress") ||
        (target?evidence.Count!=1 || (string?)evidence[0]!=receipt:evidence.Count!=0) ||
        (string?)verify["status"]!=(target?"in_progress":"planned") || verify["evidence"]!.AsArray().Count!=0)
        throw new InvalidOperationException("RS577 lifecycle.");
    if(!target)
    {
        if(additions.Any(x=>files.Contains(x,StringComparer.Ordinal)) || commands.Contains(command,StringComparer.Ordinal))
            throw new InvalidOperationException("RS577 baseline references.");
        green["status"]="done";
        green["evidence"]=p.Json.StringArray(new[]{receipt});
        verify["status"]="in_progress";
        chunk["files"]=p.Json.StringArray(files.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Append(command).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.289";
    }
    else if(additions.Any(x=>files.Count(y=>y==x)!=1) || commands.Count(x=>x==command)!=1 ||
        (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS577 target mismatch.");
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
p.ProjectPlan.TransitionNode("M12-W02-C04-T1-V","ready","in-progress");
return p.Complete();
