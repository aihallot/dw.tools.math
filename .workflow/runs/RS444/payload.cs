using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS443", 1, "chore: reconcile M12 metadata gaps and classify inventory frontier", "0.1.82", 1, 1, 0, false);
p.ProjectPlan.RequireNodeState("M10", "done");
p.ProjectPlan.RequireNodeState("M11", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-A", "done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.206"), JsonValue.Create("0.1.207"));
p.Require.JsonValueEquals("docs/workflow/manifest.json", "/guidanceVersion", JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-bounded-inventory-owner-deferral-rs444.md"));
p.Json.EditObject("docs/planning/backlog.json", doc =>
{
    var sourceChunk444 = doc["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M12-W01-C01")!;
    var destinationChunk444 = doc["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M13-W01-C02")!;
    foreach (var entry444 in new[] { sourceChunk444, destinationChunk444 })
    {
        var priorFiles444 = entry444["files"]!.AsArray().Select(x => (string)x!).ToArray();
        const string decisionFile444 = "docs/planning/decisions/m12-bounded-inventory-owner-deferral-rs444.md";
        if (!priorFiles444.Contains(decisionFile444,StringComparer.Ordinal))
            entry444["files"] = p.Json.StringArray(priorFiles444.Append(decisionFile444).ToArray());
    }
    sourceChunk444["deliverables"] = "Pin source and package inventory, all 13 libraries, 24 maintained projects, historical consumers and existing API/qualification owners; distinguish current facts from RS429 audit claims. M12 accepts the measured bounded API baseline; M13-W01-C02 owns the deferred complete externally visible API inventory.";
    sourceChunk444["acceptance"] = "Reconcile the bounded observed public API subset and project/dependency roster to pinned assemblies and source; identify existing reusable tools, stale documentation and live vs historical validators; no new test/coverage claims without evidence. Full externally visible API accounting and unresolved metadata categories are deferred by the owner to M13-W01-C02; no completeness claim in M12.";
    sourceChunk444["refinement"] = "Owner approves the bounded M12 engineering baseline supported by RS437-RS443 and explicitly defers complete externally visible API accounting to existing M13-W01-C02. Preserve the exact measured subset and unresolved generic metadata gaps; no API completeness or Discovery admission.";
    sourceChunk444["readiness"] = "Question done; RS444 targets native Observation closure against the owner-approved bounded baseline and Decision readiness. Canonical lifecycle reconciliation awaits the durable RS444 receipt; M13-W01-C02 retains the full accounting gate.";
    destinationChunk444["deliverables"] = "Implement reusable build-time metadata inspection across selected source/assembly/package API surfaces; include overloads, instances, generics, nullability and signatures; no arbitrary assembly execution or ambient loading. Carry the owner-approved deferred M12 API accounting and remaining MATH-XR-008 requirements into this existing gate, before downstream Discovery admission.";
    destinationChunk444["acceptance"] = "Independent assembly roster and synthetic fixture with overloaded, inherited, unsupported and malformed cases; exact classification completeness, deterministic order and source/binary drift refusals. Resolve MATH-XR-008 or independently qualify an equivalent shared metadata-only route; explicitly account for externally visible types/members, event declarations/accessors, generic identities and constraints, protected visibility, declaring/nested identity, inheritance/base/interface and override relationships, forwarders, unsupported shapes and missing/duplicate/drift controls before Discovery admission. Reobserve the then-current source and binary roster; preserve the RS438-RS443 bounded historical evidence.";
    destinationChunk444["readiness"] = "Planned only. Owner-approved deferred M12 API accounting is required here before downstream Discovery work. Refine the shared reader contract, exact then-current inputs, independent fixtures, bounded commands and acceptance before readiness; MATH-XR-008 remains open.";
    foreach (var entry444 in new[] { sourceChunk444, destinationChunk444 })
    {
        var task444 = entry444["tasks"]!.AsArray().Single()!;
        task444["behavior"] = (string)entry444["deliverables"]!;
        task444["test_case"] = (string)entry444["acceptance"]!;
        var requirement444 = doc["requirements"]!.AsArray().Single(x => (string?)x?["owner"] == (string?)entry444["id"])!;
        requirement444["acceptance"] = (string)entry444["acceptance"]!;
    }
    doc["plan_version"] = "0.1.207";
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
p.ProjectPlan.ConvergeNodeToDone("M12-W01-C01-T1-B");
p.ProjectPlan.TransitionNode("M12-W01-C01-T1-C", "not-ready", "ready");
return p.Complete();
