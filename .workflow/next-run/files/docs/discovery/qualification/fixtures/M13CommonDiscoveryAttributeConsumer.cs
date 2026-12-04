using System.Security.Cryptography;
using System.Text;
using Dw.Discovery;

static void Need(bool condition, string message)
{
    if (!condition) throw new InvalidDataException("MATH-RS620: " + message);
}
static void Refuses(DiscoveryMethodInspection result, string reason)
{
    Need(!result.IsValid && !result.IsExecutable && result.Methods.Count == 0 &&
        result.Diagnostics.Any(d => d.Code == reason), "Expected all-or-nothing refusal: " + reason);
}
static void Marker(string id) => Console.WriteLine("MATH-RS620-CASE|id=" + id + "|PASS");

const string expectedDll = "70d38e80963378d8df5ea76fcb59a14e79d0c169c8f5926f4018628370b15064";
var assembly = typeof(DiscoveryCandidateInspector).Assembly;
Need(assembly.GetName().Name == "dw.discovery" && assembly.GetName().Version == new Version(1,0,0,0) &&
    Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(assembly.Location))) == expectedDll,
    "Loaded neutral assembly identity.");
Marker("exact-loaded-binary");

var result = DiscoveryCandidateInspector.Inspect(typeof(Rs620Annotated), "math");
Need(result.IsValid && !result.IsExecutable && result.Diagnostics.Count == 0 &&
    result.Methods.Select(x => x.CapabilityId).SequenceEqual(new[]{"math.rs620.square","math.rs620.sum"}, StringComparer.Ordinal),
    "Two explicit annotations only, sorted; unselected overload and helper omitted.");
Marker("annotation-selection");
var sum = result.Methods.Single(x => x.CapabilityId == "math.rs620.sum");
const string canonical = "consumer|1.0.0.0|Rs620Annotated|Sum|System.Int32(System.Int32,System.Int32)";
Need(sum.Family == "arithmetic" && sum.AssemblyName == "consumer" && sum.AssemblyVersion == "1.0.0.0" &&
    sum.DeclaringType == "Rs620Annotated" && sum.Method == "Sum" && sum.ReturnType == "System.Int32" &&
    sum.Parameters.Select(x => x.Name).SequenceEqual(new[]{"left","right"},StringComparer.Ordinal) &&
    sum.Parameters.All(x => x.ClrType == "System.Int32") &&
    sum.ObservedCanonicalSignature == canonical &&
    sum.ObservedSignatureSha256 == Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(canonical))),
    "Exact annotated overload and neutral fingerprint; not a C02 key.");
Marker("annotated-overload-identity");
var repeated = DiscoveryCandidateInspector.Inspect(typeof(Rs620Annotated), "math");
Need(repeated.IsValid && repeated.Methods.Select(x => (x.CapabilityId,x.ObservedSignatureSha256))
    .SequenceEqual(result.Methods.Select(x => (x.CapabilityId,x.ObservedSignatureSha256))),
    "Repeat determinism.");
Marker("repeat-order");
var equivalent = DiscoveryCandidateInspector.Inspect(typeof(Rs620Annotated), "math",
    [new DiscoverySidecarSelection("math.rs620.square","arithmetic","Square")]);
Need(equivalent.IsValid && equivalent.Methods.Select(x => (x.CapabilityId,x.ObservedSignatureSha256))
    .SequenceEqual(result.Methods.Select(x => (x.CapabilityId,x.ObservedSignatureSha256))),
    "Equivalent unique sidecar deduplicates.");
Marker("equivalent-sidecar");
Refuses(DiscoveryCandidateInspector.Inspect(typeof(Rs620Annotated), "math",
    [new DiscoverySidecarSelection("math.rs620.sum","arithmetic","Sum")]), "sidecar-method-unresolved");
Marker("ambiguous-sidecar");
Refuses(DiscoveryCandidateInspector.Inspect(typeof(Rs620Annotated), "math",
    [new DiscoverySidecarSelection("math.rs620.other","arithmetic","Square")]), "annotation-sidecar-conflict");
Marker("conflicting-sidecar-id");
Refuses(DiscoveryCandidateInspector.Inspect(typeof(Rs620Annotated), "math",
    [new DiscoverySidecarSelection("math.rs620.square","other","Square")]), "annotation-sidecar-conflict");
Marker("conflicting-sidecar-family");
Refuses(DiscoveryCandidateInspector.Inspect(typeof(Rs620Duplicate), "math"), "duplicate-candidate-id");
Marker("duplicate-id");
Refuses(DiscoveryCandidateInspector.Inspect(typeof(Rs620Optional), "math"), "unsupported-signature");
Marker("optional-unsupported");
var unselected = DiscoveryCandidateInspector.Inspect(typeof(Rs620Unselected), "math");
Need(unselected.IsValid && !unselected.IsExecutable && unselected.Methods.Count == 0 && unselected.Diagnostics.Count == 0,
    "Unselected public method is not implicitly admitted.");
Marker("no-opt-in");
Need(result.Methods.All(x => !x.IsAgentCallable && !x.IsBrokerReady && !x.IsRuntimeAuthorized && !x.IsProviderInvoked) &&
    Rs620Annotated.Calls == 0 && Rs620Duplicate.Calls == 0 && Rs620Optional.Calls == 0 && Rs620Unselected.Calls == 0,
    "No method execution or authorization.");
Marker("non-escalation");
Console.WriteLine("MATH-RS620-SYNTHETIC|controls=12|annotated=2|providerInvocations=0|agentCallable=false|brokerReady=false|runtimeAdmission=false|metadataOnlyExtractionQualified=false|PASS");

public static class Rs620Annotated
{
    public static int Calls;
    [DiscoveryCandidate("math.rs620.sum", "arithmetic")]
    public static int Sum(int left, int right) { Calls++; return checked(left + right); }
    public static long Sum(long left, long right) { Calls++; return checked(left + right); }
    [DiscoveryCandidate("math.rs620.square", "arithmetic")]
    public static int Square(int value) { Calls++; return checked(value * value); }
    public static int Helper(int value) { Calls++; return value; }
}
public static class Rs620Duplicate
{
    public static int Calls;
    [DiscoveryCandidate("math.rs620.duplicate", "arithmetic")]
    public static int A(int value) { Calls++; return value; }
    [DiscoveryCandidate("math.rs620.duplicate", "arithmetic")]
    public static int B(int value) { Calls++; return value; }
}
public static class Rs620Optional
{
    public static int Calls;
    [DiscoveryCandidate("math.rs620.optional", "arithmetic")]
    public static int Read(int value = 1) { Calls++; return value; }
}
public static class Rs620Unselected
{
    public static int Calls;
    public static int Helper(int value) { Calls++; return value; }
}
