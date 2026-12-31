using Dw.Tools.Workflow.Payloads;
using System.Text.Json.Nodes;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS1075", 1, "test: observe bounded M18 Frobenius norm candidate costs", "0.1.85", 0, 0, 0, true, false, null);
p.Require.JsonValueEquals(".workflow/runs/RS1075/preparation-proof.json", "/payloadCompiled", JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS1075/preparation-proof.json", "/rehearsedValidationCount", JsonValue.Create(7));
foreach (var id in new[] { "M18", "M18-W01", "M18-W01-C03", "M18-W01-C03-T2" }) p.ProjectPlan.RequireNodeState(id, "in-progress");
foreach (var id in new[] { "M18-W01-C03-T1", "M18-W01-C03-T1-R", "M18-W01-C03-T1-G", "M18-W01-C03-T1-V", "M18-W01-C03-T2-R" }) p.ProjectPlan.RequireNodeState(id, "done");
foreach (var id in new[] { "M18-W01-C03-T2-G", "M18-W01-C03-T2-V", "M18-W01-C02", "M18-W01-C04", "M18-W01-C05" }) p.ProjectPlan.RequireNodeState(id, "not-ready");
foreach (var id in new[] { "M18-W01-C03-T3", "M18-W01-C03-T4", "M18-W01-C03-T5" })
{
    p.ProjectPlan.RequireNodeState(id, "not-ready");
    foreach (var suffix in new[] { "-R", "-G", "-V" }) p.ProjectPlan.RequireNodeState(id + suffix, "not-ready");
}
foreach (var id in new[] { "M13", "M14", "M15", "M16", "M17", "M17-W02" }) p.ProjectPlan.RequireNodeState(id, "blocked");
foreach (var path in new[] { "docs/planning/decisions/m18-frobenius-cost-disposition-rs1076.md", "docs/planning/ValidateM18FrobeniusCostDisposition.cs" }) p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
return p.Complete();
