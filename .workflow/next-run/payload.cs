using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS537",1,"test: verify retained stable SDK feature evidence","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12-W02-C03","in-progress");
p.ProjectPlan.RequireNodeState("M12-W02-C03-T1","in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.278"),JsonValue.Create("0.1.279"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-ir-codecs-language-red-closure-rs538.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C03")!;
    string[] additions=["docs/engineering/m12-splitmix64-evidence-rs534.json","docs/planning/decisions/m12-splitmix64-retained-verification-rs535.md","docs/engineering/ProbeM12StableSdkFeatures.cs","docs/planning/decisions/m12-stable-sdk-feature-red-rs536.md","docs/engineering/m12-sdk-feature-evidence-rs536.json","docs/planning/decisions/m12-stable-sdk-retained-verification-rs537.md","docs/planning/decisions/m12-ir-codecs-language-red-closure-rs538.md"];
    string[] newCommands=["dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-splitmix64-baseline","dotnet run --file docs/engineering/ProbeM12StableSdkFeatures.cs -- --check","dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-stable-sdk-features"];
    const string readiness="RS531, RS533, RS535 and RS537 independently verified canonical IR, codecs, SplitMix64 and stable SDK feature baselines. RS538 targets native RED completion and GREEN readiness; canonical lifecycle reconciliation follows durable delivery. No candidate is admitted.";
    const string refinement="Investigate C# 15 union representation first in isolation with exact canonical IR bytes and hashes, scope and restrictions, typed refusals, public API and Discovery compatibility, and measured allocations and latency. Investigate source-generated JSON separately with strict guards, graph limits and canonical order unchanged. Defer closed hierarchy syntax pending precise feasibility; decimal and complex are distinct domains, IEEE bits remain unchanged, and Random inventory does not authorize replacing splitmix64/v1. Require independent evidence before integration.";
    var target=(string?)doc["plan_version"]=="0.1.279";
    if(!target && (string?)doc["plan_version"]!="0.1.278")throw new InvalidOperationException("RS538 version.");
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(additions.Any(x=>files.Contains(x,StringComparer.Ordinal)) || newCommands.Any(x=>commands.Contains(x,StringComparer.Ordinal)))
            throw new InvalidOperationException("RS538 baseline references.");
        chunk["files"]=p.Json.StringArray(files.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Concat(newCommands).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.279";
    }
    else if(additions.Any(x=>files.Count(y=>y==x)!=1) || newCommands.Any(x=>commands.Count(y=>y==x)!=1) ||
        (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS538 target mismatch.");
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
p.ProjectPlan.ConvergeNodeToDone("M12-W02-C03-T1-R");
p.ProjectPlan.TransitionNode("M12-W02-C03-T1-G","not-ready","ready");
return p.Complete();
