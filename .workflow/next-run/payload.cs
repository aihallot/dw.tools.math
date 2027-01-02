using Dw.Tools.Workflow.Payloads;
using System.Text.Json.Nodes;

var p = PayloadContext.Create();
p.Require.JsonValueEquals(".aura/workflow/reports/RS1097/attempt-001.json", "/outcome", JsonValue.Create("succeeded"));
p.Require.JsonValueEquals("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.748"));
p.ProjectPlan.RequireNodeState("M18-W01-C03-T2", "done");
foreach (var id in new[] { "M18-W01-C03-T3", "M18-W01-C03-T4", "M18-W01-C03-T5", "M18-W01-C02" })
    p.ProjectPlan.RequireNodeState(id, "not-ready");
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("tests/projects/dw.tools.math.temporal.statistics.tests/M18EnvelopeObservationTests.cs"));
return p.Complete();
