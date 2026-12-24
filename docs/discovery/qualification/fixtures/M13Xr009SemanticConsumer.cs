using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using Dw.Tools.NuGet;

static void Need(bool condition, string message)
{
    if (!condition) throw new InvalidDataException("MATH-RS621: " + message);
}
static string Hash(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));
Need(args.Length == 3, "Expected fresh RS620 fixture, isolated side-effect target and absent sentinel path.");
const string providerHash = "7223117f1582a81f87b8cfbca5c1974d125b996ecbaed1a7a5d8b853f8684db5";
Need(Hash(File.ReadAllBytes(typeof(DotNetAssemblyMetadataReader).Assembly.Location)) == providerHash, "Exact loaded shared reader.");
var bytes = File.ReadAllBytes(args[0]);
using var pe = new PEReader(new MemoryStream(bytes, writable:false));
var md = pe.GetMetadataReader();
Need(md.IsAssembly && md.GetString(md.GetAssemblyDefinition().Name) == "consumer", "RS620 fixture assembly.");
var expected = new (string Type, string Method, string Signature, string? Id)[]
{
    ("Rs620Annotated","Sum","0002080808","math.rs620.sum"),
    ("Rs620Annotated","Sum","00020A0A0A",null),
    ("Rs620Annotated","Square","00010808","math.rs620.square"),
    ("Rs620Annotated","Helper","00010808",null),
    ("Rs620Duplicate","A","00010808","math.rs620.duplicate"),
    ("Rs620Duplicate","B","00010808","math.rs620.duplicate"),
    ("Rs620Optional","Read","00010808","math.rs620.optional"),
    ("Rs620Unselected","Helper","00010808",null)
};
bool IsCommon(CustomAttribute attribute)
{
    if (attribute.Constructor.Kind != HandleKind.MemberReference) return false;
    var member = md.GetMemberReference((MemberReferenceHandle)attribute.Constructor);
    if (member.Parent.Kind != HandleKind.TypeReference) return false;
    var type = md.GetTypeReference((TypeReferenceHandle)member.Parent);
    return md.GetString(type.Namespace) == "Dw.Discovery" && md.GetString(type.Name) == "DiscoveryCandidateAttribute";
}
var witnesses = new List<(int Token,int TypeToken,string Method,string Signature,string? Id,int? AttributeRow,int? AttributeToken,int? ConstructorToken)>();
foreach (var entry in expected)
{
    var th = md.TypeDefinitions.Single(h =>
    {
        var t = md.GetTypeDefinition(h);
        return md.GetString(t.Namespace) == "" && md.GetString(t.Name) == entry.Type;
    });
    var mh = md.GetTypeDefinition(th).GetMethods().Single(h =>
    {
        var m = md.GetMethodDefinition(h);
        return md.GetString(m.Name) == entry.Method && Convert.ToHexString(md.GetBlobBytes(m.Signature)) == entry.Signature;
    });
    var method = md.GetMethodDefinition(mh);
    Need((method.Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.Public &&
        method.Attributes.HasFlag(MethodAttributes.Static), "Expected public static fixture member.");
    var attrs = method.GetCustomAttributes().Where(h => IsCommon(md.GetCustomAttribute(h))).ToArray();
    Need(attrs.Length == (entry.Id is null ? 0 : 1), "Independent opt-in count " + entry.Type + "." + entry.Method);
    int? row = null, attributeToken = null, constructorToken = null;
    if (attrs.Length == 1)
    {
        var attr = md.GetCustomAttribute(attrs[0]);
        var member = md.GetMemberReference((MemberReferenceHandle)attr.Constructor);
        var type = md.GetTypeReference((TypeReferenceHandle)member.Parent);
        Need(attr.Parent == mh && type.ResolutionScope.Kind == HandleKind.AssemblyReference &&
            md.GetString(member.Name) == ".ctor" &&
            Convert.ToHexString(md.GetBlobBytes(member.Signature)) == "2002010E0E", "Exact common attribute constructor.");
        var scope = md.GetAssemblyReference((AssemblyReferenceHandle)type.ResolutionScope);
        Need(md.GetString(scope.Name) == "dw.discovery" && scope.Version == new Version(1,0,0,0), "Exact declared attribute assembly scope.");
        // Independent, fixture-specific oracle for the known (string,string) constructor.
        // This is not a general attribute decoder or a production extraction route.
        var blob = md.GetBlobReader(attr.Value);
        Need(blob.ReadUInt16() == 1 && blob.ReadSerializedString() == entry.Id &&
            blob.ReadSerializedString() == "arithmetic" && blob.ReadUInt16() == 0 &&
            blob.RemainingBytes == 0, "Exact two string arguments and no named arguments.");
        row = MetadataTokens.GetRowNumber(attrs[0]);
        attributeToken = MetadataTokens.GetToken(attrs[0]);
        constructorToken = MetadataTokens.GetToken(attr.Constructor);
    }
    witnesses.Add((MetadataTokens.GetToken(mh),MetadataTokens.GetToken(th),entry.Type+"."+entry.Method,
        entry.Signature,entry.Id,row,attributeToken,constructorToken));
}
Need(witnesses.Select(x=>x.Token).Distinct().Count()==8 &&
    witnesses.Count(x=>x.AttributeRow.HasValue)==5 &&
    md.CustomAttributes.Count(h=>IsCommon(md.GetCustomAttribute(h)))==8,
    "Exact fixture roster: five annotations, three unselected methods.");
Console.WriteLine("MATH-RS621-PHYSICAL-ORACLE|methods=8|attributes=5|unselected=3|overloadIdentity=true|duplicateOptInId=true|constructorScope=true|argumentParity=true|PASS");

var selector=new DotNetApiMethodAttributeSelector(new DotNetApiAssemblyScope("dw.discovery","1.0.0.0","",null,true),"Dw.Discovery","DiscoveryCandidateAttribute");
var vt=md.TypeDefinitions.Single(h=>md.GetString(md.GetTypeDefinition(h).Name)=="Rs1034Visibility");
var visibilityWitnesses=new[]{("Read","20010808","math.rs1034.public",false),("Read","20010A0A","math.rs1034.overload",false),("Hidden","20010808","math.rs1034.protected",true)}.Select(entry=>{
    var mh=md.GetTypeDefinition(vt).GetMethods().Single(h=>md.GetString(md.GetMethodDefinition(h).Name)==entry.Item1 && Convert.ToHexString(md.GetBlobBytes(md.GetMethodDefinition(h).Signature))==entry.Item2);
    var m=md.GetMethodDefinition(mh);
    Need((m.Attributes & MethodAttributes.MemberAccessMask)==(entry.Item4?MethodAttributes.Family:MethodAttributes.Public),"Physical visibility.");
    var ah=m.GetCustomAttributes().Single(h=>IsCommon(md.GetCustomAttribute(h)));
    var blob=md.GetBlobReader(md.GetCustomAttribute(ah).Value);
    Need(blob.ReadUInt16()==1 && blob.ReadSerializedString()==entry.Item3 && blob.ReadSerializedString()=="arithmetic" && blob.ReadUInt16()==0 && blob.RemainingBytes==0,"Physical arguments.");
    return (Token:MetadataTokens.GetToken(mh),Row:MetadataTokens.GetRowNumber(ah),Id:entry.Item3,Protected:entry.Item4);
}).ToArray();
string[]? firstKeys = null;
foreach (var visibility in new[]{DotNetApiVisibility.PublicOnly,DotNetApiVisibility.PublicAndProtected})
{
    var outcome = DotNetAssemblyMetadataReader.ReadApiAccounting(bytes,
        DotNetApiAccountingPolicy.Default with { Visibility = visibility }, CancellationToken.None);
    var inventory = outcome switch
    {
        DotNetApiAccountingOutcome.Success success => success.Inventory,
        DotNetApiAccountingOutcome.Failure failure => throw new InvalidDataException("Shared reader refused: "+failure.Kind),
        _ => throw new InvalidDataException("Unknown accounting outcome.")
    };
    Need(inventory.Visibility == visibility && !inventory.IsComplete &&
        inventory.SourceSha256.Equals(Hash(bytes),StringComparison.OrdinalIgnoreCase) &&
        inventory.SourceBytes == bytes.Length && inventory.ModuleVersionId == md.GetGuid(md.GetModuleDefinition().Mvid),
        "Current shared accounting identity/limits.");
    Need(inventory.MethodAttributeFacts is null,"Legacy projection absent.");
    var selected=DotNetAssemblyMetadataReader.ReadApiAccounting(bytes,DotNetApiAccountingPolicy.Default with { Visibility=visibility },selector,CancellationToken.None) as DotNetApiAccountingOutcome.Success ?? throw new InvalidDataException("Selector refused.");
    var typed=selected.Inventory;
    var facts=typed.MethodAttributeFacts ?? throw new InvalidDataException("Missing typed facts.");
    Need(facts.Count==8 && typed.SourceSha256==inventory.SourceSha256 && typed.ModuleVersionId==inventory.ModuleVersionId && !typed.IsComplete,"Exact selected inventory.");
    Need(typed.Methods.SequenceEqual(inventory.Methods),"Legacy declaration parity.");
    var changedRows=witnesses.Where(x=>x.AttributeRow.HasValue).Select(x=>x.AttributeRow!.Value).Concat(visibilityWitnesses.Select(x=>x.Row)).ToHashSet();
    Need(changedRows.Count==8,"Exact independently identified selected rows.");
    Need(typed.Rows.Where(x=>x.Table!="CustomAttribute"||!changedRows.Contains(x.Row)).SequenceEqual(inventory.Rows.Where(x=>x.Table!="CustomAttribute"||!changedRows.Contains(x.Row))),"Unrelated ledger parity.");
    var replay=DotNetAssemblyMetadataReader.ReadApiAccounting(bytes,DotNetApiAccountingPolicy.Default with { Visibility=visibility },selector,CancellationToken.None) as DotNetApiAccountingOutcome.Success ?? throw new InvalidDataException("Replay refused.");
    Need(facts.SequenceEqual(replay.Inventory.MethodAttributeFacts!),"Deterministic typed replay.");
    var keys = new List<string>();
    foreach (var witness in witnesses)
    {
        var method = inventory.Methods.Single(x=>x.MetadataToken==witness.Token);
        Need(method.OwnerToken==witness.TypeToken && method.SignatureHex==witness.Signature &&
            method.Name==witness.Method[(witness.Method.LastIndexOf('.')+1)..] &&
            method.CanonicalKey.Length==64, "Exact shared declaration identity "+witness.Method);
        keys.Add(method.CanonicalKey);
        if (witness.AttributeRow is not int row)
        {
            Need(!facts.Any(x=>x.OwnerToken==witness.Token),"Unselected method.");
            continue;
        }
        var fact=facts.Single(x=>x.Row==row);
        Need(fact.MetadataToken==witness.AttributeToken && fact.OwnerToken==witness.Token && fact.OwnerCanonicalKey==method.CanonicalKey &&
            fact.ConstructorToken==witness.ConstructorToken && fact.ConstructorSignatureHex=="2002010E0E" &&
            fact.AttributeNamespace==selector.Namespace && fact.AttributeName==selector.Name && fact.AttributeAssembly==selector.Assembly &&
            fact.Disposition==DotNetApiRowDisposition.Included && fact.FirstArgument==witness.Id && fact.SecondArgument=="arithmetic","Exact typed fact.");
        var selectedRow=typed.Rows.Single(x=>x.Table=="CustomAttribute"&&x.Row==row);
        Need(selectedRow.MetadataToken==fact.MetadataToken && selectedRow.OwnerToken==fact.OwnerToken && selectedRow.Disposition==fact.Disposition && selectedRow.Reason==fact.Reason,"Typed ledger parity.");
        var ledger = inventory.Rows.Single(x=>x.Table=="CustomAttribute"&&x.Row==row);
        Need(ledger.MetadataToken==witness.AttributeToken && ledger.OwnerToken==witness.Token &&
            ledger.Disposition==DotNetApiRowDisposition.Excluded && ledger.Reason=="attribute-not-in-v1-policy",
            "Expected physical-but-unprojected attribute witness.");
        Need(!inventory.ParameterAttributeFacts.Any(x=>x.Row==row) &&
            !inventory.NullableAttributeFacts.Any(x=>x.Row==row), "No typed attribute fact projected for this method.");
        Console.WriteLine("MATH-RS621-ATTRIBUTE-GAP|visibility="+visibility+"|method="+witness.Method+
            "|id="+witness.Id+"|ownerToken="+witness.Token.ToString("X8",System.Globalization.CultureInfo.InvariantCulture)+
            "|canonicalKey="+method.CanonicalKey+"|attributeRow="+row+"|constructorToken="+
            witness.ConstructorToken!.Value.ToString("X8",System.Globalization.CultureInfo.InvariantCulture)+
            "|ledger=Excluded|reason=attribute-not-in-v1-policy|PASS");
    }
    Need(keys.Distinct(StringComparer.Ordinal).Count()==8,"Distinct canonical keys including overloads.");
    if (firstKeys is null) firstKeys=keys.ToArray();
    else Need(firstKeys.SequenceEqual(keys,StringComparer.Ordinal),"Stable exact keys across visibility policies.");
}
// Independent negative controls on the same immutable fixture.
foreach(var visibility in new[]{DotNetApiVisibility.PublicOnly,DotNetApiVisibility.PublicAndProtected})
{
    var policy=DotNetApiAccountingPolicy.Default with { Visibility=visibility };
    var wrong=new DotNetApiMethodAttributeSelector(new DotNetApiAssemblyScope("wrong.discovery","1.0.0.0","",null,true),"Dw.Discovery","DiscoveryCandidateAttribute");
    var result=DotNetAssemblyMetadataReader.ReadApiAccounting(bytes,policy,wrong,CancellationToken.None) as DotNetApiAccountingOutcome.Success ?? throw new InvalidDataException("Wrong-scope accounting refused.");
    var facts=result.Inventory.MethodAttributeFacts ?? throw new InvalidDataException("Missing wrong-scope facts.");
    Need(facts.Count==8,"Wrong-scope physical roster.");
    foreach(var witness in visibilityWitnesses)
    {
        var fact=facts.Single(x=>x.Row==witness.Row);
        var excluded=witness.Protected && visibility==DotNetApiVisibility.PublicOnly;
        Need(fact.OwnerToken==witness.Token && fact.MetadataToken==MetadataTokens.GetToken(MetadataTokens.CustomAttributeHandle(witness.Row)) &&
            fact.Disposition==(excluded?DotNetApiRowDisposition.Excluded:DotNetApiRowDisposition.Unsupported) &&
            fact.Reason==(excluded?"attribute-owner-excluded":"method-attribute-scope-unsupported") &&
            fact.FirstArgument is null && fact.SecondArgument is null,"Extended wrong-scope refusal.");
        var row=result.Inventory.Rows.Single(x=>x.Table=="CustomAttribute"&&x.Row==fact.Row);
        Need(row.OwnerToken==fact.OwnerToken && row.MetadataToken==fact.MetadataToken && row.Disposition==fact.Disposition && row.Reason==fact.Reason,"Extended wrong-scope ledger parity.");
    }
    foreach(var witness in witnesses.Where(x=>x.AttributeRow.HasValue))
    {
        var fact=facts.Single(x=>x.Row==witness.AttributeRow);
        Need(fact.OwnerToken==witness.Token && fact.MetadataToken==witness.AttributeToken &&
            fact.Disposition==DotNetApiRowDisposition.Unsupported && fact.Reason=="method-attribute-scope-unsupported" &&
            fact.FirstArgument is null && fact.SecondArgument is null,"Wrong-scope refusal.");
        var row=result.Inventory.Rows.Single(x=>x.Table=="CustomAttribute"&&x.Row==fact.Row);
        Need(row.Disposition==fact.Disposition && row.Reason==fact.Reason,"Wrong-scope ledger parity.");
    }
    var absent=new DotNetApiMethodAttributeSelector(selector.Assembly,"Dw.Discovery","AbsentAttribute");
    var empty=DotNetAssemblyMetadataReader.ReadApiAccounting(bytes,policy,absent,CancellationToken.None) as DotNetApiAccountingOutcome.Success ?? throw new InvalidDataException("Absent selector refused.");
    Need(empty.Inventory.MethodAttributeFacts is {Count:0},"Absent attribute distinct from unsupported.");
    using var cancelled=new CancellationTokenSource();
    cancelled.Cancel();
    bool refused=false;
    try { _=DotNetAssemblyMetadataReader.ReadApiAccounting(bytes,policy,selector,cancelled.Token); }
    catch(OperationCanceledException) { refused=true; }
    Need(refused,"Valid fixture pre-cancellation.");
}
Console.WriteLine("MATH-RS1033-NEGATIVE|wrongScope=10|absent=2|preCancelled=2|PASS");
Console.WriteLine("MATH-RS1034-EXTENDED-NEGATIVE|unsupported=5|excluded=1|PASS");
foreach(var visibility in new[]{DotNetApiVisibility.PublicOnly,DotNetApiVisibility.PublicAndProtected})
{
    var result=DotNetAssemblyMetadataReader.ReadApiAccounting(bytes,DotNetApiAccountingPolicy.Default with {Visibility=visibility},selector,CancellationToken.None) as DotNetApiAccountingOutcome.Success ?? throw new InvalidDataException("Visibility accounting refused.");
    var facts=result.Inventory.MethodAttributeFacts!;
    foreach(var witness in visibilityWitnesses)
    {
        var fact=facts.Single(x=>x.Row==witness.Row);
        var excluded=witness.Protected && visibility==DotNetApiVisibility.PublicOnly;
        Need(fact.OwnerToken==witness.Token && fact.Disposition==(excluded?DotNetApiRowDisposition.Excluded:DotNetApiRowDisposition.Included),"Visibility disposition.");
        Need(excluded?fact.FirstArgument is null && fact.SecondArgument is null && fact.Reason=="attribute-owner-excluded":fact.FirstArgument==witness.Id && fact.SecondArgument=="arithmetic" && fact.OwnerCanonicalKey==result.Inventory.Methods.Single(x=>x.MetadataToken==witness.Token).CanonicalKey,"Visibility arguments and key.");
        var row=result.Inventory.Rows.Single(x=>x.Table=="CustomAttribute"&&x.Row==witness.Row);
        Need(row.Disposition==fact.Disposition && row.Reason==fact.Reason,"Visibility ledger parity.");
    }
    Need(facts.Where(x=>visibilityWitnesses.Any(w=>!w.Protected&&w.Row==x.Row)).Select(x=>x.OwnerCanonicalKey).Distinct().Count()==2,"Distinct overload keys.");
}
Console.WriteLine("MATH-RS1034-VISIBILITY|overloads=2|protected=1|policies=2|PASS");
// Isolated physical variants of the validated fixture; never change the baseline bytes.
var target=witnesses.Single(x=>x.Id=="math.rs620.sum");
var handle=MetadataTokens.CustomAttributeHandle(target.AttributeRow!.Value);
var originalBlob=md.GetBlobBytes(md.GetCustomAttribute(handle).Value);
var matches=new List<int>();
for(int i=0;i<=bytes.Length-originalBlob.Length;i++)
    if(bytes.AsSpan(i,originalBlob.Length).SequenceEqual(originalBlob)) matches.Add(i);
Need(matches.Count==1,"Unique physical blob witness.");
var offset=matches.Single();
Need(originalBlob[0]==1 && originalBlob[1]==0 && originalBlob[2]==14 && originalBlob[^2]==0 && originalBlob[^1]==0,"Frozen literal blob shape.");
foreach(var variant in new[]{("null",2,(byte)255),("invalid-utf8",3,(byte)255),("named",originalBlob.Length-2,(byte)1),("truncated-string",2,(byte)127)})
{
    var altered=(byte[])bytes.Clone();
    altered[offset+variant.Item2]=variant.Item3;
    using var changedPe=new PEReader(new MemoryStream(altered,writable:false));
    var changedMd=changedPe.GetMetadataReader();
    var changedBlob=changedMd.GetBlobBytes(changedMd.GetCustomAttribute(handle).Value);
    Need(changedBlob.Length==originalBlob.Length && changedBlob[variant.Item2]==variant.Item3 && !changedBlob.SequenceEqual(originalBlob),"Physical mutation witness.");
    foreach(var visibility in new[]{DotNetApiVisibility.PublicOnly,DotNetApiVisibility.PublicAndProtected})
    {
        var policy=DotNetApiAccountingPolicy.Default with {Visibility=visibility};
        var result=DotNetAssemblyMetadataReader.ReadApiAccounting(altered,policy,selector,CancellationToken.None) as DotNetApiAccountingOutcome.Success ?? throw new InvalidDataException("Malformed blob accounting refused.");
        var facts=result.Inventory.MethodAttributeFacts!;
        Need(facts.Count==8 && result.Inventory.SourceSha256.Equals(Hash(altered),StringComparison.OrdinalIgnoreCase),"Malformed inventory identity.");
        var fact=facts.Single(x=>x.Row==target.AttributeRow);
        Need(fact.OwnerToken==target.Token && fact.MetadataToken==target.AttributeToken && fact.Disposition==DotNetApiRowDisposition.Unsupported && fact.Reason=="method-attribute-blob-unsupported" && fact.FirstArgument is null && fact.SecondArgument is null,"Malformed blob refusal: "+variant.Item1);
        var row=result.Inventory.Rows.Single(x=>x.Table=="CustomAttribute"&&x.Row==fact.Row);
        Need(row.Disposition==fact.Disposition && row.Reason==fact.Reason && row.OwnerToken==fact.OwnerToken,"Malformed ledger parity.");
        var baseline=DotNetAssemblyMetadataReader.ReadApiAccounting(bytes,policy,selector,CancellationToken.None) as DotNetApiAccountingOutcome.Success ?? throw new InvalidDataException("Baseline refused.");
        Need(facts.Where(x=>x.Row!=fact.Row).SequenceEqual(baseline.Inventory.MethodAttributeFacts!.Where(x=>x.Row!=fact.Row)),"Unrelated facts unchanged.");
    }
}
Console.WriteLine("MATH-RS1035-MALFORMED|variants=4|policies=2|PASS");
// Isolated constructor-signature variant. The signature heap may be shared;
// verify every selected row against its independently observed constructor.
var ctorHandle=MetadataTokens.MemberReferenceHandle(target.ConstructorToken!.Value & 0x00ffffff);
var signatureHandle=md.GetMemberReference(ctorHandle).Signature;
var signatureBytes=md.GetBlobBytes(signatureHandle);
Need(signatureBytes.SequenceEqual(new byte[]{0x20,2,1,0x0e,0x0e}),"Original constructor signature.");
var signatureOffsets=new List<int>();
for(int i=0;i<=bytes.Length-signatureBytes.Length-1;i++)
    if(bytes[i]==signatureBytes.Length && bytes.AsSpan(i+1,signatureBytes.Length).SequenceEqual(signatureBytes)) signatureOffsets.Add(i+1);
Need(signatureOffsets.Count==1,"Unique length-prefixed constructor signature.");
var wrongConstructor=(byte[])bytes.Clone();
wrongConstructor[signatureOffsets.Single()+4]=0x08;
using(var ctorPe=new PEReader(new MemoryStream(wrongConstructor,writable:false)))
{
    var ctorMd=ctorPe.GetMetadataReader();
    Need(ctorMd.GetBlobBytes(ctorMd.GetMemberReference(ctorHandle).Signature).SequenceEqual(new byte[]{0x20,2,1,0x0e,0x08}),"Physical wrong constructor signature.");
    foreach(var visibility in new[]{DotNetApiVisibility.PublicOnly,DotNetApiVisibility.PublicAndProtected})
    {
        var result=DotNetAssemblyMetadataReader.ReadApiAccounting(wrongConstructor,DotNetApiAccountingPolicy.Default with {Visibility=visibility},selector,CancellationToken.None) as DotNetApiAccountingOutcome.Success ?? throw new InvalidDataException("Constructor accounting refused.");
        var facts=result.Inventory.MethodAttributeFacts!;
        Need(facts.Count==8 && result.Inventory.SourceSha256.Equals(Hash(wrongConstructor),StringComparison.OrdinalIgnoreCase),"Constructor variant identity.");
        var physicalRows=witnesses.Where(w=>w.AttributeRow.HasValue).Select(w=>(Row:w.AttributeRow!.Value,Token:w.Token,Protected:false)).Concat(visibilityWitnesses.Select(w=>(w.Row,w.Token,w.Protected))).ToArray();
        foreach(var witness in physicalRows)
        {
            var physical=ctorMd.GetCustomAttribute(MetadataTokens.CustomAttributeHandle(witness.Row));
            var physicalSignature=ctorMd.GetBlobBytes(ctorMd.GetMemberReference((MemberReferenceHandle)physical.Constructor).Signature);
            Need(physicalSignature.SequenceEqual(new byte[]{0x20,2,1,0x0e,0x08}),"Wrong signature for selected row.");
            var fact=facts.Single(x=>x.Row==witness.Row);
            var excluded=witness.Protected && visibility==DotNetApiVisibility.PublicOnly;
            Need(fact.OwnerToken==witness.Token && fact.ConstructorToken==MetadataTokens.GetToken(physical.Constructor) && fact.ConstructorSignatureHex=="2002010E08" && fact.Disposition==(excluded?DotNetApiRowDisposition.Excluded:DotNetApiRowDisposition.Unsupported) && fact.Reason==(excluded?"attribute-owner-excluded":"method-attribute-constructor-unsupported") && fact.FirstArgument is null && fact.SecondArgument is null,"Wrong constructor refusal.");
            var row=result.Inventory.Rows.Single(x=>x.Table=="CustomAttribute"&&x.Row==fact.Row);
            Need(row.Disposition==fact.Disposition && row.Reason==fact.Reason && row.OwnerToken==fact.OwnerToken,"Constructor ledger parity.");
        }
    }
}
Console.WriteLine("MATH-RS1036-CONSTRUCTOR|rows=8|policies=2|PASS");

// A physical same-owner pair is different from the same capability ID on two methods.
// Move one retained row to the preceding selected owner and keep the table sorted.
var attributeRowSize=md.GetTableRowSize(TableIndex.CustomAttribute);
var attributeTableOffset=checked(pe.PEHeaders.MetadataStartOffset+md.GetTableMetadataOffset(TableIndex.CustomAttribute));
Need(attributeRowSize==6 && attributeTableOffset>=0 && checked(attributeTableOffset+attributeRowSize*md.GetTableRowCount(TableIndex.CustomAttribute))<=bytes.Length,"Bounded fixture attribute table layout.");
foreach(var pair in new[]{("identical","Rs620Duplicate.A","Rs620Duplicate.B"),("conflicting","Rs620Annotated.Sum","Rs620Annotated.Square")})
{
    var members=witnesses.Where(w=>w.AttributeRow.HasValue && (w.Method==pair.Item2||w.Method==pair.Item3)).OrderBy(w=>w.AttributeRow).ToArray();
    Need(members.Length==2,"Exact physical pair.");
    var destination=members[0]; var donor=members[1];
    int firstRow=destination.AttributeRow!.Value, lastRow=donor.AttributeRow!.Value;
    int firstOffset=checked(attributeTableOffset+(firstRow-1)*attributeRowSize);
    int lastOffset=checked(attributeTableOffset+(lastRow-1)*attributeRowSize);
    // HasCustomAttribute MethodDef tag is zero; 5 tag bits in this fixture.
    Need(System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(firstOffset,2))==((destination.Token&0x00ffffff)<<5) &&
        System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(lastOffset,2))==((donor.Token&0x00ffffff)<<5),"Physical coded parent indices.");
    var duplicateBytes=(byte[])bytes.Clone();
    var moved=bytes.AsSpan(lastOffset,attributeRowSize).ToArray();
    bytes.AsSpan(firstOffset,2).CopyTo(moved.AsSpan(0,2));
    Array.Copy(duplicateBytes,firstOffset+attributeRowSize,duplicateBytes,firstOffset+2*attributeRowSize,lastOffset-firstOffset-attributeRowSize);
    moved.CopyTo(duplicateBytes,firstOffset+attributeRowSize);
    using var duplicatePe=new PEReader(new MemoryStream(duplicateBytes,writable:false));
    var duplicateMd=duplicatePe.GetMetadataReader();
    Need(duplicateMd.GetTableRowCount(TableIndex.CustomAttribute)==md.GetTableRowCount(TableIndex.CustomAttribute),"Physical count unchanged.");
    var pairRows=new[]{firstRow,firstRow+1};
    var destinationHandle=MetadataTokens.MethodDefinitionHandle(destination.Token&0x00ffffff);
    var donorHandle=MetadataTokens.MethodDefinitionHandle(donor.Token&0x00ffffff);
    Need(pairRows.All(r=>duplicateMd.GetCustomAttribute(MetadataTokens.CustomAttributeHandle(r)).Parent==destinationHandle),"Two physical rows on one owner.");
    Need(duplicateMd.GetMethodDefinition(destinationHandle).GetCustomAttributes().Select(h=>MetadataTokens.GetRowNumber(h)).Intersect(pairRows).Count()==2 &&
        !duplicateMd.GetMethodDefinition(donorHandle).GetCustomAttributes().Any(h=>IsCommon(duplicateMd.GetCustomAttribute(h))),"Physical owner association.");
    var independentIds=new List<string>();
    foreach(int r in pairRows)
    {
        var physical=duplicateMd.GetCustomAttribute(MetadataTokens.CustomAttributeHandle(r));
        var blob=duplicateMd.GetBlobReader(physical.Value);
        Need(blob.ReadUInt16()==1,"Pair blob prolog.");
        independentIds.Add(blob.ReadSerializedString() ?? throw new InvalidDataException("Null pair ID."));
        Need(blob.ReadSerializedString()=="arithmetic" && blob.ReadUInt16()==0 && blob.RemainingBytes==0,"Pair blob arguments.");
    }
    Need(independentIds.SequenceEqual(new[]{destination.Id,donor.Id}) && (independentIds[0]==independentIds[1])==(pair.Item1=="identical"),"Independent identical/conflicting pair.");
    foreach(var visibility in new[]{DotNetApiVisibility.PublicOnly,DotNetApiVisibility.PublicAndProtected})
    {
        var policy=DotNetApiAccountingPolicy.Default with {Visibility=visibility};
        var baseline=DotNetAssemblyMetadataReader.ReadApiAccounting(bytes,policy,selector,CancellationToken.None) as DotNetApiAccountingOutcome.Success ?? throw new InvalidDataException("Baseline refused.");
        var result=DotNetAssemblyMetadataReader.ReadApiAccounting(duplicateBytes,policy,selector,CancellationToken.None) as DotNetApiAccountingOutcome.Success ?? throw new InvalidDataException("Duplicate accounting refused.");
        var facts=result.Inventory.MethodAttributeFacts!;
        Need(facts.Count==8 && result.Inventory.SourceSha256.Equals(Hash(duplicateBytes),StringComparison.OrdinalIgnoreCase) && !result.Inventory.IsComplete,"Duplicate inventory identity.");
        Need(result.Inventory.Methods.SequenceEqual(baseline.Inventory.Methods),"Declaration parity.");
        Need(!facts.Any(f=>f.OwnerToken==donor.Token) && facts.Count(f=>f.OwnerToken==destination.Token)==2,"No stale donor selection.");
        foreach(int r in pairRows)
        {
            var physical=duplicateMd.GetCustomAttribute(MetadataTokens.CustomAttributeHandle(r));
            var fact=facts.Single(f=>f.Row==r);
            Need(fact.MetadataToken==MetadataTokens.GetToken(MetadataTokens.CustomAttributeHandle(r)) &&
                fact.OwnerToken==destination.Token && fact.OwnerCanonicalKey==result.Inventory.Methods.Single(m=>m.MetadataToken==destination.Token).CanonicalKey &&
                fact.ConstructorToken==MetadataTokens.GetToken(physical.Constructor) && fact.ConstructorSignatureHex=="2002010E0E" &&
                fact.AttributeAssembly==selector.Assembly && fact.Disposition==DotNetApiRowDisposition.Unsupported &&
                fact.Reason=="duplicate-method-attribute" && fact.FirstArgument is null && fact.SecondArgument is null,"Both physical rows refused: "+pair.Item1);
        }
        foreach(var fact in facts)
        {
            var ledger=result.Inventory.Rows.Single(x=>x.Table=="CustomAttribute"&&x.Row==fact.Row);
            Need(ledger.MetadataToken==fact.MetadataToken && ledger.OwnerToken==fact.OwnerToken && ledger.Disposition==fact.Disposition && ledger.Reason==fact.Reason,"Duplicate ledger parity.");
            if(pairRows.Contains(fact.Row))continue;
            var prior=baseline.Inventory.MethodAttributeFacts!.Single(f=>f.OwnerToken==fact.OwnerToken);
            int expectedRow=prior.Row>firstRow && prior.Row<lastRow?prior.Row+1:prior.Row;
            Need(fact.Row==expectedRow && fact.OwnerCanonicalKey==prior.OwnerCanonicalKey && fact.ConstructorToken==prior.ConstructorToken &&
                fact.Disposition==prior.Disposition && fact.Reason==prior.Reason && fact.FirstArgument==prior.FirstArgument && fact.SecondArgument==prior.SecondArgument,"Unrelated selected fact preserved.");
        }
        var replay=DotNetAssemblyMetadataReader.ReadApiAccounting(duplicateBytes,policy,selector,CancellationToken.None) as DotNetApiAccountingOutcome.Success ?? throw new InvalidDataException("Duplicate replay refused.");
        Need(facts.SequenceEqual(replay.Inventory.MethodAttributeFacts!),"Duplicate deterministic replay.");
    }
}
Console.WriteLine("MATH-RS1037-DUPLICATES|variants=2|rows=2|policies=2|PASS");

// Isolated non-method owners. Re-sort physical rows by the coded parent index,
// preserving the constructor and value handles and all unrelated row bytes.
var sourceMethodHandle=MetadataTokens.MethodDefinitionHandle(target.Token&0x00ffffff);
var parameterHandle=md.GetMethodDefinition(sourceMethodHandle).GetParameters().First(h=>md.GetParameter(h).SequenceNumber>0);
var owners=new (EntityHandle Handle,int Tag)[]{
    (MetadataTokens.TypeDefinitionHandle(target.TypeToken&0x00ffffff),3),
    (parameterHandle,4)
};
foreach(var owner in owners)
{
    var ownerToken=MetadataTokens.GetToken(owner.Handle);
    int codedParent=checked(((ownerToken&0x00ffffff)<<5)|owner.Tag);
    Need(codedParent<=ushort.MaxValue,"Bounded owner index.");
    var physicalRows=Enumerable.Range(0,md.GetTableRowCount(TableIndex.CustomAttribute))
        .Select(i=>bytes.AsSpan(attributeTableOffset+i*attributeRowSize,attributeRowSize).ToArray()).ToArray();
    var donorRow=physicalRows[target.AttributeRow!.Value-1];
    Need(System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(donorRow)==((target.Token&0x00ffffff)<<5),"Original method parent.");
    System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(donorRow,checked((ushort)codedParent));
    var reordered=physicalRows.OrderBy(r=>System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(r)).ToArray();
    var ownerBytes=(byte[])bytes.Clone();
    for(int i=0;i<reordered.Length;i++)reordered[i].CopyTo(ownerBytes,attributeTableOffset+i*attributeRowSize);
    using var ownerPe=new PEReader(new MemoryStream(ownerBytes,writable:false));
    var ownerMd=ownerPe.GetMetadataReader();
    var selected=ownerMd.CustomAttributes.Where(h=>{
        var a=ownerMd.GetCustomAttribute(h);
        return a.Parent==owner.Handle && IsCommon(a);
    }).Single();
    var rowNumber=MetadataTokens.GetRowNumber(selected);
    var physical=ownerMd.GetCustomAttribute(selected);
    Need(ownerMd.GetTableRowCount(TableIndex.CustomAttribute)==physicalRows.Length &&
        MetadataTokens.GetToken(physical.Constructor)==target.ConstructorToken &&
        ownerMd.GetBlobBytes(physical.Value).SequenceEqual(originalBlob) &&
        !ownerMd.GetMethodDefinition(sourceMethodHandle).GetCustomAttributes().Any(h=>IsCommon(ownerMd.GetCustomAttribute(h))),"Independent unsupported owner witness.");
    foreach(var visibility in new[]{DotNetApiVisibility.PublicOnly,DotNetApiVisibility.PublicAndProtected})
    {
        var policy=DotNetApiAccountingPolicy.Default with {Visibility=visibility};
        var baseline=DotNetAssemblyMetadataReader.ReadApiAccounting(bytes,policy,selector,CancellationToken.None) as DotNetApiAccountingOutcome.Success ?? throw new InvalidDataException("Baseline refused.");
        var result=DotNetAssemblyMetadataReader.ReadApiAccounting(ownerBytes,policy,selector,CancellationToken.None) as DotNetApiAccountingOutcome.Success ?? throw new InvalidDataException("Owner accounting refused.");
        var facts=result.Inventory.MethodAttributeFacts!;
        Need(facts.Count==8 && !result.Inventory.IsComplete && result.Inventory.SourceSha256.Equals(Hash(ownerBytes),StringComparison.OrdinalIgnoreCase) && result.Inventory.Methods.SequenceEqual(baseline.Inventory.Methods),"Owner inventory identity and declaration parity.");
        var fact=facts.Single(f=>f.Row==rowNumber);
        Need(fact.MetadataToken==MetadataTokens.GetToken(selected) && fact.OwnerToken==ownerToken && fact.OwnerCanonicalKey is null &&
            fact.ConstructorToken==MetadataTokens.GetToken(physical.Constructor) && fact.ConstructorSignatureHex=="2002010E0E" &&
            fact.AttributeAssembly==selector.Assembly && fact.Disposition==DotNetApiRowDisposition.Unsupported &&
            fact.Reason=="method-attribute-owner-unsupported" && fact.FirstArgument is null && fact.SecondArgument is null,"Unsupported physical owner.");
        Need(!facts.Any(f=>f.OwnerToken==target.Token),"No stale method fact.");
        foreach(var f in facts)
        {
            var ledger=result.Inventory.Rows.Single(x=>x.Table=="CustomAttribute"&&x.Row==f.Row);
            Need(ledger.MetadataToken==f.MetadataToken && ledger.OwnerToken==f.OwnerToken,"Owner physical ledger identity.");
            if(f.Row==rowNumber)
            {
                if(owner.Handle.Kind==HandleKind.Parameter)
                {
                    // The pinned producer's historical Param projection owns the ledger
                    // before the method projection. MA15 requires retention and no
                    // valid selection, not identical reasons across projections.
                    var legacy=DotNetAssemblyMetadataReader.ReadApiAccounting(ownerBytes,policy,CancellationToken.None) as DotNetApiAccountingOutcome.Success ?? throw new InvalidDataException("Owner legacy accounting refused.");
                    var slot=legacy.Inventory.ParameterSlots.Single(x=>x.MetadataToken==ownerToken);
                    Need(slot.Disposition==DotNetApiRowDisposition.Included,"Public parameter owner admitted by historical policy.");
                    var parameterFact=result.Inventory.ParameterAttributeFacts.Single(x=>x.Row==rowNumber);
                    var historicalFact=legacy.Inventory.ParameterAttributeFacts.Single(x=>x.Row==rowNumber);
                    var historicalRow=legacy.Inventory.Rows.Single(x=>x.Table=="CustomAttribute"&&x.Row==rowNumber);
                    Need(parameterFact==historicalFact && parameterFact.MetadataToken==f.MetadataToken && parameterFact.OwnerToken==ownerToken &&
                        parameterFact.OwnerCanonicalKey==slot.CanonicalKey && parameterFact.ConstructorToken==f.ConstructorToken &&
                        parameterFact.AttributeNamespace==selector.Namespace && parameterFact.AttributeName==selector.Name &&
                        parameterFact.Disposition==DotNetApiRowDisposition.Excluded && parameterFact.Reason=="attribute-not-in-v1-policy" &&
                        parameterFact.ValueKind is null && parameterFact.ValueText is null && parameterFact.ValueHex is null,
                        "Historical parameter fact retained without interpretation.");
                    Need(ledger==historicalRow && ledger.Disposition==DotNetApiRowDisposition.Excluded && ledger.Reason=="attribute-not-in-v1-policy" &&
                        f.Disposition==DotNetApiRowDisposition.Unsupported && f.Reason=="method-attribute-owner-unsupported",
                        "Explicit historical Param ledger precedence; no valid selection in either projection.");
                    Console.WriteLine("MATH-RS1038-PARAM-LEDGER|visibility="+visibility+"|physicalRow="+rowNumber+"|typed=Unsupported|ledger=Excluded|legacyParity=true|selection=false|PASS");
                }
                else
                    Need(ledger.Disposition==f.Disposition && ledger.Reason==f.Reason,"TypeDef owner ledger parity.");
                continue;
            }
            Need(ledger.Disposition==f.Disposition && ledger.Reason==f.Reason,"Unrelated method ledger parity.");
            var prior=baseline.Inventory.MethodAttributeFacts!.Single(p=>p.OwnerToken==f.OwnerToken);
            Need((f with {Row=prior.Row,MetadataToken=prior.MetadataToken})==prior,"Unrelated fact preserved.");
        }
        var replay=DotNetAssemblyMetadataReader.ReadApiAccounting(ownerBytes,policy,selector,CancellationToken.None) as DotNetApiAccountingOutcome.Success ?? throw new InvalidDataException("Owner replay refused.");
        Need(facts.SequenceEqual(replay.Inventory.MethodAttributeFacts!) && result.Inventory.Rows.SequenceEqual(replay.Inventory.Rows) && result.Inventory.ParameterAttributeFacts.SequenceEqual(replay.Inventory.ParameterAttributeFacts),"Owner deterministic replay.");
    }
}
Console.WriteLine("MATH-RS1038-OWNERS|variants=2|policies=2|PASS");
// Resource refusals on the unmodified binary; each changes exactly one limit.
foreach(var visibility in new[]{DotNetApiVisibility.PublicOnly,DotNetApiVisibility.PublicAndProtected})
{
    var policy=DotNetApiAccountingPolicy.Default with {Visibility=visibility};
    var baseline=DotNetAssemblyMetadataReader.ReadApiAccounting(bytes,policy,selector,CancellationToken.None) as DotNetApiAccountingOutcome.Success ?? throw new InvalidDataException("Budget baseline refused.");
    var boundary=DotNetAssemblyMetadataReader.ReadApiAccounting(bytes,policy with {MaximumSourceBytes=bytes.Length},selector,CancellationToken.None) as DotNetApiAccountingOutcome.Success ?? throw new InvalidDataException("Exact source boundary refused.");
    Need(boundary.Inventory.SourceBytes==bytes.Length && boundary.Inventory.MethodAttributeFacts!.SequenceEqual(baseline.Inventory.MethodAttributeFacts!),"Exact source admission.");
    var cases=new (DotNetApiAccountingLimits Limits,DotNetApiAccountingFailureKind Kind)[]{
        (policy with {MaximumSourceBytes=bytes.Length-1},DotNetApiAccountingFailureKind.SourceLimitExceeded),
        (policy with {MaximumRows=1},DotNetApiAccountingFailureKind.RowLimitExceeded),
        (policy with {MaximumWorkUnits=1},DotNetApiAccountingFailureKind.WorkLimitExceeded),
        (policy with {MaximumSemanticBlobBytes=originalBlob.Length-1},DotNetApiAccountingFailureKind.BlobLimitExceeded),
        (policy with {MaximumOutputBytes=1},DotNetApiAccountingFailureKind.OutputLimitExceeded),
        (policy with {MaximumRows=0},DotNetApiAccountingFailureKind.InvalidLimits)
    };
    foreach(var item in cases)
    {
        var failure=DotNetAssemblyMetadataReader.ReadApiAccounting(bytes,item.Limits,selector,CancellationToken.None);
        Need(failure is DotNetApiAccountingOutcome.Failure rejected && rejected.Kind==item.Kind,"Typed nonpartial resource refusal: "+item.Kind);
    }
    var replay=DotNetAssemblyMetadataReader.ReadApiAccounting(bytes,policy,selector,CancellationToken.None) as DotNetApiAccountingOutcome.Success ?? throw new InvalidDataException("Budget replay refused.");
    Need(replay.Inventory.MethodAttributeFacts!.SequenceEqual(baseline.Inventory.MethodAttributeFacts!),"Resource refusals preserve baseline.");
}
Console.WriteLine("MATH-RS1038-LIMITS|refusals=6|boundary=1|policies=2|PASS");

Need(AppDomain.CurrentDomain.GetAssemblies().All(a=>a.GetName().Name is not ("consumer" or "dw.discovery")),
    "The accounting process must not load the inspected fixture or its Discovery dependency.");
Console.WriteLine("MATH-RS1032-SEMANTIC|methods=8|attributes=5|policies=2|legacyParity=true|fixtureLoaded=false|PASS");

// MA20: a separately compiled external attribute has an observable constructor.
// Only the independent positive-control child is permitted to instantiate it.
{
    var sentinel = args[2];
    Need(Path.IsPathFullyQualified(sentinel) && !File.Exists(sentinel), "Negative sentinel must be absent.");
    var observedBytes = File.ReadAllBytes(args[1]);
    var observedHash = Hash(observedBytes);
    using var observedPe = new PEReader(new MemoryStream(observedBytes, writable:false));
    var observedMd = observedPe.GetMetadataReader();
    Need(observedMd.IsAssembly && observedMd.GetString(observedMd.GetAssemblyDefinition().Name) == "rs1040.target",
        "Exact synthetic target identity.");
    var targetType = observedMd.TypeDefinitions.Single(h=>observedMd.GetString(observedMd.GetTypeDefinition(h).Name)=="ObservableTarget");
    var targetMethod = observedMd.GetTypeDefinition(targetType).GetMethods().Single(h=>observedMd.GetString(observedMd.GetMethodDefinition(h).Name)=="Read");
    var definition = observedMd.GetMethodDefinition(targetMethod);
    Need((definition.Attributes & MethodAttributes.MemberAccessMask)==MethodAttributes.Public &&
        definition.Attributes.HasFlag(MethodAttributes.Static) &&
        Convert.ToHexString(observedMd.GetBlobBytes(definition.Signature))=="00010808","Exact public method signature.");
    var attributeHandle = definition.GetCustomAttributes().Single(h=>{
        var row=observedMd.GetCustomAttribute(h);
        if(row.Constructor.Kind!=HandleKind.MemberReference) return false;
        var ctor=observedMd.GetMemberReference((MemberReferenceHandle)row.Constructor);
        if(ctor.Parent.Kind!=HandleKind.TypeReference) return false;
        var type=observedMd.GetTypeReference((TypeReferenceHandle)ctor.Parent);
        return observedMd.GetString(type.Namespace)=="Rs1040" && observedMd.GetString(type.Name)=="ObservableAttribute";
    });
    var attribute = observedMd.GetCustomAttribute(attributeHandle);
    Need(attribute.Parent==targetMethod && attribute.Constructor.Kind==HandleKind.MemberReference,"External attribute row.");
    var member = observedMd.GetMemberReference((MemberReferenceHandle)attribute.Constructor);
    Need(member.Parent.Kind==HandleKind.TypeReference && observedMd.GetString(member.Name)==".ctor" &&
        Convert.ToHexString(observedMd.GetBlobBytes(member.Signature))=="2002010E0E","Exact external constructor.");
    var attributeType = observedMd.GetTypeReference((TypeReferenceHandle)member.Parent);
    Need(observedMd.GetString(attributeType.Namespace)=="Rs1040" && observedMd.GetString(attributeType.Name)=="ObservableAttribute" &&
        attributeType.ResolutionScope.Kind==HandleKind.AssemblyReference,"Exact external attribute identity.");
    var reference = observedMd.GetAssemblyReference((AssemblyReferenceHandle)attributeType.ResolutionScope);
    Need(observedMd.GetString(reference.Name)=="rs1040.attribute" && reference.Version==new Version(1,0,0,0) &&
        reference.PublicKeyOrToken.IsNil && reference.Culture.IsNil,"Exact unsigned external scope.");
    var arguments = observedMd.GetBlobReader(attribute.Value);
    Need(arguments.ReadUInt16()==1 && arguments.ReadSerializedString()=="math.rs1040.observable" &&
        arguments.ReadSerializedString()=="arithmetic" && arguments.ReadUInt16()==0 && arguments.RemainingBytes==0,"Independent physical argument oracle.");
    var observableSelector = new DotNetApiMethodAttributeSelector(new DotNetApiAssemblyScope("rs1040.attribute","1.0.0.0","",null,true),"Rs1040","ObservableAttribute");
    bool IsSynthetic(Assembly a) => a.GetName().Name is "rs1040.target" or "rs1040.attribute";
    Need(!AppDomain.CurrentDomain.GetAssemblies().Any(IsSynthetic),"Synthetic assemblies not loaded before accounting.");
    int observedLoads=0;
    void OnLoad(object? sender, AssemblyLoadEventArgs e)
    {
        if(IsSynthetic(e.LoadedAssembly)) Interlocked.Increment(ref observedLoads);
    }
    var priorSentinel=Environment.GetEnvironmentVariable("MATH_RS1040_SENTINEL");
    Environment.SetEnvironmentVariable("MATH_RS1040_SENTINEL",sentinel);
    AppDomain.CurrentDomain.AssemblyLoad += OnLoad;
    try
    {
        foreach(var visibility in new[]{DotNetApiVisibility.PublicOnly,DotNetApiVisibility.PublicAndProtected})
        {
            var policy=DotNetApiAccountingPolicy.Default with {Visibility=visibility};
            var legacy=DotNetAssemblyMetadataReader.ReadApiAccounting(observedBytes,policy,CancellationToken.None) as DotNetApiAccountingOutcome.Success ?? throw new InvalidDataException("MA20 legacy refused.");
            Need(legacy.Inventory.MethodAttributeFacts is null && !File.Exists(sentinel),"Legacy no constructor invocation.");
            var selected=DotNetAssemblyMetadataReader.ReadApiAccounting(observedBytes,policy,observableSelector,CancellationToken.None) as DotNetApiAccountingOutcome.Success ?? throw new InvalidDataException("MA20 selected refused.");
            var fact=selected.Inventory.MethodAttributeFacts!.Single();
            var owner=selected.Inventory.Methods.Single(x=>x.MetadataToken==MetadataTokens.GetToken(targetMethod));
            var ledger=selected.Inventory.Rows.Single(x=>x.Table=="CustomAttribute"&&x.Row==MetadataTokens.GetRowNumber(attributeHandle));
            Need(selected.Inventory.SourceSha256.Equals(observedHash,StringComparison.OrdinalIgnoreCase) &&
                selected.Inventory.Methods.SequenceEqual(legacy.Inventory.Methods) &&
                fact.MetadataToken==MetadataTokens.GetToken(attributeHandle) && fact.OwnerToken==owner.MetadataToken &&
                fact.OwnerCanonicalKey==owner.CanonicalKey && fact.ConstructorToken==MetadataTokens.GetToken(attribute.Constructor) &&
                fact.ConstructorSignatureHex=="2002010E0E" && fact.AttributeAssembly==observableSelector.Assembly &&
                fact.AttributeNamespace==observableSelector.Namespace && fact.AttributeName==observableSelector.Name &&
                fact.Disposition==DotNetApiRowDisposition.Included && fact.Reason=="declared-method-attribute" &&
                fact.FirstArgument=="math.rs1040.observable" && fact.SecondArgument=="arithmetic" &&
                ledger.MetadataToken==fact.MetadataToken && ledger.OwnerToken==fact.OwnerToken && ledger.Disposition==fact.Disposition &&
                ledger.Reason==fact.Reason,"Exact MA20 selected metadata and physical ledger.");
            Need(!File.Exists(sentinel) && Volatile.Read(ref observedLoads)==0,"No side effect or load after selection.");
            var replay=DotNetAssemblyMetadataReader.ReadApiAccounting(observedBytes,policy,observableSelector,CancellationToken.None) as DotNetApiAccountingOutcome.Success ?? throw new InvalidDataException("MA20 replay refused.");
            Need(replay.Inventory.MethodAttributeFacts!.SequenceEqual(selected.Inventory.MethodAttributeFacts!) &&
                replay.Inventory.Rows.SequenceEqual(selected.Inventory.Rows),"MA20 deterministic replay.");
            Need(!File.Exists(sentinel) && Volatile.Read(ref observedLoads)==0 &&
                !AppDomain.CurrentDomain.GetAssemblies().Any(IsSynthetic),"No constructor invocation or assembly load after replay.");
            Console.WriteLine("MATH-RS1040-MA20|visibility="+visibility+"|facts=1|loads=0|sentinel=false|PASS");
        }
        Need(Hash(File.ReadAllBytes(args[1]))==observedHash,"Synthetic target bytes unchanged.");
    }
    finally
    {
        AppDomain.CurrentDomain.AssemblyLoad -= OnLoad;
        Environment.SetEnvironmentVariable("MATH_RS1040_SENTINEL",priorSentinel);
    }
}
