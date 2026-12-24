#:property PublishAot=false
using System.Text.Json.Nodes;

static void Need(bool condition,string detail)
{
    if(!condition)throw new InvalidDataException("MATH-RS622: "+detail);
}
static JsonNode Read(string path)=>JsonNode.Parse(File.ReadAllText(path))!;
static string S(JsonNode node,string name)=>node[name]!.GetValue<string>();
Need(args is ["--check"],"Expected --check.");
const string receipt=".aura/workflow/reports/RS621/attempt-001.json";
var report=Read(receipt);
Need(S(report,"runId")=="RS621" && S(report,"outcome")=="succeeded" && (int?)report["attempt"]==1 &&
    S(report["executor"]!,"toolVersion")=="0.1.82" &&
    (bool?)report["priorInvocationFailures"]!["firstPassSucceeded"]==true &&
    report["boundaryViolations"]!.AsArray().Count==0 && report["progress"]!["transitions"]!.AsArray().Count==0,
    "Delivered observation; no lifecycle movement.");
var validations=report["validations"]!.AsArray();
Need(validations.Count==1 && S(validations[0]!,"Id")=="math-rs621-common-attribute-accounting" &&
    (int?)validations[0]!["ExitCode"]==0,"Exact focused validation.");
var output=S(validations[0]!,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).ToArray();
string[] expectedSummary=
[
    "MATH-RS621-PHYSICAL-ORACLE|methods=8|attributes=5|unselected=3|overloadIdentity=true|duplicateOptInId=true|constructorScope=true|argumentParity=true|PASS",
    "MATH-RS621-COMMON-ATTRIBUTE-ACCOUNTING|methods=8|attributes=5|unselected=3|policies=2|physicalGapWitnesses=10|ownerTokenParity=true|canonicalKeysStable=true|typedMethodAttributes=absent|fixtureLoaded=false|completeInventory=false|metadataOnlyExtractionQualified=false|runtimeAdmission=false|PASS",
    "MATH-RS621-SHARED-ROUTE|fixtureSha256=34e2c07468d4fe29ea788d15a158b6375b1e0ee9ad7233b6b1fa7a4f69b501f2|providerSha256=4050d684a8f3691af76c11da544bfbae7e83dfe54ac3e4a6dd72d61187b9fffe|lockSha256=84f0b577fee5292626e61ff5f800d986747bb1a919a36bb16ac7c788edd4be81|reusedAcquisitionProbes=2|audit=true|commonAttributeExtractionQualified=false|fullRegistry=false|publication=false|PASS"
];
Need(expectedSummary.All(x=>output.Count(y=>y==x)==1),"Exact measured summary markers.");
var evidence=Read("docs/discovery/qualification/m13-common-attribute-gap-qualified-rs621.json");
Need((int?)evidence["schemaVersion"]==1 && S(evidence,"requestId")=="MATH-XR-009" &&
    S(evidence,"status")=="qualified-negative-fixture-observation","Evidence identity.");
var authority=evidence["receipt"]!;
Need(S(authority,"resultCommit")=="3a4a5f5f11466957c744e83f3ccf0d0bdb8eb84f" &&
    S(authority,"gitBlobSha")=="50895ed1109ade5ce7cad6863d781464f72d9e83" &&
    S(authority,"path")==receipt && S(authority,"runId")=="RS621" &&
    (int?)authority["attempt"]==1 && (bool?)authority["firstPass"]==true &&
    S(authority,"validationId")=="math-rs621-common-attribute-accounting","Exact receipt lineage.");
var provider=evidence["provider"]!;
var prior=Read("docs/engineering/m13-metadata-green-qualified-rs607.json")["provider"]!;
Need(S(provider,"id")==S(prior,"package") && S(provider,"version")==S(prior,"version") &&
    S(provider,"archiveSha256")==S(prior,"archiveSha256") && S(provider,"dllSha256")==S(prior,"dllSha256") &&
    S(provider,"lockSha256")==S(prior,"lockSha256") && S(provider,"producerCommit")==S(prior,"resultCommit"),"Unchanged shared provider authority.");
var fixture=evidence["fixture"]!;
Need((int?)fixture["methods"]==8 && (int?)fixture["attributes"]==5 && (int?)fixture["unselected"]==3 &&
    S(fixture,"sha256")=="34e2c07468d4fe29ea788d15a158b6375b1e0ee9ad7233b6b1fa7a4f69b501f2" &&
    new[]{"source","oracle","probe"}.All(x=>File.Exists(S(fixture,x))),"Bounded physical fixture.");
var roster=new (string Method,string Id,string Token,string Key,int Row)[]
{
    ("Rs620Annotated.Sum","math.rs620.sum","06000026","712ee355feeaa6aa14d1c39e2c72a6f45fe2596ea856bf01843432679be4134b",42),
    ("Rs620Annotated.Square","math.rs620.square","06000028","fe9fb56fdcf57cef927c7fe4da57fcbdb5315b4beaa050693b3acbe5889cadce",43),
    ("Rs620Duplicate.A","math.rs620.duplicate","0600002A","b9b863d3d19e3274c4f6ebea02fcd4f65e13d00e9f079a72c4c040123f3746b5",44),
    ("Rs620Duplicate.B","math.rs620.duplicate","0600002B","c6ae80c655490c8bb130527d376daa067d3e31af1ab37216f17775983e1c591f",45),
    ("Rs620Optional.Read","math.rs620.optional","0600002C","9fbd7173278f7edc841597ed31ff91b1b0322a6814c00f0090cb2a020ffe79c4",46),
};
var observations=evidence["observations"]!.AsArray();
Need(observations.Count==10 && roster.Select(x=>x.Key).Distinct(StringComparer.Ordinal).Count()==5 &&
    roster.Count(x=>x.Id=="math.rs620.duplicate")==2,"Two distinct declarations share duplicate opt-in ID.");
var expectedMarkers=new List<string>();
int index=0;
foreach(var visibility in new[]{"PublicOnly","PublicAndProtected"})
foreach(var expected in roster)
{
    var row=observations[index++]!;
    Need(S(row,"visibility")==visibility && S(row,"method")==expected.Method && S(row,"id")==expected.Id &&
        S(row,"ownerToken")==expected.Token && S(row,"canonicalKey")==expected.Key &&
        (int?)row["attributeRow"]==expected.Row && S(row,"constructorToken")=="0A000036" &&
        S(row,"ledger")=="Excluded" && S(row,"reason")=="attribute-not-in-v1-policy","Exact scoped witness.");
    expectedMarkers.Add("MATH-RS621-ATTRIBUTE-GAP|visibility="+visibility+"|method="+expected.Method+
        "|id="+expected.Id+"|ownerToken="+expected.Token+"|canonicalKey="+expected.Key+
        "|attributeRow="+expected.Row.ToString(System.Globalization.CultureInfo.InvariantCulture)+
        "|constructorToken=0A000036|ledger=Excluded|reason=attribute-not-in-v1-policy|PASS");
}
Need(output.Where(x=>x.StartsWith("MATH-RS621-ATTRIBUTE-GAP|",StringComparison.Ordinal)).SequenceEqual(expectedMarkers,StringComparer.Ordinal),
    "Durable observed sequence matches evidence projection.");
var limits=evidence["limits"]!;
Need((int?)limits["historicalC02GapWitnesses"]==2332 && (int?)limits["fixtureGapWitnesses"]==10 &&
    new[]{"typedMethodAttributes","fixtureLoaded","completeInventory","metadataOnlyExtractionQualified",
        "semanticUseAuthorized","runtimeAdmission","publication","transmitted"}.All(x=>(bool?)limits[x]==false),
    "Separate historical and fixture witnesses; no admission or relay.");
var native=Read(".aura/workflow/plan/project.json")["milestones"]![13]!["workPackages"]![0]!["phases"]!;
Need(S(native[2]!,"id")=="M13-W01-C03" && S(native[2]!,"state")=="in-progress" &&
    S(native[2]!["tasks"]![0]!["subtasks"]![2]!,"state")=="in-progress" &&
    S(native[3]!,"id")=="M13-W01-C04" && S(native[3]!,"state")=="not-ready","Native gates remain open.");
var request=File.ReadAllText("docs/coordination/requests/MATH-XR-009-metadata-only-method-attribute-facts.md");
var requestIndex=File.ReadAllText("docs/coordination/requests/README.md");
Need(request.StartsWith("# MATH-XR-009",StringComparison.Ordinal) &&
    request.Contains("Transmission: none.",StringComparison.Ordinal) &&
    request.Contains("No C03 closure",StringComparison.Ordinal) &&
    requestIndex.Contains("MATH-XR-009-metadata-only-method-attribute-facts.md",StringComparison.Ordinal) &&
    requestIndex.Contains("ready for owner relay after durable RS622; not transmitted",StringComparison.Ordinal),
    "Indexed owner handoff remains untransmitted.");
Console.WriteLine("MATH-RS622-HANDOFF|request=MATH-XR-009|observedRows=10|policies=2|historicalGapWitnesses=2332|ownerRelayRequired=true|transmitted=false|metadataOnlyExtractionQualified=false|nativeClosure=false|PASS");
