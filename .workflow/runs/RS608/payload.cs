using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS607",1,"docs: close bounded Math inventory GREEN and ready VERIFY","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M13-W01-C01","done");
p.ProjectPlan.RequireNodeState("M13-W01-C02","in-progress");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1","in-progress");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1-R","done");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1-G","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.305"),JsonValue.Create("0.1.306"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m13-api-inventory-verification-activation-rs608.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Json.EditObject("docs/planning/backlog.json",doc=>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var green=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02-T1-G")!;
    var verify=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02-T1-V")!;
    bool target=(string?)doc["plan_version"]=="0.1.306";
    if(!target&&(string?)doc["plan_version"]!="0.1.305")throw new InvalidOperationException("RS608 version.");
    const string receipt=".aura/workflow/reports/RS607/attempt-001.json";
    var evidence=green["evidence"]!.AsArray();
    if((string?)chunk["status"]!="in_progress"||(string?)task["status"]!="in_progress"||
        (string?)green["status"]!=(target?"done":"in_progress")||
        (target?evidence.Count!=1||(string?)evidence[0]!=receipt:evidence.Count!=0)||
        (string?)verify["status"]!=(target?"in_progress":"planned")||verify["evidence"]!.AsArray().Count!=0)
        throw new InvalidOperationException("RS608 canonical lifecycle.");
    var additions=new[]{"docs/planning/decisions/m13-api-inventory-verification-activation-rs608.md",".aura/workflow/reports/RS607/attempt-001.json"};
    var commands=new[]{"dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-api-inventory-verification-activation","dotnet run --file docs/discovery/qualification/VerifyM13DiscoveryAuthority.cs -- --check"};
    const string readiness="RED and GREEN done; VERIFY in progress. RS608 reconciles delivered RS607 and targets final bounded C02 acceptance using the existing independent current projection and selected-binding verifiers, retained fixture and owner evidence, and frozen Discovery authority. C02 completion awaits durable verification; no semantic/runtime admission.";
    const string refinement="Preserve the unchanged C02 deliverable and classification acceptance, exact shared package-only reader, bounded build-time aggregate, all RS438–RS607 evidence and separate physical identities. VERIFY must account for the two visibility policies, selected declaration roster, event/accessor, generic, nested, inheritance/override/interface, forwarder, signature, default and nullable fixture categories, refusal and drift controls, fresh production roster and all 2,332 explicit gap/no-source witnesses. Preserve four historical IDs/fingerprints and Encode node/root drift; no typed DTO or new capability admission, IsComplete=false, semanticUseAuthorized=false, runtimeAdmission=false. C03 owns explicit opt-in semantic registry, C04 owns independent typed DTO and invocation qualification. No production dependency, competing parser, sibling mutation or publication.";
    var oldFiles=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var oldCommands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(additions.Any(x=>oldFiles.Contains(x,StringComparer.Ordinal))||commands.Any(x=>oldCommands.Contains(x,StringComparer.Ordinal)))
            throw new InvalidOperationException("RS608 duplicate material.");
        green["status"]="done";green["evidence"]=p.Json.StringArray(new[]{receipt});
        verify["status"]="in_progress";
        chunk["files"]=p.Json.StringArray(oldFiles.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(oldCommands.Concat(commands).ToArray());
        chunk["readiness"]=readiness;chunk["refinement"]=refinement;doc["plan_version"]="0.1.306";
    }
    else if(additions.Any(x=>oldFiles.Count(y=>y==x)!=1)||commands.Any(x=>oldCommands.Count(y=>y==x)!=1)||
        (string?)chunk["readiness"]!=readiness||(string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS608 target mismatch.");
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
p.ProjectPlan.TransitionNode("M13-W01-C02-T1-V","ready","in-progress");
return p.Complete();
