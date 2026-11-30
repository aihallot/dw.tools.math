using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS504",2,"test: measure grouped finite quantile queries","0.1.82",
    priorInvocationFailureCount:1, preparationFailureCount:0, allocatedAttemptFailureCount:1,
    firstPassSucceeded:false, expectedCorrectionMode:true, expectedCorrectionSourceAttempt:1);
p.ProjectPlan.RequireNodeState("M12-W02-C02-T1-G","in-progress");
p.Require.JsonValueEquals("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.262"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/VerifyM12RetainedBenchmark.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/m12-grouped-quantile-evidence-rs504.json"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-grouped-quantile-verification-rs505.md"));
return p.Complete();
