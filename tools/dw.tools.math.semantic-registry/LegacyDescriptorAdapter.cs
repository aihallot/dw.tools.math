using System.Collections.Immutable;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using System.Text;

namespace Dw.Tools.Math.SemanticRegistry;

// The caller supplies separately verified historical declaration and semantic
// authority. Legacy text is not a new source of scientific facts or permission.
internal sealed record LegacyDescriptorAuthority(
    DescriptorRequest Historical, HistoricalDescriptorProvenance Provenance,
    string LegacyPrecision, string LegacyLimits, string OriginalEvidence);

internal static class LegacyDescriptorAdapter
{
    internal static RegistryResult Normalize(
        string repositoryRoot, JsonObject bindings, JsonObject candidates,
        ImmutableArray<LegacyDescriptorAuthority> authorities,
        ImmutableDictionary<string, Disposition> nonselectedDispositions)
    {
        if (authorities.IsDefault || authorities.Length != 4 ||
            authorities.Any(a => a is null || a.Historical is null || a.Historical.CapabilityId is null ||
                a.Historical.Declaration is null ||
                a.Historical.Disposition != Disposition.HistoricalOnly ||
                a.Historical.Selection != SelectionMode.ExactDeclaration) ||
            authorities.Select(a => a.Historical.CapabilityId).Distinct(StringComparer.Ordinal).Count() != 4)
            return Refuse("invalid-declaration-evidence", "historical-authority");
        foreach (var authority in authorities.OrderBy(a => a.Historical.CapabilityId, StringComparer.Ordinal))
            if (!ValidProvenance(authority))
                return Refuse("invalid-historical-provenance", authority.Historical.CapabilityId!);

        try
        {
            var bindingRows = ReadRows(bindings, "bindings");
            var candidateRows = ReadRows(candidates, "proposed_agent_callable_seed");
            var excluded = ReadRows(candidates, "not_selected");
            var deferred = ReadRows(candidates, "deferred_agent_operations");
            if (bindingRows.Length + candidateRows.Length + excluded.Length + deferred.Length >
                RegistryNormalizer.MaximumDescriptors)
                return Refuse("input-budget", "legacy");
            if (DuplicateIds(bindingRows) || DuplicateIds(candidateRows))
                return Refuse("duplicate-id", "legacy");
            if (bindingRows.Length != authorities.Length || candidateRows.Length != authorities.Length)
                return Refuse("selection-not-declared", "legacy");

            var authorityIndex = authorities.ToDictionary(a => a.Historical.CapabilityId!, StringComparer.Ordinal);
            var candidateIndex = candidateRows.ToDictionary(a => Required(a, "capabilityId"), StringComparer.Ordinal);
            var requests = ImmutableArray.CreateBuilder<DescriptorRequest>();
            var evidenceConflict = false;
            foreach (var binding in bindingRows.OrderBy(a => Required(a, "capabilityId"), StringComparer.Ordinal))
            {
                var id = Required(binding, "capabilityId");
                if (!authorityIndex.TryGetValue(id, out var authority) ||
                    !candidateIndex.TryGetValue(id, out var candidate))
                    return Refuse("selection-not-declared", id);
                var template = authority.Historical;
                var shape = template.Declaration!;
                if (Required(binding, "exposure") != "AgentCallable" ||
                    Required(candidate, "exposure") != "AgentCallable")
                    return Refuse("disposition-conflict", id);
                if (Required(binding, "canonicalSignature") != authority.Provenance.CanonicalSignature ||
                    Required(binding, "source") != authority.Provenance.SourcePath ||
                    Required(candidate, "source") != authority.Provenance.SourcePath ||
                    Required(candidate, "family") != template.Family)
                    return Refuse("binding-identity-mismatch", id);
                foreach (var field in new[] { "assembly", "type", "member" })
                    if (Required(binding, field) != Required(candidate, field))
                        return Refuse("binding-identity-mismatch", id);

                // Do not decode a CLR signature here. Compare a proposed shape
                // with the independent declaration evidence in the existing core.
                var proposed = shape with
                {
                    Assembly = Required(binding, "assembly"),
                    DeclaringType = Required(binding, "type"),
                    Member = Required(binding, "member"),
                    ParameterTypes = ReadStrings(candidate, "parameterTypes"),
                    ResultType = Required(candidate, "resultType"),
                    LegacyFingerprint = Required(binding, "fingerprint")
                };
                var facts = template.Facts.Select(f => f.Name switch
                {
                    "model" => LegacyFact(f, Optional(candidate, "precision"), authority.LegacyPrecision),
                    "budget" => LegacyFact(f, Optional(candidate, "limits"), authority.LegacyLimits),
                    "unit" when candidate.ContainsKey("unit") =>
                        new SemanticFact("unit", FactState.Unresolved, null, "unqualified legacy unit claim"),
                    "domain" when candidate.ContainsKey("domain") =>
                        new SemanticFact("domain", FactState.Unresolved, null, "unqualified legacy domain claim"),
                    _ => f
                }).ToImmutableArray();

                var candidateEvidence = Optional(candidate, "evidence");
                var bindingEvidence = Optional(binding, "candidateEvidence");
                if (string.IsNullOrWhiteSpace(candidateEvidence) || string.IsNullOrWhiteSpace(bindingEvidence))
                    return Refuse("unresolved-evidence-reference", id);
                evidenceConflict |= candidateEvidence != bindingEvidence ||
                    candidateEvidence != authority.OriginalEvidence;
                // The two old records repeat the same reference on the baseline.
                // Preserve both distinct proposed paths so the core can first
                // establish dangling/traversal refusal, never conceal a conflict.
                var evidence = template.Evidence.Append(candidateEvidence).Append(bindingEvidence)
                    .Append(authority.Provenance.AuthorityReference).Append(authority.Provenance.SourcePath)
                    .Distinct(StringComparer.Ordinal).ToImmutableArray();
                var resources = template.Resources;
                if (candidate.ContainsKey("resources"))
                    resources = resources.AddRange(ReadStrings(candidate, "resources"));

                requests.Add(template with
                {
                    Declaration = proposed,
                    MemberReference = proposed.MemberReference,
                    Facts = facts, Evidence = evidence, Resources = resources,
                    RequestsAuthorization = ClaimsPermission(binding) || ClaimsPermission(candidate),
                    RequestsBrokerReady = Flag(binding, "brokerReady") || Flag(candidate, "brokerReady")
                });
            }

            foreach (var row in excluded)
            {
                var member = Required(row, "member");
                // An explicit legacy exclusion remains an exclusion unless the
                // independent disposition authority says it is documented-only.
                var disposition = nonselectedDispositions.TryGetValue(member, out var declared)
                    ? declared : Disposition.Excluded;
                if (disposition is not (Disposition.DocumentedOnly or Disposition.Excluded))
                    return Refuse("disposition-conflict", member);
                requests.Add(new(null, null, null, SelectionMode.None, disposition,
                    null, member, [], [], [], ClaimsPermission(row)));
            }
            foreach (var row in deferred)
            {
                var id = Required(row, "capabilityId");
                // A pending operation may have no CLR declaration yet. Its ID
                // is its opaque subject; no member or signature is fabricated.
                requests.Add(new(id, null, null, SelectionMode.None, Disposition.Pending,
                    null, id, [], [], [], ClaimsPermission(row)));
            }

            var declarations = authorities.Select(a =>
                new DeclarationEvidence(a.Historical.Declaration!, a.Historical.CapabilityId)).ToImmutableArray();
            var normalized = RegistryNormalizer.Normalize(repositoryRoot, declarations, requests.ToImmutable());
            if (!normalized.Accepted) return normalized;
            if (evidenceConflict) return Refuse("evidence-reference-conflict", "legacy");
            // Attach the original, separately verified documentary observations
            // only after the actual core accepts the entire batch. They never
            // overwrite unresolved normalized facts or grant admission.
            var rows = normalized.Rows.Select(row =>
            {
                if (row.Status != RowStatus.HistoricalOnly) return row;
                var provenance = authorityIndex[row.CapabilityId!].Provenance;
                return row with
                {
                    HistoricalProvenance = provenance with
                    {
                        SourceAssertions = provenance.SourceAssertions.OrderBy(x => x.Name, StringComparer.Ordinal).ToImmutableArray()
                    }
                };
            }).ToImmutableArray();
            return normalized with { Rows = rows };
        }
        catch (InvalidDataException)
        {
            return Refuse("invalid-legacy-descriptor", "legacy");
        }
    }

    private static bool ValidProvenance(LegacyDescriptorAuthority authority)
    {
        var p = authority.Provenance;
        var shape = authority.Historical.Declaration!;
        if (p is null || !BoundedText(p.AuthorityReference) || !BoundedText(p.SourcePath) ||
            p.AuthorityReference == p.SourcePath || !BoundedText(p.CanonicalSignature) ||
            p.SignatureHex is not { Length: > 0 and <= 4096 } || p.SignatureHex.Length % 2 != 0 ||
            !p.SignatureHex.All(Uri.IsHexDigit) ||
            shape.LegacyFingerprint != Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(p.CanonicalSignature))) ||
            shape.ParameterTypes.IsDefault || p.Parameters.IsDefault ||
            p.Parameters.Length != shape.ParameterTypes.Length ||
            p.Parameters.Length > RegistryNormalizer.MaximumParameters ||
            p.SourceAssertions.IsDefault || p.SourceAssertions.Length is < 1 or > 64)
            return false;
        if (p.Parameters.Any(x => x is null || !BoundedText(x.DescriptorName) ||
            !BoundedText(x.DeclaredName) || x.NameDrift != (x.DescriptorName != x.DeclaredName) ||
            (!x.Optional && x.DescriptorDefault is not null) ||
            (x.DescriptorDefault is not null && !BoundedText(x.DescriptorDefault))))
            return false;
        if (p.SourceAssertions.Any(x => x is null || !BoundedText(x.Name) ||
            !Enum.IsDefined(x.State) || x.Markers.IsDefault || x.Markers.Length > 32))
            return false;
        if (p.SourceAssertions.Select(x => x.Name).Distinct(StringComparer.Ordinal).Count() != p.SourceAssertions.Length)
            return false;
        return p.SourceAssertions.All(x => x.State == FactState.Known
            ? BoundedText(x.Value) && x.Markers.Length > 0 && x.Markers.All(BoundedText)
            : x.Value is null && x.Markers.Length == 0);
    }

    private static bool BoundedText(string? value) =>
        value is { Length: > 0 and <= 4096 } && !string.IsNullOrWhiteSpace(value) && !value.Any(char.IsControl);

    private static SemanticFact LegacyFact(SemanticFact original, string? proposed, string retained)
    {
        if (string.IsNullOrWhiteSpace(proposed))
            return new(original.Name, FactState.Known, proposed, null);
        return proposed == retained ? original :
            new(original.Name, FactState.Unresolved, null, "legacy text differs from retained authority");
    }

    private static RegistryResult Refuse(string code, string subject) => new([], new(code, subject));

    private static bool DuplicateIds(JsonObject[] rows) =>
        rows.Select(x => Required(x, "capabilityId")).Distinct(StringComparer.Ordinal).Count() != rows.Length;

    private static JsonObject[] ReadRows(JsonObject parent, string name)
    {
        if (parent[name] is not JsonArray rows || rows.Count > RegistryNormalizer.MaximumDescriptors)
            throw new InvalidDataException("Invalid bounded legacy rows: " + name);
        return rows.Select(x => x as JsonObject ??
            throw new InvalidDataException("Expected legacy row object.")).ToArray();
    }

    private static ImmutableArray<string> ReadStrings(JsonObject parent, string name)
    {
        if (parent[name] is not JsonArray rows || rows.Count > RegistryNormalizer.MaximumReferences)
            throw new InvalidDataException("Invalid bounded legacy text array: " + name);
        return rows.Select(x => x is JsonValue v && v.TryGetValue<string>(out var text) && text is not null
            ? text : throw new InvalidDataException("Invalid legacy text array element.")).ToImmutableArray();
    }

    private static string? Optional(JsonObject row, string name)
    {
        if (row[name] is null) return null;
        return row[name] is JsonValue value && value.TryGetValue<string>(out var text)
            ? text : throw new InvalidDataException("Expected legacy text: " + name);
    }

    private static string Required(JsonObject row, string name)
    {
        var text = Optional(row, name);
        return !string.IsNullOrWhiteSpace(text) ? text : throw new InvalidDataException("Missing legacy text: " + name);
    }

    private static bool Flag(JsonObject row, string name) =>
        row[name] is JsonValue value && value.TryGetValue<bool>(out var flag)
            ? flag : throw new InvalidDataException("Missing legacy flag: " + name);

    private static bool ClaimsPermission(JsonObject row) =>
        row.ContainsKey("authorization") && Optional(row, "authorization") != "runtime-only";
}
