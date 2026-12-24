using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS542",2,"test: verify retained union scalar measurements and diagnostic eligibility","0.1.82",
    priorInvocationFailureCount:1, preparationFailureCount:0, allocatedAttemptFailureCount:1,
    firstPassSucceeded:false, expectedCorrectionMode:true, expectedCorrectionSourceAttempt:1);
p.ProjectPlan.RequireNodeState("M12-W02-C03-T1-G","in-progress");
p.Require.JsonValueEquals("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.280"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12SourceGeneratedJson.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/fixtures/M12SourceGeneratedJsonCorpus.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-source-generated-json-experiment-rs543.md"));
return p.Complete();
