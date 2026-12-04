using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS617",1,"docs: close bounded semantic registry GREEN and ready VERIFY","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M13-W01-C02","done");
p.ProjectPlan.RequireNodeState("M13-W01-C03","in-progress");
p.ProjectPlan.RequireNodeState("M13-W01-C03-T1","in-progress");
p.ProjectPlan.RequireNodeState("M13-W01-C03-T1-R","done");
p.ProjectPlan.RequireNodeState("M13-W01-C03-T1-G","done");
p.ProjectPlan.RequireNodeState("M13-W01-C04","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.311"),JsonValue.Create("0.1.312"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/VerifyM13CurrentSemanticRegistry.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m13-semantic-registry-verify-activation-rs618.md"));
p.Json.EditObject("docs/planning/backlog.json",doc=>
{

    var additions618=new[]{".aura/workflow/reports/RS617/attempt-001.json","docs/discovery/qualification/VerifyM13CurrentSemanticRegistry.cs","docs/planning/decisions/m13-semantic-registry-verify-activation-rs618.md"};
    var commands618=new[]{"dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-semantic-registry-verify-activation","dotnet run --file docs/discovery/qualification/VerifyM13CurrentSemanticRegistry.cs -- --verify"};
    const string readiness618="RED and bounded GREEN done; VERIFY in progress. RS618 reconciles the delivered RS617 transitions and targets independent current implementation, binary boundary, frozen historical authority and fixture-output verification. Common-attribute extraction and broader selection remain explicitly outside the qualified slice; final C03 disposition is pending.";
    const string refinement618="Preserve the accepted C03 deliverable and acceptance. RS614–RS616 qualify the bounded non-packable Math tool and consumer: 31 core controls including physical link refusal, all 18 original legacy and nine additional independent RED cases, four historical-only identities, seven nonselected and three pending rows, 20 retained source assertions (14 known, four not applicable, two unresolved), seven parameter observations, one distinct Encode node/root drift, two optional parameters and ten additional provenance negatives. The latest three focused validations succeeded with unchanged original expectations and deterministic ordering. The bounded implementation consumes independently supplied exact declaration evidence, explicitly selected historical descriptors and source-backed facts; it is not an attribute scanner, an exhaustive normalized registry of all public Math methods, a shared protocol replacement or a new scientific truth/permission authority. Do not equate complete synthetic internal descriptors with admitted capabilities. Common-attribute integration and additional capability declarations remain deferred pending qualified shared contracts and explicit selection, not silently claimed as delivered. VERIFY must independently recheck the actual tool and consumer, exact retained receipt lineage, source and binary/project identity boundaries, immutable historical Discovery contract, all original positive/negative controls and provenance/non-escalation. Preserve every C02 unsupported witness, four historical-only IDs, zero BrokerReady, no production dependency, new public API, typed DTO/schema, runtime binding, arbitrary invocation, package publication or sibling mutation. C04 owns independent typed schema/binding. Any unsupported acceptance item must be explicitly classified before C03 closure. RS618 verifies the exact current tool and consumer source roster, unchanged production/test-project source and configuration since RS609, immutable RS617 closure and RS616 actual focused outputs. Independently rebuild the non-packable tool and consumer twice locally, inspect only the resulting tool assembly's public-type boundary and declared dependency references using BCL metadata primitives (no general inventory parser or provider execution), execute the three existing suites directly from the fresh consumer outputs, and compare complete case marker sequences with the pinned RS616 evidence. No new registry implementation, attributes, semantic admission, generated schema or runtime binding. VERIFY must explicitly classify the remaining common-attribute integration and broader coverage gap before C03 completion; do not silently lower the accepted deliverable.";
    const string receipt618=".aura/workflow/reports/RS617/attempt-001.json";

    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C03")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var green=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C03-T1-G")!;
    var verify=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C03-T1-V")!;
    var evidence=green["evidence"]!.AsArray();
    bool target=(string?)doc["plan_version"]=="0.1.312";
    if(!target&&(string?)doc["plan_version"]!="0.1.311")throw new InvalidOperationException("RS618 version.");
    if((string?)chunk["status"]!="in_progress"||(string?)task["status"]!="in_progress"||
        (string?)green["status"]!=(target?"done":"in_progress")||(string?)verify["status"]!=(target?"in_progress":"planned")||
        (target?evidence.Count!=1||(string?)evidence[0]!=receipt618:evidence.Count!=0)||verify["evidence"]!.AsArray().Count!=0)
        throw new InvalidOperationException("RS618 canonical lifecycle.");
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(additions618.Any(x=>files.Contains(x,StringComparer.Ordinal))||commands618.Any(x=>commands.Contains(x,StringComparer.Ordinal)))
            throw new InvalidOperationException("RS618 duplicate material.");
        green["status"]="done";green["evidence"]=p.Json.StringArray(new[]{receipt618});verify["status"]="in_progress";
        chunk["files"]=p.Json.StringArray(files.Concat(additions618).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Concat(commands618).ToArray());
        chunk["readiness"]=readiness618;chunk["refinement"]=refinement618;doc["plan_version"]="0.1.312";
    }
    else if(additions618.Any(x=>files.Count(y=>y==x)!=1)||commands618.Any(x=>commands.Count(y=>y==x)!=1)||
        (string?)chunk["readiness"]!=readiness618||(string?)chunk["refinement"]!=refinement618)
        throw new InvalidOperationException("RS618 target mismatch.");
});
using(var process=new Process{StartInfo=new ProcessStartInfo
{
    FileName="dotnet",WorkingDirectory=p.RepositoryRoot,UseShellExecute=false,
    RedirectStandardOutput=true,RedirectStandardError=true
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
p.ProjectPlan.TransitionNode("M13-W01-C03-T1-V","ready","in-progress");
return p.Complete();
