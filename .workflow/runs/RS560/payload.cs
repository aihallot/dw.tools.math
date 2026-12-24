using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS559",1,"test: qualify scoped IR codecs and random API Discovery compatibility","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12-W02-C02","done");
p.ProjectPlan.RequireNodeState("M12-W02-C03-T1-R","done");
p.ProjectPlan.RequireNodeState("M12-W02-C03-T1-G","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.282"),JsonValue.Create("0.1.283"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-ir-codecs-language-verification-closure-rs560.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C03")!;
    string[] additions=["docs/planning/decisions/m12-integrated-codecs-random-verification-rs558.md","docs/engineering/ProbeM12QuantitiesCompatibility.cs","docs/planning/decisions/m12-ir-codecs-random-api-discovery-verification-rs559.md",".aura/workflow/reports/RS558/attempt-001.json",".aura/workflow/reports/RS559/attempt-001.json","docs/planning/decisions/m12-ir-codecs-language-verification-closure-rs560.md"];
    string[] commands=["dotnet test tests/projects/dw.tools.math.codecs.tests/dw.tools.math.codecs.tests.csproj -c Release -p:RestoreLockedMode=true -p:NuGetAudit=true","dotnet test tests/projects/dw.tools.math.statistics.tests/dw.tools.math.statistics.tests.csproj -c Release -p:RestoreLockedMode=true -p:NuGetAudit=true --filter FullyQualifiedName~M3W02C03T1Tests.|FullyQualifiedName~M3W02C03T1RedTests.|FullyQualifiedName~M3W02C03T2Tests.|FullyQualifiedName~M3W02C03T2RedTests.|FullyQualifiedName~M9W01C01BoundedSamplingTests.","dotnet run --file docs/engineering/ProbeM12QuantitiesCompatibility.cs -- --check-retained-c03-compatibility"];
    const string readiness="RS558 and RS559 establish integrated contract and scoped API/Discovery verification. RS560 targets native Verification, task and C03 completion. Canonical lifecycle reconciliation follows the durable receipt; C04 Native AOT/trimming remains separate.";
    const string refinement="Preserve the record IR and integrated source-generated canonical JSON encoder. 476 passing tests, 73 exported types and 1077 visible surface entries with zero differences are accounted for. Preserve four existing Discovery capabilities and zero BrokerReady entries. No complete API, ABI, universal performance or publication claim.";
    var paths=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var oldCommands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if((string?)doc["plan_version"]=="0.1.282")
    {
        if(additions.Any(x=>paths.Contains(x,StringComparer.Ordinal)) || commands.Any(x=>oldCommands.Contains(x,StringComparer.Ordinal)))
            throw new InvalidOperationException("RS560 canonical baseline mismatch.");
        chunk["files"]=p.Json.StringArray(paths.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(oldCommands.Concat(commands).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.283";
    }
    else if((string?)doc["plan_version"]!="0.1.283" || additions.Any(x=>paths.Count(y=>y==x)!=1) ||
        commands.Any(x=>oldCommands.Count(y=>y==x)!=1) || (string?)chunk["readiness"]!=readiness ||
        (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS560 canonical target mismatch.");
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
p.ProjectPlan.ConvergeNodeToDone("M12-W02-C03-T1-V");
p.ProjectPlan.ConvergeNodeToDone("M12-W02-C03-T1");
p.ProjectPlan.ConvergeNodeToDone("M12-W02-C03");
return p.Complete();
