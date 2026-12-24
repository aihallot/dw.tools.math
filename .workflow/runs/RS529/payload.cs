using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS528",1,"chore: close bounded numerical and statistical kernel verification","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12-W02","in-progress");
p.ProjectPlan.RequireNodeState("M12-W02-C02","done");
p.ProjectPlan.RequireNodeState("M12-W02-C02-T1","done");
p.ProjectPlan.RequireNodeState("M12-W02-C02-T1-V","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.274"),JsonValue.Create("0.1.275"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-ir-codecs-language-red-readiness-rs529.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var previous=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C02")!;
    var task=previous["tasks"]!.AsArray().Single()!;
    var verify=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C02-T1-V")!;
    var next=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C03")!;
    const string receipt=".aura/workflow/reports/RS528/attempt-001.json";
    const string addition="docs/planning/decisions/m12-ir-codecs-language-red-readiness-rs529.md";
    const string oldReadiness="C02 completed by durable RS528: eight measured hypotheses, three verified integrations, four rejections and one design-only result. The combined 37 focused tests, four corpus identities and 577 scoped surface entries are qualified; all lifecycle levels are reconciled. No global performance or publication claim.";
    const string readiness="RS529 reconciles C02 closure and targets native C03 RED readiness. Begin with a current-source math-ir/1 canonical byte, hash and refusal baseline; canonical C03 lifecycle remains planned until readiness is delivered. No candidate is admitted.";
    const string refinement="Reuse IrModel, IrCanonicalJsonCodec, IrCanonicalJsonGuard, IrCanonicalHashes and existing IR boundary tests. First pin exact canonical bytes and semantic/presentation digests, signed-zero and finite IEEE bits, exact rational and scope identity, malformed and oversized input refusals. Separately qualify codecs and SplitMix64 vectors/checkpoints, then probe stable SDK11/C#15 language and BCL features in isolated projects; admit only measured or explicitly justified compatible changes.";
    var target=(string?)doc["plan_version"]=="0.1.275";
    if(!target && (string?)doc["plan_version"]!="0.1.274")throw new InvalidOperationException("RS529 version.");
    foreach(var node in new[]{previous,task,verify})
    {
        var evidence=node["evidence"]!.AsArray();
        if((string?)node["status"]!=(target?"done":"in_progress") ||
            (target?evidence.Count!=1 || (string?)evidence[0]!=receipt:evidence.Count!=0))
            throw new InvalidOperationException("RS529 C02 lifecycle mismatch.");
        if(!target){node["status"]="done";node["evidence"]=p.Json.StringArray(new[]{receipt});}
    }
    var files=next["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    if((string?)next["status"]!="planned" || next["commands"]!.AsArray().Count!=0)
        throw new InvalidOperationException("RS529 C03 baseline.");
    if(!target)
    {
        if(files.Length!=0)throw new InvalidOperationException("RS529 baseline files.");
        previous["readiness"]=oldReadiness;
        next["files"]=p.Json.StringArray(new[]{addition});
        next["readiness"]=readiness;
        next["refinement"]=refinement;
        doc["plan_version"]="0.1.275";
    }
    else if(files.Length!=1 || files[0]!=addition || (string?)previous["readiness"]!=oldReadiness ||
        (string?)next["readiness"]!=readiness || (string?)next["refinement"]!=refinement)
        throw new InvalidOperationException("RS529 target mismatch.");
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
p.ProjectPlan.TransitionNode("M12-W02-C03","not-ready","ready");
p.ProjectPlan.TransitionNode("M12-W02-C03-T1","not-ready","ready");
p.ProjectPlan.TransitionNode("M12-W02-C03-T1-R","not-ready","ready");
return p.Complete();
