using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS451", 1, "chore: close M12 benchmark GREEN and ready verification", "0.1.82", 0, 0, 0, true);
p.ProjectPlan.RequireNodeState("M10", "done");
p.ProjectPlan.RequireNodeState("M11", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01", "done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.214"), JsonValue.Create("0.1.215"));
p.Require.JsonValueEquals("docs/workflow/manifest.json", "/guidanceVersion", JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/VerifyM12RetainedBenchmark.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-benchmark-verification-rs452.md"));
p.Json.EditObject("docs/planning/backlog.json", doc =>
{
    var lab = doc["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M12-W01-C02")!;
    var task = lab["tasks"]!.AsArray().Single()!;
    var green = task["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M12-W01-C02-T1-G")!;
    var verify = task["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M12-W01-C02-T1-V")!;
    if ((string?)doc["plan_version"] == "0.1.214")
    {
        if ((string?)doc["plan_version"] != "0.1.214" || (string?)green["status"] != "in_progress" || (string?)verify["status"] != "planned" ||
            green["evidence"]!.AsArray().Count != 0 || verify["evidence"]!.AsArray().Count != 0)
            throw new InvalidOperationException("RS452 canonical baseline differs.");
        green["status"] = "done";
        green["evidence"] = p.Json.StringArray(new[] { ".aura/workflow/reports/RS451/attempt-001.json" });
        verify["status"] = "in_progress";
        lab["files"] = p.Json.StringArray(lab["files"]!.AsArray().Select(x => (string)x!).Concat(new[] { "docs/planning/decisions/m12-benchmark-verification-rs452.md", "docs/engineering/VerifyM12RetainedBenchmark.cs" }).ToArray());
        lab["commands"] = p.Json.StringArray(lab["commands"]!.AsArray().Select(x => (string)x!).Append("dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check").ToArray());
        lab["refinement"] = "RS451 closed native GREEN and readied Verification. RS452 reconciles canonical GREEN evidence, activates Verification, and independently inspects retained raw measurements, source/lock/binary identity, coverage reports and focused TRX results. No replay, production changes or publication.";
        lab["readiness"] = "GREEN done; Verification in progress. Independent read-only qualification awaits the RS452 durable receipt. Complete API accounting remains M13-W01-C02; no optimization or solution-wide coverage claim.";
        doc["plan_version"] = "0.1.215";
    }
    else if ((string?)doc["plan_version"] != "0.1.215" || (string?)green["status"] != "done" ||
        green["evidence"]!.AsArray().Count != 1 || (string?)green["evidence"]![0] != ".aura/workflow/reports/RS451/attempt-001.json" ||
        (string?)verify["status"] != "in_progress" || verify["evidence"]!.AsArray().Count != 0 ||
        (string?)lab["refinement"] != "RS451 closed native GREEN and readied Verification. RS452 reconciles canonical GREEN evidence, activates Verification, and independently inspects retained raw measurements, source/lock/binary identity, coverage reports and focused TRX results. No replay, production changes or publication." || (string?)lab["readiness"] != "GREEN done; Verification in progress. Independent read-only qualification awaits the RS452 durable receipt. Complete API accounting remains M13-W01-C02; no optimization or solution-wide coverage claim." ||
        lab["files"]!.AsArray().Count(x => (string?)x == "docs/planning/decisions/m12-benchmark-verification-rs452.md") != 1 ||
        lab["files"]!.AsArray().Count(x => (string?)x == "docs/engineering/VerifyM12RetainedBenchmark.cs") != 1 ||
        lab["commands"]!.AsArray().Count(x => (string?)x == "dotnet run --file docs/engineering/VerifyM12RetainedBenchmark.cs -- --check") != 1)
        throw new InvalidOperationException("RS452 canonical target differs.");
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
p.ProjectPlan.RequireNodeState("M12-W01-C02-T1-G", "done");
p.ProjectPlan.TransitionNode("M12-W01-C02-T1-V", "ready", "in-progress");
return p.Complete();
