using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS835",1,"docs: close bounded representation VERIFY and ready zone RED","0.1.82",0,0,0,true);
p.Require.JsonValueEquals(".workflow/runs/RS835/preparation-proof.json","/payloadCompiled",JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS835/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Require.JsonValueEquals(".workflow/runs/RS835/preparation-proof.json","/preparationValidationIds",p.Json.StringArray(new string[]{"math-rs835-pinned-representation-verification-authority","math-rs835-native-roadmap-parity","math-rs835-planning-render-check","diff-check"}));
foreach(var id in new string[]{"M12","M14-W01-C01","M14-W01-C02","M14-W01-C02-T1","M14-W01-C02-T1-R","M14-W01-C02-T1-G","M14-W01-C02-T1-V","M14-W01-C03","M14-W01-C03-T1","M14-W01-C03-T1-R","M14-W01-C03-T1-G","M14-W01-C03-T1-V","M16-W02-C03"})p.ProjectPlan.RequireNodeState(id,"done");
foreach(var id in new string[]{"M13","M13-W01-C03","M15","M15-W01-C05","M16","M16-W02"})p.ProjectPlan.RequireNodeState(id,"blocked");
foreach(var id in new string[]{"M13-W02-C05","M15-W01-C04","M16-W02-C04","M14-W02","M14-W01-C04-T1-G","M14-W01-C04-T1-V","M17","M20"})p.ProjectPlan.RequireNodeState(id,"not-ready");
foreach(var id in new string[]{"M14","M14-W01"})p.ProjectPlan.RequireNodeState(id,"in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.502"),JsonValue.Create("0.1.503"));
foreach(var path in new string[]{"docs/engineering/ObserveM14VersionedZoneSurface.cs","docs/planning/evidence/m14-versioned-zone-oracles.json","docs/planning/decisions/m14-versioned-zone-red-observation-rs836.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
string[] beforeFiles=new string[]{"docs/planning/decisions/m14-representation-verify-closure-and-zone-red-readiness-rs835.md","docs/planning/decisions/m14-temporal-architecture-decision-rs794.md","docs/planning/decisions/m14-temporal-observation-closure-rs793.md","docs/planning/decisions/m14-nodatime-candidate-custody-rs789.md","docs/planning/decisions/m14-nodatime-isolated-restore-rs790.md","docs/planning/decisions/m14-nodatime-runtime-oracles-rs791.md","docs/planning/decisions/m14-nodatime-zone-oracles-rs792.md","docs/engineering/ObserveM14TemporalSourceInventory.cs","docs/engineering/ObserveM14TemporalRepresentationSurface.cs","docs/engineering/ObserveM14NodaTimeZones.cs","docs/engineering/fixtures/M14NodaTimeZones.cs","docs/engineering/RestoreM14NodaTimeCandidate.cs","src/projects/dw.tools.math.temporal/TemporalInstant.cs","src/projects/dw.tools.math.temporal/CivilDateTime.cs","src/projects/dw.tools.math.temporal/OffsetCivilDateTime.cs","src/projects/dw.tools.math.temporal/FixedUtcOffset.cs","src/projects/dw.tools.math.temporal/TemporalExactPolicy.cs","src/projects/dw.tools.math.temporal/dw.tools.math.temporal.csproj","src/projects/dw.tools.math.temporal/packages.lock.json","docs/planning/evidence/m14-temporal-representation-oracles.json","docs/engineering/ObserveM14VersionedZoneSurface.cs","docs/planning/evidence/m14-versioned-zone-oracles.json"};
string[] afterFiles=new string[]{"docs/planning/decisions/m14-representation-verify-closure-and-zone-red-readiness-rs835.md","docs/planning/decisions/m14-temporal-architecture-decision-rs794.md","docs/planning/decisions/m14-temporal-observation-closure-rs793.md","docs/planning/decisions/m14-nodatime-candidate-custody-rs789.md","docs/planning/decisions/m14-nodatime-isolated-restore-rs790.md","docs/planning/decisions/m14-nodatime-runtime-oracles-rs791.md","docs/planning/decisions/m14-nodatime-zone-oracles-rs792.md","docs/engineering/ObserveM14TemporalSourceInventory.cs","docs/engineering/ObserveM14TemporalRepresentationSurface.cs","docs/engineering/ObserveM14NodaTimeZones.cs","docs/engineering/fixtures/M14NodaTimeZones.cs","docs/engineering/RestoreM14NodaTimeCandidate.cs","src/projects/dw.tools.math.temporal/TemporalInstant.cs","src/projects/dw.tools.math.temporal/CivilDateTime.cs","src/projects/dw.tools.math.temporal/OffsetCivilDateTime.cs","src/projects/dw.tools.math.temporal/FixedUtcOffset.cs","src/projects/dw.tools.math.temporal/TemporalExactPolicy.cs","src/projects/dw.tools.math.temporal/dw.tools.math.temporal.csproj","src/projects/dw.tools.math.temporal/packages.lock.json","docs/planning/evidence/m14-temporal-representation-oracles.json","docs/engineering/ObserveM14VersionedZoneSurface.cs","docs/planning/evidence/m14-versioned-zone-oracles.json",".aura/workflow/reports/RS835/attempt-001.json",".workflow/runs/RS835/preparation-proof.json","docs/planning/decisions/m14-versioned-zone-red-observation-rs836.md"};
string[] commands=new string[]{"dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet run --file docs/engineering/ObserveM14VersionedZoneSurface.cs"};
const string beforeReadiness="Ready for bounded C04 RED source/contract observation only; freeze independently sourced versioned zone, explicit mapping, precision and refusal oracles. No provider or production admission; GREEN and VERIFY remain planned.";
const string afterReadiness="RS836 activates C04 RED and freezes 71 proposed independent zone references across 9 families with a pinned lexical source inventory. Exact public shape, provider identity and actual compiled gaps remain RED work; no product execution.";
const string beforeRefinement="Start from the RS794 separate versioned zone adapter decision, RS789–RS792 exact NodaTime 3.3.7 / TZDB 2026f mapping 49 candidate observations and the delivered provider-neutral temporal contracts. Reuse the read-only tracked-source inventory and existing candidate probes; planned docs/engineering/ObserveM14VersionedZoneSurface.cs and docs/planning/evidence/m14-versioned-zone-oracles.json are not yet present or qualified. Pin the delivered RS835 source tree, inspect src/tests/project/lock/config paths and distinguish lexical candidates, compiled public surfaces and historical provider-only observations. Freeze independent literal and policy references for Brussels/synthetic fold and gap boundaries, 23/25-hour local days, explicit earlier/later fold choices and strict gap refusal, historical second-level and fractional-hour offsets, IANA identifiers, Windows mapping with territory and pinned mapping identity, explicit ruleset/version replay and unavailable-version refusal, finite exact-to-provider range and nanosecond resolution refusal, and cross-platform/ambient-clock or host-zone independence. Use independent IANA/CLDR and civil-time authorities where needed, not provider outputs as expectations. Begin with the source observation command dotnet run --file docs/engineering/ObserveM14VersionedZoneSurface.cs; later RED refinements must establish exact ownership, compiled gaps, mutation paths, locked candidate/replay and platform qualification recipes, cost and failure boundaries before GREEN. Split into bounded runs. NodaTime remains an isolated candidate only; no provider types in Math public contracts, no dependency in the temporal core, no implicit OS-zone lookup, lenient gap normalization, version fallback, silent rounding, leap-aware UTC/TAI/GPS, registry or distribution admission. Preserve all accepted C04 criteria including historical/fractional offsets, Windows mapping, exact version replay and cross-platform evidence.";
const string afterRefinement="Start from the RS794 separate versioned zone adapter decision, RS789–RS792 exact NodaTime 3.3.7 / TZDB 2026f mapping 49 candidate observations and the delivered provider-neutral temporal contracts. Reuse the read-only tracked-source inventory and existing candidate probes; planned docs/engineering/ObserveM14VersionedZoneSurface.cs and docs/planning/evidence/m14-versioned-zone-oracles.json are not yet present or qualified. Pin the delivered RS835 source tree, inspect src/tests/project/lock/config paths and distinguish lexical candidates, compiled public surfaces and historical provider-only observations. Freeze independent literal and policy references for Brussels/synthetic fold and gap boundaries, 23/25-hour local days, explicit earlier/later fold choices and strict gap refusal, historical second-level and fractional-hour offsets, IANA identifiers, Windows mapping with territory and pinned mapping identity, explicit ruleset/version replay and unavailable-version refusal, finite exact-to-provider range and nanosecond resolution refusal, and cross-platform/ambient-clock or host-zone independence. Use independent IANA/CLDR and civil-time authorities where needed, not provider outputs as expectations. Begin with the source observation command dotnet run --file docs/engineering/ObserveM14VersionedZoneSurface.cs; later RED refinements must establish exact ownership, compiled gaps, mutation paths, locked candidate/replay and platform qualification recipes, cost and failure boundaries before GREEN. Split into bounded runs. NodaTime remains an isolated candidate only; no provider types in Math public contracts, no dependency in the temporal core, no implicit OS-zone lookup, lenient gap normalization, version fallback, silent rounding, leap-aware UTC/TAI/GPS, registry or distribution admission. Preserve all accepted C04 criteria including historical/fractional offsets, Windows mapping, exact version replay and cross-platform evidence. RS836 stages the pinned zone source inventory and freezes 71 independent proposed literal/policy references across 9 families, including historical IANA 2026f and CLDR 49 rows. Historical observations remain provider-only; bind actual public contract, exact data identities, compiled gaps, finite ranges and locked qualification before GREEN.";
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.503";
    if(!target&&(string?)root["plan_version"]!="0.1.502")throw new InvalidOperationException("RS836 version.");
    var previous=Find(root,"chunks","M14-W01-C03");
    var current=Find(root,"chunks","M14-W01-C04");
    var task=Find(current,"tasks","M14-W01-C04-T1");
    var red=Find(task,"subtasks","M14-W01-C04-T1-R");
    var green=Find(task,"subtasks","M14-W01-C04-T1-G");
    var verify=Find(task,"subtasks","M14-W01-C04-T1-V");
    if((string?)previous["status"]!="done"||
       new[]{current,task,red}.Any(n=>(string?)n["status"]!=(target?"in_progress":"ready")||Strings(n,"evidence").Length!=0)||
       new[]{green,verify}.Any(n=>(string?)n["status"]!="planned"||Strings(n,"evidence").Length!=0)||
       !Strings(current,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
       !Strings(current,"commands").SequenceEqual(commands,StringComparer.Ordinal)||
       (string?)current["readiness"]!=(target?afterReadiness:beforeReadiness)||
       (string?)current["refinement"]!=(target?afterRefinement:beforeRefinement))
        throw new InvalidOperationException("RS836 canonical baseline or target mismatch.");
    if(!target)
    {
        foreach(var n in new[]{current,task,red})n["status"]="in_progress";
        current["files"]=p.Json.StringArray(afterFiles);current["readiness"]=afterReadiness;current["refinement"]=afterRefinement;
        root["plan_version"]="0.1.503";
    }
});
foreach(var id in new string[]{"M14-W01-C04","M14-W01-C04-T1","M14-W01-C04-T1-R"})p.ProjectPlan.TransitionNode(id,"ready","in-progress");
foreach(var id in new string[]{"M14-W01-C04","M14-W01-C04-T1","M14-W01-C04-T1-R"})p.ProjectPlan.RequireNodeState(id,"in-progress");
foreach(var id in new string[]{"M12","M14-W01-C01","M14-W01-C02","M14-W01-C02-T1","M14-W01-C02-T1-R","M14-W01-C02-T1-G","M14-W01-C02-T1-V","M14-W01-C03","M14-W01-C03-T1","M14-W01-C03-T1-R","M14-W01-C03-T1-G","M14-W01-C03-T1-V","M16-W02-C03"})p.ProjectPlan.RequireNodeState(id,"done");
foreach(var id in new string[]{"M13","M13-W01-C03","M15","M15-W01-C05","M16","M16-W02"})p.ProjectPlan.RequireNodeState(id,"blocked");
foreach(var id in new string[]{"M13-W02-C05","M15-W01-C04","M16-W02-C04","M14-W02","M14-W01-C04-T1-G","M14-W01-C04-T1-V","M17","M20"})p.ProjectPlan.RequireNodeState(id,"not-ready");
foreach(var id in new string[]{"M14","M14-W01"})p.ProjectPlan.RequireNodeState(id,"in-progress");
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
