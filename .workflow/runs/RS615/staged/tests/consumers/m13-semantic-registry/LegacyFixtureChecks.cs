using System.Collections.Immutable;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Dw.Tools.Math.SemanticRegistry;

internal static class LegacyFixtureChecks
{
    private const string Fixture = "docs/discovery/qualification/m13-semantic-registry-red-fixtures-rs611.json";
    private const string Contract = "docs/discovery/qualification/m13-semantic-registry-red-contract-rs612.json";
    private const string Bindings = "docs/discovery/qualification/m8-selected-clr-bindings.json";
    private const string Candidates = "docs/discovery/agent-surface-candidates.json";

    internal static void Run(string root)
    {
        var fixtures = Read(root, Fixture);
        var contract = Read(root, Contract);
        var bindings = Read(root, Bindings);
        var candidates = Read(root, Candidates);
        var authorities = Rows(contract, "historical").Select(h => Authority(h, candidates)).ToImmutableArray();
        var declarations = authorities.Select(a => new DeclarationEvidence(
            a.Historical.Declaration!, a.Historical.CapabilityId)).ToImmutableArray();
        var dispositions = Rows(contract, "notSelected").ToImmutableDictionary(x => S(x, "member"),
            x => ParseDisposition(S(x, "fixtureDisposition")), StringComparer.Ordinal);
        var retained = Rows(contract, "legacyCases");
        var cases = Rows(fixtures, "cases");
        Need(authorities.Length == 4 && dispositions.Count == 7 && cases.Length == 18 && retained.Length == 18,
            "Independent oracle roster.");
        foreach (var path in Rows(fixtures, "missingPaths").Select(x => x.GetValue<string>()))
            Need(!File.Exists(Path.Combine(root, path)) && !Directory.Exists(Path.Combine(root, path)), "Missing reference control.");

        int refused = 0, unresolved = 0, historical = 0;
        foreach (var fixture in cases)
        {
            var id = S(fixture, "id");
            var oracle = retained.Single(x => S(x, "id") == id);
            var expected = S(oracle, "expectedRegistryDisposition");
            Need(expected == S(fixture, "registryExpected"), "Independent oracle drift: " + id);
            var b = bindings.DeepClone().AsObject();
            var c = candidates.DeepClone().AsObject();
            foreach (var edit in Rows(fixture, "edits")) Apply(b, c, edit);
            var result = LegacyDescriptorAdapter.Normalize(root, b, c, authorities, dispositions);
            NoPermission(result);
            if (expected == "refuse")
            {
                Refused(result, S(oracle, "reason"), id);
                refused++;
            }
            else if (expected == "retain-historical-only")
            {
                HistoricalBatch(result, authorities, contract);
                historical++;
            }
            else if (expected == "unresolved")
            {
                HistoricalBatch(result, authorities, contract);
                // The original edits explicitly assert new unit/domain text.
                // Require the affected facts to remain unresolved, not merely
                // any unrelated unresolved category already on the baseline.
                var target = Rows(c, "proposed_agent_callable_seed").Single(x =>
                    x.AsObject().ContainsKey("unit") && x.AsObject().ContainsKey("domain"));
                var row = result.Rows.Single(x => x.CapabilityId == S(target, "capabilityId"));
                Need(row.Facts.Count(f => (f.Name is "unit" or "domain") &&
                    f.State == FactState.Unresolved && f.Value is null) == 2 &&
                    !row.IsCompleteInternalCandidate, "Unqualified unit/domain was promoted.");
                unresolved++;
            }
            else throw new InvalidDataException("Unknown RED expected disposition.");
            Console.WriteLine("MATH-RS615-LEGACY-CASE|id=" + id + "|expected=" + expected +
                "|reason=" + S(oracle, "reason") + "|actual=" + (result.Accepted ? expected : "refuse") + "|PASS");
        }
        Need(refused == 16 && unresolved == 1 && historical == 1, "Exact original fixture result totals.");

        var baseline = LegacyDescriptorAdapter.Normalize(root, bindings, candidates, authorities, dispositions);
        HistoricalBatch(baseline, authorities, contract);
        var reorderedBindings = bindings.DeepClone().AsObject();
        var reorderedCandidates = candidates.DeepClone().AsObject();
        Reverse(reorderedBindings, "bindings");
        foreach (var name in new[] { "proposed_agent_callable_seed", "not_selected", "deferred_agent_operations" })
            Reverse(reorderedCandidates, name);
        var reverse = LegacyDescriptorAdapter.Normalize(root, reorderedBindings, reorderedCandidates,
            authorities.Reverse().ToImmutableArray(), dispositions);
        Need(reverse.Accepted && JsonSerializer.SerializeToUtf8Bytes(reverse.Rows)
            .SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(baseline.Rows)), "Legacy adapter permutation drift.");

        // Test the independent RS612 normalized requests directly against the
        // actual core. The additional overload identity below is synthetic:
        // RS608 supplies the selected current key, not another physical key.
        var additional = Rows(contract, "additionalCases");
        Need(additional.Length == 9, "Additional fixture roster.");
        var selected = authorities.Single(x => x.Historical.CapabilityId == "math.quantity.exact-pipeline.evaluate").Historical;
        var shape = selected.Declaration!;
        var alternateParameters = Strings(additional.Single(x => S(x, "id") == "wrong-overload-parameter-list")["input"]!, "parameterTypes");
        var syntheticOverload = new DeclarationEvidence(shape with
        {
            CanonicalKey = new string('f', 64), ParameterTypes = alternateParameters, LegacyFingerprint = null
        }, null);
        Need(declarations.All(x => x.Shape.CanonicalKey != syntheticOverload.Shape.CanonicalKey), "Synthetic key collision.");
        var overloadFixtureDeclarations = declarations.Add(syntheticOverload);
        var extraRefused = 0; var extraHistorical = 0; var extraUnexposed = 0; var extraUnresolved = 0;
        foreach (var scenario in additional)
        {
            var id = S(scenario, "id");
            var input = scenario["input"]!.AsObject();
            var expected = S(scenario, "expected");
            var reason = S(scenario, "reason");
            DescriptorRequest request;
            var evidence = declarations;
            if (Optional(input, "selection") is "exact-declaration" or "name-only")
            {
                var selection = S(input, "selection");
                Need(S(input, "member") == shape.Member, "Additional overload member drift.");
                if (selection == "name-only")
                {
                    request = selected with { Selection = SelectionMode.NameOnly, Declaration = null };
                    evidence = overloadFixtureDeclarations;
                }
                else request = selected with
                {
                    Declaration = shape with
                    {
                        CanonicalKey = S(input, "canonicalKey"), ParameterTypes = Strings(input, "parameterTypes")
                    }
                };
            }
            else if (input.ContainsKey("disposition"))
            {
                var disposition = ParseDisposition(S(input, "disposition"));
                var capabilityId = Optional(input, "id");
                request = new(capabilityId, null, null, SelectionMode.None, disposition, null,
                    Optional(input, "member") ?? capabilityId ?? throw new InvalidDataException("Missing disposition subject."), [], [], []);
            }
            else if (Optional(input, "selection") == "none")
                request = new(null, null, null, SelectionMode.None, null, null, S(input, "member"), [], [], []);
            else if (input.ContainsKey("resource"))
                request = selected with { Resources = selected.Resources.Add(S(input, "resource")) };
            else if (input.ContainsKey("unit") && input.ContainsKey("domain"))
            {
                Need(new[] { "unit", "domain" }.All(name => S(input[name]!, "state") == "unresolved" &&
                    input[name]!.AsObject().ContainsKey("value") && input[name]!["value"] is null), "Unresolved fixture shape.");
                // Use a test-only explicit candidate, not an upgrade of a real
                // historical ID. Unresolved facts must prevent completeness.
                var synthetic = shape with { CanonicalKey = new string('e', 64), Member = "Synthetic", LegacyFingerprint = null };
                Need(declarations.All(x => x.Shape.CanonicalKey != synthetic.CanonicalKey), "Synthetic key collision.");
                evidence = declarations.Add(new(synthetic, null));
                request = selected with
                {
                    CapabilityId = "math.fixture.unresolved", Disposition = Disposition.ExplicitCandidate,
                    Declaration = synthetic, MemberReference = synthetic.MemberReference,
                    Facts = selected.Facts.Select(f => f.Name is "unit" or "domain"
                        ? new SemanticFact(f.Name, FactState.Unresolved, null, "independent fixture") : f).ToImmutableArray()
                };
            }
            else throw new InvalidDataException("Unsupported additional input shape: " + id);

            var result = RegistryNormalizer.Normalize(root, evidence, [request]);
            NoPermission(result);
            if (expected == "refuse") { Refused(result, reason, id); extraRefused++; }
            else
            {
                Need(result.Accepted && result.Rows.Length == 1, "Additional result: " + id);
                var row = result.Rows[0];
                if (expected == "historical-only")
                {
                    Need(row.Status == RowStatus.HistoricalOnly && row.Declaration?.CanonicalKey == S(input, "canonicalKey") &&
                        row.Reason == "historical-only" && reason == "exact-historical-declaration", id);
                    extraHistorical++;
                }
                else if (expected == "retain-unexposed")
                {
                    Need(row.Status == RowStatus.RetainedUnexposed && row.Reason == reason && row.Declaration is null, id);
                    extraUnexposed++;
                }
                else if (expected == "unresolved")
                {
                    Need(row.Status == RowStatus.UnresolvedCandidate && row.Reason == reason &&
                        row.Facts.Count(f => (f.Name is "unit" or "domain") && f.State == FactState.Unresolved && f.Value is null) == 2 &&
                        !row.IsCompleteInternalCandidate, id);
                    extraUnresolved++;
                }
                else throw new InvalidDataException("Unknown additional oracle.");
            }
            Console.WriteLine("MATH-RS615-ADDITIONAL-CASE|id=" + id + "|expected=" + expected +
                "|reason=" + reason + "|actual=" + (result.Accepted ? expected : "refuse") + "|PASS");
        }
        Need(extraRefused == 3 && extraHistorical == 1 && extraUnexposed == 4 && extraUnresolved == 1,
            "Exact additional result totals.");
        Console.WriteLine("MATH-RS615-ADAPTER|legacyCases=18|additionalCases=9|legacyRefused=16|legacyHistorical=1|legacyUnresolved=1|additionalRefused=3|historicalRows=4|documentedOrExcluded=7|pending=3|ordering=deterministic|syntheticOverload=true|runtimeAdmission=false|publication=false|PASS");
    }

    private static LegacyDescriptorAuthority Authority(JsonNode h, JsonObject candidates)
    {
        var id = S(h, "id");
        var c = Rows(candidates, "proposed_agent_callable_seed").Single(x => S(x, "capabilityId") == id);
        var d = new DeclarationShape(S(h, "canonicalKey"), S(h, "assembly"), S(h, "type"), S(h, "member"),
            Strings(h, "parameterTypes"), S(h, "resultType"), S(h, "legacyFingerprint"));
        var f = h["semanticFacts"]!;
        var assertions = Rows(f, "assertions");
        SemanticFact FromAssertion(string name, string source)
        {
            var entry = assertions.SingleOrDefault(x => S(x, "name") == source && S(x, "state") == "known");
            return entry is null ? new(name, FactState.Unresolved, null, "independent fact not established")
                : new(name, FactState.Known, S(entry, "value"), null);
        }
        ImmutableArray<SemanticFact> facts =
        [
            new("model", FactState.Known, S(f, "model"), null),
            new("unit", FactState.Known, S(f, "unit"), null),
            new("domain", FactState.Known, S(f, "domain"), null),
            FromAssertion("assumptions", "assumptions"),
            FromAssertion("precision", "numeric-representation"),
            FromAssertion("effects", "effects"),
            FromAssertion("budget", "budget"),
            FromAssertion("cancellation", assertions.Any(x => S(x, "name") == "cancellation") ? "cancellation" : "failure-cancellation"),
            FromAssertion("failure", "failure-cancellation")
        ];
        return new(new(id, S(c, "family"), S(h, "contractVersion"), SelectionMode.ExactDeclaration,
            Disposition.HistoricalOnly, d, d.MemberReference, facts, Strings(h, "evidence"), [S(h, "example")]),
            S(h, "canonicalSignature"), S(h, "source"), S(c, "precision"), S(c, "limits"), S(c, "evidence"));
    }

    private static void HistoricalBatch(RegistryResult result, ImmutableArray<LegacyDescriptorAuthority> authorities, JsonObject contract)
    {
        Need(result.Accepted && result.Rows.Length == 14, "Historical and nonselected batch.");
        NoPermission(result);
        foreach (var a in authorities)
        {
            var h = a.Historical;
            var row = result.Rows.Single(x => x.CapabilityId == h.CapabilityId);
            Need(row.Status == RowStatus.HistoricalOnly && !row.IsCompleteInternalCandidate &&
                row.Declaration is { } d && h.Declaration is { } original &&
                d.CanonicalKey == original.CanonicalKey && d.LegacyFingerprint == original.LegacyFingerprint &&
                d.ParameterTypes.SequenceEqual(original.ParameterTypes, StringComparer.Ordinal), "Historical identity drift.");
        }
        foreach (var n in Rows(contract, "notSelected"))
        {
            var row = result.Rows.Single(x => x.MemberReference == S(n, "member"));
            Need(row.Status == RowStatus.RetainedUnexposed && row.Reason == S(n, "fixtureDisposition") &&
                row.CapabilityId is null && row.Declaration is null, "Nonselected disposition drift.");
        }
        foreach (var n in Rows(contract, "pending"))
        {
            var row = result.Rows.Single(x => x.CapabilityId == S(n, "id"));
            Need(row.Status == RowStatus.RetainedUnexposed && row.Reason == "pending" && row.Declaration is null, "Pending disposition drift.");
        }
    }

    private static void NoPermission(RegistryResult result) =>
        Need(!result.SemanticUseAuthorized && !result.RuntimeAdmission &&
            result.Rows.All(x => !x.IsExposed && !x.IsRuntimeAuthorized && !x.IsBrokerReady), "Permission boundary.");

    private static void Refused(RegistryResult result, string reason, string id) =>
        Need(!result.Accepted && result.Rows.Length == 0 && result.Diagnostic?.Code == reason,
            id + " expected " + reason + " observed " + result.Diagnostic?.Code);

    private static Disposition ParseDisposition(string text) => text switch
    {
        "documented-only" => Disposition.DocumentedOnly,
        "excluded" => Disposition.Excluded,
        "pending" => Disposition.Pending,
        _ => throw new InvalidDataException("Unexpected disposition.")
    };

    // Apply the original independent JSON edits, not a case-ID-to-refusal map.
    private static void Apply(JsonObject bindings, JsonObject candidates, JsonNode edit)
    {
        JsonNode node = S(edit, "target") switch
        {
            "bindings" => bindings, "candidates" => candidates,
            _ => throw new InvalidDataException("Invalid edit target.")
        };
        var pointer = S(edit, "path");
        Need(pointer.StartsWith("/", StringComparison.Ordinal), "Absolute fixture pointer.");
        var segments = pointer[1..].Split('/');
        Need(segments.All(s => s.Length > 0 && !s.Contains('~')), "Unsupported fixture pointer.");
        JsonNode? Child(JsonNode n, string s) => n is JsonObject o ? o[s] :
            n is JsonArray a ? a[int.Parse(s, CultureInfo.InvariantCulture)] :
            throw new InvalidDataException("Invalid fixture parent.");
        var op = S(edit, "op");
        foreach (var segment in op == "append" ? segments : segments[..^1])
            node = Child(node, segment) ?? throw new InvalidDataException("Missing fixture target.");
        var value = edit["value"]?.DeepClone();
        if (op == "append" && node is JsonArray array) array.Add(value);
        else if (op == "set" && node is JsonObject obj) obj[segments[^1]] = value;
        else if (op == "set" && node is JsonArray target) target[int.Parse(segments[^1], CultureInfo.InvariantCulture)] = value;
        else throw new InvalidDataException("Unsupported fixture edit.");
    }

    private static void Reverse(JsonObject obj, string name) =>
        obj[name] = new JsonArray(Rows(obj, name).Reverse().Select(x => x.DeepClone()).ToArray());
    private static JsonObject Read(string root, string path) => JsonNode.Parse(File.ReadAllText(Path.Combine(root, path)))!.AsObject();
    private static JsonNode[] Rows(JsonNode node, string key) => node[key]!.AsArray().Select(x => x!).ToArray();
    private static ImmutableArray<string> Strings(JsonNode node, string key) => Rows(node, key).Select(x => x.GetValue<string>()).ToImmutableArray();
    private static string? Optional(JsonNode node, string key) => node[key]?.GetValue<string>();
    private static string S(JsonNode node, string key) => Optional(node, key) ?? throw new InvalidDataException("Missing " + key);
    private static void Need(bool condition, string message)
    {
        if (!condition) throw new InvalidDataException("MATH-RS615: " + message);
    }
}
