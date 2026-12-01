using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS540",1,"test: verify retained union scalar feasibility evidence","0.1.82",
    priorInvocationFailureCount:0, preparationFailureCount:0, allocatedAttemptFailureCount:0,
    firstPassSucceeded:true, expectedCorrectionMode:false, expectedCorrectionSourceAttempt:null);
p.ProjectPlan.RequireNodeState("M12-W02-C03-T1-G","in-progress");
p.Require.JsonValueEquals("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.280"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12UnionComparison.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/fixtures/M12UnionComparisonCorpus.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-union-scalar-comparison-rs541.md"));
return p.Complete();
