using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS600",1,"docs: consolidate metadata qualification and ready GREEN","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M13-W01-C01","done");
p.ProjectPlan.RequireNodeState("M13-W01-C02","in-progress");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1","in-progress");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1-R","done");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1-V","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.303"),JsonValue.Create("0.1.304"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/M13BuildTimeInventoryProjection.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12NuGetMetadataProvider.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/fixtures/M13RetainedMathAccountingConsumer.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m13-api-inventory-projection-rs601.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Json.EditObject("docs/planning/backlog.json",doc=>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var green=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02-T1-G")!;
    bool target=(string?)doc["plan_version"]=="0.1.304";
    if(!target&&(string?)doc["plan_version"]!="0.1.303")throw new InvalidOperationException("RS601 version.");
    if((string?)chunk["status"]!="in_progress"||(string?)task["status"]!="in_progress"||
        (string?)green["status"]!=(target?"in_progress":"planned")||green["evidence"]!.AsArray().Count!=0)
        throw new InvalidOperationException("RS601 canonical baseline.");
    var additions=new[]{"docs/engineering/M13BuildTimeInventoryProjection.cs","docs/planning/decisions/m13-api-inventory-projection-rs601.md",".aura/workflow/reports/RS600/attempt-001.json"};
    var commands=new[]{"dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-api-inventory-green-activation","dotnet run --file docs/engineering/ProbeM12NuGetMetadataProvider.cs -- --m13-green-projection"};
    const string readiness="RS600 durably readied native GREEN; RS601 reconciles canonical lifecycle and activates native GREEN. First bounded reusable projection and negative controls await the focused RS601 result; VERIFY remains not-ready and no semantic or runtime admission is implied.";
    const string refinement="Preserve full C02 acceptance and RS438–RS443/RS590–RS600 evidence. Reuse the exact shared provider and independent RS596–RS599 witnesses; start with the typed Math build-time projection of the retained 13 assemblies under both visibility policies. Preserve the full accounting inventory, exact source/package/assembly/dependency identity, explicit unsupported facts and scoped keys; refuse missing, duplicate, contradictory and hard-refused inputs, and prove deterministic aggregate bytes. Semantic use is false globally until the relevant qualification. Later GREEN work must reconcile the full projection independently, qualify current roster/fixtures and review downstream eligibility without a competing parser, production dependency, sibling writes or package publication.";
    var oldFiles=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var oldCommands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(additions.Any(x=>oldFiles.Contains(x,StringComparer.Ordinal))||commands.Any(x=>oldCommands.Contains(x,StringComparer.Ordinal)))
            throw new InvalidOperationException("RS601 duplicate material.");
        chunk["files"]=p.Json.StringArray(oldFiles.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(oldCommands.Concat(commands).ToArray());
        chunk["readiness"]=readiness;chunk["refinement"]=refinement;green["status"]="in_progress";doc["plan_version"]="0.1.304";
    }
    else if(additions.Any(x=>oldFiles.Count(y=>y==x)!=1)||commands.Any(x=>oldCommands.Count(y=>y==x)!=1)||
        (string?)chunk["readiness"]!=readiness||(string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS601 target mismatch.");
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
p.ProjectPlan.TransitionNode("M13-W01-C02-T1-G","ready","in-progress");
return p.Complete();
