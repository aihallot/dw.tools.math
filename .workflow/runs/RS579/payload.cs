using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS578",2,"test: verify retained modernized regression evidence","0.1.82",priorInvocationFailureCount:1,preparationFailureCount:0,allocatedAttemptFailureCount:1,firstPassSucceeded:false,expectedCorrectionMode:true,expectedCorrectionSourceAttempt:1);
p.ProjectPlan.RequireNodeState("M12-W02-C04-T1-R","done");
p.ProjectPlan.RequireNodeState("M12-W02-C04-T1-G","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.289"),JsonValue.Create("0.1.290"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-aot-modernized-verification-closure-rs579.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C04")!;
    string[] additions=[".aura/workflow/reports/RS577/attempt-001.json",".aura/workflow/reports/RS578/attempt-002.json","docs/engineering/m12-modernized-regression-evidence-rs571.json","docs/planning/decisions/m12-modernized-regression-retained-verification-rs578.md","docs/planning/decisions/m12-aot-modernized-verification-closure-rs579.md"];
    string[] commands=["dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-modernized-final-regression","dotnet run --file docs/planning/ValidateMath20Admission.cs -- --m12-aot-modernized-verification-closure"];
    const string readiness="RS578 independently verified retained regression evidence after one allocated failure. RS579 targets native VERIFY, task and C04 completion; canonical lifecycle reconciliation follows durable delivery.";
    const string refinement="Preserve 24 assembly identities, 15 TRX identities, 140 focused and 2755 full passing tests, five admitted improvements, thirteen diagnostic package candidates, scoped API and Discovery parity, and bounded win-x64 source-consumer AOT/trimming observations. Preserve four failure events from RS574, RS575 and RS578, retained evidence limitations and all rejected or deferred candidates. No new measurement, replay, production change, publication or broader compatibility claim.";
    var paths=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var oldCommands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if((string?)doc["plan_version"]=="0.1.289")
    {
        if(additions.Any(x=>paths.Contains(x,StringComparer.Ordinal)) || commands.Any(x=>oldCommands.Contains(x,StringComparer.Ordinal)))
            throw new InvalidOperationException("RS579 canonical baseline mismatch.");
        chunk["files"]=p.Json.StringArray(paths.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(oldCommands.Concat(commands).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.290";
    }
    else if((string?)doc["plan_version"]!="0.1.290" || additions.Any(x=>paths.Count(y=>y==x)!=1) ||
        commands.Any(x=>oldCommands.Count(y=>y==x)!=1) || (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS579 canonical target mismatch.");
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
p.ProjectPlan.ConvergeNodeToDone("M12-W02-C04-T1-V");
p.ProjectPlan.ConvergeNodeToDone("M12-W02-C04-T1");
p.ProjectPlan.ConvergeNodeToDone("M12-W02-C04");
return p.Complete();
