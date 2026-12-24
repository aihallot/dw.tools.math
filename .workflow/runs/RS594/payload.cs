using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS593",1,"docs: close bounded API introspection RED and prepare owner handoff","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M13-W01-C01","done");
p.ProjectPlan.RequireNodeState("M13-W01-C02","in-progress");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1","in-progress");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1-R","done");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1-G","not-ready");
p.ProjectPlan.RequireNodeState("M13-W01-C02-T1-V","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.301"),JsonValue.Create("0.1.302"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m13-api-introspection-red-reconciliation-rs594.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/coordination/requests/README.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var red=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02-T1-R")!;
    var green=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02-T1-G")!;
    var verify=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M13-W01-C02-T1-V")!;
    const string receipt=".aura/workflow/reports/RS593/attempt-001.json";
    const string addition="docs/planning/decisions/m13-api-introspection-red-reconciliation-rs594.md";
    const string command="dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m13-api-introspection-red-reconciliation";
    const string readiness="RS593 durably completed native bounded RED; RS594 reconciles canonical RED and the ready_for_owner MATH-XR-008 handoff. GREEN and VERIFY remain not-ready pending an owner-attested or independently qualified equivalent shared metadata-only route. No external acceptance, full inventory or downstream Discovery admission.";
    bool target=(string?)doc["plan_version"]=="0.1.302";
    if(!target&&(string?)doc["plan_version"]!="0.1.301")throw new InvalidOperationException("RS594 version.");
    var evidence=red["evidence"]!.AsArray().Select(x=>(string)x!).ToArray();
    if((string?)chunk["status"]!="in_progress" || (string?)task["status"]!="in_progress" ||
        (string?)red["status"]!=(target?"done":"in_progress") ||
        !evidence.SequenceEqual(target?new[]{receipt}:Array.Empty<string>(),StringComparer.Ordinal) ||
        (string?)green["status"]!="planned" || (string?)verify["status"]!="planned")
        throw new InvalidOperationException("RS594 canonical baseline.");
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(files.Contains(addition,StringComparer.Ordinal) || files.Contains(receipt,StringComparer.Ordinal) ||
            commands.Contains(command,StringComparer.Ordinal))
            throw new InvalidOperationException("RS594 duplicate material.");
        red["status"]="done";
        red["evidence"]=p.Json.StringArray(new[]{receipt});
        chunk["files"]=p.Json.StringArray(files.Concat(new[]{addition,receipt}).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Append(command).ToArray());
        chunk["readiness"]=readiness;
        doc["plan_version"]="0.1.302";
    }
    else if(files.Count(x=>x==addition)!=1 || files.Count(x=>x==receipt)!=1 ||
        commands.Count(x=>x==command)!=1 || (string?)chunk["readiness"]!=readiness)
        throw new InvalidOperationException("RS594 canonical target mismatch.");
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
return p.Complete();
