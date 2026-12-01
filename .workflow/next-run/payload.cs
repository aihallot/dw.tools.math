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
    var files=chunk["files"]!.AsArray();
    var commands=chunk["commands"]!.AsArray();
    var target=(string?)doc["plan_version"]=="0.1.281";
    if(!target && (string?)doc["plan_version"]!="0.1.280") throw new InvalidOperationException("RS556 version.");
    void Add(JsonArray array,string value)
    {
        if(array.Any(x=>(string?)x==value)) return;
        if(target) throw new InvalidOperationException("RS556 target missing "+value);
        array.Add(JsonValue.Create(value));
    }
    for(int n=540;n<=555;n++)
    {
        int attempt=n==543?3:n==542||n==548?2:1;
        string path=$".aura/workflow/reports/RS{n}/attempt-{attempt:000}.json";
        var receipt=JsonNode.Parse(File.ReadAllText(Path.Combine(p.RepositoryRoot,path)))!;
        foreach(var file in receipt["changedPaths"]!.AsArray()) Add(files,(string)file!);
        foreach(var v in receipt["validations"]!.AsArray())
            Add(commands,(string)v!["FileName"]!+" "+string.Join(" ",v["Arguments"]!.AsArray().Select(x=>(string)x!)));
        Add(files,path);
    }
    Add(files,"docs/planning/decisions/m12-ir-codecs-language-green-closure-rs556.md");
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
