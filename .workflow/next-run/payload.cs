using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS519",1,"test: verify retained numerical output allocation experiment","0.1.82",
    priorInvocationFailureCount:0, preparationFailureCount:0, allocatedAttemptFailureCount:0,
    firstPassSucceeded:true, expectedCorrectionMode:false, expectedCorrectionSourceAttempt:null);
p.ProjectPlan.RequireNodeState("M12-W02-C02-T1-R","done");
p.ProjectPlan.RequireNodeState("M12-W02-C02-T1-G","in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.269"),JsonValue.Create("0.1.270"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("src/projects/dw.tools.math.numerics/NumericalMatrices.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("tests/projects/dw.tools.math.numerics.tests/M12NumericalOutputAllocationIntegrationTests.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12IntegratedOutputAllocation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-numerical-output-allocation-integration-rs520.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C02")!;
    string[] additions=["docs/engineering/m12-output-allocation-evidence-rs518.json","docs/planning/decisions/m12-numerical-output-allocation-experiment-verification-rs519.md","docs/planning/decisions/m12-numerical-output-allocation-integration-rs520.md","docs/engineering/ProbeM12IntegratedOutputAllocation.cs","tests/projects/dw.tools.math.numerics.tests/M12NumericalOutputAllocationIntegrationTests.cs"];
    string[] newCommands=["dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-output-allocation-experiment","dotnet run --file docs/engineering/ProbeM12IntegratedOutputAllocation.cs -- --check"];
    const string readiness="RED done; GREEN in progress. RS519 independently verified output allocation eligibility. RS520 integrates exactly the seven qualified patches and qualifies the fresh binary without changing ordered arithmetic or public ownership.";
    const string refinement="Preserve the two previously admitted source deltas, scalar order, immutable storage, shape/work budgets and finite checks. Qualify 25 focused persistent tests, 168 reused bit/refusal cases, 36 ownership/addition cases with eight controls and existing numerical and quantile controls on an audited isolated build. Elementwise SIMD remains a separate hypothesis.";
    var target=(string?)doc["plan_version"]=="0.1.270";
    if(!target && (string?)doc["plan_version"]!="0.1.269")throw new InvalidOperationException("RS520 version.");
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(additions.Any(x=>files.Contains(x,StringComparer.Ordinal)) || newCommands.Any(x=>commands.Contains(x,StringComparer.Ordinal)))
            throw new InvalidOperationException("RS520 baseline references.");
        chunk["files"]=p.Json.StringArray(files.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Concat(newCommands).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.270";
    }
    else if(additions.Any(x=>files.Count(y=>y==x)!=1) || newCommands.Any(x=>commands.Count(y=>y==x)!=1) ||
        (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS520 target mismatch.");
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

