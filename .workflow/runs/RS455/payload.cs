using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS454", 1, "test: establish M12 compatibility budget RED", "0.1.82", 0, 0, 0, true);
p.ProjectPlan.RequireNodeState("M10", "done");
p.ProjectPlan.RequireNodeState("M11", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C02", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C03", "in-progress");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1", "in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.217"), JsonValue.Create("0.1.218"));
p.Require.JsonValueEquals("docs/workflow/manifest.json", "/guidanceVersion", JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/m12-compatibility-red-evidence-rs454.json"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-compatibility-red-closure-rs455.md"));
p.Json.EditObject("docs/planning/backlog.json", doc =>
{
    var c455=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03")!;
    var task455=c455["tasks"]!.AsArray().Single()!;
    var red455=task455["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03-T1-R")!;
    var green455=task455["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03-T1-G")!;
    bool target455=(string?)doc["plan_version"]=="0.1.218";
    if(!target455 && (string?)doc["plan_version"]!="0.1.217") throw new InvalidOperationException("RS455 canonical version.");
    foreach(var entry455 in new[]{c455,task455,red455})
    {
        if((string?)entry455["status"]!=(target455?"in_progress":"ready") || entry455["evidence"]!.AsArray().Count!=0)
            throw new InvalidOperationException("RS455 activation reconciliation.");
        entry455["status"]="in_progress";
    }
    if((string?)green455["status"]!="planned" || green455["evidence"]!.AsArray().Count!=0)
        throw new InvalidOperationException("RS455 GREEN canonical baseline.");
    var prior455=c455["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var additions455=new[]{"docs/planning/decisions/m12-compatibility-red-closure-rs455.md","docs/engineering/m12-compatibility-red-evidence-rs454.json"};
    if(target455)
    {
        if(additions455.Any(x=>prior455.Count(y=>y==x)!=1) ||
            (string?)c455["refinement"]!="RS454 first-pass binary oracle confirmed two exact multiplication budget defects: magnitude 49 is accepted at maxBits=5 where the limit is 31, for both numerator and denominator. Existing in-budget exact arithmetic, typed Int64 and finite streaming refusal controls passed. RS455 reconciles RED activation and targets RED closure and GREEN readiness. GREEN must repair the minimum bounded multiplication path and qualify compatibility without widening budgets." || (string?)c455["readiness"]!="RS454 durable RED evidence reconciled. RS455 targets native RED completion and GREEN readiness; canonical lifecycle reconciliation awaits its durable receipt. Product repair, broader compatibility, API and documentation consolidation remain pending.")
            throw new InvalidOperationException("RS455 canonical target.");
    }
    else
    {
        if(additions455.Any(x=>prior455.Contains(x,StringComparer.Ordinal)))
            throw new InvalidOperationException("RS455 unexpected preexisting material.");
        c455["files"]=p.Json.StringArray(prior455.Concat(additions455).ToArray());
        c455["refinement"]="RS454 first-pass binary oracle confirmed two exact multiplication budget defects: magnitude 49 is accepted at maxBits=5 where the limit is 31, for both numerator and denominator. Existing in-budget exact arithmetic, typed Int64 and finite streaming refusal controls passed. RS455 reconciles RED activation and targets RED closure and GREEN readiness. GREEN must repair the minimum bounded multiplication path and qualify compatibility without widening budgets.";
        c455["readiness"]="RS454 durable RED evidence reconciled. RS455 targets native RED completion and GREEN readiness; canonical lifecycle reconciliation awaits its durable receipt. Product repair, broader compatibility, API and documentation consolidation remain pending.";
        doc["plan_version"]="0.1.218";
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
p.ProjectPlan.ConvergeNodeToDone("M12-W01-C03-T1-R");
p.ProjectPlan.TransitionNode("M12-W01-C03-T1-G", "not-ready", "ready");
return p.Complete();
