using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS583",1,"docs: activate Discovery authority and reuse question","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M13-W01-C01-T1-C","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.294"),JsonValue.Create("0.1.295"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m13-discovery-observation-protocol-rs584.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/m13-discovery-observation-protocol-rs584.json"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C01")!;
    string[] additions=["docs/planning/decisions/m13-discovery-observation-protocol-rs584.md","docs/discovery/qualification/m13-discovery-observation-protocol-rs584.json"];
    const string command="dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-discovery-question-closure";
    const string readiness="RS583 delivered Question activation and scoped authority criteria. RS584 targets native Question completion and Observation readiness using a pinned finite protocol. Canonical Question closure and Observation activation follow durable delivery; upstream compatibility is not yet established.";
    const string refinement="Observe the 17 pinned Math source identities, four selected CLR fingerprints, 13 fixture expected outcomes, three historical private archive identities and current upstream owner evidence. Validate exact identities and three negative controls without replay, arbitrary execution or publication. Record unresolved upstream facts and compare reuse, compatible adaptation and owner-owned alternatives only after observation.";
    var target=(string?)doc["plan_version"]=="0.1.295";
    if(!target&&(string?)doc["plan_version"]!="0.1.294")throw new InvalidOperationException("RS584 version.");
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(additions.Any(x=>files.Contains(x,StringComparer.Ordinal)) || commands.Contains(command,StringComparer.Ordinal))throw new InvalidOperationException("RS584 baseline paths.");
        chunk["files"]=p.Json.StringArray(files.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Append(command).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.295";
    }
    else if(additions.Any(x=>files.Count(y=>y==x)!=1) || commands.Count(x=>x==command)!=1 || (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS584 canonical target mismatch.");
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
p.ProjectPlan.ConvergeNodeToDone("M13-W01-C01-T1-A");
p.ProjectPlan.TransitionNode("M13-W01-C01-T1-B","not-ready","ready");
return p.Complete();
