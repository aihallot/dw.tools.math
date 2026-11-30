using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS507",1,"test: verify retained exact rational quantile selection eligibility","0.1.82",
    priorInvocationFailureCount:0, preparationFailureCount:0, allocatedAttemptFailureCount:0,
    firstPassSucceeded:true, expectedCorrectionMode:false, expectedCorrectionSourceAttempt:null);
p.ProjectPlan.RequireNodeState("M12-W02-C02-T1-R","done");
p.ProjectPlan.RequireNodeState("M12-W02-C02-T1-G","in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.263"),JsonValue.Create("0.1.264"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("src/projects/dw.tools.math.statistics/QuantileStatistics64.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("tests/projects/dw.tools.math.statistics.tests/M12ExactQuantileSelectionIntegrationTests.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12IntegratedExactQuantiles.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-exact-quantile-selection-integration-rs508.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C02")!;
    string[] additions=["docs/engineering/m12-exact-quantile-selection-evidence-rs506.json","docs/planning/decisions/m12-exact-quantile-selection-verification-rs507.md","docs/planning/decisions/m12-exact-quantile-selection-integration-rs508.md","docs/engineering/ProbeM12IntegratedExactQuantiles.cs","src/projects/dw.tools.math.statistics/QuantileStatistics64.cs","tests/projects/dw.tools.math.statistics.tests/M12ExactQuantileSelectionIntegrationTests.cs"];
    string[] newCommands=["dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-exact-quantile-selection-experiment","dotnet run --file docs/engineering/ProbeM12IntegratedExactQuantiles.cs -- --check"];
    const string readiness="RED done; GREEN in progress. RS507 independently verified exact rational selection eligibility. RS508 integrates only the qualified exact method and checks the fresh binary; finite selection and grouped API dispositions remain unchanged.";
    const string refinement="Preserve the exact retained candidate, unchanged finite binary64 method, bit-budget and enumeration semantics. Qualify a fresh isolated audited build with the 672-case corpus, eleven boundary controls, existing quantile self-tests and twelve targeted persistent tests. Historical experiments remain pinned to their prior graph; generic math, moments and numerical alternatives remain open.";
    var target=(string?)doc["plan_version"]=="0.1.264";
    if(!target && (string?)doc["plan_version"]!="0.1.263")throw new InvalidOperationException("RS508 version.");
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(additions.Any(x=>files.Contains(x,StringComparer.Ordinal)) || newCommands.Any(x=>commands.Contains(x,StringComparer.Ordinal)))
            throw new InvalidOperationException("RS508 baseline references.");
        chunk["files"]=p.Json.StringArray(files.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Concat(newCommands).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.264";
    }
    else if(additions.Any(x=>files.Count(y=>y==x)!=1) || newCommands.Any(x=>commands.Count(y=>y==x)!=1) ||
        (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS508 target mismatch.");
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
