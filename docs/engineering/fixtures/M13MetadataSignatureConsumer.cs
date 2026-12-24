using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using Dw.Tools.NuGet;

if (args.Length != 3 || args[1].Length != 64) throw new ArgumentException("Expected fixture, exact provider DLL SHA-256 and forward target.");
static void Need(bool condition, string reason)
{
    if (!condition) throw new InvalidDataException("M13 signatures: " + reason);
}
static string Sha(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));
var provider = typeof(DotNetAssemblyMetadataReader).Assembly;
Need(Sha(File.ReadAllBytes(provider.Location)) == args[1], "Loaded provider identity differs.");
var bytes = File.ReadAllBytes(args[0]);
var targetBytes = File.ReadAllBytes(args[2]);
var limits = DotNetAssemblyInspectionPolicy.Default with { IncludePublicMethods = true, IncludePublicMembers = true };
var outcome = DotNetAssemblyMetadataReader.Read(bytes, limits, CancellationToken.None);
Need(outcome is DotNetAssemblyInspectionOutcome.Success, "Fixture refused.");
var result = ((DotNetAssemblyInspectionOutcome.Success)outcome).Assembly;
var methods = result.Methods ?? throw new InvalidDataException("Methods absent.");
const string surface = "M13Signatures.Surface";
var selected = methods.Where(m=>m.DeclaringType==surface).ToArray();
string[] names = ["Required","Optional","NonNullText","NullableText","Vector","Matrix","ByRef","SetOut","Identity","Boxed"];
Need(selected.Length==names.Length && selected.Select(m=>m.Name).ToHashSet(StringComparer.Ordinal).SetEquals(names) &&
    selected.Select(m=>m.MetadataToken).Distinct().Count()==names.Length, "Exact surface roster.");
Need(methods.Count==names.Length+1 && methods.Any(m=>m.DeclaringType=="M13Signatures.Box`1" && m.Name==".ctor"), "Only surface and box constructor expected.");
DotNetAssemblyMethodDeclaration Row(string name) => selected.Single(m=>m.Name==name);
void Signature(string name,string returnType,string parameter)
{
    var row=Row(name);
    Need(row.IsStatic && row.ReturnType==returnType && row.ParameterTypes.SequenceEqual([parameter],StringComparer.Ordinal), "Signature "+name);
}
Signature("Required","Int32","Int32");
Signature("Optional","Int32","Int32");
Signature("NonNullText","String","String");
Signature("NullableText","String","String");
Signature("Vector","Int32[]","Int32[]");
var matrix=Row("Matrix");
Need(matrix.ReturnType.StartsWith("Int32[rank=2;",StringComparison.Ordinal) &&
    matrix.ParameterTypes.SequenceEqual([matrix.ReturnType],StringComparer.Ordinal),"Matrix rank.");
Signature("ByRef","Int32&","Int32&");
Signature("SetOut","Void","Int32&");
Signature("Identity","!!0","!!0");
Need(Row("Identity").GenericArity==1,"Method generic arity.");
Signature("Boxed","M13Signatures.Box`1<Int32>","M13Signatures.Box`1<Int32>");
using var pe=new PEReader(new MemoryStream(bytes,writable:false));
var md=pe.GetMetadataReader();
Need(md.IsAssembly && result.Name==md.GetString(md.GetAssemblyDefinition().Name) &&
    result.ModuleVersionId==md.GetGuid(md.GetModuleDefinition().Mvid) && result.SourceBytes==bytes.Length,"Fixture identity.");
var surfaceHandle=md.TypeDefinitions.Single(h=>md.GetString(md.GetTypeDefinition(h).Name)=="Surface" &&
    md.GetString(md.GetTypeDefinition(h).Namespace)=="M13Signatures");
var surfaceType=md.GetTypeDefinition(surfaceHandle);
MethodDefinitionHandle Method(string name)=>surfaceType.GetMethods().Single(h=>md.GetString(md.GetMethodDefinition(h).Name)==name);
foreach(var name in names)
{
    var handle=Method(name);
    var method=md.GetMethodDefinition(handle);
    var row=Row(name);
    Need(row.MetadataToken==MetadataTokens.GetToken(handle) && row.SignatureHex==Convert.ToHexString(md.GetBlobBytes(method.Signature)),"Raw signature identity "+name);
}
Console.WriteLine("MATH-RS592-SIGNATURES|methods=10|rawSignatureParity=true|generic=true|vector=true|matrix=true|byref=true|PASS");

ParameterHandle Parameter(string name,int sequence)=>md.GetMethodDefinition(Method(name)).GetParameters()
    .SingleOrDefault(h=>md.GetParameter(h).SequenceNumber==sequence);
var required=md.GetParameter(Parameter("Required",1));
var optional=md.GetParameter(Parameter("Optional",1));
Need(!required.Attributes.HasFlag(ParameterAttributes.Optional) && required.GetDefaultValue().IsNil &&
    optional.Attributes.HasFlag(ParameterAttributes.Optional) && optional.Attributes.HasFlag(ParameterAttributes.HasDefault) &&
    !optional.GetDefaultValue().IsNil,"Independent optional flags.");
var constant=md.GetConstant(optional.GetDefaultValue());
var constantBlob=md.GetBlobReader(constant.Value);
Need(constant.TypeCode==ConstantTypeCode.Int32 && constantBlob.ReadInt32()==42 && constantBlob.RemainingBytes==0,"Independent optional default.");
Need(Row("Required").SignatureHex==Row("Optional").SignatureHex,"Same signature does not encode optional default.");
var byref=md.GetParameter(Parameter("ByRef",1));
var outParameter=md.GetParameter(Parameter("SetOut",1));
Need(!byref.Attributes.HasFlag(ParameterAttributes.Out) && outParameter.Attributes.HasFlag(ParameterAttributes.Out),"Independent ref/out flags.");

string AttributeName(CustomAttribute attribute)
{
    EntityHandle owner=attribute.Constructor.Kind switch
    {
        HandleKind.MemberReference=>md.GetMemberReference((MemberReferenceHandle)attribute.Constructor).Parent,
        HandleKind.MethodDefinition=>md.GetMethodDefinition((MethodDefinitionHandle)attribute.Constructor).GetDeclaringType(),
        _=>default
    };
    return owner.Kind switch
    {
        HandleKind.TypeReference=>Name(md.GetTypeReference((TypeReferenceHandle)owner).Namespace,md.GetTypeReference((TypeReferenceHandle)owner).Name),
        HandleKind.TypeDefinition=>Name(md.GetTypeDefinition((TypeDefinitionHandle)owner).Namespace,md.GetTypeDefinition((TypeDefinitionHandle)owner).Name),
        _=>string.Empty
    };
}
string Name(StringHandle ns,StringHandle name)=>md.GetString(ns)+"."+md.GetString(name);
byte? NullableFlag(CustomAttributeHandleCollection attributes,string kind)
{
    byte? flag=null;
    foreach(var handle in attributes)
    {
        var attr=md.GetCustomAttribute(handle);
        if(AttributeName(attr)!="System.Runtime.CompilerServices."+kind)continue;
        Need(flag is null,"Duplicate nullable attribute.");
        var blob=md.GetBlobReader(attr.Value);
        Need(blob.ReadUInt16()==1,"Nullable attribute prolog.");
        if(blob.RemainingBytes==7)
            Need(blob.ReadInt32()==1,"Only scalar nullable vector admitted.");
        Need(blob.RemainingBytes==3,"Nullable attribute shape.");
        flag=blob.ReadByte();
        Need(blob.ReadUInt16()==0 && blob.RemainingBytes==0,"Nullable attribute named arguments.");
    }
    return flag;
}
byte EffectiveNullable(string method,int sequence)
{
    var handle=Parameter(method,sequence);
    var direct=handle.IsNil ? null : NullableFlag(md.GetParameter(handle).GetCustomAttributes(),"NullableAttribute");
    return direct ?? NullableFlag(md.GetMethodDefinition(Method(method)).GetCustomAttributes(),"NullableContextAttribute")
        ?? NullableFlag(surfaceType.GetCustomAttributes(),"NullableContextAttribute") ?? 0;
}
Need(EffectiveNullable("NonNullText",0)==1 && EffectiveNullable("NonNullText",1)==1 &&
    EffectiveNullable("NullableText",0)==2 && EffectiveNullable("NullableText",1)==2 &&
    Row("NonNullText").SignatureHex==Row("NullableText").SignatureHex,"Independent nullable annotations are not raw signatures.");
// Reflection is restricted to the provider's own declared DTO contract, not the inspected assemblies.
var methodType=typeof(DotNetAssemblyMethodDeclaration);
Need(new[]{"Parameters","ParameterAttributes","ParameterDefaults","OptionalParameters","ReturnNullability","Nullability","NullableAnnotations","ParameterDirections"}
    .All(name=>methodType.GetProperty(name) is null),"Provider semantic output contract changed.");
Console.WriteLine("MATH-RS592-SEMANTIC-GAPS|optionalDefault=absent|nullableAnnotations=absent|outDirection=absent|PASS");

using var targetPe=new PEReader(new MemoryStream(targetBytes,writable:false));
var targetMd=targetPe.GetMetadataReader();
Need(targetMd.IsAssembly,"Forward target is not an assembly.");
var targetIdentity=targetMd.GetAssemblyDefinition();
var targetName=targetMd.GetString(targetIdentity.Name);
Need(targetName=="forwardtarget" && targetMd.TypeDefinitions.Count(h=>targetMd.GetString(targetMd.GetTypeDefinition(h).Namespace)=="M13Forwarded" &&
    targetMd.GetString(targetMd.GetTypeDefinition(h).Name)=="PublicType" &&
    (targetMd.GetTypeDefinition(h).Attributes & TypeAttributes.VisibilityMask)==TypeAttributes.Public)==1,"Exact declared forward target.");
Need(md.ExportedTypes.Count==1,"Expected one exported type.");
var exported=md.GetExportedType(md.ExportedTypes.Single());
const int forwarderFlag=0x00200000;
Need(((int)exported.Attributes & forwarderFlag)!=0 && md.GetString(exported.Namespace)=="M13Forwarded" &&
    md.GetString(exported.Name)=="PublicType" && exported.Implementation.Kind==HandleKind.AssemblyReference,"Independent forwarder row.");
var reference=md.GetAssemblyReference((AssemblyReferenceHandle)exported.Implementation);
Need(md.GetString(reference.Name)==targetName && reference.Version==targetIdentity.Version &&
    md.GetString(reference.Culture)==targetMd.GetString(targetIdentity.Culture),"Forward target reference identity.");
Need(result.References.Count(r=>r.Name==targetName && r.Version==targetIdentity.Version.ToString())==1 &&
    !result.Types.Any(t=>t.Namespace=="M13Forwarded" && t.Name=="PublicType") &&
    typeof(DotNetDeclaredAssembly).GetProperty("ExportedTypes") is null &&
    typeof(DotNetDeclaredAssembly).GetProperty("Forwarders") is null,"Forwarder is not represented by provider.");
Console.WriteLine("MATH-RS592-FORWARDER|exported=1|targetIdentity=match|providerReference=present|providerForwarder=absent|PASS");
Console.WriteLine("MATH-RS592-FIXTURE|dllSha256="+args[1]+"|fixtureSha256="+Sha(bytes)+"|targetSha256="+Sha(targetBytes)+"|inspectedAssembliesLoaded=false|PASS");
