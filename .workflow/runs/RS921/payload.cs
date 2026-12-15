using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS920",1,"docs: refine bounded distribution domain and tail contracts","0.1.82",1,1,0,false,false,null);
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.587"),JsonValue.Create("0.1.588"));
foreach(var path in new string[]{"docs/planning/decisions/m17-distribution-numerical-refinement-rs921.md","docs/planning/evidence/m17-distribution-numerical-oracles-rs921.json","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
var c=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C01")!;
if((string?)c["status"]!="in_progress")throw new InvalidOperationException("RED not active");
if((string?)root["plan_version"]=="0.1.587"){
c["files"]=p.Json.StringArray(new string[]{"docs/planning/decisions/m14-temporal-gate-hold-and-m17-distribution-red-readiness-rs918.md","docs/planning/decisions/math-2.0-independent-domain-replan-rs632.md","docs/planning/decisions/m14-financial-series-verify-closure-rs917.md",".aura/workflow/reports/RS917/attempt-001.json",".workflow/runs/RS917/preparation-proof.json","src/projects/dw.tools.math.statistics/BernoulliDistribution64.cs","src/projects/dw.tools.math.statistics/ContinuousUniformDistribution64.cs","src/projects/dw.tools.math.statistics/SplitMix64Random.cs","src/projects/dw.tools.math.statistics/SplitMix64PositionCodec.cs","src/projects/dw.tools.math.statistics/DescriptiveStatistics64.cs","src/projects/dw.tools.math.statistics/QuantileStatistics64.cs","src/projects/dw.tools.math.statistics/dw.tools.math.statistics.csproj","src/projects/dw.tools.math.statistics/packages.lock.json","tests/projects/dw.tools.math.statistics.tests/M3W02C03T1Tests.cs","tests/projects/dw.tools.math.statistics.tests/M3W02C03T2Tests.cs","tests/projects/dw.tools.math.statistics.tests/M9W01C01BoundedSamplingTests.cs","tests/projects/dw.tools.math.statistics.tests/dw.tools.math.statistics.tests.csproj","tests/projects/dw.tools.math.statistics.tests/packages.lock.json","Directory.Packages.props","global.json","docs/planning/ValidatePlan.cs","docs/planning/decisions/m17-distribution-red-observation-rs919.md","docs/planning/evidence/m17-distribution-oracles-rs919.json","tests/projects/dw.tools.math.statistics.tests/M17DistributionObservationTests.cs",".aura/workflow/reports/RS918/attempt-001.json",".workflow/runs/RS918/preparation-proof.json","docs/planning/decisions/m17-distribution-domain-refinement-rs920.md","docs/planning/evidence/m17-distribution-domain-oracles-rs920.json",".aura/workflow/reports/RS919/attempt-002.json",".workflow/runs/RS919/preparation-proof.json","docs/planning/decisions/m17-distribution-numerical-refinement-rs921.md","docs/planning/evidence/m17-distribution-numerical-oracles-rs921.json",".aura/workflow/reports/RS920/attempt-001.json",".workflow/runs/RS920/preparation-proof.json"});
c["readiness"]="RED active: candidate numerical profile staged; kernel observation and sampling remain open.";
c["refinement"]=(string?)c["refinement"]+" RS920 delivered 72 retained tests after one pre-attempt correction. RS921 stages eight supplemental analytic references and candidate numerical bounds; no product execution claimed.";root["plan_version"]="0.1.588";}
});
p.ProjectPlan.RequireNodeState("M17-W01-C01-T1-R","in-progress");
foreach(var id in new[]{"M13","M14","M14-W02","M15","M16"})p.ProjectPlan.RequireNodeState(id,"blocked");
foreach(var id in new[]{"M14-W02-C04","M17-W01-C01-T1-G","M17-W01-C01-T1-V"})p.ProjectPlan.RequireNodeState(id,"not-ready");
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
