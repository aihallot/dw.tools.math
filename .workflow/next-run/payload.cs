using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS609",1,"docs: close bounded Math API introspection and ready semantic registry RED","0.1.82",priorInvocationFailureCount:1,preparationFailureCount:1,allocatedAttemptFailureCount:0,firstPassSucceeded:false);
p.ProjectPlan.RequireNodeState("M13-W01-C02","done");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1","done");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1-V","done");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1-R","done");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1-G","done");
p.ProjectPlan.RequireNodeState("M13-W01-C04","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.307"),JsonValue.Create("0.1.308"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m13-semantic-registry-red-activation-rs610.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Json.EditObject("docs/planning/backlog.json",doc=>
{

    var closed610=new[]{"M13-W01-C02","M13-W01-C02-T1","M13-W01-C02-T1-V"};
    var active610=new[]{"M13-W01-C03","M13-W01-C03-T1","M13-W01-C03-T1-R"};
    const string receipt610=".aura/workflow/reports/RS609/attempt-001.json";
    const string decision610="docs/planning/decisions/m13-semantic-registry-red-activation-rs610.md";
    const string command610="dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-semantic-registry-red-activation";
    const string c2read610="RS609 durable C02 closure reconciled: RED, GREEN, VERIFY, task and phase done. Attempt 001 succeeded after one pre-attempt correction; all 2,332 explicit gap/no-source witnesses and five semantic restrictions remain. IsComplete=false, semanticUseAuthorized=false and runtimeAdmission=false.";
    const string c3read610="RS610 activates native and canonical C03 RED with a source-pinned initial authority map. Independent descriptor fixtures and negative controls remain pending; no GREEN, new capability exposure, schema generation or runtime permission.";
    const string suffix610=" RS610 locates and pins existing composition descriptors, historical candidates, bindings, manifest, generator, frozen protocol and retained owner evidence. Next establish independent descriptor fixtures and observe missing Math-owned facts before selecting an additive implementation.";

    var c2=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]==closed610[0])!;
    var c3=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]==active610[0])!;
    var t2=c2["tasks"]!.AsArray().Single()!;
    var t3=c3["tasks"]!.AsArray().Single()!;
    var v2=t2["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]==closed610[2])!;
    var r3=t3["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]==active610[2])!;
    bool target=(string?)doc["plan_version"]=="0.1.308";
    if(!target&&(string?)doc["plan_version"]!="0.1.307")throw new InvalidOperationException("RS610 version.");
    foreach(var node in new[]{c2,t2,v2})
    {
        var evidence=node["evidence"]!.AsArray();
        if((string?)node["status"]!=(target?"done":"in_progress")||
            (target?evidence.Count!=1||(string?)evidence[0]!=receipt610:evidence.Count!=0))throw new InvalidOperationException("RS610 canonical C02.");
        if(!target){node["status"]="done";node["evidence"]=p.Json.StringArray(new[]{receipt610});}
    }
    foreach(var node in new[]{c3,t3,r3})
    {
        if((string?)node["status"]!=(target?"in_progress":"planned")||node["evidence"]!.AsArray().Count!=0)
            throw new InvalidOperationException("RS610 canonical C03.");
        if(!target)node["status"]="in_progress";
    }
    void Append(JsonNode node,string field,string[] additions)
    {
        var old=node[field]!.AsArray().Select(x=>(string)x!).ToArray();
        if(!target)
        {
            if(additions.Any(x=>old.Contains(x,StringComparer.Ordinal)))throw new InvalidOperationException("RS610 duplicate material.");
            node[field]=p.Json.StringArray(old.Concat(additions).ToArray());
        }
        else if(additions.Any(x=>old.Count(y=>y==x)!=1))throw new InvalidOperationException("RS610 target material.");
    }
    Append(c2,"files",new[]{receipt610,decision610});Append(c3,"files",new[]{decision610});Append(c3,"commands",new[]{command610});
    if(!target)
    {
        c2["readiness"]=c2read610;c3["readiness"]=c3read610;c3["refinement"]=(string)c3["refinement"]!+suffix610;doc["plan_version"]="0.1.308";
    }
    else if((string?)c2["readiness"]!=c2read610||(string?)c3["readiness"]!=c3read610||!((string)c3["refinement"]!).EndsWith(suffix610,StringComparison.Ordinal))
        throw new InvalidOperationException("RS610 target mismatch.");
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
p.ProjectPlan.TransitionNode("M13-W01-C03","ready","in-progress");
p.ProjectPlan.TransitionNode("M13-W01-C03-T1","ready","in-progress");
p.ProjectPlan.TransitionNode("M13-W01-C03-T1-R","ready","in-progress");
return p.Complete();
