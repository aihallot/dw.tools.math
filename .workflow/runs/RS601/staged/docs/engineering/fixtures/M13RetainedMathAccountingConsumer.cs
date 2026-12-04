using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
using Dw.Tools.NuGet;

// Independent Math roster observer: BCL metadata is the oracle, not a second
// reusable signature decoder. Inspect only the retained RS596 primary outputs.
if (args.Length!=3 && !(args.Length==4 && args[3]=="--project-inventory")) throw new ArgumentException("Expected repository root, exact DLL digest and output directory; optional --project-inventory.");
var projectInventory=args.Length==4;
static void Need(bool condition, string reason)
{
    if (!condition) throw new InvalidDataException("M13 retained Math: " + reason);
}
static string Hash(string path)
{
    using var stream = File.OpenRead(path);
    return Convert.ToHexStringLower(SHA256.HashData(stream));
}
static string Sha(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));
static string Text(JsonElement j, string name) =>
    j.GetProperty(name).GetString() ?? throw new InvalidDataException("Missing " + name);

var repo = Path.GetFullPath(args[0]);
var work = Path.Combine(repo, "build/artifacts/m13-rs596-c1f26b4a0bf0");
var output = Path.GetFullPath(args[2]);
Directory.CreateDirectory(output);
var expected = new Dictionary<string, string>(StringComparer.Ordinal);
void Pin(string path, string digest)
{
    Need(File.Exists(path) && Hash(path) == digest, "Retained input digest differs: " + path);
    Need(expected.TryAdd(path, digest), "Duplicate witness path: " + path);
}
const string pin = "38636fae61098a32e1862995615dc3b8b4aca561";
const string snapshotSha = "2b04a15adb459b1524e822259ddef5e7515840784fea787381f91c237449861c";
const string identitySha = "b7998ed8992b97d99db11785baab8116fc84c4260221d45f7d1463e5e28e2401";
const string projectSha = "6f51ea9d28fe073d6ce4ae7429c6176881584f006e53a40fad25d6746feb4da0";
const string dependencySha = "a4c8554dc2022c119a8c9ce52cc89068c83d2fd39ba63aadf468b250a9183de0";
var provider = typeof(DotNetAssemblyMetadataReader).Assembly;
Need(args[1] == "4050d684a8f3691af76c11da544bfbae7e83dfe54ac3e4a6dd72d61187b9fffe", "Unexpected provider identity.");
Pin(provider.Location, args[1]);
var snapshotPath = Path.Combine(work,"source-snapshot.json");
var identityPath = Path.Combine(work,"assembly-identities.json");
Pin(snapshotPath,snapshotSha);
Pin(identityPath,identitySha);
Pin(Path.Combine(work,"evaluated-project-rows.jsonl"),projectSha);
Pin(Path.Combine(work,"resolved-production-dependencies.jsonl"),dependencySha);
using var snapshot = JsonDocument.Parse(File.ReadAllText(snapshotPath));
var sources = snapshot.RootElement;
Need(Text(sources,"sourceCommit") == pin && sources.GetProperty("inputs").EnumerateObject().Count() == 304, "Pinned snapshot roster.");
Pin(Path.Combine(work,"Directory.Build.targets"), Text(sources,"isolationTargetsSha256"));
foreach (var entry in sources.GetProperty("inputs").EnumerateObject())
{
    var relative = entry.Name;
    Need(!Path.IsPathRooted(relative) && !relative.Split('/').Any(x=>x is "" or "." or ".." or "bin" or "obj") &&
        !relative.Contains('\\') && !relative.Contains(':'), "Unsafe snapshot path.");
    var digest = entry.Value.GetString() ?? throw new InvalidDataException("Missing source digest.");
    Pin(Path.Combine(repo,relative),digest);
    Pin(Path.Combine(work,relative),digest);
}
using var identity = JsonDocument.Parse(File.ReadAllText(identityPath));
var root = identity.RootElement;
Need(Text(root,"sourceCommit") == pin && Text(root,"sourceSnapshotSha256") == snapshotSha &&
    Text(root,"evaluatedProjectRowsSha256") == projectSha && Text(root,"resolvedDependencyRowsSha256") == dependencySha &&
    Text(root,"sdk") == "11.0.100" && Text(root,"rid") == "win-x64" && Text(root,"configuration") == "Release" &&
    root.GetProperty("auditEnabled").GetBoolean() && root.GetProperty("build").GetBoolean() &&
    !root.GetProperty("publication").GetBoolean() && !root.GetProperty("apiComplete").GetBoolean(),
    "Retained identity evidence boundary.");
var witnesses = root.GetProperty("assemblies").EnumerateArray().ToArray();
Need(witnesses.Length == 13 && witnesses.Select(x=>Text(x,"assemblyName")).Distinct(StringComparer.Ordinal).Count() == 13,
    "Distinct primary assembly roster.");
using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(repo,".aura/workflow/reports/RS596/attempt-001.json")));
var report = receipt.RootElement;
Need(Text(report,"runId") == "RS596" && Text(report,"outcome") == "succeeded" &&
    report.GetProperty("attempt").GetInt32() == 1 && report.GetProperty("boundaryViolations").GetArrayLength() == 0 &&
    report.GetProperty("priorInvocationFailures").GetProperty("firstPassSucceeded").GetBoolean(), "Delivered roster receipt.");
var validation = report.GetProperty("validations").EnumerateArray()
    .Single(x=>Text(x,"Id")=="math-rs596-refreshed-pinned-assembly-roster");
Need(validation.GetProperty("ExitCode").GetInt32() == 0, "Roster validation exit code.");
const string marker = "MATH-RS596-ASSEMBLY|";
var lines = Text(validation,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).ToArray();
var observed = lines.Where(x=>x.StartsWith(marker,StringComparison.Ordinal)).Select(x=>x[marker.Length..]).ToArray();
Need(observed.SequenceEqual(witnesses.Select(x=>x.GetRawText()),StringComparer.Ordinal), "Retained identity rows differ from durable receipt.");

foreach (var w in witnesses)
{
    var name = Text(w,"assemblyName");
    Need(name.Length > 0 && name.All(c=>char.IsAsciiLetterOrDigit(c)||c=='.'), "Unsafe assembly identity.");
    var relative = Text(w,"targetPath");
    Need(relative == "build/artifacts/bin/" + name + "/Release/net11.0/" + name + ".dll" &&
        Text(w,"targetFramework") == "net11.0" &&
        Text(w,"projectPath") == "src/projects/" + name + "/" + name + ".csproj", "Unexpected primary path.");
    var binary = Path.Combine(work,relative);
    Need(new FileInfo(binary).Length == w.GetProperty("byteCount").GetInt64() &&
        new FileInfo(binary).Length is > 0 and <= 67_108_864, "Primary binary size.");
    Pin(binary,Text(w,"sha256"));
    Pin(Path.Combine(work,"build/artifacts/obj",name,"project.assets.json"),Text(w,"assetsSha256"));
}
Console.WriteLine("MATH-RS597-REHASH|assemblies=13|assets=13|inputs=304|snapshot=PASS|dependencies=PASS|PASS");
var ceiling = DotNetApiAccountingPolicy.Ceiling;
var summaries = new List<string>();
var projectionObservations=new List<MathInventoryObservation>();
var results = new Dictionary<string,string>(StringComparer.Ordinal);
int succeeded = 0, refused = 0;
long aggregate = 0;
foreach (var w in witnesses)
{
    var name = Text(w,"assemblyName");
    var bytes = File.ReadAllBytes(Path.Combine(work,Text(w,"targetPath")));
    Need(Sha(bytes) == Text(w,"sha256"),"Binary changed before observation.");
    using var pe = new PEReader(new MemoryStream(bytes,writable:false));
    var md = pe.GetMetadataReader();
    var scope = md.GetAssemblyDefinition();
    Need(md.IsAssembly && md.GetString(scope.Name)==name && scope.Version.ToString()==Text(w,"assemblyVersion") &&
        md.GetGuid(md.GetModuleDefinition().Mvid)==Guid.Parse(Text(w,"mvid")) &&
        scope.PublicKey.IsNil,"Independent unsigned Math scope differs.");
    foreach (var policy in new[] { DotNetApiVisibility.PublicOnly, DotNetApiVisibility.PublicAndProtected })
    {
        var limits = ceiling with { Visibility = policy };
        // This is an observation at the documented hard ceiling, not an
        // unbounded retry or a promise of general completeness.
        var outcome = DotNetAssemblyMetadataReader.ReadApiAccounting(bytes,limits,CancellationToken.None);
        if(projectInventory) projectionObservations.Add(new MathInventoryObservation(name,policy,outcome));
        object evidence;
        object details;
        string status;
        if (outcome is DotNetApiAccountingOutcome.Success success)
        {
            var inv = success.Inventory;
            DeliveredMetadataOracle.CheckPhysicalRoster(md,bytes,inv,policy==DotNetApiVisibility.PublicAndProtected);
            var declarationCounts = CheckDeclarations(md,inv,policy==DotNetApiVisibility.PublicAndProtected);
            var replay = DotNetAssemblyMetadataReader.ReadApiAccounting(bytes,limits,CancellationToken.None);
            Need(replay is DotNetApiAccountingOutcome.Success again &&
                JsonSerializer.SerializeToUtf8Bytes(again.Inventory).SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(inv)),
                "Same-byte replay differs: " + name + "/" + policy);
            var dispositions = inv.Rows.GroupBy(x=>x.Disposition.ToString())
                .OrderBy(x=>x.Key,StringComparer.Ordinal).ToDictionary(x=>x.Key,x=>x.Count(),StringComparer.Ordinal);
            var unsupported = inv.Rows.Where(x=>x.Disposition==DotNetApiRowDisposition.Unsupported)
                .GroupBy(x=>(x.Table,x.Reason)).OrderBy(x=>x.Key.Table,StringComparer.Ordinal).ThenBy(x=>x.Key.Reason,StringComparer.Ordinal)
                .Select(x=>new { table=x.Key.Table,reason=x.Key.Reason,count=x.Count() }).ToArray();
            var nullableSlots = inv.ParameterSlots.GroupBy(x=>x.NullableApplication?.Status.ToString()??"Absent")
                .OrderBy(x=>x.Key,StringComparer.Ordinal).ToDictionary(x=>x.Key,x=>x.Count(),StringComparer.Ordinal);
            var nullableMembers = inv.MemberNullableFacts.GroupBy(x=>x.Application.Status.ToString())
                .OrderBy(x=>x.Key,StringComparer.Ordinal).ToDictionary(x=>x.Key,x=>x.Count(),StringComparer.Ordinal);
            var defaults = inv.ParameterSlots.GroupBy(x=>x.DeclaredDefault?.Status.ToString()??"Absent")
                .OrderBy(x=>x.Key,StringComparer.Ordinal).ToDictionary(x=>x.Key,x=>x.Count(),StringComparer.Ordinal);
            var semantics = inv.MethodSemantics.GroupBy(x=>x.SignatureStatus.ToString())
                .OrderBy(x=>x.Key,StringComparer.Ordinal).ToDictionary(x=>x.Key,x=>x.Count(),StringComparer.Ordinal);
            status = "bounded-success";
            details = new { declarationCounts,ledgerRows=inv.Rows.Count,dispositions,unsupported,nullableSlots,nullableMembers,defaults,semantics,
                genericParameters=inv.GenericParameters.Count,genericConstraints=inv.GenericConstraints.Count,
                baseTypes=inv.BaseTypes.Count,interfaceImplementations=inv.InterfaceImplementations.Count,
                methodImplementations=inv.MethodImplementations.Count,forwarders=inv.ExportedTypes.Count };
            evidence = new { assemblyName=name,assemblySha256=Sha(bytes),policy=policy.ToString(),status,limits,inventory=inv,completeInventory=false };
            succeeded++;
        }
        else if (outcome is DotNetApiAccountingOutcome.Failure failure)
        {
            Need(Enum.IsDefined(failure.Kind),"Unknown hard refusal.");
            var repeated = DotNetAssemblyMetadataReader.ReadApiAccounting(bytes,limits,CancellationToken.None);
            Need(repeated is DotNetApiAccountingOutcome.Failure again && again.Kind==failure.Kind,"Refusal replay differs.");
            status = "refused-" + failure.Kind;
            // Keep the independent raw table count even when the provider
            // refuses the entire ledger. No partial data is inferred.
            details = new { failure=failure.Kind.ToString(),typeRows=md.GetTableRowCount(TableIndex.TypeDef),
                methodRows=md.GetTableRowCount(TableIndex.MethodDef),fieldRows=md.GetTableRowCount(TableIndex.Field),
                propertyRows=md.GetTableRowCount(TableIndex.Property),eventRows=md.GetTableRowCount(TableIndex.Event) };
            evidence = new { assemblyName=name,assemblySha256=Sha(bytes),policy=policy.ToString(),status,limits,details,completeInventory=false };
            refused++;
        }
        else throw new InvalidDataException("Unknown accounting outcome.");
        var json = JsonSerializer.SerializeToUtf8Bytes(evidence);
        aggregate += json.Length;
        Need(aggregate <= 134_217_728,"Aggregate retained observation budget.");
        var path = Path.Combine(output,name + "." + policy + ".json");
        using (var stream = new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None))
            stream.Write(json);
        var digest = Hash(path);
        Need(digest==Sha(json)&&results.TryAdd(path,digest),"Retained report digest or duplicate.");
        summaries.Add(JsonSerializer.Serialize(new { assemblyName=name,assemblySha256=Sha(bytes),policy=policy.ToString(),status,
            reportSha256=digest,reportBytes=json.Length,details,completeInventory=false }));
    }
}
Need(succeeded+refused==26 && results.Count==26 && results.All(x=>Hash(x.Key)==x.Value) &&
    expected.All(x=>Hash(x.Key)==x.Value),"Post-observation roster or digest drift.");
if(projectInventory)
{
    var provenance=new MathInventoryProvenance(pin,snapshotSha,identitySha,projectSha,dependencySha,
        "dw.tools.nuget","20260.20261203.1001",
        "fac0b73151e55cbd8fbdbaa72a2fef16fb189bf23fa18d553141b950540b3db7",args[1],
        "84f0b577fee5292626e61ff5f800d986747bb1a919a36bb16ac7c788edd4be81",
        "11.0.100","net11.0","Release");
    var projectionWitnesses=witnesses.Select(w=>new MathInventoryWitness(Text(w,"assemblyName"),Text(w,"assemblyVersion"),
        Guid.Parse(Text(w,"mvid")),Text(w,"sha256"),checked((int)w.GetProperty("byteCount").GetInt64()),Text(w,"assetsSha256"))).ToArray();
    var projection=M13BuildTimeInventoryProjection.VerifyAndBuild(provenance,projectionWitnesses,projectionObservations.ToArray());
    Need(expected.All(x=>Hash(x.Key)==x.Value),"Source or binary drift before projection publication.");
    var projectionPath=Path.Combine(output,"math-inventory-projection.json");
    using(var stream=new FileStream(projectionPath,FileMode.CreateNew,FileAccess.Write,FileShare.None))
        stream.Write(projection);
    Need(Hash(projectionPath)==Sha(projection),"Projection digest differs.");
}
var summaryBytes = System.Text.Encoding.UTF8.GetBytes(string.Join("\n",summaries));
Need(summaryBytes.Length<=131_072,"Durable summary budget.");
var summaryPath = Path.Combine(output,"math-accounting-summary.jsonl");
File.WriteAllBytes(summaryPath,summaryBytes);
Need(Hash(summaryPath)==Sha(summaryBytes),"Summary digest differs.");
foreach (var summary in summaries) Console.WriteLine("MATH-RS597-ASSEMBLY|" + summary);
Console.WriteLine("MATH-RS597-MATH-ACCOUNTING|assemblies=13|policies=2|success=" + succeeded + "|refused=" + refused +
    "|reportBytes=" + aggregate + "|summarySha256=" + Sha(summaryBytes) +
    "|workspace=" + Path.GetRelativePath(repo,output).Replace('\\','/') + "|limits=ceiling|mathRebuilt=false|completeInventory=false|publication=false|PASS");

// Verify the declared visibility roster with independent handles, owners and
// raw signature bytes. Each selected declaration must be included or explicitly
// unsupported; no excluded visible declaration may silently disappear.
static object CheckDeclarations(MetadataReader md,DotNetApiAccountingInventory inv,bool protect)
{
    bool Visible(TypeDefinitionHandle h)
    {
        var t=md.GetTypeDefinition(h);
        var flags=t.Attributes & TypeAttributes.VisibilityMask;
        var parent=t.GetDeclaringType();
        return parent.IsNil ? flags==TypeAttributes.Public :
            Visible(parent)&&(flags==TypeAttributes.NestedPublic ||
                (protect && flags is TypeAttributes.NestedFamily or TypeAttributes.NestedFamORAssem));
    }
    bool MethodVisible(MethodDefinitionHandle h)
    {
        if(h.IsNil) return false;
        var access=md.GetMethodDefinition(h).Attributes & MethodAttributes.MemberAccessMask;
        return access==MethodAttributes.Public || (protect && access is MethodAttributes.Family or MethodAttributes.FamORAssem);
    }
    bool FieldVisible(FieldDefinitionHandle h)
    {
        var access=md.GetFieldDefinition(h).Attributes & FieldAttributes.FieldAccessMask;
        return access==FieldAttributes.Public || (protect && access is FieldAttributes.Family or FieldAttributes.FamORAssem);
    }
    var selectedTypes=md.TypeDefinitions.Where(Visible).ToArray();
    var selectedMethods=selectedTypes.SelectMany(h=>md.GetTypeDefinition(h).GetMethods()).Where(MethodVisible).ToArray();
    var selectedFields=selectedTypes.SelectMany(h=>md.GetTypeDefinition(h).GetFields()).Where(FieldVisible).ToArray();
    var selectedProperties=selectedTypes.SelectMany(h=>md.GetTypeDefinition(h).GetProperties().Where(p=>
    {
        var a=md.GetPropertyDefinition(p).GetAccessors();
        return MethodVisible(a.Getter)||MethodVisible(a.Setter)||a.Others.Any(MethodVisible);
    }).Select(p=>(handle:p,owner:MetadataTokens.GetToken(h)))).ToArray();
    var selectedEvents=selectedTypes.SelectMany(h=>md.GetTypeDefinition(h).GetEvents().Where(e=>
    {
        var a=md.GetEventDefinition(e).GetAccessors();
        return MethodVisible(a.Adder)||MethodVisible(a.Remover)||MethodVisible(a.Raiser)||a.Others.Any(MethodVisible);
    }).Select(e=>(handle:e,owner:MetadataTokens.GetToken(h)))).ToArray();
    void Check(string table,IEnumerable<int> selected,IEnumerable<int> projected)
    {
        var wanted=selected.ToHashSet();
        var emitted=projected.ToArray();
        var rows=inv.Rows.Where(x=>x.Table==table).ToDictionary(x=>x.MetadataToken ?? throw new InvalidDataException("Missing declaration token."));
        Need(wanted.All(token=>rows.TryGetValue(token,out var r)&&
            r.Disposition is DotNetApiRowDisposition.Included or DotNetApiRowDisposition.Unsupported),
            "Selected declaration has no admitted or unsupported disposition: "+table);
        Need(rows.Values.Where(r=>r.Disposition!=DotNetApiRowDisposition.Excluded).All(r=>wanted.Contains(r.MetadataToken!.Value)),
            "Out-of-scope declaration is not excluded: "+table);
        Need(emitted.Distinct().Count()==emitted.Length &&
            rows.Values.Where(r=>r.Disposition==DotNetApiRowDisposition.Included).Select(r=>r.MetadataToken!.Value).Order()
                .SequenceEqual(emitted.Order()),"Included declaration projection differs: "+table);
    }
    Check("TypeDef",selectedTypes.Select(h=>MetadataTokens.GetToken(h)),inv.Types.Select(x=>x.MetadataToken));
    Check("MethodDef",selectedMethods.Select(h=>MetadataTokens.GetToken(h)),inv.Methods.Select(x=>x.MetadataToken));
    Check("Field",selectedFields.Select(h=>MetadataTokens.GetToken(h)),inv.Fields.Select(x=>x.MetadataToken));
    Check("Property",selectedProperties.Select(x=>MetadataTokens.GetToken(x.handle)),inv.Properties.Select(x=>x.MetadataToken));
    Check("Event",selectedEvents.Select(x=>MetadataTokens.GetToken(x.handle)),inv.Events.Select(x=>x.MetadataToken));
    var types=inv.Types.ToDictionary(x=>x.MetadataToken);
    foreach(var t in inv.Types)
    {
        var d=md.GetTypeDefinition(MetadataTokens.TypeDefinitionHandle(t.MetadataToken&0x00ffffff));
        var parent=d.GetDeclaringType();
        Need(t.Name==md.GetString(d.Name)&&t.Namespace==md.GetString(d.Namespace)&&t.RawAttributes==(int)d.Attributes&&
            (parent.IsNil ? t.OwnerToken is null && t.DeclaringTypeKey is null :
                t.OwnerToken==MetadataTokens.GetToken(parent)&&t.DeclaringTypeKey==types[MetadataTokens.GetToken(parent)].CanonicalKey),
            "Declared type identity or nested owner differs.");
    }
    bool Signature(string hex,BlobHandle handle)=>string.Equals(hex,Convert.ToHexString(md.GetBlobBytes(handle)),StringComparison.OrdinalIgnoreCase);
    foreach(var m in inv.Methods)
    {
        var d=md.GetMethodDefinition(MetadataTokens.MethodDefinitionHandle(m.MetadataToken&0x00ffffff));
        Need(m.OwnerToken==MetadataTokens.GetToken(d.GetDeclaringType())&&m.DeclaringTypeKey==types[m.OwnerToken].CanonicalKey&&
            m.Name==md.GetString(d.Name)&&m.RawAttributes==(int)d.Attributes&&Signature(m.SignatureHex,d.Signature),
            "Declared method differs.");
    }
    foreach(var f in inv.Fields)
    {
        var d=md.GetFieldDefinition(MetadataTokens.FieldDefinitionHandle(f.MetadataToken&0x00ffffff));
        Need(f.OwnerToken==MetadataTokens.GetToken(d.GetDeclaringType())&&f.DeclaringTypeKey==types[f.OwnerToken].CanonicalKey&&
            f.Name==md.GetString(d.Name)&&f.RawAttributes==(int)d.Attributes&&Signature(f.SignatureHex,d.Signature),"Declared field differs.");
    }
    foreach(var p in inv.Properties)
    {
        var h=MetadataTokens.PropertyDefinitionHandle(p.MetadataToken&0x00ffffff);
        var d=md.GetPropertyDefinition(h);
        Need(p.OwnerToken==selectedProperties.Single(x=>x.handle==h).owner&&p.DeclaringTypeKey==types[p.OwnerToken].CanonicalKey&&
            p.Name==md.GetString(d.Name)&&p.RawAttributes==(int)d.Attributes&&Signature(p.SignatureHex,d.Signature),"Declared property differs.");
    }
    foreach(var e in inv.Events)
    {
        var h=MetadataTokens.EventDefinitionHandle(e.MetadataToken&0x00ffffff);
        var d=md.GetEventDefinition(h);
        Need(e.OwnerToken==selectedEvents.Single(x=>x.handle==h).owner&&e.DeclaringTypeKey==types[e.OwnerToken].CanonicalKey&&
            e.Name==md.GetString(d.Name)&&e.RawAttributes==(int)d.Attributes&&e.EventTypeToken==MetadataTokens.GetToken(d.Type),
            "Declared event differs.");
    }
    var keys=inv.Types.Select(x=>x.CanonicalKey).Concat(inv.Methods.Select(x=>x.CanonicalKey))
        .Concat(inv.Fields.Select(x=>x.CanonicalKey)).Concat(inv.Properties.Select(x=>x.CanonicalKey)).Concat(inv.Events.Select(x=>x.CanonicalKey)).ToArray();
    Need(keys.All(k=>!string.IsNullOrWhiteSpace(k))&&keys.Distinct(StringComparer.Ordinal).Count()==keys.Length,
        "Canonical declaration collision.");
    return new { selectedTypes=selectedTypes.Length,selectedMethods=selectedMethods.Length,selectedFields=selectedFields.Length,
        selectedProperties=selectedProperties.Length,selectedEvents=selectedEvents.Length,
        includedTypes=inv.Types.Count,includedMethods=inv.Methods.Count,includedFields=inv.Fields.Count,
        includedProperties=inv.Properties.Count,includedEvents=inv.Events.Count };
}
