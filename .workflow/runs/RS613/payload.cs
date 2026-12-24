using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS612",1,"test: verify semantic RED contract and owner dispositions","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M13-W01-C02","done");
p.ProjectPlan.RequireNodeState("M13-W01-C03","in-progress");
p.ProjectPlan.RequireNodeState("M13-W01-C03-T1","in-progress");
p.ProjectPlan.RequireNodeState("M13-W01-C03-T1-V","not-ready");
p.ProjectPlan.RequireNodeState("M13-W01-C04","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.308"),JsonValue.Create("0.1.309"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m13-semantic-registry-red-closure-rs613.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Json.EditObject("docs/planning/backlog.json",doc=>
{

    var additions613=new[]{"docs/discovery/qualification/ObserveM13SemanticRegistryRed.cs","docs/discovery/qualification/m13-semantic-registry-red-fixtures-rs611.json","docs/planning/decisions/m13-semantic-registry-red-fixtures-rs611.md",".aura/workflow/reports/RS611/attempt-001.json","docs/discovery/qualification/VerifyM13SemanticRedContract.cs","docs/discovery/qualification/m13-semantic-registry-red-contract-rs612.json","docs/planning/decisions/m13-semantic-registry-red-contract-rs612.md",".aura/workflow/reports/RS612/attempt-001.json","docs/planning/decisions/m13-semantic-registry-red-closure-rs613.md"};
    var commands613=new[]{"dotnet run --file docs/discovery/qualification/ObserveM13SemanticRegistryRed.cs -- --observe","dotnet run --file docs/discovery/qualification/VerifyM13SemanticRedContract.cs -- --verify","dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-semantic-registry-red-closure"};
    const string readiness613="RS611 and RS612 delivered independent legacy RED observations and the source-backed minimum normalized descriptor contract. RS613 targets native RED completion and GREEN readiness; canonical RED closure awaits durable delivery. The registry implementation and independent GREEN validation remain pending; no new API, semantic/runtime admission or publication.";
    const string refinement613="Preserve the accepted C03 deliverable and acceptance. RS611 measured 18 cases: one historical baseline, eight refusals and nine accepted gap witnesses. RS612 reconciled these observations, four historical IDs and separate technical keys/fingerprints, eight visibility observations, 20 source-backed or explicitly unavailable fact dispositions, seven nonselected rows, three pending operations and nine additional independent expectations. GREEN first slice: implement bounded internal build-time Math descriptor normalization in a separate non-packable tooling slice under tools, preserving the frozen historical binding tool and existing MathOperationCapability, quantity, IR and result contracts. Consume exact C02 declaration evidence; do not implement a second CLR reader, neutral protocol or host permission engine. Use explicit declaration identity and opt-in, stable diagnostics, known/not-applicable/unresolved fact states and historical-only/explicit-candidate/documented-only/excluded/pending dispositions; require contained resolved evidence/resources and reject duplicate, ambiguous, contradictory or permission-granting input. Reuse the RS611/RS612 fixtures as independent oracles, then add a synthetic positive explicit candidate and deterministic ordering and containment/link negatives. Retain four historical-only IDs, Encode node/root drift, 2,332 C02 witnesses and zero BrokerReady; no semantic admission from unresolved facts, automatic exposure, typed DTO/schema generation, arbitrary invocation, package publication, sibling writes or production package dependency. C04 owns independent typed schema/binding. Refine the exact implementation and test paths before GREEN execution.";

    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C03")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var red=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C03-T1-R")!;
    var green=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C03-T1-G")!;
    bool target=(string?)doc["plan_version"]=="0.1.309";
    if(!target&&(string?)doc["plan_version"]!="0.1.308")throw new InvalidOperationException("RS613 version.");
    if((string?)chunk["status"]!="in_progress"||(string?)task["status"]!="in_progress"||(string?)red["status"]!="in_progress"||
        (string?)green["status"]!="planned"||red["evidence"]!.AsArray().Count!=0)throw new InvalidOperationException("RS613 canonical lifecycle.");
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(additions613.Any(x=>files.Contains(x,StringComparer.Ordinal))||commands613.Any(x=>commands.Contains(x,StringComparer.Ordinal)))
            throw new InvalidOperationException("RS613 duplicate material.");
        chunk["files"]=p.Json.StringArray(files.Concat(additions613).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Concat(commands613).ToArray());
        chunk["readiness"]=readiness613;chunk["refinement"]=refinement613;doc["plan_version"]="0.1.309";
    }
    else if(additions613.Any(x=>files.Count(y=>y==x)!=1)||commands613.Any(x=>commands.Count(y=>y==x)!=1)||
        (string?)chunk["readiness"]!=readiness613||(string?)chunk["refinement"]!=refinement613)
        throw new InvalidOperationException("RS613 target mismatch.");
});
using(var process=new Process{StartInfo=new ProcessStartInfo
{
    FileName="dotnet",WorkingDirectory=p.RepositoryRoot,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true
}})
{
    foreach(var arg in new[]{"run","--file","docs/planning/ValidatePlan.cs","--","--write"}) process.StartInfo.ArgumentList.Add(arg);
    if(!process.Start()) throw new InvalidOperationException("Renderer unavailable.");
    var stdout=process.StandardOutput.ReadToEndAsync();var stderr=process.StandardError.ReadToEndAsync();
    if(!process.WaitForExit(240000)){process.Kill(entireProcessTree:true);throw new TimeoutException("Renderer timed out.");}
    var output=stdout.GetAwaiter().GetResult()+"\n"+stderr.GetAwaiter().GetResult();
    Console.WriteLine(output);
    if(process.ExitCode!=0) throw new InvalidOperationException("Renderer failed: "+output);
}
p.ProjectPlan.ConvergeNodeToDone("M13-W01-C03-T1-R");
p.ProjectPlan.TransitionNode("M13-W01-C03-T1-G","not-ready","ready");
return p.Complete();
