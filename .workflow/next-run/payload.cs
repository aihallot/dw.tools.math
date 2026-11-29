using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS491",1,"chore: close rational hot-path GREEN and ready verification","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M10","done");
p.ProjectPlan.RequireNodeState("M11","done");
p.ProjectPlan.RequireNodeState("M12-W01-C03","done");
p.ProjectPlan.RequireNodeState("M12-W02-C01","in-progress");
p.ProjectPlan.RequireNodeState("M12-W02-C01-T1","in-progress");
p.ProjectPlan.RequireNodeState("M12-W02-C01-T1-R","done");
p.ProjectPlan.RequireNodeState("M12-W02-C01-T1-G","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.253"),JsonValue.Create("0.1.254"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12QuantitiesCompatibility.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-rational-hot-path-verification-rs492.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C01")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var green=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C01-T1-G")!;
    var verify=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C01-T1-V")!;
    const string receipt=".aura/workflow/reports/RS491/attempt-001.json";
    const string readiness="GREEN done; Verification in progress. RS492 targets retained integrated Quantities surface, exact rational replay, forward conversion and unchanged admitted Discovery evidence. Final C01 closure remains separate.";
    const string refinement="RS491 closed native GREEN and readied Verification. RS492 reconciles its durable receipt and compares the retained RS440 and RS489 Quantities assemblies against the historical RS459 surface and exact replay digests; replay the RS462 forward oracle on the retained RS489 integrated graph. No rebuild, benchmark replay, publication or complete API claim.";
    string[] additions=["docs/planning/decisions/m12-rational-hot-path-verification-rs492.md"];
    const string command="dotnet run --file docs/engineering/ProbeM12QuantitiesCompatibility.cs -- --check-retained-integrated-decoder-compatibility";
    var paths=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if((string?)doc["plan_version"]=="0.1.253")
    {
        if((string?)green["status"]!="in_progress" || (string?)verify["status"]!="planned" ||
            green["evidence"]!.AsArray().Count!=0 || verify["evidence"]!.AsArray().Count!=0 ||
            additions.Any(x=>paths.Contains(x,StringComparer.Ordinal)) || commands.Contains(command,StringComparer.Ordinal))
            throw new InvalidOperationException("RS492 canonical baseline mismatch.");
        green["status"]="done";
        green["evidence"]=p.Json.StringArray(new[]{receipt});
        verify["status"]="in_progress";
        chunk["files"]=p.Json.StringArray(paths.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Append(command).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.254";
    }
    else if((string?)doc["plan_version"]!="0.1.254" || (string?)green["status"]!="done" ||
        green["evidence"]!.AsArray().Count!=1 || (string?)green["evidence"]![0]!=receipt ||
        (string?)verify["status"]!="in_progress" || verify["evidence"]!.AsArray().Count!=0 ||
        additions.Any(x=>paths.Count(y=>y==x)!=1) || commands.Count(x=>x==command)!=1 ||
        (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS492 canonical target mismatch.");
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
p.ProjectPlan.TransitionNode("M12-W02-C01-T1-V","ready","in-progress");
return p.Complete();
