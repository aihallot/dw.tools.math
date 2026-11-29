using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS488",1,"test: qualify binary64 decoder forward conversion","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12-W02-C01-T1-R","done");
p.ProjectPlan.RequireNodeState("M12-W02-C01-T1-G","in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.251"),JsonValue.Create("0.1.252"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12QuantitiesCompatibility.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-binary64-decode-integration-rs489.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("src/projects/dw.quantities/ExactBinaryNumber.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("tests/projects/dw.quantities.tests/M12Binary64DecodeIntegrationTests.cs"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C01")!;
    const string readiness="RS488 qualified the exact retained decoder candidate against the historical forward-conversion oracle. RS489 integrates only that decoder method, adds focused persistent tests and qualifies the fresh isolated build; GREEN remains in progress.";
    const string refinement="Preserve the exact RS486 candidate method and all previous numerical contracts. Reconcile the 294 historical inputs and two earlier admitted deltas with only the decoder source delta and one new test file; require 16 focused tests and all 30 forward-oracle markers on the fresh assembly context. Historical probes retain their pinned checkout scope. No global performance or publication claim.";
    const string command="dotnet run --file docs/engineering/ProbeM12QuantitiesCompatibility.cs -- --check-integrated-binary64-decoder";
    const string existingOracle="docs/engineering/ProbeM12QuantitiesCompatibility.cs";
    string[] additions=["docs/planning/decisions/m12-binary64-decode-integration-rs489.md","src/projects/dw.quantities/ExactBinaryNumber.cs","tests/projects/dw.quantities.tests/M12Binary64DecodeIntegrationTests.cs"];
    var target=(string?)doc["plan_version"]=="0.1.252";
    if(!target && (string?)doc["plan_version"]!="0.1.251")throw new InvalidOperationException("RS489 version.");
    var files=chunk["files"]!.AsArray().Select(x=>(string?)x ?? throw new InvalidOperationException("Null file reference.")).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string?)x ?? throw new InvalidOperationException("Null command reference.")).ToArray();
    if(files.Count(x=>x==existingOracle)!=1)throw new InvalidOperationException("RS489 existing oracle reference.");
    if(!target)
    {
        if(additions.Any(x=>files.Contains(x,StringComparer.Ordinal)) || commands.Contains(command,StringComparer.Ordinal))
            throw new InvalidOperationException("RS489 baseline references.");
        chunk["files"]=p.Json.StringArray(files.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Append(command).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.252";
    }
    else if(additions.Any(x=>files.Count(y=>y==x)!=1) || commands.Count(x=>x==command)!=1 ||
        (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS489 canonical target mismatch.");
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
