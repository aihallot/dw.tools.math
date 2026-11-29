using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS490",1,"test: verify retained integrated binary64 decoder","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12-W02-C01","in-progress");
p.ProjectPlan.RequireNodeState("M12-W02-C01-T1","in-progress");
p.ProjectPlan.RequireNodeState("M12-W02-C01-T1-R","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.252"),JsonValue.Create("0.1.253"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-rational-hot-path-green-closure-rs491.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C01")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var green=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C01-T1-G")!;
    var verify=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C01-T1-V")!;
    if((string?)green["status"]!="in_progress" || (string?)verify["status"]!="planned" ||
        green["evidence"]!.AsArray().Count!=0 || verify["evidence"]!.AsArray().Count!=0) throw new InvalidOperationException("RS491 canonical GREEN boundary.");
    string[] additions=["docs/engineering/VerifyM12IntegratedBinary64Decoder.cs","docs/planning/decisions/m12-binary64-decode-verification-rs490.md","docs/planning/decisions/m12-rational-hot-path-green-closure-rs491.md"];
    const string command="dotnet run --file docs/engineering/VerifyM12IntegratedBinary64Decoder.cs";
    const string readiness="RS490 independently verified the retained RS489 decoder integration. RS491 targets native GREEN completion and Verification readiness, with canonical lifecycle reconciliation pending its durable receipt. Final bounded acceptance and API/Discovery disposition remain separate.";
    const string refinement="Retain the cross-cancellation, span-parsing and rational comparison rejections; admit only the qualified exact binary64 decoder. Preserve all 295 integrated inputs, seven binary identities, 16 focused tests and 30 historical forward markers. No benchmark replay, global performance claim, publication or complete API claim.";
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if((string?)doc["plan_version"]=="0.1.253")
    {
        if(additions.Any(x=>files.Count(y=>y==x)!=1) || commands.Count(x=>x==command)!=1 ||
            (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
            throw new InvalidOperationException("RS491 target mismatch.");
    }
    else
    {
        if((string?)doc["plan_version"]!="0.1.252" || additions.Any(x=>files.Contains(x,StringComparer.Ordinal)) ||
            commands.Contains(command,StringComparer.Ordinal)) throw new InvalidOperationException("RS491 baseline mismatch.");
        chunk["files"]=p.Json.StringArray(files.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Append(command).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.253";
    }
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
p.ProjectPlan.ConvergeNodeToDone("M12-W02-C01-T1-G");
p.ProjectPlan.TransitionNode("M12-W02-C01-T1-V","not-ready","ready");
return p.Complete();
