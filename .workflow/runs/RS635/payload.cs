using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS634",1,"docs: close typed quantity question and ready observation","0.1.82",1,1,0,false);
p.ProjectPlan.RequireNodeState("M12","done");
p.ProjectPlan.RequireNodeState("M13","blocked");
p.ProjectPlan.RequireNodeState("M13-W01-C03-T1-V","blocked");
p.ProjectPlan.RequireNodeState("M13-W02-C05","not-ready");
p.ProjectPlan.RequireNodeState("M15-W01-C01-T1-A","done");
p.ProjectPlan.RequireNodeState("M15-W01-C01-T1-C","not-ready");
p.ProjectPlan.RequireNodeState("M15-W01-C04","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.315"),JsonValue.Create("0.1.316"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m15-catalog-observation-rs635.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("tests/projects/dw.quantities.tests/M15CatalogObservationTests.cs"));
string[] beforeFiles=["docs/planning/decisions/math-2.0-independent-domain-replan-rs632.md","docs/planning/ValidateIndependentDomainReplan.cs","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities.standard/StandardUnitCatalog.cs","src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/PureUnitConverter.cs","tests/projects/dw.quantities.tests/ElectrochemicalUnitProfileTests.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","docs/planning/decisions/m15-quantity-model-question-rs633.md","src/projects/dw.quantities.standard/ExplicitProfileExpressionUnitResolver.cs","src/projects/dw.quantities.standard/StandardExpressionUnitResolver.cs","src/projects/dw.quantities.expression/ExpressionParser.cs","src/projects/dw.quantities/dw.quantities.csproj","src/projects/dw.quantities.standard/dw.quantities.standard.csproj","tests/projects/dw.quantities.tests/M1W01C03Tests.cs","tests/projects/dw.quantities.tests/M1W02C02Tests.cs","docs/distribution/electrochemical-unit-profile-source-qualified.json","docs/planning/evidence/M1-W02-C01-source-parity-qualified.json","docs/planning/evidence/M1-W01-C03-boundary-qualified.json","docs/planning/evidence/M0-W02-C01-owner-rights-attestation.json","docs/engineering/m12-quantities-compatibility-evidence-rs459.json",".aura/workflow/reports/RS633/attempt-001.json","docs/planning/decisions/m15-quantity-observation-protocol-rs634.md"];
string[] afterFiles=["docs/planning/decisions/math-2.0-independent-domain-replan-rs632.md","docs/planning/ValidateIndependentDomainReplan.cs","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities.standard/StandardUnitCatalog.cs","src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/PureUnitConverter.cs","tests/projects/dw.quantities.tests/ElectrochemicalUnitProfileTests.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","docs/planning/decisions/m15-quantity-model-question-rs633.md","src/projects/dw.quantities.standard/ExplicitProfileExpressionUnitResolver.cs","src/projects/dw.quantities.standard/StandardExpressionUnitResolver.cs","src/projects/dw.quantities.expression/ExpressionParser.cs","src/projects/dw.quantities/dw.quantities.csproj","src/projects/dw.quantities.standard/dw.quantities.standard.csproj","tests/projects/dw.quantities.tests/M1W01C03Tests.cs","tests/projects/dw.quantities.tests/M1W02C02Tests.cs","docs/distribution/electrochemical-unit-profile-source-qualified.json","docs/planning/evidence/M1-W02-C01-source-parity-qualified.json","docs/planning/evidence/M1-W01-C03-boundary-qualified.json","docs/planning/evidence/M0-W02-C01-owner-rights-attestation.json","docs/engineering/m12-quantities-compatibility-evidence-rs459.json",".aura/workflow/reports/RS633/attempt-001.json","docs/planning/decisions/m15-quantity-observation-protocol-rs634.md",".aura/workflow/reports/RS634/attempt-001.json","docs/planning/decisions/m15-catalog-observation-rs635.md","tests/projects/dw.quantities.tests/M15CatalogObservationTests.cs"];
string[] beforeCommands=["dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter FullyQualifiedName~ElectrochemicalUnitProfileTests -p:RestoreLockedMode=true -p:NuGetAudit=true"];
string[] afterCommands=["dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter FullyQualifiedName~ElectrochemicalUnitProfileTests -p:RestoreLockedMode=true -p:NuGetAudit=true","dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter FullyQualifiedName~M15CatalogObservationTests --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true"];
const string beforeReadiness="RS634 closes the Question using the delivered RS633 source pin and 12/12 focused baseline; Observation is ready for finite catalog, kind/transform and design comparison, not implementation.";
const string afterReadiness="RS635 activates Observation and targets actual catalogue roster, exact conversion-tuple overlap, profile ambiguity and the legacy dimension-only kind boundary. External authority, architecture decision and typed implementation remain pending.";
const string beforeRefinement="M15 starts with an inventory and contract question, not provider or implementation admission. Reuse ExactRational, Quantity, DimensionVector, UnitDefinition and TemperatureMeasurement, both standard catalogues, the existing explicit electrochemical profile and converter. Compare quantity kind versus dimension (energy/torque, Hz/Bq, angle/scalar), numeric representation, absolute versus interval temperature, affine/log policies and external catalog provenance. Independently define finite positive and negative oracle criteria and evaluate provider/code-generation alternatives before deciding. Preserve existing exact and approximate contracts, six electrochemical identities and historical catalogues. The existing filtered source test is a retained baseline for later observation, not an RS632 test result. Subsequent observation and decision leaves remain planned. No new project, API, package or Discovery admission. RS633 defines the bounded question and alternative comparison, with the exact source corpus and independent numerical and type-system criteria. Existing electrochemical focused source tests are replayed as a baseline only. Observation will compare actual catalogues and qualified external authorities and exercise kind/transform/precision gaps before the Decision leaf. RS634 pins the Observation protocol: inventory the three existing catalogues separately, compare exact definition identities and cross-profile collisions, demonstrate the dimensional/kind boundary and existing affine arithmetic, and evaluate bounded external/reference and type-system alternatives before an ADR. The 12/12 RS633 electrochemical source regression is retained evidence; it does not qualify new typed behavior.";
const string afterRefinement="M15 starts with an inventory and contract question, not provider or implementation admission. Reuse ExactRational, Quantity, DimensionVector, UnitDefinition and TemperatureMeasurement, both standard catalogues, the existing explicit electrochemical profile and converter. Compare quantity kind versus dimension (energy/torque, Hz/Bq, angle/scalar), numeric representation, absolute versus interval temperature, affine/log policies and external catalog provenance. Independently define finite positive and negative oracle criteria and evaluate provider/code-generation alternatives before deciding. Preserve existing exact and approximate contracts, six electrochemical identities and historical catalogues. The existing filtered source test is a retained baseline for later observation, not an RS632 test result. Subsequent observation and decision leaves remain planned. No new project, API, package or Discovery admission. RS633 defines the bounded question and alternative comparison, with the exact source corpus and independent numerical and type-system criteria. Existing electrochemical focused source tests are replayed as a baseline only. Observation will compare actual catalogues and qualified external authorities and exercise kind/transform/precision gaps before the Decision leaf. RS634 pins the Observation protocol: inventory the three existing catalogues separately, compare exact definition identities and cross-profile collisions, demonstrate the dimensional/kind boundary and existing affine arithmetic, and evaluate bounded external/reference and type-system alternatives before an ADR. The 12/12 RS633 electrochemical source regression is retained evidence; it does not qualify new typed behavior. RS635 adds a focused test-only catalogue observation using the existing source test project and exact definitions. It accounts for 78 expected declarations, 13 expected strict/inherited conversion-tuple pairs, separate profile identities and three explicit dimension-only observations; no semantic equivalence or production kind admission is inferred.";
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.316";
    if(!target&&(string?)root["plan_version"]!="0.1.315")throw new InvalidOperationException("RS635 version.");
    var chunk=Find(root,"chunks","M15-W01-C01");
    var task=Find(chunk,"tasks","M15-W01-C01-T1");
    var question=Find(task,"subtasks","M15-W01-C01-T1-A");
    var observation=Find(task,"subtasks","M15-W01-C01-T1-B");
    if((string?)chunk["status"]!="in_progress"||(string?)task["status"]!="in_progress"||(string?)question["status"]!="done"||
        (string?)observation["status"]!=(target?"in_progress":"ready")||Strings(observation,"evidence").Length!=0||
        !Strings(chunk,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
        !Strings(chunk,"commands").SequenceEqual(target?afterCommands:beforeCommands,StringComparer.Ordinal)||
        (string?)chunk["readiness"]!=(target?afterReadiness:beforeReadiness)||
        (string?)chunk["refinement"]!=(target?afterRefinement:beforeRefinement))
        throw new InvalidOperationException("RS635 canonical baseline or target mismatch.");
    if(!target)
    {
        observation["status"]="in_progress";
        chunk["files"]=p.Json.StringArray(afterFiles);chunk["commands"]=p.Json.StringArray(afterCommands);
        chunk["readiness"]=afterReadiness;chunk["refinement"]=afterRefinement;
        root["plan_version"]="0.1.316";
    }
});
p.ProjectPlan.TransitionNode("M15-W01-C01-T1-B","ready","in-progress");
p.ProjectPlan.RequireNodeState("M15-W01-C01-T1-B","in-progress");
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
