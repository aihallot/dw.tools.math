using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS529",1,"chore: ready IR codecs and language modernization RED","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12-W02","in-progress");
p.ProjectPlan.RequireNodeState("M12-W02-C02","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.275"),JsonValue.Create("0.1.276"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12IrCanonicalBaseline.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/m12-ir-canonical-protocol-rs530.json"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-ir-canonical-red-baseline-rs530.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C03")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var red=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C03-T1-R")!;
    string[] additions=["docs/planning/decisions/m12-ir-canonical-red-baseline-rs530.md","docs/engineering/m12-ir-canonical-protocol-rs530.json","docs/engineering/ProbeM12IrCanonicalBaseline.cs"];
    const string command="dotnet run --file docs/engineering/ProbeM12IrCanonicalBaseline.cs -- --check";
    const string readiness="C03 RED in progress. RS530 qualifies the current-source math-ir/1 canonical byte, hash and typed refusal baseline. Codec, SplitMix64 and stable SDK feature probes remain separate.";
    const string refinement="Reuse the 23 qualified IR/Quantities/build inputs and nine historical IR test inputs. Require 26 exact focused tests, three binary identities, 13 independent literal cases with five historical fixtures, 13 typed refusals and three negative controls on an isolated locked audited net11 graph. No timing, production change or candidate admission.";
    var target=(string?)doc["plan_version"]=="0.1.276";
    if(!target && (string?)doc["plan_version"]!="0.1.275")throw new InvalidOperationException("RS530 version.");
    foreach(var node in new[]{chunk,task,red})
    {
        if((string?)node["status"]!=(target?"in_progress":"planned") || node["evidence"]!.AsArray().Count!=0)
            throw new InvalidOperationException("RS530 lifecycle.");
        if(!target)node["status"]="in_progress";
    }
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(additions.Any(x=>files.Contains(x,StringComparer.Ordinal)) || commands.Length!=0)
            throw new InvalidOperationException("RS530 baseline files.");
        chunk["files"]=p.Json.StringArray(files.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(new[]{command});
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.276";
    }
    else if(additions.Any(x=>files.Count(y=>y==x)!=1) || commands.Length!=1 || commands[0]!=command ||
        (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS530 target mismatch.");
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
p.ProjectPlan.TransitionNode("M12-W02-C03","ready","in-progress");
p.ProjectPlan.TransitionNode("M12-W02-C03-T1","ready","in-progress");
p.ProjectPlan.TransitionNode("M12-W02-C03-T1-R","ready","in-progress");
return p.Complete();
