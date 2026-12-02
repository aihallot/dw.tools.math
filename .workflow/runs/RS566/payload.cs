using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS565",1,"test: verify retained Native AOT and trimming codecs random evidence","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12-W02-C04","in-progress");
p.ProjectPlan.RequireNodeState("M12-W02-C04-T1","in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.285"),JsonValue.Create("0.1.286"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-aot-trimming-red-closure-rs566.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C04")!;
    string[] additions=["docs/engineering/VerifyM12RetainedBenchmark.cs","docs/engineering/m12-aot-ir-evidence-rs562.json","docs/planning/decisions/m12-aot-ir-retained-verification-rs563.md","docs/engineering/ProbeM12AotCodecsRandomConsumer.cs","docs/engineering/fixtures/M12AotCodecsRandomConsumer.cs","docs/planning/decisions/m12-aot-codecs-random-red-baseline-rs564.md","docs/engineering/m12-aot-codecs-random-evidence-rs564.json","docs/planning/decisions/m12-aot-codecs-random-retained-verification-rs565.md",".aura/workflow/reports/RS562/attempt-001.json",".aura/workflow/reports/RS563/attempt-001.json",".aura/workflow/reports/RS564/attempt-001.json",".aura/workflow/reports/RS565/attempt-001.json","docs/planning/decisions/m12-aot-trimming-red-closure-rs566.md"];
    string[] newCommands=["dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-aot-ir-observation","dotnet run --file docs/engineering/ProbeM12AotCodecsRandomConsumer.cs -- --check","dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-aot-codecs-random-observation"];
    const string readiness="RS563 and RS565 independently verified two bounded win-x64 source consumers across managed, trimmed and Native AOT modes. RS566 targets native RED completion and GREEN readiness; canonical lifecycle reconciliation follows durable delivery.";
    const string refinement="Six deployment observations succeeded, with twelve negative controls and fifteen retained lockfile identities for RS564. Preserve the RS562 final lock provenance limitation. Qualify only selected consumer scopes; GREEN should assess explicit support disposition and package/analyzer implications before any production annotation. No blanket compatibility, fresh timing or publication claim.";
    var target=(string?)doc["plan_version"]=="0.1.286";
    if(!target && (string?)doc["plan_version"]!="0.1.285")throw new InvalidOperationException("RS566 version.");
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(additions.Any(x=>files.Contains(x,StringComparer.Ordinal)) || newCommands.Any(x=>commands.Contains(x,StringComparer.Ordinal)))
            throw new InvalidOperationException("RS566 baseline references.");
        chunk["files"]=p.Json.StringArray(files.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Concat(newCommands).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.286";
    }
    else if(additions.Any(x=>files.Count(y=>y==x)!=1) || newCommands.Any(x=>commands.Count(y=>y==x)!=1) ||
        (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS566 target mismatch.");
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
p.ProjectPlan.ConvergeNodeToDone("M12-W02-C04-T1-R");
p.ProjectPlan.TransitionNode("M12-W02-C04-T1-G","not-ready","ready");
return p.Complete();
