using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS560",1,"chore: close bounded IR codecs and language verification","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12-W02","in-progress");
p.ProjectPlan.RequireNodeState("M12-W02-C03","done");
p.ProjectPlan.RequireNodeState("M12-W02-C03-T1","done");
p.ProjectPlan.RequireNodeState("M12-W02-C03-T1-V","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.283"),JsonValue.Create("0.1.284"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-aot-trimming-red-readiness-rs561.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var previous=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C03")!;
    var task=previous["tasks"]!.AsArray().Single()!;
    var verify=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C03-T1-V")!;
    var next=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C04")!;
    const string receipt=".aura/workflow/reports/RS560/attempt-001.json";
    const string addition="docs/planning/decisions/m12-aot-trimming-red-readiness-rs561.md";
    const string oldReadiness="C03 completed by durable RS560: 476 passing integrated tests, 73 exported types and 1077 matching visible surface entries, four unchanged Discovery capabilities and zero BrokerReady entries. All lifecycle levels are reconciled. Preserve record IR and integrated source-generated canonical JSON; no complete API, ABI, universal performance or publication claim.";
    const string readiness="RS561 reconciles C03 closure and targets native C04 RED readiness. Begin with a bounded source-consumer trimming and Native AOT toolchain observation on the actual local platform; canonical C04 lifecycle remains planned until readiness is delivered. No support claim is admitted.";
    const string refinement="Reuse stable net11 project graph, retained C03 canonical-byte/hash/refusal and random oracles, and existing isolated SDK probes. First qualify the actual SDK, host RID, toolchain prerequisites, locked audited restore and small managed versus trimmed versus Native AOT consumer outputs; distinguish unavailable prerequisites, analyzer diagnostics and execution mismatches. Pin inputs and outputs, preserve negative evidence and only admit justified scoped changes. Historical fragile tests precede broader modernization verification; no cross-platform, package or blanket AOT compatibility claim.";
    var target=(string?)doc["plan_version"]=="0.1.284";
    if(!target && (string?)doc["plan_version"]!="0.1.283")throw new InvalidOperationException("RS561 version.");
    foreach(var node in new[]{previous,task,verify})
    {
        var evidence=node["evidence"]!.AsArray();
        if((string?)node["status"]!=(target?"done":"in_progress") ||
            (target?evidence.Count!=1 || (string?)evidence[0]!=receipt:evidence.Count!=0))
            throw new InvalidOperationException("RS561 C03 lifecycle mismatch.");
        if(!target){node["status"]="done";node["evidence"]=p.Json.StringArray(new[]{receipt});}
    }
    var files=next["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    if((string?)next["status"]!="planned" || next["commands"]!.AsArray().Count!=0)
        throw new InvalidOperationException("RS561 C04 baseline.");
    if(!target)
    {
        if(files.Length!=0)throw new InvalidOperationException("RS561 baseline files.");
        previous["readiness"]=oldReadiness;
        next["files"]=p.Json.StringArray(new[]{addition});
        next["readiness"]=readiness;
        next["refinement"]=refinement;
        doc["plan_version"]="0.1.284";
    }
    else if(files.Length!=1 || files[0]!=addition || (string?)previous["readiness"]!=oldReadiness ||
        (string?)next["readiness"]!=readiness || (string?)next["refinement"]!=refinement)
        throw new InvalidOperationException("RS561 target mismatch.");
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
p.ProjectPlan.TransitionNode("M12-W02-C04","not-ready","ready");
p.ProjectPlan.TransitionNode("M12-W02-C04-T1","not-ready","ready");
p.ProjectPlan.TransitionNode("M12-W02-C04-T1-R","not-ready","ready");
return p.Complete();
