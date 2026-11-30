using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS525",1,"test: qualify combined numerical and statistical kernels","0.1.82",
    priorInvocationFailureCount:0, preparationFailureCount:0, allocatedAttemptFailureCount:0,
    firstPassSucceeded:true, expectedCorrectionMode:false, expectedCorrectionSourceAttempt:null);
p.ProjectPlan.RequireNodeState("M12-W02-C02-T1-V","in-progress");
p.Require.JsonValueEquals("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.273"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/VerifyM12RetainedBenchmark.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/m12-integrated-kernels-evidence-rs525.json"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-integrated-kernels-retained-verification-rs526.md"));
return p.Complete();
