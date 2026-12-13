using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS885",1,"test: freeze academic fiscal references and observe existing surface","0.1.82",0,0,0,true);
p.Require.JsonValueEquals(".workflow/runs/RS885/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS885/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.552"),JsonValue.Create("0.1.553"));
foreach(var path in new string[]{"docs/planning/decisions/m14-academic-fiscal-year-contract-refinement-rs886.md","docs/planning/evidence/m14-academic-fiscal-year-contract-limits-rs886.json","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
string[] beforeFiles=new string[]{"docs/planning/decisions/m14-calendar-recurrence-verify-closure-and-academic-fiscal-red-readiness-rs884.md","docs/engineering/ObserveM14CalendarRecurrenceSurface.cs","docs/planning/evidence/m14-calendar-recurrence-oracles.json","docs/discovery/qualification/m14-calendar-recurrence-api-disposition-rs882.json","src/projects/dw.tools.math.temporal/CivilDate.cs","src/projects/dw.tools.math.temporal/CalendarPeriod.cs","src/projects/dw.tools.math.temporal/GregorianCalendarOperations.cs","src/projects/dw.tools.math.temporal/IsoWeekDate.cs","src/projects/dw.tools.math.temporal/CivilRecurrence.cs","src/projects/dw.tools.math.temporal/CivilRecurrenceOperations.cs","src/projects/dw.tools.math.temporal/BusinessWeekdays.cs","src/projects/dw.tools.math.temporal/BusinessDayCalendar.cs","src/projects/dw.tools.math.temporal/BusinessDayOperations.cs","src/projects/dw.tools.math.temporal/dw.tools.math.temporal.csproj","src/projects/dw.tools.math.temporal/packages.lock.json","tests/projects/dw.tools.math.temporal.tests/M14IndependentCalendarLabelTests.cs","tests/projects/dw.tools.math.temporal.tests/M14IndependentRecurrenceTests.cs","tests/projects/dw.tools.math.temporal.tests/M14IndependentBusinessDayTests.cs","docs/engineering/ObserveM14AcademicFiscalSurface.cs","docs/planning/evidence/m14-academic-fiscal-oracles.json",".aura/workflow/reports/RS884/attempt-001.json",".workflow/runs/RS884/preparation-proof.json","docs/planning/decisions/m14-academic-fiscal-red-observation-rs885.md"};
string[] afterFiles=new string[]{"docs/planning/decisions/m14-calendar-recurrence-verify-closure-and-academic-fiscal-red-readiness-rs884.md","docs/engineering/ObserveM14CalendarRecurrenceSurface.cs","docs/planning/evidence/m14-calendar-recurrence-oracles.json","docs/discovery/qualification/m14-calendar-recurrence-api-disposition-rs882.json","src/projects/dw.tools.math.temporal/CivilDate.cs","src/projects/dw.tools.math.temporal/CalendarPeriod.cs","src/projects/dw.tools.math.temporal/GregorianCalendarOperations.cs","src/projects/dw.tools.math.temporal/IsoWeekDate.cs","src/projects/dw.tools.math.temporal/CivilRecurrence.cs","src/projects/dw.tools.math.temporal/CivilRecurrenceOperations.cs","src/projects/dw.tools.math.temporal/BusinessWeekdays.cs","src/projects/dw.tools.math.temporal/BusinessDayCalendar.cs","src/projects/dw.tools.math.temporal/BusinessDayOperations.cs","src/projects/dw.tools.math.temporal/dw.tools.math.temporal.csproj","src/projects/dw.tools.math.temporal/packages.lock.json","tests/projects/dw.tools.math.temporal.tests/M14IndependentCalendarLabelTests.cs","tests/projects/dw.tools.math.temporal.tests/M14IndependentRecurrenceTests.cs","tests/projects/dw.tools.math.temporal.tests/M14IndependentBusinessDayTests.cs","docs/engineering/ObserveM14AcademicFiscalSurface.cs","docs/planning/evidence/m14-academic-fiscal-oracles.json",".aura/workflow/reports/RS884/attempt-001.json",".workflow/runs/RS884/preparation-proof.json","docs/planning/decisions/m14-academic-fiscal-red-observation-rs885.md",".aura/workflow/reports/RS885/attempt-001.json",".workflow/runs/RS885/preparation-proof.json","src/projects/dw.tools.math.scientific/BoundedFinancialMath64.cs","docs/planning/decisions/m14-academic-fiscal-year-contract-refinement-rs886.md","docs/planning/evidence/m14-academic-fiscal-year-contract-limits-rs886.json"};
string[] commands=new string[]{"dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet run --file docs/engineering/ObserveM14AcademicFiscalSurface.cs","dotnet test tests/projects/dw.tools.math.temporal.tests/dw.tools.math.temporal.tests.csproj --configuration Release --filter \"FullyQualifiedName~M14IndependentCalendarLabelTests|FullyQualifiedName~M14IndependentRecurrenceTests|FullyQualifiedName~M14IndependentBusinessDayTests\" --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror"};
const string beforeReadiness="RED active: pinned academic/fiscal lexical inventory, 34 proposed independent synthetic references and retained C01 controls. Exact compiled gaps, policy shape and boundaries remain open.";
const string afterReadiness="RED active: explicit versioned year policy and finite civil boundary/lookup contract proposed; period/session/transition and teaching counts, compiled gaps and actual qualification remain open.";
const string beforeRefinement="Start from the delivered provider-neutral CivilDate, calendar labels, anchored finite recurrence and caller-data business-day contracts. Reuse the read-only tracked-source inventory and inspect temporal, scientific and test consumers before proposing a new API. Planned docs/engineering/ObserveM14AcademicFiscalSurface.cs and docs/planning/evidence/m14-academic-fiscal-oracles.json are not yet present or qualified. Pin the delivered C01 source and distinguish lexical observations, actual compiled surfaces and independent reference expectations. Freeze literal synthetic policies for arbitrary versioned cross-year/nonstandard academic and fiscal boundaries, explicit year labels, half-open date-to-year and period lookup, teaching periods, sessions, caller holidays/exclusions and transitions, explicit overlap/gap and unsupported-policy refusal, leap/end-of-range handling, teaching-day and teaching-week counts with explicit counting policy, finite budgets and deterministic replay. No embedded institutional/country policy, implicit clock, holiday provider, automatic policy fallback or assumptions about academic/fiscal year labels. Preserve all accepted C02 criteria; establish exact source/test paths and focused locked/audited recipes, failure behavior and split into bounded slices before GREEN. C03/C04 remain planned, including the M13-dependent final Discovery gate. No provider, registry or distribution admission. RS885 activates RED and stages 34 proposed independent references across academic years/periods/sessions, fiscal years/periods and teaching counts/budgets. The inventory is lexical only; actual compiled capability and exact policy contracts remain open. Local results pending.";
const string afterRefinement="Start from the delivered provider-neutral CivilDate, calendar labels, anchored finite recurrence and caller-data business-day contracts. Reuse the read-only tracked-source inventory and inspect temporal, scientific and test consumers before proposing a new API. Planned docs/engineering/ObserveM14AcademicFiscalSurface.cs and docs/planning/evidence/m14-academic-fiscal-oracles.json are not yet present or qualified. Pin the delivered C01 source and distinguish lexical observations, actual compiled surfaces and independent reference expectations. Freeze literal synthetic policies for arbitrary versioned cross-year/nonstandard academic and fiscal boundaries, explicit year labels, half-open date-to-year and period lookup, teaching periods, sessions, caller holidays/exclusions and transitions, explicit overlap/gap and unsupported-policy refusal, leap/end-of-range handling, teaching-day and teaching-week counts with explicit counting policy, finite budgets and deterministic replay. No embedded institutional/country policy, implicit clock, holiday provider, automatic policy fallback or assumptions about academic/fiscal year labels. Preserve all accepted C02 criteria; establish exact source/test paths and focused locked/audited recipes, failure behavior and split into bounded slices before GREEN. C03/C04 remain planned, including the M13-dependent final Discovery gate. No provider, registry or distribution admission. RS885 activates RED and stages 34 proposed independent references across academic years/periods/sessions, fiscal years/periods and teaching counts/budgets. The inventory is lexical only; actual compiled capability and exact policy contracts remain open. Local results pending. RS885 delivered 775 tracked paths, 608 C# sources, 898 lexical rows and ten passing retained tests; seven exact academic/fiscal/teaching tokens absent, not a compiled absence proof. RS886 stages first provider-neutral year-policy contract in the existing temporal project: explicit kind, ordinal policy/version identity, immutable half-open year boundaries and bounded snapshot/lookup, positive raw input budget, gap/no-match, duplicate/overlap refusal and exact day count. Ten supplemental independent witnesses; period/session/transition and teaching counts remain RED. No product implementation or admission. Local checks pending.";
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.553";
    if(!target&&(string?)root["plan_version"]!="0.1.552")throw new InvalidOperationException("RS886 version.");
    var wp=Find(root,"work_packages","M14-W02");
    var chunk=Find(root,"chunks","M14-W02-C02");
    var task=Find(chunk,"tasks","M14-W02-C02-T1");
    var red=Find(task,"subtasks","M14-W02-C02-T1-R");
    var green=Find(task,"subtasks","M14-W02-C02-T1-G");
    var verify=Find(task,"subtasks","M14-W02-C02-T1-V");
    if((string?)Find(root,"work_packages","M14-W01")["status"]!="done"||
       (string?)wp["status"]!="in_progress"||
       (string?)Find(root,"chunks","M14-W02-C01")["status"]!="done"||
       new[]{chunk,task,red}.Any(n=>(string?)n["status"]!="in_progress"||Strings(n,"evidence").Length!=0)||
       new[]{green,verify}.Any(n=>(string?)n["status"]!="planned"||Strings(n,"evidence").Length!=0)||
       !Strings(chunk,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
       !Strings(chunk,"commands").SequenceEqual(commands,StringComparer.Ordinal)||
       (string?)chunk["readiness"]!=(target?afterReadiness:beforeReadiness)||
       (string?)chunk["refinement"]!=(target?afterRefinement:beforeRefinement)||
       new[]{"M14-W02-C03","M14-W02-C04"}.Any(id=>(string?)Find(root,"chunks",id)["status"]!="planned"))
        throw new InvalidOperationException("RS886 canonical baseline or target mismatch.");
    if(!target)
    {
        chunk["files"]=p.Json.StringArray(afterFiles);
        chunk["readiness"]=afterReadiness;chunk["refinement"]=afterRefinement;
        root["plan_version"]="0.1.553";
    }
});
foreach(var id in new string[]{"M14","M14-W02","M14-W02-C02","M14-W02-C02-T1","M14-W02-C02-T1-R"})p.ProjectPlan.RequireNodeState(id,"in-progress");
foreach(var id in new string[]{"M14-W01","M14-W01-C01","M14-W01-C02","M14-W01-C03","M14-W01-C04","M12","M16-W02-C03","M14-W02-C01","M14-W02-C01-T1","M14-W02-C01-T1-R","M14-W02-C01-T1-G","M14-W02-C01-T1-V"})p.ProjectPlan.RequireNodeState(id,"done");
foreach(var id in new string[]{"M13","M13-W01-C03","M15","M15-W01-C05","M16","M16-W02"})p.ProjectPlan.RequireNodeState(id,"blocked");
foreach(var id in new string[]{"M14-W02-C02-T1-G","M14-W02-C02-T1-V","M14-W02-C03","M14-W02-C04","M13-W02-C05","M15-W01-C04","M16-W02-C04","M17","M20"})p.ProjectPlan.RequireNodeState(id,"not-ready");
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
