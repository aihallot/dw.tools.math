using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS812",2,"test: freeze temporal representation oracles and observe conversion surface","0.1.82",1,0,1,false,true,1);
p.Require.JsonValueEquals(".workflow/runs/RS812/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS812/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Require.JsonValueEquals(".aura/workflow/reports/RS812/attempt-002.json","/validations/0/Id",JsonValue.Create("math-rs812-representation-surface-inventory"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS812/attempt-002.json","/validations/0/ExitCode",JsonValue.Create(0));
foreach(var id in new string[]{"M12","M14-W01-C01","M14-W01-C02","M14-W01-C02-T1","M14-W01-C02-T1-R","M14-W01-C02-T1-G","M14-W01-C02-T1-V","M16-W02-C03"})p.ProjectPlan.RequireNodeState(id,"done");
foreach(var id in new string[]{"M13","M13-W01-C03","M15","M15-W01-C05","M16","M16-W02"})p.ProjectPlan.RequireNodeState(id,"blocked");
foreach(var id in new string[]{"M13-W02-C05","M15-W01-C04","M16-W02-C04","M14-W02","M14-W01-C04","M14-W01-C03-T1-G","M14-W01-C03-T1-V","M17","M20"})p.ProjectPlan.RequireNodeState(id,"not-ready");
foreach(var id in new string[]{"M14","M14-W01","M14-W01-C03","M14-W01-C03-T1","M14-W01-C03-T1-R"})p.ProjectPlan.RequireNodeState(id,"in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.479"),JsonValue.Create("0.1.480"));
foreach(var path in new string[]{"docs/engineering/ObserveM14UnixRepresentationCompilerRed.cs","docs/planning/decisions/m14-uniform-unix-exact-contract-refinement-rs813.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
string[] beforeFiles=new string[]{"docs/planning/decisions/m14-temporal-core-verify-closure-and-representation-red-readiness-rs811.md","docs/planning/decisions/m14-temporal-architecture-decision-rs794.md","docs/planning/decisions/m14-temporal-observation-closure-rs793.md","docs/engineering/ObserveM14TemporalSourceInventory.cs","docs/engineering/ObserveM14TemporalValueSurface.cs","docs/planning/evidence/m14-bcl-temporal-oracles-rs787.json","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactRationalBudget.cs","src/projects/dw.tools.math.temporal/TemporalInstant.cs","src/projects/dw.tools.math.temporal/SignedElapsedDuration.cs","src/projects/dw.tools.math.temporal/OffsetCivilDateTime.cs","src/projects/dw.tools.math.temporal/CivilDate.cs","src/projects/dw.tools.math.temporal/CivilTime.cs","src/projects/dw.tools.math.temporal/TemporalExactPolicy.cs","src/projects/dw.tools.math.temporal/dw.tools.math.temporal.csproj","src/projects/dw.tools.math.temporal/packages.lock.json","tests/projects/dw.tools.math.temporal.tests/M14IndependentTemporalReferenceTests.cs","docs/engineering/ObserveM14TemporalRepresentationSurface.cs","docs/planning/evidence/m14-temporal-representation-oracles.json",".aura/workflow/reports/RS811/attempt-001.json",".workflow/runs/RS811/preparation-proof.json","docs/planning/decisions/m14-temporal-representation-red-observation-rs812.md"};
string[] afterFiles=new string[]{"docs/planning/decisions/m14-temporal-core-verify-closure-and-representation-red-readiness-rs811.md","docs/planning/decisions/m14-temporal-architecture-decision-rs794.md","docs/planning/decisions/m14-temporal-observation-closure-rs793.md","docs/engineering/ObserveM14TemporalSourceInventory.cs","docs/engineering/ObserveM14TemporalValueSurface.cs","docs/planning/evidence/m14-bcl-temporal-oracles-rs787.json","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactRationalBudget.cs","src/projects/dw.tools.math.temporal/TemporalInstant.cs","src/projects/dw.tools.math.temporal/SignedElapsedDuration.cs","src/projects/dw.tools.math.temporal/OffsetCivilDateTime.cs","src/projects/dw.tools.math.temporal/CivilDate.cs","src/projects/dw.tools.math.temporal/CivilTime.cs","src/projects/dw.tools.math.temporal/TemporalExactPolicy.cs","src/projects/dw.tools.math.temporal/dw.tools.math.temporal.csproj","src/projects/dw.tools.math.temporal/packages.lock.json","tests/projects/dw.tools.math.temporal.tests/M14IndependentTemporalReferenceTests.cs","docs/engineering/ObserveM14TemporalRepresentationSurface.cs","docs/planning/evidence/m14-temporal-representation-oracles.json",".aura/workflow/reports/RS811/attempt-001.json",".workflow/runs/RS811/preparation-proof.json","docs/planning/decisions/m14-temporal-representation-red-observation-rs812.md",".aura/workflow/reports/RS812/attempt-002.json",".workflow/runs/RS812/preparation-proof.json","src/projects/dw.quantities/ExactDecimalFormatter.cs","docs/engineering/VerifyM14CompleteTemporalCompilerContracts.cs","docs/engineering/ObserveM14UnixRepresentationCompilerRed.cs","docs/planning/decisions/m14-uniform-unix-exact-contract-refinement-rs813.md"};
string[] beforeCommands=new string[]{"dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet run --file docs/engineering/ObserveM14TemporalRepresentationSurface.cs"};
string[] afterCommands=new string[]{"dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet run --file docs/engineering/ObserveM14TemporalRepresentationSurface.cs","dotnet run --file docs/engineering/ObserveM14UnixRepresentationCompilerRed.cs -- --check"};
const string beforeReadiness="RS812 activates C03 RED and freezes 76 proposed representation conversion, resolution and refusal rows across nine families. Pinned lexical source/authority observation only; actual compiled gap, standards/profile boundaries and adapter admission remain RED work.";
const string afterReadiness="RS813 refines the first exact uniform Unix Int64 representation candidate by reusing the existing checked rational scaling contract and observes its compiled baseline gap. Other representation families and numeric rounding/loss policy remain RED work; no GREEN admission.";
const string beforeRefinement="Start with the exact provider-neutral core and RS794 conversion decision. Adapt the existing read-only C# inventory to the planned docs/engineering/ObserveM14TemporalRepresentationSurface.cs; inspect tracked src/tests and relevant project/lock/config paths, distinguish lexical candidates from compiled API and observed BCL behavior. Freeze independent literal rows in planned docs/planning/evidence/m14-temporal-representation-oracles.json for ISO8601/RFC3339 (explicit offset/scale, ambiguous precision and leap literals), Unix s/ms/us/ns including negative epoch fractions, CLR ticks (100 ns), OLE, Excel 1900/1904 including phantom day, Julian/MJD, NTP (era and fractional resolution), GPS/TAI/UTC unsupported scale/refusal unless independently qualified. Specify exact rational expected values, finite bounds, loss/refusal and explicit rounding policy candidates; do not assume interchangeability or admission. Initial observation command dotnet run --file docs/engineering/ObserveM14TemporalRepresentationSurface.cs; this file and oracle are planned, not present or qualified. Later RED refinement must establish actual compiler/API gaps, adapter-specific acceptance, exact mutation paths and focused locked tests before GREEN. Split representation families into bounded runs; preserve all accepted families with explicit admit/refuse/defer decisions. No production NodaTime, zone, registry or publication changes. RS812 freezes 76 independently authored proposed rows and introduces the pinned read-only representation source inventory. Exact epoch/reference arithmetic is distinct from standards conformance, product behavior and future API selection. Preserve all family rows and refine precise scopes, bounds, syntax and loss contracts before GREEN; no historical oracle rewrite.";
const string afterRefinement="Start with the exact provider-neutral core and RS794 conversion decision. Adapt the existing read-only C# inventory to the planned docs/engineering/ObserveM14TemporalRepresentationSurface.cs; inspect tracked src/tests and relevant project/lock/config paths, distinguish lexical candidates from compiled API and observed BCL behavior. Freeze independent literal rows in planned docs/planning/evidence/m14-temporal-representation-oracles.json for ISO8601/RFC3339 (explicit offset/scale, ambiguous precision and leap literals), Unix s/ms/us/ns including negative epoch fractions, CLR ticks (100 ns), OLE, Excel 1900/1904 including phantom day, Julian/MJD, NTP (era and fractional resolution), GPS/TAI/UTC unsupported scale/refusal unless independently qualified. Specify exact rational expected values, finite bounds, loss/refusal and explicit rounding policy candidates; do not assume interchangeability or admission. Initial observation command dotnet run --file docs/engineering/ObserveM14TemporalRepresentationSurface.cs; this file and oracle are planned, not present or qualified. Later RED refinement must establish actual compiler/API gaps, adapter-specific acceptance, exact mutation paths and focused locked tests before GREEN. Split representation families into bounded runs; preserve all accepted families with explicit admit/refuse/defer decisions. No production NodaTime, zone, registry or publication changes. RS812 freezes 76 independently authored proposed rows and introduces the pinned read-only representation source inventory. Exact epoch/reference arithmetic is distinct from standards conformance, product behavior and future API selection. Preserve all family rows and refine precise scopes, bounds, syntax and loss contracts before GREEN; no historical oracle rewrite. RS813 binds the proposed first exact Unix Int64 unit/facade signatures, mandatory scale/unit semantics, exact import and existing TryScaleToInt64 result/refusal reuse. Actual binary missing-type and untyped conversion observations precede implementation; nine retained substrate/core controls are not product Unix adapter results. Remaining 63 frozen rows, rounding/loss and all other representation families remain RED obligations.";
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.480";
    if(!target&&(string?)root["plan_version"]!="0.1.479")throw new InvalidOperationException("RS813 version.");
    var chunk=Find(root,"chunks","M14-W01-C03");
    var task=Find(chunk,"tasks","M14-W01-C03-T1");
    var red=Find(task,"subtasks","M14-W01-C03-T1-R");
    var green=Find(task,"subtasks","M14-W01-C03-T1-G");
    var verify=Find(task,"subtasks","M14-W01-C03-T1-V");
    if((string?)Find(root,"chunks","M14-W01-C02")["status"]!="done"||
       new[]{chunk,task,red}.Any(n=>(string?)n["status"]!="in_progress"||Strings(n,"evidence").Length!=0)||
       new[]{green,verify}.Any(n=>(string?)n["status"]!="planned"||Strings(n,"evidence").Length!=0)||
       !Strings(chunk,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
       !Strings(chunk,"commands").SequenceEqual(target?afterCommands:beforeCommands,StringComparer.Ordinal)||
       (string?)chunk["readiness"]!=(target?afterReadiness:beforeReadiness)||
       (string?)chunk["refinement"]!=(target?afterRefinement:beforeRefinement))
        throw new InvalidOperationException("RS813 canonical baseline or target mismatch.");
    if(!target)
    {
        chunk["files"]=p.Json.StringArray(afterFiles);chunk["commands"]=p.Json.StringArray(afterCommands);
        chunk["readiness"]=afterReadiness;chunk["refinement"]=afterRefinement;
        root["plan_version"]="0.1.480";
    }
});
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
