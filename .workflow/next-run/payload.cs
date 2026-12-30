using Dw.Tools.Workflow.Payloads;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS1061", 2, "docs: close bounded M18 sparse storage RED", "0.1.85", 2, 1, 1, false, true, 1);
p.ProjectPlan.RequireNodeState("M18-W01", "in-progress");
p.ProjectPlan.RequireNodeState("M18-W01-C03", "in-progress");
p.ProjectPlan.RequireNodeState("M18-W01-C03-T1", "in-progress");
p.ProjectPlan.RequireNodeState("M18-W01-C03-T1-R", "done");
foreach (var id in new[] { "M18-W01-C03-T1-G", "M18-W01-C03-T1-V", "M18-W01-C02", "M18-W01-C04", "M18-W01-C05" }) p.ProjectPlan.RequireNodeState(id, "not-ready");
foreach (var id in new[] { "M18-W01-C03-T2", "M18-W01-C03-T3", "M18-W01-C03-T4", "M18-W01-C03-T5" })
{
    p.ProjectPlan.RequireNodeState(id, "not-ready");
    foreach (var suffix in new[] { "-R", "-G", "-V" }) p.ProjectPlan.RequireNodeState(id + suffix, "not-ready");
}
foreach (var path in new[] { "docs/planning/decisions/m18-sparse-storage-candidate-observation-rs1062.md", "tests/projects/dw.tools.math.numerics.tests/M18SparseStorageCandidateObservationTests.cs" })
    p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
return p.Complete();
