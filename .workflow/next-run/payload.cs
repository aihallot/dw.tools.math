using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS555",1,"test: verify retained integrated JSON encoding measurements","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12-W02-C03","in-progress");
p.ProjectPlan.RequireNodeState("M12-W02-C03-T1","in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.280"),JsonValue.Create("0.1.281"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-ir-codecs-language-green-closure-rs556.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C03")!;
    string[] additions=[ 
        "docs/engineering/VerifyM12RetainedBenchmark.cs",
        "docs/engineering/m12-union-evidence-rs539.json",
        "docs/planning/decisions/m12-union-retained-verification-rs540.md",
        ".aura/workflow/reports/RS540/attempt-001.json",
        "docs/engineering/ProbeM12UnionComparison.cs",
        "docs/engineering/fixtures/M12UnionComparisonCorpus.cs",
        "docs/planning/decisions/m12-union-scalar-comparison-rs541.md",
        ".aura/workflow/reports/RS541/attempt-001.json",
        "docs/engineering/m12-union-comparison-evidence-rs541.json",
        "docs/planning/decisions/m12-union-comparison-retained-verification-rs542.md",
        ".aura/workflow/reports/RS542/attempt-002.json",
        "docs/engineering/ProbeM12SourceGeneratedJson.cs",
        "docs/engineering/fixtures/M12SourceGeneratedJsonCorpus.cs",
        "docs/planning/decisions/m12-source-generated-json-experiment-rs543.md",
        ".aura/workflow/reports/RS543/attempt-003.json",
        "docs/engineering/m12-source-generated-json-evidence-rs543.json",
        "docs/planning/decisions/m12-source-generated-json-retained-verification-rs544.md",
        ".aura/workflow/reports/RS544/attempt-001.json",
        "docs/engineering/ProbeM12DirectGeneratedJson.cs",
        "docs/engineering/fixtures/M12DirectGeneratedJsonCorpus.cs",
        "docs/planning/decisions/m12-direct-generated-json-experiment-rs545.md",
        ".aura/workflow/reports/RS545/attempt-001.json",
        "docs/engineering/m12-direct-generated-json-evidence-rs545.json",
        "docs/planning/decisions/m12-direct-generated-json-retained-verification-rs546.md",
        ".aura/workflow/reports/RS546/attempt-001.json",
        "docs/engineering/ProbeM12DirectGeneratedJsonMeasurement.cs",
        "docs/engineering/fixtures/M12DirectGeneratedJsonMeasurement.cs",
        "docs/planning/decisions/m12-direct-generated-json-measurement-rs547.md",
        ".aura/workflow/reports/RS547/attempt-001.json",
        "docs/engineering/m12-direct-generated-json-measurement-evidence-rs547.json",
        "docs/planning/decisions/m12-direct-generated-json-measurement-verification-rs548.md",
        ".aura/workflow/reports/RS548/attempt-002.json",
        "docs/engineering/ProbeM12DirectGeneratedJsonBoundaries.cs",
        "docs/engineering/fixtures/M12DirectGeneratedJsonBoundaries.cs",
        "docs/planning/decisions/m12-direct-generated-json-boundaries-rs549.md",
        ".aura/workflow/reports/RS549/attempt-001.json",
        "docs/engineering/m12-direct-generated-json-boundaries-evidence-rs549.json",
        "docs/planning/decisions/m12-direct-generated-json-boundaries-verification-rs550.md",
        ".aura/workflow/reports/RS550/attempt-001.json",
        "src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs",
        "docs/planning/decisions/m12-direct-generated-json-admission-rs551.md",
        "src/projects/dw.tools.math.ir/IrCanonicalJsonWire.cs",
        "tests/projects/dw.tools.math.ir.tests/M12DirectGeneratedJsonTests.cs",
        ".aura/workflow/reports/RS551/attempt-001.json",
        "docs/engineering/ProbeM12IntegratedGeneratedJson.cs",
        "docs/planning/decisions/m12-integrated-generated-json-rs552.md",
        ".aura/workflow/reports/RS552/attempt-001.json",
        "docs/engineering/m12-integrated-generated-json-evidence-rs552.json",
        "docs/planning/decisions/m12-integrated-generated-json-verification-rs553.md",
        ".aura/workflow/reports/RS553/attempt-001.json",
        "docs/engineering/ProbeM12IntegratedGeneratedJsonMeasurement.cs",
        "docs/planning/decisions/m12-integrated-generated-json-measurement-rs554.md",
        ".aura/workflow/reports/RS554/attempt-001.json",
        "docs/engineering/m12-integrated-generated-json-measurement-evidence-rs554.json",
        "docs/planning/decisions/m12-integrated-generated-json-measurement-verification-rs555.md",
        ".aura/workflow/reports/RS555/attempt-001.json",
        "docs/planning/decisions/m12-ir-codecs-language-green-closure-rs556.md"
    ];
    string[] commandAdditions=[ 
        "dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-union-representation",
        "dotnet run --file docs/engineering/ProbeM12UnionComparison.cs -- --check",
        "dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-union-comparison",
        "dotnet run --file docs/engineering/ProbeM12SourceGeneratedJson.cs -- --check",
        "dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-source-generated-json",
        "dotnet run --file docs/engineering/ProbeM12DirectGeneratedJson.cs -- --check",
        "dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-direct-generated-json",
        "dotnet run --file docs/engineering/ProbeM12DirectGeneratedJsonMeasurement.cs -- --check",
        "dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-direct-generated-json-measurement",
        "dotnet run --file docs/engineering/ProbeM12DirectGeneratedJsonBoundaries.cs -- --check",
        "dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-direct-generated-json-boundaries",
        "dotnet test tests/projects/dw.tools.math.ir.tests/dw.tools.math.ir.tests.csproj -c Release -p:RestoreLockedMode=true -p:NuGetAudit=true",
        "dotnet run --file docs/engineering/ProbeM12IntegratedGeneratedJson.cs -- --check",
        "dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-integrated-generated-json",
        "dotnet run --file docs/engineering/ProbeM12IntegratedGeneratedJsonMeasurement.cs -- --check",
        "dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check-integrated-generated-json-measurement"
    ];
    var target=(string?)doc["plan_version"]=="0.1.281";
    if(!target && (string?)doc["plan_version"]!="0.1.280") throw new InvalidOperationException("RS556 version.");
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(target)
    {
        if(additions.Any(x=>files.Count(y=>y==x)!=1) || commandAdditions.Any(x=>commands.Count(y=>y==x)!=1))
            throw new InvalidOperationException("RS556 target references mismatch.");
    }
    else
    {
        chunk["files"]=p.Json.StringArray(files.Concat(additions).Distinct(StringComparer.Ordinal).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Concat(commandAdditions).Distinct(StringComparer.Ordinal).ToArray());
    }
    const string readiness="RS540 through RS555 independently qualify the union rejection and integrated source-generated canonical JSON encoding. RS556 targets native GREEN completion and VERIFY readiness; canonical lifecycle reconciliation follows durable delivery.";
    const string refinement="Retain record IR; admit the qualified integrated source-generated canonical JSON encoder only. Preserve canonical bytes, hashes, refusal semantics, exact IEEE representations and splitmix64/v1 transformations and checkpoints. Closed hierarchy syntax remains rejected; Decimal and Complex remain distinct complementary domains. Integrated performance measurements are single-process diagnostics, not universal guarantees. Native AOT and trimming remain C04.";
    if(target && ((string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement))
        throw new InvalidOperationException("RS556 target mismatch.");
    chunk["readiness"]=readiness;
    chunk["refinement"]=refinement;
    doc["plan_version"]="0.1.281";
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
p.ProjectPlan.RequireNodeState("M12-W02-C03-T1-R","done");
p.ProjectPlan.ConvergeNodeToDone("M12-W02-C03-T1-G");
p.ProjectPlan.TransitionNode("M12-W02-C03-T1-V","not-ready","ready");
return p.Complete();
