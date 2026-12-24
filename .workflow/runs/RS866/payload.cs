using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS865",1,"docs: ready bounded calendar and recurrence RED","0.1.82",0,0,0,true);
p.Require.JsonValueEquals(".workflow/runs/RS865/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.532"),JsonValue.Create("0.1.533"));
foreach(var path in new string[]{"docs/planning/decisions/m14-calendar-recurrence-red-observation-rs866.md","docs/engineering/ObserveM14CalendarRecurrenceSurface.cs","docs/planning/evidence/m14-calendar-recurrence-oracles.json","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
string[] beforeFiles=new string[]{"src/projects/dw.tools.math.temporal/CivilDate.cs","src/projects/dw.tools.math.temporal/CalendarPeriod.cs","src/projects/dw.tools.math.temporal/IsoWeekDate.cs","src/projects/dw.tools.math.temporal/GregorianCalendarOperations.cs","tests/projects/dw.tools.math.temporal.tests/M14GregorianCalendarTests.cs","tests/projects/dw.tools.math.temporal.tests/M14IndependentTemporalReferenceTests.cs","docs/engineering/ObserveM14TemporalSourceInventory.cs","docs/planning/decisions/m14-temporal-architecture-decision-rs794.md","docs/planning/decisions/m14-temporal-foundations-work-package-closure-rs864.md",".aura/workflow/reports/RS864/attempt-001.json",".workflow/runs/RS864/preparation-proof.json","docs/planning/decisions/m14-calendar-recurrence-red-readiness-rs865.md"};
string[] afterFiles=new string[]{"src/projects/dw.tools.math.temporal/CivilDate.cs","src/projects/dw.tools.math.temporal/CalendarPeriod.cs","src/projects/dw.tools.math.temporal/IsoWeekDate.cs","src/projects/dw.tools.math.temporal/GregorianCalendarOperations.cs","tests/projects/dw.tools.math.temporal.tests/M14GregorianCalendarTests.cs","tests/projects/dw.tools.math.temporal.tests/M14IndependentTemporalReferenceTests.cs","docs/engineering/ObserveM14TemporalSourceInventory.cs","docs/planning/decisions/m14-temporal-architecture-decision-rs794.md","docs/planning/decisions/m14-temporal-foundations-work-package-closure-rs864.md",".aura/workflow/reports/RS864/attempt-001.json",".workflow/runs/RS864/preparation-proof.json","docs/planning/decisions/m14-calendar-recurrence-red-readiness-rs865.md",".aura/workflow/reports/RS865/attempt-001.json",".workflow/runs/RS865/preparation-proof.json","docs/engineering/ObserveM14CalendarRecurrenceSurface.cs","docs/planning/evidence/m14-calendar-recurrence-oracles.json","docs/planning/decisions/m14-calendar-recurrence-red-observation-rs866.md"};
string[] beforeCommands=new string[]{"dotnet test tests/projects/dw.tools.math.temporal.tests/dw.tools.math.temporal.tests.csproj --configuration Release --filter \"FullyQualifiedName~M14GregorianCalendarTests|FullyQualifiedName~M14IndependentTemporalReferenceTests\" --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror","dotnet run --file docs/planning/ValidatePlan.cs -- --check"};
string[] afterCommands=new string[]{"dotnet test tests/projects/dw.tools.math.temporal.tests/dw.tools.math.temporal.tests.csproj --configuration Release --filter \"FullyQualifiedName~M14GregorianCalendarTests|FullyQualifiedName~M14IndependentTemporalReferenceTests\" --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror","dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet run --file docs/engineering/ObserveM14CalendarRecurrenceSurface.cs"};
const string beforeReadiness="RED ready only. Reuse the delivered Gregorian/ISO civil primitives and explicit month-end policy. Inspect tracked calendar, recurrence and business-day candidates, freeze independent literal and refusal witnesses, and establish actual bounded gaps before any GREEN implementation. The listed commands are existing retained baseline/plan checks; the new observation runner and exact oracle recipe must be authored and qualified in RED.";
const string afterReadiness="RED active: pinned calendar/recurrence lexical inventory, 38 proposed independent reference identities across three families and retained Gregorian/ISO baseline checks. Exact API ownership, range, compiled gaps and refined acceptance remain open.";
const string beforeRefinement="M14-W01 is durably closed by RS864. Start with a read-only tracked-source inventory and the existing retained Gregorian/ISO tests. Distinguish proleptic Gregorian labels, ISO week dates and Julian calendar labels from uniform Julian Day coordinates and elapsed durations. Preserve CivilDate semantics; do not silently reinterpret labels or make a provider type public. Freeze independent leap-century, cross-calendar alignment, ISO week-year, range and unsupported-calendar witnesses. Refine recurrence semantics before implementation: explicit anchor and invalid-date policy, finite half-open query interval, exclusions, deterministic ordering, maximum candidate/iteration and output budgets, refusal of unbounded or non-progressing rules and no partial result on budget failure. Distinguish anchored month-end recurrence from iterative clamping. Business-day calculations consume explicit caller-provided weekdays and exclusion dates, not administrative calendars. Stage bounded RED source/test/evidence paths and actual validation commands in the next run; use existing locked audited retained tests and independent exact witnesses. Split subsequent GREEN and VERIFY by calendar conversion, recurrence and caller-data business-day scope; no new dependency, holiday authority, provider admission, publication or implicit ambient time policy. C02-C04 remain planned; M13 dependency of final Discovery gate remains intact.";
const string afterRefinement="M14-W01 is durably closed by RS864. Start with a read-only tracked-source inventory and the existing retained Gregorian/ISO tests. Distinguish proleptic Gregorian labels, ISO week dates and Julian calendar labels from uniform Julian Day coordinates and elapsed durations. Preserve CivilDate semantics; do not silently reinterpret labels or make a provider type public. Freeze independent leap-century, cross-calendar alignment, ISO week-year, range and unsupported-calendar witnesses. Refine recurrence semantics before implementation: explicit anchor and invalid-date policy, finite half-open query interval, exclusions, deterministic ordering, maximum candidate/iteration and output budgets, refusal of unbounded or non-progressing rules and no partial result on budget failure. Distinguish anchored month-end recurrence from iterative clamping. Business-day calculations consume explicit caller-provided weekdays and exclusion dates, not administrative calendars. Stage bounded RED source/test/evidence paths and actual validation commands in the next run; use existing locked audited retained tests and independent exact witnesses. Split subsequent GREEN and VERIFY by calendar conversion, recurrence and caller-data business-day scope; no new dependency, holiday authority, provider admission, publication or implicit ambient time policy. C02-C04 remain planned; M13 dependency of final Discovery gate remains intact. RS865 delivered readiness. RS866 activates RED and stages 38 proposed literal/policy references across calendar labels/alignment, anchored recurrence and caller-data business days. The source inventory is lexical only, not proof of missing functionality; retain actual Gregorian/ISO baseline tests. Refine explicit calendar identity, finite range, recurrence policy and budget contract against real source before GREEN.";
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.533";
    if(!target&&(string?)root["plan_version"]!="0.1.532")throw new InvalidOperationException("RS866 version.");
    var wp=Find(root,"work_packages","M14-W02");
    var chunk=Find(root,"chunks","M14-W02-C01");
    var task=Find(chunk,"tasks","M14-W02-C01-T1");
    var red=Find(task,"subtasks","M14-W02-C01-T1-R");
    var green=Find(task,"subtasks","M14-W02-C01-T1-G");
    var verify=Find(task,"subtasks","M14-W02-C01-T1-V");
    if((string?)Find(root,"work_packages","M14-W01")["status"]!="done"||
       new[]{wp,chunk,task,red}.Any(n=>(string?)n["status"]!=(target?"in_progress":"ready")||Strings(n,"evidence").Length!=0)||
       new[]{green,verify}.Any(n=>(string?)n["status"]!="planned"||Strings(n,"evidence").Length!=0)||
       !Strings(chunk,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
       !Strings(chunk,"commands").SequenceEqual(target?afterCommands:beforeCommands,StringComparer.Ordinal)||
       (string?)chunk["readiness"]!=(target?afterReadiness:beforeReadiness)||
       (string?)chunk["refinement"]!=(target?afterRefinement:beforeRefinement)||
       new[]{"M14-W02-C02","M14-W02-C03","M14-W02-C04"}.Any(id=>(string?)Find(root,"chunks",id)["status"]!="planned"))
        throw new InvalidOperationException("RS866 canonical baseline or target mismatch.");
    if(!target)
    {
        foreach(var n in new[]{wp,chunk,task,red})n["status"]="in_progress";
        chunk["files"]=p.Json.StringArray(afterFiles);chunk["commands"]=p.Json.StringArray(afterCommands);
        chunk["readiness"]=afterReadiness;chunk["refinement"]=afterRefinement;
        root["plan_version"]="0.1.533";
    }
});
foreach(var id in new string[]{"M14-W02","M14-W02-C01","M14-W02-C01-T1","M14-W02-C01-T1-R"})p.ProjectPlan.TransitionNode(id,"ready","in-progress");
foreach(var id in new string[]{"M14-W02","M14-W02-C01","M14-W02-C01-T1","M14-W02-C01-T1-R"})p.ProjectPlan.RequireNodeState(id,"in-progress");
foreach(var id in new string[]{"M14-W01","M14-W01-C01","M14-W01-C02","M14-W01-C03","M14-W01-C04","M12","M16-W02-C03"})p.ProjectPlan.RequireNodeState(id,"done");
foreach(var id in new string[]{"M13","M13-W01-C03","M15","M15-W01-C05","M16","M16-W02"})p.ProjectPlan.RequireNodeState(id,"blocked");
foreach(var id in new string[]{"M14-W02-C01-T1-G","M14-W02-C01-T1-V","M14-W02-C02","M14-W02-C03","M14-W02-C04","M13-W02-C05","M15-W01-C04","M16-W02-C04","M17","M20"})p.ProjectPlan.RequireNodeState(id,"not-ready");
p.ProjectPlan.RequireNodeState("M14","in-progress");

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
