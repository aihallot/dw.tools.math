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
            ReadProvenance(h), S(c, "precision"), S(c, "limits"), S(c, "evidence"));
    }

    private static HistoricalDescriptorProvenance ReadProvenance(JsonNode h)
    {
        var parameters = Rows(h, "parameterNames").Select(x => new HistoricalParameterObservation(
            S(x, "descriptor"), S(x, "declared"), x["drift"]!.GetValue<bool>(),
            x["optional"]!.GetValue<bool>(), Optional(x, "descriptorDefault"))).ToImmutableArray();
        var assertions = Rows(h["semanticFacts"]!, "assertions").Select(x => new HistoricalSourceAssertion(
            S(x, "name"), ParseFactState(S(x, "state")), Optional(x, "value"), Strings(x, "markers"))).ToImmutableArray();
        return new(Contract, S(h, "source"), S(h, "canonicalSignature"), S(h, "signatureHex"), parameters, assertions);
    }

    private static FactState ParseFactState(string value) => value switch
    {
        "known" => FactState.Known,
        "not-applicable" => FactState.NotApplicable,
        "unresolved" => FactState.Unresolved,
        _ => throw new InvalidDataException("Unexpected retained fact state.")
    };

    // Independent consumer checks actual returned rows against the retained
    // JSON oracle, including values omitted by the nine-category projection.
    internal static void RunProvenance(string root)
    {
        var contract = Read(root, Contract);
        var bindings = Read(root, Bindings);
        var candidates = Read(root, Candidates);
        var historical = Rows(contract, "historical");
        var authorities = historical.Select(h => Authority(h, candidates)).ToImmutableArray();
        var dispositions = Rows(contract, "notSelected").ToImmutableDictionary(x => S(x, "member"),
            x => ParseDisposition(S(x, "fixtureDisposition")), StringComparer.Ordinal);

        RegistryResult Normalize(ImmutableArray<LegacyDescriptorAuthority> supplied) =>
            LegacyDescriptorAdapter.Normalize(root, bindings, candidates, supplied, dispositions);

        var result = Normalize(authorities);
        HistoricalBatch(result, authorities, contract);
        int facts = 0, known = 0, notApplicable = 0, unresolved = 0;
        int parameters = 0, drifts = 0, optional = 0;
        foreach (var h in historical)
        {
            var id = S(h, "id");
            var row = result.Rows.Single(r => r.CapabilityId == id);
            var p = row.HistoricalProvenance ?? throw new InvalidDataException("Missing provenance: " + id);
            Need(p.AuthorityReference == Contract && p.SourcePath == S(h, "source") &&
                p.CanonicalSignature == S(h, "canonicalSignature") && p.SignatureHex == S(h, "signatureHex") &&
                row.Evidence.Contains(Contract, StringComparer.Ordinal) &&
                row.Evidence.Contains(S(h, "source"), StringComparer.Ordinal) &&
                Strings(h, "evidence").All(x => row.Evidence.Contains(x, StringComparer.Ordinal)) &&
                row.Resources.Contains(S(h, "example"), StringComparer.Ordinal), "Retained identity and references: " + id);
            var sourceParams = Rows(h, "parameterNames");
            Need(sourceParams.Length == p.Parameters.Length, "Parameter count: " + id);
            for (var i = 0; i < sourceParams.Length; i++)
            {
                var expected = sourceParams[i]; var actual = p.Parameters[i];
                Need(actual.DescriptorName == S(expected, "descriptor") && actual.DeclaredName == S(expected, "declared") &&
                    actual.NameDrift == expected["drift"]!.GetValue<bool>() &&
                    actual.Optional == expected["optional"]!.GetValue<bool>() &&
                    actual.DescriptorDefault == Optional(expected, "descriptorDefault"), "Parameter observation: " + id);
                parameters++;
                if (actual.NameDrift) drifts++;
                if (actual.Optional) optional++;
            }
            var expectedFacts = Rows(h["semanticFacts"]!, "assertions").OrderBy(x => S(x, "name"), StringComparer.Ordinal).ToArray();
            Need(p.SourceAssertions.Length == expectedFacts.Length, "Source assertion count: " + id);
            for (var i = 0; i < expectedFacts.Length; i++)
            {
                var expected = expectedFacts[i]; var actual = p.SourceAssertions[i];
                Need(actual.Name == S(expected, "name") && actual.State == ParseFactState(S(expected, "state")) &&
                    actual.Value == Optional(expected, "value") &&
                    actual.Markers.SequenceEqual(Strings(expected, "markers"), StringComparer.Ordinal), "Source assertion: " + id);
                facts++;
                switch (actual.State)
                {
                    case FactState.Known: known++; break;
                    case FactState.NotApplicable: notApplicable++; break;
                    case FactState.Unresolved: unresolved++; break;
                    default: throw new InvalidDataException("Unknown fact state.");
                }
            }
            foreach (var name in new[] { "model", "unit", "domain" })
            {
                var actual = row.Facts.Single(x => x.Name == name);
                Need(actual.State == FactState.Known && actual.Value == S(h["semanticFacts"]!, name), "Normalized scope: " + id);
            }
            Need(!row.IsCompleteInternalCandidate && row.Status == RowStatus.HistoricalOnly, "Historical-only boundary.");
            Console.WriteLine("MATH-RS616-PROVENANCE-ROW|id=" + id + "|assertions=" + p.SourceAssertions.Length +
                "|parameters=" + p.Parameters.Length + "|historicalOnly=true|PASS");
        }
        Need(facts == 20 && known == 14 && notApplicable == 4 && unresolved == 2 &&
            parameters == 7 && drifts == 1 && optional == 2 &&
            result.Rows.Where(x => x.Status != RowStatus.HistoricalOnly).All(x => x.HistoricalProvenance is null),
            "Exact retained provenance roster.");
        var encode = result.Rows.Single(x => x.CapabilityId == "math.ir.canonical.encode").HistoricalProvenance!;
        Need(encode.Parameters.Single() is { DescriptorName: "node", DeclaredName: "root", NameDrift: true }, "Encode drift.");
        var replay = result.Rows.Single(x => x.CapabilityId == "math.replay.try-evaluate");
        Need(replay.Facts.Single(x => x.Name == "effects").Value == "Optional caller-supplied cache can receive the computed result" &&
            replay.HistoricalProvenance!.Parameters.Single(x => x.DescriptorName == "cancellationToken").DescriptorDefault == "default",
            "Replay cache effects and retained default.");

        var first = authorities[0]; var provenance = first.Provenance;
        var negativeCount = 0;
        void Reject(string id, HistoricalDescriptorProvenance modified, string reason = "invalid-historical-provenance")
        {
            Refused(Normalize(authorities.SetItem(0, first with { Provenance = modified })), reason, id);
            negativeCount++;
            Console.WriteLine("MATH-RS616-PROVENANCE-NEGATIVE|id=" + id + "|reason=" + reason + "|PASS");
        }
        Reject("signature-fingerprint-conflict", provenance with { CanonicalSignature = provenance.CanonicalSignature + "!" });
        Reject("invalid-signature-hex", provenance with { SignatureHex = "XYZ" });
        Reject("parameter-cardinality", provenance with { Parameters = [] });
        Reject("contradictory-name-drift", provenance with
        {
            Parameters = provenance.Parameters.SetItem(0, provenance.Parameters[0] with { NameDrift = !provenance.Parameters[0].NameDrift })
        });
        Reject("nonoptional-default", provenance with
        {
            Parameters = provenance.Parameters.SetItem(0, provenance.Parameters[0] with { DescriptorDefault = "default" })
        });
        Reject("duplicate-source-assertion", provenance with { SourceAssertions = provenance.SourceAssertions.Add(provenance.SourceAssertions[0]) });
        var knownFact = provenance.SourceAssertions.First(x => x.State == FactState.Known);
        var knownIndex = provenance.SourceAssertions.IndexOf(knownFact);
        Reject("known-assertion-without-markers", provenance with
        {
            SourceAssertions = provenance.SourceAssertions.SetItem(knownIndex, knownFact with { Markers = [] })
        });
        Reject("unresolved-assertion-with-value", provenance with
        {
            SourceAssertions = provenance.SourceAssertions.SetItem(knownIndex, knownFact with { State = FactState.Unresolved })
        });
        const string missing = "docs/discovery/qualification/__rs616_missing_authority__.json";
        Need(!File.Exists(Path.Combine(root, missing)) && !Directory.Exists(Path.Combine(root, missing)), "Missing authority fixture.");
        Reject("dangling-authority-reference", provenance with { AuthorityReference = missing }, "unresolved-evidence-reference");
        Reject("authority-traversal", provenance with { AuthorityReference = "../outside.json" }, "resource-outside-repository");

        var permuted = authorities.Reverse().Select(x => x with
        {
            Provenance = x.Provenance with { SourceAssertions = x.Provenance.SourceAssertions.Reverse().ToImmutableArray() }
        }).ToImmutableArray();
        var reordered = Normalize(permuted);
        Need(reordered.Accepted && JsonSerializer.SerializeToUtf8Bytes(result.Rows)
            .SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(reordered.Rows)), "Provenance ordering drift.");
        // The extra provenance is a historical observation, not an override of
        // a newly unresolved unit/domain declaration.
        var changed = candidates.DeepClone().AsObject();
        var target = Rows(changed, "proposed_agent_callable_seed").Single(x => S(x, "capabilityId") == first.Historical.CapabilityId);
        target["unit"] = "km/h"; target["domain"] = "positive-time";
        var changedResult = LegacyDescriptorAdapter.Normalize(root, bindings, changed, authorities, dispositions);
        HistoricalBatch(changedResult, authorities, contract);
        var changedRow = changedResult.Rows.Single(x => x.CapabilityId == first.Historical.CapabilityId);
        Need(changedRow.Facts.Count(x => (x.Name is "unit" or "domain") && x.State == FactState.Unresolved && x.Value is null) == 2 &&
            JsonSerializer.SerializeToUtf8Bytes(changedRow.HistoricalProvenance)
                .SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(result.Rows.Single(x => x.CapabilityId == first.Historical.CapabilityId).HistoricalProvenance)),
            "Documentary provenance must not override unresolved facts.");
        Need(negativeCount == 10, "Exact negative roster.");
        Console.WriteLine("MATH-RS616-PROVENANCE|historical=4|sourceAssertions=20|known=14|notApplicable=4|unresolved=2|parameters=7|nameDrifts=1|optional=2|negative=10|ordering=deterministic|unresolvedPreserved=true|runtimeAdmission=false|publication=false|PASS");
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
                d.ParameterTypes.SequenceEqual(original.ParameterTypes, StringComparer.Ordinal) &&
                row.HistoricalProvenance is not null, "Historical identity and retained provenance drift.");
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
