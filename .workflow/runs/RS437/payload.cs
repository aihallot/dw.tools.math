using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS436", 1, "docs: specify bounded M12 source and API inventory protocol", "0.1.81", 0, 0, 0, true);
p.ProjectPlan.RequireNodeState("M10", "done");
p.ProjectPlan.RequireNodeState("M11", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-A", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-C", "not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.199"), JsonValue.Create("0.1.200"));
p.Require.JsonValueEquals("docs/workflow/manifest.json", "/guidanceVersion", JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/m12-tracked-source-inventory-rs437.json"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-source-inventory-and-nuget-reuse-rs437.md"));
p.Json.EditObject("docs/planning/backlog.json", doc =>
{
    JsonNode Find(JsonNode parent, string key, string id) => parent[key]!.AsArray().Single(x => (string?)x?["id"] == id)!;
    var chunk = Find(doc, "chunks", "M12-W01-C01");
    var task = Find(chunk, "tasks", "M12-W01-C01-T1");
    var question = Find(task, "subtasks", "M12-W01-C01-T1-A");
    var observation = Find(task, "subtasks", "M12-W01-C01-T1-B");
    const string receipt = ".aura/workflow/reports/RS436/attempt-001.json";
    var target = (string?)doc["plan_version"] == "0.1.200";
    var questionEvidence = question["evidence"]!.AsArray().Select(x => (string)x!).ToArray();
    if ((string?)question["status"] != (target ? "done" : "in_progress") ||
        !questionEvidence.SequenceEqual(target ? new[] { receipt } : Array.Empty<string>(), StringComparer.Ordinal) ||
        (string?)observation["status"] != (target ? "ready" : "planned") || observation["evidence"]!.AsArray().Count != 0)
        throw new InvalidOperationException("Unexpected Question/Observation reconciliation baseline.");
    question["status"] = "done";
    question["evidence"] = p.Json.StringArray(receipt);
    observation["status"] = "ready";
    var priorFiles = chunk["files"]!.AsArray().Select(x => (string)x!).ToArray();
    var additions = new[] { "docs/planning/decisions/m12-source-inventory-and-nuget-reuse-rs437.md", "docs/engineering/m12-tracked-source-inventory-rs437.json" }.Where(path => !priorFiles.Contains(path, StringComparer.Ordinal));
    chunk["files"] = p.Json.StringArray(priorFiles.Concat(additions).ToArray());
    chunk["refinement"] = "RS436 Question completion is reconciled. RS437 activates Observation and pins the tracked source/project roster, corroborating declared package and test-reference graphs. The shared NuGet metadata reader is a reuse candidate, not yet admitted as a complete API inventory; evaluated inputs, binary identities and independent metadata controls remain pending.";
    chunk["readiness"] = "RS436 delivered native Question closure and Observation readiness. RS437 projects that durable completion and readiness and activates native Observation; canonical activation awaits its report. Decision remains unstarted.";
    doc["plan_version"] = "0.1.200";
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
p.ProjectPlan.TransitionNode("M12-W01-C01-T1-B", "ready", "in-progress");
return p.Complete();
