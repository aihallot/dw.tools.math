using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS866",1,"test: freeze calendar recurrence references and observe existing surface","0.1.82",0,0,0,true);
p.Require.JsonValueEquals(".workflow/runs/RS866/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".aura/workflow/reports/RS866/attempt-001.json","/validations/0/Id",JsonValue.Create("math-rs866-calendar-recurrence-surface-inventory"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS866/attempt-001.json","/validations/0/ExitCode",JsonValue.Create(0));
p.Require.JsonValueEquals(".aura/workflow/reports/RS866/attempt-001.json","/validations/1/Id",JsonValue.Create("math-rs866-retained-gregorian-iso-reference-baseline"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS866/attempt-001.json","/validations/1/ExitCode",JsonValue.Create(0));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.533"),JsonValue.Create("0.1.534"));
foreach(var path in new string[]{"docs/planning/decisions/m14-calendar-label-contract-refinement-rs867.md","docs/planning/evidence/m14-calendar-label-contract-limits-rs867.json","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
string[] beforeFiles=new string[]{"src/projects/dw.tools.math.temporal/CivilDate.cs","src/projects/dw.tools.math.temporal/CalendarPeriod.cs","src/projects/dw.tools.math.temporal/IsoWeekDate.cs","src/projects/dw.tools.math.temporal/GregorianCalendarOperations.cs","tests/projects/dw.tools.math.temporal.tests/M14GregorianCalendarTests.cs","tests/projects/dw.tools.math.temporal.tests/M14IndependentTemporalReferenceTests.cs","docs/engineering/ObserveM14TemporalSourceInventory.cs","docs/planning/decisions/m14-temporal-architecture-decision-rs794.md","docs/planning/decisions/m14-temporal-foundations-work-package-closure-rs864.md",".aura/workflow/reports/RS864/attempt-001.json",".workflow/runs/RS864/preparation-proof.json","docs/planning/decisions/m14-calendar-recurrence-red-readiness-rs865.md",".aura/workflow/reports/RS865/attempt-001.json",".workflow/runs/RS865/preparation-proof.json","docs/engineering/ObserveM14CalendarRecurrenceSurface.cs","docs/planning/evidence/m14-calendar-recurrence-oracles.json","docs/planning/decisions/m14-calendar-recurrence-red-observation-rs866.md"};
string[] afterFiles=new string[]{"src/projects/dw.tools.math.temporal/CivilDate.cs","src/projects/dw.tools.math.temporal/CalendarPeriod.cs","src/projects/dw.tools.math.temporal/IsoWeekDate.cs","src/projects/dw.tools.math.temporal/GregorianCalendarOperations.cs","tests/projects/dw.tools.math.temporal.tests/M14GregorianCalendarTests.cs","tests/projects/dw.tools.math.temporal.tests/M14IndependentTemporalReferenceTests.cs","docs/engineering/ObserveM14TemporalSourceInventory.cs","docs/planning/decisions/m14-temporal-architecture-decision-rs794.md","docs/planning/decisions/m14-temporal-foundations-work-package-closure-rs864.md",".aura/workflow/reports/RS864/attempt-001.json",".workflow/runs/RS864/preparation-proof.json","docs/planning/decisions/m14-calendar-recurrence-red-readiness-rs865.md",".aura/workflow/reports/RS865/attempt-001.json",".workflow/runs/RS865/preparation-proof.json","docs/engineering/ObserveM14CalendarRecurrenceSurface.cs","docs/planning/evidence/m14-calendar-recurrence-oracles.json","docs/planning/decisions/m14-calendar-recurrence-red-observation-rs866.md",".aura/workflow/reports/RS866/attempt-001.json",".workflow/runs/RS866/preparation-proof.json","src/projects/dw.tools.math.temporal/JulianDayConversions.cs","src/projects/dw.tools.math.temporal/MonthEndPolicy.cs","src/projects/dw.tools.math.temporal/dw.tools.math.temporal.csproj","docs/planning/evidence/m14-calendar-label-contract-limits-rs867.json","docs/planning/decisions/m14-calendar-label-contract-refinement-rs867.md"};
string[] commands=new string[]{"dotnet test tests/projects/dw.tools.math.temporal.tests/dw.tools.math.temporal.tests.csproj --configuration Release --filter \"FullyQualifiedName~M14GregorianCalendarTests|FullyQualifiedName~M14IndependentTemporalReferenceTests\" --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror","dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet run --file docs/engineering/ObserveM14CalendarRecurrenceSurface.cs"};
const string beforeReadiness="RED active: pinned calendar/recurrence lexical inventory, 38 proposed independent reference identities across three families and retained Gregorian/ISO baseline checks. Exact API ownership, range, compiled gaps and refined acceptance remain open.";
const string afterReadiness="RED active: first provider-neutral calendar-label and ISO inverse contracts bound, with ten supplemental range, equality and refusal references. Existing Gregorian/ISO controls retained. Actual compiled gaps, calendar candidate qualification and recurrence/business-day contract refinement remain open.";
const string beforeRefinement="M14-W01 is durably closed by RS864. Start with a read-only tracked-source inventory and the existing retained Gregorian/ISO tests. Distinguish proleptic Gregorian labels, ISO week dates and Julian calendar labels from uniform Julian Day coordinates and elapsed durations. Preserve CivilDate semantics; do not silently reinterpret labels or make a provider type public. Freeze independent leap-century, cross-calendar alignment, ISO week-year, range and unsupported-calendar witnesses. Refine recurrence semantics before implementation: explicit anchor and invalid-date policy, finite half-open query interval, exclusions, deterministic ordering, maximum candidate/iteration and output budgets, refusal of unbounded or non-progressing rules and no partial result on budget failure. Distinguish anchored month-end recurrence from iterative clamping. Business-day calculations consume explicit caller-provided weekdays and exclusion dates, not administrative calendars. Stage bounded RED source/test/evidence paths and actual validation commands in the next run; use existing locked audited retained tests and independent exact witnesses. Split subsequent GREEN and VERIFY by calendar conversion, recurrence and caller-data business-day scope; no new dependency, holiday authority, provider admission, publication or implicit ambient time policy. C02-C04 remain planned; M13 dependency of final Discovery gate remains intact. RS865 delivered readiness. RS866 activates RED and stages 38 proposed literal/policy references across calendar labels/alignment, anchored recurrence and caller-data business days. The source inventory is lexical only, not proof of missing functionality; retain actual Gregorian/ISO baseline tests. Refine explicit calendar identity, finite range, recurrence policy and budget contract against real source before GREEN.";
const string afterRefinement="M14-W01 is durably closed by RS864. Start with a read-only tracked-source inventory and the existing retained Gregorian/ISO tests. Distinguish proleptic Gregorian labels, ISO week dates and Julian calendar labels from uniform Julian Day coordinates and elapsed durations. Preserve CivilDate semantics; do not silently reinterpret labels or make a provider type public. Freeze independent leap-century, cross-calendar alignment, ISO week-year, range and unsupported-calendar witnesses. Refine recurrence semantics before implementation: explicit anchor and invalid-date policy, finite half-open query interval, exclusions, deterministic ordering, maximum candidate/iteration and output budgets, refusal of unbounded or non-progressing rules and no partial result on budget failure. Distinguish anchored month-end recurrence from iterative clamping. Business-day calculations consume explicit caller-provided weekdays and exclusion dates, not administrative calendars. Stage bounded RED source/test/evidence paths and actual validation commands in the next run; use existing locked audited retained tests and independent exact witnesses. Split subsequent GREEN and VERIFY by calendar conversion, recurrence and caller-data business-day scope; no new dependency, holiday authority, provider admission, publication or implicit ambient time policy. C02-C04 remain planned; M13 dependency of final Discovery gate remains intact. RS865 delivered readiness. RS866 activates RED and stages 38 proposed literal/policy references across calendar labels/alignment, anchored recurrence and caller-data business days. The source inventory is lexical only, not proof of missing functionality; retain actual Gregorian/ISO baseline tests. Refine explicit calendar identity, finite range, recurrence policy and budget contract against real source before GREEN. RS866 delivered 758 tracked paths, 591 C# sources, 3930 lexical rows and ten retained passing tests. RS867 binds the first calendar-label contract in the existing temporal project: explicit Gregorian/Julian identity, validated immutable label, conversion through the existing Gregorian CivilDate day coordinate and exact inverse ISO week-date operation. Both labels use years 1–9999, Gregorian conversion requires the existing day range; Julian labels outside the common range may be constructed but cannot convert to CivilDate. No reinterpretation of Julian Day or existing CivilDate, CalendarPeriod and IsoWeekDate. Ten supplemental references refine range, structural equality and refusal. Recurrence remains Gregorian CivilDate-based initially, with finite explicit budgets; refine exact candidate charging, skip/clamp/reject and caller-data business-day shapes before GREEN. Actual compiled gaps and candidate calendar arithmetic qualification follow in RED.";
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.534";
    if(!target&&(string?)root["plan_version"]!="0.1.533")throw new InvalidOperationException("RS867 version.");
    var wp=Find(root,"work_packages","M14-W02");
    var chunk=Find(root,"chunks","M14-W02-C01");
    var task=Find(chunk,"tasks","M14-W02-C01-T1");
    var red=Find(task,"subtasks","M14-W02-C01-T1-R");
    var green=Find(task,"subtasks","M14-W02-C01-T1-G");
    var verify=Find(task,"subtasks","M14-W02-C01-T1-V");
    if((string?)Find(root,"work_packages","M14-W01")["status"]!="done"||
       new[]{wp,chunk,task,red}.Any(n=>(string?)n["status"]!="in_progress"||Strings(n,"evidence").Length!=0)||
       new[]{green,verify}.Any(n=>(string?)n["status"]!="planned"||Strings(n,"evidence").Length!=0)||
       !Strings(chunk,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
       !Strings(chunk,"commands").SequenceEqual(commands,StringComparer.Ordinal)||
       (string?)chunk["readiness"]!=(target?afterReadiness:beforeReadiness)||
       (string?)chunk["refinement"]!=(target?afterRefinement:beforeRefinement)||
       new[]{"M14-W02-C02","M14-W02-C03","M14-W02-C04"}.Any(id=>(string?)Find(root,"chunks",id)["status"]!="planned"))
        throw new InvalidOperationException("RS867 canonical baseline or target mismatch.");
    if(!target)
    {
        chunk["files"]=p.Json.StringArray(afterFiles);
        chunk["readiness"]=afterReadiness;chunk["refinement"]=afterRefinement;
        root["plan_version"]="0.1.534";
    }
});
foreach(var id in new string[]{"M14","M14-W02","M14-W02-C01","M14-W02-C01-T1","M14-W02-C01-T1-R"})p.ProjectPlan.RequireNodeState(id,"in-progress");
foreach(var id in new string[]{"M14-W01","M14-W01-C01","M14-W01-C02","M14-W01-C03","M14-W01-C04","M12","M16-W02-C03"})p.ProjectPlan.RequireNodeState(id,"done");
foreach(var id in new string[]{"M13","M13-W01-C03","M15","M15-W01-C05","M16","M16-W02"})p.ProjectPlan.RequireNodeState(id,"blocked");
foreach(var id in new string[]{"M14-W02-C01-T1-G","M14-W02-C01-T1-V","M14-W02-C02","M14-W02-C03","M14-W02-C04","M13-W02-C05","M15-W01-C04","M16-W02-C04","M17","M20"})p.ProjectPlan.RequireNodeState(id,"not-ready");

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
