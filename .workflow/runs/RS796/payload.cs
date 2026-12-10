using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS795",1,"docs: close bounded temporal decision and ready core RED","0.1.82",0,0,0,true, expectedCorrectionMode: false, expectedCorrectionSourceAttempt: null);
p.Require.JsonValueEquals(".aura/workflow/reports/RS795/attempt-001.json","/boundaryViolations",new JsonArray());
p.Require.JsonValueEquals(".workflow/runs/RS795/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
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
p.ProjectPlan.RequireNodeState("M14-W01-C01-T1-A","done");
p.ProjectPlan.RequireNodeState("M14-W02","not-ready");
p.ProjectPlan.RequireNodeState("M17","not-ready");
p.ProjectPlan.RequireNodeState("M20","not-ready");
p.ProjectPlan.RequireNodeState("M14-W01-C01-T1-B","done");
p.ProjectPlan.RequireNodeState("M14-W01-C02-T1-G","not-ready");
p.ProjectPlan.RequireNodeState("M14-W01-C02-T1-V","not-ready");
p.ProjectPlan.RequireNodeState("M14-W01-C01","done");
p.ProjectPlan.RequireNodeState("M14-W01-C01-T1","done");
p.ProjectPlan.RequireNodeState("M14-W01-C01-T1-C","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.468"),JsonValue.Create("0.1.469"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m14-temporal-core-red-observation-rs796.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ObserveM14TemporalValueSurface.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/evidence/m14-temporal-core-oracles-rs796.json"));
string[] beforeFiles=["docs/planning/decisions/m14-temporal-decision-closure-and-core-red-readiness-rs795.md","docs/planning/decisions/m14-temporal-architecture-decision-rs794.md","docs/planning/decisions/m14-temporal-observation-closure-rs793.md",".aura/workflow/reports/RS794/attempt-001.json",".workflow/runs/RS794/preparation-proof.json","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactRationalBudget.cs","src/projects/dw.quantities/Duration.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/NominalQuantityContract.cs","src/projects/dw.quantities/dw.quantities.csproj","src/projects/dw.quantities/packages.lock.json","src/projects/dw.tools.math.scientific/ExactKinematics.cs","src/projects/dw.tools.math.scientific/BoundedFinancialMath64.cs","src/projects/dw.tools.math.scientific/M6W02C04Boundary64.cs","src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj","src/projects/dw.tools.math.scientific/packages.lock.json","tests/projects/dw.quantities.tests/M14TemporalPhysicalDurationTests.cs","tests/projects/dw.quantities.tests/M16KinematicsNominalGreenTests.cs","tests/projects/dw.tools.math.scientific.tests/M16KinematicsGreenTests.cs","tests/projects/dw.tools.math.scientific.tests/BoundedFinancialMath64AliasTests.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.tools.math.scientific.tests/dw.tools.math.scientific.tests.csproj","Directory.Build.props","Directory.Packages.props","NuGet.config","global.json","docs/engineering/ObserveM14TemporalSourceInventory.cs","docs/planning/evidence/m14-bcl-temporal-oracles-rs787.json"];
string[] afterFiles=["docs/planning/decisions/m14-temporal-decision-closure-and-core-red-readiness-rs795.md","docs/planning/decisions/m14-temporal-architecture-decision-rs794.md","docs/planning/decisions/m14-temporal-observation-closure-rs793.md",".aura/workflow/reports/RS794/attempt-001.json",".workflow/runs/RS794/preparation-proof.json","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactRationalBudget.cs","src/projects/dw.quantities/Duration.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/NominalQuantityContract.cs","src/projects/dw.quantities/dw.quantities.csproj","src/projects/dw.quantities/packages.lock.json","src/projects/dw.tools.math.scientific/ExactKinematics.cs","src/projects/dw.tools.math.scientific/BoundedFinancialMath64.cs","src/projects/dw.tools.math.scientific/M6W02C04Boundary64.cs","src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj","src/projects/dw.tools.math.scientific/packages.lock.json","tests/projects/dw.quantities.tests/M14TemporalPhysicalDurationTests.cs","tests/projects/dw.quantities.tests/M16KinematicsNominalGreenTests.cs","tests/projects/dw.tools.math.scientific.tests/M16KinematicsGreenTests.cs","tests/projects/dw.tools.math.scientific.tests/BoundedFinancialMath64AliasTests.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.tools.math.scientific.tests/dw.tools.math.scientific.tests.csproj","Directory.Build.props","Directory.Packages.props","NuGet.config","global.json","docs/engineering/ObserveM14TemporalSourceInventory.cs","docs/planning/evidence/m14-bcl-temporal-oracles-rs787.json","docs/planning/decisions/m14-temporal-core-red-observation-rs796.md","docs/engineering/ObserveM14TemporalValueSurface.cs","docs/planning/evidence/m14-temporal-core-oracles-rs796.json",".aura/workflow/reports/RS795/attempt-001.json",".workflow/runs/RS795/preparation-proof.json"];
string[] commands=["dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet run --file docs/engineering/ObserveM14TemporalValueSurface.cs"];
const string beforeReadiness="RS795 readies only C02 phase/task/RED after C01 closure. RS796 first observes the pinned existing source/value/interval surface and freezes independent literal oracles; the exact reusable implementation/project boundary and compiler profile follow from that evidence. No production code, project creation, NodaTime reference or GREEN readiness.";
const string afterReadiness="RS796 activates C02 phase/task/RED and prepares pinned lexical source/value/interval inventory and independent literal corpus. Local observation must deliver evidence before exact API/project/compiler gap refinement. GREEN and VERIFY remain planned.";
const string beforeRefinement="Bounded RED sequence: adapt the existing C# source inventory into docs/engineering/ObserveM14TemporalValueSurface.cs (planned, not yet present), with literal independent corpus docs/planning/evidence/m14-temporal-core-oracles-rs796.json (planned). Pin the delivered RS795 source tree; use tracked src/tests C# and project/lock/config paths, distinguish lexical candidates from actual APIs, inspect interval/period/calendar/time primitives, exact arithmetic and existing physical/financial tests before selecting ownership. First focused command: dotnet run --file docs/engineering/ObserveM14TemporalValueSurface.cs. Record literal inputs and outputs/refusals for signed rational seconds, explicit common epoch/scale, Gregorian leap and month-end/age, local/offset distinctions, exact half-open intervals and disjoint union/difference, ISO week 53 and finite range/bit budgets; cover all accepted C02 criteria without claiming implementations exist. Later RED refinement identifies actual compiler/API gaps and targeted locked test commands. GREEN, VERIFY, C03 and C04 remain planned; no new public API or production dependency in RED observation.";
const string afterRefinement="Bounded RED sequence: adapt the existing C# source inventory into docs/engineering/ObserveM14TemporalValueSurface.cs (planned, not yet present), with literal independent corpus docs/planning/evidence/m14-temporal-core-oracles-rs796.json (planned). Pin the delivered RS795 source tree; use tracked src/tests C# and project/lock/config paths, distinguish lexical candidates from actual APIs, inspect interval/period/calendar/time primitives, exact arithmetic and existing physical/financial tests before selecting ownership. First focused command: dotnet run --file docs/engineering/ObserveM14TemporalValueSurface.cs. Record literal inputs and outputs/refusals for signed rational seconds, explicit common epoch/scale, Gregorian leap and month-end/age, local/offset distinctions, exact half-open intervals and disjoint union/difference, ISO week 53 and finite range/bit budgets; cover all accepted C02 criteria without claiming implementations exist. Later RED refinement identifies actual compiler/API gaps and targeted locked test commands. GREEN, VERIFY, C03 and C04 remain planned; no new public API or production dependency in RED observation. RS796 freezes 44 proposed literal/policy rows and stages the pinned lexical source observation. The oracle is not a product test result; concrete offset/budget limits and exact API ownership remain RED work.";
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.469";
    if(!target&&(string?)root["plan_version"]!="0.1.468")throw new InvalidOperationException("RS796 version.");
    var previous=Find(root,"chunks","M14-W01-C01");
    var chunk=Find(root,"chunks","M14-W01-C02");
    var task=Find(chunk,"tasks","M14-W01-C02-T1");
    var red=Find(task,"subtasks","M14-W01-C02-T1-R");
    var green=Find(task,"subtasks","M14-W01-C02-T1-G");
    var verify=Find(task,"subtasks","M14-W01-C02-T1-V");
    if((string?)previous["status"]!="done"||
       new[]{chunk,task,red}.Any(n=>(string?)n["status"]!=(target?"in_progress":"ready")||Strings(n,"evidence").Length!=0)||
       new[]{green,verify}.Any(n=>(string?)n["status"]!="planned"||Strings(n,"evidence").Length!=0)||
       !Strings(chunk,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
       !Strings(chunk,"commands").SequenceEqual(commands,StringComparer.Ordinal)||
       (string?)chunk["readiness"]!=(target?afterReadiness:beforeReadiness)||
       (string?)chunk["refinement"]!=(target?afterRefinement:beforeRefinement))
        throw new InvalidOperationException("RS796 canonical baseline or target mismatch.");
    if(!target)
    {
        foreach(var n in new[]{chunk,task,red})n["status"]="in_progress";
        chunk["files"]=p.Json.StringArray(afterFiles);
        chunk["readiness"]=afterReadiness;chunk["refinement"]=afterRefinement;
        root["plan_version"]="0.1.469";
    }
});
foreach(var id in new string[]{"M14-W01-C02","M14-W01-C02-T1","M14-W01-C02-T1-R"})p.ProjectPlan.TransitionNode(id,"ready","in-progress");
foreach(var id in new string[]{"M14-W01-C02","M14-W01-C02-T1","M14-W01-C02-T1-R"})p.ProjectPlan.RequireNodeState(id,"in-progress");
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
p.ProjectPlan.RequireNodeState("M14-W01-C01-T1-A","done");
p.ProjectPlan.RequireNodeState("M14-W02","not-ready");
p.ProjectPlan.RequireNodeState("M17","not-ready");
p.ProjectPlan.RequireNodeState("M20","not-ready");
p.ProjectPlan.RequireNodeState("M14-W01-C01-T1-B","done");
p.ProjectPlan.RequireNodeState("M14-W01-C02-T1-G","not-ready");
p.ProjectPlan.RequireNodeState("M14-W01-C02-T1-V","not-ready");
p.ProjectPlan.RequireNodeState("M14-W01-C01","done");
p.ProjectPlan.RequireNodeState("M14-W01-C01-T1","done");
p.ProjectPlan.RequireNodeState("M14-W01-C01-T1-C","done");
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
