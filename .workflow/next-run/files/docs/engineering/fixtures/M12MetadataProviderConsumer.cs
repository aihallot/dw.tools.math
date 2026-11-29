using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Dw.Tools.NuGet;

if (args.Length != 2 || args[1].Length != 64)
    throw new ArgumentException("Expected fixture path and exact provider DLL SHA-256.");

static void Need(bool condition, string reason)
{
    if (!condition) throw new InvalidDataException("M12 metadata consumer: " + reason);
}
static string Sha(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));

var loadedProvider = typeof(DotNetAssemblyMetadataReader).Assembly;
Need(Sha(File.ReadAllBytes(loadedProvider.Location)) == args[1], "Loaded provider DLL identity differs.");
var bytes = File.ReadAllBytes(args[0]);
var limits = DotNetAssemblyInspectionPolicy.Default with
{
    IncludePublicMethods = true,
    IncludePublicMembers = true
};
var inspected = DotNetAssemblyMetadataReader.Read(bytes, limits, CancellationToken.None);
Need(inspected is DotNetAssemblyInspectionOutcome.Success, "Valid fixture refused: " + inspected);
var result = ((DotNetAssemblyInspectionOutcome.Success)inspected).Assembly;
var methods = result.Methods ?? throw new InvalidDataException("Public methods not returned.");
var members = result.Members ?? throw new InvalidDataException("Public members not returned.");
const string surface = "M12Fixture.Surface";
const string parent = "M12Fixture.Parent";
using (var stream = new MemoryStream(bytes, writable: false))
using (var pe = new PEReader(stream))
{
    var md = pe.GetMetadataReader();
    Need(md.IsAssembly && result.Name == md.GetString(md.GetAssemblyDefinition().Name) &&
        result.Version == md.GetAssemblyDefinition().Version.ToString() &&
        result.ModuleVersionId == md.GetGuid(md.GetModuleDefinition().Mvid) &&
        result.SourceBytes == bytes.Length, "Independent assembly identity oracle differs.");
    var surfaceType = md.TypeDefinitions.Select(md.GetTypeDefinition)
        .Single(t => md.GetString(t.Namespace) == "M12Fixture" && md.GetString(t.Name) == "Surface");
    Need(surfaceType.GetEvents().Count == 1, "Independent event fixture missing.");
    var generic = surfaceType.GetMethods().Select(md.GetMethodDefinition)
        .Single(m => md.GetString(m.Name) == "Make");
    var parameter = md.GetGenericParameter(generic.GetGenericParameters().Single());
    Need(parameter.Attributes.HasFlag(System.Reflection.GenericParameterAttributes.ReferenceTypeConstraint) &&
        parameter.Attributes.HasFlag(System.Reflection.GenericParameterAttributes.DefaultConstructorConstraint),
        "Independent generic constraint fixture missing.");
}
var overloads = methods.Where(m => m.DeclaringType == surface && m.Name == "Overload").ToArray();
Need(overloads.Length == 2 &&
    overloads.Select(m => m.SignatureHex).ToHashSet(StringComparer.OrdinalIgnoreCase).SetEquals(["00010808", "00010D0D"]) &&
    overloads.Select(m => m.ParameterTypes.Single()).ToHashSet(StringComparer.Ordinal).SetEquals(["Int32", "Double"]),
    "Overload identities collapsed or signature oracle differs.");
Need(methods.Any(m => m.DeclaringType == surface && m.Name == ".ctor") &&
    methods.Any(m => m.DeclaringType == surface + "+Nested" && m.Name == "Touch") &&
    methods.Any(m => m.DeclaringType == surface && m.Name == "Make" && m.GenericArity == 1 && m.ReturnType == "!!0"),
    "Constructor, nested type or generic arity not represented.");
Need(!methods.Any(m => m.Name is "Hidden" or "Protected" or "Leaked") &&
    !methods.Any(m => m.DeclaringType == surface && m.Name == "Inherited") &&
    methods.Any(m => m.DeclaringType == parent && m.Name == "Inherited"), "Visibility or declaration ownership differs.");
Need(members.Any(m => m.DeclaringType == surface && m.Kind == "field" && m.Name == "Constant" && m.IsReadOnly) &&
    members.Any(m => m.DeclaringType == surface && m.Kind == "property" && m.Name == "Property" && m.CanRead && m.CanWrite),
    "Field/property declarations not represented.");
var eventRecord = members.Any(m => m.DeclaringType == surface && m.Kind == "event" && m.Name == "Changed");
var eventAccessors = methods.Count(m => m.DeclaringType == surface && (m.Name is "add_Changed" or "remove_Changed"));
Need(eventAccessors == 2, "Event accessor declarations absent.");
Need(DotNetAssemblyMetadataReader.Read(new byte[] { 1, 2, 3, 4 }, limits, CancellationToken.None)
    is DotNetAssemblyInspectionOutcome.Failure { Kind: DotNetAssemblyInspectionFailureKind.InvalidDocument },
    "Malformed image was not refused as invalid.");
Need(DotNetAssemblyMetadataReader.Read(bytes, limits with { MaximumSourceBytes = 1 }, CancellationToken.None)
    is DotNetAssemblyInspectionOutcome.Failure { Kind: DotNetAssemblyInspectionFailureKind.SourceLimitExceeded },
    "Source budget refusal missing.");
var cancelled = false;
try { _ = DotNetAssemblyMetadataReader.Read(bytes, limits, new CancellationToken(canceled: true)); }
catch (OperationCanceledException) { cancelled = true; }
Need(cancelled, "Cancellation refusal missing.");
Console.WriteLine("MATH-RS438-PROVIDER-CONTROLS|identity=PASS|overloads=PASS|visibility=PASS|nested=PASS|generics=PASS|fieldsProperties=PASS|malformed=PASS|budget=PASS|cancellation=PASS");
Console.WriteLine("MATH-RS438-PROVIDER-GAPS|eventDeclaration=" + (eventRecord ? "represented" : "not-represented") +
    "|eventAccessors=" + eventAccessors + "|genericConstraints=not-exposed-by-reviewed-contract|protectedMembers=excluded|forwarders=not-tested|completeInventory=false");
Console.WriteLine("MATH-RS438-PROVIDER-BINARY|dllSha256=" + args[1] + "|fixtureSha256=" + Sha(bytes) +
    "|rid=" + RuntimeInformation.RuntimeIdentifier + "|PASS");
