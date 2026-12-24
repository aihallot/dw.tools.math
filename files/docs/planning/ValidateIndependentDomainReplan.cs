#:property PublishAot=false
using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;

const string baseline="92a1cd3f6ad56449b1d55db4b2eb4e20c8cada3c";
const string decision="docs/planning/decisions/math-2.0-independent-domain-replan-rs632.md";
const string blocker="MATH-XR-009: qualified shared metadata-only method attribute facts and independent Math intake are outstanding. Resume at the existing C03 VERIFY leaf after delivery and source-delta review.";
static void Need(bool condition,string detail)
{
    if(!condition)throw new InvalidDataException("MATH-RS632: "+detail);
}
static string S(JsonNode node,string key)=>(string?)node[key]??throw new InvalidDataException("Missing "+key);
static IEnumerable<JsonNode> Children(JsonNode node,string key)=>node[key] is JsonArray list?list.Select(x=>x??throw new InvalidDataException("Null node")):Array.Empty<JsonNode>();
static string[] Strings(JsonNode node,string key)=>Children(node,key).Select(x=>x.GetValue<string>()).ToArray();
static JsonObject Read(string path)=>JsonNode.Parse(File.ReadAllText(path))!.AsObject();
static JsonObject Pinned(string commit,string path)
{
    using var process=new Process{StartInfo=new ProcessStartInfo
    {
        FileName="git",WorkingDirectory=Directory.GetCurrentDirectory(),UseShellExecute=false,
        RedirectStandardOutput=true,RedirectStandardError=true,StandardOutputEncoding=Encoding.UTF8
    }};
    process.StartInfo.ArgumentList.Add("show");process.StartInfo.ArgumentList.Add(commit+":"+path);
    Need(process.Start(),"pinned baseline read");
    var stdout=process.StandardOutput.ReadToEndAsync();var stderr=process.StandardError.ReadToEndAsync();
    if(!process.WaitForExit(30000)){process.Kill(entireProcessTree:true);throw new TimeoutException("Pinned baseline read timed out.");}
    Need(process.ExitCode==0,"pinned baseline unavailable: "+stderr.GetAwaiter().GetResult());
    return JsonNode.Parse(stdout.GetAwaiter().GetResult())!.AsObject();
}
static IEnumerable<JsonNode> Product(JsonNode root)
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
static IEnumerable<JsonNode> Native(JsonNode node)
{
    yield return node;
    foreach(var key in new[]{"workPackages","phases","tasks","subtasks"})
        foreach(var child in Children(node,key))
            foreach(var item in Native(child))yield return item;
}
static void Copy(JsonNode target,JsonNode observed,string field)=>target[field]=observed[field]?.DeepClone();
Need(args is ["--check"],"Expected --check.");
const string backlogPath="docs/planning/backlog.json";
const string planPath=".aura/workflow/plan/project.json";
var oldBacklog=Pinned(baseline,backlogPath);
var oldPlan=Pinned(baseline,planPath);
var backlog=Read(backlogPath);var plan=Read(planPath);
Need(S(oldBacklog,"plan_version")=="0.1.312"&&S(backlog,"plan_version")=="0.1.313","version");
var oldProduct=Product(oldBacklog).ToDictionary(x=>S(x,"id"),StringComparer.Ordinal);
var product=Product(backlog).ToDictionary(x=>S(x,"id"),StringComparer.Ordinal);
var oldNative=Children(oldPlan,"milestones").SelectMany(Native).ToDictionary(x=>S(x,"id"),StringComparer.Ordinal);
var native=Children(plan,"milestones").SelectMany(Native).ToDictionary(x=>S(x,"id"),StringComparer.Ordinal);
Need(oldProduct.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(product.Keys)&&oldNative.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(native.Keys),"stable hierarchy roster");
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

foreach(var edge in edges)
{
    Need(Strings(oldProduct[edge.Id],"depends_on").SequenceEqual(edge.Before,StringComparer.Ordinal)&&
        Strings(oldNative[edge.Id],"dependsOn").SequenceEqual(edge.Before,StringComparer.Ordinal),"pinned edge "+edge.Id);
    Need(Strings(product[edge.Id],"depends_on").SequenceEqual(edge.After,StringComparer.Ordinal)&&
        Strings(native[edge.Id],"dependsOn").SequenceEqual(edge.After,StringComparer.Ordinal),"target edge "+edge.Id);
    Copy(oldProduct[edge.Id],product[edge.Id],"depends_on");Copy(oldNative[edge.Id],native[edge.Id],"dependsOn");
}
foreach(var id in blocked)
{
    Need(S(oldProduct[id],"status")=="in_progress"&&S(oldNative[id],"state")=="in-progress"&&
        S(product[id],"status")=="blocked"&&S(native[id],"state")=="blocked"&&S(product[id],"blocker")==blocker,
        "blocked chain "+id);
    Copy(oldProduct[id],product[id],"status");Copy(oldProduct[id],product[id],"blocker");Copy(oldNative[id],native[id],"state");
}
foreach(var id in ready)
{
    Need(S(oldProduct[id],"status")=="planned"&&S(oldNative[id],"state")=="not-ready"&&
        S(product[id],"status")=="ready"&&S(native[id],"state")=="ready","ready chain "+id);
    Copy(oldProduct[id],product[id],"status");Copy(oldNative[id],native[id],"state");
}
Need(native.Values.Where(x=>S(x,"state")=="ready").Select(x=>S(x,"id")).ToHashSet(StringComparer.Ordinal).SetEquals(ready)&&
    native.Values.All(x=>S(x,"state")!="in-progress"),"single next ready hierarchy without an active cursor");
var c03=product["M13-W01-C03"];var c15=product["M15-W01-C01"];
Need(S(c03,"readiness")=="Blocked at VERIFY by MATH-XR-009; RS631 confirmed six proposals outside the existing loaded inspector signature boundary. No completion or new selection. Resume after qualified owner delivery and source-delta review."&&S(c03,"refinement")==S(oldProduct["M13-W01-C03"],"refinement")+" RS632 owner-approved suspension preserves RS619–RS631 bounded evidence and all accepted C03 requirements. Independent domain work can advance against M12; when resuming, requalify any source/assembly/public-API delta since the retained M13 snapshot, reconcile the new shared route and review explicit opt-in conflicts. Historical validators pinned to 0.1.312 and the prior active hierarchy are checkpoint checks, not current replan gates."&&
    Strings(c03,"files").SequenceEqual(Strings(oldProduct["M13-W01-C03"],"files").Append(decision),StringComparer.Ordinal),"C03 retained refinement");
foreach(var field in new[]{"readiness","refinement","files"})Copy(oldProduct["M13-W01-C03"],c03,field);
string[] expectedFiles=["docs/planning/decisions/math-2.0-independent-domain-replan-rs632.md","docs/planning/ValidateIndependentDomainReplan.cs","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities.standard/StandardUnitCatalog.cs","src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/PureUnitConverter.cs","tests/projects/dw.quantities.tests/ElectrochemicalUnitProfileTests.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj"];
string[] expectedCommands=["dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter FullyQualifiedName~ElectrochemicalUnitProfileTests -p:RestoreLockedMode=true -p:NuGetAudit=true"];
Need(S(c15,"readiness")=="Owner-approved RS632 opens the Question leaf only: inventory and compare existing exact/dynamic quantity semantics and catalogues before any new typed API."&&S(c15,"refinement")=="M15 starts with an inventory and contract question, not provider or implementation admission. Reuse ExactRational, Quantity, DimensionVector, UnitDefinition and TemperatureMeasurement, both standard catalogues, the existing explicit electrochemical profile and converter. Compare quantity kind versus dimension (energy/torque, Hz/Bq, angle/scalar), numeric representation, absolute versus interval temperature, affine/log policies and external catalog provenance. Independently define finite positive and negative oracle criteria and evaluate provider/code-generation alternatives before deciding. Preserve existing exact and approximate contracts, six electrochemical identities and historical catalogues. The existing filtered source test is a retained baseline for later observation, not an RS632 test result. Subsequent observation and decision leaves remain planned. No new project, API, package or Discovery admission."&&
    Strings(c15,"files").SequenceEqual(expectedFiles,StringComparer.Ordinal)&&expectedFiles.All(File.Exists)&&
    Strings(c15,"commands").SequenceEqual(expectedCommands,StringComparer.Ordinal),"M15 bounded question readiness");
foreach(var field in new[]{"readiness","refinement","files","commands"})Copy(oldProduct["M15-W01-C01"],c15,field);
oldBacklog["plan_version"]="0.1.313";
Need(JsonNode.DeepEquals(oldBacklog,backlog),"unexpected canonical change: requirements, evidence and all remaining metadata must stay unchanged");
Need(JsonNode.DeepEquals(oldPlan,plan),"unexpected native change: hierarchy, completed states and all other edges must stay unchanged");
Need(S(native["M12"],"state")=="done"&&S(native["M13-W01-C02"],"state")=="done"&&
    S(native["M13-W01-C03-T1-R"],"state")=="done"&&S(native["M13-W01-C03-T1-G"],"state")=="done"&&
    S(native["M13-W01-C04"],"state")=="not-ready"&&S(native["M13-W02-C05"],"state")=="not-ready","retained Discovery evidence boundary");
string[] gates=["M14-W02-C04","M15-W01-C04","M16-W02-C04","M17-W02-C03","M18-W01-C05","M19-W02-C03"];
Need(gates.All(id=>Strings(native[id],"dependsOn").Contains("M13-W02-C05",StringComparer.Ordinal)&&S(native[id],"state")=="not-ready"),"six final Discovery gates remain closed");
Need(Strings(native["M20"],"dependsOn").SequenceEqual(new[]{"M13","M14","M15","M16","M17","M18","M19"},StringComparer.Ordinal)&&
    S(native["M20"],"state")=="not-ready","integrated gate unchanged");
var visiting=new HashSet<string>(StringComparer.Ordinal);var done=new HashSet<string>(StringComparer.Ordinal);
void Visit(string id)
{
    if(done.Contains(id))return;
    Need(visiting.Add(id),"dependency cycle "+id);
    foreach(var dep in Strings(native[id],"dependsOn")){Need(native.ContainsKey(dep),"unknown dependency "+dep);Visit(dep);}
    visiting.Remove(id);done.Add(id);
}
foreach(var id in native.Keys)Visit(id);
var report=Read(".aura/workflow/reports/RS631/attempt-001.json");
Need(S(report,"outcome")=="succeeded"&&(int?)report["attempt"]==1&&(bool?)report["priorInvocationFailures"]?["firstPassSucceeded"]==true&&
    Children(report,"boundaryViolations").Count()==0,"RS631 receipt");
Console.WriteLine("MATH-RS632-REPLAN|dependencyNodes="+edges.Length+"|blockedNodes=5|readyNodes=5|domainGates=6|integratedGateUnchanged=true|allOtherPlanFactsUnchanged=true|historicalEvidencePreserved=true|next=M15-W01-C01-T1-A|PASS");
