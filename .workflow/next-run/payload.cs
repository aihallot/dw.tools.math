using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS535",2,"test: verify retained SplitMix64 stream and checkpoint baseline","0.1.82",
    priorInvocationFailureCount:1, preparationFailureCount:0, allocatedAttemptFailureCount:1,
    firstPassSucceeded:false, expectedCorrectionMode:true, expectedCorrectionSourceAttempt:1);
p.ProjectPlan.RequireNodeState("M12-W02-C03-T1-R","in-progress");
p.Require.JsonValueEquals("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.278"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12StableSdkFeatures.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-stable-sdk-feature-red-rs536.md"));
return p.Complete();
