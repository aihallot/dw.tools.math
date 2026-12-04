using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS616",1,"feat: retain historical semantic facts and declaration provenance","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M13-W01-C02","done");
p.ProjectPlan.RequireNodeState("M13-W01-C03","in-progress");
p.ProjectPlan.RequireNodeState("M13-W01-C03-T1","in-progress");
p.ProjectPlan.RequireNodeState("M13-W01-C03-T1-R","done");
p.ProjectPlan.RequireNodeState("M13-W01-C04","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.310"),JsonValue.Create("0.1.311"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m13-semantic-registry-green-closure-rs617.md"));
p.Json.EditObject("docs/planning/backlog.json",doc=>
{

    var additions617=new[]{".aura/workflow/reports/RS614/attempt-001.json",".aura/workflow/reports/RS615/attempt-001.json",".aura/workflow/reports/RS616/attempt-001.json","tools/dw.tools.math.semantic-registry/LegacyDescriptorAdapter.cs","tests/consumers/m13-semantic-registry/LegacyFixtureChecks.cs","docs/planning/decisions/m13-semantic-registry-green-legacy-adapter-rs615.md","docs/planning/decisions/m13-semantic-registry-green-provenance-rs616.md","docs/planning/decisions/m13-semantic-registry-green-closure-rs617.md"};
    var commands617=new[]{"dotnet run --project tests/consumers/m13-semantic-registry/m13-semantic-registry.csproj --configuration Release -- --legacy","dotnet run --project tests/consumers/m13-semantic-registry/m13-semantic-registry.csproj --configuration Release -- --provenance","dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-semantic-registry-green-closure"};
    const string readiness617="RED done; RS614–RS616 delivered the bounded internal semantic normalization core, original RED fixture adaptation and retained documentary provenance. RS617 targets native GREEN completion and VERIFY readiness; canonical GREEN closure awaits durable delivery. Independent final acceptance remains pending; no public capability, generated schema, runtime binding or publication.";
    const string refinement617="Preserve the accepted C03 deliverable and acceptance. RS614–RS616 qualify the bounded non-packable Math tool and consumer: 31 core controls including physical link refusal, all 18 original legacy and nine additional independent RED cases, four historical-only identities, seven nonselected and three pending rows, 20 retained source assertions (14 known, four not applicable, two unresolved), seven parameter observations, one distinct Encode node/root drift, two optional parameters and ten additional provenance negatives. The latest three focused validations succeeded with unchanged original expectations and deterministic ordering. The bounded implementation consumes independently supplied exact declaration evidence, explicitly selected historical descriptors and source-backed facts; it is not an attribute scanner, an exhaustive normalized registry of all public Math methods, a shared protocol replacement or a new scientific truth/permission authority. Do not equate complete synthetic internal descriptors with admitted capabilities. Common-attribute integration and additional capability declarations remain deferred pending qualified shared contracts and explicit selection, not silently claimed as delivered. VERIFY must independently recheck the actual tool and consumer, exact retained receipt lineage, source and binary/project identity boundaries, immutable historical Discovery contract, all original positive/negative controls and provenance/non-escalation. Preserve every C02 unsupported witness, four historical-only IDs, zero BrokerReady, no production dependency, new public API, typed DTO/schema, runtime binding, arbitrary invocation, package publication or sibling mutation. C04 owns independent typed schema/binding. Any unsupported acceptance item must be explicitly classified before C03 closure.";

    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C03")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var green=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C03-T1-G")!;
    var verify=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C03-T1-V")!;
    bool target=(string?)doc["plan_version"]=="0.1.311";
    if(!target&&(string?)doc["plan_version"]!="0.1.310")throw new InvalidOperationException("RS617 version.");
    if((string?)chunk["status"]!="in_progress"||(string?)task["status"]!="in_progress"||(string?)green["status"]!="in_progress"||
        (string?)verify["status"]!="planned"||green["evidence"]!.AsArray().Count!=0)throw new InvalidOperationException("RS617 canonical lifecycle.");
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(additions617.Any(x=>files.Contains(x,StringComparer.Ordinal))||commands617.Any(x=>commands.Contains(x,StringComparer.Ordinal)))
            throw new InvalidOperationException("RS617 duplicate material.");
        chunk["files"]=p.Json.StringArray(files.Concat(additions617).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Concat(commands617).ToArray());
        chunk["readiness"]=readiness617;chunk["refinement"]=refinement617;doc["plan_version"]="0.1.311";
    }
    else if(additions617.Any(x=>files.Count(y=>y==x)!=1)||commands617.Any(x=>commands.Count(y=>y==x)!=1)||
        (string?)chunk["readiness"]!=readiness617||(string?)chunk["refinement"]!=refinement617)
        throw new InvalidOperationException("RS617 target mismatch.");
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
p.ProjectPlan.ConvergeNodeToDone("M13-W01-C03-T1-G");
p.ProjectPlan.TransitionNode("M13-W01-C03-T1-V","not-ready","ready");
return p.Complete();
