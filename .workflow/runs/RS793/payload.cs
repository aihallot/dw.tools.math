using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS792",1,"test: observe synthetic and version-pinned NodaTime zone boundaries","0.1.82",0,0,0,true, expectedCorrectionMode: false, expectedCorrectionSourceAttempt: null);
p.Require.JsonValueEquals(".aura/workflow/reports/RS792/attempt-001.json","/boundaryViolations",new JsonArray());
p.Require.JsonValueEquals(".aura/workflow/reports/RS792/attempt-001.json","/validations/0/Id",JsonValue.Create("math-rs792-independent-nodatime-zones"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS792/attempt-001.json","/validations/0/ExitCode",JsonValue.Create(0));
p.Require.JsonValueEquals(".workflow/runs/RS792/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(2));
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
p.ProjectPlan.RequireNodeState("M14","in-progress");
p.ProjectPlan.RequireNodeState("M14-W01","in-progress");
p.ProjectPlan.RequireNodeState("M14-W01-C01","in-progress");
p.ProjectPlan.RequireNodeState("M14-W01-C01-T1","in-progress");
p.ProjectPlan.RequireNodeState("M14-W01-C01-T1-A","done");
p.ProjectPlan.RequireNodeState("M14-W01-C02","not-ready");
p.ProjectPlan.RequireNodeState("M14-W02","not-ready");
p.ProjectPlan.RequireNodeState("M17","not-ready");
p.ProjectPlan.RequireNodeState("M20","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.465"),JsonValue.Create("0.1.466"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m14-temporal-observation-closure-rs793.md"));
string[] beforeFiles=["docs/planning/decisions/m16-scientific-registry-hold-and-m14-temporal-question-readiness-rs783.md","docs/planning/decisions/math-2.0-independent-domain-replan-rs632.md","docs/planning/decisions/m16-electrochemistry-closure-and-scientific-registry-dependency-disposition-rs782.md",".aura/workflow/reports/RS782/attempt-001.json",".workflow/runs/RS782/preparation-proof.json","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/Duration.cs","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/dw.quantities.csproj","src/projects/dw.quantities/packages.lock.json","tests/projects/dw.quantities.tests/M16KinematicsNominalGreenTests.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","Directory.Packages.props","global.json","docs/planning/ValidatePlan.cs","docs/planning/decisions/m14-temporal-provider-contract-question-rs784.md","src/projects/dw.quantities/NominalQuantityContract.cs","src/projects/dw.tools.math.scientific/ExactKinematics.cs","src/projects/dw.tools.math.scientific/BoundedFinancialMath64.cs","src/projects/dw.tools.math.scientific/M6W02C04Boundary64.cs","src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj","src/projects/dw.tools.math.scientific/packages.lock.json","tests/projects/dw.tools.math.scientific.tests/M16KinematicsGreenTests.cs","tests/projects/dw.tools.math.scientific.tests/BoundedFinancialMath64AliasTests.cs","tests/projects/dw.tools.math.scientific.tests/dw.tools.math.scientific.tests.csproj","Directory.Build.props","NuGet.config",".aura/workflow/reports/RS783/attempt-001.json",".workflow/runs/RS783/preparation-proof.json","docs/planning/decisions/m14-temporal-observation-protocol-rs785.md",".aura/workflow/reports/RS784/attempt-001.json",".workflow/runs/RS784/preparation-proof.json","docs/planning/decisions/m14-temporal-source-inventory-rs786.md","docs/engineering/ObserveM14TemporalSourceInventory.cs",".aura/workflow/reports/RS785/attempt-001.json",".workflow/runs/RS785/preparation-proof.json"];
string[] afterFiles=["docs/planning/decisions/m16-scientific-registry-hold-and-m14-temporal-question-readiness-rs783.md","docs/planning/decisions/math-2.0-independent-domain-replan-rs632.md","docs/planning/decisions/m16-electrochemistry-closure-and-scientific-registry-dependency-disposition-rs782.md",".aura/workflow/reports/RS782/attempt-001.json",".workflow/runs/RS782/preparation-proof.json","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/Duration.cs","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/dw.quantities.csproj","src/projects/dw.quantities/packages.lock.json","tests/projects/dw.quantities.tests/M16KinematicsNominalGreenTests.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","Directory.Packages.props","global.json","docs/planning/ValidatePlan.cs","docs/planning/decisions/m14-temporal-provider-contract-question-rs784.md","src/projects/dw.quantities/NominalQuantityContract.cs","src/projects/dw.tools.math.scientific/ExactKinematics.cs","src/projects/dw.tools.math.scientific/BoundedFinancialMath64.cs","src/projects/dw.tools.math.scientific/M6W02C04Boundary64.cs","src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj","src/projects/dw.tools.math.scientific/packages.lock.json","tests/projects/dw.tools.math.scientific.tests/M16KinematicsGreenTests.cs","tests/projects/dw.tools.math.scientific.tests/BoundedFinancialMath64AliasTests.cs","tests/projects/dw.tools.math.scientific.tests/dw.tools.math.scientific.tests.csproj","Directory.Build.props","NuGet.config",".aura/workflow/reports/RS783/attempt-001.json",".workflow/runs/RS783/preparation-proof.json","docs/planning/decisions/m14-temporal-observation-protocol-rs785.md",".aura/workflow/reports/RS784/attempt-001.json",".workflow/runs/RS784/preparation-proof.json","docs/planning/decisions/m14-temporal-source-inventory-rs786.md","docs/engineering/ObserveM14TemporalSourceInventory.cs",".aura/workflow/reports/RS785/attempt-001.json",".workflow/runs/RS785/preparation-proof.json",".aura/workflow/reports/RS786/attempt-002.json",".workflow/runs/RS786/preparation-proof.json","docs/planning/decisions/m14-bcl-temporal-observation-rs787.md",".aura/workflow/reports/RS787/attempt-001.json",".workflow/runs/RS787/preparation-proof.json","docs/planning/decisions/m14-temporal-retained-regressions-rs788.md",".aura/workflow/reports/RS788/attempt-001.json",".workflow/runs/RS788/preparation-proof.json","docs/planning/decisions/m14-nodatime-candidate-custody-rs789.md",".aura/workflow/reports/RS789/attempt-001.json",".workflow/runs/RS789/preparation-proof.json","docs/planning/decisions/m14-nodatime-isolated-restore-rs790.md",".aura/workflow/reports/RS790/attempt-002.json",".workflow/runs/RS790/preparation-proof.json","docs/planning/decisions/m14-nodatime-runtime-oracles-rs791.md",".aura/workflow/reports/RS791/attempt-001.json",".workflow/runs/RS791/preparation-proof.json","docs/planning/decisions/m14-nodatime-zone-oracles-rs792.md",".aura/workflow/reports/RS792/attempt-001.json",".workflow/runs/RS792/preparation-proof.json","docs/engineering/ObserveM14BclTemporal.cs","docs/planning/evidence/m14-bcl-temporal-oracles-rs787.json","tests/projects/dw.quantities.tests/M14TemporalPhysicalDurationTests.cs","docs/engineering/AcquireM14NodaTimeCandidate.cs","docs/engineering/RestoreM14NodaTimeCandidate.cs","docs/engineering/ObserveM14NodaTimeCandidate.cs","docs/engineering/fixtures/M14NodaTimeRuntime.cs","docs/engineering/ObserveM14NodaTimeZones.cs","docs/engineering/fixtures/M14NodaTimeZones.cs","docs/planning/decisions/m14-temporal-observation-closure-rs793.md"];
string[] beforeCommands=["dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet run --file docs/engineering/ObserveM14TemporalSourceInventory.cs"];
string[] afterCommands=["dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet run --file docs/engineering/ObserveM14TemporalSourceInventory.cs","dotnet run --file docs/engineering/ObserveM14BclTemporal.cs","dotnet run --file docs/engineering/AcquireM14NodaTimeCandidate.cs","dotnet run --file docs/engineering/RestoreM14NodaTimeCandidate.cs","dotnet run --file docs/engineering/ObserveM14NodaTimeCandidate.cs","dotnet run --file docs/engineering/ObserveM14NodaTimeZones.cs","dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter \"FullyQualifiedName~M14TemporalPhysicalDurationTests|FullyQualifiedName~M16KinematicsNominalGreenTests\" --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true","dotnet test tests/projects/dw.tools.math.scientific.tests/dw.tools.math.scientific.tests.csproj --configuration Release --filter \"FullyQualifiedName~M16KinematicsGreenTests|FullyQualifiedName~BoundedFinancialMath64AliasTests|FullyQualifiedName~M6W02C04T2Tests\" --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true"];
string[] completedEvidence=["docs/planning/decisions/m14-temporal-source-inventory-rs786.md",".aura/workflow/reports/RS786/attempt-002.json",".workflow/runs/RS786/preparation-proof.json","docs/planning/decisions/m14-bcl-temporal-observation-rs787.md",".aura/workflow/reports/RS787/attempt-001.json",".workflow/runs/RS787/preparation-proof.json","docs/planning/decisions/m14-temporal-retained-regressions-rs788.md",".aura/workflow/reports/RS788/attempt-001.json",".workflow/runs/RS788/preparation-proof.json","docs/planning/decisions/m14-nodatime-candidate-custody-rs789.md",".aura/workflow/reports/RS789/attempt-001.json",".workflow/runs/RS789/preparation-proof.json","docs/planning/decisions/m14-nodatime-isolated-restore-rs790.md",".aura/workflow/reports/RS790/attempt-002.json",".workflow/runs/RS790/preparation-proof.json","docs/planning/decisions/m14-nodatime-runtime-oracles-rs791.md",".aura/workflow/reports/RS791/attempt-001.json",".workflow/runs/RS791/preparation-proof.json","docs/planning/decisions/m14-nodatime-zone-oracles-rs792.md",".aura/workflow/reports/RS792/attempt-001.json",".workflow/runs/RS792/preparation-proof.json","docs/engineering/ObserveM14BclTemporal.cs","docs/planning/evidence/m14-bcl-temporal-oracles-rs787.json","tests/projects/dw.quantities.tests/M14TemporalPhysicalDurationTests.cs","docs/engineering/AcquireM14NodaTimeCandidate.cs","docs/engineering/RestoreM14NodaTimeCandidate.cs","docs/engineering/ObserveM14NodaTimeCandidate.cs","docs/engineering/fixtures/M14NodaTimeRuntime.cs","docs/engineering/ObserveM14NodaTimeZones.cs","docs/engineering/fixtures/M14NodaTimeZones.cs","docs/planning/decisions/m14-temporal-observation-closure-rs793.md"];
const string beforeReadiness="RS786 activates only Observation and executes a pinned lexical temporal source and dependency-authority inventory. BCL and candidate runtime observations, provider custody and Decision remain separate.";
const string afterReadiness="RS793 closes bounded temporal Observation from RS786–RS792 durable evidence (108 literal rows and 108 separate regression tests), and readies Decision only. Compare exact/BCL-only, isolated NodaTime adapter or deferral with explicit scope, precision, zone-version, clock and time-scale dispositions. No provider admission or production/publication/registry change.";
const string beforeRefinement="Question: inventory the actual exact quantity/time substrate and existing temporal use sites, project/lock/provider authorities and previous admitted semantics. Preserve the nonnegative physical Duration and explicit exact quantity bridge; do not broaden it to signed elapsed differences or calendar periods. Compare provider-neutral instant, signed elapsed duration, calendar period, local date/time, offset date/time and explicitly zone-resolved representations. Compare .NET DateOnly/TimeOnly/DateTimeOffset/TimeZoneInfo/TimeProvider, existing exact rational arithmetic and a separately version-pinned Noda Time candidate; no dependency or provider choice in readiness. Record ranges, resolutions, offset bounds, zone-rule source/version, platform behavior, license and dependency footprint, deterministic behavior and loss/refusal policies. Separate civil/calendar arithmetic from elapsed time, clock acquisition from pure computation, time scale and leap-second support from UTC-like epoch conversion. Define finite independent oracle criteria before Observation: Gregorian leap 2000 versus 1900, month-end and negative interval cases, UTC/offset equality versus local identity, 100-ns CLR tick granularity, DST gap/fold with explicit policy and version-pinned rules, out-of-range/overflow and unsupported leap-second/scale refusal. Use synthetic rules where possible; named-zone observations must record source/version/platform or explicitly state the limitation. No new public contract, production project, provider admission, ambient system clock/zone, public package or registry mutation. Question is documentary and evidence-bound; Observation requires separately refined executable commands and pinned source references, and Decision must follow actual evidence. M14 precedes M17 because the irregular-series bridge consumes temporal C03; no alteration to any dependency edge or original acceptance. RS784 specifies the source inventory, the BCL and NodaTime 3.3.7 comparison candidate, mathematical oracles, and exact evidence/refusal requirements. Observation must use a separately prepared isolated executable corpus and pinned package/runtime/zone authorities; package acquisition, audit, restore, measurements and provider decision have not occurred. RS785 freezes the observation sequence, exact commands to refine, literal row expectations, source/zone evidence and acquisition boundaries. A local BCL result is not provider admission; missing or inconsistent candidate custody remains explicit and blocks a candidate decision. RS786 compares tracked path inventory to RS785, records checkout byte SHA-256, path/line/identifier candidates, project and lock witnesses, and runtime identity; classifications are lexical hints, not API or semantic admission. Next: finite independent BCL oracle rows.";
const string afterRefinement="Question: inventory the actual exact quantity/time substrate and existing temporal use sites, project/lock/provider authorities and previous admitted semantics. Preserve the nonnegative physical Duration and explicit exact quantity bridge; do not broaden it to signed elapsed differences or calendar periods. Compare provider-neutral instant, signed elapsed duration, calendar period, local date/time, offset date/time and explicitly zone-resolved representations. Compare .NET DateOnly/TimeOnly/DateTimeOffset/TimeZoneInfo/TimeProvider, existing exact rational arithmetic and a separately version-pinned Noda Time candidate; no dependency or provider choice in readiness. Record ranges, resolutions, offset bounds, zone-rule source/version, platform behavior, license and dependency footprint, deterministic behavior and loss/refusal policies. Separate civil/calendar arithmetic from elapsed time, clock acquisition from pure computation, time scale and leap-second support from UTC-like epoch conversion. Define finite independent oracle criteria before Observation: Gregorian leap 2000 versus 1900, month-end and negative interval cases, UTC/offset equality versus local identity, 100-ns CLR tick granularity, DST gap/fold with explicit policy and version-pinned rules, out-of-range/overflow and unsupported leap-second/scale refusal. Use synthetic rules where possible; named-zone observations must record source/version/platform or explicitly state the limitation. No new public contract, production project, provider admission, ambient system clock/zone, public package or registry mutation. Question is documentary and evidence-bound; Observation requires separately refined executable commands and pinned source references, and Decision must follow actual evidence. M14 precedes M17 because the irregular-series bridge consumes temporal C03; no alteration to any dependency edge or original acceptance. RS784 specifies the source inventory, the BCL and NodaTime 3.3.7 comparison candidate, mathematical oracles, and exact evidence/refusal requirements. Observation must use a separately prepared isolated executable corpus and pinned package/runtime/zone authorities; package acquisition, audit, restore, measurements and provider decision have not occurred. RS785 freezes the observation sequence, exact commands to refine, literal row expectations, source/zone evidence and acquisition boundaries. A local BCL result is not provider admission; missing or inconsistent candidate custody remains explicit and blocks a candidate decision. RS786 compares tracked path inventory to RS785, records checkout byte SHA-256, path/line/identifier candidates, project and lock witnesses, and runtime identity; classifications are lexical hints, not API or semantic admission. Next: finite independent BCL oracle rows. RS793 reconciles the seven successful observation receipts and preparation proofs, including correction/pre-attempt provenance; closes Observation on finite evidence, records all unqualified scopes explicitly, and readies Decision only. The previous statements of pending observations describe historical milestones, not current status.";
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.466";
    if(!target&&(string?)root["plan_version"]!="0.1.465")throw new InvalidOperationException("RS793 version.");
    var chunk=Find(root,"chunks","M14-W01-C01");
    var task=Find(chunk,"tasks","M14-W01-C01-T1");
    var question=Find(task,"subtasks","M14-W01-C01-T1-A");
    var observation=Find(task,"subtasks","M14-W01-C01-T1-B");
    var decision=Find(task,"subtasks","M14-W01-C01-T1-C");
    if((string?)chunk["status"]!="in_progress"||(string?)task["status"]!="in_progress"||
        (string?)question["status"]!="done"||(string?)observation["status"]!=(target?"done":"in_progress")||
        (string?)decision["status"]!=(target?"ready":"planned")||
        !Strings(observation,"evidence").SequenceEqual(target?completedEvidence:Array.Empty<string>(),StringComparer.Ordinal)||
        Strings(decision,"evidence").Length!=0||
        !Strings(chunk,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
        !Strings(chunk,"commands").SequenceEqual(target?afterCommands:beforeCommands,StringComparer.Ordinal)||
        (string?)chunk["readiness"]!=(target?afterReadiness:beforeReadiness)||
        (string?)chunk["refinement"]!=(target?afterRefinement:beforeRefinement))
        throw new InvalidOperationException("RS793 canonical baseline or target mismatch.");
    if(!target)
    {
        observation["status"]="done";observation["evidence"]=p.Json.StringArray(completedEvidence);
        decision["status"]="ready";
        chunk["files"]=p.Json.StringArray(afterFiles);chunk["commands"]=p.Json.StringArray(afterCommands);
        chunk["readiness"]=afterReadiness;chunk["refinement"]=afterRefinement;
        root["plan_version"]="0.1.466";
    }
});
p.ProjectPlan.ConvergeNodeToDone("M14-W01-C01-T1-B");
p.ProjectPlan.TransitionNode("M14-W01-C01-T1-C","not-ready","ready");
p.ProjectPlan.RequireNodeState("M14-W01-C01-T1-B","done");
p.ProjectPlan.RequireNodeState("M14-W01-C01-T1-C","ready");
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
p.ProjectPlan.RequireNodeState("M14","in-progress");
p.ProjectPlan.RequireNodeState("M14-W01","in-progress");
p.ProjectPlan.RequireNodeState("M14-W01-C01","in-progress");
p.ProjectPlan.RequireNodeState("M14-W01-C01-T1","in-progress");
p.ProjectPlan.RequireNodeState("M14-W01-C01-T1-A","done");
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
