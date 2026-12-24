using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS599",1,"test: observe selected Discovery binding metadata impact","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M13-W01-C01","done");
p.ProjectPlan.RequireNodeState("M13-W01-C02","in-progress");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1","in-progress");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1-R","done");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1-V","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.302"),JsonValue.Create("0.1.303"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/coordination/requests/README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/m13-metadata-green-frontier-rs600.json"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m13-api-introspection-green-readiness-rs600.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Json.EditObject("docs/planning/backlog.json",doc=>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var red=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02-T1-R")!;
    var green=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02-T1-G")!;
    var verify=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02-T1-V")!;
    if((string?)chunk["status"]!="in_progress"||(string?)task["status"]!="in_progress"||(string?)red["status"]!="done"||
        (string?)green["status"]!="planned"||(string?)verify["status"]!="planned")throw new InvalidOperationException("RS600 lifecycle baseline.");
    string[] additions=new[]{"docs/planning/decisions/m13-shared-metadata-provider-intake-rs595.md","docs/engineering/fixtures/M13DeliveredMetadataOracle.cs","docs/planning/decisions/m13-delivered-provider-fixture-evidence-and-roster-rs596.md","docs/engineering/InspectM12EvaluatedProjects.cs","docs/engineering/ProbeM12PinnedAssemblies.cs","docs/engineering/fixtures/M13RetainedMathAccountingConsumer.cs","docs/planning/decisions/m13-retained-math-accounting-observation-rs597.md","docs/engineering/VerifyM12RetainedDeclarationEvidence.cs","docs/planning/decisions/m13-retained-accounting-gap-disposition-rs598.md","docs/planning/decisions/m13-selected-discovery-binding-impact-rs599.md",".aura/workflow/reports/RS595/attempt-001.json",".aura/workflow/reports/RS596/attempt-001.json",".aura/workflow/reports/RS597/attempt-001.json",".aura/workflow/reports/RS598/attempt-001.json",".aura/workflow/reports/RS599/attempt-001.json","docs/engineering/m13-metadata-green-frontier-rs600.json","docs/planning/decisions/m13-api-introspection-green-readiness-rs600.md"};
    string[] commands=new[]{"dotnet run --file docs/engineering/ProbeM12NuGetMetadataProvider.cs -- --m13-delivered-accounting","dotnet run --file docs/engineering/ProbeM12NuGetMetadataProvider.cs -- --m13-delivered-signatures","dotnet run --file docs/engineering/ProbeM12PinnedAssemblies.cs -- --m13-refresh","dotnet run --file docs/engineering/ProbeM12NuGetMetadataProvider.cs -- --m13-delivered-math","dotnet run --file docs/engineering/VerifyM12RetainedDeclarationEvidence.cs -- --m13-accounting-gaps","dotnet run --file docs/engineering/VerifyM12RetainedDeclarationEvidence.cs -- --m13-selected-binding-impact","dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-api-introspection-green-readiness"};
    const string readiness="RS595–RS599 durably qualify the exact shared metadata-only route at fixture and current retained Math declaration scope, classify remaining semantic facts and verify the four direct historical bindings. RS600 targets native GREEN readiness for bounded build-time integration; canonical GREEN activation awaits durable delivery. VERIFY remains not-ready; no full inventory, schema, runtime or downstream Discovery admission.";
    const string refinement="Preserve full C02 acceptance and historical RS438–RS443/RS590–RS594 evidence. Reuse exact shared ReadApiAccounting, qualified in RS595 on nine RED categories and RS597 on 13 current Math assemblies under two visibility policies. Preserve independent physical/declaration census, source/binary identity and all unsupported/refusal dispositions. GREEN must implement or qualify reusable bounded Math-owned build-time inventory projection with deterministic ordering, exact provenance and fail-closed unsupported semantics; all selected entries accounted for, no automatic capability admission. Keep IsComplete=false; unsupported setters, nullable transforms, owner attributes and absent nullable sources are explicitly retained and cannot supply typed schema or invocation evidence. Preserve four historical IDs/fingerprints and record Encode node/root name drift; transitive DTO/schema qualification belongs to C04 and cannot be inferred. No competing general parser, Math production dependency, sibling writes or package publication.";
    bool target=(string?)doc["plan_version"]=="0.1.303";
    if(!target&&(string?)doc["plan_version"]!="0.1.302")throw new InvalidOperationException("RS600 version.");
    var oldFiles=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var oldCommands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(additions.Any(x=>oldFiles.Contains(x,StringComparer.Ordinal))||commands.Any(x=>oldCommands.Contains(x,StringComparer.Ordinal)))
            throw new InvalidOperationException("RS600 duplicate material.");
        chunk["files"]=p.Json.StringArray(oldFiles.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(oldCommands.Concat(commands).ToArray());
        chunk["readiness"]=readiness;chunk["refinement"]=refinement;doc["plan_version"]="0.1.303";
    }
    else if(additions.Any(x=>oldFiles.Count(y=>y==x)!=1)||commands.Any(x=>oldCommands.Count(y=>y==x)!=1)||
        (string?)chunk["readiness"]!=readiness||(string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS600 target mismatch.");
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
p.ProjectPlan.TransitionNode("M13-W01-C02-T1-G","not-ready","ready");
return p.Complete();
