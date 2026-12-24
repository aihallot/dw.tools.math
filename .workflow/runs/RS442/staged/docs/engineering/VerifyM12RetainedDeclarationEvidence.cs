#:property PublishAot=false
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;

if (args is not ["--check"]) throw new ArgumentException("Expected --check.");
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
sealed record DeclarationRow(int Token,string Kind,string DeclaringType,string Name,string Signature,int Arity);
