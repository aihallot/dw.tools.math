using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS588",1,"chore: reconcile Discovery observation and activate decision","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M13-W01-C01-T1-A","done");
p.ProjectPlan.RequireNodeState("M13-W01-C01-T1-B","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.298"),JsonValue.Create("0.1.299"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m13-discovery-authority-closure-rs589.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var c1=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C01")!;
    var c2=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02")!;
    var task=c1["tasks"]!.AsArray().Single()!;
    var observation=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C01-T1-B")!;
    var decision=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C01-T1-C")!;
    const string addition="docs/planning/decisions/m13-discovery-authority-closure-rs589.md";
    const string command="dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-discovery-authority-closure";
    const string c1read="RS588 delivered Decision activation. RS589 targets native Decision, task and C01 closure and C02 RED readiness. Canonical closure awaits durable delivery; current package migration and host alignment remain unqualified.";
    const string c1ref="Retain frozen dw.discovery/1.0.0-draft.1 schema 2, M8 producer generators, four capability identities, legacy fingerprints and historical bundles unchanged. Defer a Math-specific adapter until a concrete Math-owned gap is established. Shared protocol and inspection gaps belong to neutral Discovery and generic metadata accounting to the NuGet owner. No current consumer migration, host authorization or publication.";
    const string c2read="C02 remains canonically planned until durable C01 closure is reconciled. Native RED readiness targets the bounded provider and fixture gap observation defined in RS589; no full inventory, package compatibility or Discovery admission is claimed.";
    const string c2ref="Reuse the existing NuGet PEReader/MetadataReader route first. Reobserve current owner source and exact available package identity; preserve RS438-RS443 evidence. Start with an isolated net11 consumer and independent fixtures for event declarations/accessors, generic constraints, protected/nested visibility, inheritance/overrides, forwarders, overloads and explicit unsupported/refusal accounting. Establish missing/duplicate/drift controls, bounded input/output and cancellation before GREEN. No inspected-code loading, sibling reference, competing general parser or production dependency. MATH-XR-008 remains open.";
    bool target=(string?)doc["plan_version"]=="0.1.299";
    if(!target&&(string?)doc["plan_version"]!="0.1.298")throw new InvalidOperationException("RS589 version.");
    if((string?)c1["status"]!="in_progress"||(string?)c2["status"]!="planned"||
        (string?)observation["status"]!="done"||(string?)decision["status"]!="in_progress"||
        decision["evidence"]!.AsArray().Count!=0)throw new InvalidOperationException("RS589 lifecycle baseline.");
    foreach(var chunk in new[]{c1,c2})
    {
        var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
        if(!target)
        {
            if(files.Contains(addition,StringComparer.Ordinal))throw new InvalidOperationException("RS589 duplicate file.");
            chunk["files"]=p.Json.StringArray(files.Append(addition).ToArray());
        }
        else if(files.Count(x=>x==addition)!=1)throw new InvalidOperationException("RS589 target file.");
    }
    var commands=c1["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(commands.Contains(command,StringComparer.Ordinal))throw new InvalidOperationException("RS589 duplicate command.");
        c1["commands"]=p.Json.StringArray(commands.Append(command).ToArray());
        c1["readiness"]=c1read;c1["refinement"]=c1ref;
        c2["readiness"]=c2read;c2["refinement"]=c2ref;
        doc["plan_version"]="0.1.299";
    }
    else if(commands.Count(x=>x==command)!=1 || (string?)c1["readiness"]!=c1read || (string?)c1["refinement"]!=c1ref ||
        (string?)c2["readiness"]!=c2read || (string?)c2["refinement"]!=c2ref)
        throw new InvalidOperationException("RS589 canonical target mismatch.");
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
p.ProjectPlan.ConvergeNodeToDone("M13-W01-C01-T1-C");
p.ProjectPlan.ConvergeNodeToDone("M13-W01-C01-T1");
p.ProjectPlan.ConvergeNodeToDone("M13-W01-C01");
p.ProjectPlan.TransitionNode("M13-W01-C02","not-ready","ready");
p.ProjectPlan.TransitionNode("M13-W01-C02-T1","not-ready","ready");
p.ProjectPlan.TransitionNode("M13-W01-C02-T1-R","not-ready","ready");
return p.Complete();
