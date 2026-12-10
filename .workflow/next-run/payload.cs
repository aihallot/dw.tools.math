using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS783",1,"docs: suspend scientific registry gate and ready temporal question","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12","done");
p.ProjectPlan.RequireNodeState("M13","blocked");
p.ProjectPlan.RequireNodeState("M13-W01-C03","blocked");
p.ProjectPlan.RequireNodeState("M13-W02-C05","not-ready");
p.ProjectPlan.RequireNodeState("M15","blocked");
p.ProjectPlan.RequireNodeState("M15-W01-C04","not-ready");
p.ProjectPlan.RequireNodeState("M15-W01-C05","blocked");
p.ProjectPlan.RequireNodeState("M16","blocked");
p.ProjectPlan.RequireNodeState("M16-W02","blocked");
p.ProjectPlan.RequireNodeState("M16-W02-C03","done");
p.ProjectPlan.RequireNodeState("M16-W02-C04","not-ready");
p.ProjectPlan.RequireNodeState("M14-W01-C01-T1-B","not-ready");
p.ProjectPlan.RequireNodeState("M14-W01-C01-T1-C","not-ready");
p.ProjectPlan.RequireNodeState("M14-W01-C02","not-ready");
p.ProjectPlan.RequireNodeState("M14-W02","not-ready");
p.ProjectPlan.RequireNodeState("M17","not-ready");
p.ProjectPlan.RequireNodeState("M20","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.462"),JsonValue.Create("0.1.463"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m14-temporal-provider-contract-question-rs784.md"));
string[] ids=["M14","M14-W01","M14-W01-C01","M14-W01-C01-T1","M14-W01-C01-T1-A"];
string[] oldFiles=["docs/planning/decisions/m16-scientific-registry-hold-and-m14-temporal-question-readiness-rs783.md","docs/planning/decisions/math-2.0-independent-domain-replan-rs632.md","docs/planning/decisions/m16-electrochemistry-closure-and-scientific-registry-dependency-disposition-rs782.md",".aura/workflow/reports/RS782/attempt-001.json",".workflow/runs/RS782/preparation-proof.json","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/Duration.cs","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/dw.quantities.csproj","src/projects/dw.quantities/packages.lock.json","tests/projects/dw.quantities.tests/M16KinematicsNominalGreenTests.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","Directory.Packages.props","global.json","docs/planning/ValidatePlan.cs"];
string[] newFiles=["docs/planning/decisions/m16-scientific-registry-hold-and-m14-temporal-question-readiness-rs783.md","docs/planning/decisions/math-2.0-independent-domain-replan-rs632.md","docs/planning/decisions/m16-electrochemistry-closure-and-scientific-registry-dependency-disposition-rs782.md",".aura/workflow/reports/RS782/attempt-001.json",".workflow/runs/RS782/preparation-proof.json","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/Duration.cs","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/dw.quantities.csproj","src/projects/dw.quantities/packages.lock.json","tests/projects/dw.quantities.tests/M16KinematicsNominalGreenTests.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","Directory.Packages.props","global.json","docs/planning/ValidatePlan.cs","docs/planning/decisions/m14-temporal-provider-contract-question-rs784.md","src/projects/dw.quantities/NominalQuantityContract.cs","src/projects/dw.tools.math.scientific/ExactKinematics.cs","src/projects/dw.tools.math.scientific/BoundedFinancialMath64.cs","src/projects/dw.tools.math.scientific/M6W02C04Boundary64.cs","src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj","src/projects/dw.tools.math.scientific/packages.lock.json","tests/projects/dw.tools.math.scientific.tests/M16KinematicsGreenTests.cs","tests/projects/dw.tools.math.scientific.tests/BoundedFinancialMath64AliasTests.cs","tests/projects/dw.tools.math.scientific.tests/dw.tools.math.scientific.tests.csproj","Directory.Build.props","NuGet.config",".aura/workflow/reports/RS783/attempt-001.json",".workflow/runs/RS783/preparation-proof.json"];
const string oldReadiness="RS783 preserves the M16 registry gate and readies M14-W01-C01/T1/Question only under the accepted RS632 independent-domain plan. Start from the existing nonnegative exact physical Duration and Time dimension; pin temporal meanings, reusable substrate, candidate provider alternatives and independent decision criteria before observation or implementation.";
const string newReadiness="RS784 activates M14-W01-C01-T1-A only, pins the actual physical and dated-finance substrate, a documentary NodaTime 3.3.7 comparison candidate, and finite independent observation criteria. No provider, API or dependency is admitted.";
const string oldRefinement="Question: inventory the actual exact quantity/time substrate and existing temporal use sites, project/lock/provider authorities and previous admitted semantics. Preserve the nonnegative physical Duration and explicit exact quantity bridge; do not broaden it to signed elapsed differences or calendar periods. Compare provider-neutral instant, signed elapsed duration, calendar period, local date/time, offset date/time and explicitly zone-resolved representations. Compare .NET DateOnly/TimeOnly/DateTimeOffset/TimeZoneInfo/TimeProvider, existing exact rational arithmetic and a separately version-pinned Noda Time candidate; no dependency or provider choice in readiness. Record ranges, resolutions, offset bounds, zone-rule source/version, platform behavior, license and dependency footprint, deterministic behavior and loss/refusal policies. Separate civil/calendar arithmetic from elapsed time, clock acquisition from pure computation, time scale and leap-second support from UTC-like epoch conversion. Define finite independent oracle criteria before Observation: Gregorian leap 2000 versus 1900, month-end and negative interval cases, UTC/offset equality versus local identity, 100-ns CLR tick granularity, DST gap/fold with explicit policy and version-pinned rules, out-of-range/overflow and unsupported leap-second/scale refusal. Use synthetic rules where possible; named-zone observations must record source/version/platform or explicitly state the limitation. No new public contract, production project, provider admission, ambient system clock/zone, public package or registry mutation. Question is documentary and evidence-bound; Observation requires separately refined executable commands and pinned source references, and Decision must follow actual evidence. M14 precedes M17 because the irregular-series bridge consumes temporal C03; no alteration to any dependency edge or original acceptance.";
const string newRefinement="Question: inventory the actual exact quantity/time substrate and existing temporal use sites, project/lock/provider authorities and previous admitted semantics. Preserve the nonnegative physical Duration and explicit exact quantity bridge; do not broaden it to signed elapsed differences or calendar periods. Compare provider-neutral instant, signed elapsed duration, calendar period, local date/time, offset date/time and explicitly zone-resolved representations. Compare .NET DateOnly/TimeOnly/DateTimeOffset/TimeZoneInfo/TimeProvider, existing exact rational arithmetic and a separately version-pinned Noda Time candidate; no dependency or provider choice in readiness. Record ranges, resolutions, offset bounds, zone-rule source/version, platform behavior, license and dependency footprint, deterministic behavior and loss/refusal policies. Separate civil/calendar arithmetic from elapsed time, clock acquisition from pure computation, time scale and leap-second support from UTC-like epoch conversion. Define finite independent oracle criteria before Observation: Gregorian leap 2000 versus 1900, month-end and negative interval cases, UTC/offset equality versus local identity, 100-ns CLR tick granularity, DST gap/fold with explicit policy and version-pinned rules, out-of-range/overflow and unsupported leap-second/scale refusal. Use synthetic rules where possible; named-zone observations must record source/version/platform or explicitly state the limitation. No new public contract, production project, provider admission, ambient system clock/zone, public package or registry mutation. Question is documentary and evidence-bound; Observation requires separately refined executable commands and pinned source references, and Decision must follow actual evidence. M14 precedes M17 because the irregular-series bridge consumes temporal C03; no alteration to any dependency edge or original acceptance. RS784 specifies the source inventory, the BCL and NodaTime 3.3.7 comparison candidate, mathematical oracles, and exact evidence/refusal requirements. Observation must use a separately prepared isolated executable corpus and pinned package/runtime/zone authorities; package acquisition, audit, restore, measurements and provider decision have not occurred.";
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.463";
    if(!target&&(string?)root["plan_version"]!="0.1.462")throw new InvalidOperationException("RS784 plan version.");
    var release=Find(root,"releases",ids[0]);
    var workPackage=Find(root,"work_packages",ids[1]);
    var chunk=Find(root,"chunks",ids[2]);
    var task=Find(chunk,"tasks",ids[3]);
    var question=Find(task,"subtasks",ids[4]);
    foreach(var node in new[]{release,workPackage,chunk,task,question})
    {
        if((string?)node["status"]!=(target?"in_progress":"ready")||node["evidence"]!.AsArray().Count!=0)
            throw new InvalidOperationException("RS784 canonical activation state "+(string?)node["id"]);
        if(!target)node["status"]="in_progress";
    }
    if((string?)chunk["readiness"]!=(target?newReadiness:oldReadiness)||
        (string?)chunk["refinement"]!=(target?newRefinement:oldRefinement)||
        !Strings(chunk,"files").SequenceEqual(target?newFiles:oldFiles,StringComparer.Ordinal))
        throw new InvalidOperationException("RS784 canonical refinement.");
    if(!target)
    {
        chunk["readiness"]=newReadiness;chunk["refinement"]=newRefinement;
        chunk["files"]=p.Json.StringArray(newFiles);
        root["plan_version"]="0.1.463";
    }
});
foreach(var id in ids)p.ProjectPlan.TransitionNode(id,"ready","in-progress");
foreach(var id in ids)p.ProjectPlan.RequireNodeState(id,"in-progress");
p.ProjectPlan.RequireNodeState("M12","done");
p.ProjectPlan.RequireNodeState("M13","blocked");
p.ProjectPlan.RequireNodeState("M13-W01-C03","blocked");
p.ProjectPlan.RequireNodeState("M13-W02-C05","not-ready");
p.ProjectPlan.RequireNodeState("M15","blocked");
p.ProjectPlan.RequireNodeState("M15-W01-C04","not-ready");
p.ProjectPlan.RequireNodeState("M15-W01-C05","blocked");
p.ProjectPlan.RequireNodeState("M16","blocked");
p.ProjectPlan.RequireNodeState("M16-W02","blocked");
p.ProjectPlan.RequireNodeState("M16-W02-C03","done");
p.ProjectPlan.RequireNodeState("M16-W02-C04","not-ready");
p.ProjectPlan.RequireNodeState("M14-W01-C01-T1-B","not-ready");
p.ProjectPlan.RequireNodeState("M14-W01-C01-T1-C","not-ready");
p.ProjectPlan.RequireNodeState("M14-W01-C02","not-ready");
p.ProjectPlan.RequireNodeState("M14-W02","not-ready");
p.ProjectPlan.RequireNodeState("M17","not-ready");
p.ProjectPlan.RequireNodeState("M20","not-ready");
using(var renderer=new Process{StartInfo=new ProcessStartInfo
{
    FileName="dotnet",WorkingDirectory=p.RepositoryRoot,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true
}})
{
    foreach(var arg in new[]{"run","--file","docs/planning/ValidatePlan.cs","--","--write"})renderer.StartInfo.ArgumentList.Add(arg);
    if(!renderer.Start())throw new InvalidOperationException("Renderer unavailable.");
    var stdout=renderer.StandardOutput.ReadToEndAsync();var stderr=renderer.StandardError.ReadToEndAsync();
    if(!renderer.WaitForExit(240000)){renderer.Kill(entireProcessTree:true);throw new TimeoutException("Renderer timed out.");}
    var output=stdout.GetAwaiter().GetResult()+"\n"+stderr.GetAwaiter().GetResult();
    Console.WriteLine(output);
    if(renderer.ExitCode!=0)throw new InvalidOperationException("Renderer failed: "+output);
}
return p.Complete();
