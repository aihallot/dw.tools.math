using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS500",1,"test: verify retained finite numerical kernels RED baseline","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12-W02-C02","in-progress");
p.ProjectPlan.RequireNodeState("M12-W02-C02-T1","in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.259"),JsonValue.Create("0.1.260"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-kernels-red-closure-rs501.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C02")!;
    string[] additions=["docs/engineering/m12-numerical-kernels-evidence-rs499.json","docs/planning/decisions/m12-numerical-kernels-baseline-verification-rs500.md","docs/planning/decisions/m12-kernels-red-closure-rs501.md"];
    const string command="dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-numerical-baseline";
    const string readiness="RS496, RS498 and RS500 independently verified the quantile, moments and finite numerical kernel baselines. RS501 targets native RED completion and GREEN readiness; canonical lifecycle reconciliation follows the durable receipt. Candidate experiments remain isolated.";
    const string refinement="Evaluate finite quantile selection first with bounded fallback to the current sort, including mixed signed zeros and fixed interpolation semantics. Separately compare repeated-query sorting, ordered contiguous numerical access, independent elementwise SIMD and moments merging; retain explicit decisions for all remaining hypotheses. Admit only exact contract parity and predeclared paired material-gain and non-regression criteria.";
    var target=(string?)doc["plan_version"]=="0.1.260";
    if(!target && (string?)doc["plan_version"]!="0.1.259")throw new InvalidOperationException("RS501 version.");
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(additions.Any(x=>files.Contains(x,StringComparer.Ordinal)) || commands.Contains(command,StringComparer.Ordinal))
            throw new InvalidOperationException("RS501 baseline references.");
        chunk["files"]=p.Json.StringArray(files.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Append(command).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.260";
    }
    else if(additions.Any(x=>files.Count(y=>y==x)!=1) || commands.Count(x=>x==command)!=1 ||
        (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS501 target mismatch.");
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
p.ProjectPlan.ConvergeNodeToDone("M12-W02-C02-T1-R");
p.ProjectPlan.TransitionNode("M12-W02-C02-T1-G","not-ready","ready");
return p.Complete();
