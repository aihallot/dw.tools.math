#:property PublishAot=false
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

const string packetPath="docs/coordination/handovers/dt-math-pkg-id-001-rs637.json";
const string baseline="239bde519ebe29482526d512fde5df701961b3ab";
static void Need(bool condition,string detail)
{
    if(!condition)throw new InvalidDataException("MATH-RS637: "+detail);
}
static string S(JsonElement row,string key)=>row.GetProperty(key).GetString()??throw new InvalidDataException("Missing "+key);
static int I(JsonElement row,string key)=>row.GetProperty(key).GetInt32();
static bool B(JsonElement row,string key)=>row.GetProperty(key).GetBoolean();
static JsonElement[] A(JsonElement row,string key)=>row.GetProperty(key).EnumerateArray().ToArray();
static string[] Strings(JsonElement row,string key)=>A(row,key).Select(x=>x.GetString()??throw new InvalidDataException("Missing string")).ToArray();
static JsonElement Parse(byte[] bytes)
{
    using var document=JsonDocument.Parse(bytes);
    return document.RootElement.Clone();
}
static JsonElement Read(string path)
{
    var info=new FileInfo(path);
    Need(info.Exists&&info.Length>0&&info.Length<=2097152,"bounded JSON "+path);
    return Parse(File.ReadAllBytes(path));
}
static string GitBlob(byte[] bytes)
{
    var header=Encoding.ASCII.GetBytes("blob "+bytes.Length.ToString(CultureInfo.InvariantCulture)+"\0");
    return Convert.ToHexStringLower(SHA1.HashData(header.Concat(bytes).ToArray()));
}
static string Sha256(byte[] bytes)=>Convert.ToHexStringLower(SHA256.HashData(bytes));
static byte[] GitBytes(string selector)
{
    using var process=new Process{StartInfo=new ProcessStartInfo
    {
        FileName="git",WorkingDirectory=Directory.GetCurrentDirectory(),UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true
    }};
    process.StartInfo.ArgumentList.Add("show");process.StartInfo.ArgumentList.Add(selector);
    Need(process.Start(),"git pinned object");
    using var memory=new MemoryStream();
    var stdout=process.StandardOutput.BaseStream.CopyToAsync(memory);
    var stderr=process.StandardError.ReadToEndAsync();
    if(!process.WaitForExit(30000)){process.Kill(entireProcessTree:true);throw new TimeoutException("git pinned read");}
    stdout.GetAwaiter().GetResult();
    Need(process.ExitCode==0,"git pinned object "+stderr.GetAwaiter().GetResult());
    Need(memory.Length>0&&memory.Length<=2097152,"pinned object size");
    return memory.ToArray();
}
static string[] Receipt(JsonElement row,string run,int attempt,int failures,string? validation)
{
    Need(S(row,"runId")==run&&S(row,"outcome")=="succeeded"&&I(row,"attempt")==attempt&&
        S(row.GetProperty("executor"),"toolVersion")=="0.1.82"&&A(row,"boundaryViolations").Length==0&&
        I(row.GetProperty("priorInvocationFailures"),"allocatedAttemptFailureCount")==failures,
        "recipient receipt "+run);
    if(validation is null)return [];
    var result=A(row,"validations").Single(x=>S(x,"Id")==validation);
    Need(I(result,"ExitCode")==0,"recipient validation "+run);
    return S(result,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).ToArray();
}
static void Marker(string[] lines,string exact)=>Need(lines.Count(x=>x==exact)==1,"retained marker "+exact);
Need(args is ["--check"],"Expected --check.");
var packet=Read(packetPath);
Need(S(packet,"requestId")=="DT-MATH-PKG-ID-001"&&S(packet,"runId")=="RS637"&&S(packet,"sourceMathResult")==baseline&&
    S(packet,"sourceRecipientRepository")=="aihallot/dw.tools"&&S(packet,"sourceRecipientCommit")=="0ac116aa60201adc664510c8faea8df90a1ec713","owner review identity");
var expectedPins=new (string Path,string Blob)[]
{
    ("docs/planning/data-transition/coordination/requests/math-quantities-wire-owner-review-rs553.md","085ffa467f805ab4013615580fc9f65118f9f66c"),
    ("docs/planning/data-transition/coordination/requests/math-quantities-wire-owner-review-rs553.json","a9e1344e0f4c3f2f3796ae27578087b71df7df6c"),
    ("docs/planning/data-transition/evidence/RS553-math-recipient-qualified-handoff.json","ef53fa66636d0f1bbde09be73ec4bf2857b5fd73"),
    (".aura/workflow/reports/RS553/attempt-001.json","9dfe6b4381f757ff665245cb87f0abca25fed3d7"),
    (".aura/workflow/reports/RS550/attempt-001.json","e6a225d2ca913e45a0d2307740ecb26df048eeeb"),
    (".aura/workflow/reports/RS551/attempt-001.json","3709c2f21abc57b8d67d66773af31aa5f967faca"),
    (".aura/workflow/reports/RS552/attempt-002.json","ff6b6ca7361ab104ddc29e0e207a8d98338433fc"),
    ("docs/planning/data-transition/evidence/RS550-math-provider-reconciliation.json","2866ef3797d2307e1a76985203b1168a8fdc767b"),
    ("docs/planning/data-transition/evidence/RS550-math-quantities-cohort-candidate.json","069f40e0e543753f44b95ff2940fb9d89249f021"),
    ("docs/planning/data-transition/evidence/RS551-math-recipient-net11-contract.json","63e10ca3a58803ef8fb3e97f91fb962baca2bcd5"),
    ("docs/planning/data-transition/evidence/RS552-math-recipient-lock-recovery.json","c7457617890b06ff97cdb485cd2d853df4dbdd9d"),
    ("docs/planning/data-transition/coordination/requests/math-package-identity-resolution.json","71209f526bd46d04edf0194037154ab232ea09bc")
};
var snapshots=A(packet,"snapshots").ToDictionary(x=>S(x,"path"),StringComparer.Ordinal);
Need(snapshots.Count==expectedPins.Length,"upstream roster");
var upstream=new Dictionary<string,JsonElement>(StringComparer.Ordinal);
foreach(var pin in expectedPins)
{
    var snapshot=snapshots[pin.Path];
    var bytes=Convert.FromBase64String(S(snapshot,"contentBase64"));
    Need(bytes.Length>0&&bytes.Length<=2097152&&S(snapshot,"gitBlob")==pin.Blob&&GitBlob(bytes)==pin.Blob,"upstream blob "+pin.Path);
    if(pin.Path.EndsWith(".json",StringComparison.Ordinal))upstream.Add(pin.Path,Parse(bytes));
}
var request=upstream[expectedPins[1].Path];
var handoff=upstream[expectedPins[2].Path];
Need(S(request,"request_id")=="DT-MATH-PKG-ID-001"&&S(request,"supplement_id")=="RS553"&&S(handoff,"requestId")=="DT-MATH-PKG-ID-001"&&S(handoff,"runId")=="RS553","request/handoff identity");
_=Receipt(upstream[expectedPins[3].Path],"RS553",1,0,null);
var passive=Receipt(upstream[expectedPins[4].Path],"RS550",1,0,"rs550-02-passive-feed-intake");
Marker(passive,"MATH-NUGET-INTAKE physicallyMatched=true packages=3 dependencyEdges=3 totalArchiveBytes=42302 realOwnerAuthenticated=false consumerQualified=false rightsApproved=false nativeGateApproved=false");
var recipient=Receipt(upstream[expectedPins[5].Path],"RS551",1,0,"rs551-03-locked-recipient");
var recovery=Receipt(upstream[expectedPins[6].Path],"RS552",2,1,"rs552-03-locked-recovery");
var lockRow=handoff.GetProperty("lock");
const string lockSha="e83143954e22ecf0e04dec7d867a479e62ed5dd5c0da1eb96242ec777f3f19e3";
var lockBase64=S(lockRow,"base64");
var lockBytes=Convert.FromBase64String(lockBase64);
Need(S(lockRow,"sha256")==lockSha&&Sha256(lockBytes)==lockSha,"exact lock bytes");
var lockDoc=Parse(lockBytes);
var lockRows=lockDoc.GetProperty("dependencies").GetProperty("net11.0");
Need(lockRows.EnumerateObject().Count()==3,"closed lock graph");
Marker(recipient,"RS551-MATH-LOCK|sha256="+lockSha+"|base64="+lockBase64);
Marker(recipient,"RS551-MATH-CONSUMER|selected=12|passed=12|failed=0|runtime=net11.0");
Marker(recipient,"RS551-MATH-QUALIFICATION|packages=3|selected=12|passed=12|failed=0|sdk=11.0.100|runtime=net11.0|packageAsset=net10.0|locked=true|freshCaches=2|lockSha256="+lockSha+"|nugetAudit=true|feedUnchanged=true|published=false|productionAdmitted=false");
Marker(recovery,"RS552-MATH-DIAGNOSTIC-CLASSIFIER|selected=12|passed=12|failed=0|localRestoreCasesSeparate=true");
Marker(recovery,"RS552-MATH-REFUSAL|case=missing-exact-transitive|exit=1|lockUnchanged=true|PASS");
Marker(recovery,"RS552-MATH-REFUSAL|case=changed-content-hash|exit=1|lockUnchanged=true|PASS");
Marker(recovery,"RS552-MATH-RECOVERY|selected=3|passed=3|failed=0|refusals=2|recoveries=1|lockSha256="+lockSha+"|freshCaches=3|nugetAudit=true|feedUnchanged=true|actualInstalledRollbackQualified=false|productionAdmitted=false");
var expectedProducerPins=new (string Path,string Blob)[]
{
    ("docs/distribution/nuget-federation-f4-quantities-published-qualified.json","2a4b035c76678d50bf63405c35feaa7cc3536609"),
    ("docs/distribution/nuget-federation-f7-expression-published-qualified.json","2cb0bbf7761eb80672b2cc35d1368d5579f86575"),
    ("docs/distribution/nuget-federation-f10-standard-published-qualified.json","dd828b4172455a5849fbc75f75b851cbf845ddf1"),
    (".aura/workflow/reports/RS137/attempt-001.json","4bcf72ae5576035b0e0ebf1fc0a29977c71610a9"),
    (".aura/workflow/reports/RS140/attempt-001.json","7de22f1dd514564e2a5a6cf28a7bf9b9fd9bfd4c"),
    (".aura/workflow/reports/RS143/attempt-001.json","0665c7c8fa35952c6567b6ddbd62bddb7796b3f8"),
    ("docs/planning/evidence/M0-W02-C01-owner-rights-attestation.json","6ee2f208ce78c68d9e7b67fe07cf19e0ee697d38"),
    ("docs/distribution/ir-canonical-json.md","424f726d8d6d308b84dde239f0156506a7627788"),
    ("src/projects/dw.quantities/ExactRational.cs","fc9161f534bef09e8796c6fb1ae49e1a8c3b4b7c"),
    ("src/projects/dw.quantities/ExactBinaryNumber.cs","bf69261ea8b612ef4b7d077121f3a6742e31e0b5"),
    ("src/projects/dw.tools.math.ir/IrCanonicalJsonGuard.cs","1da559350d53ea9ff9d81404e00c726d48054913"),
    ("src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs","68bcc1c1f9134bc74235281c1a58ee6b4f9fc0c0"),
    ("src/projects/dw.tools.math.ir/IrCanonicalJsonWire.cs","40cbf8489a38440692b0d7362f620dcc245dfb70")
};
foreach(var pin in expectedProducerPins)
    Need(GitBlob(GitBytes(baseline+":"+pin.Path))==pin.Blob,"Math pinned authority "+pin.Path);
var producerFiles=expectedProducerPins.Take(3).ToArray();
var producerReports=expectedProducerPins.Skip(3).Take(3).ToArray();
var packages=A(handoff,"packages");
var requested=A(request,"package_versions_and_hashes");
string[] ids=["dw.quantities","dw.quantities.expression","dw.quantities.standard"];
string[] versions=["20260.20261102.1001","20260.20261102.1001","20260.20261103.1001"];
string[] runs=["RS137","RS140","RS143"];
int[] counts=[4,6,10];
Need(packages.Length==3&&requested.Length==3&&packages.Sum(x=>I(x,"bytes"))==42302,"package roster");
for(int index=0;index<ids.Length;index++)
{
    string id=ids[index],version=versions[index];
    var pkg=packages.Single(x=>S(x,"id")==id);
    var requestedPkg=requested.Single(x=>S(x,"id")==id);
    string archive=S(pkg,"sha256"),dll=S(pkg,"dllSha256"),contentHash=S(pkg,"nugetContentHash");
    var deps=Strings(pkg,"dependencies");
    Need(S(pkg,"version")==version&&S(pkg,"assembly")=="lib/net10.0/"+id+".dll"&&!B(pkg,"signed")&&
        deps.SequenceEqual(ids.Take(index),StringComparer.Ordinal),"cohort identity "+id);
    Need(S(requestedPkg,"version")==version&&S(requestedPkg,"archive_sha256")==archive&&S(requestedPkg,"dll_sha256")==dll&&
        S(requestedPkg,"nuget_content_hash")==contentHash&&I(requestedPkg,"archive_bytes")==I(pkg,"bytes")&&
        Strings(requestedPkg,"dependencies").SequenceEqual(deps,StringComparer.Ordinal),"requested package "+id);
    var owner=Read(producerFiles[index].Path);
    var original=owner.GetProperty("observation");
    Need(B(owner,"physically_published_package_verified")&&!B(owner,"remote_registry_published")&&S(owner,"feed_selector")=="NUGET_LOCAL"&&
        S(original,"packageId")==id&&S(original,"packageVersion")==version&&S(original,"archiveSha256")==archive&&
        S(original,"packagedDllSha256")==dll&&S(original,"loadedDllSha256")==dll&&I(original,"archiveBytes")==I(pkg,"bytes")&&
        I(original,"compiledConsumerChecks")==counts[index],"producer evidence "+id);
    var ownerReport=Read(producerReports[index].Path);
    Need(S(ownerReport,"runId")==runs[index]&&S(ownerReport,"outcome")=="succeeded"&&I(ownerReport,"attempt")==1&&A(ownerReport,"boundaryViolations").Length==0,"historical producer receipt "+id);
    var link=pkg.GetProperty("producer");
    Need(S(link,"run")==runs[index]&&S(link,"receiptPath")==producerFiles[index].Path&&S(link,"receiptGitBlob")==producerFiles[index].Blob&&
        S(link,"reportPath")==producerReports[index].Path&&S(link,"reportGitBlob")==producerReports[index].Blob&&I(link,"compiledConsumerChecks")==counts[index],"producer link "+id);
    var lockPackage=lockRows.GetProperty(id);
    Need(S(lockPackage,"resolved")==version&&S(lockPackage,"contentHash")==contentHash,"locked identity "+id);
    var lockedDeps=lockPackage.TryGetProperty("dependencies",out var dependencyObject)?dependencyObject.EnumerateObject().ToArray():[];
    Need(lockedDeps.Length==deps.Length&&lockedDeps.All(x=>deps.Contains(x.Name,StringComparer.Ordinal)&&
        x.Value.GetString()=="["+versions[Array.IndexOf(ids,x.Name)]+"]"),"locked dependency pins "+id);
    foreach(var phase in new[]{"initial","locked"})
        Marker(recipient,"RS551-MATH-LOCKED-PACKAGE|phase="+phase+"|id="+id+"|version="+version+"|archiveSha256="+archive+"|dllSha256="+dll+"|contentHash="+contentHash+"|signed=false");
    Marker(recipient,"RS551-MATH-LOADED|id="+id+"|sha256="+dll);
    Marker(recovery,"RS552-MATH-RECOVERED|id="+id+"|version="+version+"|archiveSha256="+archive+"|dllSha256="+dll+"|contentHash="+contentHash);
}
Need(recipient.Count(x=>x.StartsWith("RS551-MATH-CHECK|",StringComparison.Ordinal)&&x.EndsWith("|PASS",StringComparison.Ordinal))==12,"twelve recipient cases");
var rights=Read(expectedProducerPins[6].Path);
var authorization=rights.GetProperty("authorization");
Need(B(authorization,"package_from_dw_tools_math")&&B(authorization,"redistribute_from_dw_tools_math")&&
    S(rights.GetProperty("license_and_notices"),"model")=="owner-authorized proprietary code","existing scoped source-rights basis");
var dispositions=A(packet,"dispositions");
Need(dispositions.Length==2&&S(dispositions[0],"gate")=="EXT-MATH-PACKAGES"&&S(dispositions[0],"disposition")=="ACCEPTED"&&
    !B(dispositions[0],"physicalReobservedByRs637")&&!B(dispositions[0],"productionCutoverAuthorized")&&
    !B(dispositions[0],"productionRollbackQualified")&&!B(dispositions[0],"publicRelease")&&!B(dispositions[0],"localizationGateSatisfied"),"bounded package disposition");
Need(S(dispositions[1],"gate")=="EXT-MATH-WIRE"&&S(dispositions[1],"disposition")=="HOLD"&&
    S(dispositions[1],"ownerPlanningDisposition")=="ACCEPTED"&&S(dispositions[1],"phase")=="M15-W01-C05"&&
    Strings(dispositions[1],"dependsOn").SequenceEqual(new[]{"M15-W01-C01"},StringComparer.Ordinal)&&!B(dispositions[1],"packageAvailable")&&
    new[]{"requiresM13","requiresM15C02","requiresM15C03","requiresM15C04","requiresIr","productionCutoverAuthorized"}.All(x=>!B(dispositions[1],x)),
    "independent held wire disposition");
Need(packet.GetProperty("limits").EnumerateObject().All(x=>x.Value.ValueKind==JsonValueKind.False),"non-admission boundary");
// Verify the exact plan delta against the pinned Math authority. The normal
// native parity and canonical renderer validators run separately.
static JsonObject Object(byte[] bytes)=>JsonNode.Parse(bytes)!.AsObject();
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] NodeStrings(JsonNode root,string key)=>root[key]!.AsArray().Select(x=>(string)x!).ToArray();
var oldBacklog=Object(GitBytes(baseline+":docs/planning/backlog.json"));
var backlog=Object(File.ReadAllBytes("docs/planning/backlog.json"));
var oldPlan=Object(GitBytes(baseline+":.aura/workflow/plan/project.json"));
var plan=Object(File.ReadAllBytes(".aura/workflow/plan/project.json"));
Need((string?)oldBacklog["plan_version"]=="0.1.316"&&(string?)backlog["plan_version"]=="0.1.317","plan version");
var wire=Find(backlog,"chunks","M15-W01-C05");
var requirement=Find(backlog,"requirements","M15-W01-C05-R1");
var coverage=backlog["source_coverage"]!.AsArray().Single(x=>(string?)x?["source_id"]=="DT-MATH-PKG-ID-001-EXT-MATH-WIRE")!;
Need((string?)wire["status"]=="planned"&&NodeStrings(wire,"depends_on").SequenceEqual(new[]{"M15-W01-C01"},StringComparer.Ordinal)&&
    NodeStrings(wire,"external_dependencies").Length==0&&NodeStrings(wire,"requirements").SequenceEqual(new[]{"M15-W01-C05-R1"},StringComparer.Ordinal)&&
    (string?)requirement["owner"]=="M15-W01-C05"&&NodeStrings(coverage,"targets").SequenceEqual(new[]{"M15-W01-C05"},StringComparer.Ordinal),"canonical independent wire phase");
var tasks=wire["tasks"]!.AsArray();
Need(tasks.Count==2&&tasks.All(t=>(string?)t?["status"]=="planned"&&t!["subtasks"]!.AsArray().Count==3&&
    t["subtasks"]!.AsArray().All(s=>(string?)s?["status"]=="planned")),"planned wire source and package tasks");
var c01=Find(backlog,"chunks","M15-W01-C01");
var previousC01=Find(oldBacklog,"chunks","M15-W01-C01");
Need((string?)c01["refinement"]==(string?)previousC01["refinement"]+" RS636 confirmed the finite SI/UCUM reference comparison (22 exact selected tuples, seven literal symbol gaps). The owner-directed Tools RS553 request adds an independent minimal wire phase M15-W01-C05. Complete the existing bounded architecture Observation/Decision first, including explicit unknown kind, stable catalogue/profile identity and canonical exact numeral reuse criteria. Prioritize C05 immediately after C01; C02 and C03 remain separately admissible. Do not depend on M15 C04/M13, full static typing or IR to qualify minimal wire. The wire is HOLD pending actual independent contract and package availability evidence."&&
    (string?)c01["readiness"]=="RS637 reconciles RS636 and the Tools RS553 owner review; M15 Observation remains active. Prioritize bounded architecture criteria and Decision, then the new independently admissible C05 wire slice. No implementation or release admission."&&
    NodeStrings(c01,"files").SequenceEqual(NodeStrings(previousC01,"files").Concat(new[]{".aura/workflow/reports/RS636/attempt-001.json","docs/planning/decisions/m15-si-ucum-reference-comparison-rs636.md","docs/coordination/handovers/dt-math-pkg-id-001-rs637.json","docs/coordination/handovers/dt-math-pkg-id-001-rs637.md","docs/engineering/VerifyM15DataFoodOwnerReview.cs"}),StringComparer.Ordinal),"C01 precise refinement");
var c04=Find(backlog,"chunks","M15-W01-C04");
var previousC04=Find(oldBacklog,"chunks","M15-W01-C04");
Need(NodeStrings(c04,"depends_on").SequenceEqual(NodeStrings(previousC04,"depends_on").Append("M15-W01-C05"),StringComparer.Ordinal),"final gate retains wire dependency");
var release=Find(backlog,"releases","M15");
var previousRelease=Find(oldBacklog,"releases","M15");
Need(NodeStrings(release,"required_chunks").SequenceEqual(NodeStrings(previousRelease,"required_chunks").Append("M15-W01-C05"),StringComparer.Ordinal),"release gate includes wire");
backlog["chunks"]!.AsArray().Remove(wire);backlog["requirements"]!.AsArray().Remove(requirement);backlog["source_coverage"]!.AsArray().Remove(coverage);
foreach(var key in new[]{"refinement","readiness","files"})c01[key]=previousC01[key]!.DeepClone();
c04["depends_on"]=previousC04["depends_on"]!.DeepClone();release["required_chunks"]=previousRelease["required_chunks"]!.DeepClone();backlog["plan_version"]="0.1.316";
Need(JsonNode.DeepEquals(oldBacklog,backlog),"all other canonical facts unchanged");
var workPackage=Find(Find(plan,"milestones","M15"),"workPackages","M15-W01");
var oldWorkPackage=Find(Find(oldPlan,"milestones","M15"),"workPackages","M15-W01");
var nativeWire=Find(workPackage,"phases","M15-W01-C05");
Need((string?)nativeWire["state"]=="not-ready"&&NodeStrings(nativeWire,"dependsOn").SequenceEqual(new[]{"M15-W01-C01"},StringComparer.Ordinal),"native wire entry dependency");
Need(nativeWire["tasks"]!.AsArray().Count==2&&nativeWire["tasks"]!.AsArray().All(t=>(string?)t?["state"]=="not-ready"&&t!["subtasks"]!.AsArray().Count==3&&
    t["subtasks"]!.AsArray().All(s=>(string?)s?["state"]=="not-ready")),"no premature native readiness");
var nativeGate=Find(workPackage,"phases","M15-W01-C04");
var oldNativeGate=Find(oldWorkPackage,"phases","M15-W01-C04");
Need(NodeStrings(nativeGate,"dependsOn").SequenceEqual(NodeStrings(oldNativeGate,"dependsOn").Append("M15-W01-C05"),StringComparer.Ordinal),"native integration dependency");
workPackage["phases"]!.AsArray().Remove(nativeWire);nativeGate["dependsOn"]=oldNativeGate["dependsOn"]!.DeepClone();
Need(JsonNode.DeepEquals(oldPlan,plan),"all other native facts unchanged");
Console.WriteLine("MATH-RS637-OWNER-REVIEW|upstreamBlobs=12|producerChecks=20|packages=3|archiveBytes=42302|dependencyEdges=3|recipientChecks=12|restoreCases=3|priorAllocatedFailureRetained=true|lockExact=true|packageDisposition=ACCEPTED|wireDisposition=HOLD|wirePlan=M15-W01-C05|existingStatesUnchanged=true|freshFeedRead=false|publication=false|productionAdmission=false|PASS");
