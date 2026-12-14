using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS902",1,"test: freeze financial series references and observe existing surface","0.1.82",0,0,0,true);
p.Require.JsonValueEquals(".workflow/runs/RS902/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS902/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Require.JsonValueEquals(".aura/workflow/reports/RS902/attempt-001.json","/validations/0/Id",JsonValue.Create("math-rs902-financial-series-source-observation"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS902/attempt-001.json","/validations/0/ExitCode",JsonValue.Create(0));
p.Require.JsonValueEquals(".aura/workflow/reports/RS902/attempt-001.json","/validations/1/Id",JsonValue.Create("math-rs902-retained-dated-finance-controls"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS902/attempt-001.json","/validations/1/ExitCode",JsonValue.Create(0));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.569"),JsonValue.Create("0.1.570"));
foreach(var path in new string[]{"docs/planning/decisions/m14-financial-day-count-contract-refinement-rs903.md","docs/planning/evidence/m14-financial-day-count-contract-limits-rs903.json","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
string[] beforeFiles=new string[]{"docs/planning/decisions/m14-academic-fiscal-verify-closure-and-financial-series-red-readiness-rs901.md","docs/discovery/qualification/m14-academic-fiscal-api-disposition-rs899.json","src/projects/dw.tools.math.temporal/CivilDate.cs","src/projects/dw.tools.math.temporal/InstantInterval.cs","src/projects/dw.tools.math.temporal/CivilYearPolicy.cs","src/projects/dw.tools.math.temporal/CivilYearPeriodPolicy.cs","src/projects/dw.tools.math.temporal.zones/VersionedZoneSource.cs","src/projects/dw.tools.math.temporal.zones/ZoneLocalMapping.cs","src/projects/dw.tools.math.temporal.zones/ZonedTemporalValue.cs","src/projects/dw.tools.math.scientific/BoundedFinancialMath64.cs","src/projects/dw.tools.math.scientific/FiniteUniformSeries64.cs","src/projects/dw.tools.math.scientific/BoundedScientificAggregate64.cs","tests/projects/dw.tools.math.scientific.tests/BoundedFinancialMath64AliasTests.cs","tests/projects/dw.tools.math.temporal.tests/M14InstantIntervalTests.cs","docs/engineering/ObserveM14FinancialSeriesSurface.cs","docs/planning/evidence/m14-financial-series-oracles.json",".aura/workflow/reports/RS901/attempt-001.json",".workflow/runs/RS901/preparation-proof.json","docs/planning/decisions/m14-financial-series-red-observation-rs902.md","src/projects/dw.tools.math.scientific/M6W02C04Boundary64.cs","tests/projects/dw.tools.math.temporal.zones.tests/M14IndependentVersionedZoneTransitionTests.cs","tests/projects/dw.tools.math.temporal.tests/M14IndependentCivilYearPolicyTests.cs"};
string[] afterFiles=new string[]{"docs/planning/decisions/m14-academic-fiscal-verify-closure-and-financial-series-red-readiness-rs901.md","docs/discovery/qualification/m14-academic-fiscal-api-disposition-rs899.json","src/projects/dw.tools.math.temporal/CivilDate.cs","src/projects/dw.tools.math.temporal/InstantInterval.cs","src/projects/dw.tools.math.temporal/CivilYearPolicy.cs","src/projects/dw.tools.math.temporal/CivilYearPeriodPolicy.cs","src/projects/dw.tools.math.temporal.zones/VersionedZoneSource.cs","src/projects/dw.tools.math.temporal.zones/ZoneLocalMapping.cs","src/projects/dw.tools.math.temporal.zones/ZonedTemporalValue.cs","src/projects/dw.tools.math.scientific/BoundedFinancialMath64.cs","src/projects/dw.tools.math.scientific/FiniteUniformSeries64.cs","src/projects/dw.tools.math.scientific/BoundedScientificAggregate64.cs","tests/projects/dw.tools.math.scientific.tests/BoundedFinancialMath64AliasTests.cs","tests/projects/dw.tools.math.temporal.tests/M14InstantIntervalTests.cs","docs/engineering/ObserveM14FinancialSeriesSurface.cs","docs/planning/evidence/m14-financial-series-oracles.json",".aura/workflow/reports/RS901/attempt-001.json",".workflow/runs/RS901/preparation-proof.json","docs/planning/decisions/m14-financial-series-red-observation-rs902.md","src/projects/dw.tools.math.scientific/M6W02C04Boundary64.cs","tests/projects/dw.tools.math.temporal.zones.tests/M14IndependentVersionedZoneTransitionTests.cs","tests/projects/dw.tools.math.temporal.tests/M14IndependentCivilYearPolicyTests.cs",".aura/workflow/reports/RS902/attempt-001.json",".workflow/runs/RS902/preparation-proof.json","docs/planning/decisions/m14-financial-day-count-contract-refinement-rs903.md","docs/planning/evidence/m14-financial-day-count-contract-limits-rs903.json","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.tools.math.temporal/dw.tools.math.temporal.csproj","src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj"};
string[] commands=new string[]{"dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet run --file docs/engineering/ObserveM14FinancialSeriesSurface.cs","dotnet test tests/projects/dw.tools.math.scientific.tests/dw.tools.math.scientific.tests.csproj --configuration Release --filter \"FullyQualifiedName~BoundedFinancialMath64AliasTests|FullyQualifiedName~M6W02C04T2Tests\" --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror"};
const string beforeReadiness="RED active: pinned finance/time-series lexical inventory, 28 proposed independent references and retained dated-finance controls. Exact compiled gaps, convention variants and window/aggregation boundaries remain open.";
const string afterReadiness="RED active: exact bounded financial day-count contract proposed; compiled gap, calendar windows and irregular aggregation remain open.";
const string beforeRefinement="Inspect existing CivilDate, exact intervals, versioned zone mapping, academic/fiscal policies, BoundedFinancialMath64, FiniteUniformSeries64 and scientific aggregation before proposing any API. The observation script and reference corpus are staged in RS902. Distinguish ACT/ACT variants (including schedule-dependent conventions), ACT/360, ACT/365 variants and 30/360 variants; require explicit convention identity, endpoint rules, leap handling, signed/reversed and zero intervals, exact fractions where applicable, and explicit refusal of missing schedule or unsupported variants. Freeze independent literal day-count examples and explicit finite calendar windows, DST-aware boundaries with pinned zone identity, irregular timestamps, empty/missing/duplicate/order policies and aggregation/resampling semantics. Preserve existing finance defaults and uniform-series contracts; no implicit timezone, imputation, convention selection or provider policy. Establish exact paths, targeted locked/audited recipes, failure behavior and bounded slices before GREEN. C04 and all other HOLDs remain unchanged. RS902 activates RED and stages 28 independent proposed references (12 day count, eight calendar windows, eight irregular series). Existing ACT/365 Fixed and ACT/360 binary64 finance already exist, with explicit DateOnly dates, reverse-date refusal and no ACT/ACT. FiniteUniformSeries64 is explicitly uniform-only and excludes resampling/interpolation; InstantInterval and VersionedZoneSource are reusable. Lexical evidence is not compiled capability evidence. Local results pending; refine variants and separate exact day counts, window construction and aggregation before GREEN.";
const string afterRefinement="Inspect existing CivilDate, exact intervals, versioned zone mapping, academic/fiscal policies, BoundedFinancialMath64, FiniteUniformSeries64 and scientific aggregation before proposing any API. The observation script and reference corpus are staged in RS902. Distinguish ACT/ACT variants (including schedule-dependent conventions), ACT/360, ACT/365 variants and 30/360 variants; require explicit convention identity, endpoint rules, leap handling, signed/reversed and zero intervals, exact fractions where applicable, and explicit refusal of missing schedule or unsupported variants. Freeze independent literal day-count examples and explicit finite calendar windows, DST-aware boundaries with pinned zone identity, irregular timestamps, empty/missing/duplicate/order policies and aggregation/resampling semantics. Preserve existing finance defaults and uniform-series contracts; no implicit timezone, imputation, convention selection or provider policy. Establish exact paths, targeted locked/audited recipes, failure behavior and bounded slices before GREEN. C04 and all other HOLDs remain unchanged. RS902 activates RED and stages 28 independent proposed references (12 day count, eight calendar windows, eight irregular series). Existing ACT/365 Fixed and ACT/360 binary64 finance already exist, with explicit DateOnly dates, reverse-date refusal and no ACT/ACT. FiniteUniformSeries64 is explicitly uniform-only and excludes resampling/interpolation; InstantInterval and VersionedZoneSource are reusable. Lexical evidence is not compiled capability evidence. Local results pending; refine variants and separate exact day counts, window construction and aggregation before GREEN. RS902 delivered 791 tracked files (624 C# sources, 167 authorities), 5945 lexical rows, 28 proposed reference identities and 94 retained finance tests. RS903 stages a bounded provider-neutral exact year-fraction contract in the existing temporal project using CivilDate and ExactRational, with five explicitly named conventions, nonnegative ordered spans up to 36500 actual days, zero and refusal precedence, Gregorian leap split and distinct synthetic month rules. Eighteen supplemental witnesses; no schedule-dependent variants, legacy enum changes, new package dependency or product implementation. Local checks pending; calendar windows and irregular aggregation remain RED.";
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.570";
    if(!target&&(string?)root["plan_version"]!="0.1.569")throw new InvalidOperationException("RS903 version.");
    var wp=Find(root,"work_packages","M14-W02");
    var chunk=Find(root,"chunks","M14-W02-C03");
    var task=Find(chunk,"tasks","M14-W02-C03-T1");
    var red=Find(task,"subtasks","M14-W02-C03-T1-R");
    var green=Find(task,"subtasks","M14-W02-C03-T1-G");
    var verify=Find(task,"subtasks","M14-W02-C03-T1-V");
    if((string?)Find(root,"work_packages","M14-W01")["status"]!="done"||
       (string?)wp["status"]!="in_progress"||
       (string?)Find(root,"chunks","M14-W02-C02")["status"]!="done"||
       new[]{chunk,task,red}.Any(n=>(string?)n["status"]!="in_progress"||Strings(n,"evidence").Length!=0)||
       new[]{green,verify}.Any(n=>(string?)n["status"]!="planned"||Strings(n,"evidence").Length!=0)||
       !Strings(chunk,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
       !Strings(chunk,"commands").SequenceEqual(commands,StringComparer.Ordinal)||
       (string?)chunk["readiness"]!=(target?afterReadiness:beforeReadiness)||
       (string?)chunk["refinement"]!=(target?afterRefinement:beforeRefinement)||
       new[]{"M14-W02-C04"}.Any(id=>(string?)Find(root,"chunks",id)["status"]!="planned"))
        throw new InvalidOperationException("RS903 canonical baseline or target mismatch.");
    if(!target)
    {
        chunk["files"]=p.Json.StringArray(afterFiles);
        chunk["readiness"]=afterReadiness;chunk["refinement"]=afterRefinement;
        root["plan_version"]="0.1.570";
    }
});
foreach(var id in new string[]{"M14","M14-W02","M14-W02-C03","M14-W02-C03-T1","M14-W02-C03-T1-R"})p.ProjectPlan.RequireNodeState(id,"in-progress");
foreach(var id in new string[]{"M14-W01","M14-W01-C01","M14-W01-C02","M14-W01-C03","M14-W01-C04","M12","M16-W02-C03","M14-W02-C02","M14-W02-C02-T1","M14-W02-C02-T1-R","M14-W02-C02-T1-G","M14-W02-C02-T1-V"})p.ProjectPlan.RequireNodeState(id,"done");
foreach(var id in new string[]{"M13","M13-W01-C03","M15","M15-W01-C05","M16","M16-W02"})p.ProjectPlan.RequireNodeState(id,"blocked");
foreach(var id in new string[]{"M14-W02-C03-T1-G","M14-W02-C03-T1-V","M14-W02-C04","M13-W02-C05","M15-W01-C04","M16-W02-C04","M17","M20"})p.ProjectPlan.RequireNodeState(id,"not-ready");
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
