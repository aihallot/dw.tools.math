using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS756",1,"test: observe bounded exact stoichiometry substrate","0.1.82",0,0,0,true);
p.Require.JsonValueEquals(".aura/workflow/reports/RS756/attempt-001.json","/boundaryViolations",new JsonArray());
p.Require.JsonValueEquals(".workflow/runs/RS756/preparation-proof.json","/rehearsedValidationCount",JsonValue.Create(4));
foreach(var id in new string[]{"M12","M16-W01","M16-W02-C01","M16-W02-C01-T1","M16-W02-C01-T1-R","M16-W02-C01-T1-G","M16-W02-C01-T1-V"})p.ProjectPlan.RequireNodeState(id,"done");
foreach(var id in new string[]{"M13","M13-W01-C03","M15","M15-W01","M15-W01-C05"})p.ProjectPlan.RequireNodeState(id,"blocked");
foreach(var id in new string[]{"M16-W02-C02-T1-G","M16-W02-C02-T1-V","M16-W02-C03","M16-W02-C04","M20"})p.ProjectPlan.RequireNodeState(id,"not-ready");
foreach(var id in new string[]{"M16","M16-W02","M16-W02-C02","M16-W02-C02-T1","M16-W02-C02-T1-R"})p.ProjectPlan.RequireNodeState(id,"in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.435"),JsonValue.Create("0.1.436"));
foreach(var path in new string[]{"docs/planning/evidence/m16-stoichiometry-reference-oracles-rs757.json","tests/projects/dw.tools.math.scientific.tests/M16StoichiometryReferenceRedTests.cs","docs/planning/decisions/m16-stoichiometry-reference-and-policy-red-rs757.md","README.md"})p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
string[] beforeFiles=new string[]{"docs/planning/decisions/m16-chemical-quantities-closure-and-stoichiometry-red-readiness-rs755.md","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactRationalBudget.cs","src/projects/dw.quantities/AmountOfSubstance.cs","src/projects/dw.tools.math.scientific/ExactPhysicalLawArithmetic.cs","src/projects/dw.tools.math.scientific/ChemicalDataProvenance.cs","src/projects/dw.tools.math.scientific/ExactMolarRelations.cs","src/projects/dw.tools.math.scientific/ExactSolutionRelations.cs","src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj","src/projects/dw.tools.math.ir/IrMatrix.cs","src/projects/dw.tools.math.numerics/BoundedLinearAlgebra64.cs","tests/projects/dw.tools.math.scientific.tests/M16IndependentChemicalQuantitiesNumericalTests.cs",".aura/workflow/reports/RS754/attempt-001.json",".workflow/runs/RS754/preparation-proof.json",".aura/workflow/reports/RS755/attempt-001.json",".workflow/runs/RS755/preparation-proof.json","tests/projects/dw.tools.math.scientific.tests/M16StoichiometryRedTests.cs","docs/planning/decisions/m16-stoichiometry-substrate-red-observation-rs756.md"};
string[] afterFiles=new string[]{"docs/planning/decisions/m16-chemical-quantities-closure-and-stoichiometry-red-readiness-rs755.md","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactRationalBudget.cs","src/projects/dw.quantities/AmountOfSubstance.cs","src/projects/dw.tools.math.scientific/ExactPhysicalLawArithmetic.cs","src/projects/dw.tools.math.scientific/ChemicalDataProvenance.cs","src/projects/dw.tools.math.scientific/ExactMolarRelations.cs","src/projects/dw.tools.math.scientific/ExactSolutionRelations.cs","src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj","src/projects/dw.tools.math.ir/IrMatrix.cs","src/projects/dw.tools.math.numerics/BoundedLinearAlgebra64.cs","tests/projects/dw.tools.math.scientific.tests/M16IndependentChemicalQuantitiesNumericalTests.cs",".aura/workflow/reports/RS754/attempt-001.json",".workflow/runs/RS754/preparation-proof.json",".aura/workflow/reports/RS755/attempt-001.json",".workflow/runs/RS755/preparation-proof.json","tests/projects/dw.tools.math.scientific.tests/M16StoichiometryRedTests.cs","docs/planning/decisions/m16-stoichiometry-substrate-red-observation-rs756.md",".aura/workflow/reports/RS756/attempt-001.json",".workflow/runs/RS756/preparation-proof.json","docs/planning/evidence/m16-stoichiometry-reference-oracles-rs757.json","tests/projects/dw.tools.math.scientific.tests/M16StoichiometryReferenceRedTests.cs","docs/planning/decisions/m16-stoichiometry-reference-and-policy-red-rs757.md"};
string[] beforeCommands=new string[]{"dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet test tests/projects/dw.tools.math.scientific.tests/dw.tools.math.scientific.tests.csproj --configuration Release --filter \"FullyQualifiedName~M16StoichiometryRedTests|FullyQualifiedName~M16IndependentChemicalQuantitiesNumericalTests\" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true"};
string[] afterCommands=new string[]{"dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet test tests/projects/dw.tools.math.scientific.tests/dw.tools.math.scientific.tests.csproj --configuration Release --filter \"FullyQualifiedName~M16StoichiometryRedTests|FullyQualifiedName~M16IndependentChemicalQuantitiesNumericalTests\" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true","dotnet test tests/projects/dw.tools.math.scientific.tests/dw.tools.math.scientific.tests.csproj --configuration Release --filter \"FullyQualifiedName~M16StoichiometryReferenceRedTests|FullyQualifiedName~M16StoichiometryRedTests|FullyQualifiedName~M16IndependentChemicalQuantitiesNumericalTests\" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true"};
string beforeReadiness="RS756 activates bounded C02 RED and stages six existing exact substrate/compiled roster observations plus six retained independent C01 numerical methods. Results remain prospective pending durable delivery. RED remains open; no production API or solver admission.";
string afterReadiness="RS757 reconciles RS756 12/12 first-pass observations and freezes independent small exact conservation/rank/extent certificates, explicit initial shape/arithmetic/ambiguity policies and expected-only refusals. Five new plus twelve retained focused methods expected. RED remains active; no solver admitted.";
string beforeRefinement="RED: inspect reuse of ExactRational, ExactRationalBudget, ExactPhysicalLawArithmetic, AmountOfSubstance, ChemicalDataProvenance and existing source graph; IrMatrix representation and finite approximate BoundedLinearAlgebra64 are not exact nullspace authority. First bounded observations use abstract caller-declared species and component/charge rows: columns (2,0),(0,2),(2,1) with coefficients (2,1,2), changed coefficients and separate charge counterexample; scaling/nonuniqueness and multiple-independent-solution witness; exact limiting extent min((3/2)/2,1/1)=3/4 and explicit conserved output; zero divisor and 4096-bit operand/intermediate refusal; compiled Core 81/Scientific 105 roster and selected candidate names. Retain six independent C01 numerical methods; six new RED observations expected, no production change. Later freeze independent equation/conservation and limiting reagent oracles, explicit representation, rank/nullity, positivity, primitive normalization, ambiguity, budget, cancellation and refusal policy before selecting architecture. No experimental procedure, reaction prediction, formula parser, database, new graph edge, registry or publication admission. M13/M15 blocked. RS756 reconciles actual RS755 first-pass closure and readiness, four structural checks and zero violations. Activate C02/T1/RED only; use test-only delegates over existing internal checked arithmetic, small synthetic signed component/charge residuals, scaled and nonproportional positive witnesses, exact supplied extent and typed remaining/output amounts, zero-divisor and budget refusals, actual 81/105 rosters with eight scoped candidate names absent. Six new and six retained C01 numerical methods expected. No completion, source graph, production API or publication; next freeze independent exact oracles and explicit representation/rank/ambiguity/resource policies.";
string afterRefinement="RED: inspect reuse of ExactRational, ExactRationalBudget, ExactPhysicalLawArithmetic, AmountOfSubstance, ChemicalDataProvenance and existing source graph; IrMatrix representation and finite approximate BoundedLinearAlgebra64 are not exact nullspace authority. First bounded observations use abstract caller-declared species and component/charge rows: columns (2,0),(0,2),(2,1) with coefficients (2,1,2), changed coefficients and separate charge counterexample; scaling/nonuniqueness and multiple-independent-solution witness; exact limiting extent min((3/2)/2,1/1)=3/4 and explicit conserved output; zero divisor and 4096-bit operand/intermediate refusal; compiled Core 81/Scientific 105 roster and selected candidate names. Retain six independent C01 numerical methods; six new RED observations expected, no production change. Later freeze independent equation/conservation and limiting reagent oracles, explicit representation, rank/nullity, positivity, primitive normalization, ambiguity, budget, cancellation and refusal policy before selecting architecture. No experimental procedure, reaction prediction, formula parser, database, new graph edge, registry or publication admission. M13/M15 blocked. RS756 reconciles actual RS755 first-pass closure and readiness, four structural checks and zero violations. Activate C02/T1/RED only; use test-only delegates over existing internal checked arithmetic, small synthetic signed component/charge residuals, scaled and nonproportional positive witnesses, exact supplied extent and typed remaining/output amounts, zero-divisor and budget refusals, actual 81/105 rosters with eight scoped candidate names absent. Six new and six retained C01 numerical methods expected. No completion, source graph, production API or publication; next freeze independent exact oracles and explicit representation/rank/ambiguity/resource policies. RS757 accepts actual RS756 12/12, four structural rehearsals and no violations. Freeze six synthetic equation rank/kernel certificates, eight conservation residual rows, five extent cases and eighteen expected-only refusal identities with ten source pins. Exact signed components and independent explicit charge; bounded 2..16 species, 1..16 components plus charge, unique identity/provenance, positive primitive normalization, conservative nullity>1 refusal, exact tie-preserving complete-conversion extent. Initial 4096-bit operands/intermediates and 65536 checked operation ceiling, shape before allocation, nonpartial cancellation/refusal; exact counting/checked comparison and architecture remain to select. Five new plus twelve retained tests expected. No production/API/graph/provider/registry/publication change. RED remains active pending measured references and architecture selection.";
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.436";
    if(!target&&(string?)root["plan_version"]!="0.1.435")throw new InvalidOperationException("RS757 version.");
    var release=Find(root,"releases","M16");
    var work=Find(root,"work_packages","M16-W02");
    var previous=Find(root,"chunks","M16-W02-C01");
    var previousTask=Find(previous,"tasks","M16-W02-C01-T1");
    var current=Find(root,"chunks","M16-W02-C02");
    var task=Find(current,"tasks","M16-W02-C02-T1");
    var red=Find(task,"subtasks","M16-W02-C02-T1-R");
    var green=Find(task,"subtasks","M16-W02-C02-T1-G");
    var verify=Find(task,"subtasks","M16-W02-C02-T1-V");
    if((string?)release["status"]!="in_progress"||Strings(release,"evidence").Length!=0||
       (string?)work["status"]!="in_progress"||Strings(work,"evidence").Length!=0||
       new[]{previous,previousTask}.Any(n=>(string?)n["status"]!="done"||Strings(n,"evidence").Length==0)||
       previousTask["subtasks"]!.AsArray().Any(n=>(string?)n?["status"]!="done")||
       new[]{current,task,red}.Any(n=>(string?)n["status"]!="in_progress"||Strings(n,"evidence").Length!=0)||
       new[]{green,verify}.Any(n=>(string?)n["status"]!="planned"||Strings(n,"evidence").Length!=0)||
       new[]{"M16-W02-C03","M16-W02-C04"}.Any(id=>(string?)Find(root,"chunks",id)["status"]!="planned")||
       (string?)Find(root,"releases","M13")["status"]!="blocked"||(string?)Find(root,"releases","M15")["status"]!="blocked"||
       !Strings(current,"depends_on").SequenceEqual(new[]{"M16-W02-C01"},StringComparer.Ordinal)||Strings(current,"external_dependencies").Length!=0||
       !Strings(current,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
       !Strings(current,"commands").SequenceEqual(target?afterCommands:beforeCommands,StringComparer.Ordinal)||
       (string?)current["readiness"]!=(target?afterReadiness:beforeReadiness)||
       (string?)current["refinement"]!=(target?afterRefinement:beforeRefinement))
        throw new InvalidOperationException("RS757 canonical baseline or target mismatch.");
    if(!target)
    {
        current["files"]=p.Json.StringArray(afterFiles);
        current["commands"]=p.Json.StringArray(afterCommands);
        current["readiness"]=afterReadiness;
        current["refinement"]=afterRefinement;
        root["plan_version"]="0.1.436";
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
    var renderOutput=stdout.GetAwaiter().GetResult()+"\n"+stderr.GetAwaiter().GetResult();
    Console.WriteLine(renderOutput);
    if(renderer.ExitCode!=0)throw new InvalidOperationException("Renderer failed: "+renderOutput);
}
return p.Complete();
