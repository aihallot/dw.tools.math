using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS492",1,"test: verify retained decoder compatibility and Discovery boundary","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12-W01-C03","done");
p.ProjectPlan.RequireNodeState("M12-W02-C01-T1-R","done");
p.ProjectPlan.RequireNodeState("M12-W02-C01-T1-G","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.254"),JsonValue.Create("0.1.255"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-rational-hot-path-verification-closure-rs493.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C01")!;
    const string addition="docs/planning/decisions/m12-rational-hot-path-verification-closure-rs493.md";
    const string readiness="RS479 and RS481-RS492 establish bounded C01 acceptance. RS493 targets native Verification, task and C01 completion. Canonical lifecycle reconciliation awaits its durable receipt; C02 numerical and statistical kernels remain separate.";
    const string refinement="Eight baseline workloads, three rejected candidates and one qualified exact decoder are accounted for. RS490 verified 295 inputs, seven binary identities and 16 passing tests; RS492 confirmed 225 signatures, eight exact replay cases, 30 forward markers and unchanged admitted Discovery. No global performance, complete API, ABI or publication claim.";
    var paths=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    if((string?)doc["plan_version"]=="0.1.254")
    {
        if(paths.Contains(addition,StringComparer.Ordinal))throw new InvalidOperationException("RS493 canonical baseline mismatch.");
        chunk["files"]=p.Json.StringArray(paths.Append(addition).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.255";
    }
    else if((string?)doc["plan_version"]!="0.1.255" || paths.Count(x=>x==addition)!=1 ||
        (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS493 canonical target mismatch.");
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
p.ProjectPlan.ConvergeNodeToDone("M12-W02-C01-T1-V");
p.ProjectPlan.ConvergeNodeToDone("M12-W02-C01-T1");
p.ProjectPlan.ConvergeNodeToDone("M12-W02-C01");
return p.Complete();
