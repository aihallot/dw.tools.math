using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS687",1,"docs: close bounded metrology and ready mechanics RED","0.1.82",0,0,0,true);
p.Require.JsonValueEquals(".aura/workflow/reports/RS687/attempt-001.json","/boundaryViolations",new JsonArray());
p.Require.JsonValueEquals(".workflow/runs/RS687/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
p.ProjectPlan.RequireNodeState("M12","done");
p.ProjectPlan.RequireNodeState("M13","blocked");
p.ProjectPlan.RequireNodeState("M13-W01-C03","blocked");
p.ProjectPlan.RequireNodeState("M13-W02-C05","not-ready");
p.ProjectPlan.RequireNodeState("M15","blocked");
p.ProjectPlan.RequireNodeState("M15-W01","blocked");
p.ProjectPlan.RequireNodeState("M15-W01-C03","done");
p.ProjectPlan.RequireNodeState("M15-W01-C04","not-ready");
p.ProjectPlan.RequireNodeState("M15-W01-C05","blocked");
p.ProjectPlan.RequireNodeState("M15-W01-C05-T2","blocked");
p.ProjectPlan.RequireNodeState("M15-W01-C05-T2-V","blocked");
p.ProjectPlan.RequireNodeState("M16","in-progress");
p.ProjectPlan.RequireNodeState("M16-W01","in-progress");
p.ProjectPlan.RequireNodeState("M16-W01-C01","done");
p.ProjectPlan.RequireNodeState("M16-W01-C01-T1","done");
p.ProjectPlan.RequireNodeState("M16-W01-C01-T1-R","done");
p.ProjectPlan.RequireNodeState("M16-W01-C01-T1-G","done");
p.ProjectPlan.RequireNodeState("M16-W01-C01-T1-V","done");
p.ProjectPlan.RequireNodeState("M16-W01-C02-T1-G","not-ready");
p.ProjectPlan.RequireNodeState("M16-W01-C02-T1-V","not-ready");
p.ProjectPlan.RequireNodeState("M16-W01-C03","not-ready");
p.ProjectPlan.RequireNodeState("M16-W01-C04","not-ready");
p.ProjectPlan.RequireNodeState("M16-W02","not-ready");
p.ProjectPlan.RequireNodeState("M16-W02-C04","not-ready");
p.ProjectPlan.RequireNodeState("M20","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.366"),JsonValue.Create("0.1.367"));
foreach(var path in new string[]{"README.md","docs/planning/decisions/m16-mechanics-core-red-observation-rs688.md","tests/projects/dw.quantities.tests/M16MechanicsRedTests.cs"})
    p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
string[] beforeFiles=new string[]{"docs/planning/decisions/m16-metrology-closure-and-mechanics-red-readiness-rs687.md","docs/planning/decisions/m15-quantity-architecture-adr-rs640.md","docs/planning/decisions/m16-metrology-red-closure-and-measurement-green-readiness-rs677.md","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactRationalBudget.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/NominalQuantityContract.cs","src/projects/dw.quantities/Energy.cs","src/projects/dw.quantities/Torque.cs","src/projects/dw.quantities/Frequency.cs","src/projects/dw.quantities/RadioactiveActivity.cs","src/projects/dw.quantities/DimensionlessScalar.cs","src/projects/dw.quantities/ExactSquareRoot.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs","src/projects/dw.quantities.standard/ExactLinearUnitCatalog.cs","src/projects/dw.quantities.standard/ExactNominalUnitConverter.cs","src/projects/dw.quantities.standard/PureUnitConverter.cs","src/projects/dw.tools.math.scientific/QuantityWithStandardUncertainty.cs","src/projects/dw.tools.math.scientific/LinearizedVariancePropagation.cs","src/projects/dw.tools.math.scientific/StandardUncertaintyRoot.cs","src/projects/dw.tools.math.scientific/FiniteGeometry64.cs","src/projects/dw.tools.math.scientific/FiniteUniformSeries64.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.quantities.tests/M15NominalVerificationTests.cs","tests/projects/dw.quantities.tests/M15ExactLinearCatalogGreenTests.cs","tests/projects/dw.quantities.tests/M16MechanicsRedTests.cs"};
string[] afterFiles=new string[]{"docs/planning/decisions/m16-metrology-closure-and-mechanics-red-readiness-rs687.md","docs/planning/decisions/m15-quantity-architecture-adr-rs640.md","docs/planning/decisions/m16-metrology-red-closure-and-measurement-green-readiness-rs677.md","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactRationalBudget.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/NominalQuantityContract.cs","src/projects/dw.quantities/Energy.cs","src/projects/dw.quantities/Torque.cs","src/projects/dw.quantities/Frequency.cs","src/projects/dw.quantities/RadioactiveActivity.cs","src/projects/dw.quantities/DimensionlessScalar.cs","src/projects/dw.quantities/ExactSquareRoot.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs","src/projects/dw.quantities.standard/ExactLinearUnitCatalog.cs","src/projects/dw.quantities.standard/ExactNominalUnitConverter.cs","src/projects/dw.quantities.standard/PureUnitConverter.cs","src/projects/dw.tools.math.scientific/QuantityWithStandardUncertainty.cs","src/projects/dw.tools.math.scientific/LinearizedVariancePropagation.cs","src/projects/dw.tools.math.scientific/StandardUncertaintyRoot.cs","src/projects/dw.tools.math.scientific/FiniteGeometry64.cs","src/projects/dw.tools.math.scientific/FiniteUniformSeries64.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.quantities.tests/M15NominalVerificationTests.cs","tests/projects/dw.quantities.tests/M15ExactLinearCatalogGreenTests.cs","tests/projects/dw.quantities.tests/M16MechanicsRedTests.cs",".aura/workflow/reports/RS687/attempt-001.json",".workflow/runs/RS687/preparation-proof.json","docs/planning/decisions/m16-mechanics-core-red-observation-rs688.md"};
string[] commands=new string[]{"dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter \"FullyQualifiedName~M16MechanicsRedTests|FullyQualifiedName~M15NominalVerificationTests|FullyQualifiedName~M15ExactLinearCatalogGreenTests\" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true"};
string[] priorEvidence=new string[]{".aura/workflow/reports/RS675/attempt-001.json",".workflow/runs/RS675/preparation-proof.json","docs/planning/decisions/m16-metrology-core-red-observation-rs675.md",".aura/workflow/reports/RS676/attempt-001.json",".workflow/runs/RS676/preparation-proof.json","docs/planning/decisions/m16-metrology-reference-red-rs676.md","docs/planning/evidence/m16-metrology-reference-oracles-rs676.json","docs/planning/decisions/m16-metrology-red-closure-and-measurement-green-readiness-rs677.md",".aura/workflow/reports/RS678/attempt-001.json",".workflow/runs/RS678/preparation-proof.json",".aura/workflow/reports/RS679/attempt-001.json",".workflow/runs/RS679/preparation-proof.json",".aura/workflow/reports/RS680/attempt-001.json",".workflow/runs/RS680/preparation-proof.json",".aura/workflow/reports/RS681/attempt-001.json",".workflow/runs/RS681/preparation-proof.json",".aura/workflow/reports/RS682/attempt-001.json",".workflow/runs/RS682/preparation-proof.json","docs/planning/decisions/m16-measurement-green-rs678.md","docs/planning/decisions/m16-physical-constants-green-rs679.md","docs/planning/decisions/m16-reporting-and-reference-errors-green-rs680.md","docs/planning/decisions/m16-linearized-variance-green-rs681.md","docs/planning/decisions/m16-standard-uncertainty-root-green-rs682.md","docs/discovery/qualification/m16-metrology-api-disposition-rs683.json","docs/planning/decisions/m16-metrology-green-closure-and-verification-readiness-rs683.md",".aura/workflow/reports/RS684/attempt-001.json",".workflow/runs/RS684/preparation-proof.json","docs/planning/decisions/m16-metrology-independent-source-verification-rs684.md",".aura/workflow/reports/RS685/attempt-001.json",".workflow/runs/RS685/preparation-proof.json","docs/planning/decisions/m16-metrology-diagnostic-package-consumer-rs685.md",".aura/workflow/reports/RS686/attempt-001.json",".workflow/runs/RS686/preparation-proof.json","docs/planning/decisions/m16-metrology-retained-package-verification-rs686.md","docs/planning/decisions/m16-metrology-closure-and-mechanics-red-readiness-rs687.md"};
const string beforeReadiness="Ready for a bounded test-only RED observation of legacy exact quantity arithmetic, dimensional versus nominal semantics, existing mechanics-related unit definitions and selected compiled nominal gaps. Six new methods and sixteen retained controls expected; no production API or full mechanics acceptance admitted.";
const string afterReadiness="RS688 activates C02/T1/RED; six new existing exact arithmetic, dimension/semantic, unit and selected compiled nominal-gap observations plus sixteen retained tests (22 expected). Actual evidence pending; no mechanics law implementation or full RED closure.";
const string beforeRefinement="RED: first inspect the actual core source and compiled roster, existing nominal admission helper and signed Energy/Torque, exact unit catalogues and conversions, and current scientific geometry/series and metrology boundaries. Existing 30-type core roster has no selected mechanics facade source files; observe selected candidate names in that compiled assembly only, not global absence. Use one test-only class M16MechanicsRedTests in the existing quantities tests, six bounded observations: (1) signed dynamic velocity from displacement/time (15/2 and -15/2 m/s); (2) signed acceleration from -6 m/s change over 3 s (-2 m/s^2), force for 3 kg (-6 N), momentum for 3 kg at -2 m/s (-6 kg m/s); (3) scalar pressure 6 N/2 m^2=3 Pa, density 6 kg/2 m^3=3 kg/m^3, volumetric flow 2 m^3/4 s=1/2 m^3/s and dynamic-viscosity dimension from pressure times time; these are legacy dimensional arithmetic observations and independently literal expected values, not implemented law facades; (4) dimension-only legacy addition and zero division versus explicit nominal Energy/Torque bridge refusals; (5) existing inherited 90 km/h=25 m/s and 1000 L=1 m^3, existing exact SI 2 kN=2000 N and 3/2 kJ=1500 J without adding or merging catalogue IDs; (6) scoped compiled core candidate-name and historical roster observations for Length/Displacement, Duration, Mass, Speed, Velocity, Acceleration, Force, Momentum, Area, Volume, Pressure, MassDensity, VolumetricFlowRate and DynamicViscosity, no global absence claim. Keep the sixteen retained methods in M15NominalVerificationTests and M15ExactLinearCatalogGreenTests; 22 focused methods expected, verify actual test counts before staging. RED does not add or admit a type, new dependency, provider, generated law registry, uncertainty propagation or new unit. Later RED work freezes independent reference/oracle corpus and narrows ideal assumptions and inverse domains for scalar kinematics, Newton force, momentum, nonnegative kinetic energy reusing signed reference-relative Energy, pressure/density/flow, and bounded Newtonian shear viscosity; distinguish speed from signed one-dimensional velocity and volumetric from mass flow, zero divisor, sign conventions, positivity, default-state and exact resource budget policies. Inspect existing numeric budget and exact root before any implementation. No universal vector mechanics, general differential-equation simulation, turbulence or nonlinear uncertainty claim. Existing finite binary64 geometry and sample differences are not automatic physical laws. Reuse qualified nominal bridges and existing scientific assembly for laws; choose placement and full finite implementation/refusal roster only after measured RED; no new project, reverse edge, catalogue fallback, package publication or Discovery enrollment. Retain the full accepted C02 deliverables; any future split preserves stable IDs and complete acceptance. Keep M13/M15 blocked and later registry gates intact.";
const string afterRefinement="RED: first inspect the actual core source and compiled roster, existing nominal admission helper and signed Energy/Torque, exact unit catalogues and conversions, and current scientific geometry/series and metrology boundaries. Existing 30-type core roster has no selected mechanics facade source files; observe selected candidate names in that compiled assembly only, not global absence. Use one test-only class M16MechanicsRedTests in the existing quantities tests, six bounded observations: (1) signed dynamic velocity from displacement/time (15/2 and -15/2 m/s); (2) signed acceleration from -6 m/s change over 3 s (-2 m/s^2), force for 3 kg (-6 N), momentum for 3 kg at -2 m/s (-6 kg m/s); (3) scalar pressure 6 N/2 m^2=3 Pa, density 6 kg/2 m^3=3 kg/m^3, volumetric flow 2 m^3/4 s=1/2 m^3/s and dynamic-viscosity dimension from pressure times time; these are legacy dimensional arithmetic observations and independently literal expected values, not implemented law facades; (4) dimension-only legacy addition and zero division versus explicit nominal Energy/Torque bridge refusals; (5) existing inherited 90 km/h=25 m/s and 1000 L=1 m^3, existing exact SI 2 kN=2000 N and 3/2 kJ=1500 J without adding or merging catalogue IDs; (6) scoped compiled core candidate-name and historical roster observations for Length/Displacement, Duration, Mass, Speed, Velocity, Acceleration, Force, Momentum, Area, Volume, Pressure, MassDensity, VolumetricFlowRate and DynamicViscosity, no global absence claim. Keep the sixteen retained methods in M15NominalVerificationTests and M15ExactLinearCatalogGreenTests; 22 focused methods expected, verify actual test counts before staging. RED does not add or admit a type, new dependency, provider, generated law registry, uncertainty propagation or new unit. Later RED work freezes independent reference/oracle corpus and narrows ideal assumptions and inverse domains for scalar kinematics, Newton force, momentum, nonnegative kinetic energy reusing signed reference-relative Energy, pressure/density/flow, and bounded Newtonian shear viscosity; distinguish speed from signed one-dimensional velocity and volumetric from mass flow, zero divisor, sign conventions, positivity, default-state and exact resource budget policies. Inspect existing numeric budget and exact root before any implementation. No universal vector mechanics, general differential-equation simulation, turbulence or nonlinear uncertainty claim. Existing finite binary64 geometry and sample differences are not automatic physical laws. Reuse qualified nominal bridges and existing scientific assembly for laws; choose placement and full finite implementation/refusal roster only after measured RED; no new project, reverse edge, catalogue fallback, package publication or Discovery enrollment. Retain the full accepted C02 deliverables; any future split preserves stable IDs and complete acceptance. Keep M13/M15 blocked and later registry gates intact. RS688 accepts actual RS687 C01 closure and C02 readiness, activates C02/T1/RED and stages six existing-kernel observations: exact signed displacement/time, acceleration/force/momentum, pressure/density/volumetric flow and pressure-times-time dimensions, legacy addition and negative divisor versus zero/cross-kind refusal, four existing unit conversions and selected fifteen absent core nominal names with the retained 30-type roster. Eight nominal verification and eight exact-linear catalogue methods retained, 22 expected. No production change, new API, new catalogue identity or package publication; RED remains open for independently sourced physical-law and inverse/domain oracles and bounded design.";
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.367";
    if(!target&&(string?)root["plan_version"]!="0.1.366")
        throw new InvalidOperationException("RS688 version.");
    var release=Find(root,"releases","M16");
    var work=Find(root,"work_packages","M16-W01");
    var previous=Find(root,"chunks","M16-W01-C01");
    var previousTask=Find(previous,"tasks","M16-W01-C01-T1");
    var current=Find(root,"chunks","M16-W01-C02");
    var task=Find(current,"tasks","M16-W01-C02-T1");
    var red=Find(task,"subtasks","M16-W01-C02-T1-R");
    var green=Find(task,"subtasks","M16-W01-C02-T1-G");
    var verify=Find(task,"subtasks","M16-W01-C02-T1-V");
    if(new[]{release,work}.Any(n=>(string?)n["status"]!="in_progress"||Strings(n,"evidence").Length!=0)||
       new[]{previous,previousTask}.Any(n=>(string?)n["status"]!="done"||!Strings(n,"evidence").SequenceEqual(priorEvidence,StringComparer.Ordinal))||
       previousTask["subtasks"]!.AsArray().Any(n=>(string?)n?["status"]!="done")||
       new[]{current,task,red}.Any(n=>(string?)n["status"]!=(target?"in_progress":"ready")||Strings(n,"evidence").Length!=0)||
       new[]{green,verify}.Any(n=>(string?)n["status"]!="planned"||Strings(n,"evidence").Length!=0)||
       (string?)Find(root,"releases","M13")["status"]!="blocked"||
       (string?)Find(root,"releases","M15")["status"]!="blocked"||
       (string?)Find(root,"work_packages","M15-W01")["status"]!="blocked"||
       (string?)Find(root,"chunks","M15-W01-C05")["status"]!="blocked"||
       !Strings(current,"depends_on").SequenceEqual(new[]{"M16-W01-C01"},StringComparer.Ordinal)||
       Strings(current,"external_dependencies").Length!=0||
       !Strings(current,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
       !Strings(current,"commands").SequenceEqual(commands,StringComparer.Ordinal)||
       (string?)current["readiness"]!=(target?afterReadiness:beforeReadiness)||
       (string?)current["refinement"]!=(target?afterRefinement:beforeRefinement))
        throw new InvalidOperationException("RS688 canonical baseline or target mismatch.");
    if(!target)
    {
        foreach(var n in new[]{current,task,red})n["status"]="in_progress";
        current["files"]=p.Json.StringArray(afterFiles);
        current["readiness"]=afterReadiness;
        current["refinement"]=afterRefinement;
        root["plan_version"]="0.1.367";
    }
});
foreach(var id in new string[]{"M16-W01-C02","M16-W01-C02-T1","M16-W01-C02-T1-R"})p.ProjectPlan.TransitionNode(id,"ready","in-progress");
foreach(var id in new string[]{"M16-W01-C02","M16-W01-C02-T1","M16-W01-C02-T1-R"})p.ProjectPlan.RequireNodeState(id,"in-progress");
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
