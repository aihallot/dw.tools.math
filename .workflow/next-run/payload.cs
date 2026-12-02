using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS592",1,"test: observe metadata signature and forwarder gaps","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M13-W01-C01","done");
p.ProjectPlan.RequireNodeState("M13-W01-C02","in-progress");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1","in-progress");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1-G","not-ready");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1-V","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.300"),JsonValue.Create("0.1.301"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/m13-metadata-red-frontier-rs593.json"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m13-api-introspection-red-closure-rs593.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/coordination/requests/MATH-XR-008-current-provider-red-evidence-rs593.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/coordination/requests/README.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var red=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02-T1-R")!;
    var green=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02-T1-G")!;
    const string readiness="RS590-RS592 delivered independent bounded RED observations on the exact current private provider. RS593 targets native RED completion and a ready-for-owner MATH-XR-008 evidence supplement; GREEN and VERIFY remain not-ready pending an admissible shared metadata-only route. Canonical RED closure awaits durable delivery.";
    const string refinement="Preserve the accepted C02 full-accounting contract and historical RS438-RS443 evidence. The exact current provider exposes bounded public-only declaration and signature data but lacks event declarations, generic constraints, protected surface, unambiguous nested type identity, base/interface/override relationships, optional defaults, nullable annotations, out direction and forwarders. Reuse shared metadata inspection; no competing parser. Seek an owner-attested additive or equivalent qualified metadata-only route before GREEN; independently qualify the exact binary and refresh the full source/assembly roster before downstream Discovery admission. No transmission, migration or publication inferred.";
    string[] additions=["docs/engineering/m13-metadata-red-frontier-rs593.json","docs/planning/decisions/m13-api-introspection-red-closure-rs593.md","docs/coordination/requests/MATH-XR-008-current-provider-red-evidence-rs593.md","docs/engineering/fixtures/M13MetadataAccountingFixture.cs","docs/engineering/fixtures/M13MetadataAccountingConsumer.cs","docs/engineering/fixtures/M13MetadataSignatureFixture.cs","docs/engineering/fixtures/M13MetadataForwardTarget.cs","docs/engineering/fixtures/M13MetadataSignatureConsumer.cs","docs/planning/decisions/m13-api-introspection-red-extended-fixture-rs591.md","docs/planning/decisions/m13-api-introspection-red-signature-forwarder-rs592.md",".aura/workflow/reports/RS590/attempt-001.json",".aura/workflow/reports/RS591/attempt-001.json",".aura/workflow/reports/RS592/attempt-001.json"];
    string[] newCommands=["dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-api-introspection-red-closure","dotnet run --file docs/engineering/ProbeM12NuGetMetadataProvider.cs -- --m13-extended-provider","dotnet run --file docs/engineering/ProbeM12NuGetMetadataProvider.cs -- --m13-signature-provider"];
    bool target=(string?)doc["plan_version"]=="0.1.301";
    if(!target&&(string?)doc["plan_version"]!="0.1.300")throw new InvalidOperationException("RS593 version.");
    if((string?)chunk["status"]!="in_progress" || (string?)red["status"]!="in_progress" ||
        (string?)green["status"]!="planned" || red["evidence"]!.AsArray().Count!=0)
        throw new InvalidOperationException("RS593 canonical RED baseline.");
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(additions.Any(x=>files.Contains(x,StringComparer.Ordinal)) || newCommands.Any(x=>commands.Contains(x,StringComparer.Ordinal)))
            throw new InvalidOperationException("RS593 duplicate material.");
        chunk["files"]=p.Json.StringArray(files.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Concat(newCommands).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.301";
    }
    else if(additions.Any(x=>files.Count(y=>y==x)!=1) || newCommands.Any(x=>commands.Count(y=>y==x)!=1) ||
        (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS593 canonical target mismatch.");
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
p.ProjectPlan.ConvergeNodeToDone("M13-W01-C02-T1-R");
return p.Complete();
