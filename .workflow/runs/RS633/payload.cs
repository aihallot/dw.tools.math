using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS632",1,"plan: separate domain development from Discovery and ready M15","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12","done");
p.ProjectPlan.RequireNodeState("M13","blocked");
p.ProjectPlan.RequireNodeState("M13-W01-C03-T1-V","blocked");
p.ProjectPlan.RequireNodeState("M13-W02-C05","not-ready");
p.ProjectPlan.RequireNodeState("M15-W01-C01-T1-B","not-ready");
p.ProjectPlan.RequireNodeState("M15-W01-C01-T1-C","not-ready");
p.ProjectPlan.RequireNodeState("M15-W01-C04","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.313"),JsonValue.Create("0.1.314"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m15-quantity-model-question-rs633.md"));
string[] ids=["M15","M15-W01","M15-W01-C01","M15-W01-C01-T1","M15-W01-C01-T1-A"];
string[] oldFiles=["docs/planning/decisions/math-2.0-independent-domain-replan-rs632.md","docs/planning/ValidateIndependentDomainReplan.cs","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities.standard/StandardUnitCatalog.cs","src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/PureUnitConverter.cs","tests/projects/dw.quantities.tests/ElectrochemicalUnitProfileTests.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj"];
string[] newFiles=["docs/planning/decisions/math-2.0-independent-domain-replan-rs632.md","docs/planning/ValidateIndependentDomainReplan.cs","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities.standard/StandardUnitCatalog.cs","src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/PureUnitConverter.cs","tests/projects/dw.quantities.tests/ElectrochemicalUnitProfileTests.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","docs/planning/decisions/m15-quantity-model-question-rs633.md","src/projects/dw.quantities.standard/ExplicitProfileExpressionUnitResolver.cs","src/projects/dw.quantities.standard/StandardExpressionUnitResolver.cs","src/projects/dw.quantities.expression/ExpressionParser.cs","src/projects/dw.quantities/dw.quantities.csproj","src/projects/dw.quantities.standard/dw.quantities.standard.csproj","tests/projects/dw.quantities.tests/M1W01C03Tests.cs","tests/projects/dw.quantities.tests/M1W02C02Tests.cs","docs/distribution/electrochemical-unit-profile-source-qualified.json","docs/planning/evidence/M1-W02-C01-source-parity-qualified.json","docs/planning/evidence/M1-W01-C03-boundary-qualified.json","docs/planning/evidence/M0-W02-C01-owner-rights-attestation.json","docs/engineering/m12-quantities-compatibility-evidence-rs459.json"];
const string oldReadiness="Owner-approved RS632 opens the Question leaf only: inventory and compare existing exact/dynamic quantity semantics and catalogues before any new typed API.";
const string newReadiness="RS633 activates only M15-W01-C01-T1-A (Question) and pins the existing source, historical evidence and finite decision criteria. No architecture/provider or new API is admitted.";
const string oldRefinement="M15 starts with an inventory and contract question, not provider or implementation admission. Reuse ExactRational, Quantity, DimensionVector, UnitDefinition and TemperatureMeasurement, both standard catalogues, the existing explicit electrochemical profile and converter. Compare quantity kind versus dimension (energy/torque, Hz/Bq, angle/scalar), numeric representation, absolute versus interval temperature, affine/log policies and external catalog provenance. Independently define finite positive and negative oracle criteria and evaluate provider/code-generation alternatives before deciding. Preserve existing exact and approximate contracts, six electrochemical identities and historical catalogues. The existing filtered source test is a retained baseline for later observation, not an RS632 test result. Subsequent observation and decision leaves remain planned. No new project, API, package or Discovery admission.";
const string newRefinement="M15 starts with an inventory and contract question, not provider or implementation admission. Reuse ExactRational, Quantity, DimensionVector, UnitDefinition and TemperatureMeasurement, both standard catalogues, the existing explicit electrochemical profile and converter. Compare quantity kind versus dimension (energy/torque, Hz/Bq, angle/scalar), numeric representation, absolute versus interval temperature, affine/log policies and external catalog provenance. Independently define finite positive and negative oracle criteria and evaluate provider/code-generation alternatives before deciding. Preserve existing exact and approximate contracts, six electrochemical identities and historical catalogues. The existing filtered source test is a retained baseline for later observation, not an RS632 test result. Subsequent observation and decision leaves remain planned. No new project, API, package or Discovery admission. RS633 defines the bounded question and alternative comparison, with the exact source corpus and independent numerical and type-system criteria. Existing electrochemical focused source tests are replayed as a baseline only. Observation will compare actual catalogues and qualified external authorities and exercise kind/transform/precision gaps before the Decision leaf.";
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.314";
    if(!target&&(string?)root["plan_version"]!="0.1.313")throw new InvalidOperationException("RS633 plan version.");
    var release=Find(root,"releases",ids[0]);
    var workPackage=Find(root,"work_packages",ids[1]);
    var chunk=Find(root,"chunks",ids[2]);
    var task=Find(chunk,"tasks",ids[3]);
    var question=Find(task,"subtasks",ids[4]);
    foreach(var node in new[]{release,workPackage,chunk,task,question})
    {
        if((string?)node["status"]!=(target?"in_progress":"ready")||node["evidence"]!.AsArray().Count!=0)
            throw new InvalidOperationException("RS633 canonical activation state "+(string?)node["id"]);
        if(!target)node["status"]="in_progress";
    }
    if((string?)chunk["readiness"]!=(target?newReadiness:oldReadiness)||
        (string?)chunk["refinement"]!=(target?newRefinement:oldRefinement)||
        !Strings(chunk,"files").SequenceEqual(target?newFiles:oldFiles,StringComparer.Ordinal))
        throw new InvalidOperationException("RS633 canonical refinement.");
    if(!target)
    {
        chunk["readiness"]=newReadiness;chunk["refinement"]=newRefinement;
        chunk["files"]=p.Json.StringArray(newFiles);
        root["plan_version"]="0.1.314";
    }
});
foreach(var id in ids)p.ProjectPlan.TransitionNode(id,"ready","in-progress");
foreach(var id in ids)p.ProjectPlan.RequireNodeState(id,"in-progress");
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
