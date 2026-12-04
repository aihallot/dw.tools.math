#:property PublishAot=false
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;

static void Need(bool condition, string message)
{
    if (!condition) throw new InvalidDataException("MATH-RS619: " + message);
}
static JsonNode Read(string path) => JsonNode.Parse(File.ReadAllText(path))!;
static string S(JsonNode node, string key) => node[key]!.GetValue<string>();
static string GitBlob(byte[] bytes)
{
    var prefix = Encoding.ASCII.GetBytes("blob " + bytes.Length.ToString(System.Globalization.CultureInfo.InvariantCulture) + "\0");
    return Convert.ToHexStringLower(SHA1.HashData(prefix.Concat(bytes).ToArray()));
}
static void ContainsAll(string text, params string[] markers)
{
    foreach (var marker in markers) Need(text.Contains(marker, StringComparison.Ordinal), "Missing witness: " + marker);
}
Need(args is ["--check"], "Expected --check.");
var obs = Read("docs/discovery/qualification/m13-common-attribute-authority-rs619.json");
Need((int?)obs["schemaVersion"] == 1 && S(obs,"kind") == "math-common-discovery-attribute-source-observation" && S(obs,"mathBaseline") == "b0b761cc7035901072e0ce77547d7fe25340c23f", "Observation identity.");
var owner = obs["owner"]!;
Need(S(owner,"repository") == "aihallot/dw.tools" && S(owner,"observedCommit") == "9a646f02e58523f669ae6c91745e1b07f8551078" && S(owner,"releaseSourceCheckpoint") == "47055b49cfdfca511f4f4684b239d7118d3821cc", "Owner source pins.");
var sourceRows = obs["sourceObservations"]!.AsArray();
var expected = new (string Path, string Sha)[]
{
    ("dw.discovery/src/dw.discovery/DiscoveryCandidateAttribute.cs", "8fe844c2dca69e2ef2bce86f053bf5b46166245f"),
    ("dw.discovery/src/dw.discovery/DiscoveryCandidateInspector.cs", "0f23486de85fa53c91e8dcdef5e103993524a27d"),
    ("dw.discovery/src/dw.discovery/DiscoverySemanticAssociation.cs", "d9efc9fa2dac16fc9f442942c27908155d513574"),
    ("dw.discovery/docs/nuget-current-release.json", "ccbe4e2d2a0f9c234145abac1ca89f72f962d25f"),
};
Need(sourceRows.Count == expected.Length, "Exact source roster.");
var old = Read("docs/discovery/qualification/m13-discovery-authority-observation-rs586.json")["upstream"]!["neutral"]!["sources"]!.AsArray();
var contents = new string[expected.Length];
for (var i = 0; i < expected.Length; i++)
{
    var row = sourceRows[i]!;
    Need(S(row,"path") == expected[i].Path && S(row,"gitBlobSha") == expected[i].Sha &&
        (i < 3 ? (bool?)row["releaseSourceMatch"] == true : row["releaseSourceMatch"] is null), "Source row identity.");
    var retained = i == 1;
    Need((bool?)row["retainedRs586"] == (retained ? true : (bool?)null), "Retained inspector boundary.");
    var data = retained ? old.Single(x => S(x!,"path") == expected[i].Path)! : row;
    Need(S(data,"gitBlobSha") == expected[i].Sha, "Retained source identity.");
    var bytes = Convert.FromBase64String(S(data,"contentBase64"));
    Need(GitBlob(bytes) == expected[i].Sha, "Git blob bytes: " + expected[i].Path);
    contents[i] = Encoding.UTF8.GetString(bytes);
}
ContainsAll(contents[0], "[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]",
    "public sealed class DiscoveryCandidateAttribute : Attribute", "public DiscoveryCandidateAttribute(string capabilityId, string family)",
    "public string CapabilityId { get; }", "public string Family { get; }", "string MethodName");
ContainsAll(contents[1], "Type providerType", "method.CustomAttributes", "attribute.AttributeType != typeof(DiscoveryCandidateAttribute)",
    "if (matches.Length != 1)", "sidecar-method-unresolved", "annotation-sidecar-conflict", "!method.IsPublic || !method.IsStatic", "method.ContainsGenericParameters");
ContainsAll(contents[2], "public sealed record DiscoverySemanticDeclaration(", "string ObservedSignatureSha256", "string EvidenceReference",
    "public bool IsScientificallyQualified => false;", "public bool IsRuntimeAuthorized => false;", "signature-mismatch",
    "public static class DiscoverySemanticAssociationBuilder");
var ownerRelease = JsonNode.Parse(contents[3])!;
var record = obs["releaseRecord"]!;
Need(S(ownerRelease,"version") == S(record,"version") && S(record,"version") == "20260.20261027.1001" &&
    S(ownerRelease,"discoveryPackage") == "dw.discovery.20260.20261027.1001.nupkg" &&
    S(record,"package") == "dw.discovery" && S(ownerRelease,"sourceCheckpoint") == S(owner,"releaseSourceCheckpoint") &&
    S(ownerRelease,"discoveryPackageSha256") == S(record,"archiveSha256") &&
    S(ownerRelease,"discoveryDllSha256") == S(record,"dllSha256"), "Recorded package identities; no physical verification.");
var report = Read(".aura/workflow/reports/RS618/attempt-001.json");
Need(S(report,"runId") == "RS618" && S(report,"outcome") == "succeeded" && (int?)report["attempt"] == 1 &&
    S(report["executor"]!,"toolVersion") == "0.1.82" && (bool?)report["priorInvocationFailures"]!["firstPassSucceeded"] == true &&
    report["boundaryViolations"]!.AsArray().Count == 0, "Prior outcome.");
var validations = report["validations"]!.AsArray();
Need(validations.Count == 1 && S(validations[0]!,"Id") == "math-rs618-independent-current-registry" &&
    (int?)validations[0]!["ExitCode"] == 0, "RS618 focused receipt.");
ContainsAll(S(validations[0]!,"StandardOutput"), "MATH-RS618-CURRENT-REGISTRY|builds=2|suiteExecutions=6|coreCases=31|originalCases=27|provenanceNegatives=10|sourceAssertions=20|sourceInputs=6|productionInputs=301|publicTypes=0|productionDependency=false|historical=4|gapWitnesses=2332|attributeExtractionQualified=false|fullRegistry=false|runtimeAdmission=false|publication=false|PASS");
var red = Read("docs/discovery/qualification/m13-semantic-registry-red-contract-rs612.json");
Need(red["historical"]!.AsArray().Count == 4 && red["notSelected"]!.AsArray().Count == 7 &&
    red["pending"]!.AsArray().Count == 3, "Retained selection scope.");
var limits = Read("docs/engineering/m13-metadata-green-qualified-rs607.json")["limits"]!;
Need((int?)limits["gapWitnesses"] == 2332 && (int?)limits["brokerReady"] == 0 &&
    (bool?)limits["completeInventory"] == false && (bool?)limits["semanticUseAuthorized"] == false &&
    (bool?)limits["runtimeAdmission"] == false, "Retained C02 limits.");
var canonical = Read("docs/planning/backlog.json");
var c03 = canonical["chunks"]!.AsArray().Single(x => S(x!,"id") == "M13-W01-C03")!;
Need(S(canonical,"plan_version") == "0.1.312" && S(c03,"status") == "in_progress" &&
    S(c03,"deliverables") == "Define explicit opt-in capability IDs, stable taxonomy, types/units/domains, assumptions, precision, effects, budgets, error/cancellation, version/evidence and resource links. Reuse common attributes where qualified.", "Preserve accepted C03 deliverable.");
var statuses = new (string Id, string Status)[]
{
    ("common-opt-in", "candidate-for-exact-package-qualification"),
    ("loaded-type-inspector", "not-admitted-for-math-build-time-extraction"),
    ("neutral-semantic-association", "bounded-source-contract-not-qualified-for-math"),
    ("broader-selection", "pending-explicit-classification"),
};
var dispositions = obs["dispositions"]!.AsArray();
Need(dispositions.Count == statuses.Length, "Disposition count.");
for (var i = 0; i < statuses.Length; i++)
    Need(S(dispositions[i]!,"id") == statuses[i].Id && S(dispositions[i]!,"status") == statuses[i].Status, "Explicit disposition.");
var observedLimits = obs["limits"]!;
Need((bool?)observedLimits["sourceObservationOnly"] == true && (int?)observedLimits["brokerReady"] == 0 &&
    (int?)observedLimits["gapWitnesses"] == 2332 &&
    new[]{"physicalPackageReobserved","commonAttributeExtractionQualified","fullRegistry","semanticUseAuthorized","runtimeAdmission","publication"}.All(x => (bool?)observedLimits[x] == false), "Non-admission.");
Console.WriteLine("MATH-RS619-COMMON-ATTRIBUTE-AUTHORITY|ownerSourceBlobs=4|releaseSourceMatches=3|reusedSnapshot=1|dispositions=4|historical=4|nonselected=7|pending=3|gapWitnesses=2332|physicalPackageReobserved=false|attributeExtractionQualified=false|fullRegistry=false|runtimeAdmission=false|publication=false|PASS");
