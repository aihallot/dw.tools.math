using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
using Dw.Tools.NuGet;

if (args.Length != 2 || args[1].Length != 64) throw new ArgumentException("Expected fixture and exact provider DLL SHA-256.");
static void Need(bool condition, string reason)
{
    if (!condition) throw new InvalidDataException("M13 fixture: " + reason);
}
static string Sha(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));
var provider = typeof(DotNetAssemblyMetadataReader).Assembly;
Need(Sha(File.ReadAllBytes(provider.Location)) == args[1], "Loaded provider identity differs.");
var bytes = File.ReadAllBytes(args[0]);
var limits = DotNetAssemblyInspectionPolicy.Default with { IncludePublicMethods = true, IncludePublicMembers = true };
var outcome = DotNetAssemblyMetadataReader.Read(bytes, limits, CancellationToken.None);
Need(outcome is DotNetAssemblyInspectionOutcome.Success, "Fixture refused.");
var result = ((DotNetAssemblyInspectionOutcome.Success)outcome).Assembly;
var methods = result.Methods ?? throw new InvalidDataException("Methods absent.");
var members = result.Members ?? throw new InvalidDataException("Members absent.");
const string ns = "M13Fixture.";
string Key(DotNetAssemblyMethodDeclaration m) =>
    m.DeclaringType + "|" + m.Name + (m.Name == "Overload" ? "|" + string.Join(",", m.ParameterTypes) : "");
string[] expected =
[
    ns+"IProbe|Probe", ns+"IProbe|Explicit",
    ns+"Base|.ctor", ns+"Base|Score", ns+"Base|Inherited",
    ns+"Derived|.ctor", ns+"Derived|Score", ns+"Derived|Probe", ns+"Derived|add_Changed", ns+"Derived|remove_Changed",
    ns+"Derived|get_ReadOnly", ns+"Derived|Overload|Int32", ns+"Derived|Overload|Double", ns+"Derived|Make", ns+"Derived|NullableText",
    ns+"Left|.ctor", ns+"Left+Nested|.ctor", ns+"Left+Nested|Touch",
    ns+"Right|.ctor", ns+"Right+Nested|.ctor", ns+"Right+Nested|Touch",
    ns+"Generic`1|.ctor", ns+"Generic`1|Identity"
];
bool Matches(IEnumerable<string> keys) => keys.OrderBy(x => x, StringComparer.Ordinal)
    .SequenceEqual(expected.OrderBy(x => x, StringComparer.Ordinal), StringComparer.Ordinal);
var keys = methods.Select(Key).ToArray();
Need(expected.Length == 23 && Matches(keys) && methods.Select(x => x.MetadataToken).Distinct().Count() == 23, "Exact public-only fixture method roster.");
Need(!Matches(keys.Skip(1)) && !Matches(keys.Append(keys[0])) &&
    !Matches(keys.Select((key,index) => index == 0 ? key+"-drift" : key)), "Missing/duplicate/drift oracle refusal.");
Need(members.Count == 1 && members[0].Kind == "property" && members[0].DeclaringType == ns+"Derived" &&
    members[0].Name == "ReadOnly" && members[0].CanRead && !members[0].CanWrite, "Exact public field/property roster.");
var repeated = DotNetAssemblyMetadataReader.Read(bytes, limits, CancellationToken.None);
Need(repeated is DotNetAssemblyInspectionOutcome.Success again &&
    JsonSerializer.SerializeToUtf8Bytes(again.Assembly).SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(result)), "Same-byte repeat differs.");
Console.WriteLine("MATH-RS591-ROSTER|methods=23|properties=1|missing=refused|duplicate=refused|drift=refused|repeat=identical|PASS");

using (var pe = new PEReader(new MemoryStream(bytes, writable:false)))
{
    var md = pe.GetMetadataReader();
    Need(md.IsAssembly && result.Name == md.GetString(md.GetAssemblyDefinition().Name) &&
        result.ModuleVersionId == md.GetGuid(md.GetModuleDefinition().Mvid) && result.SourceBytes == bytes.Length,
        "Independent assembly identity.");
    TypeDefinitionHandle Top(string name) => md.TypeDefinitions.Single(h =>
    {
        var t = md.GetTypeDefinition(h);
        return t.GetDeclaringType().IsNil && md.GetString(t.Namespace) == "M13Fixture" && md.GetString(t.Name) == name;
    });
    MethodDefinitionHandle Method(TypeDefinitionHandle type, string name) =>
        md.GetTypeDefinition(type).GetMethods().Single(h => md.GetString(md.GetMethodDefinition(h).Name) == name);
    bool Seen(MethodDefinitionHandle h) => methods.Any(m => m.MetadataToken == MetadataTokens.GetToken(h));
    var derivedHandle = Top("Derived");
    var derived = md.GetTypeDefinition(derivedHandle);
    var baseHandle = Top("Base");
    var ifaceHandle = Top("IProbe");
    Need(derived.BaseType == (EntityHandle)baseHandle &&
        derived.GetInterfaceImplementations().Count == 1 &&
        md.GetInterfaceImplementation(derived.GetInterfaceImplementations().Single()).Interface == (EntityHandle)ifaceHandle,
        "Fixture base and interface metadata.");
    var score = md.GetMethodDefinition(Method(derivedHandle,"Score"));
    Need(score.Attributes.HasFlag(MethodAttributes.Virtual) && !score.Attributes.HasFlag(MethodAttributes.NewSlot) &&
        derived.GetMethodImplementations().Count == 1 &&
        Seen(Method(derivedHandle,"Score")) && Seen(Method(baseHandle,"Inherited")) &&
        !methods.Any(m => m.DeclaringType == ns+"Derived" && m.Name == "Inherited"), "Override and declared ownership.");
    foreach (var h in new[] { Method(baseHandle,"ProtectedScore"), Method(derivedHandle,"ProtectedScore") })
        Need((md.GetMethodDefinition(h).Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.Family && !Seen(h), "Protected exclusion.");
    Need(derived.GetEvents().Count == 1, "Fixture event absent.");
    var ev = md.GetEventDefinition(derived.GetEvents().Single());
    var access = ev.GetAccessors();
    Need(md.GetString(ev.Name) == "Changed" && !access.Adder.IsNil && !access.Remover.IsNil &&
        Seen(access.Adder) && Seen(access.Remover) && !members.Any(m => m.Kind == "event"), "Event/accessor gap.");
    var generic = md.GetTypeDefinition(Top("Generic`1"));
    foreach (var h in new[] { generic.GetGenericParameters().Single(), md.GetMethodDefinition(Method(derivedHandle,"Make")).GetGenericParameters().Single() })
    {
        var p = md.GetGenericParameter(h);
        Need(p.Index == 0 && p.Attributes.HasFlag(GenericParameterAttributes.ReferenceTypeConstraint) &&
            p.Attributes.HasFlag(GenericParameterAttributes.DefaultConstructorConstraint) &&
            p.GetConstraints().Count == 1 &&
            md.GetGenericParameterConstraint(p.GetConstraints().Single()).Type == (EntityHandle)Top("IMarker"),
            "Independent generic parameter constraint.");
    }
    Need(methods.Single(m=>m.DeclaringType==ns+"Derived" && m.Name=="Make").GenericArity==1 &&
        methods.Single(m=>m.DeclaringType==ns+"Generic`1" && m.Name=="Identity").ReturnType=="!0", "Generic position representation.");
    var nested = md.TypeDefinitions.Where(h => md.GetString(md.GetTypeDefinition(h).Name) == "Nested").ToArray();
    Need(nested.Length==2 && nested.Select(h=>md.GetTypeDefinition(h).GetDeclaringType()).ToHashSet().SetEquals([Top("Left"),Top("Right")]),
        "Distinct nested owners in fixture.");
    var projected = result.Types.Where(t=>t.Name=="Nested" && t.Visibility=="NestedPublic").ToArray();
    Need(projected.Length==2 && projected.Distinct().Count()==1, "Type projection cannot distinguish nested owner.");
}
// Inspect only the provider's own declared output shape, never load the fixture.
// These are contract observations, not a second general-purpose metadata decoder.
bool NoProperties(Type t, params string[] names) => names.All(n=>t.GetProperty(n) is null);
Need(NoProperties(typeof(DotNetAssemblyTypeDeclaration),"DeclaringType","BaseType","Interfaces","GenericParameters","GenericConstraints") &&
    NoProperties(typeof(DotNetAssemblyMethodDeclaration),"GenericParameters","GenericConstraints","IsVirtual","IsOverride","Overrides","Visibility") &&
    NoProperties(typeof(DotNetAssemblyMemberDeclaration),"EventAccessors","Adder","Remover"), "Provider contract changed; review the gaps.");
Console.WriteLine("MATH-RS591-GAPS|event=absent|accessors=2|constraints=absent|protected=excluded|nestedTypeIdentity=ambiguous|baseInterfaceOverride=absent|forwarders=not-tested|PASS");

bool Refuses(ReadOnlyMemory<byte> data, DotNetAssemblyInspectionLimits policy, DotNetAssemblyInspectionFailureKind kind) =>
    DotNetAssemblyMetadataReader.Read(data,policy,CancellationToken.None) is DotNetAssemblyInspectionOutcome.Failure f && f.Kind==kind;
Need(Refuses(new byte[]{1,2,3,4},limits,DotNetAssemblyInspectionFailureKind.InvalidDocument) &&
    Refuses(bytes,limits with { MaximumSourceBytes=1 },DotNetAssemblyInspectionFailureKind.SourceLimitExceeded) &&
    Refuses(bytes,limits with { MaximumMethodDefinitions=1 },DotNetAssemblyInspectionFailureKind.DeclarationLimitExceeded) &&
    Refuses(bytes,limits with { MaximumOutputBytes=1 },DotNetAssemblyInspectionFailureKind.OutputLimitExceeded), "Bounded refusals.");
var cancelled=false;
try { _=DotNetAssemblyMetadataReader.Read(bytes,limits,new CancellationToken(canceled:true)); }
catch(OperationCanceledException) { cancelled=true; }
Need(cancelled,"Cancellation.");
Console.WriteLine("MATH-RS591-REFUSALS|malformed=PASS|sourceBudget=PASS|methodBudget=PASS|outputBudget=PASS|cancellation=PASS");
Console.WriteLine("MATH-RS591-FIXTURE|dllSha256="+args[1]+"|fixtureSha256="+Sha(bytes)+"|inspectedAssemblyLoaded=false|PASS");
