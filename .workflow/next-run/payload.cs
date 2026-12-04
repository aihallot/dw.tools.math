using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS606",1,"test: verify current Math inventory and semantic restrictions","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M13-W01-C01","done");
p.ProjectPlan.RequireNodeState("M13-W01-C02","in-progress");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1","in-progress");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1-R","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.304"),JsonValue.Create("0.1.305"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/m13-metadata-green-qualified-rs607.json"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m13-api-inventory-green-closure-rs607.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Json.EditObject("docs/planning/backlog.json",doc=>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var green=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02-T1-G")!;
    var verify=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02-T1-V")!;
    bool target=(string?)doc["plan_version"]=="0.1.305";
    if(!target&&(string?)doc["plan_version"]!="0.1.304")throw new InvalidOperationException("RS607 version.");
    if((string?)chunk["status"]!="in_progress"||(string?)task["status"]!="in_progress"||
        (string?)green["status"]!="in_progress"||(string?)verify["status"]!="planned"||green["evidence"]!.AsArray().Count!=0)
        throw new InvalidOperationException("RS607 canonical baseline.");
    var additions=new[]{".aura/workflow/reports/RS601/attempt-001.json",".aura/workflow/reports/RS602/attempt-001.json",".aura/workflow/reports/RS603/attempt-001.json",".aura/workflow/reports/RS604/attempt-001.json",".aura/workflow/reports/RS605/attempt-001.json",".aura/workflow/reports/RS606/attempt-001.json","docs/engineering/fixtures/M13FixtureInventoryProjection.cs","docs/planning/decisions/m13-api-inventory-retained-verification-rs602.md","docs/planning/decisions/m13-api-inventory-fixture-qualification-rs603.md","docs/planning/decisions/m13-api-inventory-current-roster-rs604.md","docs/planning/decisions/m13-api-inventory-current-projection-rs605.md","docs/planning/decisions/m13-api-inventory-current-verification-rs606.md","docs/engineering/m13-metadata-green-qualified-rs607.json","docs/planning/decisions/m13-api-inventory-green-closure-rs607.md"};
    var commands=new[]{"dotnet run --file docs/engineering/VerifyM12RetainedDeclarationEvidence.cs -- --m13-retained-projection","dotnet run --file docs/engineering/ProbeM12NuGetMetadataProvider.cs -- --m13-green-fixture-accounting","dotnet run --file docs/engineering/ProbeM12NuGetMetadataProvider.cs -- --m13-green-fixture-signatures","dotnet run --file docs/engineering/ProbeM12PinnedAssemblies.cs -- --m13-current-green","dotnet run --file docs/engineering/ProbeM12NuGetMetadataProvider.cs -- --m13-current-green-projection","dotnet run --file docs/engineering/VerifyM12RetainedDeclarationEvidence.cs -- --m13-current-projection-verification","dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-api-inventory-green-closure"};
    const string readiness="RS601–RS606 durably qualify the reusable bounded inventory projection, both fixture scopes, refreshed current production roster and independent current and historical accounting verification with five explicit restrictions. RS607 targets native GREEN completion and VERIFY readiness; canonical lifecycle reconciliation follows durable delivery. Full C02 acceptance, semantic/runtime and downstream admission remain pending.";
    const string refinement="Preserve full C02 acceptance and historical RS438–RS443/RS590–RS606 evidence. Retain the exact shared package-only reader and Math-owned bounded aggregate with deterministic order and full selected declaration and physical-row accounting; current source/binary/dependency witnesses and both fixture scopes are independently qualified. The 2,332 gap/no-source witnesses across 18 groups and five explicit semantic restrictions remain unknown or unsupported for relevant use; IsComplete=false, no automatic capability exposure or typed schema/runtime admission. VERIFY must independently establish the full stated classification acceptance and preserve the four frozen historical IDs/fingerprints, Encode node/root drift, and C03/C04 semantic/DTO boundaries. No competing parser, production dependency, sibling writes or package publication.";
    var oldFiles=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var oldCommands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(additions.Any(x=>oldFiles.Contains(x,StringComparer.Ordinal))||commands.Any(x=>oldCommands.Contains(x,StringComparer.Ordinal)))
            throw new InvalidOperationException("RS607 duplicate material.");
        chunk["files"]=p.Json.StringArray(oldFiles.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(oldCommands.Concat(commands).ToArray());
        chunk["readiness"]=readiness;chunk["refinement"]=refinement;doc["plan_version"]="0.1.305";
    }
    else if(additions.Any(x=>oldFiles.Count(y=>y==x)!=1)||commands.Any(x=>oldCommands.Count(y=>y==x)!=1)||
        (string?)chunk["readiness"]!=readiness||(string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS607 target mismatch.");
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
p.ProjectPlan.ConvergeNodeToDone("M13-W01-C02-T1-G");
p.ProjectPlan.TransitionNode("M13-W01-C02-T1-V","not-ready","ready");
return p.Complete();
