using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS926",1,"docs: close bounded distribution RED and ready exponential GREEN","0.1.82",0,0,0,true);
p.Require.JsonValueEquals(".workflow/runs/RS926/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS926/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.593"),JsonValue.Create("0.1.594"));
foreach(var path in new string[]{"src/projects/dw.tools.math.statistics/ExponentialDistribution64.cs","tests/projects/dw.tools.math.statistics.tests/M17ExponentialRedTests.cs","docs/planning/decisions/m17-exponential-evaluation-green-rs927.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C01")!;
 var green=chunk["tasks"]!.AsArray()[0]!["subtasks"]!.AsArray()[1]!;
 bool target=(string?)root["plan_version"]=="0.1.594";
 if((string?)green["status"]!=(target?"in_progress":"ready"))throw new InvalidOperationException("GREEN baseline mismatch.");
 if(!target){
 green["status"]="in_progress";
 chunk["files"]=p.Json.StringArray(new string[]{"docs/planning/decisions/m14-temporal-gate-hold-and-m17-distribution-red-readiness-rs918.md","docs/planning/decisions/math-2.0-independent-domain-replan-rs632.md","docs/planning/decisions/m14-financial-series-verify-closure-rs917.md",".aura/workflow/reports/RS917/attempt-001.json",".workflow/runs/RS917/preparation-proof.json","src/projects/dw.tools.math.statistics/BernoulliDistribution64.cs","src/projects/dw.tools.math.statistics/ContinuousUniformDistribution64.cs","src/projects/dw.tools.math.statistics/SplitMix64Random.cs","src/projects/dw.tools.math.statistics/SplitMix64PositionCodec.cs","src/projects/dw.tools.math.statistics/DescriptiveStatistics64.cs","src/projects/dw.tools.math.statistics/QuantileStatistics64.cs","src/projects/dw.tools.math.statistics/dw.tools.math.statistics.csproj","src/projects/dw.tools.math.statistics/packages.lock.json","tests/projects/dw.tools.math.statistics.tests/M3W02C03T1Tests.cs","tests/projects/dw.tools.math.statistics.tests/M3W02C03T2Tests.cs","tests/projects/dw.tools.math.statistics.tests/M9W01C01BoundedSamplingTests.cs","tests/projects/dw.tools.math.statistics.tests/dw.tools.math.statistics.tests.csproj","tests/projects/dw.tools.math.statistics.tests/packages.lock.json","Directory.Packages.props","global.json","docs/planning/ValidatePlan.cs","docs/planning/decisions/m17-distribution-red-observation-rs919.md","docs/planning/evidence/m17-distribution-oracles-rs919.json","tests/projects/dw.tools.math.statistics.tests/M17DistributionObservationTests.cs",".aura/workflow/reports/RS918/attempt-001.json",".workflow/runs/RS918/preparation-proof.json","docs/planning/decisions/m17-distribution-domain-refinement-rs920.md","docs/planning/evidence/m17-distribution-domain-oracles-rs920.json",".aura/workflow/reports/RS919/attempt-002.json",".workflow/runs/RS919/preparation-proof.json","docs/planning/decisions/m17-distribution-numerical-refinement-rs921.md","docs/planning/evidence/m17-distribution-numerical-oracles-rs921.json",".aura/workflow/reports/RS920/attempt-001.json",".workflow/runs/RS920/preparation-proof.json","src/projects/dw.tools.math.scientific/ManagedSpecialFunctions64.cs","src/projects/dw.tools.math.scientific/SpecialFunctionContracts64.cs","src/projects/dw.tools.math.scientific/SpecialFunctionBoundaryAudit64.cs","src/projects/dw.tools.math.scientific/BoundedExactScientific.cs","src/projects/dw.tools.math.scientific/ExactScientificContracts.cs","src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj","src/projects/dw.tools.math.scientific/packages.lock.json","src/projects/dw.tools.math.analysis/BoundedUnivariateAnalysis64.cs","src/projects/dw.tools.math.analysis/UnivariateBoundaryAudit64.cs","src/projects/dw.tools.math.analysis/dw.tools.math.analysis.csproj","src/projects/dw.tools.math.analysis/packages.lock.json","tests/projects/dw.tools.math.scientific.tests/M6W02C01T1Tests.cs","tests/projects/dw.tools.math.scientific.tests/M6W02C02T1Tests.cs","tests/projects/dw.tools.math.scientific.tests/M6W02C02T2Tests.cs","tests/projects/dw.tools.math.analysis.tests/M6W01C02T1Tests.cs","tests/projects/dw.tools.math.analysis.tests/M6W01C02T2Tests.cs","docs/planning/decisions/m17-distribution-kernel-reuse-rs922.md",".aura/workflow/reports/RS921/attempt-001.json",".workflow/runs/RS921/preparation-proof.json","docs/planning/decisions/m17-distribution-sampling-replay-rs923.md",".aura/workflow/reports/RS922/attempt-001.json",".workflow/runs/RS922/preparation-proof.json","docs/planning/decisions/m17-distribution-algorithm-selection-rs924.md",".aura/workflow/reports/RS923/attempt-001.json",".workflow/runs/RS923/preparation-proof.json","docs/planning/decisions/m17-exponential-red-fixtures-rs925.md","tests/projects/dw.tools.math.statistics.tests/M17ExponentialRedTests.cs",".aura/workflow/reports/RS924/attempt-001.json",".workflow/runs/RS924/preparation-proof.json",".aura/workflow/reports/RS925/attempt-001.json",".workflow/runs/RS925/preparation-proof.json","docs/planning/decisions/m17-distribution-red-closure-rs926.md","src/projects/dw.tools.math.statistics/ExponentialDistribution64.cs","docs/planning/decisions/m17-exponential-evaluation-green-rs927.md",".aura/workflow/reports/RS926/attempt-001.json",".workflow/runs/RS926/preparation-proof.json"});
 chunk["readiness"]="GREEN active: bounded exponential evaluation staged; sampling and remaining distributions open.";
 chunk["refinement"]=(string?)chunk["refinement"]+" RS927 stages first bounded exponential evaluation with independent product checks; local qualification pending.";
 root["plan_version"]="0.1.594";
 }
});
p.ProjectPlan.TransitionNode("M17-W01-C01-T1-G","ready","in-progress");
p.ProjectPlan.RequireNodeState("M17-W01-C01-T1-R","done");
p.ProjectPlan.RequireNodeState("M17-W01-C01-T1-G","in-progress");
p.ProjectPlan.RequireNodeState("M17-W01-C01-T1-V","not-ready");
foreach(var id in new[]{"M13","M14","M14-W02","M15","M16"})p.ProjectPlan.RequireNodeState(id,"blocked");
p.ProjectPlan.RequireNodeState("M14-W02-C04","not-ready");
using(var renderer=new Process{StartInfo=new ProcessStartInfo
{
    FileName="dotnet",WorkingDirectory=p.RepositoryRoot,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true
}})
{
    foreach(var arg in new[]{"run","--file","docs/planning/ValidatePlan.cs","--","--write"})renderer.StartInfo.ArgumentList.Add(arg);
    if(!renderer.Start())throw new InvalidOperationException("Renderer unavailable.");
    var stdout=renderer.StandardOutput.ReadToEndAsync();var stderr=renderer.StandardError.ReadToEndAsync();
    if(!renderer.WaitForExit(240000)){renderer.Kill(entireProcessTree:true);throw new TimeoutException("Renderer timed out.");}
    var renderOutput=stdout.GetAwaiter().GetResult()+"\n"+stderr.GetAwaiter().GetResult();
    Console.WriteLine(renderOutput);
    if(renderer.ExitCode!=0)throw new InvalidOperationException("Renderer failed: "+renderOutput);
}
return p.Complete();
