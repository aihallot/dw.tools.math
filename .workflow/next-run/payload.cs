using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS700",1,"docs: close bounded mechanics and ready electricity RED","0.1.82",0,0,0,true);
p.Require.JsonValueEquals(".aura/workflow/reports/RS700/attempt-001.json","/boundaryViolations",new JsonArray());
p.Require.JsonValueEquals(".workflow/runs/RS700/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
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
p.ProjectPlan.RequireNodeState("M16-W01-C02","done");
p.ProjectPlan.RequireNodeState("M16-W01-C02-T1","done");
p.ProjectPlan.RequireNodeState("M16-W01-C02-T1-R","done");
p.ProjectPlan.RequireNodeState("M16-W01-C02-T1-G","done");
p.ProjectPlan.RequireNodeState("M16-W01-C02-T1-V","done");
p.ProjectPlan.RequireNodeState("M16-W01-C03-T1-G","not-ready");
p.ProjectPlan.RequireNodeState("M16-W01-C03-T1-V","not-ready");
p.ProjectPlan.RequireNodeState("M16-W01-C04","not-ready");
p.ProjectPlan.RequireNodeState("M16-W02","not-ready");
p.ProjectPlan.RequireNodeState("M20","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.379"),JsonValue.Create("0.1.380"));
foreach(var path in new string[]{"tests/projects/dw.quantities.tests/M16ElectricalRedTests.cs","docs/planning/decisions/m16-electrical-core-red-observation-rs701.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
string[] beforeFiles=new string[]{"docs/planning/decisions/m16-mechanics-closure-and-electricity-red-readiness-rs700.md","docs/planning/decisions/math-2.0-independent-domain-replan-rs632.md","docs/planning/decisions/m15-quantity-architecture-adr-rs640.md","docs/discovery/qualification/m15-nominal-api-disposition-rs672.json","docs/discovery/qualification/m16-mechanics-api-disposition-rs696.json","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactRationalBudget.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/NominalQuantityContract.cs","src/projects/dw.quantities/Resistance.cs","src/projects/dw.quantities/ElectricCurrent.cs","src/projects/dw.quantities/Voltage.cs","src/projects/dw.quantities/Energy.cs","src/projects/dw.quantities/Duration.cs","src/projects/dw.quantities/Frequency.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/ExactPrefixUnitCatalog.cs","src/projects/dw.quantities.standard/ExactLinearUnitCatalog.cs","src/projects/dw.quantities.standard/ExactNominalUnitConverter.cs","src/projects/dw.quantities.standard/PureUnitConverter.cs","src/projects/dw.tools.math.scientific/ExactPhysicalLawArithmetic.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.quantities.tests/M15NominalVerificationTests.cs","tests/projects/dw.quantities.tests/M15ElectricalNominalGreenTests.cs","tests/projects/dw.quantities.tests/ElectrochemicalUnitProfileTests.cs"};
string[] afterFiles=new string[]{"docs/planning/decisions/m16-mechanics-closure-and-electricity-red-readiness-rs700.md","docs/planning/decisions/math-2.0-independent-domain-replan-rs632.md","docs/planning/decisions/m15-quantity-architecture-adr-rs640.md","docs/discovery/qualification/m15-nominal-api-disposition-rs672.json","docs/discovery/qualification/m16-mechanics-api-disposition-rs696.json","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactRationalBudget.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/NominalQuantityContract.cs","src/projects/dw.quantities/Resistance.cs","src/projects/dw.quantities/ElectricCurrent.cs","src/projects/dw.quantities/Voltage.cs","src/projects/dw.quantities/Energy.cs","src/projects/dw.quantities/Duration.cs","src/projects/dw.quantities/Frequency.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/ExactPrefixUnitCatalog.cs","src/projects/dw.quantities.standard/ExactLinearUnitCatalog.cs","src/projects/dw.quantities.standard/ExactNominalUnitConverter.cs","src/projects/dw.quantities.standard/PureUnitConverter.cs","src/projects/dw.tools.math.scientific/ExactPhysicalLawArithmetic.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.quantities.tests/M15NominalVerificationTests.cs","tests/projects/dw.quantities.tests/M15ElectricalNominalGreenTests.cs","tests/projects/dw.quantities.tests/ElectrochemicalUnitProfileTests.cs",".aura/workflow/reports/RS700/attempt-001.json",".workflow/runs/RS700/preparation-proof.json","tests/projects/dw.quantities.tests/M16ElectricalRedTests.cs","docs/planning/decisions/m16-electrical-core-red-observation-rs701.md"};
string[] beforeCommands=new string[]{"dotnet run --file docs/planning/ValidatePlan.cs -- --check"};
string[] afterCommands=new string[]{"dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter \"FullyQualifiedName~M16ElectricalRedTests|FullyQualifiedName~M15NominalVerificationTests|FullyQualifiedName~M15ElectricalNominalGreenTests|FullyQualifiedName~ElectrochemicalUnitProfileTests\" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true"};
string[] priorEvidence=new string[]{".aura/workflow/reports/RS688/attempt-001.json",".workflow/runs/RS688/preparation-proof.json","docs/planning/decisions/m16-mechanics-core-red-observation-rs688.md",".aura/workflow/reports/RS689/attempt-001.json",".workflow/runs/RS689/preparation-proof.json","docs/planning/decisions/m16-mechanics-reference-red-rs689.md","docs/planning/evidence/m16-mechanics-reference-oracles-rs689.json","docs/planning/decisions/m16-mechanics-red-closure-and-kinematics-green-readiness-rs690.md",".aura/workflow/reports/RS691/attempt-001.json",".workflow/runs/RS691/preparation-proof.json",".aura/workflow/reports/RS692/attempt-001.json",".workflow/runs/RS692/preparation-proof.json",".aura/workflow/reports/RS693/attempt-001.json",".workflow/runs/RS693/preparation-proof.json",".aura/workflow/reports/RS694/attempt-001.json",".workflow/runs/RS694/preparation-proof.json","docs/planning/decisions/m16-kinematics-green-rs691.md","docs/planning/decisions/m16-particle-mechanics-green-rs692.md","docs/planning/decisions/m16-fluid-relations-green-rs693.md","docs/planning/decisions/m16-newtonian-shear-green-rs694.md",".aura/workflow/reports/RS695/attempt-001.json",".workflow/runs/RS695/preparation-proof.json","docs/planning/decisions/m16-mechanics-compiler-contracts-green-rs695.md","docs/planning/decisions/m16-mechanics-green-closure-and-verification-readiness-rs696.md","docs/discovery/qualification/m16-mechanics-api-disposition-rs696.json",".aura/workflow/reports/RS690/attempt-001.json",".workflow/runs/RS690/preparation-proof.json",".aura/workflow/reports/RS696/attempt-001.json",".workflow/runs/RS696/preparation-proof.json",".aura/workflow/reports/RS697/attempt-001.json",".workflow/runs/RS697/preparation-proof.json","docs/planning/decisions/m16-mechanics-independent-source-verification-rs697.md",".aura/workflow/reports/RS698/attempt-001.json",".workflow/runs/RS698/preparation-proof.json","docs/planning/decisions/m16-mechanics-diagnostic-package-consumer-rs698.md",".aura/workflow/reports/RS699/attempt-001.json",".workflow/runs/RS699/preparation-proof.json","docs/planning/decisions/m16-mechanics-retained-package-verification-rs699.md","docs/planning/decisions/m16-mechanics-closure-and-electricity-red-readiness-rs700.md"};
const string beforeReadiness="RS700 closes bounded C02 from actual RS697–RS699 source, package and independent retained-byte recovery evidence. Ready C03/T1/RED only: inspect existing electrical nominal operators and explicit unit snapshots, observe legacy exact dimensional arithmetic and missing scoped nominal/facade names. First RED stages one test-only class with six new observations and 27 retained cases (33 expected); no production law admission. Full accepted electricity/electronics/electromagnetism scope remains open.";
const string afterReadiness="RS701 accepts actual RS700 bounded C02 closure and C03 readiness. Activate C03/T1/RED and stage six test-only observations of existing typed Ohm operators, zero/negative boundaries, resistance arithmetic, dynamic electrical dimensions, explicit prefix conversions and selected compiled Core candidate gaps. Retain 27 historical cases, 33 expected. RED remains open for measured observations, independent physical/circuit reference oracles and bounded design.";
const string beforeRefinement="RED: reuse actual existing Resistance (nonnegative), ElectricCurrent and Voltage (signed), typed Ohm operators/inverses, explicit nominal bridge and exact prefix snapshot rather than duplicating them. Inspect exact arithmetic/resource boundaries, existing Duration/Energy/Frequency, Scientific physical-law helper and actual project/compiled rosters. First RED adds one test-only class M16ElectricalRedTests: (1) existing signed Ohm forward and inverse with R=5/2 ohm, I=-6/5 A, U=-3 V; (2) observed zero product, zero divisors and negative resistance refusal; (3) existing typed series addition 3+6=9 ohm, independently literal legacy rational parallel example (3*6)/(3+6)=2 ohm, no production circuit facade or arbitrary topology claim; (4) legacy dynamic Quantity arithmetic with explicit literal dimensions and values: 6 V * 2 A = 12 W, 2 A * 3 s = 6 C, 6 C / 3 V = 2 F, 6 V * 3 s / 2 A = 9 H; distinguish observations from typed power/charge/capacitance/inductance law implementation; (5) existing explicit prefix conversions 2 kilohm=2000 ohm, 3 milliampere=3/1000 A, 4 millivolt=1/250 V and 2 kilowatt=2000 W, verify actual canonical IDs against snapshot, no catalogue merge or fallback; (6) observe selected compiled core candidates ElectricalPower/Power, ElectricCharge/Charge, Capacitance, Inductance, Impedance, ElectricFieldStrength, MagneticFlux, MagneticFluxDensity and retained 47-type core roster, no claim of global absence; inspect existing Scientific roster separately before deciding placement. Retain eight M15NominalVerificationTests, seven M15ElectricalNominalGreenTests, and twelve ElectrochemicalUnitProfileTests cases (27 retained, 33 total expected); verify actual command and counts before staging. First RED does not add a production type, law, provider, catalogue identity, registry or dependency. Later RED freezes independent physical reference/analytic oracles, contrasts signed instantaneous/DC power versus nonnegative dissipated power, charge and current sign, ideal passive resistance and zero/open/short/underdetermined states, capacitance/inductance domains, electric and magnetic field/flux definitions, dimensional versus semantic identity, explicit AC frequency/phase/complex impedance conventions and bounded RC/RLC time-response exact/approximate policies. Reuse existing complex/numerical/physical kernels where qualified; no promise of exact transcendental response, general circuit simulation or unsupported regime. The entire accepted C03 deliverable remains intact, including qualified law IDs; any scope split preserves stable IDs and full acceptance. Do not select architecture, introduce unit catalogue entries or enroll Discovery before measured RED and independent reference decision. M13/M15 remain blocked and terminal registry/publication gates unchanged.";
const string afterRefinement="RED: reuse actual existing Resistance (nonnegative), ElectricCurrent and Voltage (signed), typed Ohm operators/inverses, explicit nominal bridge and exact prefix snapshot rather than duplicating them. Inspect exact arithmetic/resource boundaries, existing Duration/Energy/Frequency, Scientific physical-law helper and actual project/compiled rosters. First RED adds one test-only class M16ElectricalRedTests: (1) existing signed Ohm forward and inverse with R=5/2 ohm, I=-6/5 A, U=-3 V; (2) observed zero product, zero divisors and negative resistance refusal; (3) existing typed series addition 3+6=9 ohm, independently literal legacy rational parallel example (3*6)/(3+6)=2 ohm, no production circuit facade or arbitrary topology claim; (4) legacy dynamic Quantity arithmetic with explicit literal dimensions and values: 6 V * 2 A = 12 W, 2 A * 3 s = 6 C, 6 C / 3 V = 2 F, 6 V * 3 s / 2 A = 9 H; distinguish observations from typed power/charge/capacitance/inductance law implementation; (5) existing explicit prefix conversions 2 kilohm=2000 ohm, 3 milliampere=3/1000 A, 4 millivolt=1/250 V and 2 kilowatt=2000 W, verify actual canonical IDs against snapshot, no catalogue merge or fallback; (6) observe selected compiled core candidates ElectricalPower/Power, ElectricCharge/Charge, Capacitance, Inductance, Impedance, ElectricFieldStrength, MagneticFlux, MagneticFluxDensity and retained 47-type core roster, no claim of global absence; inspect existing Scientific roster separately before deciding placement. Retain eight M15NominalVerificationTests, seven M15ElectricalNominalGreenTests, and twelve ElectrochemicalUnitProfileTests cases (27 retained, 33 total expected); verify actual command and counts before staging. First RED does not add a production type, law, provider, catalogue identity, registry or dependency. Later RED freezes independent physical reference/analytic oracles, contrasts signed instantaneous/DC power versus nonnegative dissipated power, charge and current sign, ideal passive resistance and zero/open/short/underdetermined states, capacitance/inductance domains, electric and magnetic field/flux definitions, dimensional versus semantic identity, explicit AC frequency/phase/complex impedance conventions and bounded RC/RLC time-response exact/approximate policies. Reuse existing complex/numerical/physical kernels where qualified; no promise of exact transcendental response, general circuit simulation or unsupported regime. The entire accepted C03 deliverable remains intact, including qualified law IDs; any scope split preserves stable IDs and full acceptance. Do not select architecture, introduce unit catalogue entries or enroll Discovery before measured RED and independent reference decision. M13/M15 remain blocked and terminal registry/publication gates unchanged. RS701 reconciles actual RS700 C02 done and C03/T1/RED ready, four structural checks and no boundary violations. Activate C03/T1/RED. Stage six existing-contract observations covering signed Ohm products/inverses, zero products and zero/negative resistance refusals, typed resistance sum and legacy scalar parallel expression, literal power/charge/capacitance/inductance dimensional arithmetic, four selected prefix conversions and ten selected absent candidate names within the retained 47-type Core assembly. Retain eight nominal, seven electrical nominal and twelve electrochemical profile cases; 33 total expected. No production law, type, provider, catalogue or exposure admission. RED remains open for measured reference and architecture qualification.";
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.380";
    if(!target&&(string?)root["plan_version"]!="0.1.379")throw new InvalidOperationException("RS701 version.");
    var release=Find(root,"releases","M16");
    var work=Find(root,"work_packages","M16-W01");
    var previous=Find(root,"chunks","M16-W01-C02");
    var previousTask=Find(previous,"tasks","M16-W01-C02-T1");
    var current=Find(root,"chunks","M16-W01-C03");
    var task=Find(current,"tasks","M16-W01-C03-T1");
    var red=Find(task,"subtasks","M16-W01-C03-T1-R");
    var green=Find(task,"subtasks","M16-W01-C03-T1-G");
    var verify=Find(task,"subtasks","M16-W01-C03-T1-V");
    if(new[]{release,work}.Any(n=>(string?)n["status"]!="in_progress"||Strings(n,"evidence").Length!=0)||
       new[]{previous,previousTask}.Any(n=>(string?)n["status"]!="done"||!Strings(n,"evidence").SequenceEqual(priorEvidence,StringComparer.Ordinal))||
       previousTask["subtasks"]!.AsArray().Any(n=>(string?)n?["status"]!="done")||
       new[]{current,task,red}.Any(n=>(string?)n["status"]!=(target?"in_progress":"ready")||Strings(n,"evidence").Length!=0)||
       new[]{green,verify}.Any(n=>(string?)n["status"]!="planned"||Strings(n,"evidence").Length!=0)||
       (string?)Find(root,"releases","M13")["status"]!="blocked"||
       (string?)Find(root,"releases","M15")["status"]!="blocked"||
       (string?)Find(root,"work_packages","M15-W01")["status"]!="blocked"||
       (string?)Find(root,"chunks","M15-W01-C05")["status"]!="blocked"||
       !Strings(current,"depends_on").SequenceEqual(new[]{"M16-W01-C02"},StringComparer.Ordinal)||
       Strings(current,"external_dependencies").Length!=0||
       !Strings(current,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
       !Strings(current,"commands").SequenceEqual(target?afterCommands:beforeCommands,StringComparer.Ordinal)||
       (string?)current["readiness"]!=(target?afterReadiness:beforeReadiness)||
       (string?)current["refinement"]!=(target?afterRefinement:beforeRefinement))
        throw new InvalidOperationException("RS701 canonical baseline or target mismatch.");
    if(!target)
    {
        foreach(var n in new[]{current,task,red})n["status"]="in_progress";
        current["files"]=p.Json.StringArray(afterFiles);
        current["commands"]=p.Json.StringArray(afterCommands);
        current["readiness"]=afterReadiness;
        current["refinement"]=afterRefinement;
        root["plan_version"]="0.1.380";
    }
});
foreach(var id in new string[]{"M16-W01-C03","M16-W01-C03-T1","M16-W01-C03-T1-R"})p.ProjectPlan.TransitionNode(id,"ready","in-progress");
foreach(var id in new string[]{"M16-W01-C03","M16-W01-C03-T1","M16-W01-C03-T1-R"})p.ProjectPlan.RequireNodeState(id,"in-progress");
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
