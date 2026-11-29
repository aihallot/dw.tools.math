using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS446", 1, "chore: close bounded M12 inventory and ready benchmark RED", "0.1.82", 0, 0, 0, true);
p.ProjectPlan.RequireNodeState("M10", "done");
p.ProjectPlan.RequireNodeState("M11", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-A", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-B", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-C", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01", "done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.209"), JsonValue.Create("0.1.210"));
p.Require.JsonValueEquals("docs/workflow/manifest.json", "/guidanceVersion", JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12BenchmarkLaboratoryRed.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/fixtures/M12BenchmarkOracleConsumer.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-benchmark-oracle-red-rs447.md"));
p.Json.EditObject("docs/planning/backlog.json", doc =>
{
    JsonNode Find447(JsonNode parent447,string key447,string id447) => parent447[key447]!.AsArray().Single(x=>(string?)x?["id"]==id447)!;
    var inventory447=Find447(doc,"chunks","M12-W01-C01");
    var closedTask447=Find447(inventory447,"tasks","M12-W01-C01-T1");
    var closedDecision447=Find447(closedTask447,"subtasks","M12-W01-C01-T1-C");
    var lab447=Find447(doc,"chunks","M12-W01-C02");
    var labTask447=Find447(lab447,"tasks","M12-W01-C02-T1");
    var red447=Find447(labTask447,"subtasks","M12-W01-C02-T1-R");
    const string receipt447=".aura/workflow/reports/RS446/attempt-001.json";
    bool target447=(string?)doc["plan_version"]=="0.1.210";
    foreach(var entry447 in new[]{inventory447,closedTask447,closedDecision447})
    {
        var evidence447=entry447["evidence"]!.AsArray().Select(x=>(string)x!).ToArray();
        if((string?)entry447["status"]!=(target447?"done":"in_progress") ||
            !evidence447.SequenceEqual(target447?new[]{receipt447}:Array.Empty<string>(),StringComparer.Ordinal))
            throw new InvalidOperationException("RS447 closure reconciliation baseline.");
        entry447["status"]="done";
        entry447["evidence"]=p.Json.StringArray(receipt447);
    }
    foreach(var entry447 in new[]{lab447,labTask447,red447})
    {
        if((string?)entry447["status"]!=(target447?"ready":"planned") || entry447["evidence"]!.AsArray().Count!=0)
            throw new InvalidOperationException("RS447 readiness reconciliation baseline.");
        entry447["status"]="ready";
    }
    inventory447["readiness"]="RS446 durable closure reconciled: Question, bounded Observation, Decision, task and C01 are done. Full externally visible API accounting remains deferred to M13-W01-C02.";
    var prior447=lab447["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var additions447=new[]{"docs/planning/decisions/m12-benchmark-oracle-red-rs447.md","docs/engineering/ProbeM12BenchmarkLaboratoryRed.cs","docs/engineering/fixtures/M12BenchmarkOracleConsumer.cs"}.Where(x=>!prior447.Contains(x,StringComparer.Ordinal));
    lab447["files"]=p.Json.StringArray(prior447.Concat(additions447).ToArray());
    var commands447=lab447["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    const string command447="dotnet run --file docs/engineering/ProbeM12BenchmarkLaboratoryRed.cs -- --check";
    if(!commands447.Contains(command447,StringComparer.Ordinal))
        lab447["commands"]=p.Json.StringArray(commands447.Append(command447).ToArray());
    lab447["refinement"]="Reuse exact retained RS440 Quantities and Statistics assemblies with independently rehashed pinned inputs and an isolated locked net11 engineering consumer. Qualify positive exact/approximate oracles, wrong-result rejection and bounded refusals; observe existing collector and runner availability without claiming coverage. GREEN measurement instrumentation and branch evidence remain pending.";
    lab447["readiness"]="RS446 C02/T1/RED readiness reconciled. RS447 activates native RED and targets independent numerical oracle, refusal and collector intake evidence; no measurement or coverage success claimed before the focused result.";
    doc["plan_version"]="0.1.210";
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
p.ProjectPlan.TransitionNode("M12-W01-C02", "ready", "in-progress");
p.ProjectPlan.TransitionNode("M12-W01-C02-T1", "ready", "in-progress");
p.ProjectPlan.TransitionNode("M12-W01-C02-T1-R", "ready", "in-progress");
return p.Complete();
