using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS441", 1, "test: observe bounded M12 retained assembly metadata", "0.1.82", 0, 0, 0, true);
p.ProjectPlan.RequireNodeState("M10", "done");
p.ProjectPlan.RequireNodeState("M11", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-A", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-B", "in-progress");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-C", "not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.204"), JsonValue.Create("0.1.205"));
p.Require.JsonValueEquals("docs/workflow/manifest.json", "/guidanceVersion", JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/VerifyM12RetainedDeclarationEvidence.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/m12-bounded-declaration-evidence-rs441.json"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-declaration-evidence-and-gap-controls-rs442.md"));
p.Json.EditObject("docs/planning/backlog.json", doc =>
{
    var chunk = doc["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M12-W01-C01")!;
    var priorFiles = chunk["files"]!.AsArray().Select(x => (string)x!).ToArray();
    var additions = new[] { "docs/planning/decisions/m12-declaration-evidence-and-gap-controls-rs442.md", "docs/engineering/m12-bounded-declaration-evidence-rs441.json", "docs/engineering/VerifyM12RetainedDeclarationEvidence.cs" }.Where(path => !priorFiles.Contains(path,StringComparer.Ordinal));
    chunk["files"] = p.Json.StringArray(priorFiles.Concat(additions).ToArray());
    const string command = "dotnet run --file docs/engineering/VerifyM12RetainedDeclarationEvidence.cs -- --check";
    var commands = chunk["commands"]!.AsArray().Select(x => (string)x!).ToArray();
    if (!commands.Contains(command,StringComparer.Ordinal)) chunk["commands"] = p.Json.StringArray(commands.Append(command).ToArray());
    chunk["refinement"] = "RS441 independently rehashes all 13 retained production assemblies and observes 367 reported types, 2531 public methods and 1526 public fields/properties, with no reader refusals. RS442 reconciles the durable observations, checks exact retained declaration reports and exercises missing, duplicate and digest-drift controls. Raw metadata-table counts characterize unresolved shapes without a second API parser.";
    chunk["readiness"] = "Question done; Observation in progress. RS441 bounded reader evidence reconciled; RS442 integrity and gap controls require durable focused evidence. Complete externally visible API accounting remains open; no native transition, publication or Decision activation.";
    doc["plan_version"] = "0.1.205";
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
return p.Complete();
