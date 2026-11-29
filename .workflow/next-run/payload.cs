using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS445", 1, "docs: activate M12 decision and specify benchmark laboratory direction", "0.1.82", 0, 0, 0, true);
p.ProjectPlan.RequireNodeState("M10", "done");
p.ProjectPlan.RequireNodeState("M11", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-A", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-B", "done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.208"), JsonValue.Create("0.1.209"));
p.Require.JsonValueEquals("docs/workflow/manifest.json", "/guidanceVersion", JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-bounded-inventory-closure-and-benchmark-red-rs446.md"));
p.Json.EditObject("docs/planning/backlog.json", doc =>
{
    JsonNode Find446(JsonNode parent446,string key446,string id446) => parent446[key446]!.AsArray().Single(x=>(string?)x?["id"]==id446)!;
    var inventory446=Find446(doc,"chunks","M12-W01-C01");
    var lab446=Find446(doc,"chunks","M12-W01-C02");
    var task446=Find446(inventory446,"tasks","M12-W01-C01-T1");
    var decision446=Find446(task446,"subtasks","M12-W01-C01-T1-C");
    var observation446=Find446(task446,"subtasks","M12-W01-C01-T1-B");
    bool target446=(string?)doc["plan_version"]=="0.1.209";
    if((string?)decision446["status"]!=(target446?"in_progress":"ready") ||
        decision446["evidence"]!.AsArray().Count!=0 || (string?)observation446["status"]!="done" ||
        (string?)lab446["status"]!="planned")
        throw new InvalidOperationException("RS446 canonical reconciliation baseline.");
    decision446["status"]="in_progress";
    foreach(var chunk446 in new[]{inventory446,lab446})
    {
        var prior446=chunk446["files"]!.AsArray().Select(x=>(string)x!).ToArray();
        const string closure446="docs/planning/decisions/m12-bounded-inventory-closure-and-benchmark-red-rs446.md";
        if(!prior446.Contains(closure446,StringComparer.Ordinal))
            chunk446["files"]=p.Json.StringArray(prior446.Append(closure446).ToArray());
    }
    inventory446["refinement"]="RS437-RS445 provide the bounded engineering inventory and successor decision. Complete externally visible API accounting remains an explicit M13-W01-C02 acceptance condition. Preserve the original incomplete evidence and all historical qualifications.";
    inventory446["readiness"]="RS445 Decision activation reconciled; RS446 targets closure of Decision, T1 and C01 under the owner-approved bounded baseline, then native C02 RED readiness. Canonical closure and successor readiness await durable RS446 evidence.";
    lab446["refinement"]="First RED slice: establish the missing harness boundary and qualify independent numerical positive/refusal and deliberately wrong-result oracles against the three existing API families using an isolated, locked net11 engineering consumer. Inspect actual coverage collector support separately; GREEN delivers measurement instrumentation and coverage qualification, then independent Verification. No production changes.";
    lab446["readiness"]="C02 remains canonically planned until RS446 delivery is reconciled. Native RED readiness targets the exact bounded engineering recipe in the RS446 closure record; the next controlled run must author and execute that RED probe, without claiming benchmark or coverage success.";
    doc["plan_version"]="0.1.209";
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
p.ProjectPlan.ConvergeNodeToDone("M12-W01-C01-T1-C");
p.ProjectPlan.ConvergeNodeToDone("M12-W01-C01-T1");
p.ProjectPlan.ConvergeNodeToDone("M12-W01-C01");
p.ProjectPlan.TransitionNode("M12-W01-C02", "not-ready", "ready");
p.ProjectPlan.TransitionNode("M12-W01-C02-T1", "not-ready", "ready");
p.ProjectPlan.TransitionNode("M12-W01-C02-T1-R", "not-ready", "ready");
return p.Complete();
