using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS469",1,"docs: reconcile current net11 operational guidance","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M10","done");
p.ProjectPlan.RequireNodeState("M11","done");
p.ProjectPlan.RequireNodeState("M12-W01-C02","done");
p.ProjectPlan.RequireNodeState("M12-W01-C03","in-progress");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1","in-progress");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1-R","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.232"),JsonValue.Create("0.1.233"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-compatibility-green-closure-rs470.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var green=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03-T1-G")!;
    var verify=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03-T1-V")!;
    if((string?)green["status"]!="in_progress" || (string?)verify["status"]!="planned" ||
        green["evidence"]!.AsArray().Count!=0 || verify["evidence"]!.AsArray().Count!=0) throw new InvalidOperationException("RS470 canonical GREEN boundary.");
    var paths=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    const string addition="docs/planning/decisions/m12-compatibility-green-closure-rs470.md";
    const string readiness="GREEN evidence delivered by RS456 through RS469. RS470 targets native GREEN completion and Verification readiness; canonical lifecycle reconciliation awaits its durable receipt. Independent retained-artifact and bounded acceptance verification remain pending; no publication.";
    const string refinement="RS456 corrected Multiply and RS458 qualified Add with 7776 independent comparisons each. RS459-RS469 qualified bounded compatibility, numerical budgets, six forwarding methods, unchanged admitted Discovery and three current operational documents. RS470 consolidates their durable evidence without replay or wider certification.";
    if((string?)doc["plan_version"]=="0.1.233")
    {
        if(paths.Count(x=>x==addition)!=1 || (string?)chunk["readiness"]!=readiness ||
            (string?)chunk["refinement"]!=refinement) throw new InvalidOperationException("RS470 target mismatch.");
    }
    else
    {
        if((string?)doc["plan_version"]!="0.1.232" || paths.Contains(addition,StringComparer.Ordinal))
            throw new InvalidOperationException("RS470 baseline mismatch.");
        chunk["files"]=p.Json.StringArray(paths.Append(addition).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.233";
    }
});
using (var process = new Process { StartInfo = new ProcessStartInfo
{
    FileName = "dotnet", WorkingDirectory = p.RepositoryRoot, UseShellExecute = false,
    RedirectStandardOutput = true, RedirectStandardError = true
}})
{
    foreach (var arg in new[] { "run", "--file", "docs/planning/ValidatePlan.cs", "--", "--write" }) process.StartInfo.ArgumentList.Add(arg);
    if (!process.Start()) throw new InvalidOperationException("Renderer unavailable.");
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    if (!process.WaitForExit(240000)) { process.Kill(entireProcessTree: true); throw new TimeoutException("Renderer timed out."); }
    var output = stdout.GetAwaiter().GetResult() + "\n" + stderr.GetAwaiter().GetResult();
    Console.WriteLine(output);
    if (process.ExitCode != 0) throw new InvalidOperationException("Renderer failed: " + output);
}
p.ProjectPlan.ConvergeNodeToDone("M12-W01-C03-T1-G");
p.ProjectPlan.TransitionNode("M12-W01-C03-T1-V", "not-ready", "ready");
return p.Complete();
