using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS613",1,"docs: close bounded semantic registry RED and ready GREEN","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M13-W01-C02","done");
p.ProjectPlan.RequireNodeState("M13-W01-C03","in-progress");
p.ProjectPlan.RequireNodeState("M13-W01-C03-T1","in-progress");
p.ProjectPlan.RequireNodeState("M13-W01-C03-T1-R","done");
p.ProjectPlan.RequireNodeState("M13-W01-C03-T1-V","not-ready");
p.ProjectPlan.RequireNodeState("M13-W01-C04","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.309"),JsonValue.Create("0.1.310"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("tools/dw.tools.math.semantic-registry/dw.tools.math.semantic-registry.csproj"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("tools/dw.tools.math.semantic-registry/SemanticRegistry.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("tests/consumers/m13-semantic-registry/m13-semantic-registry.csproj"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("tests/consumers/m13-semantic-registry/Program.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m13-semantic-registry-green-activation-rs614.md"));
p.Json.EditObject("docs/planning/backlog.json",doc=>
{

    var additions614=new[]{".aura/workflow/reports/RS613/attempt-001.json","tools/dw.tools.math.semantic-registry/dw.tools.math.semantic-registry.csproj","tools/dw.tools.math.semantic-registry/SemanticRegistry.cs","tests/consumers/m13-semantic-registry/m13-semantic-registry.csproj","tests/consumers/m13-semantic-registry/Program.cs","docs/planning/decisions/m13-semantic-registry-green-activation-rs614.md"};
    var commands614=new[]{"dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-semantic-registry-green-activation","dotnet run --project tests/consumers/m13-semantic-registry/m13-semantic-registry.csproj --configuration Release -- --verify"};
    const string readiness614="RED done; GREEN in progress. RS614 reconciles delivered RS613 and targets the first bounded internal descriptor normalization core and independent consumer controls. The legacy fixture adapter and full RS611/RS612 implementation acceptance remain pending. No new public API, exposure, typed schema, semantic/runtime admission or publication.";
    const string refinement614="Preserve the accepted C03 deliverable and acceptance. RS611 measured 18 cases: one historical baseline, eight refusals and nine accepted gap witnesses. RS612 reconciled these observations, four historical IDs and separate technical keys/fingerprints, eight visibility observations, 20 source-backed or explicitly unavailable fact dispositions, seven nonselected rows, three pending operations and nine additional independent expectations. GREEN first slice: implement bounded internal build-time Math descriptor normalization in a separate non-packable tooling slice under tools, preserving the frozen historical binding tool and existing MathOperationCapability, quantity, IR and result contracts. Consume exact C02 declaration evidence; do not implement a second CLR reader, neutral protocol or host permission engine. Use explicit declaration identity and opt-in, stable diagnostics, known/not-applicable/unresolved fact states and historical-only/explicit-candidate/documented-only/excluded/pending dispositions; require contained resolved evidence/resources and reject duplicate, ambiguous, contradictory or permission-granting input. Reuse the RS611/RS612 fixtures as independent oracles, then add a synthetic positive explicit candidate and deterministic ordering and containment/link negatives. Retain four historical-only IDs, Encode node/root drift, 2,332 C02 witnesses and zero BrokerReady; no semantic admission from unresolved facts, automatic exposure, typed DTO/schema generation, arbitrary invocation, package publication, sibling writes or production package dependency. C04 owns independent typed schema/binding. Refine the exact implementation and test paths before GREEN execution. RS614 first implements the internal immutable normalization core in tools/dw.tools.math.semantic-registry and exercises it in an independent non-packable consumer. This slice covers exact supplied identities, explicit dispositions, required fact states, stable refusals, bounded contained references and deterministic ordering; a synthetic complete internal candidate grants no permission. Historical references are consumed from retained C02/RS612 evidence, not re-read by a new CLR parser. The later legacy adapter must exercise all eighteen retained and nine additional original fixtures against the core; physical link containment must be observed before GREEN closure if the local symbolic-link fixture is unavailable. No public registry surface or generator change.";
    const string receipt614=".aura/workflow/reports/RS613/attempt-001.json";

    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C03")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var red=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C03-T1-R")!;
    var green=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C03-T1-G")!;
    var evidence=red["evidence"]!.AsArray();
    bool target=(string?)doc["plan_version"]=="0.1.310";
    if(!target&&(string?)doc["plan_version"]!="0.1.309")throw new InvalidOperationException("RS614 version.");
    if((string?)chunk["status"]!="in_progress"||(string?)task["status"]!="in_progress"||
        (string?)red["status"]!=(target?"done":"in_progress")||(string?)green["status"]!=(target?"in_progress":"planned")||
        (target?evidence.Count!=1||(string?)evidence[0]!=receipt614:evidence.Count!=0)||green["evidence"]!.AsArray().Count!=0)
        throw new InvalidOperationException("RS614 canonical lifecycle.");
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(additions614.Any(x=>files.Contains(x,StringComparer.Ordinal))||commands614.Any(x=>commands.Contains(x,StringComparer.Ordinal)))
            throw new InvalidOperationException("RS614 duplicate material.");
        red["status"]="done";red["evidence"]=p.Json.StringArray(new[]{receipt614});green["status"]="in_progress";
        chunk["files"]=p.Json.StringArray(files.Concat(additions614).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Concat(commands614).ToArray());
        chunk["readiness"]=readiness614;chunk["refinement"]=refinement614;doc["plan_version"]="0.1.310";
    }
    else if(additions614.Any(x=>files.Count(y=>y==x)!=1)||commands614.Any(x=>commands.Count(y=>y==x)!=1)||
        (string?)chunk["readiness"]!=readiness614||(string?)chunk["refinement"]!=refinement614)
        throw new InvalidOperationException("RS614 target mismatch.");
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
p.ProjectPlan.TransitionNode("M13-W01-C03-T1-G","ready","in-progress");
return p.Complete();
