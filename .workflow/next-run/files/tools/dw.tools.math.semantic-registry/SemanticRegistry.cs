using System.Collections.Immutable;

namespace Dw.Tools.Math.SemanticRegistry;

// Internal build-time Math contract. The caller supplies independently verified
// declaration evidence. This code does not discover CLR methods, parse signatures,
// construct attributes, run providers, or implement a neutral Discovery protocol.
internal enum FactState { Known, NotApplicable, Unresolved }
internal enum SelectionMode { None, NameOnly, ExactDeclaration }
internal enum Disposition { HistoricalOnly, ExplicitCandidate, DocumentedOnly, Excluded, Pending }
internal enum RowStatus { HistoricalOnly, CompleteInternalCandidate, UnresolvedCandidate, RetainedUnexposed }

internal sealed record DeclarationShape(
    string CanonicalKey, string Assembly, string DeclaringType, string Member,
    ImmutableArray<string> ParameterTypes, string ResultType, string? LegacyFingerprint)
{
    internal string MemberReference => DeclaringType + "." + Member;
}

internal sealed record DeclarationEvidence(DeclarationShape Shape, string? HistoricalCapabilityId);

internal sealed record SemanticFact(string Name, FactState State, string? Value, string? Reason);

internal sealed record DescriptorRequest(
    string? CapabilityId, string? Family, string? ContractVersion,
    SelectionMode Selection, Disposition? Disposition,
    DeclarationShape? Declaration, string MemberReference,
    ImmutableArray<SemanticFact> Facts, ImmutableArray<string> Evidence,
    ImmutableArray<string> Resources, bool RequestsAuthorization = false, bool RequestsBrokerReady = false);

// Retained documentary evidence is distinct from normalized semantic facts.
// It describes the historical authority, never the truth of a new claim.
internal sealed record HistoricalParameterObservation(
    string DescriptorName, string DeclaredName, bool NameDrift, bool Optional, string? DescriptorDefault);

internal sealed record HistoricalSourceAssertion(
    string Name, FactState State, string? Value, ImmutableArray<string> Markers);

internal sealed record HistoricalDescriptorProvenance(
    string AuthorityReference, string SourcePath, string CanonicalSignature, string SignatureHex,
    ImmutableArray<HistoricalParameterObservation> Parameters,
    ImmutableArray<HistoricalSourceAssertion> SourceAssertions);

internal sealed record RegistryRow(
    string? CapabilityId, string? Family, string? ContractVersion, Disposition Disposition,
    RowStatus Status, string Reason, DeclarationShape? Declaration, string MemberReference,
    ImmutableArray<SemanticFact> Facts, ImmutableArray<string> Evidence, ImmutableArray<string> Resources)
{
    public HistoricalDescriptorProvenance? HistoricalProvenance { get; init; }

    internal bool IsCompleteInternalCandidate => Status == RowStatus.CompleteInternalCandidate;
    internal bool IsExposed => false;
    internal bool IsRuntimeAuthorized => false;
    internal bool IsBrokerReady => false;
}

internal sealed record RegistryDiagnostic(string Code, string Subject);

internal sealed record RegistryResult(ImmutableArray<RegistryRow> Rows, RegistryDiagnostic? Diagnostic)
{
    internal bool Accepted => Diagnostic is null;
    internal bool SemanticUseAuthorized => false;
    internal bool RuntimeAdmission => false;
}

internal static class RegistryNormalizer
{
    internal const int MaximumDeclarations = 256;
    internal const int MaximumDescriptors = 256;
    internal const int MaximumReferences = 64;
    internal const int MaximumParameters = 32;

    private static readonly ImmutableArray<string> RequiredFacts =
        ["model", "unit", "domain", "assumptions", "precision", "effects", "budget", "cancellation", "failure"];

    // The returned rows are detached immutable data. Any contradictory input
    // refuses the entire batch; an unresolved candidate is retained, not admitted.
    internal static RegistryResult Normalize(
        string repositoryRoot, ImmutableArray<DeclarationEvidence> declarations,
        ImmutableArray<DescriptorRequest> requests)
    {
        if (declarations.IsDefault || requests.IsDefault ||
            declarations.Length > MaximumDeclarations || requests.Length > MaximumDescriptors)
            return Refuse("input-budget", "registry");
        string root;
        try
        {
            root = Path.GetFullPath(repositoryRoot);
            if (!Directory.Exists(root) || (File.GetAttributes(root) & FileAttributes.ReparsePoint) != 0)
                return Refuse("reference-root-unavailable", "registry");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return Refuse("reference-root-unavailable", "registry");
        }

        if (declarations.Any(x => x is null || x.Shape is null || !ValidShape(x.Shape) ||
            (x.HistoricalCapabilityId is not null && (!ValidId(x.HistoricalCapabilityId) || x.Shape.LegacyFingerprint is null))))
            return Refuse("invalid-declaration-evidence", "registry");
        if (declarations.Select(x => x.Shape.CanonicalKey).Distinct(StringComparer.Ordinal).Count() != declarations.Length ||
            declarations.Where(x => x.HistoricalCapabilityId is not null).Select(x => x.HistoricalCapabilityId!)
                .Distinct(StringComparer.Ordinal).Count() != declarations.Count(x => x.HistoricalCapabilityId is not null))
            return Refuse("duplicate-declaration-evidence", "registry");

        if (requests.Any(x => x is null || !Text(x.MemberReference) ||
            (x.CapabilityId is not null && !ValidId(x.CapabilityId)) ||
            !Enum.IsDefined(x.Selection) || (x.Disposition is not null && !Enum.IsDefined(x.Disposition.Value))))
            return Refuse("invalid-descriptor", "registry");
        var ordered = requests.OrderBy(x => x.CapabilityId ?? "", StringComparer.Ordinal)
            .ThenBy(x => x.MemberReference, StringComparer.Ordinal)
            .ThenBy(x => x.Disposition).ToArray();
        if (ordered.Any(x => x.RequestsAuthorization || x.RequestsBrokerReady))
            return Refuse("permission-escalation", "registry");
        var selected = ordered.Where(x => x.Disposition is Disposition.HistoricalOnly or Disposition.ExplicitCandidate).ToArray();
        var nonselected = ordered.Except(selected).ToArray();
        if (selected.Any(s => nonselected.Any(n => n.MemberReference == s.MemberReference ||
            (s.CapabilityId is not null && n.CapabilityId == s.CapabilityId))))
            return Refuse("disposition-conflict", "registry");
        if (ordered.Where(x => x.CapabilityId is not null).GroupBy(x => x.CapabilityId!, StringComparer.Ordinal)
            .Any(g => g.Count() > 1))
            return Refuse("duplicate-id", "registry");

        if (selected.Where(x => x.Declaration is not null).GroupBy(x => x.Declaration!.CanonicalKey, StringComparer.Ordinal)
            .Any(g => g.Count() > 1))
            return Refuse("duplicate-declaration-selection", "registry");
        if (nonselected.GroupBy(x => x.MemberReference, StringComparer.Ordinal).Any(g => g.Count() > 1))
            return Refuse("disposition-conflict", "registry");

        var index = declarations.ToDictionary(x => x.Shape.CanonicalKey, StringComparer.Ordinal);
        var rows = ImmutableArray.CreateBuilder<RegistryRow>(ordered.Length);
        foreach (var request in ordered)
        {
            var subject = request.CapabilityId ?? request.MemberReference;
            if (request.Facts.IsDefault || request.Evidence.IsDefault || request.Resources.IsDefault ||
                request.Facts.Length > RequiredFacts.Length || request.Evidence.Length > MaximumReferences ||
                request.Resources.Length > MaximumReferences)
                return Refuse("input-budget", subject);

            if (request.Disposition is not (Disposition.HistoricalOnly or Disposition.ExplicitCandidate))
            {
                if (request.Selection != SelectionMode.None || request.Declaration is not null ||
                    (request.Disposition == Disposition.Pending ? request.CapabilityId is null : request.CapabilityId is not null))
                    return Refuse("disposition-conflict", subject);
                if (request.Facts.Length != 0 || request.Evidence.Length != 0 || request.Resources.Length != 0 ||
                    request.Family is not null || request.ContractVersion is not null)
                    return Refuse("nonselected-descriptor-facts", subject);
                var disposition = request.Disposition ?? Disposition.Excluded;
                var reason = request.Disposition switch
                {
                    Disposition.DocumentedOnly => "documented-only",
                    Disposition.Excluded => "excluded",
                    Disposition.Pending => "pending",
                    _ => "no-opt-in"
                };
                rows.Add(new(request.CapabilityId, null, null, disposition, RowStatus.RetainedUnexposed,
                    reason, null, request.MemberReference, [], [], []));
                continue;
            }

            if (request.CapabilityId is null || !Text(request.Family) || !Text(request.ContractVersion))
                return Refuse("missing-required-fact", subject);
            if (request.Selection == SelectionMode.NameOnly)
                return Refuse(declarations.Count(x => x.Shape.MemberReference == request.MemberReference) > 1
                    ? "ambiguous-overload" : "exact-declaration-required", subject);
            if (request.Selection != SelectionMode.ExactDeclaration || request.Declaration is null)
                return Refuse("exact-declaration-required", subject);
            var proposed = request.Declaration;
            if (!ValidShape(proposed) || !index.TryGetValue(proposed.CanonicalKey, out var actual))
                return Refuse("selection-not-declared", subject);
            if (request.MemberReference != proposed.MemberReference ||
                actual.Shape.Assembly != proposed.Assembly || actual.Shape.DeclaringType != proposed.DeclaringType ||
                actual.Shape.Member != proposed.Member)
                return Refuse("binding-identity-mismatch", subject);
            if (actual.Shape.ResultType != proposed.ResultType ||
                !actual.Shape.ParameterTypes.SequenceEqual(proposed.ParameterTypes, StringComparer.Ordinal))
                return Refuse("binding-shape-mismatch", subject);
            if (actual.Shape.LegacyFingerprint != proposed.LegacyFingerprint)
                return Refuse("fingerprint-mismatch", subject);
            if (request.Disposition == Disposition.HistoricalOnly)
            {
                if (actual.HistoricalCapabilityId != request.CapabilityId)
                    return Refuse("selection-not-declared", subject);
            }
            else if (actual.HistoricalCapabilityId is not null ||
                declarations.Any(x => x.HistoricalCapabilityId == request.CapabilityId))
                return Refuse("disposition-conflict", subject);

            if (request.Facts.Length != RequiredFacts.Length ||
                request.Facts.Any(x => x is null || !RequiredFacts.Contains(x.Name, StringComparer.Ordinal)) ||
                request.Facts.Select(x => x.Name).Distinct(StringComparer.Ordinal).Count() != RequiredFacts.Length)
                return Refuse("missing-required-fact", subject);
            foreach (var fact in request.Facts)
            {
                if (!Enum.IsDefined(fact.State))
                    return Refuse("invalid-fact-state", subject);
                if (fact.State == FactState.Known)
                {
                    if (!Text(fact.Value)) return Refuse("missing-required-fact", subject);
                }
                else if (fact.Value is not null || !Text(fact.Reason))
                    return Refuse("invalid-fact-state", subject);
                if (fact.State == FactState.NotApplicable &&
                    fact.Name is "model" or "domain" or "budget" or "failure" or "effects")
                    return Refuse("invalid-fact-state", subject);
            }

            if (request.Evidence.Length == 0) return Refuse("unresolved-evidence-reference", subject);
            if (request.Evidence.Concat(request.Resources).Distinct(StringComparer.OrdinalIgnoreCase).Count() !=
                request.Evidence.Length + request.Resources.Length)
                return Refuse("duplicate-reference", subject);
            foreach (var path in request.Evidence.Order(StringComparer.Ordinal))
            {
                var error = ReferenceError(root, path, evidence: true);
                if (error is not null) return Refuse(error, subject);
            }
            foreach (var path in request.Resources.Order(StringComparer.Ordinal))
            {
                var error = ReferenceError(root, path, evidence: false);
                if (error is not null) return Refuse(error, subject);
            }
            var status = request.Disposition == Disposition.HistoricalOnly ? RowStatus.HistoricalOnly :
                request.Facts.Any(x => x.State == FactState.Unresolved) ? RowStatus.UnresolvedCandidate : RowStatus.CompleteInternalCandidate;
            var reasonCode = status switch
            {
                RowStatus.HistoricalOnly => "historical-only",
                RowStatus.UnresolvedCandidate => "typed-facts-unresolved",
                _ => "complete-internal-candidate"
            };
            rows.Add(new(request.CapabilityId, request.Family, request.ContractVersion, request.Disposition.GetValueOrDefault(),
                status, reasonCode, actual.Shape, request.MemberReference,
                request.Facts.OrderBy(x => x.Name, StringComparer.Ordinal).ToImmutableArray(),
                request.Evidence.Order(StringComparer.Ordinal).ToImmutableArray(),
                request.Resources.Order(StringComparer.Ordinal).ToImmutableArray()));
        }
        return new(rows.MoveToImmutable(), null);
    }

    private static RegistryResult Refuse(string code, string subject) => new([], new(code, subject));

    private static bool Text(string? value) =>
        value is { Length: > 0 and <= 4096 } && !string.IsNullOrWhiteSpace(value) && !value.Any(char.IsControl);

    private static bool ValidId(string id) =>
        id.Length is > 5 and <= 128 && id.StartsWith("math.", StringComparison.Ordinal) &&
        id.Split('.').All(part => part.Length > 0 && part.All(ch => ch is >= 'a' and <= 'z' or >= '0' and <= '9' or '-'));

    private static bool Hex(string? value) =>
        value is { Length: 64 } && value.All(ch => ch is >= '0' and <= '9' or >= 'a' and <= 'f');

    private static bool ValidShape(DeclarationShape shape) =>
        Hex(shape.CanonicalKey) && Text(shape.Assembly) && Text(shape.DeclaringType) && Text(shape.Member) &&
        !shape.ParameterTypes.IsDefault && shape.ParameterTypes.Length <= MaximumParameters &&
        shape.ParameterTypes.All(Text) && Text(shape.ResultType) &&
        (shape.LegacyFingerprint is null || Hex(shape.LegacyFingerprint));

    // The trusted checkout root is fixed by the caller. Reject every reparse
    // point below it, even an in-root link. This is snapshot consistency, not a
    // race-free file-opening or untrusted-host sandbox guarantee.
    private static string? ReferenceError(string root, string? path, bool evidence)
    {
        var unresolved = evidence ? "unresolved-evidence-reference" : "unresolved-resource-reference";
        if (path is null || !Text(path)) return unresolved;
        if (Path.IsPathRooted(path) || path.Contains('\\') || path.Contains(':') ||
            path.IndexOfAny(['<','>','"','|','?','*']) >= 0)
            return "resource-outside-repository";
        var parts = path.Split('/');
        if (parts.Any(p => p is "" or "." or ".." || p.EndsWith(' ') || p.EndsWith('.')))
            return "resource-outside-repository";
        try
        {
            var current = root;
            for (var i = 0; i < parts.Length; i++)
            {
                current = Path.Combine(current, parts[i]);
                var attributes = File.GetAttributes(current);
                if ((attributes & FileAttributes.ReparsePoint) != 0) return "resource-link-refused";
                var isDirectory = (attributes & FileAttributes.Directory) != 0;
                if (i < parts.Length - 1 ? !isDirectory : isDirectory) return unresolved;
                if ((attributes & FileAttributes.Device) != 0) return unresolved;
            }
            return File.Exists(current) ? null : unresolved;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return unresolved;
        }
    }
}
