using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS471",1,"test: verify retained compatibility artifact identities","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1-G","done");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1-V","in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.234"),JsonValue.Create("0.1.235"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-exact-replay-verification-rs472.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/VerifyM12RetainedCompatibility.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03")!;
    const string addition="docs/planning/decisions/m12-exact-replay-verification-rs472.md";
    const string command="dotnet run --file docs/engineering/VerifyM12RetainedCompatibility.cs -- --check-exact-replay";
    const string readiness="GREEN done; Verification in progress. RS471 verified retained artifacts. RS472 targets independent rational and IR reference fingerprints and bounded replay evidence. Numerical budgets, aliases and Discovery verification remain pending. No publication.";
    const string refinement="RS471 verified 16 retained artifact identities and 329 recorded passing outcomes. RS472 recomputes the eight-case rational fingerprint and ten IR digests and reconciles three recorded replay keys and independently derived speed values.";
    var paths=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if((string?)doc["plan_version"]=="0.1.234")
    {
        if(paths.Contains(addition,StringComparer.Ordinal) || commands.Contains(command,StringComparer.Ordinal))
            throw new InvalidOperationException("RS472 canonical baseline mismatch.");
        chunk["files"]=p.Json.StringArray(paths.Append(addition).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Append(command).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.235";
    }
    else if((string?)doc["plan_version"]!="0.1.235" || paths.Count(x=>x==addition)!=1 ||
        commands.Count(x=>x==command)!=1 || (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS472 canonical target mismatch.");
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
return p.Complete();
