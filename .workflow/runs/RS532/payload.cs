using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS531",1,"test: verify retained canonical IR baseline","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12-W02","in-progress");
p.ProjectPlan.RequireNodeState("M12-W02-C02","done");
p.ProjectPlan.RequireNodeState("M12-W02-C03-T1-R","in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.276"),JsonValue.Create("0.1.277"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12CodecsBaseline.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/m12-codecs-protocol-rs532.json"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-codecs-red-baseline-rs532.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C03")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var red=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C03-T1-R")!;
    if(new[]{chunk,task,red}.Any(x=>(string?)x["status"]!="in_progress" || x["evidence"]!.AsArray().Count!=0))
        throw new InvalidOperationException("RS532 canonical lifecycle.");
    string[] additions=["docs/engineering/m12-ir-canonical-evidence-rs530.json","docs/planning/decisions/m12-ir-canonical-retained-verification-rs531.md","docs/planning/decisions/m12-codecs-red-baseline-rs532.md","docs/engineering/m12-codecs-protocol-rs532.json","docs/engineering/ProbeM12CodecsBaseline.cs"];
    string[] newCommands=["dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-ir-canonical-baseline","dotnet run --file docs/engineering/ProbeM12CodecsBaseline.cs -- --check"];
    const string readiness="C03 RED in progress. RS531 independently verified the canonical IR baseline. RS532 qualifies the current-source display and interoperability codecs; SplitMix64 and stable SDK feature probes remain separate.";
    const string refinement="Reuse 23 verified IR/Quantities/build inputs, 11 historical codec source/build inputs and 18 historical codec test inputs. Qualify 350 tests in 16 classes, four binary identities, eight literal representation cases, five typed refusals and three negative controls on an isolated locked audited net11 graph. Retain raw serialization without claiming general inverse typography.";
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if((string?)doc["plan_version"]=="0.1.276")
    {
        if(additions.Any(x=>files.Contains(x,StringComparer.Ordinal)) || newCommands.Any(x=>commands.Contains(x,StringComparer.Ordinal)))
            throw new InvalidOperationException("RS532 baseline references.");
        chunk["files"]=p.Json.StringArray(files.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Concat(newCommands).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.277";
    }
    else if((string?)doc["plan_version"]!="0.1.277" || additions.Any(x=>files.Count(y=>y==x)!=1) ||
        newCommands.Any(x=>commands.Count(y=>y==x)!=1) || (string?)chunk["readiness"]!=readiness ||
        (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS532 target mismatch.");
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
