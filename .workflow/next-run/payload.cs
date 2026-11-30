using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS505",1,"test: verify retained grouped finite quantile eligibility","0.1.82",
    priorInvocationFailureCount:1, preparationFailureCount:1, allocatedAttemptFailureCount:0,
    firstPassSucceeded:false, expectedCorrectionMode:false, expectedCorrectionSourceAttempt:null);
p.ProjectPlan.RequireNodeState("M12-W02-C02-T1-R","done");
p.ProjectPlan.RequireNodeState("M12-W02-C02-T1-G","in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.262"),JsonValue.Create("0.1.263"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12ExactQuantileSelection.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/fixtures/M12ExactQuantileCorpus.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-exact-quantile-selection-experiment-rs506.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C02")!;
    string[] additions=["docs/engineering/m12-grouped-quantile-evidence-rs504.json","docs/planning/decisions/m12-grouped-quantile-verification-rs505.md","docs/planning/decisions/m12-exact-quantile-selection-experiment-rs506.md","docs/engineering/ProbeM12ExactQuantileSelection.cs","docs/engineering/fixtures/M12ExactQuantileCorpus.cs"];
    string[] newCommands=["dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-grouped-quantile-experiment","dotnet run --file docs/engineering/ProbeM12ExactQuantileSelection.cs -- --check-exact-quantile-selection"];
    const string readiness="RED done; GREEN in progress. RS505 independently verified grouped finite quantile design interest; no API is admitted. RS506 isolates bounded exact rational selection against the existing full sort.";
    const string refinement="Keep finite selection rejected and grouped-query API design separate. Preserve exact rational validation and intermediate bit budgets, compare six exact workloads with 672 independent reference cases and eleven boundary controls per build, and independently verify retained measurements. Generic math, moments and numerical candidates remain open.";
    var target=(string?)doc["plan_version"]=="0.1.263";
    if(!target && (string?)doc["plan_version"]!="0.1.262")throw new InvalidOperationException("RS506 version.");
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(additions.Any(x=>files.Contains(x,StringComparer.Ordinal)) || newCommands.Any(x=>commands.Contains(x,StringComparer.Ordinal)))
            throw new InvalidOperationException("RS506 baseline references.");
        chunk["files"]=p.Json.StringArray(files.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Concat(newCommands).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.263";
    }
    else if(additions.Any(x=>files.Count(y=>y==x)!=1) || newCommands.Any(x=>commands.Count(y=>y==x)!=1) ||
        (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS506 target mismatch.");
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
return p.Complete();
