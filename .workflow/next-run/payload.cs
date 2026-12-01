using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS543",3,"test: probe guarded source-generated canonical IR JSON envelope","0.1.82",
    priorInvocationFailureCount:2, preparationFailureCount:0, allocatedAttemptFailureCount:2,
    firstPassSucceeded:false, expectedCorrectionMode:true, expectedCorrectionSourceAttempt:2);
p.ProjectPlan.RequireNodeState("M12-W02-C03-T1-G","in-progress");
p.Require.JsonValueEquals("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.280"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/VerifyM12RetainedBenchmark.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/m12-source-generated-json-evidence-rs543.json"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-source-generated-json-retained-verification-rs544.md"));
return p.Complete();
