using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS608",1,"test: activate Math inventory VERIFY and recheck bounded acceptance","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M13-W01-C01","done");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1-R","done");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1-G","done");
p.ProjectPlan.RequireNodeState("M13-W01-C04","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.306"),JsonValue.Create("0.1.307"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m13-api-inventory-closure-rs609.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Json.EditObject("docs/planning/backlog.json",doc=>
{
    var c2=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02")!;
    var c3=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C03")!;
    var task=c2["tasks"]!.AsArray().Single()!;
    var verify=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02-T1-V")!;
    bool target=(string?)doc["plan_version"]=="0.1.307";
    if(!target&&(string?)doc["plan_version"]!="0.1.306")throw new InvalidOperationException("RS609 version.");
    if((string?)c2["status"]!="in_progress"||(string?)task["status"]!="in_progress"||
        (string?)verify["status"]!="in_progress"||verify["evidence"]!.AsArray().Count!=0||(string?)c3["status"]!="planned")
        throw new InvalidOperationException("RS609 canonical lifecycle.");
    void AppendFiles(JsonNode chunk,string[] additions)
    {
        var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
        if(!target)
        {
            if(additions.Any(x=>files.Contains(x,StringComparer.Ordinal)))throw new InvalidOperationException("RS609 duplicate evidence.");
            chunk["files"]=p.Json.StringArray(files.Concat(additions).ToArray());
        }
        else if(additions.Any(x=>files.Count(y=>y==x)!=1))throw new InvalidOperationException("RS609 target evidence.");
    }
    AppendFiles(c2,new[]{"docs/planning/decisions/m13-api-inventory-closure-rs609.md",".aura/workflow/reports/RS608/attempt-001.json"});
    AppendFiles(c3,new[]{"docs/planning/decisions/m13-api-inventory-closure-rs609.md"});
    const string command="dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-api-inventory-closure";
    const string c2read="RS608 durably passed final independent C02 classification verification, preserving the four historical bindings, all 2,332 explicit gap/no-source witnesses and five restrictions. RS609 targets native VERIFY, task and C02 closure with C03 RED readiness. Canonical C02 closure awaits durable delivery. Full semantic completeness, new capability exposure and runtime admission remain false.";
    const string c2ref="Retain the qualified exact shared metadata-only reader and Math build-time bounded projection on the selected 13 assemblies and both fixture scopes. The independent classification acceptance includes every selected declaration and ledger row, exact source/package/dependency/binary provenance, deterministic ordering, negative and drift controls, explicit unsupported facts and preserved historical evidence. IsComplete=false, semanticUseAuthorized=false and runtimeAdmission=false; 2,332 gap/no-source witnesses remain explicit, with no inferred setter compatibility, nullability, attribute semantics, DTO reconstruction or runtime override binding. Preserve four historical IDs/fingerprints and Encode node/root drift; C03 owns explicit opt-in semantic registry, C04 owns independent typed schema/binding. Further generic provider gaps belong to the shared owner. No competing parser, production dependency, sibling writes or publication.";
    const string c3read="C03 remains canonically planned until durable C02 closure is reconciled. Native C03/task/RED readiness targets a reuse-first observation of existing semantic authorities and an independent negative contract for explicit opt-in registry classification; no new exposure or runtime permission.";
    const string c3ref="First RED slice: inspect MathCapabilityCatalog and its operation descriptor types, the existing M8 candidate classification seed, selected CLR bindings, manifest generator, frozen protocol/schema and retained neutral Discovery owner contracts before selecting any new attributes. Map existing fields, stable IDs, units/domains, numerical assumptions, precision, effects, budgets, refusal/cancellation, versions, evidence and resource references to the C03 obligations; distinguish reusable owner contracts from Math-owned semantic gaps. Establish independent positive and negative descriptor fixtures for duplicate/conflicting IDs, ambiguous overloads, missing required facts, dangling resources, documented-only/excluded/pending dispositions and permission escalation. Use the qualified C02 inventory only as declaration evidence, never automatic capability admission. Preserve the four historical IDs/fingerprints and their historical-only admission; no generated schemas, arbitrary invocation or BrokerReady in C03. Refine exact source/test paths and local command before RED execution; no sibling mutation, production dependency or publication.";
    var commands=c2["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(commands.Contains(command,StringComparer.Ordinal))throw new InvalidOperationException("RS609 duplicate command.");
        c2["commands"]=p.Json.StringArray(commands.Append(command).ToArray());
        c2["readiness"]=c2read;c2["refinement"]=c2ref;
        c3["readiness"]=c3read;c3["refinement"]=c3ref;doc["plan_version"]="0.1.307";
    }
    else if(commands.Count(x=>x==command)!=1||(string?)c2["readiness"]!=c2read||(string?)c2["refinement"]!=c2ref||
        (string?)c3["readiness"]!=c3read||(string?)c3["refinement"]!=c3ref)throw new InvalidOperationException("RS609 target mismatch.");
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
p.ProjectPlan.ConvergeNodeToDone("M13-W01-C02-T1-V");
p.ProjectPlan.ConvergeNodeToDone("M13-W01-C02-T1");
p.ProjectPlan.ConvergeNodeToDone("M13-W01-C02");
p.ProjectPlan.TransitionNode("M13-W01-C03","not-ready","ready");
p.ProjectPlan.TransitionNode("M13-W01-C03-T1","not-ready","ready");
p.ProjectPlan.TransitionNode("M13-W01-C03-T1-R","not-ready","ready");
return p.Complete();
