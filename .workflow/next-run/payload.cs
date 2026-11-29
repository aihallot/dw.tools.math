using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS453", 1, "chore: close M12 benchmark verification and ready compatibility RED", "0.1.82", 0, 0, 0, true);
p.ProjectPlan.RequireNodeState("M10", "done");
p.ProjectPlan.RequireNodeState("M11", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C02", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C02-T1", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C02-T1-V", "done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.216"), JsonValue.Create("0.1.217"));
p.Require.JsonValueEquals("docs/workflow/manifest.json", "/guidanceVersion", JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12CompatibilityRed.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/fixtures/M12CompatibilityOracleConsumer.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-compatibility-budget-red-rs454.md"));
p.Json.EditObject("docs/planning/backlog.json", doc =>
{
    JsonNode Find454(JsonNode parent454,string key454,string id454) => parent454[key454]!.AsArray().Single(x=>(string?)x?["id"]==id454)!;
    var lab454=Find454(doc,"chunks","M12-W01-C02");
    var oldTask454=Find454(lab454,"tasks","M12-W01-C02-T1");
    var oldVerify454=Find454(oldTask454,"subtasks","M12-W01-C02-T1-V");
    var next454=Find454(doc,"chunks","M12-W01-C03");
    var task454=Find454(next454,"tasks","M12-W01-C03-T1");
    var red454=Find454(task454,"subtasks","M12-W01-C03-T1-R");
    const string receipt454=".aura/workflow/reports/RS453/attempt-001.json";
    bool target454=(string?)doc["plan_version"]=="0.1.217";
    if(!target454 && (string?)doc["plan_version"]!="0.1.216") throw new InvalidOperationException("RS454 canonical version.");
    foreach(var entry454 in new[]{lab454,oldTask454,oldVerify454})
    {
        var evidence454=entry454["evidence"]!.AsArray().Select(x=>(string)x!).ToArray();
        if((string?)entry454["status"]!=(target454?"done":"in_progress") ||
            !evidence454.SequenceEqual(target454?new[]{receipt454}:Array.Empty<string>(),StringComparer.Ordinal))
            throw new InvalidOperationException("RS454 closure reconciliation.");
        entry454["status"]="done";
        entry454["evidence"]=p.Json.StringArray(receipt454);
    }
    foreach(var entry454 in new[]{next454,task454,red454})
    {
        if((string?)entry454["status"]!=(target454?"ready":"planned") || entry454["evidence"]!.AsArray().Count!=0)
            throw new InvalidOperationException("RS454 readiness reconciliation.");
        entry454["status"]="ready";
    }
    var priorFiles454=next454["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var additions454=new[]{"docs/planning/decisions/m12-compatibility-budget-red-rs454.md","docs/engineering/ProbeM12CompatibilityRed.cs","docs/engineering/fixtures/M12CompatibilityOracleConsumer.cs"};
    var commands454=next454["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(target454)
    {
        if(additions454.Any(x=>priorFiles454.Count(y=>y==x)!=1) || commands454.Count(x=>x=="dotnet run --file docs/engineering/ProbeM12CompatibilityRed.cs -- --check")!=1 ||
            (string?)lab454["readiness"]!="RS453 durable closure reconciled: RED, GREEN, bounded Verification, task and C02 done. Root coverage evidence is retained with incomplete independent line/branch detail; no optimization or full-solution claim." || (string?)next454["refinement"]!="Reuse the pinned RS440 Quantities and Statistics binaries and the existing isolated locked net11 consumer recipe. Test the ambiguous multiplication product bit boundary against an independent integer oracle, with exact in-budget controls, existing typed Int64 refusal precedence and finite streaming moment/atomic overflow controls. Preserve historical replay and Discovery obligations." ||
            (string?)next454["readiness"]!="RS453 C03/T1/RED readiness reconciled; RS454 activates native RED and targets the suspected multiplication boundary observation. No repair, new API, budget widening or compatibility certification before actual evidence.")
            throw new InvalidOperationException("RS454 canonical target.");
    }
    else
    {
        if(additions454.Any(x=>priorFiles454.Contains(x,StringComparer.Ordinal)) || commands454.Contains("dotnet run --file docs/engineering/ProbeM12CompatibilityRed.cs -- --check",StringComparer.Ordinal))
            throw new InvalidOperationException("RS454 unexpected preexisting RED material.");
        next454["files"]=p.Json.StringArray(priorFiles454.Concat(additions454).ToArray());
        next454["commands"]=p.Json.StringArray(commands454.Append("dotnet run --file docs/engineering/ProbeM12CompatibilityRed.cs -- --check").ToArray());
        lab454["readiness"]="RS453 durable closure reconciled: RED, GREEN, bounded Verification, task and C02 done. Root coverage evidence is retained with incomplete independent line/branch detail; no optimization or full-solution claim.";
        next454["refinement"]="Reuse the pinned RS440 Quantities and Statistics binaries and the existing isolated locked net11 consumer recipe. Test the ambiguous multiplication product bit boundary against an independent integer oracle, with exact in-budget controls, existing typed Int64 refusal precedence and finite streaming moment/atomic overflow controls. Preserve historical replay and Discovery obligations.";
        next454["readiness"]="RS453 C03/T1/RED readiness reconciled; RS454 activates native RED and targets the suspected multiplication boundary observation. No repair, new API, budget widening or compatibility certification before actual evidence.";
        doc["plan_version"]="0.1.217";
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
p.ProjectPlan.TransitionNode("M12-W01-C03", "ready", "in-progress");
p.ProjectPlan.TransitionNode("M12-W01-C03-T1", "ready", "in-progress");
p.ProjectPlan.TransitionNode("M12-W01-C03-T1-R", "ready", "in-progress");
return p.Complete();
