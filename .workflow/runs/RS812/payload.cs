using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS811",1,"docs: close bounded temporal VERIFY and ready representation RED","0.1.82",0,0,0,true);
p.Require.JsonValueEquals(".workflow/runs/RS811/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS811/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
foreach(var id in new string[]{"M12","M14-W01-C01","M14-W01-C01-T1","M14-W01-C01-T1-A","M14-W01-C01-T1-B","M14-W01-C01-T1-C","M14-W01-C02","M14-W01-C02-T1","M14-W01-C02-T1-R","M14-W01-C02-T1-G","M14-W01-C02-T1-V","M16-W02-C03"})p.ProjectPlan.RequireNodeState(id,"done");
foreach(var id in new string[]{"M13","M13-W01-C03","M15","M15-W01-C05","M16","M16-W02"})p.ProjectPlan.RequireNodeState(id,"blocked");
foreach(var id in new string[]{"M13-W02-C05","M15-W01-C04","M16-W02-C04","M14-W02","M14-W01-C04","M14-W01-C03-T1-G","M14-W01-C03-T1-V","M17","M20"})p.ProjectPlan.RequireNodeState(id,"not-ready");
foreach(var id in new string[]{"M14","M14-W01"})p.ProjectPlan.RequireNodeState(id,"in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.478"),JsonValue.Create("0.1.479"));
foreach(var path in new string[]{"docs/engineering/ObserveM14TemporalRepresentationSurface.cs","docs/planning/evidence/m14-temporal-representation-oracles.json","docs/planning/decisions/m14-temporal-representation-red-observation-rs812.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
string[] beforeFiles=new string[]{"docs/planning/decisions/m14-temporal-core-verify-closure-and-representation-red-readiness-rs811.md","docs/planning/decisions/m14-temporal-architecture-decision-rs794.md","docs/planning/decisions/m14-temporal-observation-closure-rs793.md","docs/engineering/ObserveM14TemporalSourceInventory.cs","docs/engineering/ObserveM14TemporalValueSurface.cs","docs/planning/evidence/m14-bcl-temporal-oracles-rs787.json","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactRationalBudget.cs","src/projects/dw.tools.math.temporal/TemporalInstant.cs","src/projects/dw.tools.math.temporal/SignedElapsedDuration.cs","src/projects/dw.tools.math.temporal/OffsetCivilDateTime.cs","src/projects/dw.tools.math.temporal/CivilDate.cs","src/projects/dw.tools.math.temporal/CivilTime.cs","src/projects/dw.tools.math.temporal/TemporalExactPolicy.cs","src/projects/dw.tools.math.temporal/dw.tools.math.temporal.csproj","src/projects/dw.tools.math.temporal/packages.lock.json","tests/projects/dw.tools.math.temporal.tests/M14IndependentTemporalReferenceTests.cs","docs/engineering/ObserveM14TemporalRepresentationSurface.cs","docs/planning/evidence/m14-temporal-representation-oracles.json"};
string[] afterFiles=new string[]{"docs/planning/decisions/m14-temporal-core-verify-closure-and-representation-red-readiness-rs811.md","docs/planning/decisions/m14-temporal-architecture-decision-rs794.md","docs/planning/decisions/m14-temporal-observation-closure-rs793.md","docs/engineering/ObserveM14TemporalSourceInventory.cs","docs/engineering/ObserveM14TemporalValueSurface.cs","docs/planning/evidence/m14-bcl-temporal-oracles-rs787.json","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactRationalBudget.cs","src/projects/dw.tools.math.temporal/TemporalInstant.cs","src/projects/dw.tools.math.temporal/SignedElapsedDuration.cs","src/projects/dw.tools.math.temporal/OffsetCivilDateTime.cs","src/projects/dw.tools.math.temporal/CivilDate.cs","src/projects/dw.tools.math.temporal/CivilTime.cs","src/projects/dw.tools.math.temporal/TemporalExactPolicy.cs","src/projects/dw.tools.math.temporal/dw.tools.math.temporal.csproj","src/projects/dw.tools.math.temporal/packages.lock.json","tests/projects/dw.tools.math.temporal.tests/M14IndependentTemporalReferenceTests.cs","docs/engineering/ObserveM14TemporalRepresentationSurface.cs","docs/planning/evidence/m14-temporal-representation-oracles.json",".aura/workflow/reports/RS811/attempt-001.json",".workflow/runs/RS811/preparation-proof.json","docs/planning/decisions/m14-temporal-representation-red-observation-rs812.md"};
string[] commands=new string[]{"dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet run --file docs/engineering/ObserveM14TemporalRepresentationSurface.cs"};
const string beforeReadiness="Ready for bounded C03 RED source/contract observation only; freeze independent conversion, range, resolution, ambiguity and refusal oracles before any production change. GREEN and VERIFY remain planned.";
const string afterReadiness="RS812 activates C03 RED and freezes 76 proposed representation conversion, resolution and refusal rows across nine families. Pinned lexical source/authority observation only; actual compiled gap, standards/profile boundaries and adapter admission remain RED work.";
const string beforeRefinement="Start with the exact provider-neutral core and RS794 conversion decision. Adapt the existing read-only C# inventory to the planned docs/engineering/ObserveM14TemporalRepresentationSurface.cs; inspect tracked src/tests and relevant project/lock/config paths, distinguish lexical candidates from compiled API and observed BCL behavior. Freeze independent literal rows in planned docs/planning/evidence/m14-temporal-representation-oracles.json for ISO8601/RFC3339 (explicit offset/scale, ambiguous precision and leap literals), Unix s/ms/us/ns including negative epoch fractions, CLR ticks (100 ns), OLE, Excel 1900/1904 including phantom day, Julian/MJD, NTP (era and fractional resolution), GPS/TAI/UTC unsupported scale/refusal unless independently qualified. Specify exact rational expected values, finite bounds, loss/refusal and explicit rounding policy candidates; do not assume interchangeability or admission. Initial observation command dotnet run --file docs/engineering/ObserveM14TemporalRepresentationSurface.cs; this file and oracle are planned, not present or qualified. Later RED refinement must establish actual compiler/API gaps, adapter-specific acceptance, exact mutation paths and focused locked tests before GREEN. Split representation families into bounded runs; preserve all accepted families with explicit admit/refuse/defer decisions. No production NodaTime, zone, registry or publication changes.";
const string afterRefinement="Start with the exact provider-neutral core and RS794 conversion decision. Adapt the existing read-only C# inventory to the planned docs/engineering/ObserveM14TemporalRepresentationSurface.cs; inspect tracked src/tests and relevant project/lock/config paths, distinguish lexical candidates from compiled API and observed BCL behavior. Freeze independent literal rows in planned docs/planning/evidence/m14-temporal-representation-oracles.json for ISO8601/RFC3339 (explicit offset/scale, ambiguous precision and leap literals), Unix s/ms/us/ns including negative epoch fractions, CLR ticks (100 ns), OLE, Excel 1900/1904 including phantom day, Julian/MJD, NTP (era and fractional resolution), GPS/TAI/UTC unsupported scale/refusal unless independently qualified. Specify exact rational expected values, finite bounds, loss/refusal and explicit rounding policy candidates; do not assume interchangeability or admission. Initial observation command dotnet run --file docs/engineering/ObserveM14TemporalRepresentationSurface.cs; this file and oracle are planned, not present or qualified. Later RED refinement must establish actual compiler/API gaps, adapter-specific acceptance, exact mutation paths and focused locked tests before GREEN. Split representation families into bounded runs; preserve all accepted families with explicit admit/refuse/defer decisions. No production NodaTime, zone, registry or publication changes. RS812 freezes 76 independently authored proposed rows and introduces the pinned read-only representation source inventory. Exact epoch/reference arithmetic is distinct from standards conformance, product behavior and future API selection. Preserve all family rows and refine precise scopes, bounds, syntax and loss contracts before GREEN; no historical oracle rewrite.";
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.479";
    if(!target&&(string?)root["plan_version"]!="0.1.478")throw new InvalidOperationException("RS812 version.");
    var previous=Find(root,"chunks","M14-W01-C02");
    var chunk=Find(root,"chunks","M14-W01-C03");
    var task=Find(chunk,"tasks","M14-W01-C03-T1");
    var red=Find(task,"subtasks","M14-W01-C03-T1-R");
    var green=Find(task,"subtasks","M14-W01-C03-T1-G");
    var verify=Find(task,"subtasks","M14-W01-C03-T1-V");
    if((string?)previous["status"]!="done"||
       new[]{chunk,task,red}.Any(n=>(string?)n["status"]!=(target?"in_progress":"ready")||Strings(n,"evidence").Length!=0)||
       new[]{green,verify}.Any(n=>(string?)n["status"]!="planned"||Strings(n,"evidence").Length!=0)||
       !Strings(chunk,"depends_on").SequenceEqual(new[]{"M14-W01-C02"},StringComparer.Ordinal)||Strings(chunk,"external_dependencies").Length!=0||
       !Strings(chunk,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
       !Strings(chunk,"commands").SequenceEqual(commands,StringComparer.Ordinal)||
       (string?)chunk["readiness"]!=(target?afterReadiness:beforeReadiness)||
       (string?)chunk["refinement"]!=(target?afterRefinement:beforeRefinement))
        throw new InvalidOperationException("RS812 canonical baseline or target mismatch.");
    if(!target)
    {
        foreach(var n in new[]{chunk,task,red})n["status"]="in_progress";
        chunk["files"]=p.Json.StringArray(afterFiles);
        chunk["readiness"]=afterReadiness;chunk["refinement"]=afterRefinement;
        root["plan_version"]="0.1.479";
    }
});
foreach(var id in new string[]{"M14-W01-C03","M14-W01-C03-T1","M14-W01-C03-T1-R"})p.ProjectPlan.TransitionNode(id,"ready","in-progress");
foreach(var id in new string[]{"M14-W01-C03","M14-W01-C03-T1","M14-W01-C03-T1-R"})p.ProjectPlan.RequireNodeState(id,"in-progress");
p.ProjectPlan.RequireNodeState("M14-W01-C03-T1-G","not-ready");
p.ProjectPlan.RequireNodeState("M14-W01-C03-T1-V","not-ready");
p.ProjectPlan.RequireNodeState("M14-W01-C04","not-ready");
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
