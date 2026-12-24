using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS481",1,"test: verify rational cross-cancellation rejection","0.1.82",2,2,0,false);
p.ProjectPlan.RequireNodeState("M12-W02-C01-T1-R","done");
p.ProjectPlan.RequireNodeState("M12-W02-C01-T1-G","in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.244"),JsonValue.Create("0.1.245"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-span-parsing-experiment-rs482.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12RationalSpanParsing.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/fixtures/M12RationalSpanParsingCorpus.cs"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C01")!;
    const string readiness="RS481 independently verified the rejected multiplication experiment. RS482 qualifies an isolated invariant fraction and mixed-number span parsing candidate; production source remains unchanged and GREEN remains in progress.";
    const string refinement="Compare isolated baseline and candidate builds using the pinned RS478 workloads, 1578 exact legacy parser differential cases per build and three alternating process pairs. Require at least 25% median allocation reduction for both parsing targets and no material latency or allocation regression in either target or the two decimal workloads.";
    const string command="dotnet run --file docs/engineering/ProbeM12RationalSpanParsing.cs -- --check";
    string[] additions=["docs/planning/decisions/m12-span-parsing-experiment-rs482.md","docs/engineering/ProbeM12RationalSpanParsing.cs","docs/engineering/fixtures/M12RationalSpanParsingCorpus.cs"];
    var target=(string?)doc["plan_version"]=="0.1.245";
    if(!target && (string?)doc["plan_version"]!="0.1.244")throw new InvalidOperationException("RS482 version.");
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(additions.Any(x=>files.Contains(x,StringComparer.Ordinal)) || commands.Contains(command,StringComparer.Ordinal))
            throw new InvalidOperationException("RS482 baseline references.");
        chunk["files"]=p.Json.StringArray(files.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Append(command).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.245";
    }
    else if(additions.Any(x=>files.Count(y=>y==x)!=1) || commands.Count(x=>x==command)!=1 ||
        (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS482 canonical target mismatch.");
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
return p.Complete();
