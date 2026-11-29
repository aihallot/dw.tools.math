using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS449", 1, "feat: qualify M12 executable benchmark measurements", "0.1.82", 1, 1, 0, false);
p.ProjectPlan.RequireNodeState("M10", "done");
p.ProjectPlan.RequireNodeState("M11", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-A", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-B", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-C", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01", "done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.212"), JsonValue.Create("0.1.213"));
p.Require.JsonValueEquals("docs/workflow/manifest.json", "/guidanceVersion", JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12BenchmarkCoverage.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/m12-benchmark-measurement-evidence-rs449.json"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-benchmark-coverage-green-rs450.md"));
p.Json.EditObject("docs/planning/backlog.json", doc =>
{
    var lab450=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C02")!;
    var task450=lab450["tasks"]!.AsArray().Single()!;
    var green450=task450["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C02-T1-G")!;
    bool target450=(string?)doc["plan_version"]=="0.1.213";
    if((string?)green450["status"]!=(target450?"in_progress":"ready") || green450["evidence"]!.AsArray().Count!=0)
        throw new InvalidOperationException("RS450 GREEN reconciliation baseline.");
    green450["status"]="in_progress";
    var prior450=lab450["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var additions450=new[]{"docs/planning/decisions/m12-benchmark-coverage-green-rs450.md","docs/engineering/m12-benchmark-measurement-evidence-rs449.json","docs/engineering/ProbeM12BenchmarkCoverage.cs"}.Where(x=>!prior450.Contains(x,StringComparer.Ordinal));
    lab450["files"]=p.Json.StringArray(prior450.Concat(additions450).ToArray());
    var commands450=lab450["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    const string command450="dotnet run --file docs/engineering/ProbeM12BenchmarkCoverage.cs -- --check";
    if(!commands450.Contains(command450,StringComparer.Ordinal))
        lab450["commands"]=p.Json.StringArray(commands450.Append(command450).ToArray());
    lab450["refinement"]="RS449 delivered the first bounded repeated timing/allocation and startup/memory baseline after one preparation correction. RS450 reconciles GREEN activation, preserves and rehashes the exact retained measurement report, and targets focused collector execution against the pinned Quantities/Statistics test graph. Independent verification and GREEN closure remain pending.";
    lab450["readiness"]="GREEN in progress; RS449 measurement evidence reconciled, coverage measurement awaits actual RS450 focused validation. No speed improvement, full solution coverage, or complete API claim.";
    doc["plan_version"]="0.1.213";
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
p.ProjectPlan.RequireNodeState("M12-W01-C02-T1-R", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C02-T1-G", "in-progress");
return p.Complete();
