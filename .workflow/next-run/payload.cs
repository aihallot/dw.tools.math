using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS589",1,"docs: close Discovery authority and ready API introspection RED","0.1.82",0,0,0,true);
foreach(var id in new[]{"M13-W01-C01-T1-A","M13-W01-C01-T1-B","M13-W01-C01-T1-C","M13-W01-C01-T1","M13-W01-C01"})
    p.ProjectPlan.RequireNodeState(id,"done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.299"),JsonValue.Create("0.1.300"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12NuGetMetadataProvider.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m13-api-introspection-red-provider-rs590.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var c1=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C01")!;
    var c2=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02")!;
    var t1=c1["tasks"]!.AsArray().Single()!;
    var t2=c2["tasks"]!.AsArray().Single()!;
    var decision=t1["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C01-T1-C")!;
    var red=t2["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02-T1-R")!;
    const string receipt=".aura/workflow/reports/RS589/attempt-001.json";
    const string addition="docs/planning/decisions/m13-api-introspection-red-provider-rs590.md";
    const string c1read="RS589 durable closure reconciled: Question, Observation, Decision, task and C01 are done. Frozen protocol and bounded source-only disposition preserved; current neutral package migration and host alignment remain unqualified.";
    const string c2read="RS589 C02/T1/RED readiness reconciled. RS590 activates native and canonical RED and targets independent re-observation of the exact 20260.20261202.1001 private provider with the retained RS438 fixture and oracle. Expanded metadata accounting remains pending; no GREEN or Discovery admission.";
    const string c2ref="Reuse the existing NuGet PEReader/MetadataReader route first. Reobserve current owner source and exact available package identity; preserve RS438-RS443 evidence. Start with an isolated net11 consumer and independent fixtures for event declarations/accessors, generic constraints, protected/nested visibility, inheritance/overrides, forwarders, overloads and explicit unsupported/refusal accounting. Establish missing/duplicate/drift controls, bounded input/output and cancellation before GREEN. No inspected-code loading, sibling reference, competing general parser or production dependency. MATH-XR-008 remains open. First RED slice: independently acquire the exact physical version directory for 20260.20261202.1001, check owner archive/DLL and all five dependency archive identities, and reobserve the retained RS438 fixture/oracle. Extend independent fixture coverage only after this measured provider baseline.";
    string[] additions=["docs/planning/decisions/m13-api-introspection-red-provider-rs590.md","docs/engineering/ProbeM12NuGetMetadataProvider.cs","docs/engineering/fixtures/M12MetadataProviderFixture.cs","docs/engineering/fixtures/M12MetadataProviderConsumer.cs","docs/engineering/m12-nuget-metadata-provider-evidence-rs438.json","docs/coordination/requests/MATH-XR-008-nuget-public-api-metadata-accounting.md"];
    string[] newCommands=["dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-api-introspection-red-activation","dotnet run --file docs/engineering/ProbeM12NuGetMetadataProvider.cs -- --m13-current-provider"];
    bool target=(string?)doc["plan_version"]=="0.1.300";
    if(!target&&(string?)doc["plan_version"]!="0.1.299")throw new InvalidOperationException("RS590 version.");
    foreach(var n in new[]{c1,t1,decision})
    {
        var evidence=n["evidence"]!.AsArray().Select(x=>(string)x!).ToArray();
        if((string?)n["status"]!=(target?"done":"in_progress") ||
            !evidence.SequenceEqual(target?new[]{receipt}:Array.Empty<string>(),StringComparer.Ordinal))
            throw new InvalidOperationException("RS590 canonical closure baseline.");
        n["status"]="done";
        n["evidence"]=p.Json.StringArray(new[]{receipt});
    }
    foreach(var n in new[]{c2,t2,red})
    {
        if((string?)n["status"]!=(target?"in_progress":"planned") || n["evidence"]!.AsArray().Count!=0)
            throw new InvalidOperationException("RS590 canonical RED baseline.");
        n["status"]="in_progress";
    }
    var files1=c1["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var files2=c2["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands2=c2["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(files1.Contains(addition,StringComparer.Ordinal) || additions.Any(x=>files2.Contains(x,StringComparer.Ordinal)) ||
            newCommands.Any(x=>commands2.Contains(x,StringComparer.Ordinal)))
            throw new InvalidOperationException("RS590 duplicate material.");
        c1["files"]=p.Json.StringArray(files1.Append(addition).ToArray());
        c2["files"]=p.Json.StringArray(files2.Concat(additions).ToArray());
        c2["commands"]=p.Json.StringArray(commands2.Concat(newCommands).ToArray());
        c1["readiness"]=c1read;
        c2["readiness"]=c2read;
        c2["refinement"]=c2ref;
        doc["plan_version"]="0.1.300";
    }
    else if(files1.Count(x=>x==addition)!=1 || additions.Any(x=>files2.Count(y=>y==x)!=1) ||
        newCommands.Any(x=>commands2.Count(y=>y==x)!=1) || (string?)c1["readiness"]!=c1read ||
        (string?)c2["readiness"]!=c2read || (string?)c2["refinement"]!=c2ref)
        throw new InvalidOperationException("RS590 canonical target mismatch.");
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
p.ProjectPlan.TransitionNode("M13-W01-C02","ready","in-progress");
p.ProjectPlan.TransitionNode("M13-W01-C02-T1","ready","in-progress");
p.ProjectPlan.TransitionNode("M13-W01-C02-T1-R","ready","in-progress");
return p.Complete();
