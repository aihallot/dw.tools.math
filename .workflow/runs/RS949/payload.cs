using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS948",1,"docs: qualify bounded distribution API and Discovery disposition","0.1.83",0,0,0,true);
p.Require.JsonValueEquals(".workflow/runs/RS948/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS948/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.615"),JsonValue.Create("0.1.616"));
foreach(var path in new string[]{"docs/planning/decisions/m17-distribution-verify-closure-rs949.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var chunk=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C01")!;
 var task=chunk["tasks"]!.AsArray()[0]!;
 var green=chunk["tasks"]!.AsArray()[0]!["subtasks"]!.AsArray()[1]!;
 var verify=chunk["tasks"]!.AsArray()[0]!["subtasks"]!.AsArray()[2]!;
 bool target=(string?)root["plan_version"]=="0.1.616";
 if(!target){
 if((string?)green["status"]!="done"||new[]{chunk,task,verify}.Any(n=>(string?)n["status"]!="in_progress"))throw new InvalidOperationException("VERIFY baseline mismatch.");
 foreach(var n in new[]{chunk,task,verify}){n["status"]="done";n["evidence"]=p.Json.StringArray(new string[]{"tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs","docs/discovery/qualification/m17-distribution-api-disposition-rs948.json","docs/planning/decisions/m17-distribution-api-disposition-rs948.md",".aura/workflow/reports/RS945/attempt-001.json",".workflow/runs/RS945/preparation-proof.json",".aura/workflow/reports/RS946/attempt-001.json",".workflow/runs/RS946/preparation-proof.json",".aura/workflow/reports/RS947/attempt-001.json",".workflow/runs/RS947/preparation-proof.json",".aura/workflow/reports/RS948/attempt-001.json",".workflow/runs/RS948/preparation-proof.json","docs/planning/decisions/m17-distribution-verify-closure-rs949.md"});}

 chunk["files"]=p.Json.StringArray(chunk["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{".aura/workflow/reports/RS948/attempt-001.json",".workflow/runs/RS948/preparation-proof.json","docs/planning/decisions/m17-distribution-verify-closure-rs949.md"}).ToArray());
 chunk["commands"]=p.Json.StringArray(new string[]{"dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet test tests/projects/dw.tools.math.statistics.tests/dw.tools.math.statistics.tests.csproj --configuration Release --filter \"FullyQualifiedName~M3W02C03T1Tests|FullyQualifiedName~M3W02C03T2Tests|FullyQualifiedName~M9W01C01BoundedSamplingTests\" --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror","dotnet test tests/projects/dw.tools.math.statistics.tests/dw.tools.math.statistics.tests.csproj --configuration Release --filter FullyQualifiedName~M17ExponentialRedTests|FullyQualifiedName~M17DistributionObservationTests|FullyQualifiedName~M3W02C03T1Tests|FullyQualifiedName~M3W02C03T2Tests|FullyQualifiedName~M9W01C01BoundedSamplingTests|FullyQualifiedName~M17ExponentialSamplingTests|FullyQualifiedName~M17BinomialEvaluationTests|FullyQualifiedName~M17BinomialQuantileTests|FullyQualifiedName~M17BinomialSamplingTests|FullyQualifiedName~M17PoissonEvaluationTests|FullyQualifiedName~M17PoissonQuantileTests|FullyQualifiedName~M17PoissonSamplingTests|FullyQualifiedName~M17NormalEvaluationTests|FullyQualifiedName~M17NormalQuantileTests|FullyQualifiedName~M17NormalSamplingTests|FullyQualifiedName~M17GammaEvaluationTests|FullyQualifiedName~M17GammaQuantileTests|FullyQualifiedName~M17GammaSamplingTests|FullyQualifiedName~M17BetaEvaluationTests|FullyQualifiedName~M17BetaQuantileTests|FullyQualifiedName~M17BetaSamplingTests|FullyQualifiedName~M17DistributionReferenceVerifyTests|FullyQualifiedName~M17DistributionReplayVerifyTests|FullyQualifiedName~M17DistributionNormalizationVerifyTests|FullyQualifiedName~M17DistributionApiDispositionTests --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror","dotnet test tests/projects/dw.tools.math.scientific.tests/dw.tools.math.scientific.tests.csproj --configuration Release --filter \"FullyQualifiedName~M6W02C01T1Tests.FiveChooseTwoIsTen|FullyQualifiedName~M6W02C01T1Tests.FiftyTwoChooseFiveIndependentOracle|FullyQualifiedName~M6W02C01T1Tests.BinomialArgumentOverHardBoundRefuses|FullyQualifiedName~M6W02C01T1Tests.FactorialBeyondHardBoundRefuses|FullyQualifiedName~M6W02C01T1Tests.BinomialOutputBudgetRefuses|FullyQualifiedName~M6W02C01T1Tests.BinomialStepBudgetRefuses|FullyQualifiedName~M6W02C02T1Tests.GammaAtTwentyMatchesIndependentFactorialReference|FullyQualifiedName~M6W02C02T1Tests.GammaBelowHalfOutsideQualifiedSubsetRefuses|FullyQualifiedName~M6W02C02T1Tests.AboveHardRealPolicyLimitRefuses|FullyQualifiedName~M6W02C02T1Tests.NoRealApproximationClaimsProvenErrorBound|FullyQualifiedName~M6W02C02T1Tests.ExponentialAboveRealHardBoundRefuses|FullyQualifiedName~M6W02C02T2Tests.GammaAboveTwentyOutsideRange|FullyQualifiedName~M6W02C02T2Tests.GammaResultUncertified|FullyQualifiedName~M6W02C02T2Tests.ExpOutsideLimit\" --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror","dotnet test tests/projects/dw.tools.math.analysis.tests/dw.tools.math.analysis.tests.csproj --configuration Release --filter \"FullyQualifiedName~M6W01C02T1Tests.RootReportsActualIterationAndFunctionBudgets|FullyQualifiedName~M6W01C02T1Tests.RootNeverCertifiesUnprovedErrorBound|FullyQualifiedName~M6W01C02T1Tests.MissingBracketProducesTypedNonpartialRefusal|FullyQualifiedName~M6W01C02T1Tests.IterationLimitIsNonconvergenceNotPartialRoot|FullyQualifiedName~M6W01C02T1Tests.SimpsonReportsObservedEstimationNotRigorousBound|FullyQualifiedName~M6W01C02T1Tests.SimpsonReportsBoundedEvaluationCount|FullyQualifiedName~M6W01C02T1Tests.SimpsonRejectsBudgetExhaustionWithoutPartialIntegral|FullyQualifiedName~M6W01C02T2Tests.NarrowBracketIsNotSufficientIfResidualIsLarge|FullyQualifiedName~M6W01C02T2Tests.LegacyBisectionRetainsItsUncertifiedWidthSuccess|FullyQualifiedName~M6W01C02T2Tests.QuadratureWithoutRegularityAssumptionRefuses|FullyQualifiedName~M6W01C02T2Tests.StrongToleranceWithTinyBudgetRefuses\" --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror"});
 chunk["readiness"]="Bounded distribution VERIFY closed; C02 requires separate readiness refinement.";
 chunk["refinement"]=(string?)chunk["refinement"]+" RS948 delivered 201 tests first pass and six Documented-only types; RS949 closes bounded C01 without new admission.";
 root["plan_version"]="0.1.616";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C01-T1-R","done");

p.ProjectPlan.RequireNodeState("M17-W01-C01-T1-G","done");
foreach(var id in new string[]{"M17-W01-C01-T1-V","M17-W01-C01-T1","M17-W01-C01"})p.ProjectPlan.ConvergeNodeToDone(id);
foreach(var id in new string[]{"M17-W01-C01-T1-V","M17-W01-C01-T1","M17-W01-C01"})p.ProjectPlan.RequireNodeState(id,"done");
p.ProjectPlan.RequireNodeState("M17-W01-C02","not-ready");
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
