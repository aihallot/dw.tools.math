using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS444", 1, "chore: close bounded M12 observation and defer full API accounting to M13", "0.1.82", 0, 0, 0, true);
p.ProjectPlan.RequireNodeState("M10", "done");
p.ProjectPlan.RequireNodeState("M11", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-A", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-B", "done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.207"), JsonValue.Create("0.1.208"));
p.Require.JsonValueEquals("docs/workflow/manifest.json", "/guidanceVersion", JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/m12-benchmark-laboratory-protocol-rs445.json"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-engineering-baseline-and-benchmark-direction-rs445.md"));
p.Json.EditObject("docs/planning/backlog.json", doc =>
{
    JsonNode Find445(JsonNode parent445,string key445,string id445) => parent445[key445]!.AsArray().Single(x=>(string?)x?["id"]==id445)!;
    var inventory445=Find445(doc,"chunks","M12-W01-C01");
    var lab445=Find445(doc,"chunks","M12-W01-C02");
    var task445=Find445(inventory445,"tasks","M12-W01-C01-T1");
    var observation445=Find445(task445,"subtasks","M12-W01-C01-T1-B");
    var decision445=Find445(task445,"subtasks","M12-W01-C01-T1-C");
    const string receipt445=".aura/workflow/reports/RS444/attempt-001.json";
    bool target445=(string?)doc["plan_version"]=="0.1.208";
    var observationEvidence445=observation445["evidence"]!.AsArray().Select(x=>(string)x!).ToArray();
    if ((string?)observation445["status"]!=(target445?"done":"in_progress") ||
        !observationEvidence445.SequenceEqual(target445?new[]{receipt445}:Array.Empty<string>(),StringComparer.Ordinal) ||
        (string?)decision445["status"]!=(target445?"ready":"planned") ||
        decision445["evidence"]!.AsArray().Count!=0 || (string?)lab445["status"]!="planned")
        throw new InvalidOperationException("RS445 canonical reconciliation baseline.");
    observation445["status"]="done";
    observation445["evidence"]=p.Json.StringArray(receipt445);
    decision445["status"]="ready";
    foreach(var chunk445 in new[]{inventory445,lab445})
    {
        var prior445=chunk445["files"]!.AsArray().Select(x=>(string)x!).ToArray();
        var additions445=new[]{"docs/planning/decisions/m12-engineering-baseline-and-benchmark-direction-rs445.md","docs/engineering/m12-benchmark-laboratory-protocol-rs445.json"}.Where(x=>!prior445.Contains(x,StringComparer.Ordinal));
        chunk445["files"]=p.Json.StringArray(prior445.Concat(additions445).ToArray());
    }
    inventory445["refinement"]="RS444 closes native Observation under the owner-approved bounded M12 acceptance. RS445 reconciles that evidence, activates Decision and records a reuse-first benchmark and quality protocol for the existing M12-W01-C02 laboratory. Full API accounting remains deferred to M13-W01-C02.";
    inventory445["readiness"]="Observation done and Decision ready are reconciled from RS444. RS445 activates native Decision only; canonical activation awaits its durable report. C02 remains planned until C01 closes and the executable RED contract is refined.";
    lab445["refinement"]="Start with an isolated net11/C# 15 engineering harness for exact rational multiplication, finite Type7 quantiles and streaming moments, reusing existing independent numerical fixtures. Qualify actual timing, allocation, startup and coverage evidence and a deliberate oracle failure before expanding; no production dependency or optimization.";
    lab445["readiness"]="Planned only; the RS445 protocol is a candidate executable specification, not a qualified harness. Refine actual commands, project/lock and mutation paths, existing test collector compatibility, RED oracle and resource budgets before readiness. Preserve C01 dependency.";
    doc["plan_version"]="0.1.208";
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
p.ProjectPlan.TransitionNode("M12-W01-C01-T1-C", "ready", "in-progress");
return p.Complete();
