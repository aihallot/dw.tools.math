using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS782",1,"docs: close bounded electrochemistry VERIFY and preserve registry gates","0.1.82",0,0,0,true);
p.Require.JsonValueEquals(".aura/workflow/reports/RS782/attempt-001.json","/boundaryViolations",new JsonArray());
p.Require.JsonValueEquals(".workflow/runs/RS782/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.Require.JsonValueEquals(".aura/workflow/reports/RS782/attempt-001.json","/progress/completions/0/id",JsonValue.Create("M16-W02-C03"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS782/attempt-001.json","/progress/completions/1/id",JsonValue.Create("M16-W02-C03-T1"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS782/attempt-001.json","/progress/completions/2/id",JsonValue.Create("M16-W02-C03-T1-V"));
foreach(var id in new string[]{"M12","M16-W01","M16-W01-C01","M16-W01-C02","M16-W01-C03","M16-W01-C04","M16-W02-C01","M16-W02-C02","M16-W02-C03","M16-W02-C03-T1","M16-W02-C03-T1-V"})p.ProjectPlan.RequireNodeState(id,"done");
foreach(var id in new string[]{"M13","M13-W01-C03","M15","M15-W01","M15-W01-C05"})p.ProjectPlan.RequireNodeState(id,"blocked");
foreach(var id in new string[]{"M13-W02-C05","M15-W01-C04","M16-W02-C04","M16-W02-C04-T1","M16-W02-C04-T1-R","M16-W02-C04-T1-G","M16-W02-C04-T1-V","M14-W01-C01-T1-B","M14-W01-C01-T1-C","M17","M20"})p.ProjectPlan.RequireNodeState(id,"not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.461"),JsonValue.Create("0.1.462"));
foreach(var path in new string[]{"docs/planning/decisions/m16-scientific-registry-hold-and-m14-temporal-question-readiness-rs783.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
string[] currentC03Evidence=new string[]{".aura/workflow/reports/RS770/attempt-001.json",".workflow/runs/RS770/preparation-proof.json","docs/planning/decisions/m16-electrochemistry-substrate-red-observation-rs770.md",".aura/workflow/reports/RS771/attempt-001.json",".workflow/runs/RS771/preparation-proof.json","docs/planning/evidence/m16-electrochemistry-reference-oracles-rs771.json","docs/planning/decisions/m16-electrochemistry-reference-and-policy-red-rs771.md","docs/planning/decisions/m16-electrochemistry-red-closure-and-faraday-green-readiness-rs772.md",".aura/workflow/reports/RS773/attempt-001.json",".workflow/runs/RS773/preparation-proof.json",".aura/workflow/reports/RS774/attempt-001.json",".workflow/runs/RS774/preparation-proof.json",".aura/workflow/reports/RS775/attempt-001.json",".workflow/runs/RS775/preparation-proof.json","docs/planning/decisions/m16-exact-faraday-green-rs773.md","docs/planning/decisions/m16-finite-nernst-green-rs774.md","docs/planning/decisions/m16-electrochemistry-compiler-contracts-green-rs775.md","docs/engineering/VerifyM16ElectrochemistryCompilerContracts.cs","docs/discovery/qualification/m16-electrochemistry-api-disposition-rs776.json","docs/planning/decisions/m16-electrochemistry-green-closure-and-verification-readiness-rs776.md","tests/projects/dw.tools.math.scientific.tests/M16IndependentElectrochemistryApiTests.cs","docs/planning/decisions/m16-electrochemistry-independent-api-verification-rs777.md",".aura/workflow/reports/RS777/attempt-001.json",".workflow/runs/RS777/preparation-proof.json","tests/projects/dw.tools.math.scientific.tests/M16IndependentElectrochemistryNumericalTests.cs","docs/planning/decisions/m16-electrochemistry-independent-numerical-verification-rs778.md",".aura/workflow/reports/RS778/attempt-002.json",".workflow/runs/RS778/preparation-proof.json","tests/projects/dw.tools.math.scientific.tests/M16IndependentElectrochemistryReferenceTests.cs","docs/planning/decisions/m16-electrochemistry-reference-and-discovery-verification-rs779.md",".aura/workflow/reports/RS779/attempt-001.json",".workflow/runs/RS779/preparation-proof.json","docs/engineering/ProbeM16ElectrochemistryPackageCandidates.cs","docs/engineering/fixtures/M16ElectrochemistryBinaryConsumer.cs","docs/planning/decisions/m16-electrochemistry-diagnostic-package-consumer-rs780.md",".aura/workflow/reports/RS780/attempt-001.json",".workflow/runs/RS780/preparation-proof.json","docs/engineering/VerifyM16ElectrochemistryPackageCandidates.cs","docs/planning/decisions/m16-electrochemistry-retained-package-verification-rs781.md",".aura/workflow/reports/RS781/attempt-001.json",".workflow/runs/RS781/preparation-proof.json","docs/planning/decisions/m16-electrochemistry-closure-and-scientific-registry-dependency-disposition-rs782.md"};
string[] questionFiles=new string[]{"docs/planning/decisions/m16-scientific-registry-hold-and-m14-temporal-question-readiness-rs783.md","docs/planning/decisions/math-2.0-independent-domain-replan-rs632.md","docs/planning/decisions/m16-electrochemistry-closure-and-scientific-registry-dependency-disposition-rs782.md",".aura/workflow/reports/RS782/attempt-001.json",".workflow/runs/RS782/preparation-proof.json","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/Duration.cs","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/dw.quantities.csproj","src/projects/dw.quantities/packages.lock.json","tests/projects/dw.quantities.tests/M16KinematicsNominalGreenTests.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","Directory.Packages.props","global.json","docs/planning/ValidatePlan.cs"};
string[] questionCommands=new string[]{"dotnet run --file docs/planning/ValidatePlan.cs -- --check"};
const string ancestorBlocker="M16-W02-C04 awaits M13-W02-C05 continuous Discovery generation and M15-W01-C04 typed generation, interoperability and catalogue gate. All seven preceding M16 phases remain done. Resume the planned C04 only when both prerequisites are independently qualified; no registry admission or publication.";
const string beforeReadiness="Planned only. Refine the exact existing API, source/test mutation paths, independent oracle, actual command, cost, failure behavior and any large-block split before readiness.";
const string afterReadiness="RS783 preserves the M16 registry gate and readies M14-W01-C01/T1/Question only under the accepted RS632 independent-domain plan. Start from the existing nonnegative exact physical Duration and Time dimension; pin temporal meanings, reusable substrate, candidate provider alternatives and independent decision criteria before observation or implementation.";
const string afterRefinement="Question: inventory the actual exact quantity/time substrate and existing temporal use sites, project/lock/provider authorities and previous admitted semantics. Preserve the nonnegative physical Duration and explicit exact quantity bridge; do not broaden it to signed elapsed differences or calendar periods. Compare provider-neutral instant, signed elapsed duration, calendar period, local date/time, offset date/time and explicitly zone-resolved representations. Compare .NET DateOnly/TimeOnly/DateTimeOffset/TimeZoneInfo/TimeProvider, existing exact rational arithmetic and a separately version-pinned Noda Time candidate; no dependency or provider choice in readiness. Record ranges, resolutions, offset bounds, zone-rule source/version, platform behavior, license and dependency footprint, deterministic behavior and loss/refusal policies. Separate civil/calendar arithmetic from elapsed time, clock acquisition from pure computation, time scale and leap-second support from UTC-like epoch conversion. Define finite independent oracle criteria before Observation: Gregorian leap 2000 versus 1900, month-end and negative interval cases, UTC/offset equality versus local identity, 100-ns CLR tick granularity, DST gap/fold with explicit policy and version-pinned rules, out-of-range/overflow and unsupported leap-second/scale refusal. Use synthetic rules where possible; named-zone observations must record source/version/platform or explicitly state the limitation. No new public contract, production project, provider admission, ambient system clock/zone, public package or registry mutation. Question is documentary and evidence-bound; Observation requires separately refined executable commands and pinned source references, and Decision must follow actual evidence. M14 precedes M17 because the irregular-series bridge consumes temporal C03; no alteration to any dependency edge or original acceptance.";
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.462";
    if(!target&&(string?)root["plan_version"]!="0.1.461")throw new InvalidOperationException("RS783 version.");
    var m16=Find(root,"releases","M16");
    var w16=Find(root,"work_packages","M16-W02");
    var c03=Find(root,"chunks","M16-W02-C03");
    var c04=Find(root,"chunks","M16-W02-C04");
    var m14=Find(root,"releases","M14");
    var w14=Find(root,"work_packages","M14-W01");
    var c14=Find(root,"chunks","M14-W01-C01");
    var t14=Find(c14,"tasks","M14-W01-C01-T1");
    var question=Find(t14,"subtasks","M14-W01-C01-T1-A");
    var observation=Find(t14,"subtasks","M14-W01-C01-T1-B");
    var decision=Find(t14,"subtasks","M14-W01-C01-T1-C");
    if((string?)Find(root,"releases","M12")["status"]!="done"||
       new[]{"M13","M15"}.Any(id=>(string?)Find(root,"releases",id)["status"]!="blocked")||
       (string?)Find(root,"releases","M17")["status"]!="planned"||
       new[]{m16,w16}.Any(node=>(string?)node["status"]!=(target?"blocked":"in_progress")||
          Strings(node,"evidence").Length!=0||(string?)node["blocker"]!=(target?ancestorBlocker:null))||
       new[]{"M16-W01-C01","M16-W01-C02","M16-W01-C03","M16-W01-C04","M16-W02-C01","M16-W02-C02","M16-W02-C03"}.Any(id=>(string?)Find(root,"chunks",id)["status"]!="done")||
       !Strings(c03,"evidence").SequenceEqual(currentC03Evidence,StringComparer.Ordinal)||
       (string?)c04["status"]!="planned"||
       !Strings(c04,"depends_on").SequenceEqual(new[]{"M16-W02-C03","M15-W01-C04","M13-W02-C05"},StringComparer.Ordinal)||
       new[]{"M13-W02-C05","M15-W01-C04"}.Any(id=>(string?)Find(root,"chunks",id)["status"]!="planned")||
       new[]{m14,w14,c14,t14,question}.Any(node=>(string?)node["status"]!=(target?"ready":"planned")||Strings(node,"evidence").Length!=0)||
       new[]{observation,decision}.Any(node=>(string?)node["status"]!="planned"||Strings(node,"evidence").Length!=0)||
       !Strings(m14,"depends_on").SequenceEqual(new[]{"M12"},StringComparer.Ordinal)||
       Strings(c14,"depends_on").Length!=0||Strings(c14,"external_dependencies").Length!=0||
       !Strings(c14,"files").SequenceEqual(target?questionFiles:Array.Empty<string>(),StringComparer.Ordinal)||
       !Strings(c14,"commands").SequenceEqual(target?questionCommands:Array.Empty<string>(),StringComparer.Ordinal)||
       (string?)c14["readiness"]!=(target?afterReadiness:beforeReadiness)||
       (string?)c14["refinement"]!=(target?afterRefinement:null))
        throw new InvalidOperationException("RS783 canonical baseline or target mismatch.");
    if(!target)
    {
        foreach(var node in new[]{m16,w16}){node["status"]="blocked";node["blocker"]=ancestorBlocker;}
        foreach(var node in new[]{m14,w14,c14,t14,question})node["status"]="ready";
        c14["files"]=p.Json.StringArray(questionFiles);
        c14["commands"]=p.Json.StringArray(questionCommands);
        c14["readiness"]=afterReadiness;c14["refinement"]=afterRefinement;
        root["plan_version"]="0.1.462";
    }
});
foreach(var id in new string[]{"M16-W02","M16"})p.ProjectPlan.TransitionNode(id,"in-progress","blocked");
foreach(var id in new string[]{"M14","M14-W01","M14-W01-C01","M14-W01-C01-T1","M14-W01-C01-T1-A"})p.ProjectPlan.TransitionNode(id,"not-ready","ready");
foreach(var id in new string[]{"M16-W02","M16"})p.ProjectPlan.RequireNodeState(id,"blocked");
foreach(var id in new string[]{"M14","M14-W01","M14-W01-C01","M14-W01-C01-T1","M14-W01-C01-T1-A"})p.ProjectPlan.RequireNodeState(id,"ready");
foreach(var id in new string[]{"M16-W02-C04","M14-W01-C01-T1-B","M14-W01-C01-T1-C","M17"})p.ProjectPlan.RequireNodeState(id,"not-ready");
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
