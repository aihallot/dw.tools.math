using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS769",1,"docs: close bounded stoichiometry and ready electrochemistry RED","0.1.82",0,0,0,true);
p.Require.JsonValueEquals(".aura/workflow/reports/RS769/attempt-001.json","/boundaryViolations",new JsonArray());
p.Require.JsonValueEquals(".workflow/runs/RS769/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
foreach(var node in new string[]{"M12","M16-W01","M16-W02-C01","M16-W02-C01-T1","M16-W02-C01-T1-R","M16-W02-C01-T1-G","M16-W02-C01-T1-V","M16-W02-C02","M16-W02-C02-T1","M16-W02-C02-T1-R","M16-W02-C02-T1-G","M16-W02-C02-T1-V"})p.ProjectPlan.RequireNodeState(node,"done");
foreach(var node in new string[]{"M13","M13-W01-C03","M15","M15-W01","M15-W01-C05"})p.ProjectPlan.RequireNodeState(node,"blocked");
foreach(var node in new string[]{"M16-W02-C03-T1-G","M16-W02-C03-T1-V","M16-W02-C04","M20"})p.ProjectPlan.RequireNodeState(node,"not-ready");
foreach(var node in new string[]{"M16","M16-W02"})p.ProjectPlan.RequireNodeState(node,"in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.448"),JsonValue.Create("0.1.449"));
foreach(var path in new string[]{"tests/projects/dw.tools.math.scientific.tests/M16ElectrochemistryRedTests.cs","docs/planning/decisions/m16-electrochemistry-substrate-red-observation-rs770.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
string[] beforeFiles=new string[]{"docs/planning/decisions/m16-stoichiometry-closure-and-electrochemistry-red-readiness-rs769.md","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactRationalBudget.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/AbsoluteTemperature.cs","src/projects/dw.quantities/TemperatureInterval.cs","src/projects/dw.quantities/ElectricCharge.cs","src/projects/dw.quantities/Voltage.cs","src/projects/dw.quantities/AmountOfSubstance.cs","src/projects/dw.quantities/DimensionlessScalar.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.tools.math.scientific/PhysicalConstantCatalog.cs","src/projects/dw.tools.math.scientific/ExactPhysicalLawArithmetic.cs","src/projects/dw.tools.math.scientific/FinitePh64.cs","src/projects/dw.tools.math.scientific/ManagedSpecialFunctions64.cs","src/projects/dw.tools.math.scientific/SpecialFunctionContracts64.cs","src/projects/dw.tools.math.scientific/ChemicalDataProvenance.cs","src/projects/dw.tools.math.scientific/ExactStoichiometry.cs","src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj","docs/planning/evidence/m16-metrology-reference-oracles-rs676.json","tests/projects/dw.quantities.tests/ElectrochemicalUnitProfileTests.cs","tests/projects/dw.tools.math.scientific.tests/M16PhysicalConstantsGreenTests.cs","tests/projects/dw.tools.math.scientific.tests/M16IndependentStoichiometryNumericalTests.cs",".aura/workflow/reports/RS768/attempt-001.json",".workflow/runs/RS768/preparation-proof.json"};
string[] afterFiles=new string[]{"docs/planning/decisions/m16-stoichiometry-closure-and-electrochemistry-red-readiness-rs769.md","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactRationalBudget.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/AbsoluteTemperature.cs","src/projects/dw.quantities/TemperatureInterval.cs","src/projects/dw.quantities/ElectricCharge.cs","src/projects/dw.quantities/Voltage.cs","src/projects/dw.quantities/AmountOfSubstance.cs","src/projects/dw.quantities/DimensionlessScalar.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.tools.math.scientific/PhysicalConstantCatalog.cs","src/projects/dw.tools.math.scientific/ExactPhysicalLawArithmetic.cs","src/projects/dw.tools.math.scientific/FinitePh64.cs","src/projects/dw.tools.math.scientific/ManagedSpecialFunctions64.cs","src/projects/dw.tools.math.scientific/SpecialFunctionContracts64.cs","src/projects/dw.tools.math.scientific/ChemicalDataProvenance.cs","src/projects/dw.tools.math.scientific/ExactStoichiometry.cs","src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj","docs/planning/evidence/m16-metrology-reference-oracles-rs676.json","tests/projects/dw.quantities.tests/ElectrochemicalUnitProfileTests.cs","tests/projects/dw.tools.math.scientific.tests/M16PhysicalConstantsGreenTests.cs","tests/projects/dw.tools.math.scientific.tests/M16IndependentStoichiometryNumericalTests.cs",".aura/workflow/reports/RS768/attempt-001.json",".workflow/runs/RS768/preparation-proof.json",".aura/workflow/reports/RS769/attempt-001.json",".workflow/runs/RS769/preparation-proof.json","tests/projects/dw.quantities.tests/M15NominalVerificationTests.cs","tests/projects/dw.tools.math.scientific.tests/M16ElectrochemistryRedTests.cs","docs/planning/decisions/m16-electrochemistry-substrate-red-observation-rs770.md"};
string[] beforeCommands=new string[]{"dotnet run --file docs/planning/ValidatePlan.cs -- --check"};
string[] afterCommands=new string[]{"dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet test tests/projects/dw.tools.math.scientific.tests/dw.tools.math.scientific.tests.csproj --configuration Release --filter \"FullyQualifiedName~M16ElectrochemistryRedTests|FullyQualifiedName~M16IndependentStoichiometryNumericalTests\" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true","dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter \"FullyQualifiedName~ElectrochemicalUnitProfileTests|FullyQualifiedName~M15NominalVerificationTests.CompiledCoreAndStandardRostersPreserveHistoricalTypes\" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true"};
string beforeReadiness="RS769 closes bounded C02 and readies C03/T1/RED only. First RED observes existing exact SI-derived constants and dimensional arithmetic for Faraday and the Nernst prefactor, nominal temperature/charge/amount/voltage boundaries, finite logarithm substrate and selected compiled roster. Retain the six historical opt-in electrochemical units and both inherited catalogues; no production API or graph change.";
string afterReadiness="RS770 activates bounded electrochemistry RED and stages six existing substrate observations plus retained C02 and historical unit/roster controls. Independent Faraday/Nernst oracles, admission policies and implementation remain open.";
string beforeRefinement="RED: reuse the existing version-pinned exact derived Faraday constant F=N_A e and molar gas constant R=N_A k_B; independently match the frozen RS676 constants, dimensions and factor identities. Observe exact charge magnitude for a caller-supplied electron amount and inverse using existing typed quantities/checked arithmetic, signed charge versus nonnegative amount and explicit positive electron count/zero divisor boundaries. Observe exact RT/(nF) voltage dimension at a declared positive absolute temperature, keeping the temperature interval distinct; zero kelvin is representable but must not silently admit a physical equilibrium model. Observe the already bounded natural logarithm substrate at 1, positive ratios on both sides of 1, zero/negative and nonfinite/cancellation controls; do not infer a Nernst result or activity model from a backend success. Inspect existing typed facades and candidate names with Core 81/Standard 18/Scientific 114 historical rosters. Retain six independently measured C02 numerical methods and existing 12 electrochemical profile cases in separate appropriate test project validation; refine exact selectors, literal reference values, refusal policy and count before staging. Later freeze independent Faraday/Nernst reference and policy oracles, distinguish exact charge transfer from finite approximate equilibrium potential with explicit reaction quotient, positive electron stoichiometry, temperature, reference potential, direction and provenance. Preserve all six historical unit definitions and both catalogues; no experimental process, reaction selection, electrolysis yield, spontaneous feasibility, kinetics, empirical conditions, database, new graph edge, provider, registry or publication admission. M13/M15 blocked.";
string afterRefinement="RED: reuse the existing version-pinned exact derived Faraday constant F=N_A e and molar gas constant R=N_A k_B; independently match the frozen RS676 constants, dimensions and factor identities. Observe exact charge magnitude for a caller-supplied electron amount and inverse using existing typed quantities/checked arithmetic, signed charge versus nonnegative amount and explicit positive electron count/zero divisor boundaries. Observe exact RT/(nF) voltage dimension at a declared positive absolute temperature, keeping the temperature interval distinct; zero kelvin is representable but must not silently admit a physical equilibrium model. Observe the already bounded natural logarithm substrate at 1, positive ratios on both sides of 1, zero/negative and nonfinite/cancellation controls; do not infer a Nernst result or activity model from a backend success. Inspect existing typed facades and candidate names with Core 81/Standard 18/Scientific 114 historical rosters. Retain six independently measured C02 numerical methods and existing 12 electrochemical profile cases in separate appropriate test project validation; refine exact selectors, literal reference values, refusal policy and count before staging. Later freeze independent Faraday/Nernst reference and policy oracles, distinguish exact charge transfer from finite approximate equilibrium potential with explicit reaction quotient, positive electron stoichiometry, temperature, reference potential, direction and provenance. Preserve all six historical unit definitions and both catalogues; no experimental process, reaction selection, electrolysis yield, spontaneous feasibility, kinetics, empirical conditions, database, new graph edge, provider, registry or publication admission. M13/M15 blocked. RS770 accepts durable RS769 C02 closure and activates C03/T1/RED only. Six new Scientific substrate observations: exact frozen RS676 Faraday/gas constants and factor provenance; exact charge magnitude and inverse with nominal amount/charge; exact RT/(nF) voltage dimension at T=300 K, n=2; explicit temperature-kind, positive domain, zero divisor and oversized operand refusals; bounded natural logarithm at 1, 2, 1/2 and domain/range/nonfinite/cancellation controls; compiled Core 81/Scientific 114 and four scoped candidate names absent. Retain six independently measured C02 numerical methods, twelve existing opt-in electrochemical profile cases and one existing complete Core/Standard roster test in separate project validation (12 Scientific, 13 Core/Standard expected). No new production API or dependency, no reaction model or numerical law admission. Later freeze independent Faraday/Nernst reference and refusal policy before selecting architecture; M13/M15 blocked.";
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.449";
    if(!target&&(string?)root["plan_version"]!="0.1.448")throw new InvalidOperationException("RS770 version.");
    var release=Find(root,"releases","M16");
    var work=Find(root,"work_packages","M16-W02");
    var previous=Find(root,"chunks","M16-W02-C02");
    var previousTask=Find(previous,"tasks","M16-W02-C02-T1");
    var current=Find(root,"chunks","M16-W02-C03");
    var task=Find(current,"tasks","M16-W02-C03-T1");
    var red=Find(task,"subtasks","M16-W02-C03-T1-R");
    var green=Find(task,"subtasks","M16-W02-C03-T1-G");
    var verify=Find(task,"subtasks","M16-W02-C03-T1-V");
    if(new[]{release,work}.Any(n=>(string?)n["status"]!="in_progress"||Strings(n,"evidence").Length!=0)||
       new[]{previous,previousTask}.Any(n=>(string?)n["status"]!="done"||Strings(n,"evidence").Length==0)||
       previousTask["subtasks"]!.AsArray().Any(n=>(string?)n?["status"]!="done")||
       new[]{current,task,red}.Any(n=>(string?)n["status"]!=(target?"in_progress":"ready")||Strings(n,"evidence").Length!=0)||
       new[]{green,verify}.Any(n=>(string?)n["status"]!="planned"||Strings(n,"evidence").Length!=0)||
       (string?)Find(root,"chunks","M16-W02-C04")["status"]!="planned"||
       (string?)Find(root,"releases","M13")["status"]!="blocked"||(string?)Find(root,"releases","M15")["status"]!="blocked"||
       !Strings(current,"depends_on").SequenceEqual(new[]{"M16-W02-C02"},StringComparer.Ordinal)||Strings(current,"external_dependencies").Length!=0||
       !Strings(current,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
       !Strings(current,"commands").SequenceEqual(target?afterCommands:beforeCommands,StringComparer.Ordinal)||
       (string?)current["readiness"]!=(target?afterReadiness:beforeReadiness)||
       (string?)current["refinement"]!=(target?afterRefinement:beforeRefinement))
        throw new InvalidOperationException("RS770 canonical baseline or target mismatch.");
    if(!target)
    {
        foreach(var n in new[]{current,task,red})n["status"]="in_progress";
        current["files"]=p.Json.StringArray(afterFiles);
        current["commands"]=p.Json.StringArray(afterCommands);
        current["readiness"]=afterReadiness;
        current["refinement"]=afterRefinement;
        root["plan_version"]="0.1.449";
    }
});
foreach(var node in new string[]{"M16-W02-C03","M16-W02-C03-T1","M16-W02-C03-T1-R"})p.ProjectPlan.TransitionNode(node,"ready","in-progress");
foreach(var node in new string[]{"M16-W02-C03","M16-W02-C03-T1","M16-W02-C03-T1-R"})p.ProjectPlan.RequireNodeState(node,"in-progress");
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
