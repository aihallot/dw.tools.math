using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Zones.Tests;

[TestClass]
public sealed class M14IndependentVersionedZoneDispositionTests
{
    private const string Disposition = "docs/discovery/qualification/m14-versioned-zone-api-disposition-rs857.json";
    private const string Coverage = "docs/planning/evidence/m14-versioned-zone-green-coverage-rs857.json";
    private const string Manifest = "docs/discovery/qualification/m8-discovery-manifest.json";
    private const string Bundle = ".agents/skills/dw-tools-math/references/manifest.json";
    private const string Bindings = "docs/discovery/qualification/m8-selected-clr-bindings.json";
    private const BindingFlags DeclaredPublic = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
    private static readonly Dictionary<string, string> Pins = new(StringComparer.Ordinal)
    {
        ["docs/discovery/qualification/m8-discovery-manifest.json"] = "065d492925b67b327b28f9a8dc22620351b46bfb",
        [".agents/skills/dw-tools-math/references/manifest.json"] = "c4a1b2b55a7f67c644efd314ff76c1ab24a8d717",
        ["docs/discovery/qualification/m8-selected-clr-bindings.json"] = "37d3010858063d3b236f46ca48f5ec84dbe203f7",
        ["docs/discovery/qualification/m14-temporal-api-disposition-rs807.json"] = "739e04868ec1df42263971fac289fcdcff5745c4",
        ["docs/discovery/qualification/m14-temporal-representation-api-disposition-rs831.json"] = "0f42d5afc22b932bc63aa32137f613a23b4c8c43",
        ["docs/planning/evidence/m14-versioned-zone-oracles.json"] = "86d63124837daa00c047680810535877b335b29e",
        ["docs/planning/evidence/m14-versioned-zone-contract-limits-rs837.json"] = "f8fc205c81abd5d5da57366e966bdf0a23a70d56",
        [".aura/workflow/reports/RS851/attempt-001.json"] = "8efdc470c48a354ac0e5ff4ba3d5a7b80947c2f4",
        [".aura/workflow/reports/RS852/attempt-001.json"] = "af8b40c9a88d59df235cc9fcd249d1f4efa3b616",
        [".aura/workflow/reports/RS853/attempt-001.json"] = "f489d848834a5e32e0e8bd0172a6fab4ae0da9b4",
        [".aura/workflow/reports/RS854/attempt-001.json"] = "fb9e9daf9d5efc58aba6a5fa6f3e927d4e7cc1ea",
        [".aura/workflow/reports/RS855/attempt-001.json"] = "b46900419f69569b355e6dc0fabd863646f8d2e0",
        [".aura/workflow/reports/RS856/attempt-001.json"] = "cc2f70a487e1ac5dd0c24c7d3abe256c8dd32d5d",
        ["src/projects/dw.tools.math.temporal.zones/ZoneRulesetIdentity.cs"] = "25c7e5ba923a5539588398ecaafc3c701ab99839",
        ["src/projects/dw.tools.math.temporal.zones/VersionedZoneId.cs"] = "2b86c18bddb86e9e7ea034b618a56e6fbf2361c8",
        ["src/projects/dw.tools.math.temporal.zones/ZonedTemporalValue.cs"] = "cc7b814ad3f304048b139a72745f97023bf55cfd",
        ["src/projects/dw.tools.math.temporal.zones/ZoneLocalResolutionPolicy.cs"] = "2cfe4d4e211ef2cbe7bc6b7c502b714f89d3ce39",
        ["src/projects/dw.tools.math.temporal.zones/ZoneLocalMapping.cs"] = "0026a84e864ddb09766af31540701400eba91788",
        ["src/projects/dw.tools.math.temporal.zones/WindowsZoneMappingIdentity.cs"] = "c9dac45ae1c899bf8af0d3b6670130d4776d4ae2",
        ["src/projects/dw.tools.math.temporal.zones/WindowsZoneMappingResult.cs"] = "ee56b36df42fe0bae10534346f57d1d5c3b396ed",
        ["src/projects/dw.tools.math.temporal.zones/VersionedZoneSource.cs"] = "b3d1039ca001880167d7925dfb524a7cef1a110d",
    };

    [TestMethod]
    public void ActualDeclaredZoneMemberRosterAndReadOnlyDiscoveryAreCompleteWithinBoundedScope()
    {
        var root = FindRepository();
        foreach (var (path, sha) in Pins)
            Assert.AreEqual(sha, Git(root, "rev-parse", "HEAD:" + path).Trim(), path);
        Assert.AreEqual("", Git(root, ["diff", "--exit-code", "HEAD", "--", .. Pins.Keys]).Trim());
        using var disposition = Read(root, Disposition);
        var doc = disposition.RootElement;
        var entries = doc.GetProperty("entries").EnumerateArray().ToArray();
        var assembly = typeof(VersionedZoneSource).Assembly;
        var types = assembly.GetExportedTypes();
        Assert.AreEqual(8, entries.Length);
        CollectionAssert.AreEquivalent(entries.Select(e => Text(e, "type")).ToArray(), types.Select(t => t.FullName!).ToArray());
        foreach (var entry in entries)
        {
            var name = Text(entry, "type");
            var type = types.Single(t => t.FullName == name);
            Assert.AreEqual(Text(entry, "assembly"), assembly.GetName().Name, name);
            Assert.AreEqual("Documented", Text(entry, "exposure"), name);
            Assert.IsFalse(entry.GetProperty("agentCallable").GetBoolean(), name);
            Assert.IsFalse(entry.GetProperty("brokerReady").GetBoolean(), name);
            Assert.AreEqual(Text(entry, "sourceGitBlob"), Git(root, "rev-parse", Text(doc, "sourceResultCommit") + ":" + Text(entry, "source")).Trim());
            var properties = type.GetProperties(DeclaredPublic);
            CollectionAssert.AreEquivalent(Strings(entry, "publicProperties"), properties.Select(p => p.Name).ToArray(), name);
            Assert.IsTrue(properties.All(p => p.GetMethod?.IsPublic == true && p.SetMethod is null), name);
            Assert.AreEqual(entry.GetProperty("publicConstructorCount").GetInt32(), type.GetConstructors(DeclaredPublic).Length, name);
            var methods = type.GetMethods(DeclaredPublic);
            var nonAccessors = methods.Where(m => !m.Name.StartsWith("get_", StringComparison.Ordinal)).ToArray();
            CollectionAssert.AreEquivalent(Strings(entry, "publicMethods"), nonAccessors.Select(m => m.Name).ToArray(), name);
            CollectionAssert.AreEquivalent(Strings(entry, "publicFields"), type.GetFields(DeclaredPublic).Select(f => f.Name).ToArray(), name);
            Assert.AreEqual(properties.Length, methods.Count(m => m.Name.StartsWith("get_", StringComparison.Ordinal)), name);
            Assert.AreEqual(0, type.GetEvents(DeclaredPublic).Length, name);
            Assert.AreEqual(0, type.GetNestedTypes(BindingFlags.Public).Length, name);
            Console.WriteLine($"MATH-RS857-API|type={name}|properties={properties.Length}|methods={nonAccessors.Length}|fields={type.GetFields(DeclaredPublic).Length}|PASS");
        }
        Assert.IsFalse(doc.GetProperty("completeApiAccounting").GetBoolean());
        Assert.IsFalse(doc.GetProperty("publication").GetBoolean());
        Assert.AreEqual(0, doc.GetProperty("addedAgentCallable").GetArrayLength());
        Assert.AreEqual(0, doc.GetProperty("addedBrokerReady").GetArrayLength());
        using var manifest = Read(root, Manifest);
        using var bindings = Read(root, Bindings);
        Assert.IsTrue(JsonNode.DeepEquals(JsonNode.Parse(File.ReadAllText(Path.Combine(root, Manifest))), JsonNode.Parse(File.ReadAllText(Path.Combine(root, Bundle)))));
        string[] ids = ["math.quantity.exact-pipeline.evaluate", "math.replay.try-evaluate", "math.ir.canonical.encode", "math.ir.hash.semantic"];
        var caps = manifest.RootElement.GetProperty("capabilities").EnumerateArray().ToArray();
        var selected = bindings.RootElement.GetProperty("bindings").EnumerateArray().ToArray();
        CollectionAssert.AreEqual(ids, caps.Select(e => Text(e, "capabilityId")).ToArray());
        CollectionAssert.AreEqual(ids, selected.Select(e => Text(e, "capabilityId")).ToArray());
        for (int i = 0; i < ids.Length; i++)
        {
            Assert.AreEqual("AgentCallable", Text(caps[i], "exposure"));
            Assert.AreEqual("AgentCallable", Text(selected[i], "exposure"));
            Assert.IsFalse(selected[i].GetProperty("brokerReady").GetBoolean());
            foreach (var field in new[] { "assembly", "assemblyVersion", "type", "member", "canonicalSignature", "fingerprint" })
                Assert.AreEqual(Text(caps[i].GetProperty("binding"), field), Text(selected[i], field), field);
        }
        Assert.AreEqual(0, manifest.RootElement.GetProperty("brokerCandidateIds").GetArrayLength());
        Assert.AreEqual(0, bindings.RootElement.GetProperty("brokerReadyCount").GetInt32());
        Console.WriteLine("MATH-RS857-DISCOVERY|documented=8|agentCallable=4|brokerReady=0|noAdmission=true|PASS");
    }

    [TestMethod]
    public void FrozenReferencePartitionsAndPackageReceiptsReconcileExactly()
    {
        var root = FindRepository();
        using var ledger = Read(root, Coverage);
        using var original = Read(root, Text(ledger.RootElement, "original"));
        using var supplement = Read(root, Text(ledger.RootElement, "supplemental"));
        var frozen = original.RootElement.GetProperty("rows").EnumerateArray().Concat(supplement.RootElement.GetProperty("rows").EnumerateArray()).Select(e => Text(e, "id")).ToArray();
        var rows = ledger.RootElement.GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(89, frozen.Length);
        Assert.AreEqual(89, frozen.Distinct(StringComparer.Ordinal).Count());
        CollectionAssert.AreEqual(frozen, rows.Select(e => Text(e, "id")).ToArray());
        string[] runs = new string[]{"RS851","RS852","RS853","RS854","RS855","RS856"};
        string[] validations = new string[]{"math-rs851-independent-real-zone-transition-oracles","math-rs852-independent-zone-authority-profile-oracles","math-rs853-independent-synthetic-zone-oracles","math-rs854-actual-zone-environment-parity","math-rs855-isolated-zone-package-consumer","math-rs856-independent-retained-zone-package-recovery"};
        int[] counts = [33, 35, 17, 4];
        for (int i = 0; i < 4; i++)
        {
            var lines = SuccessfulOutput(root, runs[i], validations[i], 0);
            var expected = rows.Where(r => Text(r, "runId") == runs[i]).Select(r => Text(r, "id")).ToArray();
            Assert.AreEqual(counts[i], expected.Length);
            var observed = i == 3
                ? lines.Where(l => l.StartsWith("MATH-RS854-SEMANTIC|id=", StringComparison.Ordinal) && l.EndsWith("|PASS", StringComparison.Ordinal)).Select(l => l.Split('|')[1][3..]).ToArray()
                : lines.Select(l => Regex.Match(l, "^Passed .+ \\(\"([A-Z][0-9]{2})\"")).Where(m => m.Success).Select(m => m.Groups[1].Value).ToArray();
            CollectionAssert.AreEquivalent(expected, observed.Where(expected.Contains).ToArray(), runs[i]);
            Assert.IsTrue(rows.Where(r => Text(r, "runId") == runs[i]).All(r => Text(r, "validationId") == validations[i]));
        }
        var compiler = SuccessfulOutput(root, "RS853", "math-rs853-retained-actual-zone-source-compiler-contracts", 1);
        Assert.IsTrue(compiler.Any(l => l.StartsWith("MATH-RS850-ZONE-SOURCE-COMPILER|positive=20|compileNegatives=34|", StringComparison.Ordinal) && l.EndsWith("|PASS", StringComparison.Ordinal)));
        var candidate = SuccessfulOutput(root, runs[4], validations[4], 0);
        var recovery = SuccessfulOutput(root, runs[5], validations[5], 0);
        Assert.AreEqual(3, candidate.Count(l => l.StartsWith("MATH-RS855-ARCHIVE|", StringComparison.Ordinal) && l.EndsWith("|PASS", StringComparison.Ordinal)));
        Assert.AreEqual(4, recovery.Count(l => l.StartsWith("MATH-RS856-READBACK|", StringComparison.Ordinal) && l.EndsWith("|PASS", StringComparison.Ordinal)));
        Assert.AreEqual(2, recovery.Count(l => l.StartsWith("MATH-RS856-REPLAY|", StringComparison.Ordinal) && l.EndsWith("|PASS", StringComparison.Ordinal)));
        Assert.IsTrue(recovery.Any(l => l.Contains("case=missing-exact-transitive|codes=NU1101|", StringComparison.Ordinal)));
        Assert.IsTrue(recovery.Any(l => l.Contains("case=changed-content-hash|code=NU1403|", StringComparison.Ordinal)));
        Assert.IsTrue(recovery.Any(l => l.StartsWith("MATH-RS856-VERIFY|", StringComparison.Ordinal) && l.EndsWith("|rebuild=false|publication=false|reservation=false|PASS", StringComparison.Ordinal)));
        Console.WriteLine("MATH-RS857-EVIDENCE|references=89|partitions=33,35,17,4|packageReadbacks=4|replays=2|attestationOnly=true|PASS");
    }

    private static string[] SuccessfulOutput(string root, string run, string id, int index)
    {
        using var report = Read(root, ".aura/workflow/reports/" + run + "/attempt-001.json");
        using var proof = Read(root, ".workflow/runs/" + run + "/preparation-proof.json");
        var doc = report.RootElement;
        Assert.AreEqual(run, Text(doc, "runId"));
        Assert.AreEqual("succeeded", Text(doc, "outcome"));
        Assert.AreEqual(1, doc.GetProperty("attempt").GetInt32());
        Assert.AreEqual("0.1.82", Text(doc.GetProperty("executor"), "toolVersion"));
        Assert.AreEqual(0, doc.GetProperty("boundaryViolations").GetArrayLength());
        Assert.IsTrue(doc.GetProperty("priorInvocationFailures").GetProperty("firstPassSucceeded").GetBoolean());
        Assert.IsTrue(proof.RootElement.GetProperty("payloadCompiled").GetBoolean());
        var validation = doc.GetProperty("validations")[index];
        Assert.AreEqual(id, Text(validation, "Id"));
        Assert.AreEqual(0, validation.GetProperty("ExitCode").GetInt32());
        return Text(validation, "StandardOutput").Split('\n').Select(l => l.Trim()).ToArray();
    }
    private static string Text(JsonElement node, string key) => node.GetProperty(key).GetString()!;
    private static string[] Strings(JsonElement node, string key) => node.GetProperty(key).EnumerateArray().Select(e => e.GetString()!).ToArray();
    private static JsonDocument Read(string root, string path) => JsonDocument.Parse(File.ReadAllText(Path.Combine(root, path)));
    private static string FindRepository()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "global.json")) && File.Exists(Path.Combine(directory.FullName, Disposition))) return directory.FullName;
            directory = directory.Parent;
        }
        throw new InvalidOperationException("The bounded zone disposition is required.");
    }
    private static string Git(string root, params string[] args)
    {
        using var process = new Process { StartInfo = new ProcessStartInfo
        {
            FileName = "git", WorkingDirectory = root, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true
        }};
        foreach (var arg in args) process.StartInfo.ArgumentList.Add(arg);
        Assert.IsTrue(process.Start());
        var output = process.StandardOutput.ReadToEndAsync();
        var errors = process.StandardError.ReadToEndAsync();
        if (!process.WaitForExit(30000))
        {
            process.Kill(entireProcessTree: true);
            throw new TimeoutException("Read-only Git inspection timed out.");
        }
        Assert.AreEqual(0, process.ExitCode, errors.GetAwaiter().GetResult());
        return output.GetAwaiter().GetResult();
    }
}
