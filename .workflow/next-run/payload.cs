using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS799",1,"docs: close bounded temporal RED and ready exact elapsed and instant GREEN","0.1.82",0,0,0,true, expectedCorrectionMode: false, expectedCorrectionSourceAttempt: null);
p.Require.JsonValueEquals(".aura/workflow/reports/RS799/attempt-001.json","/boundaryViolations",new JsonArray());
p.Require.JsonValueEquals(".workflow/runs/RS799/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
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
p.ProjectPlan.RequireNodeState("M14-W01-C02-T1-V","not-ready");
p.ProjectPlan.RequireNodeState("M14-W01-C01","done");
p.ProjectPlan.RequireNodeState("M14-W01-C01-T1","done");
p.ProjectPlan.RequireNodeState("M14-W01-C01-T1-C","done");
p.ProjectPlan.RequireNodeState("M14-W01-C02","in-progress");
p.ProjectPlan.RequireNodeState("M14-W01-C02-T1","in-progress");
p.ProjectPlan.RequireNodeState("M14-W01-C02-T1-R","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.472"),JsonValue.Create("0.1.473"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m14-first-exact-elapsed-instant-green-rs800.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("dw.tools.math.slnx"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("src/projects/dw.tools.math.temporal/dw.tools.math.temporal.csproj"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("tests/projects/dw.tools.math.temporal.tests/dw.tools.math.temporal.tests.csproj"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("src/projects/dw.tools.math.temporal/TemporalExactPolicy.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("src/projects/dw.tools.math.temporal/SignedElapsedDuration.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("src/projects/dw.tools.math.temporal/TemporalInstant.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("tests/projects/dw.tools.math.temporal.tests/M14ExactElapsedInstantTests.cs"));
// Lock generation is an intended payload mutation, never a preparation validation mutation.
// Re-entry accepts already retained exact locks only; restore must not change them.
string repository=p.RepositoryRoot;
string Full(string path)=>Path.Combine(repository,path);
string Hash(string path)=>Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(Full(path))));
string[] protectedLocks=["src/projects/dw.quantities/packages.lock.json","tests/projects/dw.tools.math.scientific.tests/packages.lock.json"];
var previousLocks=protectedLocks.ToDictionary(path=>path,Hash,StringComparer.Ordinal);
string[] newLocks=["src/projects/dw.tools.math.temporal/packages.lock.json","tests/projects/dw.tools.math.temporal.tests/packages.lock.json"];
var retainedLocks=newLocks.Where(path=>File.Exists(Full(path))).ToDictionary(path=>path,Hash,StringComparer.Ordinal);
void Restore(string project,bool locked)
{
    using var process=new Process{StartInfo=new ProcessStartInfo
    {
        FileName="dotnet",WorkingDirectory=repository,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true
    }};
    foreach(var arg in new[]{"restore",project,"--configfile","NuGet.config",locked?"--locked-mode":"--use-lock-file",
        locked?"-p:RestoreLockedMode=true":"-p:RestoreLockedMode=false",
        "-p:NuGetAudit=true","-p:NuGetAuditMode=all","-p:NuGetAuditLevel=low","-warnaserror"})
        process.StartInfo.ArgumentList.Add(arg);
    if(!process.Start())throw new InvalidOperationException("Restore unavailable.");
    var stdout=process.StandardOutput.ReadToEndAsync();var stderr=process.StandardError.ReadToEndAsync();
    if(!process.WaitForExit(240000)){process.Kill(entireProcessTree:true);throw new TimeoutException("Temporal restore timed out.");}
    var output=stdout.GetAwaiter().GetResult()+"\n"+stderr.GetAwaiter().GetResult();
    Console.WriteLine(output);
    if(process.ExitCode!=0)throw new InvalidOperationException("Temporal restore failed: "+output);
}
if(!File.Exists(Full(newLocks[0])))Restore("src/projects/dw.tools.math.temporal/dw.tools.math.temporal.csproj",false);
if(!File.Exists(Full(newLocks[1])))Restore("tests/projects/dw.tools.math.temporal.tests/dw.tools.math.temporal.tests.csproj",false);
if(newLocks.Any(path=>!File.Exists(Full(path))))throw new InvalidOperationException("Missing generated temporal lock.");
JsonObject LockRows(string path)
{
    var root=JsonNode.Parse(File.ReadAllText(Full(path)))?.AsObject()??throw new InvalidOperationException("Invalid lock: "+path);
    if((int?)root["version"]!=2||root["dependencies"] is not JsonObject frameworks||frameworks.Count!=1||frameworks["net11.0"] is not JsonObject rows)
        throw new InvalidOperationException("Unexpected lock format: "+path);
    return rows;
}
var production=LockRows(newLocks[0]);
var testing=LockRows(newLocks[1]);
var reference=LockRows(protectedLocks[1]);
static bool ProjectRow(JsonNode? row)=>(string?)row?["type"]=="Project";
if(production.Count!=1||!ProjectRow(production["dw.quantities"])||
    !JsonNode.DeepEquals(production["dw.quantities"],reference["dw.quantities"]))
    throw new InvalidOperationException("Unexpected production lock graph.");
if(!ProjectRow(testing["dw.quantities"])||!ProjectRow(testing["dw.tools.math.temporal"])||
    testing.Count(pair=>ProjectRow(pair.Value))!=2||
    !JsonNode.DeepEquals(testing["dw.quantities"],reference["dw.quantities"])||
    !JsonNode.DeepEquals(testing["dw.tools.math.temporal"],reference["dw.tools.math.scientific"]))
    throw new InvalidOperationException("Unexpected temporal test project graph.");
var expectedPackages=reference.Where(pair=>!ProjectRow(pair.Value)).ToDictionary(pair=>pair.Key,pair=>pair.Value,StringComparer.Ordinal);
var actualPackages=testing.Where(pair=>!ProjectRow(pair.Value)).ToDictionary(pair=>pair.Key,pair=>pair.Value,StringComparer.Ordinal);
if(expectedPackages.Count!=actualPackages.Count||expectedPackages.Any(pair=>!actualPackages.TryGetValue(pair.Key,out var row)||!JsonNode.DeepEquals(pair.Value,row)))
    throw new InvalidOperationException("Temporal test package graph differs from retained audited test packages.");
var newHashes=newLocks.ToDictionary(path=>path,Hash,StringComparer.Ordinal);
if(retainedLocks.Any(pair=>Hash(pair.Key)!=pair.Value)||previousLocks.Any(pair=>Hash(pair.Key)!=pair.Value))
    throw new InvalidOperationException("Lock mutation outside new-lock creation.");
Restore("tests/projects/dw.tools.math.temporal.tests/dw.tools.math.temporal.tests.csproj",true);
if(newHashes.Any(pair=>Hash(pair.Key)!=pair.Value)||previousLocks.Any(pair=>Hash(pair.Key)!=pair.Value))
    throw new InvalidOperationException("Locked replay changed lock bytes.");
foreach(var pair in newHashes)Console.WriteLine("MATH-RS800-LOCK|path="+pair.Key+"|sha256="+pair.Value);
Console.WriteLine("MATH-RS800-LOCKS|productionProjects=1|testProjects=2|testPackageRows="+actualPackages.Count+"|lockedReplay=true|existingLocksPreserved=true|PASS");

string[] beforeFiles=["docs/planning/decisions/m14-temporal-decision-closure-and-core-red-readiness-rs795.md","docs/planning/decisions/m14-temporal-architecture-decision-rs794.md","docs/planning/decisions/m14-temporal-observation-closure-rs793.md",".aura/workflow/reports/RS794/attempt-001.json",".workflow/runs/RS794/preparation-proof.json","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactRationalBudget.cs","src/projects/dw.quantities/Duration.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/NominalQuantityContract.cs","src/projects/dw.quantities/dw.quantities.csproj","src/projects/dw.quantities/packages.lock.json","src/projects/dw.tools.math.scientific/ExactKinematics.cs","src/projects/dw.tools.math.scientific/BoundedFinancialMath64.cs","src/projects/dw.tools.math.scientific/M6W02C04Boundary64.cs","src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj","src/projects/dw.tools.math.scientific/packages.lock.json","tests/projects/dw.quantities.tests/M14TemporalPhysicalDurationTests.cs","tests/projects/dw.quantities.tests/M16KinematicsNominalGreenTests.cs","tests/projects/dw.tools.math.scientific.tests/M16KinematicsGreenTests.cs","tests/projects/dw.tools.math.scientific.tests/BoundedFinancialMath64AliasTests.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.tools.math.scientific.tests/dw.tools.math.scientific.tests.csproj","Directory.Build.props","Directory.Packages.props","NuGet.config","global.json","docs/engineering/ObserveM14TemporalSourceInventory.cs","docs/planning/evidence/m14-bcl-temporal-oracles-rs787.json","docs/planning/decisions/m14-temporal-core-red-observation-rs796.md","docs/engineering/ObserveM14TemporalValueSurface.cs","docs/planning/evidence/m14-temporal-core-oracles-rs796.json",".aura/workflow/reports/RS795/attempt-001.json",".workflow/runs/RS795/preparation-proof.json","src/projects/dw.tools.math.scientific/ExactPhysicalLawArithmetic.cs","src/projects/dw.tools.math.scientific/FiniteUniformSeries64.cs","src/projects/dw.tools.math.analysis/BoundedUnivariateAnalysis64.cs","src/projects/dw.tools.math.symbolics/SymbolicRealCalculusBoundaries.cs","src/projects/dw.tools.math.foundation/dw.tools.math.foundation.csproj","src/projects/dw.tools.math.numerics/dw.tools.math.numerics.csproj","dw.tools.math.slnx","docs/engineering/VerifyM16MechanicsCompilerContracts.cs","docs/planning/decisions/m14-temporal-core-contract-refinement-rs797.md","tests/projects/dw.quantities.tests/M14TemporalRationalSubstrateRedTests.cs","docs/planning/evidence/m14-temporal-core-limits-rs797.json",".aura/workflow/reports/RS796/attempt-001.json",".workflow/runs/RS796/preparation-proof.json","docs/planning/decisions/m14-temporal-compiled-red-and-first-green-contract-rs798.md","docs/engineering/ObserveM14TemporalCompilerRed.cs",".aura/workflow/reports/RS797/attempt-001.json",".workflow/runs/RS797/preparation-proof.json",".aura/workflow/reports/RS798/attempt-001.json",".workflow/runs/RS798/preparation-proof.json","docs/planning/decisions/m14-temporal-red-closure-and-exact-green-readiness-rs799.md"];
string[] afterFiles=["docs/planning/decisions/m14-temporal-decision-closure-and-core-red-readiness-rs795.md","docs/planning/decisions/m14-temporal-architecture-decision-rs794.md","docs/planning/decisions/m14-temporal-observation-closure-rs793.md",".aura/workflow/reports/RS794/attempt-001.json",".workflow/runs/RS794/preparation-proof.json","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactRationalBudget.cs","src/projects/dw.quantities/Duration.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/NominalQuantityContract.cs","src/projects/dw.quantities/dw.quantities.csproj","src/projects/dw.quantities/packages.lock.json","src/projects/dw.tools.math.scientific/ExactKinematics.cs","src/projects/dw.tools.math.scientific/BoundedFinancialMath64.cs","src/projects/dw.tools.math.scientific/M6W02C04Boundary64.cs","src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj","src/projects/dw.tools.math.scientific/packages.lock.json","tests/projects/dw.quantities.tests/M14TemporalPhysicalDurationTests.cs","tests/projects/dw.quantities.tests/M16KinematicsNominalGreenTests.cs","tests/projects/dw.tools.math.scientific.tests/M16KinematicsGreenTests.cs","tests/projects/dw.tools.math.scientific.tests/BoundedFinancialMath64AliasTests.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.tools.math.scientific.tests/dw.tools.math.scientific.tests.csproj","Directory.Build.props","Directory.Packages.props","NuGet.config","global.json","docs/engineering/ObserveM14TemporalSourceInventory.cs","docs/planning/evidence/m14-bcl-temporal-oracles-rs787.json","docs/planning/decisions/m14-temporal-core-red-observation-rs796.md","docs/engineering/ObserveM14TemporalValueSurface.cs","docs/planning/evidence/m14-temporal-core-oracles-rs796.json",".aura/workflow/reports/RS795/attempt-001.json",".workflow/runs/RS795/preparation-proof.json","src/projects/dw.tools.math.scientific/ExactPhysicalLawArithmetic.cs","src/projects/dw.tools.math.scientific/FiniteUniformSeries64.cs","src/projects/dw.tools.math.analysis/BoundedUnivariateAnalysis64.cs","src/projects/dw.tools.math.symbolics/SymbolicRealCalculusBoundaries.cs","src/projects/dw.tools.math.foundation/dw.tools.math.foundation.csproj","src/projects/dw.tools.math.numerics/dw.tools.math.numerics.csproj","dw.tools.math.slnx","docs/engineering/VerifyM16MechanicsCompilerContracts.cs","docs/planning/decisions/m14-temporal-core-contract-refinement-rs797.md","tests/projects/dw.quantities.tests/M14TemporalRationalSubstrateRedTests.cs","docs/planning/evidence/m14-temporal-core-limits-rs797.json",".aura/workflow/reports/RS796/attempt-001.json",".workflow/runs/RS796/preparation-proof.json","docs/planning/decisions/m14-temporal-compiled-red-and-first-green-contract-rs798.md","docs/engineering/ObserveM14TemporalCompilerRed.cs",".aura/workflow/reports/RS797/attempt-001.json",".workflow/runs/RS797/preparation-proof.json",".aura/workflow/reports/RS798/attempt-001.json",".workflow/runs/RS798/preparation-proof.json","docs/planning/decisions/m14-temporal-red-closure-and-exact-green-readiness-rs799.md","docs/planning/decisions/m14-first-exact-elapsed-instant-green-rs800.md",".aura/workflow/reports/RS799/attempt-001.json",".workflow/runs/RS799/preparation-proof.json","src/projects/dw.tools.math.temporal/dw.tools.math.temporal.csproj","src/projects/dw.tools.math.temporal/packages.lock.json","src/projects/dw.tools.math.temporal/TemporalExactPolicy.cs","src/projects/dw.tools.math.temporal/SignedElapsedDuration.cs","src/projects/dw.tools.math.temporal/TemporalInstant.cs","tests/projects/dw.tools.math.temporal.tests/dw.tools.math.temporal.tests.csproj","tests/projects/dw.tools.math.temporal.tests/packages.lock.json","tests/projects/dw.tools.math.temporal.tests/M14ExactElapsedInstantTests.cs"];
string[] beforeCommands=["dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet run --file docs/engineering/ObserveM14TemporalValueSurface.cs","dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter FullyQualifiedName~M14TemporalRationalSubstrateRedTests --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true","dotnet run --file docs/engineering/ObserveM14TemporalCompilerRed.cs -- --check"];
string[] afterCommands=["dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet run --file docs/engineering/ObserveM14TemporalValueSurface.cs","dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter FullyQualifiedName~M14TemporalRationalSubstrateRedTests --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true","dotnet run --file docs/engineering/ObserveM14TemporalCompilerRed.cs -- --check","dotnet test tests/projects/dw.tools.math.temporal.tests/dw.tools.math.temporal.tests.csproj --configuration Release --filter FullyQualifiedName~M14ExactElapsedInstantTests --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror","dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter \"FullyQualifiedName~M14TemporalPhysicalDurationTests|FullyQualifiedName~M14TemporalRationalSubstrateRedTests|FullyQualifiedName~M16KinematicsNominalGreenTests\" --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror"];
string[] redEvidence=["docs/planning/decisions/m14-temporal-core-red-observation-rs796.md",".aura/workflow/reports/RS796/attempt-001.json",".workflow/runs/RS796/preparation-proof.json","docs/planning/decisions/m14-temporal-core-contract-refinement-rs797.md",".aura/workflow/reports/RS797/attempt-001.json",".workflow/runs/RS797/preparation-proof.json","docs/planning/decisions/m14-temporal-compiled-red-and-first-green-contract-rs798.md",".aura/workflow/reports/RS798/attempt-001.json",".workflow/runs/RS798/preparation-proof.json","docs/engineering/ObserveM14TemporalValueSurface.cs","docs/planning/evidence/m14-temporal-core-oracles-rs796.json","docs/planning/evidence/m14-temporal-core-limits-rs797.json","tests/projects/dw.quantities.tests/M14TemporalRationalSubstrateRedTests.cs","docs/engineering/ObserveM14TemporalCompilerRed.cs","docs/planning/decisions/m14-temporal-red-closure-and-exact-green-readiness-rs799.md"];
const string beforeReadiness="RS799 closes bounded C02 RED from delivered RS796–RS798 source, arithmetic and actual compiler evidence. GREEN is ready for the first exact elapsed/instant slice using the RS798 project/API/test/lock contract; subsequent civil/offset, calendar and interval slices remain accepted but not implemented. VERIFY remains planned.";
const string afterReadiness="RS800 activates GREEN for the first exact elapsed/instant project slice with locally generated exact locks and focused product/retained tests. Actual compiled new type safety, civil/offset, calendar/age/week and interval acceptance remain open. VERIFY remains planned.";
const string beforeRefinement="Bounded RED sequence: adapt the existing C# source inventory into docs/engineering/ObserveM14TemporalValueSurface.cs (planned, not yet present), with literal independent corpus docs/planning/evidence/m14-temporal-core-oracles-rs796.json (planned). Pin the delivered RS795 source tree; use tracked src/tests C# and project/lock/config paths, distinguish lexical candidates from actual APIs, inspect interval/period/calendar/time primitives, exact arithmetic and existing physical/financial tests before selecting ownership. First focused command: dotnet run --file docs/engineering/ObserveM14TemporalValueSurface.cs. Record literal inputs and outputs/refusals for signed rational seconds, explicit common epoch/scale, Gregorian leap and month-end/age, local/offset distinctions, exact half-open intervals and disjoint union/difference, ISO week 53 and finite range/bit budgets; cover all accepted C02 criteria without claiming implementations exist. Later RED refinement identifies actual compiler/API gaps and targeted locked test commands. GREEN, VERIFY, C03 and C04 remain planned; no new public API or production dependency in RED observation. RS796 freezes 44 proposed literal/policy rows and stages the pinned lexical source observation. The oracle is not a product test result; concrete offset/budget limits and exact API ownership remain RED work. RS797 source review selects a proposed isolated dw.tools.math.temporal project referencing only dw.quantities; 2048-bit normalized values/4096-bit operation policy, uniform-seconds scale, Gregorian/ISO civil bounds, explicit offset and calendar policies, finite two-interval result. Supplement independent rows without rewriting RS796. Actual compiled gap and implementation acceptance remain RED work. RS798 binds the first GREEN exact elapsed/instant public signatures, 2048/4096-bit policy, no implicit kind conversion, standalone temporal project and test/lock/solution paths. Actual retained binary compiler observation must distinguish missing namespace from future type safety; close RED only from durable evidence. Preserve all remaining C02 acceptance. RS799 reconciles the delivered RED receipts and closes RED only. Implement signed elapsed and exact instant first in the standalone project per RS798, with locally generated exact locks and focused tests, then actual compiled type safety and remaining C02 slices. No product oracle success is inferred from substrate or missing-namespace observations.";
const string afterRefinement="Bounded RED sequence: adapt the existing C# source inventory into docs/engineering/ObserveM14TemporalValueSurface.cs (planned, not yet present), with literal independent corpus docs/planning/evidence/m14-temporal-core-oracles-rs796.json (planned). Pin the delivered RS795 source tree; use tracked src/tests C# and project/lock/config paths, distinguish lexical candidates from actual APIs, inspect interval/period/calendar/time primitives, exact arithmetic and existing physical/financial tests before selecting ownership. First focused command: dotnet run --file docs/engineering/ObserveM14TemporalValueSurface.cs. Record literal inputs and outputs/refusals for signed rational seconds, explicit common epoch/scale, Gregorian leap and month-end/age, local/offset distinctions, exact half-open intervals and disjoint union/difference, ISO week 53 and finite range/bit budgets; cover all accepted C02 criteria without claiming implementations exist. Later RED refinement identifies actual compiler/API gaps and targeted locked test commands. GREEN, VERIFY, C03 and C04 remain planned; no new public API or production dependency in RED observation. RS796 freezes 44 proposed literal/policy rows and stages the pinned lexical source observation. The oracle is not a product test result; concrete offset/budget limits and exact API ownership remain RED work. RS797 source review selects a proposed isolated dw.tools.math.temporal project referencing only dw.quantities; 2048-bit normalized values/4096-bit operation policy, uniform-seconds scale, Gregorian/ISO civil bounds, explicit offset and calendar policies, finite two-interval result. Supplement independent rows without rewriting RS796. Actual compiled gap and implementation acceptance remain RED work. RS798 binds the first GREEN exact elapsed/instant public signatures, 2048/4096-bit policy, no implicit kind conversion, standalone temporal project and test/lock/solution paths. Actual retained binary compiler observation must distinguish missing namespace from future type safety; close RED only from durable evidence. Preserve all remaining C02 acceptance. RS799 reconciles the delivered RED receipts and closes RED only. Implement signed elapsed and exact instant first in the standalone project per RS798, with locally generated exact locks and focused tests, then actual compiled type safety and remaining C02 slices. No product oracle success is inferred from substrate or missing-namespace observations. RS800 implements only the bound first exact elapsed/instant slice in dw.tools.math.temporal with 2048/4096-bit policy and explicit scale, generated audited locks and targeted tests. No production NodaTime or wider C02 claim. Subsequent actual compiler and remaining value/calendar/interval work remain required.";
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.473";
    if(!target&&(string?)root["plan_version"]!="0.1.472")throw new InvalidOperationException("RS800 version.");
    var previous=Find(root,"chunks","M14-W01-C01");
    var chunk=Find(root,"chunks","M14-W01-C02");
    var task=Find(chunk,"tasks","M14-W01-C02-T1");
    var red=Find(task,"subtasks","M14-W01-C02-T1-R");
    var green=Find(task,"subtasks","M14-W01-C02-T1-G");
    var verify=Find(task,"subtasks","M14-W01-C02-T1-V");
    if((string?)previous["status"]!="done"||
       new[]{chunk,task}.Any(n=>(string?)n["status"]!="in_progress"||Strings(n,"evidence").Length!=0)||
       (string?)red["status"]!="done"||!Strings(red,"evidence").SequenceEqual(redEvidence,StringComparer.Ordinal)||
       (string?)green["status"]!=(target?"in_progress":"ready")||Strings(green,"evidence").Length!=0||
       (string?)verify["status"]!="planned"||Strings(verify,"evidence").Length!=0||
       !Strings(chunk,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
       !Strings(chunk,"commands").SequenceEqual(target?afterCommands:beforeCommands,StringComparer.Ordinal)||
       (string?)chunk["readiness"]!=(target?afterReadiness:beforeReadiness)||
       (string?)chunk["refinement"]!=(target?afterRefinement:beforeRefinement))
        throw new InvalidOperationException("RS800 canonical baseline or target mismatch.");
    if(!target)
    {
        green["status"]="in_progress";
        chunk["files"]=p.Json.StringArray(afterFiles);chunk["commands"]=p.Json.StringArray(afterCommands);
        chunk["readiness"]=afterReadiness;chunk["refinement"]=afterRefinement;
        root["plan_version"]="0.1.473";
    }
});
p.ProjectPlan.TransitionNode("M14-W01-C02-T1-G","ready","in-progress");
p.ProjectPlan.RequireNodeState("M14-W01-C02-T1-G","in-progress");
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
p.ProjectPlan.RequireNodeState("M14-W01-C02-T1-V","not-ready");
p.ProjectPlan.RequireNodeState("M14-W01-C01","done");
p.ProjectPlan.RequireNodeState("M14-W01-C01-T1","done");
p.ProjectPlan.RequireNodeState("M14-W01-C01-T1-C","done");
p.ProjectPlan.RequireNodeState("M14-W01-C02","in-progress");
p.ProjectPlan.RequireNodeState("M14-W01-C02-T1","in-progress");
p.ProjectPlan.RequireNodeState("M14-W01-C02-T1-R","done");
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
