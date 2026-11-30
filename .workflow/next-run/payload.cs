using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS516",1,"feat: integrate qualified contiguous numerical access","0.1.82",
    priorInvocationFailureCount:0, preparationFailureCount:0, allocatedAttemptFailureCount:0,
    firstPassSucceeded:true, expectedCorrectionMode:false, expectedCorrectionSourceAttempt:null);
p.ProjectPlan.RequireNodeState("M12-W02-C02-T1-G","in-progress");
p.Require.JsonValueEquals("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.268"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/VerifyM12RetainedBenchmark.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/m12-integrated-contiguous-access-evidence-rs516.json"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-contiguous-numerical-access-integration-verification-rs517.md"));
return p.Complete();
