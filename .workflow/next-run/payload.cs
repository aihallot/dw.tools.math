using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS918",1,"docs: preserve temporal Discovery hold and ready M17 distribution RED","0.1.82",0,0,0,true);
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.585"),JsonValue.Create("0.1.586"));
foreach(var path in new string[]{"docs/planning/decisions/m17-distribution-red-observation-rs919.md","docs/planning/evidence/m17-distribution-oracles-rs919.json","tests/projects/dw.tools.math.statistics.tests/M17DistributionObservationTests.cs","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
p.Json.EditObject("docs/planning/backlog.json",root=>{
var m=Find(root,"releases","M17");var w=Find(root,"work_packages","M17-W01");var c=Find(root,"chunks","M17-W01-C01");var t=Find(c,"tasks","M17-W01-C01-T1");var red=Find(t,"subtasks","M17-W01-C01-T1-R");
var target=(string?)root["plan_version"]=="0.1.586";
foreach(var n in new[]{m,w,c,t,red}){if((string?)n["status"]!=(target?"in_progress":"ready"))throw new InvalidOperationException("RS919 state mismatch");n["status"]="in_progress";}
if(!target){c["files"]=p.Json.StringArray(new string[]{"docs/planning/decisions/m14-temporal-gate-hold-and-m17-distribution-red-readiness-rs918.md","docs/planning/decisions/math-2.0-independent-domain-replan-rs632.md","docs/planning/decisions/m14-financial-series-verify-closure-rs917.md",".aura/workflow/reports/RS917/attempt-001.json",".workflow/runs/RS917/preparation-proof.json","src/projects/dw.tools.math.statistics/BernoulliDistribution64.cs","src/projects/dw.tools.math.statistics/ContinuousUniformDistribution64.cs","src/projects/dw.tools.math.statistics/SplitMix64Random.cs","src/projects/dw.tools.math.statistics/SplitMix64PositionCodec.cs","src/projects/dw.tools.math.statistics/DescriptiveStatistics64.cs","src/projects/dw.tools.math.statistics/QuantileStatistics64.cs","src/projects/dw.tools.math.statistics/dw.tools.math.statistics.csproj","src/projects/dw.tools.math.statistics/packages.lock.json","tests/projects/dw.tools.math.statistics.tests/M3W02C03T1Tests.cs","tests/projects/dw.tools.math.statistics.tests/M3W02C03T2Tests.cs","tests/projects/dw.tools.math.statistics.tests/M9W01C01BoundedSamplingTests.cs","tests/projects/dw.tools.math.statistics.tests/dw.tools.math.statistics.tests.csproj","tests/projects/dw.tools.math.statistics.tests/packages.lock.json","Directory.Packages.props","global.json","docs/planning/ValidatePlan.cs","docs/planning/decisions/m17-distribution-red-observation-rs919.md","docs/planning/evidence/m17-distribution-oracles-rs919.json","tests/projects/dw.tools.math.statistics.tests/M17DistributionObservationTests.cs",".aura/workflow/reports/RS918/attempt-001.json",".workflow/runs/RS918/preparation-proof.json"});c["commands"]=p.Json.StringArray(new string[]{"dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet test tests/projects/dw.tools.math.statistics.tests/dw.tools.math.statistics.tests.csproj --configuration Release --filter \"FullyQualifiedName~M3W02C03T1Tests|FullyQualifiedName~M3W02C03T2Tests|FullyQualifiedName~M9W01C01BoundedSamplingTests\" --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror","dotnet test tests/projects/dw.tools.math.statistics.tests/dw.tools.math.statistics.tests.csproj --configuration Release --filter FullyQualifiedName~M17DistributionObservationTests|FullyQualifiedName~M3W02C03T1Tests|FullyQualifiedName~M3W02C03T2Tests|FullyQualifiedName~M9W01C01BoundedSamplingTests --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror"});c["readiness"]="RED active: compiled observation and initial analytic references staged.";c["refinement"]=(string?)c["refinement"]+" RS919 stages eighteen analytic references and retained compiled observation; local qualification pending.";root["plan_version"]="0.1.586";}
});
foreach(var id in new string[]{"M17","M17-W01","M17-W01-C01","M17-W01-C01-T1","M17-W01-C01-T1-R"})p.ProjectPlan.TransitionNode(id,"ready","in-progress");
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
