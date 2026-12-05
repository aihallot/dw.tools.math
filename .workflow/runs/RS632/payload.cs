using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS631",1,"docs: qualify common inspector proposal boundary","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12","done");
p.ProjectPlan.RequireNodeState("M13-W01-C02","done");
p.ProjectPlan.RequireNodeState("M13-W01-C03-T1-R","done");
p.ProjectPlan.RequireNodeState("M13-W01-C03-T1-G","done");
p.ProjectPlan.RequireNodeState("M13-W01-C04","not-ready");
p.ProjectPlan.RequireNodeState("M20","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.312"),JsonValue.Create("0.1.313"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
var edges=new (string Id,string[] Before,string[] After)[]
{
    ("M14", ["M13"], ["M12"]),
    ("M15", ["M13"], ["M12"]),
    ("M16", ["M15"], ["M12"]),
    ("M17", ["M14","M13"], ["M12"]),
    ("M18", ["M12","M15","M17"], ["M12"]),
    ("M19", ["M18"], ["M12"]),
    ("M14-W02-C04", ["M14-W02-C03"], ["M14-W02-C03","M13-W02-C05"]),
    ("M15-W01-C04", ["M15-W01-C03"], ["M15-W01-C03","M13-W02-C05"]),
    ("M16-W01-C01", [], ["M15-W01-C03"]),
    ("M16-W02-C04", ["M16-W02-C03"], ["M16-W02-C03","M15-W01-C04","M13-W02-C05"]),
    ("M17-W02-C02", ["M17-W02-C01"], ["M17-W02-C01","M14-W02-C03"]),
    ("M17-W02-C03", ["M17-W02-C02"], ["M17-W02-C02","M14-W02-C04","M13-W02-C05"]),
    ("M18-W01-C01", [], ["M15-W01-C03","M17-W02-C02"]),
    ("M18-W01-C05", ["M18-W01-C04"], ["M18-W01-C04","M15-W01-C04","M17-W02-C03","M13-W02-C05"]),
    ("M19-W01-C01", [], ["M18-W01-C04"]),
    ("M19-W02-C03", ["M19-W02-C02"], ["M19-W02-C02","M18-W01-C05","M13-W02-C05"])
};
string[] blocked=["M13","M13-W01","M13-W01-C03","M13-W01-C03-T1","M13-W01-C03-T1-V"];
string[] ready=["M15","M15-W01","M15-W01-C01","M15-W01-C01-T1","M15-W01-C01-T1-A"];

const string blocker="MATH-XR-009: qualified shared metadata-only method attribute facts and independent Math intake are outstanding. Resume at the existing C03 VERIFY leaf after delivery and source-delta review.";
const string decision="docs/planning/decisions/math-2.0-independent-domain-replan-rs632.md";
const string c03Readiness="Blocked at VERIFY by MATH-XR-009; RS631 confirmed six proposals outside the existing loaded inspector signature boundary. No completion or new selection. Resume after qualified owner delivery and source-delta review.";
const string c03Suffix=" RS632 owner-approved suspension preserves RS619–RS631 bounded evidence and all accepted C03 requirements. Independent domain work can advance against M12; when resuming, requalify any source/assembly/public-API delta since the retained M13 snapshot, reconcile the new shared route and review explicit opt-in conflicts. Historical validators pinned to 0.1.312 and the prior active hierarchy are checkpoint checks, not current replan gates.";
const string m15Readiness="Owner-approved RS632 opens the Question leaf only: inventory and compare existing exact/dynamic quantity semantics and catalogues before any new typed API.";
const string m15Refinement="M15 starts with an inventory and contract question, not provider or implementation admission. Reuse ExactRational, Quantity, DimensionVector, UnitDefinition and TemperatureMeasurement, both standard catalogues, the existing explicit electrochemical profile and converter. Compare quantity kind versus dimension (energy/torque, Hz/Bq, angle/scalar), numeric representation, absolute versus interval temperature, affine/log policies and external catalog provenance. Independently define finite positive and negative oracle criteria and evaluate provider/code-generation alternatives before deciding. Preserve existing exact and approximate contracts, six electrochemical identities and historical catalogues. The existing filtered source test is a retained baseline for later observation, not an RS632 test result. Subsequent observation and decision leaves remain planned. No new project, API, package or Discovery admission.";
string[] sourceFiles=["docs/planning/decisions/math-2.0-independent-domain-replan-rs632.md","docs/planning/ValidateIndependentDomainReplan.cs","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities.standard/StandardUnitCatalog.cs","src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/PureUnitConverter.cs","tests/projects/dw.quantities.tests/ElectrochemicalUnitProfileTests.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj"];
string[] commands=["dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter FullyQualifiedName~ElectrochemicalUnitProfileTests -p:RestoreLockedMode=true -p:NuGetAudit=true"];
static string S(JsonNode node,string field)=>(string?)node[field]??throw new InvalidOperationException("Missing "+field);
static IEnumerable<JsonNode> Children(JsonNode node,string key)=>node[key] is JsonArray list?list.Select(x=>x??throw new InvalidOperationException("Null node")):Array.Empty<JsonNode>();
static IEnumerable<JsonNode> Walk(JsonNode node)
{
    yield return node;
    foreach(var key in new[]{"workPackages","phases","tasks","subtasks"})
        foreach(var child in Children(node,key))
            foreach(var item in Walk(child))yield return item;
}
static IEnumerable<JsonNode> ProductNodes(JsonNode root)
{
    foreach(var key in new[]{"releases","work_packages","chunks"})
        foreach(var item in Children(root,key))yield return item;
    foreach(var chunk in Children(root,"chunks"))
        foreach(var task in Children(chunk,"tasks"))
        {
            yield return task;
            foreach(var leaf in Children(task,"subtasks"))yield return leaf;
        }
}
static string[] Dependencies(JsonNode node,string key)=>Children(node,key).Select(x=>x.GetValue<string>()).ToArray();
void SetEdges(IEnumerable<JsonNode> items,string field)
{
    var index=items.ToDictionary(x=>S(x,"id"),StringComparer.Ordinal);
    foreach(var edge in edges)
    {
        var node=index[edge.Id];
        var actual=Dependencies(node,field);
        if(actual.SequenceEqual(edge.After,StringComparer.Ordinal))continue;
        if(!actual.SequenceEqual(edge.Before,StringComparer.Ordinal))throw new InvalidOperationException("Unexpected dependency state "+edge.Id);
        node[field]=p.Json.StringArray(edge.After);
    }
}
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/math-2.0/roadmap.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(decision));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateIndependentDomainReplan.cs"));
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=S(root,"plan_version")=="0.1.313";
    if(!target&&S(root,"plan_version")!="0.1.312")throw new InvalidOperationException("RS632 version.");
    var index=ProductNodes(root).ToDictionary(x=>S(x,"id"),StringComparer.Ordinal);
    foreach(var edge in edges)
        if(!Dependencies(index[edge.Id],"depends_on").SequenceEqual(target?edge.After:edge.Before,StringComparer.Ordinal))
            throw new InvalidOperationException("Canonical dependency state "+edge.Id);
    foreach(var id in blocked)
    {
        var node=index[id];
        if(S(node,"status")!=(target?"blocked":"in_progress")||
            (target?(string?)node["blocker"]!=blocker:node["blocker"] is not null))
            throw new InvalidOperationException("Canonical blocked state "+id);
        if(!target){node["status"]="blocked";node["blocker"]=blocker;}
    }
    foreach(var id in ready)
    {
        var node=index[id];
        if(S(node,"status")!=(target?"ready":"planned"))throw new InvalidOperationException("Canonical ready state "+id);
        if(!target)node["status"]="ready";
    }
    var c03=index["M13-W01-C03"];
    var c15=index["M15-W01-C01"];
    if(!target)
    {
        if(S(c03,"readiness")!="RED and bounded GREEN done; VERIFY in progress. RS618 reconciles the delivered RS617 transitions and targets independent current implementation, binary boundary, frozen historical authority and fixture-output verification. Common-attribute extraction and broader selection remain explicitly outside the qualified slice; final C03 disposition is pending."||S(c03,"refinement")!="Preserve the accepted C03 deliverable and acceptance. RS614–RS616 qualify the bounded non-packable Math tool and consumer: 31 core controls including physical link refusal, all 18 original legacy and nine additional independent RED cases, four historical-only identities, seven nonselected and three pending rows, 20 retained source assertions (14 known, four not applicable, two unresolved), seven parameter observations, one distinct Encode node/root drift, two optional parameters and ten additional provenance negatives. The latest three focused validations succeeded with unchanged original expectations and deterministic ordering. The bounded implementation consumes independently supplied exact declaration evidence, explicitly selected historical descriptors and source-backed facts; it is not an attribute scanner, an exhaustive normalized registry of all public Math methods, a shared protocol replacement or a new scientific truth/permission authority. Do not equate complete synthetic internal descriptors with admitted capabilities. Common-attribute integration and additional capability declarations remain deferred pending qualified shared contracts and explicit selection, not silently claimed as delivered. VERIFY must independently recheck the actual tool and consumer, exact retained receipt lineage, source and binary/project identity boundaries, immutable historical Discovery contract, all original positive/negative controls and provenance/non-escalation. Preserve every C02 unsupported witness, four historical-only IDs, zero BrokerReady, no production dependency, new public API, typed DTO/schema, runtime binding, arbitrary invocation, package publication or sibling mutation. C04 owns independent typed schema/binding. Any unsupported acceptance item must be explicitly classified before C03 closure. RS618 verifies the exact current tool and consumer source roster, unchanged production/test-project source and configuration since RS609, immutable RS617 closure and RS616 actual focused outputs. Independently rebuild the non-packable tool and consumer twice locally, inspect only the resulting tool assembly's public-type boundary and declared dependency references using BCL metadata primitives (no general inventory parser or provider execution), execute the three existing suites directly from the fresh consumer outputs, and compare complete case marker sequences with the pinned RS616 evidence. No new registry implementation, attributes, semantic admission, generated schema or runtime binding. VERIFY must explicitly classify the remaining common-attribute integration and broader coverage gap before C03 completion; do not silently lower the accepted deliverable."||
            Dependencies(c03,"files").Contains(decision,StringComparer.Ordinal)||
            Dependencies(c15,"files").Length!=0||Dependencies(c15,"commands").Length!=0||c15["refinement"] is not null)
            throw new InvalidOperationException("Canonical refinement baseline.");
        c03["readiness"]=c03Readiness;
        c03["refinement"]=S(c03,"refinement")+c03Suffix;
        c03["files"]=p.Json.StringArray(Dependencies(c03,"files").Append(decision).ToArray());
        c15["readiness"]=m15Readiness;c15["refinement"]=m15Refinement;
        c15["files"]=p.Json.StringArray(sourceFiles);c15["commands"]=p.Json.StringArray(commands);
        SetEdges(ProductNodes(root),"depends_on");
        root["plan_version"]="0.1.313";
    }
    else if(S(c03,"readiness")!=c03Readiness||S(c03,"refinement")!="Preserve the accepted C03 deliverable and acceptance. RS614–RS616 qualify the bounded non-packable Math tool and consumer: 31 core controls including physical link refusal, all 18 original legacy and nine additional independent RED cases, four historical-only identities, seven nonselected and three pending rows, 20 retained source assertions (14 known, four not applicable, two unresolved), seven parameter observations, one distinct Encode node/root drift, two optional parameters and ten additional provenance negatives. The latest three focused validations succeeded with unchanged original expectations and deterministic ordering. The bounded implementation consumes independently supplied exact declaration evidence, explicitly selected historical descriptors and source-backed facts; it is not an attribute scanner, an exhaustive normalized registry of all public Math methods, a shared protocol replacement or a new scientific truth/permission authority. Do not equate complete synthetic internal descriptors with admitted capabilities. Common-attribute integration and additional capability declarations remain deferred pending qualified shared contracts and explicit selection, not silently claimed as delivered. VERIFY must independently recheck the actual tool and consumer, exact retained receipt lineage, source and binary/project identity boundaries, immutable historical Discovery contract, all original positive/negative controls and provenance/non-escalation. Preserve every C02 unsupported witness, four historical-only IDs, zero BrokerReady, no production dependency, new public API, typed DTO/schema, runtime binding, arbitrary invocation, package publication or sibling mutation. C04 owns independent typed schema/binding. Any unsupported acceptance item must be explicitly classified before C03 closure. RS618 verifies the exact current tool and consumer source roster, unchanged production/test-project source and configuration since RS609, immutable RS617 closure and RS616 actual focused outputs. Independently rebuild the non-packable tool and consumer twice locally, inspect only the resulting tool assembly's public-type boundary and declared dependency references using BCL metadata primitives (no general inventory parser or provider execution), execute the three existing suites directly from the fresh consumer outputs, and compare complete case marker sequences with the pinned RS616 evidence. No new registry implementation, attributes, semantic admission, generated schema or runtime binding. VERIFY must explicitly classify the remaining common-attribute integration and broader coverage gap before C03 completion; do not silently lower the accepted deliverable. RS632 owner-approved suspension preserves RS619–RS631 bounded evidence and all accepted C03 requirements. Independent domain work can advance against M12; when resuming, requalify any source/assembly/public-API delta since the retained M13 snapshot, reconcile the new shared route and review explicit opt-in conflicts. Historical validators pinned to 0.1.312 and the prior active hierarchy are checkpoint checks, not current replan gates."||
        Dependencies(c03,"files").Count(x=>x==decision)!=1||
        S(c15,"readiness")!=m15Readiness||S(c15,"refinement")!=m15Refinement||
        !Dependencies(c15,"files").SequenceEqual(sourceFiles,StringComparer.Ordinal)||
        !Dependencies(c15,"commands").SequenceEqual(commands,StringComparer.Ordinal))
        throw new InvalidOperationException("Canonical target refinement.");
});
p.Json.EditObject(".aura/workflow/plan/project.json",root=>
    SetEdges(Children(root,"milestones").SelectMany(Walk),"dependsOn"));
foreach(var id in blocked.Reverse())p.ProjectPlan.TransitionNode(id,"in-progress","blocked");
foreach(var id in ready)p.ProjectPlan.TransitionNode(id,"not-ready","ready");
foreach(var id in blocked)p.ProjectPlan.RequireNodeState(id,"blocked");
foreach(var id in ready)p.ProjectPlan.RequireNodeState(id,"ready");
using(var renderer=new Process{StartInfo=new ProcessStartInfo
{
    FileName="dotnet",WorkingDirectory=p.RepositoryRoot,UseShellExecute=false,
    RedirectStandardOutput=true,RedirectStandardError=true
}})
{
    foreach(var arg in new[]{"run","--file","docs/planning/ValidatePlan.cs","--","--write"})renderer.StartInfo.ArgumentList.Add(arg);
    if(!renderer.Start())throw new InvalidOperationException("Renderer unavailable.");
    var stdout=renderer.StandardOutput.ReadToEndAsync();
    var stderr=renderer.StandardError.ReadToEndAsync();
    if(!renderer.WaitForExit(240000)){renderer.Kill(entireProcessTree:true);throw new TimeoutException("Renderer timed out.");}
    var output=stdout.GetAwaiter().GetResult()+"\n"+stderr.GetAwaiter().GetResult();
    Console.WriteLine(output);
    if(renderer.ExitCode!=0)throw new InvalidOperationException("Renderer failed: "+output);
}
return p.Complete();
