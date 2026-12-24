using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS527",1,"test: qualify scoped kernel API and Discovery compatibility","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12-W02-C01","done");
p.ProjectPlan.RequireNodeState("M12-W02-C02-T1-R","done");
p.ProjectPlan.RequireNodeState("M12-W02-C02-T1-G","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.273"),JsonValue.Create("0.1.274"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-kernels-verification-closure-rs528.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C02")!;
    string[] additions=["docs/engineering/m12-integrated-kernels-evidence-rs525.json","docs/planning/decisions/m12-integrated-kernels-retained-verification-rs526.md","docs/planning/decisions/m12-kernel-api-discovery-verification-rs527.md","docs/engineering/ProbeM12QuantitiesCompatibility.cs","docs/planning/decisions/m12-kernels-verification-closure-rs528.md"];
    string[] commands=["dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-integrated-kernels","dotnet run --file docs/engineering/ProbeM12QuantitiesCompatibility.cs -- --check-retained-kernel-compatibility"];
    const string readiness="RS526 and RS527 establish independent combined kernel and scoped API/Discovery verification. RS528 targets native Verification, task and C02 completion. Canonical lifecycle reconciliation follows the durable receipt; C03 IR, codecs and language modernization remains separate.";
    const string refinement="Eight measured dispositions, three admitted source deltas, 76 combined inputs, 37 passing focused tests, 2416 corpus cases, seven binary identities, 41 exported types and 577 surface entries with zero differences are accounted for. Preserve four existing Discovery capabilities and zero BrokerReady entries. No complete API, ABI, global performance or publication claim.";
    var paths=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var oldCommands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if((string?)doc["plan_version"]=="0.1.273")
    {
        if(additions.Any(x=>paths.Contains(x,StringComparer.Ordinal)) || commands.Any(x=>oldCommands.Contains(x,StringComparer.Ordinal)))
            throw new InvalidOperationException("RS528 canonical baseline mismatch.");
        chunk["files"]=p.Json.StringArray(paths.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(oldCommands.Concat(commands).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.274";
    }
    else if((string?)doc["plan_version"]!="0.1.274" || additions.Any(x=>paths.Count(y=>y==x)!=1) ||
        commands.Any(x=>oldCommands.Count(y=>y==x)!=1) || (string?)chunk["readiness"]!=readiness ||
        (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS528 canonical target mismatch.");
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
p.ProjectPlan.ConvergeNodeToDone("M12-W02-C02-T1-V");
p.ProjectPlan.ConvergeNodeToDone("M12-W02-C02-T1");
p.ProjectPlan.ConvergeNodeToDone("M12-W02-C02");
return p.Complete();
