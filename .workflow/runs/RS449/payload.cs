using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS448", 1, "chore: close M12 benchmark RED and ready GREEN", "0.1.82", 0, 0, 0, true);
p.ProjectPlan.RequireNodeState("M10", "done");
p.ProjectPlan.RequireNodeState("M11", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-A", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-B", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-C", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01", "done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.211"), JsonValue.Create("0.1.212"));
p.Require.JsonValueEquals("docs/workflow/manifest.json", "/guidanceVersion", JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12BenchmarkMeasurements.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-benchmark-measurement-green-rs449.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("tools/dw.tools.math.benchmarks/Program.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("tools/dw.tools.math.benchmarks/packages.lock.json"));
p.Json.EditObject("docs/planning/backlog.json", doc =>
{
    var lab449=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C02")!;
    var task449=lab449["tasks"]!.AsArray().Single()!;
    var red449=task449["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C02-T1-R")!;
    var green449=task449["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C02-T1-G")!;
    const string receipt449=".aura/workflow/reports/RS448/attempt-001.json";
    bool target449=(string?)doc["plan_version"]=="0.1.212";
    var redEvidence449=red449["evidence"]!.AsArray().Select(x=>(string)x!).ToArray();
    if((string?)red449["status"]!=(target449?"done":"in_progress") ||
        !redEvidence449.SequenceEqual(target449?new[]{receipt449}:Array.Empty<string>(),StringComparer.Ordinal) ||
        (string?)green449["status"]!=(target449?"ready":"planned") || green449["evidence"]!.AsArray().Count!=0)
        throw new InvalidOperationException("RS449 reconciliation baseline.");
    red449["status"]="done";
    red449["evidence"]=p.Json.StringArray(receipt449);
    green449["status"]="ready";
    var prior449=lab449["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var additions449=new[]{"docs/planning/decisions/m12-benchmark-measurement-green-rs449.md","tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj","tools/dw.tools.math.benchmarks/Program.cs","tools/dw.tools.math.benchmarks/packages.lock.json","docs/engineering/ProbeM12BenchmarkMeasurements.cs"}.Where(x=>!prior449.Contains(x,StringComparer.Ordinal));
    lab449["files"]=p.Json.StringArray(prior449.Concat(additions449).ToArray());
    var commands449=lab449["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    const string command449="dotnet run --file docs/engineering/ProbeM12BenchmarkMeasurements.cs -- --check";
    if(!commands449.Contains(command449,StringComparer.Ordinal))
        lab449["commands"]=p.Json.StringArray(commands449.Append(command449).ToArray());
    lab449["refinement"]="RS448 RED closure is reconciled. RS449 activates GREEN and delivers an isolated locked nonpackable benchmark project plus focused measurement validation for exact rational multiplication, finite Type7 median and streaming moments. Coverage execution and independent verification remain separate.";
    lab449["readiness"]="RED done, GREEN ready reconciled from RS448; native GREEN activation and actual benchmark measurements require the RS449 durable receipt. No performance improvement or coverage qualification claimed.";
    doc["plan_version"]="0.1.212";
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
p.ProjectPlan.TransitionNode("M12-W01-C02-T1-G", "ready", "in-progress");
return p.Complete();
