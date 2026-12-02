#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using System.Xml.Linq;

const string protocolPath="docs/discovery/qualification/m13-discovery-observation-protocol-rs584.json";
const string evidencePath="docs/discovery/qualification/m13-discovery-authority-observation-rs586.json";
static void Need(bool condition,string label)
{
    if(!condition)throw new InvalidDataException("M13 Discovery authority: "+label);
}
static JsonObject Read(string path)=>JsonNode.Parse(File.ReadAllText(path))!.AsObject();
static string S(JsonNode n,string k)=>n[k]!.GetValue<string>();
static int I(JsonNode n,string k)=>n[k]!.GetValue<int>();
static JsonNode[] Rows(JsonNode n,string k)=>n[k]!.AsArray().Select(x=>x!).ToArray();
static string Sha256(string text)=>Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
static string Git(params string[] args)
{
    using var p=new Process{StartInfo=new ProcessStartInfo{FileName="git",UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true,StandardOutputEncoding=Encoding.UTF8}};
    foreach(var a in args)p.StartInfo.ArgumentList.Add(a);
    Need(p.Start(),"Git process.");
    var stdout=p.StandardOutput.ReadToEndAsync();var stderr=p.StandardError.ReadToEndAsync();
    if(!p.WaitForExit(10000)){p.Kill(entireProcessTree:true);throw new TimeoutException("Git read timed out.");}
    Need(p.ExitCode==0,"Git read: "+stderr.GetAwaiter().GetResult());
    return stdout.GetAwaiter().GetResult();
}
static string Norm(string text)=>text.Replace("\r\n","\n",StringComparison.Ordinal);
static string Blob(byte[] bytes)
{
    var prefix=Encoding.ASCII.GetBytes("blob "+bytes.Length.ToString(System.Globalization.CultureInfo.InvariantCulture)+"\0");
    using var hash=IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
    hash.AppendData(prefix);hash.AppendData(bytes);
    return Convert.ToHexStringLower(hash.GetHashAndReset());
}
static void Reject(Action action,string name)
{
    try{action();}catch(InvalidDataException){Console.WriteLine("MATH-RS586-NEGATIVE|"+name+"|PASS");return;}
    throw new InvalidDataException("Negative control unexpectedly accepted: "+name);
}

Need(args is ["--check"],"Expected --check.");
var protocol=Read(protocolPath);
var evidence=Read(evidencePath);
Need(I(protocol,"schemaVersion")==1&&I(evidence,"schemaVersion")==1&&S(evidence,"mathBaseline")=="f8cc367deb0676b9992cf568de7809b33ae35a83"&&S(evidence,"protocolBaseline")==S(protocol,"baselineCommit"),"Ledger identity.");
var baseline=S(protocol,"baselineCommit");
Need(baseline=="df6564b53c845e3f108f8fd2efacb3be0d6e0afc","Protocol baseline.");
var sources=Rows(protocol,"sourceFiles");
Need(sources.Length==17&&sources.Select(x=>S(x,"path")).Distinct(StringComparer.Ordinal).Count()==17,"Math roster.");
foreach(var row in sources)
{
    var path=S(row,"path");
    Need(Git("rev-parse",baseline+":"+path).Trim()==S(row,"gitBlobSha"),"Pinned Git blob "+path);
    Need(Norm(Git("show",baseline+":"+path))==Norm(File.ReadAllText(path)),"Worktree source "+path);
}
var manifest=Read("docs/discovery/qualification/m8-discovery-manifest.json");
var bundled=Read(".agents/skills/dw-tools-math/references/manifest.json");
Need(JsonNode.DeepEquals(manifest,bundled),"Canonical/bundled manifest parity.");
var pins=Rows(protocol,"bindings");
var bindingRows=Rows(Read("docs/discovery/qualification/m8-selected-clr-bindings.json"),"bindings");
void CheckManifest(JsonNode m)
{
    var pin=protocol["protocol"]!;
    Need(S(m,"protocolId")==S(pin,"id")&&S(m,"protocolVersion")==S(pin,"version")&&I(m,"schemaVersion")==I(pin,"manifestSchema"),"Protocol pin.");
    var rows=Rows(m,"capabilities");
    Need(rows.Length==4&&pins.Length==4&&bindingRows.Length==4&&m["brokerCandidateIds"]!.AsArray().Count==0,"Capability roster and broker boundary.");
    for(var i=0;i<4;i++)
    {
        var row=rows[i];var binding=row["binding"]!;
        Need(S(row,"capabilityId")==S(pins[i],"capabilityId")&&S(row,"capabilityId")==S(bindingRows[i],"capabilityId"),"Capability identity.");
        Need(S(row,"exposure")=="AgentCallable"&&S(pins[i],"exposure")=="AgentCallable"&&!(bool)pins[i]["brokerReady"]!&&S(row["execution"]!,"authorization")=="runtime-only","Permission boundary.");
        var digest=Sha256(S(binding,"canonicalSignature"));
        Need(digest==S(binding,"fingerprint")&&digest==S(pins[i],"fingerprint")&&digest==S(bindingRows[i],"fingerprint")&&S(binding,"canonicalSignature")==S(bindingRows[i],"canonicalSignature"),"Legacy binding fingerprint.");
    }
}
CheckManifest(manifest);
var bad=manifest.DeepClone();bad["capabilities"]![0]!["capabilityId"]="math.substituted";
Reject(()=>CheckManifest(bad),"substituted-capability-id");
bad=manifest.DeepClone();bad["protocolVersion"]="9.0.0";
Reject(()=>CheckManifest(bad),"changed-protocol-pin");
bad=manifest.DeepClone();bad["capabilities"]![0]!["exposure"]="BrokerReady";
Reject(()=>CheckManifest(bad),"escalated-permission");
var fixtures=Rows(protocol,"fixtures");
var actualFixtures=Rows(Read("docs/discovery/interop/decision-1.0.0-draft.1/conformance.json"),"cases");
var prior=Read("docs/discovery/qualification/RS131-portable-protocol-qualified.json");
var historical=Rows(prior,"case_results");
Need(fixtures.Length==13&&actualFixtures.Length==13&&historical.Length==13&&fixtures.Count(x=>(bool)x["accept"]!)==2,"Historical fixture roster.");
for(var i=0;i<13;i++)
{
    Need(S(fixtures[i],"name")==S(actualFixtures[i],"name")&&S(fixtures[i],"name")==S(historical[i],"name")&&
        JsonNode.DeepEquals(fixtures[i]["accept"],actualFixtures[i]["accept"])&&JsonNode.DeepEquals(fixtures[i]["accept"],historical[i]["expected_accept"])&&
        JsonNode.DeepEquals(fixtures[i]["accept"],historical[i]["observed_accept"])&&(bool)historical[i]["passed"]!,"Historical fixture result.");
}
var packages=Rows(protocol,"packages");
var bundle=File.ReadAllText("docs/discovery/qualification/m8-portable-discovery-bundle.md");
Need(packages.Length==3&&packages.Select(x=>S(x,"id")).Distinct(StringComparer.Ordinal).Count()==3,"Historical archive roster.");
foreach(var package in packages)
    Need(bundle.Contains("| `"+S(package,"id")+"` | `"+S(package,"version")+"` | `"+S(package,"sha256")+"` |",StringComparison.Ordinal),"Historical archive identity.");
var upstream=evidence["upstream"]!;
var neutral=upstream["neutral"]!;var decision=upstream["decision"]!;var aura=upstream["aura"]!;
Need(S(neutral,"repository")=="aihallot/dw.tools"&&S(neutral,"commit")=="e29a024f31aa273d0f15daa656f801ccbc5b6ecb"&&S(neutral,"project")=="dw.discovery","Neutral owner pin.");
Need(S(decision,"repository")=="aihallot/dw.tools.decision"&&S(decision,"commit")=="26812981356d784ac6b2dbc1f1d68bd42079b540","Decision pin.");
Need(S(aura,"repository")=="aihallot/aura"&&S(aura,"commit")=="39b49cd7bc8951eb7b254bd281337f749643fc55"&&S(aura,"disposition")=="host-contract-not-established","Host unknown boundary.");
foreach(var owner in new[]{neutral,decision})
{
    Need(S(owner,"schemaBlob")==sources.Single(x=>S(x,"path").EndsWith("/manifest.schema.json",StringComparison.Ordinal))["gitBlobSha"]!.GetValue<string>()&&
        S(owner,"fixtureBlob")==sources.Single(x=>S(x,"path").EndsWith("/conformance.json",StringComparison.Ordinal))["gitBlobSha"]!.GetValue<string>(),"Shared frozen blob identity.");
}
var snapshots=Rows(neutral,"sources");
string[] expectedPaths=["dw.discovery/references/ownership-boundary.v1.json","dw.discovery/src/dw.discovery/dw.discovery.csproj","dw.discovery/references/producer-interop-review.v1.json","dw.discovery/src/dw.discovery/DiscoveryLegacyComparison.cs","dw.discovery/src/dw.discovery/DiscoveryCandidateInspector.cs"];
string[] expectedBlobs=["43089e45f557d4521eeba4884e90f8b169b57040","17317a4ebd8153e6456cbff45eb25bbb2286e68e","f50aa25fb73943d18c04f6144c5faa79b14cd1f8","ac40893c9f9872ad95fffd53ecdb562102ffc181","0f23486de85fa53c91e8dcdef5e103993524a27d"];
Need(snapshots.Select(x=>S(x,"path")).SequenceEqual(expectedPaths,StringComparer.Ordinal)&&snapshots.Select(x=>S(x,"gitBlobSha")).SequenceEqual(expectedBlobs,StringComparer.Ordinal),"Upstream snapshot roster.");
var contents=new string[5];
for(var i=0;i<5;i++)
{
    var bytes=Convert.FromBase64String(S(snapshots[i],"contentBase64"));
    Need(bytes.Length is >0 and <=262144&&Blob(bytes)==expectedBlobs[i],"Upstream blob identity.");
    contents[i]=Encoding.UTF8.GetString(bytes);
}
var ownerRecord=JsonNode.Parse(contents[0])!;
var existing=ownerRecord["existingNeutral"]!;
Need(S(ownerRecord["source"]!,"ownerRepository")=="aihallot/dw.tools"&&S(existing,"packageId")=="dw.discovery"&&S(existing,"packageVersion")=="20260.20261027.1001"&&S(existing,"protocolVersion")=="1.0.0-draft.1"&&I(existing,"manifestSchemaVersion")==2&&I(existing,"frozenConformanceCases")==13,"Owner contract.");
var project=XDocument.Parse(contents[1]);
Need(project.Descendants("PackageId").Single().Value=="dw.discovery"&&project.Descendants("PackageVersion").Single().Value==S(existing,"packageVersion")&&project.Descendants("AssemblyVersion").Single().Value=="1.0.0.0","Source project identity.");
var review=JsonNode.Parse(contents[2])!["math"]!;
var rs133=Read("docs/discovery/qualification/RS133-neutral-candidate-qualified.json");
var h=evidence["historicalNeutral"]!;
Need(S(rs133,"archive_sha256")==S(existing,"publishedPackageSha256")&&S(rs133,"archive_sha256")==S(h,"archiveSha256")&&S(review,"archiveSha256")==S(h,"archiveSha256")&&S(rs133,"package_version")==S(h,"packageVersion")&&I(review,"compiledDirectMathCalls")==4&&I(review,"neutralCandidateAccepted")==0&&I(review,"neutralCandidateRefusals")==4,"Historical neutral package and refusal boundary.");
var refusals=Rows(rs133,"neutral_refusals");var reviewCases=Rows(review,"cases");
Need(refusals.Length==4&&JsonNode.DeepEquals(rs133["neutral_refusals"],review["cases"])&&Rows(rs133,"legacy_operations").Length==4&&Rows(rs133,"legacy_operations").All(x=>(bool)x["direct_invocation"]!),"Historical direct/refusal roster.");
Need(contents[3].Contains("public static class DiscoveryLegacyComparison",StringComparison.Ordinal)&&contents[3].Contains("IsRuntimeAuthorized => false",StringComparison.Ordinal)&&contents[4].Contains("already loaded CLR Type metadata",StringComparison.Ordinal),"Source-only bridge and inspection boundary.");
Need(S(evidence,"sourceBridgeDisposition")=="source-only-not-qualified-in-published-package"&&!(bool)evidence["migrationAuthorized"]!&&!(bool)evidence["hostAuthorization"]!&&!(bool)evidence["publication"]!,"No admission.");
Console.WriteLine("MATH-RS586-AUTHORITY|mathSources=17|bindings=4|historicalFixtures=13|historicalMathPackages=3|upstreamBlobs=5|neutralHistoricalRefusals=4|negativeControls=3|schemaIdentity=match|host=unknown|packageReplay=false|migration=false|publication=false|PASS");
