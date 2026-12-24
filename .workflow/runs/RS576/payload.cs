using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS575",2,"test: qualify modernized package API and Discovery parity","0.1.82",priorInvocationFailureCount:2,preparationFailureCount:1,allocatedAttemptFailureCount:1,firstPassSucceeded:false,expectedCorrectionMode:true,expectedCorrectionSourceAttempt:1);
p.ProjectPlan.RequireNodeState("M12-W02-C04","in-progress");
p.ProjectPlan.RequireNodeState("M12-W02-C04-T1","in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.287"),JsonValue.Create("0.1.288"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-aot-modernized-green-closure-rs576.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk576=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C04")!;
    string[] additions576=[
        ".aura/workflow/reports/RS567/attempt-001.json",
        "docs/engineering/m12-aot-analyzer-evidence-rs567.json",
        "docs/planning/decisions/m12-aot-analyzer-retained-verification-rs568.md",
        ".aura/workflow/reports/RS568/attempt-001.json",
        "docs/planning/decisions/m12-aot-trimming-support-disposition-rs569.md",
        ".aura/workflow/reports/RS569/attempt-001.json",
        "docs/engineering/ProbeM12ModernizedFragileRegression.cs",
        "docs/planning/decisions/m12-modernized-fragile-regression-rs570.md",
        ".aura/workflow/reports/RS570/attempt-001.json",
        "docs/engineering/ProbeM12ModernizedFullRegression.cs",
        "docs/planning/decisions/m12-modernized-full-regression-rs571.md",
        ".aura/workflow/reports/RS571/attempt-001.json",
        "docs/planning/decisions/m12-modernized-performance-comparison-rs572.md",
        ".aura/workflow/reports/RS572/attempt-001.json",
        "docs/engineering/ProbeM12ModernizedPackageCandidates.cs",
        "docs/planning/decisions/m12-modernized-package-candidates-rs573.md",
        ".aura/workflow/reports/RS573/attempt-001.json",
        "docs/engineering/m12-modernized-package-evidence-rs573.json",
        "docs/planning/decisions/m12-modernized-package-retained-verification-rs574.md",
        ".aura/workflow/reports/RS574/attempt-002.json",
        "docs/engineering/ProbeM12QuantitiesCompatibility.cs",
        "docs/planning/decisions/m12-modernized-candidate-compatibility-rs575.md",
        ".aura/workflow/reports/RS575/attempt-002.json",
        "docs/planning/decisions/m12-aot-modernized-green-closure-rs576.md"
    ];
    string[] commandAdditions576=[
        "dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-aot-analyzer-observation",
        "dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-aot-support-disposition",
        "dotnet run --file docs/engineering/ProbeM12ModernizedFragileRegression.cs -- --check",
        "dotnet run --file docs/engineering/ProbeM12ModernizedFullRegression.cs -- --check",
        "dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-modernized-performance-comparison",
        "dotnet run --file docs/engineering/ProbeM12ModernizedPackageCandidates.cs -- --check",
        "dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-modernized-package-candidates",
        "dotnet run --file docs/engineering/ProbeM12QuantitiesCompatibility.cs -- --check-modernized-candidate-compatibility"
    ];
    var target576=(string?)doc["plan_version"]=="0.1.288";
    if(!target576&&(string?)doc["plan_version"]!="0.1.287")throw new InvalidOperationException("RS576 version.");
    var files576=chunk576["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands576=chunk576["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(target576)
    {
        if(additions576.Any(x=>files576.Count(y=>y==x)!=1)||commandAdditions576.Any(x=>commands576.Count(y=>y==x)!=1))
            throw new InvalidOperationException("RS576 target references mismatch.");
    }
    else
    {
        chunk576["files"]=p.Json.StringArray(files576.Concat(additions576).Distinct(StringComparer.Ordinal).ToArray());
        chunk576["commands"]=p.Json.StringArray(commands576.Concat(commandAdditions576).Distinct(StringComparer.Ordinal).ToArray());
    }
    const string readiness576="RS567 through RS575 qualify the bounded AOT and trimming disposition, modernized net11 baseline, retained performance, isolated package identities and scoped API/Discovery parity. RS576 targets native GREEN completion and VERIFY readiness; canonical lifecycle reconciliation follows durable delivery.";
    const string refinement576="Preserve the five admitted improvements and rejected candidates, 2755 passing regression tests, thirteen diagnostic package identities and scoped reflection parity. Keep AOT/trimming support bounded to selected win-x64 source consumers; no package-consumer or blanket annotation claim. No new measurements, production changes, publication or broader compatibility guarantee.";
    if(target576&&((string?)chunk576["readiness"]!=readiness576||(string?)chunk576["refinement"]!=refinement576))
        throw new InvalidOperationException("RS576 target mismatch.");
    chunk576["readiness"]=readiness576;
    chunk576["refinement"]=refinement576;
    doc["plan_version"]="0.1.288";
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
p.ProjectPlan.RequireNodeState("M12-W02-C04-T1-R","done");
p.ProjectPlan.ConvergeNodeToDone("M12-W02-C04-T1-G");
p.ProjectPlan.TransitionNode("M12-W02-C04-T1-V","not-ready","ready");
return p.Complete();
