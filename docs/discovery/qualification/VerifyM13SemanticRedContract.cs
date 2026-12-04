#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;

const string Baseline = "0edaf1217130daefc2ee3635ab25f57bdf3a4efa";
const string Contract = "docs/discovery/qualification/m13-semantic-registry-red-contract-rs612.json";
const string Fixture = "docs/discovery/qualification/m13-semantic-registry-red-fixtures-rs611.json";
const string Bindings = "docs/discovery/qualification/m8-selected-clr-bindings.json";
const string Candidates = "docs/discovery/agent-surface-candidates.json";
const string Manifest = "docs/discovery/qualification/m8-discovery-manifest.json";
const string Prior = ".aura/workflow/reports/RS611/attempt-001.json";
const string PriorRequest = ".workflow/runs/RS611/preparation-request.json";
const string PriorProof = ".workflow/runs/RS611/preparation-proof.json";
const string Technical = ".aura/workflow/reports/RS608/attempt-001.json";
const string Neutral = "docs/discovery/qualification/RS133-neutral-candidate-qualified.json";
static void Need(bool condition, string message)
{
    if (!condition) throw new InvalidDataException("MATH-RS612: " + message);
}
static JsonObject Read(string path) => JsonNode.Parse(File.ReadAllText(path))!.AsObject();
static string S(JsonNode node, string key) => node[key]?.GetValue<string>() ?? throw new InvalidDataException("Missing " + key);
static JsonNode[] Rows(JsonNode node, string key) => node[key]!.AsArray().Select(x => x!).ToArray();
static string[] Strings(JsonNode node, string key) => Rows(node, key).Select(x => x.GetValue<string>()).ToArray();
static string[] Lines(JsonNode validation) => S(validation, "StandardOutput").Split('\n').Select(x => x.TrimEnd('\r')).ToArray();
static string Norm(string text) => text.Replace("\r\n", "\n", StringComparison.Ordinal);
static string Git(string root, params string[] args)
{
    using var p = new Process { StartInfo = new ProcessStartInfo
    {
        FileName = "git", WorkingDirectory = root, UseShellExecute = false, RedirectStandardOutput = true,
        RedirectStandardError = true, StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8
    }};
    foreach (var arg in args) p.StartInfo.ArgumentList.Add(arg);
    Need(p.Start(), "Git process unavailable.");
    var stdout = p.StandardOutput.ReadToEndAsync(); var stderr = p.StandardError.ReadToEndAsync();
    if (!p.WaitForExit(30000)) { p.Kill(entireProcessTree: true); throw new TimeoutException("Pinned Git read."); }
    Need(p.ExitCode == 0, "Pinned Git object unavailable: " + stderr.GetAwaiter().GetResult());
    return stdout.GetAwaiter().GetResult();
}
Need(args is ["--check"] or ["--verify"], "Expected --check or --verify.");
var root = Directory.GetCurrentDirectory();
foreach (var path in new[]{"docs/discovery/qualification/m13-semantic-registry-red-fixtures-rs611.json","docs/discovery/qualification/m8-selected-clr-bindings.json","docs/discovery/agent-surface-candidates.json","docs/discovery/qualification/m8-discovery-manifest.json",".aura/workflow/reports/RS611/attempt-001.json",".aura/workflow/reports/RS608/attempt-001.json","docs/discovery/qualification/RS133-neutral-candidate-qualified.json",".workflow/runs/RS611/preparation-request.json",".workflow/runs/RS611/preparation-proof.json","docs/discovery/qualification/ObserveM13SemanticRegistryRed.cs","docs/discovery/qualification/GenerateM8DiscoveryManifest.cs","docs/discovery/qualification/m13-discovery-authority-observation-rs586.json","docs/engineering/m13-metadata-green-qualified-rs607.json","src/projects/dw.tools.math.composition/ExactQuantityPipeline.cs","src/projects/dw.tools.math.composition/ExactReplayContracts.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs","src/projects/dw.tools.math.ir/IrCanonicalHashes.cs","src/projects/dw.tools.math.composition/MathCapabilityCatalog.cs","src/projects/dw.tools.math.composition/OperationContracts.cs"})
    Need(Norm(Git(root, "show", Baseline + ":" + path)) == Norm(File.ReadAllText(path)), "Pinned authority drift: " + path);
var contract = Read(Contract);
Need((int?)contract["schemaVersion"] == 1 && S(contract, "kind") == "math-semantic-registry-red-contract" &&
    S(contract, "sourceCommit") == Baseline && S(contract, "status") == "independent-red-expectations-not-implementation",
    "Contract identity.");
Need(Strings(contract["representation"]!, "factStates").SequenceEqual(new[]{"known","not-applicable","unresolved"}, StringComparer.Ordinal) &&
    Strings(contract["representation"]!, "dispositions").SequenceEqual(new[]{"historical-only","explicit-candidate","documented-only","excluded","pending"}, StringComparer.Ordinal),
    "Fact and disposition vocabulary.");
var limits = contract["limits"]!;
Need(new[]{"registryImplemented","normalizedAdmission","semanticUseAuthorized","runtimeAdmission","publication"}.All(x => (bool?)limits[x] == false) &&
    (int?)limits["brokerReady"] == 0, "No admission.");
var prior = Read(Prior);
Need(S(prior,"runId") == "RS611" && S(prior,"outcome") == "succeeded" && (int?)prior["attempt"] == 1 &&
    S(prior["executor"]!, "toolVersion") == "0.1.82" && (int?)prior["priorInvocationFailures"]!["count"] == 0 &&
    (bool?)prior["priorInvocationFailures"]!["firstPassSucceeded"] == true &&
    Rows(prior,"boundaryViolations").Length == 0 && Rows(prior["progress"]!,"transitions").Length == 0, "Exact RED observation receipt.");
var declaration = Rows(Read(PriorRequest),"validations").Select(x => new JsonObject
{
    ["id"] = x["id"]!.DeepClone(), ["classification"] = x["classification"]!.DeepClone(), ["packs"] = x["packs"]!.DeepClone()
}).ToArray();
var structural = declaration.Where(x => S(x,"classification") == "structural").ToArray();
var rehearsed = Rows(prior["preparationValidationEvidence"]!,"validations");
var observed = Rows(prior["contribution"]!["observed"]!,"validations");
var proof = Read(PriorProof);
Need(declaration.Length == 5 && structural.Length == 4 && rehearsed.Length == 4 && observed.Length == 5 &&
    rehearsed.Zip(structural).All(x => JsonNode.DeepEquals(x.First,x.Second)) &&
    observed.Zip(declaration).All(x => JsonNode.DeepEquals(x.First,x.Second)) &&
    (bool?)proof["payloadCompiled"] == true && (int?)proof["rehearsedValidationCount"] == 4, "Exact structural evidence.");
var results = Rows(prior,"validations");
Need(results.Length == 1 && S(results[0],"Id") == "math-rs611-legacy-descriptor-observation" && (int?)results[0]["ExitCode"] == 0, "Exact focused evidence.");
var lines = Lines(results[0]);
var caseLines = lines.Where(x => x.StartsWith("MATH-RS611-DESCRIPTOR-CASE|", StringComparison.Ordinal)).ToArray();
Need(lines.Count(x => x == "MATH-RS611-RED-OBSERVATION|cases=18|legacyAccepted=10|legacyRejected=8|acceptedGaps=9|historicalBindings=4|brokerReady=0|registryImplemented=false|semanticUseAuthorized=false|runtimeAdmission=false|publication=false|PASS") == 1, "RS611 summary.");
var fixtures = Rows(Read(Fixture),"cases");
var cases = Rows(contract,"legacyCases");
Need(cases.Length == 18 && fixtures.Length == 18 && caseLines.Length == 18 &&
    cases.Select(x => S(x,"id")).Distinct(StringComparer.Ordinal).Count() == 18 &&
    cases.Count(x => (bool?)x["observedGap"] == true) == 9 &&
    cases.Count(x => (bool?)x["expectedLegacyAccept"] == true) == 10, "RED case roster.");
for (var i = 0; i < cases.Length; i++)
{
    var c = cases[i]; var f = fixtures[i]; var id = S(c,"id");
    Need(id == S(f,"id") && (bool?)c["expectedLegacyAccept"] == (bool?)f["legacyAccept"] &&
        (bool?)c["observedGap"] == (bool?)f["gap"] && S(c,"expectedRegistryDisposition") == S(f,"registryExpected") &&
        S(c,"receiptLine") == caseLines[i] && caseLines[i].StartsWith("MATH-RS611-DESCRIPTOR-CASE|id=" + id + "|",StringComparison.Ordinal) &&
        caseLines[i].EndsWith("|PASS",StringComparison.Ordinal), "Exact observed case " + id);
    Need(S(c,"owner") is "math" or "shared-identity" or "shared-metadata" or "host", "Owner disposition " + id);
    Need(!string.IsNullOrWhiteSpace(S(c,"reason")), "Reason " + id);
}

var historical = Rows(contract,"historical");
var bindings = Rows(Read(Bindings),"bindings");
var candidateDoc = Read(Candidates);
var selected = Rows(candidateDoc,"proposed_agent_callable_seed");
var manifest = Read(Manifest);
var caps = Rows(manifest,"capabilities");
Need(historical.Length == 4 && bindings.Length == 4 && selected.Length == 4 && caps.Length == 4 &&
    historical.Select(x => S(x,"id")).Distinct(StringComparer.Ordinal).Count() == 4 &&
    Rows(manifest,"brokerCandidateIds").Length == 0, "Historical roster.");
var technical = Read(Technical);
Need(S(technical,"outcome") == "succeeded" && (int?)technical["attempt"] == 1 && Rows(technical,"boundaryViolations").Length == 0,"Technical receipt.");
var technicalResult = Rows(technical,"validations").Single(x => S(x,"Id") == "math-rs608-selected-binding-impact");
Need((int?)technicalResult["ExitCode"] == 0, "Technical result.");
const string rowPrefix = "MATH-RS599-BINDING|";
var technicalLines = Lines(technicalResult);
var technicalRows = technicalLines.Where(x => x.StartsWith(rowPrefix,StringComparison.Ordinal))
    .Select(x => JsonNode.Parse(x[rowPrefix.Length..])!).ToArray();
Need(technicalRows.Length == 8 && technicalLines.Count(x => x.StartsWith("MATH-RS599-SELECTED-IMPACT|capabilities=4|policies=2|bindings=8|nameDrifts=2|wrongShape=refused|duplicate=refused|directGapWitnesses=0|immediateDtoRootGapWitnesses=18|",StringComparison.Ordinal) &&
    x.EndsWith("|transitiveDtoGraphQualified=false|runtimeBindingQualified=false|completeInventory=false|publication=false|PASS",StringComparison.Ordinal)) == 1, "Bounded technical evidence.");
foreach (var h in historical)
{
    var id = S(h,"id");
    var b = bindings.Single(x => S(x,"capabilityId") == id);
    var c = selected.Single(x => S(x,"capabilityId") == id);
    var m = caps.Single(x => S(x,"capabilityId") == id);
    Need(S(h,"disposition") == "historical-only" && (bool?)h["normalizedAdmission"] == false && (bool?)h["runtimeAdmission"] == false &&
        S(m["execution"]!,"authorization") == "runtime-only", "Historical-only " + id);
    foreach(var key in new[]{"assembly","type","member","canonicalSignature","source"})
        Need(S(h,key) == S(b,key), "Historical field " + id + "/" + key);
    Need(S(h,"legacyFingerprint") == S(b,"fingerprint") &&
        S(h,"legacyFingerprint") == Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(S(h,"canonicalSignature")))) &&
        JsonNode.DeepEquals(h["parameterTypes"],c["parameterTypes"]) && S(h,"resultType") == S(c,"resultType") &&
        S(h,"contractVersion") == S(m,"contractVersion") && JsonNode.DeepEquals(h["evidence"],m["provenance"]!["evidence"]) &&
        S(h,"example") == S(m["example"]!,"file"), "Historical descriptor match " + id);
    var ts = technicalRows.Where(x => S(x,"capabilityId") == id).ToArray();
    Need(ts.Length == 2 && ts.Select(x=>S(x,"policy")).ToHashSet(StringComparer.Ordinal).SetEquals(new[]{"PublicOnly","PublicAndProtected"}), "Visibility roster " + id);
    foreach(var t in ts)
    {
        Need(S(t,"canonicalKey") == S(h,"canonicalKey") && S(t,"legacyFingerprint") == S(h,"legacyFingerprint") &&
            S(t,"signatureHex") == S(h,"signatureHex") && (int?)t["directGapCount"] == 0 &&
            (bool?)t["transitiveDtoGraphQualified"] == false && (bool?)t["runtimeBindingQualified"] == false,
            "Distinct technical evidence " + id);
        var names = Rows(h,"parameterNames"); var parameters = Rows(t,"parameterFacts");
        Need(names.Length == parameters.Length && names.Length == Rows(h,"parameterTypes").Length, "Parameter cardinality " + id);
        for(var i=0;i<names.Length;i++)
            Need(S(names[i],"descriptor") == S(parameters[i],"descriptorName") && S(names[i],"declared") == S(parameters[i],"declaredName") &&
                (bool?)names[i]["drift"] == (bool?)parameters[i]["nameDrift"] && (bool?)names[i]["optional"] == (bool?)parameters[i]["optional"] &&
                JsonNode.DeepEquals(names[i]["descriptorDefault"],parameters[i]["descriptorDefault"]), "Parameter facts " + id);
    }
    foreach(var path in Strings(h,"evidence").Append(S(h,"example")).Append(S(h,"source")))
        Need(!Path.IsPathRooted(path) && !path.Split('/').Contains("..") && File.Exists(path) &&
            Norm(Git(root,"show",Baseline+":"+path)) == Norm(File.ReadAllText(path)), "Retained reference " + path);
    var facts = h["semanticFacts"]!;
    Need(new[]{"model","unit","domain"}.All(x => !string.IsNullOrWhiteSpace(S(facts,x))), "Explicit semantic scope " + id);
    var assertions = Rows(facts,"assertions");
    Need(assertions.Length >= 4 && assertions.Select(x => S(x,"name")).Distinct(StringComparer.Ordinal).Count() == assertions.Length, "Semantic facts " + id);
    var source = File.ReadAllText(S(h,"source"));
    foreach(var a in assertions)
    {
        var state = S(a,"state"); var markers = Strings(a,"markers");
        if(state == "known")
            Need(a["value"] is JsonValue && !string.IsNullOrWhiteSpace(S(a,"value")) && markers.Length > 0 &&
                markers.All(marker => source.Contains(marker,StringComparison.Ordinal)), "Source-backed fact " + id + "/" + S(a,"name"));
        else Need((state is "not-applicable" or "unresolved") && a.AsObject().ContainsKey("value") && a["value"] is null &&
            markers.Length == 0, "No invented fact " + id + "/" + S(a,"name"));
    }
    Need(assertions.Count(x => S(x,"name") == "fixed-unit" && S(x,"state") == "not-applicable") == 1,"No fixed output unit " + id);
}
Need(historical.Sum(x => Rows(x,"parameterNames").Count(y => (bool?)y["drift"] == true)) == 1 &&
    Rows(historical.Single(x=>S(x,"id")=="math.ir.canonical.encode"),"parameterNames").Single()["declared"]!.GetValue<string>() == "root",
    "Preserved Encode node/root drift.");

var notSelected = Rows(contract,"notSelected"); var seedNotSelected = Rows(candidateDoc,"not_selected");
Need(notSelected.Length == 7 && seedNotSelected.Length == 7 && notSelected.Select(x=>S(x,"member")).Distinct(StringComparer.Ordinal).Count()==7 &&
    notSelected.Any(x => S(x,"fixtureDisposition") == "documented-only") && notSelected.Any(x => S(x,"fixtureDisposition") == "excluded"), "Nonselected disposition roster.");
foreach(var n in notSelected)
{
    var seed = seedNotSelected.Single(x=>S(x,"member")==S(n,"member"));
    Need(S(n,"seedReason")==S(seed,"reason") && (S(n,"fixtureDisposition") is "documented-only" or "excluded") &&
        n.AsObject().ContainsKey("capabilityId") && n["capabilityId"] is null && (bool?)n["exposed"] == false, "Nonselected fixture.");
}
var pending = Rows(contract,"pending"); var seedPending = Rows(candidateDoc,"deferred_agent_operations");
Need(pending.Length==3 && seedPending.Length==3 && pending.Select(x=>S(x,"id")).Distinct(StringComparer.Ordinal).Count()==3, "Pending roster.");
foreach(var n in pending)
{
    var seed=seedPending.Single(x=>S(x,"capabilityId")==S(n,"id"));
    Need(S(n,"seedReason")==S(seed,"reason") && S(n,"fixtureDisposition")=="pending" && (bool?)n["exposed"]==false &&
        historical.All(x=>S(x,"id")!=S(n,"id")), "Pending fixture.");
}
var additional = Rows(contract,"additionalCases");
var exactIds = new[]{"exact-overload-selection","ambiguous-overload-name-only","wrong-overload-parameter-list","documented-only-helper","excluded-helper","pending-operation","public-unselected-declaration","resource-traversal","unresolved-unit-domain"};
Need(additional.Select(x=>S(x,"id")).SequenceEqual(exactIds,StringComparer.Ordinal), "Additional independent fixture roster.");
var first = historical.Single(x=>S(x,"id")=="math.quantity.exact-pipeline.evaluate");
var exact = additional[0]["input"]!;
var ambiguous = additional[1]["input"]!;
var wrong = additional[2]["input"]!;
Need(S(exact,"selection")=="exact-declaration" && S(exact,"canonicalKey")==S(first,"canonicalKey") &&
    JsonNode.DeepEquals(exact["parameterTypes"],first["parameterTypes"]) && S(additional[0],"expected")=="historical-only" &&
    S(ambiguous,"selection")=="name-only" && S(ambiguous,"member")==S(first,"member") && ambiguous["canonicalKey"] is null &&
    S(additional[1],"expected")=="refuse" && S(wrong,"canonicalKey")==S(first,"canonicalKey") &&
    Strings(wrong,"parameterTypes").SequenceEqual(Strings(first,"parameterTypes").Append("System.Threading.CancellationToken"),StringComparer.Ordinal) &&
    S(additional[2],"expected")=="refuse","Exact, ambiguous and contradictory overload fixtures.");
var legacyNeutral=Read(Neutral);
Need(Rows(legacyNeutral,"neutral_refusals").Count(x=>S(x,"id")==S(first,"id")&&S(x,"reason")=="sidecar-method-unresolved")==1 &&
    (bool?)legacyNeutral["neutral_migration_qualified"]==false,"Retained neutral overload refusal.");
var pipelineSource=File.ReadAllText("src/projects/dw.tools.math.composition/ExactQuantityPipeline.cs");
Need(new[]{"public ExactPipelineResult Evaluate()","public ExactPipelineResult Evaluate(CancellationToken cancellationToken)","public static ExactPipelineResult Evaluate(IEnumerable<ExactPipelineStep> steps)","public static ExactPipelineResult Evaluate(IEnumerable<ExactPipelineStep> steps,"}.All(marker=>pipelineSource.Contains(marker,StringComparison.Ordinal)),"Current overload declarations.");
Need(additional.Skip(3).Take(4).All(x=>S(x,"expected")=="retain-unexposed") &&
    S(additional[7],"expected")=="refuse" && S(additional[8],"expected")=="unresolved","Independent non-admission expectations.");
var frontier=Read("docs/engineering/m13-metadata-green-qualified-rs607.json")["limits"]!;
Need((int?)frontier["gapWitnesses"]==2332 && (int?)frontier["brokerReady"]==0 &&
    new[]{"completeInventory","semanticUseAuthorized","runtimeAdmission","downstreamDiscoveryAdmitted","publication"}.All(x=>(bool?)frontier[x]==false),"C02 restrictions.");
if(args[0]=="--verify")
{
    foreach(var h in historical)
        Console.WriteLine("MATH-RS612-HISTORICAL|id="+S(h,"id")+"|canonicalKey="+S(h,"canonicalKey")+"|legacyFingerprint="+S(h,"legacyFingerprint")+"|model="+S(h["semanticFacts"]!,"model")+"|disposition=historical-only|PASS");
    foreach(var c in cases)
        Console.WriteLine("MATH-RS612-GAP|id="+S(c,"id")+"|owner="+S(c,"owner")+"|expected="+S(c,"expectedRegistryDisposition")+"|reason="+S(c,"reason")+"|PASS");
    foreach(var c in additional)
        Console.WriteLine("MATH-RS612-EXPECTED-ONLY|id="+S(c,"id")+"|expected="+S(c,"expected")+"|implementationObserved=false|PASS");
}
Console.WriteLine("MATH-RS612-RED-CONTRACT|retainedCases=18|acceptedGaps=9|historical=4|technicalRows=8|nameDrifts=2|nonselected=7|pending=3|additionalExpectations=9|registryImplemented=false|normalizedAdmission=false|runtimeAdmission=false|publication=false|mode="+args[0]+"|PASS");
