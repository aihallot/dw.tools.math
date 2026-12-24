using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS949",1,"docs: close bounded distribution VERIFY","0.1.83",0,0,0,true);
p.Require.JsonValueEquals(".workflow/runs/RS949/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS949/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.616"),JsonValue.Create("0.1.617"));
foreach(var path in new string[]{"docs/planning/decisions/m17-estimation-red-readiness-rs950.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var current=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C01")!;
 var next=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C02")!;
 var task=next["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 bool target=(string?)root["plan_version"]=="0.1.617";
 if((string?)current["status"]!="done"||new[]{next,task,red}.Any(n=>(string?)n["status"]!=(target?"ready":"planned")))throw new InvalidOperationException("C02 readiness baseline mismatch.");
 if(!target){
 foreach(var n in new[]{next,task,red})n["status"]="ready";
 next["files"]=p.Json.StringArray(new string[]{"src/projects/dw.tools.math.statistics/DescriptiveStatistics64.cs","src/projects/dw.tools.math.statistics/QuantileStatistics64.cs","src/projects/dw.tools.math.statistics/CorrelationStatistics64.cs","src/projects/dw.tools.math.statistics/FrequencyWeightedStatistics64.cs","src/projects/dw.tools.math.statistics/StreamingMoments64.cs","src/projects/dw.tools.math.statistics/NormalDistribution64.cs","src/projects/dw.tools.math.statistics/GammaDistribution64.cs","src/projects/dw.tools.math.statistics/BetaDistribution64.cs","src/projects/dw.tools.math.statistics/BinomialDistribution64.cs","src/projects/dw.tools.math.statistics/PoissonDistribution64.cs","docs/planning/decisions/m17-estimation-red-readiness-rs950.md",".aura/workflow/reports/RS949/attempt-001.json",".workflow/runs/RS949/preparation-proof.json"});
 next["commands"]=p.Json.StringArray(new string[]{"dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet test tests/projects/dw.tools.math.statistics.tests/dw.tools.math.statistics.tests.csproj --configuration Release --filter \"FullyQualifiedName~M17DistributionObservationTests|FullyQualifiedName~M3W02C03T1Tests|FullyQualifiedName~M3W02C03T2Tests|FullyQualifiedName~M9W01C01BoundedSamplingTests|FullyQualifiedName~M17ExponentialRedTests|FullyQualifiedName~M17ExponentialSamplingTests|FullyQualifiedName~M17BinomialEvaluationTests|FullyQualifiedName~M17BinomialQuantileTests|FullyQualifiedName~M17BinomialSamplingTests|FullyQualifiedName~M17PoissonEvaluationTests|FullyQualifiedName~M17PoissonQuantileTests|FullyQualifiedName~M17PoissonSamplingTests|FullyQualifiedName~M17NormalEvaluationTests|FullyQualifiedName~M17NormalQuantileTests|FullyQualifiedName~M17NormalSamplingTests|FullyQualifiedName~M17GammaEvaluationTests|FullyQualifiedName~M17GammaQuantileTests|FullyQualifiedName~M17GammaSamplingTests|FullyQualifiedName~M17BetaEvaluationTests|FullyQualifiedName~M17BetaQuantileTests|FullyQualifiedName~M17BetaSamplingTests|FullyQualifiedName~M17DistributionReferenceVerifyTests|FullyQualifiedName~M17DistributionReplayVerifyTests|FullyQualifiedName~M17DistributionNormalizationVerifyTests|FullyQualifiedName~M17DistributionApiDispositionTests\" --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror","dotnet test tests/projects/dw.tools.math.scientific.tests/dw.tools.math.scientific.tests.csproj --configuration Release --filter \"FullyQualifiedName~M6W02C01T1Tests.FiveChooseTwoIsTen|FullyQualifiedName~M6W02C01T1Tests.FiftyTwoChooseFiveIndependentOracle|FullyQualifiedName~M6W02C01T1Tests.BinomialArgumentOverHardBoundRefuses|FullyQualifiedName~M6W02C01T1Tests.FactorialBeyondHardBoundRefuses|FullyQualifiedName~M6W02C01T1Tests.BinomialOutputBudgetRefuses|FullyQualifiedName~M6W02C01T1Tests.BinomialStepBudgetRefuses|FullyQualifiedName~M6W02C02T1Tests.GammaAtTwentyMatchesIndependentFactorialReference|FullyQualifiedName~M6W02C02T1Tests.GammaBelowHalfOutsideQualifiedSubsetRefuses|FullyQualifiedName~M6W02C02T1Tests.AboveHardRealPolicyLimitRefuses|FullyQualifiedName~M6W02C02T1Tests.NoRealApproximationClaimsProvenErrorBound|FullyQualifiedName~M6W02C02T1Tests.ExponentialAboveRealHardBoundRefuses|FullyQualifiedName~M6W02C02T2Tests.GammaAboveTwentyOutsideRange|FullyQualifiedName~M6W02C02T2Tests.GammaResultUncertified|FullyQualifiedName~M6W02C02T2Tests.ExpOutsideLimit\" --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror","dotnet test tests/projects/dw.tools.math.analysis.tests/dw.tools.math.analysis.tests.csproj --configuration Release --filter \"FullyQualifiedName~M6W01C02T1Tests.RootReportsActualIterationAndFunctionBudgets|FullyQualifiedName~M6W01C02T1Tests.RootNeverCertifiesUnprovedErrorBound|FullyQualifiedName~M6W01C02T1Tests.MissingBracketProducesTypedNonpartialRefusal|FullyQualifiedName~M6W01C02T1Tests.IterationLimitIsNonconvergenceNotPartialRoot|FullyQualifiedName~M6W01C02T1Tests.SimpsonReportsObservedEstimationNotRigorousBound|FullyQualifiedName~M6W01C02T1Tests.SimpsonReportsBoundedEvaluationCount|FullyQualifiedName~M6W01C02T1Tests.SimpsonRejectsBudgetExhaustionWithoutPartialIntegral|FullyQualifiedName~M6W01C02T2Tests.NarrowBracketIsNotSufficientIfResidualIsLarge|FullyQualifiedName~M6W01C02T2Tests.LegacyBisectionRetainsItsUncertifiedWidthSuccess|FullyQualifiedName~M6W01C02T2Tests.QuadratureWithoutRegularityAssumptionRefuses|FullyQualifiedName~M6W01C02T2Tests.StrongToleranceWithTinyBudgetRefuses\" --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror"});
 next["readiness"]="RED ready: inspect existing descriptive, quantile and distribution contracts; freeze independent estimation, robust and test references before implementation.";
 next["refinement"]="RS949 delivered C01 closure. RS950 bounds RED to finite explicit assumptions, reusable kernels, analytic references and refusal policies. No product implementation or new admission.";
 root["plan_version"]="0.1.617";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C01","done");
foreach(var id in new string[]{"M17-W01-C02","M17-W01-C02-T1","M17-W01-C02-T1-R"})p.ProjectPlan.TransitionNode(id,"not-ready","ready");
foreach(var id in new string[]{"M17-W01-C02","M17-W01-C02-T1","M17-W01-C02-T1-R"})p.ProjectPlan.RequireNodeState(id,"ready");
p.ProjectPlan.RequireNodeState("M17-W01-C02-T1-G","not-ready");
p.ProjectPlan.RequireNodeState("M17-W01-C02-T1-V","not-ready");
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
