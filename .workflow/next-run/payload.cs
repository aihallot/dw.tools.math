using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS966",1,"docs: ready bounded regression and resampling RED","0.1.83",0,0,0,true,false,null);
p.Require.JsonValueEquals(".workflow/runs/RS966/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS966/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.633"),JsonValue.Create("0.1.634"));
foreach(var path in new string[]{"docs/planning/decisions/m17-regression-resampling-red-observation-rs967.md","docs/planning/evidence/m17-regression-resampling-oracles-rs967.json","tests/projects/dw.tools.math.statistics.tests/M17RegressionResamplingObservationTests.cs","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
p.Json.EditObject("docs/planning/backlog.json",root=>{
 var current=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C02")!;
 var next=root["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M17-W01-C03")!;
 var task=next["tasks"]!.AsArray()[0]!;
 var red=task["subtasks"]!.AsArray()[0]!;
 bool target=(string?)root["plan_version"]=="0.1.634";
 if((string?)current["status"]!="done"||new[]{next,task,red}.Any(x=>(string?)x["status"]!=(target?"in_progress":"ready")))throw new InvalidOperationException("C03 RED baseline mismatch.");
 if(!target){
 foreach(var x in new[]{next,task,red})x["status"]="in_progress";
 next["files"]=p.Json.StringArray(next["files"]!.AsArray().Select(x=>x!.GetValue<string>()).Concat(new string[]{"docs/planning/decisions/m17-regression-resampling-red-observation-rs967.md","docs/planning/evidence/m17-regression-resampling-oracles-rs967.json","tests/projects/dw.tools.math.statistics.tests/M17RegressionResamplingObservationTests.cs",".aura/workflow/reports/RS966/attempt-001.json",".workflow/runs/RS966/preparation-proof.json","src/projects/dw.tools.math.analysis/M6W01C01Contract.cs","src/projects/dw.tools.math.numerics/BoundedLinearAlgebra64.cs","src/projects/dw.tools.math.statistics/SplitMix64Random.cs","src/projects/dw.tools.math.statistics/SplitMix64PositionCodec.cs","src/projects/dw.tools.math.statistics/dw.tools.math.statistics.csproj","src/projects/dw.tools.math.numerics/dw.tools.math.numerics.csproj","src/projects/dw.tools.math.ir/dw.tools.math.ir.csproj","src/projects/dw.tools.math.analysis/dw.tools.math.analysis.csproj"}).Distinct(StringComparer.Ordinal).ToArray());
 next["commands"]=p.Json.StringArray(next["commands"]!.AsArray().Select(x=>x!.GetValue<string>().Replace("FullyQualifiedName~M17EstimationApiDispositionTests","FullyQualifiedName~M17EstimationApiDispositionTests|FullyQualifiedName~M17RegressionResamplingObservationTests",StringComparison.Ordinal)).ToArray());
 next["readiness"]="RED active: pinned reusable sources and independent analytic and resampling candidates staged; dependency and exact API contracts remain open.";
 next["refinement"]=(string?)next["refinement"]+" RS966 delivered 256 tests first pass; RS967 activates RED and stages six reference families and five observation tests.";
 root["plan_version"]="0.1.634";
 }
});
p.ProjectPlan.RequireNodeState("M17-W01-C02","done");
foreach(var id in new string[]{"M17-W01-C03","M17-W01-C03-T1","M17-W01-C03-T1-R"})p.ProjectPlan.TransitionNode(id,"ready","in-progress");
foreach(var id in new string[]{"M17-W01-C03","M17-W01-C03-T1","M17-W01-C03-T1-R"})p.ProjectPlan.RequireNodeState(id,"in-progress");
p.ProjectPlan.RequireNodeState("M17-W01-C03-T1-G","not-ready");
p.ProjectPlan.RequireNodeState("M17-W01-C03-T1-V","not-ready");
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
