#:property PublishAot=false
using System.Collections.Immutable;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;

if (args is ["--m13-deferred-operation-identities"])
{
    VerifyM13DeferredBindingIdentities();
    return;
}
if (args is ["--m13-current-projection-verification"])
{
    VerifyM13AccountingGaps(verifyProjection:true,currentProjection:true);
    return;
}
if (args is ["--m13-retained-projection"])
{
    VerifyM13AccountingGaps(verifyProjection:true);
    return;
}
if (args is ["--m13-selected-binding-impact"])
{
    VerifyM13SelectedBindingImpact();
    return;
}
if (args is ["--m13-accounting-gaps"])
{
    VerifyM13AccountingGaps();
    return;
}
if (args is not ["--check"]) throw new ArgumentException("Expected --check, --m13-accounting-gaps, --m13-selected-binding-impact or --m13-retained-projection --m13-current-projection-verification or --m13-deferred-operation-identities.");
const string observationPath = "docs/engineering/m12-bounded-declaration-evidence-rs441.json";
const string assemblyPath = "docs/engineering/m12-pinned-assembly-evidence-rs440.json";
using var observed = JsonDocument.Parse(File.ReadAllText(observationPath));
using var pinned = JsonDocument.Parse(File.ReadAllText(assemblyPath));
var root = observed.RootElement;
var pin = pinned.RootElement;
Need(Text(root,"sourceResultCommit")=="4f9e6381b132671a46ce91dd608700ba0714f8f6" &&
    Text(root,"sourceAssemblyResultCommit")==Text(pin,"sourceResultCommit") &&
    Text(root,"workspace")=="build/artifacts/m12-rs441-metadata-f30272a7d625" &&
    Text(pin,"workspace")=="build/artifacts/m12-rs440-f592afe88f61" &&
    !root.GetProperty("completeInventory").GetBoolean(),"evidence-identity");
var expected = pin.GetProperty("assemblies").EnumerateArray().ToDictionary(x=>Text(x,"assemblyName"),StringComparer.Ordinal);
var rows = root.GetProperty("assemblies").EnumerateArray().ToArray();
CheckRoster(rows,expected.Keys);
var observationDir = Path.Combine(Text(root,"workspace"),"observation");
var expectedFiles = expected.Keys.Select(x=>x+".json").ToHashSet(StringComparer.Ordinal);
Need(Directory.EnumerateFileSystemEntries(observationDir).Select(x=>Path.GetFileName(x)!).ToHashSet(StringComparer.Ordinal).SetEquals(expectedFiles),
    "retained-report-file-roster");
var totals = new long[4];
var retainedHashes = new Dictionary<string,string>(StringComparer.Ordinal);
var controls = new HashSet<string>(StringComparer.Ordinal);
Expect("report-roster",()=>CheckRoster(rows.Skip(1),expected.Keys));
Expect("report-roster",()=>CheckRoster(rows.Take(12).Append(rows[0]),expected.Keys));
controls.Add("missing-report");
controls.Add("duplicate-report");
foreach (var row in rows)
{
    var name = Text(row,"assemblyName");
    Need(name.Length>0 && name.All(c=>char.IsAsciiLetterOrDigit(c)||c=='.'),"unsafe-assembly-name");
    var witness = expected[name];
    var file = Path.Combine(observationDir,name+".json");
    var binary = Path.Combine(Text(pin,"workspace"),Text(witness,"targetPath"));
    Need(Text(witness,"targetPath")=="build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll" &&
        Text(row,"assemblySha256")==Text(witness,"sha256") &&
        Text(row,"status")=="bounded-success" && !row.GetProperty("completeInventory").GetBoolean(),"row-identity");
    var bytes = ReadBounded(file,4_194_304);
    VerifyReportBytes(bytes,row);
    if (!controls.Contains("report-digest-drift"))
    {
        var changed = (byte[])bytes.Clone();
        changed[0] ^= 1;
        Expect("report-digest",()=>VerifyReportBytes(changed,row));
        controls.Add("report-digest-drift");
    }
    retainedHashes.Add(file,Text(row,"reportSha256"));
    using var report = JsonDocument.Parse(bytes);
    var raw = report.RootElement;
    var assembly = raw.GetProperty("assembly");
    Need(Text(raw,"assemblyName")==name && Text(raw,"sha256")==Text(witness,"sha256") &&
        Text(raw,"status")=="bounded-success" && !raw.GetProperty("completeInventory").GetBoolean() &&
        Text(assembly,"Name")==name && Text(assembly,"Version")==Text(witness,"assemblyVersion") &&
        Guid.Parse(Text(assembly,"ModuleVersionId"))==Guid.Parse(Text(witness,"mvid")) &&
        assembly.GetProperty("SourceBytes").GetInt64()==witness.GetProperty("byteCount").GetInt64(),"report-identity");
    var types = assembly.GetProperty("Types");
    var methods = assembly.GetProperty("Methods");
    var members = assembly.GetProperty("Members");
    Need(types.GetArrayLength()==row.GetProperty("reportedTypes").GetInt32() &&
        methods.GetArrayLength()==row.GetProperty("publicMethods").GetInt32() &&
        members.GetArrayLength()==row.GetProperty("publicMembers").GetInt32(),"report-counts");
    var declarations = methods.EnumerateArray().Select(x=>Declaration(x,"method"))
        .Concat(members.EnumerateArray().Select(x=>Declaration(x,Text(x,"Kind")))).ToArray();
    CheckTokens(declarations);
    CheckKeys(declarations);
    if (declarations.Length>0 && !controls.Contains("duplicate-token"))
    {
        Expect("duplicate-token",()=>CheckTokens(declarations.Append(declarations[0])));
        Expect("duplicate-key",()=>CheckKeys(declarations.Append(declarations[0])));
        controls.Add("duplicate-token");
        controls.Add("duplicate-key");
    }
    var dll = ReadBounded(binary,67_108_864);
    Need(dll.LongLength==witness.GetProperty("byteCount").GetInt64() && Sha(dll)==Text(witness,"sha256"),"binary-digest");
    retainedHashes.Add(binary,Text(witness,"sha256"));
    if (!controls.Contains("binary-digest-drift"))
    {
        var changed = (byte[])dll.Clone();
        changed[^1] ^= 1;
        Expect("binary-digest",()=>Need(Sha(changed)==Text(witness,"sha256"),"binary-digest"));
        controls.Add("binary-digest-drift");
    }
    using var stream = new MemoryStream(dll,writable:false);
    using var pe = new PEReader(stream,PEStreamOptions.PrefetchMetadata);
    var md = pe.GetMetadataReader();
    Need(md.IsAssembly && md.GetGuid(md.GetModuleDefinition().Mvid)==Guid.Parse(Text(witness,"mvid")),"metadata-identity");
    // Raw table rows and access flags only. No signature decoding, externally visible
    // type traversal, inheritance resolution or competing generic API inventory.
    int protectedMethodRows = 0, protectedFieldRows = 0;
    foreach (var handle in md.MethodDefinitions)
    {
        var access = md.GetMethodDefinition(handle).Attributes & MethodAttributes.MemberAccessMask;
        if (access is MethodAttributes.Family or MethodAttributes.FamORAssem or MethodAttributes.FamANDAssem) protectedMethodRows++;
    }
    foreach (var handle in md.FieldDefinitions)
    {
        var access = md.GetFieldDefinition(handle).Attributes & FieldAttributes.FieldAccessMask;
        if (access is FieldAttributes.Family or FieldAttributes.FamORAssem or FieldAttributes.FamANDAssem) protectedFieldRows++;
    }
    Console.WriteLine("MATH-RS442-GAP-ROWS|"+JsonSerializer.Serialize(new
    {
        assemblyName=name, eventRows=md.GetTableRowCount(TableIndex.Event), genericParameterRows=md.GetTableRowCount(TableIndex.GenericParam),
        genericConstraintRows=md.GetTableRowCount(TableIndex.GenericParamConstraint), exportedTypeRows=md.GetTableRowCount(TableIndex.ExportedType),
        methodImplementationRows=md.GetTableRowCount(TableIndex.MethodImpl), interfaceImplementationRows=md.GetTableRowCount(TableIndex.InterfaceImpl),
        protectedMethodRows,protectedFieldRows,allVisibilities=true,completeInventory=false
    }));
    totals[0]+=types.GetArrayLength();
    totals[1]+=methods.GetArrayLength();
    totals[2]+=members.GetArrayLength();
    totals[3]+=bytes.LongLength;
}
Need(totals.SequenceEqual(new long[]{367,2531,1526,1274295}) &&
    totals.SequenceEqual(new[]{ "reportedTypes","publicMethods","publicMembers","reportBytes" }.Select(k=>root.GetProperty("totals").GetProperty(k).GetInt64())),"aggregate-counts");
Need(controls.SetEquals(new[]{ "missing-report","duplicate-report","report-digest-drift","duplicate-token","duplicate-key","binary-digest-drift" }),"negative-controls");
Need(retainedHashes.Count==26 && retainedHashes.All(x=>Hash(x.Key)==x.Value),"retained-artifact-drift");
Console.WriteLine("MATH-RS442-CONTROLS|missing-report=PASS|duplicate-report=PASS|report-digest-drift=PASS|duplicate-token=PASS|duplicate-key=PASS|binary-digest-drift=PASS");
Console.WriteLine("MATH-RS442-DECLARATION-EVIDENCE|assemblies=13|reportedTypes=367|publicMethods=2531|publicMembers=1526|reportBytes=1274295|negativeControls=6|completeInventory=false|publication=false|PASS");

static void Need(bool ok,string reason)
{
    if (!ok) throw new InvalidDataException(reason);
}
static string Text(JsonElement node,string name) => node.GetProperty(name).GetString() ?? throw new InvalidDataException("missing-"+name);
static string Sha(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));
static string Hash(string path)
{
    using var stream=File.OpenRead(path);
    return Convert.ToHexStringLower(SHA256.HashData(stream));
}
static byte[] ReadBounded(string path,int max)
{
    Need(File.Exists(path) && new FileInfo(path).Length is >0 && new FileInfo(path).Length<=max,"file-budget");
    var bytes=File.ReadAllBytes(path);
    Need(bytes.Length>0 && bytes.Length<=max,"file-budget");
    return bytes;
}
static void CheckRoster(IEnumerable<JsonElement> items,IEnumerable<string> names)
{
    var rows=items.Select(x=>Text(x,"assemblyName")).ToArray();
    var expected=names.ToHashSet(StringComparer.Ordinal);
    Need(rows.Length==13 && expected.Count==13 && rows.Distinct(StringComparer.Ordinal).Count()==13 &&
        rows.ToHashSet(StringComparer.Ordinal).SetEquals(expected),"report-roster");
}
static void VerifyReportBytes(byte[] bytes,JsonElement row)
{
    Need(bytes.LongLength==row.GetProperty("reportBytes").GetInt64() && Sha(bytes)==Text(row,"reportSha256"),"report-digest");
}
static DeclarationRow Declaration(JsonElement row,string kind)
{
    Need(kind is "method" or "field" or "property","unsupported-returned-kind");
    return new(row.GetProperty("MetadataToken").GetInt32(),kind,Text(row,"DeclaringType"),Text(row,"Name"),
        Text(row,"SignatureHex"),kind=="method"?row.GetProperty("GenericArity").GetInt32():0);
}
static void CheckTokens(IEnumerable<DeclarationRow> rows)
{
    var tokens=new HashSet<int>();
    foreach(var row in rows) Need(row.Token>0 && tokens.Add(row.Token),"duplicate-token");
}
static void CheckKeys(IEnumerable<DeclarationRow> rows)
{
    var keys=new HashSet<(string Kind,string DeclaringType,string Name,string Signature,int Arity)>();
    foreach(var row in rows) Need(keys.Add((row.Kind,row.DeclaringType,row.Name,row.Signature,row.Arity)),"duplicate-key");
}
static void Expect(string reason,Action action)
{
    try { action(); }
    catch(InvalidDataException error) when(error.Message==reason) { return; }
    throw new InvalidDataException("negative-control-not-refused-"+reason);
}

static void VerifyM13AccountingGaps(bool verifyProjection=false,bool currentProjection=false)
{
    var sourcePin = currentProjection?"6a7b3251e3b22eee00008ff6f633daab5cca6c31":"38636fae61098a32e1862995615dc3b8b4aca561";
    var workspace = currentProjection?"build/artifacts/m13-rs604-da06fffc9636":"build/artifacts/m13-rs596-c1f26b4a0bf0";
    var observation = currentProjection?"build/artifacts/m13-rs605-provider-3532d1968727/observation":"build/artifacts/m13-rs597-provider-33751ac39687/observation";
    var summarySha = currentProjection?"43f9f670acbee26c88b7887bbc13dea29535adbe9aca21170ae25edd648c3c61":"f47a66679f4bbffd609046f7d0752aa2f37d48a3e45c8ba16d4866489c372a01";
    var snapshotSha = currentProjection?"feee4600024b6340f8eef973ebc8d8265c596e75d720007226980e002408405c":"2b04a15adb459b1524e822259ddef5e7515840784fea787381f91c237449861c";
    var identitySha = currentProjection?"ea8500a7d7ab187de9c22480a5d08928fa470c27e14939b677abc9ac24683693":"b7998ed8992b97d99db11785baab8116fc84c4260221d45f7d1463e5e28e2401";
    const string projectSha = "6f51ea9d28fe073d6ce4ae7429c6176881584f006e53a40fad25d6746feb4da0";
    var dependencySha = currentProjection?"4476370e0c0f7c7177118df49684d5b0354ac123d2fe7c8dbe41f038ed75da22":"a4c8554dc2022c119a8c9ce52cc89068c83d2fd39ba63aadf468b250a9183de0";
    const string dllSha = "4050d684a8f3691af76c11da544bfbae7e83dfe54ac3e4a6dd72d61187b9fffe";
    const string archiveSha = "fac0b73151e55cbd8fbdbaa72a2fef16fb189bf23fa18d553141b950540b3db7";
    // The pinned producer's JSON serialization uses the actual numeric enum
    // values: RowDisposition.Unsupported=2, NullableApplication.Unsupported=4,
    // NullableApplication.NoDeclaredSource=1, AccessorSignature.Unsupported=2.
    const int unsupported = 2, unsupportedNullable = 4, noNullableSource = 1;
    var retainedHashes = new Dictionary<string,string>(StringComparer.Ordinal);
    void Pin(string path,string hash)
    {
        Need(File.Exists(path) && Hash(path)==hash,"retained-digest: "+path);
        Need(retainedHashes.TryAdd(path,hash),"duplicate-retained-path: "+path);
    }
    var snapshotPath=Path.Combine(workspace,"source-snapshot.json");
    var identityPath=Path.Combine(workspace,"assembly-identities.json");
    var summaryPath=Path.Combine(observation,"math-accounting-summary.jsonl");
    Pin(snapshotPath,snapshotSha);
    Pin(identityPath,identitySha);
    Pin(summaryPath,summarySha);
    Pin(Path.Combine(workspace,"evaluated-project-rows.jsonl"),projectSha);
    Pin(Path.Combine(workspace,"resolved-production-dependencies.jsonl"),dependencySha);
    using var snapshot=JsonDocument.Parse(ReadBounded(snapshotPath,262144));
    Need(Text(snapshot.RootElement,"sourceCommit")==sourcePin,"snapshot-source-pin");
    var inputs=snapshot.RootElement.GetProperty("inputs").EnumerateObject().ToArray();
    Need(inputs.Length==304 && inputs.Select(x=>x.Name).Distinct(StringComparer.Ordinal).Count()==304,"source-roster");
    Pin(Path.Combine(workspace,"Directory.Build.targets"),Text(snapshot.RootElement,"isolationTargetsSha256"));
    foreach(var item in inputs)
    {
        Need(!Path.IsPathRooted(item.Name) && !item.Name.Split('/').Any(s=>s is "" or "." or ".." or "bin" or "obj") &&
            !item.Name.Contains('\\') && !item.Name.Contains(':'),"unsafe-source-path");
        var hash=item.Value.GetString() ?? throw new InvalidDataException("missing-source-digest");
        Pin(item.Name,hash);
        Pin(Path.Combine(workspace,item.Name),hash);
    }
    using var identity=JsonDocument.Parse(ReadBounded(identityPath,131072));
    var ir=identity.RootElement;
    Need(Text(ir,"sourceCommit")==sourcePin && Text(ir,"sourceSnapshotSha256")==snapshotSha &&
        Text(ir,"evaluatedProjectRowsSha256")==projectSha && Text(ir,"resolvedDependencyRowsSha256")==dependencySha &&
        Text(ir,"sdk")=="11.0.100" && Text(ir,"configuration")=="Release" &&
        ir.GetProperty("auditEnabled").GetBoolean() && !ir.GetProperty("apiComplete").GetBoolean(),"identity-boundary");
    var witnesses=ir.GetProperty("assemblies").EnumerateArray().ToDictionary(x=>Text(x,"assemblyName"),StringComparer.Ordinal);
    Need(witnesses.Count==13,"assembly-roster");
    var accountingRun=currentProjection?"RS605":"RS597";
    using var receipt=JsonDocument.Parse(ReadBounded(".aura/workflow/reports/"+accountingRun+"/attempt-001.json",1048576));
    var rr=receipt.RootElement;
    Need(Text(rr,"runId")==accountingRun && Text(rr,"outcome")=="succeeded" &&
        rr.GetProperty("attempt").GetInt32()==1 && rr.GetProperty("boundaryViolations").GetArrayLength()==0 &&
        rr.GetProperty("priorInvocationFailures").GetProperty("firstPassSucceeded").GetBoolean(),"receipt-lineage");
    var validation=rr.GetProperty("validations").EnumerateArray().Single(x=>Text(x,"Id")== (currentProjection?"math-rs605-current-bounded-inventory-projection":"math-rs597-retained-assembly-accounting"));
    Need(validation.GetProperty("ExitCode").GetInt32()==0,"receipt-exit");
    var lines=Text(validation,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).ToArray();
    var prefix="MATH-"+accountingRun+"-ASSEMBLY|";
    var recorded=lines.Where(x=>x.StartsWith(prefix,StringComparison.Ordinal)).Select(x=>x[prefix.Length..]).ToArray();
    Need(recorded.Length==26 && Sha(System.Text.Encoding.UTF8.GetBytes(string.Join("\n",recorded)))==summarySha &&
        recorded.SequenceEqual(File.ReadAllLines(summaryPath),StringComparer.Ordinal),"receipt-summary-digest");
    Need(lines.Count(x=>x.StartsWith("MATH-"+accountingRun+"-MATH-ACCOUNTING|assemblies=13|policies=2|success=26|refused=0|reportBytes=28026631|summarySha256="+summarySha+"|",StringComparison.Ordinal) &&
        x.Contains("|workspace="+observation+"|limits=ceiling|mathRebuilt=false|completeInventory=false|publication=false|PASS",StringComparison.Ordinal))==1 &&
        lines.Count(x=>x.StartsWith("MATH-"+accountingRun+"-PROVIDER|id=dw.tools.nuget|version=20260.20261203.1001|archiveSha256="+archiveSha+"|dllSha256="+dllSha+"|",StringComparison.Ordinal))==1,
        "receipt-boundary");
    var rows=recorded.Select(x=>JsonSerializer.Deserialize<JsonElement>(x)).ToArray();
    string[] policies=["PublicOnly","PublicAndProtected"];
    var names=witnesses.Keys.SelectMany(n=>policies.Select(p=>n+"."+p)).ToHashSet(StringComparer.Ordinal);
    void Roster(IEnumerable<JsonElement> items)
    {
        var ids=items.Select(x=>Text(x,"assemblyName")+"."+Text(x,"policy")).ToArray();
        Need(ids.Length==26 && ids.Distinct(StringComparer.Ordinal).Count()==26 &&
            ids.ToHashSet(StringComparer.Ordinal).SetEquals(names),"report-roster");
    }
    Roster(rows);
    Expect("report-roster",()=>Roster(rows.Skip(1)));
    Expect("report-roster",()=>Roster(rows.Skip(1).Append(rows[1])));
    var files=names.Select(x=>x+".json").Append("math-accounting-summary.jsonl").ToHashSet(StringComparer.Ordinal);
    Need(Directory.EnumerateFileSystemEntries(observation).Select(x=>Path.GetFileName(x)!).ToHashSet(StringComparer.Ordinal).SetEquals(currentProjection?files.Append("math-inventory-projection.json"):files),
        "retained-file-roster");
    foreach(var witness in witnesses.Values)
    {
        var name=Text(witness,"assemblyName");
        Need(name.Length>0 && name.All(c=>char.IsAsciiLetterOrDigit(c)||c=='.') &&
            Text(witness,"targetPath")=="build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll","unsafe-primary-path");
        Pin(Path.Combine(workspace,Text(witness,"targetPath")),Text(witness,"sha256"));
        Pin(Path.Combine(workspace,"build/artifacts/obj",name,"project.assets.json"),Text(witness,"assetsSha256"));
    }

    var previousRows=new Dictionary<(string Name,string Policy),JsonElement>();
    var previousWitnesses=new Dictionary<string,JsonElement>(StringComparer.Ordinal);
    const string previousWorkspace="build/artifacts/m13-rs596-c1f26b4a0bf0";
    const string previousObservation="build/artifacts/m13-rs597-provider-33751ac39687/observation";
    int crossCompared=0;
    bool omittedControl=false;
    void ComparePayload(IEnumerable<JsonProperty> current,IEnumerable<JsonProperty> previous)
    {
        static Dictionary<string,string> Facts(IEnumerable<JsonProperty> properties)=>properties
            .Where(x=>x.Name is not ("SourceSha256" or "ModuleVersionId"))
            .ToDictionary(x=>x.Name,x=>x.Value.GetRawText(),StringComparer.Ordinal);
        var a=Facts(current);var b=Facts(previous);
        Need(a.Count==b.Count&&a.All(x=>b.TryGetValue(x.Key,out var value)&&value==x.Value),"current-accounting-payload-drift");
    }
    if(currentProjection)
    {
        using var rosterReceipt=JsonDocument.Parse(ReadBounded(".aura/workflow/reports/RS604/attempt-001.json",1048576));
        var rs604=rosterReceipt.RootElement;
        Need(Text(rs604,"runId")=="RS604"&&Text(rs604,"outcome")=="succeeded"&&rs604.GetProperty("attempt").GetInt32()==1&&
            Text(rs604.GetProperty("executor"),"toolVersion")=="0.1.82"&&rs604.GetProperty("boundaryViolations").GetArrayLength()==0&&
            rs604.GetProperty("priorInvocationFailures").GetProperty("firstPassSucceeded").GetBoolean(),"current-roster-receipt");
        var rosterValidation=rs604.GetProperty("validations").EnumerateArray().Single(x=>Text(x,"Id")=="math-rs604-current-green-assembly-roster");
        Need(rosterValidation.GetProperty("ExitCode").GetInt32()==0,"current-roster-exit");
        var rosterLines=Text(rosterValidation,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).ToArray();
        const string rosterPrefix="MATH-RS604-ASSEMBLY|";
        Need(rosterLines.Where(x=>x.StartsWith(rosterPrefix,StringComparison.Ordinal)).Select(x=>x[rosterPrefix.Length..])
            .SequenceEqual(ir.GetProperty("assemblies").EnumerateArray().Select(x=>x.GetRawText()),StringComparer.Ordinal)&&
            rosterLines.Count(x=>x=="MATH-RS604-ASSEMBLY-OBSERVATION|workspace="+workspace+"|sourceSnapshotSha256="+snapshotSha+
                "|identityReportSha256="+identitySha+"|sdk=11.0.100|rid=win-x64|projects=24|assemblies=13|inputs=304|lockedRestore=PASS|build=PASS|audit=true|apiComplete=false|publication=false|PASS")==1&&
            rosterLines.Count(x=>x=="MATH-RS604-CURRENT-ROSTER-PARITY|assemblies=13|normalizedDependenciesExact=13|sameBinaryBytes=0|sameMvid=0|sameAssetsBytes=0|sameSize=13|apiReobserved=false|apiComplete=false|publication=false|PASS")==1,
            "current-roster-receipt-markers");
        var previousSnapshot=Path.Combine(previousWorkspace,"source-snapshot.json");
        var previousIdentity=Path.Combine(previousWorkspace,"assembly-identities.json");
        Pin(previousSnapshot,"2b04a15adb459b1524e822259ddef5e7515840784fea787381f91c237449861c");
        Pin(previousIdentity,"b7998ed8992b97d99db11785baab8116fc84c4260221d45f7d1463e5e28e2401");
        using var priorSource=JsonDocument.Parse(ReadBounded(previousSnapshot,262144));
        Need(Text(priorSource.RootElement,"sourceCommit")=="38636fae61098a32e1862995615dc3b8b4aca561"&&
            priorSource.RootElement.GetProperty("inputs").GetRawText()==snapshot.RootElement.GetProperty("inputs").GetRawText()&&
            Text(priorSource.RootElement,"isolationTargetsSha256")==Text(snapshot.RootElement,"isolationTargetsSha256"),"current-selected-input-parity");
        using var oldIdentity=JsonDocument.Parse(ReadBounded(previousIdentity,131072));
        previousWitnesses=oldIdentity.RootElement.GetProperty("assemblies").EnumerateArray().ToDictionary(x=>Text(x,"assemblyName"),x=>x.Clone(),StringComparer.Ordinal);
        Need(previousWitnesses.Count==13&&previousWitnesses.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(witnesses.Keys),"previous-primary-roster");
        using var oldReceipt=JsonDocument.Parse(ReadBounded(".aura/workflow/reports/RS597/attempt-001.json",1048576));
        var old=oldReceipt.RootElement;
        Need(Text(old,"runId")=="RS597"&&Text(old,"outcome")=="succeeded"&&old.GetProperty("attempt").GetInt32()==1&&
            old.GetProperty("boundaryViolations").GetArrayLength()==0&&old.GetProperty("priorInvocationFailures").GetProperty("firstPassSucceeded").GetBoolean(),"previous-accounting-receipt");
        var oldValidation=old.GetProperty("validations").EnumerateArray().Single(x=>Text(x,"Id")=="math-rs597-retained-assembly-accounting");
        Need(oldValidation.GetProperty("ExitCode").GetInt32()==0,"previous-accounting-exit");
        const string oldPrefix="MATH-RS597-ASSEMBLY|";
        var oldLines=Text(oldValidation,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r'))
            .Where(x=>x.StartsWith(oldPrefix,StringComparison.Ordinal)).Select(x=>x[oldPrefix.Length..]).ToArray();
        var oldSummary=Path.Combine(previousObservation,"math-accounting-summary.jsonl");
        Pin(oldSummary,"f47a66679f4bbffd609046f7d0752aa2f37d48a3e45c8ba16d4866489c372a01");
        Need(oldLines.Length==26&&oldLines.SequenceEqual(File.ReadAllLines(oldSummary),StringComparer.Ordinal),"previous-summary-receipt");
        var previousReportRows=oldLines.Select(x=>JsonSerializer.Deserialize<JsonElement>(x)).ToArray();
        Roster(previousReportRows);
        previousRows=previousReportRows.ToDictionary(x=>(Text(x,"assemblyName"),Text(x,"policy")));
        Need(Directory.EnumerateFileSystemEntries(previousObservation).Select(x=>Path.GetFileName(x)!).ToHashSet(StringComparer.Ordinal).SetEquals(files),"previous-report-files");
        foreach(var oldWitness in previousWitnesses.Values)
        {
            var name=Text(oldWitness,"assemblyName");
            Need(Text(oldWitness,"targetPath")=="build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll","previous-primary-path");
            Pin(Path.Combine(previousWorkspace,Text(oldWitness,"targetPath")),Text(oldWitness,"sha256"));
            Pin(Path.Combine(previousWorkspace,"build/artifacts/obj",name,"project.assets.json"),Text(oldWitness,"assetsSha256"));
        }
    }

    var gaps=new List<M13GapWitness>();
    var totals=policies.ToDictionary(p=>p,_=>new long[6],StringComparer.Ordinal);
    bool driftTested=false;
    long reportBytes=0;
    foreach(var row in rows)
    {
        var name=Text(row,"assemblyName");
        var policy=Text(row,"policy");
        var witness=witnesses[name];
        Need(Text(row,"assemblySha256")==Text(witness,"sha256") && Text(row,"status")=="bounded-success" &&
            !row.GetProperty("completeInventory").GetBoolean(),"receipt-row-identity");
        var file=Path.Combine(observation,name+"."+policy+".json");
        var bytes=ReadBounded(file,4_300_000);
        VerifyReportBytes(bytes,row);
        Pin(file,Text(row,"reportSha256"));
        reportBytes+=bytes.Length;
        if(!driftTested)
        {
            var changed=(byte[])bytes.Clone();
            changed[0]^=1;
            Expect("report-digest",()=>VerifyReportBytes(changed,row));
        }
        using var doc=JsonDocument.Parse(bytes);
        var raw=doc.RootElement;
        var inv=raw.GetProperty("inventory");
        var dll=ReadBounded(Path.Combine(workspace,Text(witness,"targetPath")),67_108_864);
        Need(dll.LongLength==witness.GetProperty("byteCount").GetInt64() && Sha(dll)==Text(witness,"sha256"),"binary-digest");
        if(!driftTested)
        {
            var changed=(byte[])dll.Clone();
            changed[^1]^=1;
            Expect("binary-digest",()=>Need(Sha(changed)==Text(witness,"sha256"),"binary-digest"));
            driftTested=true;
        }
        using var pe=new PEReader(new MemoryStream(dll,writable:false));
        var md=pe.GetMetadataReader();
        Need(md.IsAssembly && md.GetGuid(md.GetModuleDefinition().Mvid)==Guid.Parse(Text(witness,"mvid")) &&
            Text(raw,"assemblyName")==name && Text(raw,"assemblySha256")==Text(witness,"sha256") &&
            Text(raw,"policy")==policy && Text(raw,"status")=="bounded-success" &&
            !raw.GetProperty("completeInventory").GetBoolean() && !inv.GetProperty("IsComplete").GetBoolean() &&
            Text(inv,"SourceSha256")==Text(witness,"sha256") &&
            inv.GetProperty("SourceBytes").GetInt64()==dll.LongLength &&
            Text(inv.GetProperty("Assembly"),"Name")==name &&
            Guid.Parse(Text(inv,"ModuleVersionId"))==Guid.Parse(Text(witness,"mvid")) &&
            inv.GetProperty("Visibility").GetInt32()==Array.IndexOf(policies,policy),"inventory-identity");
        if(currentProjection)
        {
            var oldRow=previousRows[(name,policy)];
            var oldWitness=previousWitnesses[name];
            Need(Text(oldRow,"status")=="bounded-success"&&!oldRow.GetProperty("completeInventory").GetBoolean()&&
                Text(oldRow,"assemblySha256")==Text(oldWitness,"sha256"),"previous-report-scope");
            var oldPath=Path.Combine(previousObservation,name+"."+policy+".json");
            var oldBytes=ReadBounded(oldPath,4_300_000);
            VerifyReportBytes(oldBytes,oldRow);
            Pin(oldPath,Text(oldRow,"reportSha256"));
            using var oldDoc=JsonDocument.Parse(oldBytes);
            var priorRaw=oldDoc.RootElement;var priorInv=priorRaw.GetProperty("inventory");
            Need(Text(priorRaw,"assemblyName")==name&&Text(priorRaw,"policy")==policy&&Text(priorRaw,"status")=="bounded-success"&&
                Text(priorRaw,"assemblySha256")==Text(oldWitness,"sha256")&&!priorRaw.GetProperty("completeInventory").GetBoolean()&&
                Text(priorInv,"SourceSha256")==Text(oldWitness,"sha256")&&Guid.Parse(Text(priorInv,"ModuleVersionId"))==Guid.Parse(Text(oldWitness,"mvid"))&&
                priorInv.GetProperty("SourceBytes").GetInt64()==oldWitness.GetProperty("byteCount").GetInt64()&&
                Text(priorInv.GetProperty("Assembly"),"Name")==name&&!priorInv.GetProperty("IsComplete").GetBoolean()&&
                priorInv.GetProperty("Visibility").GetInt32()==Array.IndexOf(policies,policy)&&
                Text(inv,"SourceSha256")!=Text(priorInv,"SourceSha256")&&
                Guid.Parse(Text(inv,"ModuleVersionId"))!=Guid.Parse(Text(priorInv,"ModuleVersionId")),"separate-physical-identities");
            ComparePayload(inv.EnumerateObject(),priorInv.EnumerateObject());
            Need(row.GetProperty("details").GetRawText()==oldRow.GetProperty("details").GetRawText(),"current-summary-detail-drift");
            if(!omittedControl)
            {
                Expect("current-accounting-payload-drift",()=>ComparePayload(inv.EnumerateObject().Where(x=>x.Name!="Rows"),priorInv.EnumerateObject()));
                omittedControl=true;
            }
            crossCompared++;
        }
        var ledger=inv.GetProperty("Rows").EnumerateArray().ToArray();
        var tokens=ledger.Where(x=>x.GetProperty("MetadataToken").ValueKind==JsonValueKind.Number)
            .ToDictionary(x=>x.GetProperty("MetadataToken").GetInt32());
        string Disposition(int token)
        {
            if(!tokens.TryGetValue(token,out var entry)) return "outside-declaration-ledger";
            return entry.GetProperty("Disposition").GetInt32() switch
            {
                0=>"included",1=>"excluded",2=>"unsupported",
                _=>throw new InvalidDataException("unknown-row-disposition")
            };
        }
        int Token(JsonElement x,string field)=>x.GetProperty(field).GetInt32();
        string MethodName(int token)
        {
            Need((token>>24)==(int)TableIndex.MethodDef && tokens.ContainsKey(token),"method-token");
            var m=md.GetMethodDefinition(MetadataTokens.MethodDefinitionHandle(token&0x00ffffff));
            return md.GetString(m.Name);
        }
        void Add(string category,string reason,string subject,string scope,int owner,int physicalRow,int? sequence=null)
        {
            Need(!string.IsNullOrWhiteSpace(reason) && !string.IsNullOrWhiteSpace(subject),"missing-gap-reason");
            gaps.Add(new(name,policy,category,reason,subject,scope,owner,physicalRow,sequence));
        }
        var detail=row.GetProperty("details");
        var t=totals[policy];
        Need(ledger.Length==detail.GetProperty("ledgerRows").GetInt32(),"ledger-summary-count");
        t[0]+=ledger.Length;
        var unsupportedRows=ledger.Where(x=>x.GetProperty("Disposition").GetInt32()==unsupported).ToArray();
        Need(unsupportedRows.Length==Count(detail.GetProperty("dispositions"),"Unsupported"),"unsupported-ledger-count");
        foreach(var item in unsupportedRows)
        {
            var table=Text(item,"Table");
            var reason=Text(item,"Reason");
            // RS597 observed only this physical category. A changed category
            // requires review, not a silently widened policy.
            Need(table=="CustomAttribute" && reason=="attribute-owner-unsupported","unexpected-unsupported-row");
            int physical=Token(item,"Row");
            var handle=MetadataTokens.CustomAttributeHandle(physical);
            var attribute=md.GetCustomAttribute(handle);
            int owner=MetadataTokens.GetToken(attribute.Parent);
            Need(owner==Token(item,"OwnerToken") && MetadataTokens.GetToken(handle)==Token(item,"MetadataToken"),
                "attribute-owner-token");
            Add("physical-attribute",reason,attribute.Parent.Kind.ToString(),Disposition(owner),owner,physical);
        }
        t[1]+=unsupportedRows.Length;
        int nullableSlotCount=0, noSourceCount=0, nullableMemberCount=0, accessorCount=0;
        foreach(var slot in inv.GetProperty("ParameterSlots").EnumerateArray())
        {
            var app=slot.GetProperty("NullableApplication");
            if(app.ValueKind!=JsonValueKind.Object) continue;
            int status=Token(app,"Status");
            if(status!=unsupportedNullable && status!=noNullableSource) continue;
            int owner=Token(slot,"OwnerToken");
            string methodName=MethodName(owner);
            int sequence=Token(slot,"Sequence");
            var physical=slot.GetProperty("Row");
            int rowNumber=physical.ValueKind==JsonValueKind.Number ? physical.GetInt32():0;
            if(rowNumber>0)
            {
                var h=MetadataTokens.ParameterHandle(rowNumber);
                var parameter=md.GetParameter(h);
                Need(parameter.SequenceNumber==sequence && Token(slot,"MetadataToken")==MetadataTokens.GetToken(h) &&
                    md.GetMethodDefinition(MetadataTokens.MethodDefinitionHandle(owner&0x00ffffff)).GetParameters().Contains(h),
                    "parameter-slot-owner");
            }
            Add(status==unsupportedNullable?"nullable-slot":"nullable-slot-no-source",Text(app,"Reason"),
                sequence==0?"return": "parameter",Disposition(owner),owner,rowNumber,sequence);
            if(status==unsupportedNullable) nullableSlotCount++; else noSourceCount++;
            Need(methodName.Length>0,"method-name");
        }
        foreach(var member in inv.GetProperty("MemberNullableFacts").EnumerateArray())
        {
            var app=member.GetProperty("Application");
            if(Token(app,"Status")!=unsupportedNullable) continue;
            int token=Token(member,"MetadataToken");
            Add("nullable-member",Text(app,"Reason"),Text(member,"MemberKind"),Disposition(token),token,token&0x00ffffff);
            nullableMemberCount++;
        }
        foreach(var relation in inv.GetProperty("MethodSemantics").EnumerateArray())
        {
            if(Token(relation,"SignatureStatus")!=unsupported) continue;
            int association=Token(relation,"AssociationToken"), method=Token(relation,"MethodToken");
            int physical=Token(relation,"Row");
            string role=Text(relation,"Role");
            var mh=MetadataTokens.MethodDefinitionHandle(method&0x00ffffff);
            _=MethodName(method);
            var methodOwner=MetadataTokens.GetToken(md.GetMethodDefinition(mh).GetDeclaringType());
            Need(methodOwner==Token(relation,"DeclaringTypeToken"),"accessor-owner");
            if((association>>24)==(int)TableIndex.Property)
            {
                var access=md.GetPropertyDefinition(MetadataTokens.PropertyDefinitionHandle(association&0x00ffffff)).GetAccessors();
                Need(role switch { "getter"=>access.Getter==mh,"setter"=>access.Setter==mh,"other"=>access.Others.Contains(mh),_=>false },
                    "property-accessor-relation");
            }
            else if((association>>24)==(int)TableIndex.Event)
            {
                var access=md.GetEventDefinition(MetadataTokens.EventDefinitionHandle(association&0x00ffffff)).GetAccessors();
                Need(role switch { "add"=>access.Adder==mh,"remove"=>access.Remover==mh,"raise"=>access.Raiser==mh,"other"=>access.Others.Contains(mh),_=>false },
                    "event-accessor-relation");
            }
            else throw new InvalidDataException("unsupported-association-kind");
            var semanticRow=ledger.Single(x=>Text(x,"Table")=="MethodSemantics" && Token(x,"Row")==physical);
            Need(Token(semanticRow,"OwnerToken")==association,"semantic-ledger-owner");
            Add("accessor-compatibility",Text(relation,"SignatureReason"),role,
                "association-"+Disposition(association)+"/method-"+Disposition(method),association,physical);
            accessorCount++;
        }
        Need(nullableSlotCount==Count(detail.GetProperty("nullableSlots"),"Unsupported") &&
            noSourceCount==Count(detail.GetProperty("nullableSlots"),"NoDeclaredSource") &&
            nullableMemberCount==Count(detail.GetProperty("nullableMembers"),"Unsupported") &&
            accessorCount==Count(detail.GetProperty("semantics"),"Unsupported"),"semantic-summary-count");
        t[2]+=nullableSlotCount; t[3]+=nullableMemberCount; t[4]+=accessorCount; t[5]+=noSourceCount;
    }
    Need(reportBytes==28_026_631 && driftTested &&
        totals.Values.All(x=>x.SequenceEqual(new long[]{20405,127,378,104,537,20})),
        "observed-gap-aggregate");
    Need(retainedHashes.All(x=>Hash(x.Key)==x.Value),"post-observation-retained-drift");
    var grouped=gaps.GroupBy(x=>(x.Policy,x.Category,x.Reason,x.Subject,x.Scope))
        .OrderBy(x=>x.Key.Policy,StringComparer.Ordinal).ThenBy(x=>x.Key.Category,StringComparer.Ordinal)
        .ThenBy(x=>x.Key.Reason,StringComparer.Ordinal).ThenBy(x=>x.Key.Subject,StringComparer.Ordinal)
        .ThenBy(x=>x.Key.Scope,StringComparer.Ordinal)
        .Select(x=>new { policy=x.Key.Policy,category=x.Key.Category,reason=x.Key.Reason,subject=x.Key.Subject,
            scope=x.Key.Scope,count=x.Count(),assemblies=x.Select(y=>y.Assembly).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray(),
            example=x.First() }).ToArray();
    Need(grouped.Sum(x=>x.count)==gaps.Count && gaps.Count==2332,"gap-witness-roster");
    if(currentProjection)
    {
        Need(crossCompared==26&&omittedControl,"current-cross-comparison");
        using var frontier=JsonDocument.Parse(ReadBounded("docs/engineering/m13-metadata-green-frontier-rs600.json",262144));
        var ledger600=frontier.RootElement.GetProperty("gapReview");
        var expectedGroups=ledger600.GetProperty("groups").EnumerateArray().ToDictionary(x=>
            (Text(x,"policy"),Text(x,"category"),Text(x,"reason"),Text(x,"subject"),Text(x,"scope")),x=>x.GetProperty("count").GetInt32());
        Need(expectedGroups.Count==18&&grouped.Length==18&&grouped.All(x=>expectedGroups.TryGetValue((x.policy,x.category,x.reason,x.subject,x.scope),out var count)&&count==x.count),
            "current-gap-group-drift");
        var restrictions=ledger600.GetProperty("semanticPolicies").EnumerateArray().ToDictionary(x=>Text(x,"category"),StringComparer.Ordinal);
        var expectedRestrictions=new Dictionary<string,(string Reason,int Count)>(StringComparer.Ordinal)
        {
            ["accessor-compatibility"]=("accessor-type-encoding-not-qualified",537),
            ["nullable-member"]=("nullable-generic-value-type-shape",104),
            ["nullable-slot"]=("nullable-generic-value-type-shape",378),
            ["nullable-slot-no-source"]=("nullable-source-absent",20),
            ["physical-attribute"]=("attribute-owner-unsupported",127)
        };
        Need(restrictions.Count==5&&expectedRestrictions.All(x=>restrictions.TryGetValue(x.Key,out var item)&&
            Text(item,"reason")==x.Value.Reason&&item.GetProperty("perPolicy").GetInt32()==x.Value.Count&&
            !string.IsNullOrWhiteSpace(Text(item,"restriction"))&&!string.IsNullOrWhiteSpace(Text(item,"disposition"))&&
            policies.All(p=>gaps.Count(g=>g.Policy==p&&g.Category==x.Key&&g.Reason==x.Value.Reason)==x.Value.Count)),
            "current-semantic-policy-drift");
        foreach(var entry in expectedRestrictions.OrderBy(x=>x.Key,StringComparer.Ordinal))
            Console.WriteLine("MATH-RS606-SEMANTIC-RESTRICTION|category="+entry.Key+"|reason="+entry.Value.Reason+
                "|perPolicy="+entry.Value.Count+"|semanticUseAuthorized=false|PASS");
    }
    if(verifyProjection)
    {
        var projectionWorkspace=currentProjection?observation:"build/artifacts/m13-rs597-provider-a865092c0330/observation";
        var projectionSha=currentProjection?"79524580db006fb9069438d8db28b0813f7a7744e2e1e365c2911339cd3c8fd3":"6abfbc4c719b0ba9775b9f43e50fa43994f33de8737630eab446de51695f235e";
        const int projectionBytes=28_023_409;
        var projectionRun=currentProjection?"RS605":"RS601";
        using var delivered=JsonDocument.Parse(ReadBounded(".aura/workflow/reports/"+projectionRun+"/attempt-001.json",1048576));
        var dr=delivered.RootElement;
        Need(Text(dr,"runId")==projectionRun&&Text(dr,"outcome")=="succeeded"&&
            dr.GetProperty("attempt").GetInt32()==1&&Text(dr.GetProperty("executor"),"toolVersion")=="0.1.82"&&
            dr.GetProperty("boundaryViolations").GetArrayLength()==0&&
            dr.GetProperty("priorInvocationFailures").GetProperty("firstPassSucceeded").GetBoolean(),"projection-receipt");
        var focused=dr.GetProperty("validations").EnumerateArray().Single(x=>Text(x,"Id")== (currentProjection?"math-rs605-current-bounded-inventory-projection":"math-rs601-build-time-inventory-projection"));
        Need(focused.GetProperty("ExitCode").GetInt32()==0,"projection-receipt-exit");
        var freshLines=Text(focused,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).ToArray();
        Need(freshLines.Count(x=>x=="MATH-RS601-PROJECTION|assemblies=13|observations=26|bytes=28023409|sha256="+projectionSha+
            "|isComplete=false|semanticUseAuthorized=false|runtimeAdmission=false|PASS")==1&&
            freshLines.Count(x=>x=="MATH-RS601-PROJECTION-CONTROLS|missing=refused|duplicate=refused|scopeDrift=refused|completeness=refused|rows=refused|declarations=refused|malformed=refused|reverseOrder=identical|PASS")==1&&
            freshLines.Count(x=>x=="MATH-"+accountingRun+"-MATH-ACCOUNTING|assemblies=13|policies=2|success=26|refused=0|reportBytes=28026631|summarySha256="+summarySha+
                "|workspace="+projectionWorkspace+"|limits=ceiling|mathRebuilt=false|completeInventory=false|publication=false|PASS")==1&&
            freshLines.Count(x=>x=="MATH-"+accountingRun+"-PROVIDER-LOCK|packages=6|lockSha256=84f0b577fee5292626e61ff5f800d986747bb1a919a36bb16ac7c788edd4be81|PASS")==1&&
            freshLines.Count(x=>x.StartsWith("MATH-"+accountingRun+"-PROVIDER|id=dw.tools.nuget|version=20260.20261203.1001|archiveSha256="+archiveSha+"|dllSha256="+dllSha+"|",StringComparison.Ordinal)&&
                x.EndsWith("|acquisition=physical-version-directory|roster="+(currentProjection?"RS604":"RS596")+"|freshLockedCache=true|PASS",StringComparison.Ordinal))==1,
            "projection-receipt-markers");
        var freshRecorded=freshLines.Where(x=>x.StartsWith(prefix,StringComparison.Ordinal)).Select(x=>x[prefix.Length..]).ToArray();
        Need(freshRecorded.SequenceEqual(recorded,StringComparer.Ordinal),"fresh-observation-receipt-drift");
        var freshSummary=Path.Combine(projectionWorkspace,"math-accounting-summary.jsonl");
        if(!currentProjection)Pin(freshSummary,summarySha);
        Need(File.ReadAllLines(freshSummary).SequenceEqual(recorded,StringComparer.Ordinal),"fresh-summary-drift");
        var projectedFile=Path.Combine(projectionWorkspace,"math-inventory-projection.json");
        var expectedFiles=files.Append("math-inventory-projection.json").ToHashSet(StringComparer.Ordinal);
        Need(Directory.EnumerateFileSystemEntries(projectionWorkspace).Select(x=>Path.GetFileName(x)!).ToHashSet(StringComparer.Ordinal)
            .SetEquals(expectedFiles),"projection-file-roster");
        var data=ReadBounded(projectedFile,134_217_728);
        void CheckProjectionDigest(byte[] value)=>Need(value.Length==projectionBytes&&Sha(value)==projectionSha,"projection-digest");
        CheckProjectionDigest(data);
        Pin(projectedFile,projectionSha);
        var drift=(byte[])data.Clone(); drift[^1]^=1;
        Expect("projection-digest",()=>CheckProjectionDigest(drift));
        using var projected=JsonDocument.Parse(data);
        var pr=projected.RootElement;
        void CheckHeader(JsonElement value)
        {
            Need(value.GetProperty("schemaVersion").GetInt32()==1&&Text(value,"kind")=="math-build-time-declaration-inventory"&&
                !value.GetProperty("isComplete").GetBoolean()&&!value.GetProperty("semanticUseAuthorized").GetBoolean()&&
                !value.GetProperty("runtimeAdmission").GetBoolean(),"projection-boundary");
        }
        CheckHeader(pr);
        using(var admitted=JsonDocument.Parse("""{"schemaVersion":1,"kind":"math-build-time-declaration-inventory","isComplete":false,"semanticUseAuthorized":true,"runtimeAdmission":false}"""))
            Expect("projection-boundary",()=>CheckHeader(admitted.RootElement));
        var provenance=pr.GetProperty("provenance");
        var provenanceFacts=new Dictionary<string,string>(StringComparer.Ordinal)
        {
            ["SourceCommit"]=sourcePin,["SourceSnapshotSha256"]=snapshotSha,["AssemblyIdentitiesSha256"]=identitySha,
            ["EvaluatedProjectsSha256"]=projectSha,["ResolvedDependenciesSha256"]=dependencySha,
            ["ProviderPackage"]="dw.tools.nuget",["ProviderVersion"]="20260.20261203.1001",
            ["ProviderArchiveSha256"]=archiveSha,["ProviderDllSha256"]=dllSha,
            ["ProviderLockSha256"]="84f0b577fee5292626e61ff5f800d986747bb1a919a36bb16ac7c788edd4be81",
            ["Sdk"]="11.0.100",["TargetFramework"]="net11.0",["Configuration"]="Release"
        };
        Need(provenance.EnumerateObject().Count()==provenanceFacts.Count&&provenanceFacts.All(x=>Text(provenance,x.Key)==x.Value),
            "projection-provenance");
        var entries=pr.GetProperty("entries").EnumerateArray().ToArray();
        var ordered=witnesses.Keys.Order(StringComparer.Ordinal).SelectMany(n=>policies.Order(StringComparer.Ordinal).Select(p=>(n,p))).ToArray();
        void CheckProjectionRoster(IEnumerable<JsonElement> items)
        {
            var keys=items.Select(x=>(Text(x,"assemblyName"),Text(x,"policy"))).ToArray();
            Need(keys.SequenceEqual(ordered)&&keys.Distinct().Count()==26,"projection-roster");
        }
        Need(pr.GetProperty("assemblies").GetInt32()==13&&pr.GetProperty("observations").GetInt32()==26,"projection-counts");
        CheckProjectionRoster(entries);
        Expect("projection-roster",()=>CheckProjectionRoster(entries.Skip(1)));
        Expect("projection-roster",()=>CheckProjectionRoster(entries.Skip(1).Append(entries[1])));
        Expect("projection-roster",()=>CheckProjectionRoster(entries.Reverse()));
        var receiptByKey=rows.ToDictionary(x=>(Text(x,"assemblyName"),Text(x,"policy")));
        var counts=policies.ToDictionary(p=>p,_=>new long[6],StringComparer.Ordinal);
        int matched=0;
        void CompareInventory(JsonElement actual,JsonElement retained)
        {
            // Exact serialized inventory equality includes every field and every
            // array order, not merely selected counts or a producer summary.
            Need(actual.GetRawText()==retained.GetRawText(),"projection-inventory-drift");
        }
        foreach(var entry in entries)
        {
            var name=Text(entry,"assemblyName"); var policy=Text(entry,"policy");
            var expectedWitness=witnesses[name]; var witness=entry.GetProperty("witness");
            Need(entry.EnumerateObject().Count()==5&&!entry.GetProperty("semanticUseAuthorized").GetBoolean()&&
                witness.EnumerateObject().Count()==6&&Text(witness,"Name")==name&&
                Text(witness,"Version")==Text(expectedWitness,"assemblyVersion")&&
                Guid.Parse(Text(witness,"Mvid"))==Guid.Parse(Text(expectedWitness,"mvid"))&&
                Text(witness,"Sha256")==Text(expectedWitness,"sha256")&&
                witness.GetProperty("ByteCount").GetInt64()==expectedWitness.GetProperty("byteCount").GetInt64()&&
                Text(witness,"AssetsSha256")==Text(expectedWitness,"assetsSha256"),"projection-witness");
            var row=receiptByKey[(name,policy)];
            var filename=name+"."+policy+".json";
            var retainedPath=Path.Combine(observation,filename);
            var freshPath=Path.Combine(projectionWorkspace,filename);
            var retainedBytes=ReadBounded(retainedPath,4_300_000);
            VerifyReportBytes(retainedBytes,row);
            if(!currentProjection)
            {
                var freshBytes=ReadBounded(freshPath,4_300_000);
                VerifyReportBytes(freshBytes,row);
                Pin(freshPath,Text(row,"reportSha256"));
                Need(retainedBytes.SequenceEqual(freshBytes),"fresh-observation-byte-drift");
            }
            using var retainedDoc=JsonDocument.Parse(retainedBytes);
            var retainedInventory=retainedDoc.RootElement.GetProperty("inventory");
            var inv=entry.GetProperty("inventory");
            CompareInventory(inv,retainedInventory);
            if(matched==0)
            {
                using var omitted=JsonDocument.Parse("{}");
                Expect("projection-inventory-drift",()=>CompareInventory(omitted.RootElement,retainedInventory));
            }
            Need(!inv.GetProperty("IsComplete").GetBoolean()&&Text(inv,"SourceSha256")==Text(witness,"Sha256")&&
                inv.GetProperty("Visibility").GetInt32()==Array.IndexOf(policies,policy),"projection-inventory-boundary");
            var c=counts[policy];
            c[0]+=inv.GetProperty("Rows").GetArrayLength();
            c[1]+=inv.GetProperty("Types").GetArrayLength();
            c[2]+=inv.GetProperty("Methods").GetArrayLength();
            c[3]+=inv.GetProperty("Fields").GetArrayLength();
            c[4]+=inv.GetProperty("Properties").GetArrayLength();
            c[5]+=inv.GetProperty("Events").GetArrayLength();
            matched++;
        }
        Need(matched==26&&counts["PublicOnly"].SequenceEqual(new long[]{20405,302,2537,777,749,0})&&
            counts["PublicAndProtected"].SequenceEqual(new long[]{20405,302,2566,777,761,0})&&
            gaps.Count==2332&&grouped.Length==18&&retainedHashes.All(x=>Hash(x.Key)==x.Value),"projection-aggregate");
        if(currentProjection)
        {
            Console.WriteLine("MATH-RS606-CURRENT-PROJECTION-VERIFICATION|assemblies=13|policies=2|inventoriesExact="+matched+
                "|previousAccountingParity="+crossCompared+"|physicalIdentitiesDifferent=26|rowsPerPolicy=20405|gapWitnesses=2332|gapGroups=18|semanticPolicies=5|sourceInputs=304|bytes="+data.Length+
                "|sha256="+projectionSha+"|provenance=exact|missing=refused|duplicate=refused|order=refused|digestDrift=refused|inventoryOmission=refused|semanticEscalation=refused|isComplete=false|semanticUseAuthorized=false|runtimeAdmission=false|publication=false|PASS");
            return;
        }
        Console.WriteLine("MATH-RS602-PROJECTION-VERIFICATION|assemblies=13|policies=2|inventoriesExact="+matched+
            "|freshReportsByteIdentical=26|rowsPerPolicy=20405|gapWitnesses=2332|gapGroups=18|sourceInputs=304|bytes="+data.Length+
            "|sha256="+projectionSha+"|provenance=exact|missing=refused|duplicate=refused|order=refused|digestDrift=refused|inventoryOmission=refused|semanticEscalation=refused|isComplete=false|runtimeAdmission=false|publication=false|PASS");
        return;
    }
    var outDir=Path.Combine("build","artifacts","m13-rs598-gap-review-"+Guid.NewGuid().ToString("N")[..12]);
    Directory.CreateDirectory(outDir);
    var witnessPath=Path.Combine(outDir,"gap-witnesses.jsonl");
    var witnessBytes=System.Text.Encoding.UTF8.GetBytes(string.Join("\n",gaps.Select(x=>JsonSerializer.Serialize(x))));
    Need(witnessBytes.Length<=4_194_304,"gap-witness-budget");
    File.WriteAllBytes(witnessPath,witnessBytes);
    Need(Hash(witnessPath)==Sha(witnessBytes),"gap-witness-digest");
    var groupLines=grouped.Select(x=>JsonSerializer.Serialize(x)).ToArray();
    Need(System.Text.Encoding.UTF8.GetByteCount(string.Join("\n",groupLines))<=131072,"gap-summary-budget");
    foreach(var line in groupLines) Console.WriteLine("MATH-RS598-GAP-GROUP|"+line);
    Console.WriteLine("MATH-RS598-GAP-REVIEW|assemblies=13|policies=2|physicalUnsupportedPerPolicy=127|nullableSlotsUnsupportedPerPolicy=378|nullableMembersUnsupportedPerPolicy=104|accessorsUnsupportedPerPolicy=537|nullableSlotsNoSourcePerPolicy=20|witnesses="+gaps.Count+
        "|groups="+grouped.Length+"|witnessSha256="+Hash(witnessPath)+"|workspace="+outDir.Replace('\\','/')+
        "|missing=refused|duplicate=refused|reportDrift=refused|binaryDrift=refused|completeInventory=false|publication=false|PASS");

    static int Count(JsonElement value,string key)=>value.TryGetProperty(key,out var found)?found.GetInt32():0;
}


static void VerifyM13SelectedBindingImpact()
{
    const string workspace="build/artifacts/m13-rs596-c1f26b4a0bf0";
    const string observation="build/artifacts/m13-rs597-provider-33751ac39687/observation";
    const string gapPath="build/artifacts/m13-rs598-gap-review-7d71215dea18/gap-witnesses.jsonl";
    const string gapSha="9f145a14e75828b5f803350e64326997fb41aab9f10c731ee221fd4259a92625";
    const string summarySha="f47a66679f4bbffd609046f7d0752aa2f37d48a3e45c8ba16d4866489c372a01";
    const string identitySha="b7998ed8992b97d99db11785baab8116fc84c4260221d45f7d1463e5e28e2401";
    const string snapshotSha="2b04a15adb459b1524e822259ddef5e7515840784fea787381f91c237449861c";
    var pins=new Dictionary<string,string>(StringComparer.Ordinal);
    byte[] Pin(string path,string digest,int max)
    {
        var bytes=ReadBounded(path,max);
        Need(Sha(bytes)==digest&&pins.TryAdd(path,digest),"pinned-impact-input");
        return bytes;
    }
    var gapBytes=Pin(gapPath,gapSha,4194304);
    var gaps=System.Text.Encoding.UTF8.GetString(gapBytes).Split('\n')
        .Select(x=>JsonSerializer.Deserialize<M13GapWitness>(x)??throw new InvalidDataException("gap-row")).ToArray();
    Need(gaps.Length==2332&&gaps.Distinct().Count()==2332,"gap-witness-roster");
    using var gapReceipt=JsonDocument.Parse(ReadBounded(".aura/workflow/reports/RS598/attempt-001.json",1048576));
    var gr=gapReceipt.RootElement;
    Need(Text(gr,"runId")=="RS598"&&Text(gr,"outcome")=="succeeded"&&gr.GetProperty("attempt").GetInt32()==1&&
        gr.GetProperty("boundaryViolations").GetArrayLength()==0&&
        gr.GetProperty("priorInvocationFailures").GetProperty("firstPassSucceeded").GetBoolean(),"gap-receipt");
    var gv=gr.GetProperty("validations").EnumerateArray().Single(x=>Text(x,"Id")=="math-rs598-retained-accounting-gap-review");
    Need(gv.GetProperty("ExitCode").GetInt32()==0&&Text(gv,"StandardOutput").Contains(
        "witnesses=2332|groups=18|witnessSha256="+gapSha+"|workspace=build/artifacts/m13-rs598-gap-review-7d71215dea18",StringComparison.Ordinal),
        "gap-receipt-digest");

    using var snapshot=JsonDocument.Parse(Pin(Path.Combine(workspace,"source-snapshot.json"),snapshotSha,262144));
    Need(Text(snapshot.RootElement,"sourceCommit")=="38636fae61098a32e1862995615dc3b8b4aca561","source-pin");
    using var identities=JsonDocument.Parse(Pin(Path.Combine(workspace,"assembly-identities.json"),identitySha,131072));
    var assemblies=identities.RootElement.GetProperty("assemblies").EnumerateArray().ToDictionary(x=>Text(x,"assemblyName"),StringComparer.Ordinal);
    Need(assemblies.Count==13&&!identities.RootElement.GetProperty("apiComplete").GetBoolean(),"identity-roster");
    var summary=System.Text.Encoding.UTF8.GetString(Pin(Path.Combine(observation,"math-accounting-summary.jsonl"),summarySha,131072));
    var summaries=summary.Split('\n').Select(x=>JsonSerializer.Deserialize<JsonElement>(x)).ToArray();
    Need(summaries.Length==26&&summaries.Select(x=>(Text(x,"assemblyName"),Text(x,"policy"))).Distinct().Count()==26,"summary-roster");

    using var manifest=JsonDocument.Parse(ReadBounded("docs/discovery/qualification/m8-discovery-manifest.json",131072));
    using var selection=JsonDocument.Parse(ReadBounded("docs/discovery/qualification/m8-selected-clr-bindings.json",131072));
    var caps=manifest.RootElement.GetProperty("capabilities").EnumerateArray().ToArray();
    var selections=selection.RootElement.GetProperty("bindings").EnumerateArray().ToArray();
    Need(caps.Length==4&&selections.Length==4&&manifest.RootElement.GetProperty("brokerCandidateIds").GetArrayLength()==0&&
        selection.RootElement.GetProperty("brokerReadyCount").GetInt32()==0,"frozen-capability-roster");
    var expected=new[]
    {
        new M13DirectBinding("math.quantity.exact-pipeline.evaluate","src/projects/dw.tools.math.composition/ExactQuantityPipeline.cs",
            "Dw.Tools.Math.Composition.ExactQuantityPipeline","Evaluate",["steps"],
            ["Dw.Tools.Math.Composition.ExactPipelineStep","Dw.Tools.Math.Composition.ExactPipelineResult"]),
        new M13DirectBinding("math.replay.try-evaluate","src/projects/dw.tools.math.composition/ExactReplayContracts.cs",
            "Dw.Tools.Math.Composition.ExactReplayRunner","TryRun",["steps","context","cache","cancellationToken"],
            ["Dw.Tools.Math.Composition.ExactPipelineStep","Dw.Tools.Math.Composition.ExactReplayContext","Dw.Tools.Math.Composition.ExactReplayCache","Dw.Tools.Math.Composition.ExactReplayAttempt"]),
        new M13DirectBinding("math.ir.canonical.encode","src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs",
            "Dw.Tools.Math.Ir.IrCanonicalJsonCodec","Encode",["root"],["Dw.Tools.Math.Ir.IrNode"]),
        new M13DirectBinding("math.ir.hash.semantic","src/projects/dw.tools.math.ir/IrCanonicalHashes.cs",
            "Dw.Tools.Math.Ir.IrCanonicalHashes","SemanticStructuralSha256",["node"],["Dw.Tools.Math.Ir.IrNode"])
    };
    Need(caps.Select(x=>Text(x,"capabilityId")).SequenceEqual(expected.Select(x=>x.Id),StringComparer.Ordinal),"capability-id-order");
    foreach(var item in expected)
    {
        var digest=Text(snapshot.RootElement.GetProperty("inputs"),item.Source);
        _=Pin(item.Source,digest,1048576);
        _=Pin(Path.Combine(workspace,item.Source),digest,1048576);
    }

    var results=new List<string>();
    var directKeys=new Dictionary<string,string>(StringComparer.Ordinal);
    var observedGaps=new HashSet<M13GapWitness>();
    var directGaps=new HashSet<M13GapWitness>();
    var rootGaps=new HashSet<M13GapWitness>();
    int nameDrifts=0, controls=0;
    foreach(var group in expected.GroupBy(x=>Text(caps.Single(c=>Text(c,"capabilityId")==x.Id).GetProperty("binding"),"assembly")))
    {
        var assemblyName=group.Key;
        var witness=assemblies[assemblyName];
        var relative=Text(witness,"targetPath");
        Need(relative=="build/artifacts/bin/"+assemblyName+"/Release/net11.0/"+assemblyName+".dll","target-path");
        var dll=Pin(Path.Combine(workspace,relative),Text(witness,"sha256"),67108864);
        _=Pin(Path.Combine(workspace,"build/artifacts/obj",assemblyName,"project.assets.json"),Text(witness,"assetsSha256"),16777216);
        using var pe=new PEReader(new MemoryStream(dll,writable:false));
        var md=pe.GetMetadataReader();
        var definition=md.GetAssemblyDefinition();
        Need(md.IsAssembly&&md.GetString(definition.Name)==assemblyName&&
            definition.Version.ToString()==Text(witness,"assemblyVersion")&&
            md.GetGuid(md.GetModuleDefinition().Mvid)==Guid.Parse(Text(witness,"mvid")),"retained-binary-identity");
        foreach(var policy in new[]{"PublicOnly","PublicAndProtected"})
        {
            var row=summaries.Single(x=>Text(x,"assemblyName")==assemblyName&&Text(x,"policy")==policy);
            var retained=Pin(Path.Combine(observation,assemblyName+"."+policy+".json"),Text(row,"reportSha256"),4300000);
            VerifyReportBytes(retained,row);
            using var report=JsonDocument.Parse(retained);
            var raw=report.RootElement;
            var inv=raw.GetProperty("inventory");
            Need(Text(raw,"assemblyName")==assemblyName&&Text(raw,"assemblySha256")==Sha(dll)&&
                Text(raw,"policy")==policy&&Text(raw,"status")=="bounded-success"&&
                !inv.GetProperty("IsComplete").GetBoolean(),"retained-inventory-identity");
            var ledger=inv.GetProperty("Rows").EnumerateArray().Where(x=>x.GetProperty("MetadataToken").ValueKind==JsonValueKind.Number)
                .ToDictionary(x=>x.GetProperty("MetadataToken").GetInt32());
            var projectedTypes=inv.GetProperty("Types").EnumerateArray().ToDictionary(x=>x.GetProperty("MetadataToken").GetInt32());
            var projectedMethods=inv.GetProperty("Methods").EnumerateArray().ToArray();
            var slots=inv.GetProperty("ParameterSlots").EnumerateArray().ToArray();
            var policyGaps=gaps.Where(x=>x.Assembly==assemblyName&&x.Policy==policy).ToArray();
            foreach(var gap in policyGaps) Need(observedGaps.Add(gap),"duplicate-gap-witness");
            int[] OwnerChain(int token)
            {
                var chain=new List<int>();
                while(token!=0)
                {
                    Need(chain.Count<16&&!chain.Contains(token),"owner-chain");
                    chain.Add(token);
                    if(!ledger.TryGetValue(token,out var entry))break;
                    var parent=entry.GetProperty("OwnerToken");
                    if(parent.ValueKind!=JsonValueKind.Number)break;
                    token=parent.GetInt32();
                }
                return chain.ToArray();
            }
            int FindType(string fullName)
            {
                var handles=md.TypeDefinitions.Where(h=>
                {
                    var t=md.GetTypeDefinition(h);
                    return t.GetDeclaringType().IsNil&&md.GetString(t.Namespace)+"."+md.GetString(t.Name)==fullName;
                }).ToArray();
                Need(handles.Length==1,"selected-root-type");
                var token=MetadataTokens.GetToken(handles[0]);
                Need(projectedTypes.ContainsKey(token)&&ledger[token].GetProperty("Disposition").GetInt32()==0,"selected-root-projection");
                return token;
            }
            foreach(var spec in group)
            {
                var cap=caps.Single(x=>Text(x,"capabilityId")==spec.Id);
                var binding=cap.GetProperty("binding");
                var chosen=selections.Single(x=>Text(x,"capabilityId")==spec.Id);
                var fingerprint=Text(binding,"fingerprint");
                Need(Text(cap,"exposure")=="AgentCallable"&&Text(cap.GetProperty("execution"),"authorization")=="runtime-only"&&
                    Text(chosen,"source")==spec.Source&&!chosen.GetProperty("brokerReady").GetBoolean()&&
                    Text(binding,"type")==spec.Type&&Text(binding,"member")==spec.Member&&
                    Text(binding,"assemblyVersion")==definition.Version.ToString()&&
                    Text(chosen,"canonicalSignature")==Text(binding,"canonicalSignature")&&
                    Text(chosen,"fingerprint")==fingerprint&&
                    Sha(System.Text.Encoding.UTF8.GetBytes(Text(binding,"canonicalSignature")))==fingerprint,"frozen-binding-identity");
                var parameters=cap.GetProperty("parameters").EnumerateArray().ToArray();
                var expectedTypes=parameters.Select(x=>Text(x,"type")).ToArray();
                var resultType=Text(cap.GetProperty("result"),"type");
                int declaring=FindType(spec.Type);
                var roots=spec.RootTypes.Select(FindType).ToHashSet();
                var type=md.GetTypeDefinition(MetadataTokens.TypeDefinitionHandle(declaring&0x00ffffff));
                var candidates=type.GetMethods().Where(h=>
                {
                    var d=md.GetMethodDefinition(h);
                    return md.GetString(d.Name)==spec.Member&&
                        (d.Attributes&MethodAttributes.MemberAccessMask)==MethodAttributes.Public&&d.Attributes.HasFlag(MethodAttributes.Static)&&
                        d.GetParameters().Count(p=>md.GetParameter(p).SequenceNumber>0)==parameters.Length;
                }).Select(h=>
                {
                    var sig=md.GetMethodDefinition(h).DecodeSignature(new M13SelectedSignatureOracle(),0);
                    Need(!sig.Header.IsInstance&&sig.GenericParameterCount==0,"selected-signature-form");
                    return new M13SelectedSignature(MetadataTokens.GetToken(h),sig.ReturnType,sig.ParameterTypes.ToArray());
                }).ToArray();
                M13SelectedSignature Select(IEnumerable<M13SelectedSignature> options,string[] types)
                {
                    var found=options.Where(x=>x.ReturnType==resultType&&x.Parameters.SequenceEqual(types,StringComparer.Ordinal)).ToArray();
                    Need(found.Length==1,"exact-binding-selection");
                    return found[0];
                }
                var matched=Select(candidates,expectedTypes);
                if(controls==0)
                {
                    Expect("exact-binding-selection",()=>Select(candidates,expectedTypes.Append("not-a-type").ToArray()));
                    Expect("exact-binding-selection",()=>Select(candidates.Append(matched),expectedTypes));
                    controls=2;
                }
                var legacy=assemblyName+"|"+definition.Version+"|"+spec.Type+"|"+spec.Member+"|"+matched.ReturnType+"("+string.Join(",",matched.Parameters)+")";
                Need(legacy==Text(binding,"canonicalSignature"),"actual-legacy-signature");
                var method=projectedMethods.Single(x=>x.GetProperty("MetadataToken").GetInt32()==matched.Token);
                var actual=md.GetMethodDefinition(MetadataTokens.MethodDefinitionHandle(matched.Token&0x00ffffff));
                var rawHex=Convert.ToHexString(md.GetBlobBytes(actual.Signature));
                Need(method.GetProperty("OwnerToken").GetInt32()==declaring&&
                    Text(method,"DeclaringTypeKey")==Text(projectedTypes[declaring],"CanonicalKey")&&
                    Text(method,"Name")==spec.Member&&method.GetProperty("RawAttributes").GetInt32()==(int)actual.Attributes&&
                    string.Equals(Text(method,"SignatureHex"),rawHex,StringComparison.OrdinalIgnoreCase)&&
                    ledger[matched.Token].GetProperty("Disposition").GetInt32()==0,"provider-selected-projection");
                string canonical=Text(method,"CanonicalKey");
                if(policy=="PublicOnly") Need(directKeys.TryAdd(spec.Id,canonical),"duplicate-public-key");
                else Need(directKeys[spec.Id]==canonical,"selected-cross-policy-key");
                var owned=slots.Where(x=>x.GetProperty("OwnerToken").GetInt32()==matched.Token)
                    .OrderBy(x=>x.GetProperty("Sequence").GetInt32()).ToArray();
                Need(owned.Select(x=>x.GetProperty("Sequence").GetInt32()).SequenceEqual(Enumerable.Range(0,parameters.Length+1)),"selected-slot-roster");
                var physical=actual.GetParameters().Select(h=>(h,p:md.GetParameter(h)))
                    .Where(x=>x.p.SequenceNumber>0).OrderBy(x=>x.p.SequenceNumber).ToArray();
                Need(physical.Length==parameters.Length&&physical.Select(x=>md.GetString(x.p.Name)).SequenceEqual(spec.SourceParameterNames,StringComparer.Ordinal),
                    "reviewed-source-parameter-name");
                var parameterFacts=new List<object>();
                for(int i=0;i<parameters.Length;i++)
                {
                    var p=physical[i].p;
                    var slot=owned[i+1];
                    var declaredName=md.GetString(p.Name);
                    var descriptorName=Text(parameters[i],"name");
                    bool optional=p.Attributes.HasFlag(ParameterAttributes.Optional);
                    Need(slot.GetProperty("MetadataToken").GetInt32()==MetadataTokens.GetToken(physical[i].h)&&
                        slot.GetProperty("RawAttributes").GetInt32()==(int)p.Attributes&&Text(slot,"Name")==declaredName&&
                        optional==parameters[i].GetProperty("optional").GetBoolean()&&
                        slot.GetProperty("HasOptionalFlag").GetBoolean()==optional,"selected-parameter-facts");
                    bool drift=descriptorName!=declaredName;
                    if(drift)nameDrifts++;
                    string? constantType=p.GetDefaultValue().IsNil?null:md.GetConstant(p.GetDefaultValue()).TypeCode.ToString();
                    // A raw Constant (including null for a value-type default)
                    // is not a synthesized language-level default expression.
                    parameterFacts.Add(new { sequence=i+1,descriptorName,declaredName,nameDrift=drift,optional,
                        descriptorDefault=parameters[i].GetProperty("defaultValue"),constantType,
                        declaredDefault=slot.GetProperty("DeclaredDefault"),nullable=slot.GetProperty("NullableApplication"),
                        direction=slot.GetProperty("DeclaredDirection") });
                }
                var direct=policyGaps.Where(x=>OwnerChain(x.OwnerToken).Contains(matched.Token)).ToArray();
                var immediate=policyGaps.Where(x=>
                {
                    var chain=OwnerChain(x.OwnerToken);
                    return !chain.Contains(matched.Token)&&chain.Any(roots.Contains);
                }).ToArray();
                foreach(var gap in direct)directGaps.Add(gap);
                foreach(var gap in immediate)rootGaps.Add(gap);
                results.Add(JsonSerializer.Serialize(new { capabilityId=spec.Id,assembly=assemblyName,policy,
                    methodToken=matched.Token,canonicalKey=canonical,legacyFingerprint=fingerprint,signatureHex=rawHex,
                    parameterFacts,returnNullable=owned[0].GetProperty("NullableApplication"),
                    directGapCount=direct.Length,immediateDtoRootGapCount=immediate.Length,
                    directGapCategories=direct.GroupBy(x=>x.Category).ToDictionary(x=>x.Key,x=>x.Count()),
                    immediateDtoRootGapCategories=immediate.GroupBy(x=>x.Category).ToDictionary(x=>x.Key,x=>x.Count()),
                    rootTypes=spec.RootTypes,transitiveDtoGraphQualified=false,runtimeBindingQualified=false }));
            }
        }
    }
    Need(results.Count==8&&directKeys.Count==4&&controls==2&&nameDrifts==2,"selected-impact-roster");
    Need(pins.All(x=>Hash(x.Key)==x.Value),"post-impact-input-drift");
    var impactBytes=System.Text.Encoding.UTF8.GetBytes(string.Join("\n",results));
    Need(impactBytes.Length<=131072,"impact-report-budget");
    var outDir=Path.Combine("build","artifacts","m13-rs599-binding-impact-"+Guid.NewGuid().ToString("N")[..12]);
    Directory.CreateDirectory(outDir);
    var output=Path.Combine(outDir,"selected-binding-impact.jsonl");
    File.WriteAllBytes(output,impactBytes);
    Need(Hash(output)==Sha(impactBytes),"impact-report-digest");
    foreach(var line in results) Console.WriteLine("MATH-RS599-BINDING|"+line);
    Console.WriteLine("MATH-RS599-SELECTED-IMPACT|capabilities=4|policies=2|bindings=8|nameDrifts=2|wrongShape=refused|duplicate=refused|directGapWitnesses="+directGaps.Count+
        "|immediateDtoRootGapWitnesses="+rootGaps.Count+"|examinedAssemblyGapWitnesses="+observedGaps.Count+
        "|allGapWitnesses="+gaps.Length+"|reportSha256="+Hash(output)+"|workspace="+outDir.Replace('\\','/')+
        "|transitiveDtoGraphQualified=false|runtimeBindingQualified=false|completeInventory=false|publication=false|PASS");
}


static void VerifyM13DeferredBindingIdentities()
{
    const string frontier="build/artifacts/m13-rs624-seed-dispositions-994b16e915594b9abc38acc23493e070/declaration-classification.json";
    const string frontierSha="6e65bdb9516938a5cf65647b779d473272fc7ec8df1ce3e0bd4c729c93426ae8";
    const string projection="build/artifacts/m13-rs605-provider-3532d1968727/observation/math-inventory-projection.json";
    const string projectionSha="79524580db006fb9069438d8db28b0813f7a7744e2e1e365c2911339cd3c8fd3";
    const string workspace="build/artifacts/m13-rs604-da06fffc9636";
    const string assembly="dw.tools.math.numerics";
    const string ns="Dw.Tools.Math.Numerics.";
    const string matrices="src/projects/dw.tools.math.numerics/NumericalMatrices.cs";
    const string linear="src/projects/dw.tools.math.numerics/BoundedLinearAlgebra64.cs";
    const string priorReceipt=".aura/workflow/reports/RS624/attempt-002.json";
    const string contract="docs/discovery/qualification/m13-semantic-registry-red-contract-rs612.json";
    byte[] Pin625(string inputPath,string digest,int budget)
    {
        var inputBytes=ReadBounded(inputPath,budget);
        Need(Sha(inputBytes)==digest,"rs625-input-digest-"+inputPath);
        return inputBytes;
    }
    bool Flag625(JsonElement element,string field)=>element.GetProperty(field).GetBoolean();
    int Int625(JsonElement element,string field)=>element.GetProperty(field).GetInt32();

    using var receipt625=JsonDocument.Parse(ReadBounded(priorReceipt,1048576));
    var previousReceipt=receipt625.RootElement;
    var failures625=previousReceipt.GetProperty("priorInvocationFailures");
    Need(Text(previousReceipt,"runId")=="RS624"&&Text(previousReceipt,"outcome")=="succeeded"&&
        Int625(previousReceipt,"attempt")==2&&Flag625(previousReceipt,"correctionMode")&&Int625(previousReceipt,"correctionSourceAttempt")==1&&
        Text(previousReceipt.GetProperty("executor"),"toolVersion")=="0.1.82"&&Int625(failures625,"count")==1&&
        Int625(failures625,"preparationFailureCount")==0&&Int625(failures625,"allocatedAttemptFailureCount")==1&&
        !Flag625(failures625,"firstPassSucceeded")&&previousReceipt.GetProperty("boundaryViolations").GetArrayLength()==0,
        "rs625-corrected-prior-lineage");
    var previousValidation=previousReceipt.GetProperty("validations").EnumerateArray().Single(x=>Text(x,"Id")=="math-rs624-seed-declaration-dispositions");
    Need(Int625(previousValidation,"ExitCode")==0&&Text(previousValidation,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).Count(x=>
        x=="MATH-RS624-FRONTIER|seedEntries=7|declarations=10|policies=2|historical=8|documentedOnly=12|excluded=8|pending=5075|unboundDeferred=3|sha256="+frontierSha+"|artifact="+frontier+
        "|attributeExtractionQualified=false|fullRegistry=false|semanticUseAuthorized=false|runtimeAdmission=false|publication=false|PASS")==1,"rs625-prior-marker");
    using var frontier625=JsonDocument.Parse(Pin625(frontier,frontierSha,8388608));
    var front625=frontier625.RootElement;
    Need(Text(front625,"kind")=="math-bounded-seed-declaration-classification"&&Text(front625,"projectionSha256")==projectionSha&&
        new[]{"isComplete","fullRegistry","attributeExtractionQualified","semanticUseAuthorized","runtimeAdmission","publication"}.All(x=>!Flag625(front625,x)),
        "rs625-frontier-boundary");
    var frontierRows=front625.GetProperty("rows").EnumerateArray().ToArray();
    Need(frontierRows.Length==5103&&frontierRows.Count(x=>Text(x,"Disposition")=="historical-only")==8&&
        frontierRows.Count(x=>Text(x,"Disposition")=="documented-only")==12&&frontierRows.Count(x=>Text(x,"Disposition")=="excluded")==8&&
        frontierRows.Count(x=>Text(x,"Disposition")=="pending-classification")==5075&&
        frontierRows.All(x=>!Flag625(x,"SemanticUseAuthorized")&&!Flag625(x,"RuntimeAdmission"))&&
        front625.GetProperty("unboundSeedDispositions").GetArrayLength()==0,"rs625-prior-roster");
    var frontierByKey=frontierRows.ToDictionary(x=>
    {
        var fact625=x.GetProperty("Method");
        return(Text(fact625,"Assembly"),Text(fact625,"Policy"),Text(fact625,"Key"));
    });
    using var contract625=JsonDocument.Parse(ReadBounded(contract,1048576));
    var deferred625=front625.GetProperty("unboundDeferredOperations").EnumerateArray().ToArray();
    var deferredById=contract625.RootElement.GetProperty("pending").EnumerateArray().ToDictionary(x=>Text(x,"id"),StringComparer.Ordinal);
    Need(deferred625.Length==3&&deferredById.Count==3&&deferred625.Select(x=>Text(x,"id")).ToHashSet(StringComparer.Ordinal).SetEquals(deferredById.Keys)&&
        deferred625.All(x=>JsonElement.DeepEquals(x,deferredById[Text(x,"id")])&&!Flag625(x,"exposed")),"rs625-deferred-authority");

    using var snapshot625=JsonDocument.Parse(Pin625(Path.Combine(workspace,"source-snapshot.json"),
        "feee4600024b6340f8eef973ebc8d8265c596e75d720007226980e002408405c",262144));
    Need(Text(snapshot625.RootElement,"sourceCommit")=="6a7b3251e3b22eee00008ff6f633daab5cca6c31","rs625-source-pin");
    var sourceHashes=new Dictionary<string,string>(StringComparer.Ordinal);
    var sourceTexts=new Dictionary<string,string>(StringComparer.Ordinal);
    foreach(var reviewedPath625 in new[]{matrices,linear})
    {
        var sourceDigest625=Text(snapshot625.RootElement.GetProperty("inputs"),reviewedPath625);
        var sourceBytes625=Pin625(reviewedPath625,sourceDigest625,65536);
        _=Pin625(Path.Combine(workspace,reviewedPath625),sourceDigest625,65536);
        sourceHashes.Add(reviewedPath625,sourceDigest625);
        sourceTexts.Add(reviewedPath625,System.Text.Encoding.UTF8.GetString(sourceBytes625).Replace("\r\n","\n",StringComparison.Ordinal));
    }
    var specs625=new[]
    {
        new M13DeferredSpec("math.numerics.matrix.multiply",matrices,"FiniteMatrix64","Multiply",true,ns+"FiniteMatrix64",[ns+"FiniteMatrix64"],["other"],
            "public FiniteMatrix64 Multiply(FiniteMatrix64 other)","instance-binding-unqualified"),
        new M13DeferredSpec("math.numerics.vector.dot",matrices,"FiniteVector64","Dot",true,"System.Double",[ns+"FiniteVector64"],["other"],
            "public double Dot(FiniteVector64 other)","instance-binding-unqualified"),
        new M13DeferredSpec("math.numerics.matrix.solve",linear,"BoundedLinearAlgebra64","Solve",false,ns+"LinearSolveResult64",
            [ns+"FiniteMatrix64",ns+"FiniteVector64","System.Double"],["matrix","right","relativePivotThreshold"],
            "public static LinearSolveResult64 Solve(\n        FiniteMatrix64 matrix,\n        FiniteVector64 right,\n        double relativePivotThreshold = DefaultRelativeThreshold)",
            "bounded-solver-exists-explicit-opt-in-and-binding-unqualified")
    };
    Need(specs625.Select(x=>x.Id).ToHashSet(StringComparer.Ordinal).SetEquals(deferredById.Keys)&&
        specs625.All(x=>sourceTexts[x.Source].Split(x.SourceSignature,StringSplitOptions.None).Length==2),"rs625-reviewed-source-signatures");
    Need(sourceTexts[matrices].Contains("public FiniteVector64 Multiply(FiniteVector64 vector)",StringComparison.Ordinal)&&
        sourceTexts[linear].Contains("public const int MaximumDimension = 16;",StringComparison.Ordinal)&&
        sourceTexts[linear].Contains("public const double DefaultRelativeThreshold = 1e-12;",StringComparison.Ordinal),
        "rs625-source-bounds");
    using var solverEvidence=JsonDocument.Parse(ReadBounded("docs/planning/evidence/M3-W01-C03-contract-qualified.json",65536));
    using var solverBoundary=JsonDocument.Parse(ReadBounded("docs/planning/evidence/M3-W01-C03-boundaries-qualified.json",65536));
    Need(Text(solverEvidence.RootElement,"source")==linear&&Int625(solverEvidence.RootElement,"max_dimension")==16&&
        Flag625(solverEvidence.RootElement,"singularity_does_not_claim_unique_solution")&&
        Text(solverBoundary.RootElement,"source")==linear&&Int625(solverBoundary.RootElement,"qualified_dimension_cap")==16&&
        Flag625(solverBoundary.RootElement,"explicit_inverse_avoided_for_solve"),"rs625-historical-solver-evidence");

    using var projection625=JsonDocument.Parse(Pin625(projection,projectionSha,28023409));
    var projected625=projection625.RootElement;
    Need(!Flag625(projected625,"isComplete")&&!Flag625(projected625,"semanticUseAuthorized")&&!Flag625(projected625,"runtimeAdmission"),"rs625-projection-boundary");
    var policies625=projected625.GetProperty("entries").EnumerateArray().Where(x=>Text(x,"assemblyName")==assembly)
        .ToDictionary(x=>Text(x,"policy"),StringComparer.Ordinal);
    Need(policies625.Count==2&&policies625.ContainsKey("PublicOnly")&&policies625.ContainsKey("PublicAndProtected"),"rs625-policy-roster");
    using var identities625=JsonDocument.Parse(Pin625(Path.Combine(workspace,"assembly-identities.json"),
        "ea8500a7d7ab187de9c22480a5d08928fa470c27e14939b677abc9ac24683693",131072));
    var witness625=identities625.RootElement.GetProperty("assemblies").EnumerateArray().Single(x=>Text(x,"assemblyName")==assembly);
    var dllPath625="build/artifacts/bin/"+assembly+"/Release/net11.0/"+assembly+".dll";
    Need(Text(witness625,"targetPath")==dllPath625,"rs625-dll-path");
    var dllDigest625=Text(witness625,"sha256");
    var dllBytes625=Pin625(Path.Combine(workspace,dllPath625),dllDigest625,67108864);
    using var pe625=new PEReader(new MemoryStream(dllBytes625,writable:false));
    var metadata625=pe625.GetMetadataReader();
    var assemblyDef625=metadata625.GetAssemblyDefinition();
    var mvid625=metadata625.GetGuid(metadata625.GetModuleDefinition().Mvid);
    Need(metadata625.IsAssembly&&metadata625.GetString(assemblyDef625.Name)==assembly&&
        assemblyDef625.Version.ToString()==Text(witness625,"assemblyVersion")&&mvid625==Guid.Parse(Text(witness625,"mvid")),"rs625-physical-assembly");

    M13SelectedSignature Choose625(IEnumerable<M13SelectedSignature> options625,M13DeferredSpec desired625)
    {
        var matches625=options625.Where(x=>x.ReturnType==desired625.Result&&x.Parameters.SequenceEqual(desired625.Parameters,StringComparer.Ordinal)).ToArray();
        Need(matches625.Length==1,"rs625-exact-selection");
        return matches625[0];
    }
    var bindings625=new List<M13DeferredBindingWitness>();
    var physical625=new HashSet<int>();
    int alternateToken625=0;
    foreach(var spec625 in specs625)
    {
        var ownerHandles625=metadata625.TypeDefinitions.Where(h=>
        {
            var definition625=metadata625.GetTypeDefinition(h);
            return definition625.GetDeclaringType().IsNil&&metadata625.GetString(definition625.Namespace)+"."+metadata625.GetString(definition625.Name)==ns+spec625.Type;
        }).ToArray();
        Need(ownerHandles625.Length==1,"rs625-owner");
        var ownerHandle625=ownerHandles625[0];
        var ownerToken625=MetadataTokens.GetToken(ownerHandle625);
        var candidates625=metadata625.GetTypeDefinition(ownerHandle625).GetMethods().Where(h=>
        {
            var definition625=metadata625.GetMethodDefinition(h);
            return metadata625.GetString(definition625.Name)==spec625.Member&&
                (definition625.Attributes&MethodAttributes.MemberAccessMask)==MethodAttributes.Public&&
                definition625.Attributes.HasFlag(MethodAttributes.Static)!=spec625.Instance;
        }).Select(h=>
        {
            var signature625=metadata625.GetMethodDefinition(h).DecodeSignature(new M13SelectedSignatureOracle(allowNumerics:true),0);
            Need(signature625.Header.IsInstance==spec625.Instance&&signature625.GenericParameterCount==0,"rs625-signature-form");
            return new M13SelectedSignature(MetadataTokens.GetToken(h),signature625.ReturnType,signature625.ParameterTypes.ToArray());
        }).ToArray();
        var chosen625=Choose625(candidates625,spec625);
        Expect("rs625-exact-selection",()=>Choose625(candidates625.Where(x=>x.Token!=chosen625.Token),spec625));
        Expect("rs625-exact-selection",()=>Choose625(candidates625.Append(chosen625),spec625));
        if(spec625.Id=="math.numerics.matrix.multiply")
        {
            Need(candidates625.Length==2,"rs625-multiply-overload-roster");
            var alternative625=candidates625.Single(x=>x.Token!=chosen625.Token);
            Need(alternative625.ReturnType==ns+"FiniteVector64"&&alternative625.Parameters.SequenceEqual(new[]{ns+"FiniteVector64"}),"rs625-alternate-overload");
            alternateToken625=alternative625.Token;
            Expect("rs625-exact-selection",()=>Choose625(candidates625,spec625 with {Parameters=[ns+"FiniteVector64"]}));
        }
        else Need(candidates625.Length==1,"rs625-single-declaration");
        Need(physical625.Add(chosen625.Token),"rs625-duplicate-method");
        var physicalMethod625=metadata625.GetMethodDefinition(MetadataTokens.MethodDefinitionHandle(chosen625.Token&0x00ffffff));
        var physicalParameters625=physicalMethod625.GetParameters().Select(h=>metadata625.GetParameter(h)).Where(p=>p.SequenceNumber>0)
            .OrderBy(p=>p.SequenceNumber).ToArray();
        Need(physicalParameters625.Select(p=>p.SequenceNumber).SequenceEqual(Enumerable.Range(1,spec625.Parameters.Length))&&
            physicalParameters625.Select(p=>metadata625.GetString(p.Name)).SequenceEqual(spec625.ParameterNames,StringComparer.Ordinal),"rs625-physical-parameters");
        bool isSolve625=spec625.Id=="math.numerics.matrix.solve";
        Need(physicalParameters625.Select(p=>p.Attributes.HasFlag(ParameterAttributes.Optional)).SequenceEqual(
            Enumerable.Range(0,spec625.Parameters.Length).Select(i=>isSolve625&&i==2)),"rs625-optional-roster");
        if(isSolve625)
        {
            var default625=metadata625.GetConstant(physicalParameters625[2].GetDefaultValue());
            Need(default625.TypeCode==ConstantTypeCode.Double&&metadata625.GetBlobReader(default625.Value).ReadDouble()==1e-12,"rs625-solve-default");
        }
        var raw625=Convert.ToHexString(metadata625.GetBlobBytes(physicalMethod625.Signature));
        string? stableKey625=null;
        foreach(var policy625 in new[]{"PublicOnly","PublicAndProtected"})
        {
            var entry625=policies625[policy625];
            var inventory625=entry625.GetProperty("inventory");
            Need(!Flag625(inventory625,"IsComplete")&&!Flag625(entry625,"semanticUseAuthorized")&&
                Text(inventory625,"SourceSha256")==dllDigest625&&Guid.Parse(Text(inventory625,"ModuleVersionId"))==mvid625,"rs625-projection-identity");
            var declared625=inventory625.GetProperty("Methods").EnumerateArray().Single(x=>Int625(x,"MetadataToken")==chosen625.Token);
            var declaring625=inventory625.GetProperty("Types").EnumerateArray().Single(x=>Int625(x,"MetadataToken")==ownerToken625);
            var key625=Text(declared625,"CanonicalKey");
            Need(key625.Length==64&&key625.All(char.IsAsciiHexDigit)&&Int625(declared625,"OwnerToken")==ownerToken625&&
                Text(declared625,"DeclaringTypeKey")==Text(declaring625,"CanonicalKey")&&Text(declared625,"Name")==spec625.Member&&
                Int625(declared625,"RawAttributes")== (int)physicalMethod625.Attributes&&
                string.Equals(Text(declared625,"SignatureHex"),raw625,StringComparison.OrdinalIgnoreCase),"rs625-shared-declaration");
            Need(inventory625.GetProperty("Rows").EnumerateArray().Count(x=>Text(x,"Table")=="MethodDef"&&Int625(x,"Disposition")==0&&
                Int625(x,"MetadataToken")==chosen625.Token)==1,"rs625-ledger");
            var sharedSlots625=inventory625.GetProperty("ParameterSlots").EnumerateArray().Where(x=>Int625(x,"OwnerToken")==chosen625.Token&&Int625(x,"Sequence")>0)
                .OrderBy(x=>Int625(x,"Sequence")).ToArray();
            Need(sharedSlots625.Select(x=>Int625(x,"Sequence")).SequenceEqual(Enumerable.Range(1,spec625.Parameters.Length))&&
                sharedSlots625.Select(x=>Text(x,"Name")).SequenceEqual(spec625.ParameterNames,StringComparer.Ordinal)&&
                sharedSlots625.Select(x=>(Int625(x,"RawAttributes")&16)!=0).SequenceEqual(physicalParameters625.Select(p=>p.Attributes.HasFlag(ParameterAttributes.Optional))),
                "rs625-shared-parameters");
            var old625=frontierByKey[(assembly,policy625,key625)];
            var fact625=old625.GetProperty("Method");
            Need(Text(old625,"Disposition")=="pending-classification"&&old625.GetProperty("CapabilityId").ValueKind==JsonValueKind.Null&&
                Int625(fact625,"Token")==chosen625.Token&&Int625(fact625,"OwnerToken")==ownerToken625&&Text(fact625,"Name")==spec625.Member&&
                Text(fact625,"Signature")==Text(declared625,"SignatureHex")&&Text(fact625,"SourceSha256")==dllDigest625&&
                Guid.Parse(Text(fact625,"Mvid"))==mvid625,"rs625-pending-exact-identity");
            if(stableKey625 is null)stableKey625=key625;
            else Need(stableKey625==key625,"rs625-cross-policy-key");
            bindings625.Add(new(spec625.Id,policy625,ns+spec625.Type,spec625.Member,chosen625.Token,ownerToken625,key625,raw625,
                spec625.Instance,spec625.Result,spec625.Parameters,spec625.Source,sourceHashes[spec625.Source],spec625.Reason,
                isSolve625?1e-12:null,false,false));
        }
    }
    Need(bindings625.Count==6&&physical625.Count==3&&alternateToken625!=0&&!physical625.Contains(alternateToken625),"rs625-binding-roster");
    Need(frontierRows.Count(x=>Text(x,"Disposition")=="pending-classification")==5075&&Hash(frontier)==frontierSha,"rs625-unchanged-frontier");
    var result625=JsonSerializer.SerializeToUtf8Bytes(new
    {
        schemaVersion=1,kind="math-deferred-operation-identity-observation",priorFrontierSha256=frontierSha,projectionSha256=projectionSha,
        assembly,assemblySha256=dllDigest625,moduleVersionId=mvid625,alternateMultiplyToken=alternateToken625,
        bindings=bindings625,unboundDeferredOperations=deferred625,frontierMutated=false,
        solverHistoricalAbsenceObsolete=true,attributeExtractionQualified=false,fullRegistry=false,semanticUseAuthorized=false,runtimeAdmission=false,publication=false
    });
    Need(result625.Length<=65536,"rs625-output-budget");
    var outputDirectory625=Path.Combine("build","artifacts","m13-rs625-deferred-identities-"+Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(outputDirectory625);
    var outputArtifact625=Path.Combine(outputDirectory625,"deferred-operation-identities.json");
    using(var outputStream625=new FileStream(outputArtifact625,FileMode.CreateNew,FileAccess.Write,FileShare.None))outputStream625.Write(result625);
    Need(Hash(outputArtifact625)==Sha(result625),"rs625-output-digest");
    foreach(var binding625 in bindings625)Console.WriteLine("MATH-RS625-BINDING|"+JsonSerializer.Serialize(binding625));
    Console.WriteLine("MATH-RS625-CONTROLS|missing=refused|duplicate=refused|wrongOverload=refused|alternateRetained=true|PASS");
    Console.WriteLine("MATH-RS625-DEFERRED|operations=3|policies=2|bindings=6|instance=2|static=1|solverExists=true|optionalThreshold=true|pending=5075|frontierMutated=false|sha256="+Sha(result625)+"|artifact="+outputArtifact625.Replace('\\','/')+
        "|attributeExtractionQualified=false|fullRegistry=false|semanticUseAuthorized=false|runtimeAdmission=false|publication=false|PASS");
}

// Independent BCL signature oracle restricted to the reviewed historical
// signatures, with an explicit optional numerics profile for RS625. Neither
// profile is a production decoder or resolves/loads referenced assemblies.
sealed class M13SelectedSignatureOracle(bool allowNumerics=false) : ISignatureTypeProvider<string,int>
{
    public string GetPrimitiveType(PrimitiveTypeCode code)=>code==PrimitiveTypeCode.String?"System.String":
        allowNumerics&&code==PrimitiveTypeCode.Double?"System.Double":throw Unsupported();
    public string GetTypeFromDefinition(MetadataReader reader,TypeDefinitionHandle handle,byte rawTypeKind)
    {
        var type=reader.GetTypeDefinition(handle);
        if(!type.GetDeclaringType().IsNil)throw Unsupported();
        var name=reader.GetString(type.Namespace)+"."+reader.GetString(type.Name);
        if(allowNumerics&&name is ("Dw.Tools.Math.Numerics.FiniteMatrix64" or "Dw.Tools.Math.Numerics.FiniteVector64" or "Dw.Tools.Math.Numerics.LinearSolveResult64"))return name;
        return name is "Dw.Tools.Math.Composition.ExactPipelineStep" or "Dw.Tools.Math.Composition.ExactPipelineResult" or
            "Dw.Tools.Math.Composition.ExactReplayContext" or "Dw.Tools.Math.Composition.ExactReplayCache" or
            "Dw.Tools.Math.Composition.ExactReplayAttempt" or "Dw.Tools.Math.Ir.IrNode" ? name : throw Unsupported();
    }
    public string GetTypeFromReference(MetadataReader reader,TypeReferenceHandle handle,byte rawTypeKind)
    {
        var type=reader.GetTypeReference(handle);
        if(type.ResolutionScope.Kind!=HandleKind.AssemblyReference)throw Unsupported();
        var scope=reader.GetAssemblyReference((AssemblyReferenceHandle)type.ResolutionScope);
        if(reader.GetString(scope.Name) is not ("System.Runtime" or "System.Collections" or "System.Threading"))throw Unsupported();
        var name=reader.GetString(type.Namespace)+"."+reader.GetString(type.Name);
        return name=="System.Collections.Generic.IEnumerable"+(char)96+"1"||name=="System.Threading.CancellationToken" ? name : throw Unsupported();
    }
    public string GetGenericInstantiation(string genericType,ImmutableArray<string> typeArguments)=>
        genericType=="System.Collections.Generic.IEnumerable"+(char)96+"1"&&typeArguments.Length==1&&
        typeArguments[0]=="Dw.Tools.Math.Composition.ExactPipelineStep"
            ? "System.Collections.Generic.IEnumerable<"+typeArguments[0]+">" : throw Unsupported();
    public string GetArrayType(string elementType,ArrayShape shape)=>throw Unsupported();
    public string GetByReferenceType(string elementType)=>throw Unsupported();
    public string GetFunctionPointerType(MethodSignature<string> signature)=>throw Unsupported();
    public string GetGenericMethodParameter(int genericContext,int index)=>throw Unsupported();
    public string GetGenericTypeParameter(int genericContext,int index)=>throw Unsupported();
    public string GetModifiedType(string modifier,string unmodifiedType,bool isRequired)=>throw Unsupported();
    public string GetPinnedType(string elementType)=>throw Unsupported();
    public string GetPointerType(string elementType)=>throw Unsupported();
    public string GetSZArrayType(string elementType)=>throw Unsupported();
    public string GetTypeFromSpecification(MetadataReader reader,int genericContext,TypeSpecificationHandle handle,byte rawTypeKind)=>throw Unsupported();
    private static InvalidDataException Unsupported()=>new("unsupported-selected-signature-shape");
}
sealed record M13DirectBinding(string Id,string Source,string Type,string Member,string[] SourceParameterNames,string[] RootTypes);
sealed record M13SelectedSignature(int Token,string ReturnType,string[] Parameters);
sealed record M13DeferredSpec(string Id,string Source,string Type,string Member,bool Instance,string Result,string[] Parameters,string[] ParameterNames,string SourceSignature,string Reason);
sealed record M13DeferredBindingWitness(string Id,string Policy,string Type,string Member,int Token,int OwnerToken,string Key,string Signature,bool Instance,string Result,string[] Parameters,string Source,string SourceSha256,string Reason,double? OptionalThreshold,bool SemanticUseAuthorized,bool RuntimeAdmission);

sealed record M13GapWitness(string Assembly,string Policy,string Category,string Reason,string Subject,string Scope,int OwnerToken,int PhysicalRow,int? Sequence);

sealed record DeclarationRow(int Token,string Kind,string DeclaringType,string Name,string Signature,int Arity);
