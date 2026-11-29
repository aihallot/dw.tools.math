using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS452", 1, "test: verify M12 retained benchmark and coverage artifacts", "0.1.82", 1, 1, 0, false);
p.ProjectPlan.RequireNodeState("M10", "done");
p.ProjectPlan.RequireNodeState("M11", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C02-T1-R", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C02-T1-G", "done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.215"), JsonValue.Create("0.1.216"));
p.Require.JsonValueEquals("docs/workflow/manifest.json", "/guidanceVersion", JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/m12-benchmark-verification-evidence-rs452.json"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-benchmark-verification-closure-rs453.md"));
p.Json.EditObject("docs/planning/backlog.json", doc =>
{
    var lab453=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C02")!;
    var successor453=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03")!;
    var task453=lab453["tasks"]!.AsArray().Single()!;
    var verification453=task453["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C02-T1-V")!;
    if((string?)lab453["status"]!="in_progress" || (string?)task453["status"]!="in_progress" ||
       (string?)verification453["status"]!="in_progress" || verification453["evidence"]!.AsArray().Count!=0 ||
       (string?)successor453["status"]!="planned")
        throw new InvalidOperationException("RS453 lifecycle baseline differs.");
    var target453=(string?)doc["plan_version"]=="0.1.216";
    var labFiles453=lab453["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var nextFiles453=successor453["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target453)
    {
        if((string?)doc["plan_version"]!="0.1.215" ||
            labFiles453.Contains("docs/planning/decisions/m12-benchmark-verification-closure-rs453.md",StringComparer.Ordinal) || labFiles453.Contains("docs/engineering/m12-benchmark-verification-evidence-rs452.json",StringComparer.Ordinal) ||
            nextFiles453.Contains("docs/planning/decisions/m12-benchmark-verification-closure-rs453.md",StringComparer.Ordinal))
            throw new InvalidOperationException("RS453 canonical baseline differs.");
        lab453["files"]=p.Json.StringArray(labFiles453.Concat(new[]{"docs/planning/decisions/m12-benchmark-verification-closure-rs453.md","docs/engineering/m12-benchmark-verification-evidence-rs452.json"}).ToArray());
        successor453["files"]=p.Json.StringArray(nextFiles453.Append("docs/planning/decisions/m12-benchmark-verification-closure-rs453.md").ToArray());
        lab453["refinement"]="RS452 independently qualified retained benchmark and coverage identities, 63 samples, three startups, 35 selected tests and ten negative controls. Coverage root counts are verified for both assemblies; Quantities line detail reconciles, Statistics has a one-line denominator discrepancy with overlap or method-only limitations, and branch detail is not independently reconstructable. RS453 targets bounded C02 closure without widening the accepted scope.";
        lab453["readiness"]="Verification evidence delivered by RS452; RS453 targets native Verification, task and C02 completion. Canonical closure awaits its durable receipt. No independent branch reconstruction, full-solution coverage, optimization or complete API claim.";
        successor453["refinement"]="Reuse existing exact and approximate numerical contracts, golden fingerprints, negative budget/overflow cases and historical API/Discovery witnesses. Establish the bounded compatibility baseline before changing any production hot path.";
        successor453["readiness"]="C03 remains canonically planned until durable RS453 closure is reconciled. Native readiness targets only C03 RED; author a focused compatibility and budget inventory/oracle in the next run.";
        doc["plan_version"]="0.1.216";
    }
    else if(labFiles453.Count(x=>x=="docs/planning/decisions/m12-benchmark-verification-closure-rs453.md")!=1 || labFiles453.Count(x=>x=="docs/engineering/m12-benchmark-verification-evidence-rs452.json")!=1 ||
        nextFiles453.Count(x=>x=="docs/planning/decisions/m12-benchmark-verification-closure-rs453.md")!=1 || (string?)lab453["refinement"]!="RS452 independently qualified retained benchmark and coverage identities, 63 samples, three startups, 35 selected tests and ten negative controls. Coverage root counts are verified for both assemblies; Quantities line detail reconciles, Statistics has a one-line denominator discrepancy with overlap or method-only limitations, and branch detail is not independently reconstructable. RS453 targets bounded C02 closure without widening the accepted scope." ||
        (string?)lab453["readiness"]!="Verification evidence delivered by RS452; RS453 targets native Verification, task and C02 completion. Canonical closure awaits its durable receipt. No independent branch reconstruction, full-solution coverage, optimization or complete API claim." || (string?)successor453["refinement"]!="Reuse existing exact and approximate numerical contracts, golden fingerprints, negative budget/overflow cases and historical API/Discovery witnesses. Establish the bounded compatibility baseline before changing any production hot path." ||
        (string?)successor453["readiness"]!="C03 remains canonically planned until durable RS453 closure is reconciled. Native readiness targets only C03 RED; author a focused compatibility and budget inventory/oracle in the next run.")
        throw new InvalidOperationException("RS453 canonical target differs.");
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
p.ProjectPlan.ConvergeNodeToDone("M12-W01-C02-T1-V");
p.ProjectPlan.ConvergeNodeToDone("M12-W01-C02-T1");
p.ProjectPlan.ConvergeNodeToDone("M12-W01-C02");
p.ProjectPlan.TransitionNode("M12-W01-C03", "not-ready", "ready");
p.ProjectPlan.TransitionNode("M12-W01-C03-T1", "not-ready", "ready");
p.ProjectPlan.TransitionNode("M12-W01-C03-T1-R", "not-ready", "ready");
return p.Complete();
