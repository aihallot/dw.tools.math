using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS586",1,"test: observe pinned Discovery authority and compatibility evidence","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M13-W01-C01-T1-A","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.296"),JsonValue.Create("0.1.297"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m13-discovery-observation-closure-rs587.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C01")!;
    string[] additions=["docs/discovery/qualification/VerifyM13DiscoveryAuthority.cs","docs/discovery/qualification/m13-discovery-authority-observation-rs586.json","docs/planning/decisions/m13-discovery-authority-observation-rs586.md",".aura/workflow/reports/RS586/attempt-001.json","docs/planning/decisions/m13-discovery-observation-closure-rs587.md"];
    string[] commands=["dotnet run --file docs/discovery/qualification/VerifyM13DiscoveryAuthority.cs -- --check","dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-discovery-observation-closure"];
    const string readiness="RS586 independently verified the bounded Discovery authority observation first-pass. RS587 targets native Observation completion and Decision readiness; canonical Observation closure follows durable delivery. Current package migration and host alignment remain unqualified.";
    const string refinement="Preserve the frozen schema and fixture identity across Math, Decision and neutral Discovery, four legacy binding identities, historical package identities and all three refusal controls. Distinguish the published neutral RS133 incompatibility from the current source-only bridge; compare unchanged reuse, a compatible Math adapter and an owner-owned proposal at Decision. Do not infer host authorization or migrate packages.";
    var target=(string?)doc["plan_version"]=="0.1.297";
    if(!target&&(string?)doc["plan_version"]!="0.1.296")throw new InvalidOperationException("RS587 version.");
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var priorCommands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(additions.Any(x=>files.Contains(x,StringComparer.Ordinal)) || commands.Any(x=>priorCommands.Contains(x,StringComparer.Ordinal)))throw new InvalidOperationException("RS587 baseline paths.");
        chunk["files"]=p.Json.StringArray(files.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(priorCommands.Concat(commands).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.297";
    }
    else if(additions.Any(x=>files.Count(y=>y==x)!=1) || commands.Any(x=>priorCommands.Count(y=>y==x)!=1) || (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS587 canonical target mismatch.");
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
p.ProjectPlan.ConvergeNodeToDone("M13-W01-C01-T1-B");
p.ProjectPlan.TransitionNode("M13-W01-C01-T1-C","not-ready","ready");
return p.Complete();
