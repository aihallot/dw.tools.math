using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using dw.quantities;

namespace dw.quantities.standard;

/// <summary>
/// A declared kind and provenance associated with an immutable unit definition.
/// Declarations are not independently authenticated scientific claims.
/// </summary>
public sealed record ExactLinearCatalogEntry(
    UnitDefinition Definition,
    string QuantityKind,
    string Provenance);

/// <summary>
/// An explicitly selected, immutable catalogue snapshot of exact linear units.
/// Lookup uses canonical IDs only. No implicit profile, alias or wire selection.
/// </summary>
public sealed class ExactLinearUnitCatalog
{
    private const int MaximumTokenLength = 128;
    private readonly FrozenDictionary<string, ExactLinearCatalogEntry> byId;

    public string CatalogId { get; }
    public string Version { get; }
    public ImmutableArray<ExactLinearCatalogEntry> Entries { get; }

    /// <summary>
    /// Creates a snapshot of the supplied declarations, refusing ambiguous IDs
    /// and definitions outside the exact positive-scale, zero-offset boundary.
    /// The caller owns the truth of custom kind and provenance declarations.
    /// </summary>
    public ExactLinearUnitCatalog(string catalogId, string version,
        IEnumerable<ExactLinearCatalogEntry> entries)
    {
        RequireToken(catalogId, nameof(catalogId));
        RequireToken(version, nameof(version));
        ArgumentNullException.ThrowIfNull(entries);

        var snapshot = ImmutableArray.CreateBuilder<ExactLinearCatalogEntry>();
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in entries)
        {
            if (entry is null || entry.Definition is null)
                throw new ArgumentException("A catalogue entry requires a unit definition.", nameof(entries));
            var unit = entry.Definition;
            RequireToken(unit.Id, nameof(entries));
            RequireToken(entry.QuantityKind, nameof(entries));
            if (string.IsNullOrWhiteSpace(entry.Provenance))
                throw new ArgumentException("A catalogue entry requires explicit provenance.", nameof(entries));
            if (!Enum.IsDefined(unit.System) ||
                unit.TransformKind != UnitTransformKind.Linear ||
                unit.ScaleToBase <= ExactRational.Zero ||
                unit.OffsetToBase != ExactRational.Zero)
                throw new ArgumentException("Only defined systems and positive exact linear scales with zero offset are admitted.", nameof(entries));
            if (!ids.Add(unit.Id))
                throw new ArgumentException("Duplicate or case-colliding canonical unit ID.", nameof(entries));

            snapshot.Add(entry);
        }

        CatalogId = catalogId;
        Version = version;
        Entries = snapshot.ToImmutable();
        byId = Entries.ToFrozenDictionary(entry => entry.Definition.Id, StringComparer.Ordinal);
    }

    /// <summary>Looks up a canonical, ordinal unit ID in this snapshot only.</summary>
    public bool TryGetById(string id, [NotNullWhen(true)] out ExactLinearCatalogEntry? entry)
    {
        RequireToken(id, nameof(id));
        return byId.TryGetValue(id, out entry);
    }

    /// <summary>
    /// Converts within this snapshot, requiring identical declared kind and
    /// dimension before delegating arithmetic to the existing pure converter.
    /// </summary>
    public ExactRational Convert(ExactRational value, string sourceId, string targetId)
    {
        if (!TryGetById(sourceId, out var source))
            throw new KeyNotFoundException("Unknown source unit ID: " + sourceId);
        if (!TryGetById(targetId, out var target))
            throw new KeyNotFoundException("Unknown target unit ID: " + targetId);
        if (!string.Equals(source.QuantityKind, target.QuantityKind, StringComparison.Ordinal) ||
            source.Definition.Dimension != target.Definition.Dimension)
            throw new ArgumentException("Source and target must have the same declared kind and dimension.", nameof(targetId));

        return PureUnitConverter.Convert(value, source.Definition, target.Definition);
    }

    /// <summary>
    /// The finite Math-owned SI exact-linear extension, version 2026-12-exact-v1.
    /// This does not replace or extend any historical catalogue implicitly.
    /// </summary>
    public static ExactLinearUnitCatalog SiV1 { get; } = new(
        "math.si-exact-linear", "2026-12-exact-v1",
        [
            Define("si.candela", "cd", "candela", "luminous-intensity",
                new DimensionVector(0, 0, 0, 0, 0, 0, 1, 0), ExactRational.One, "math.rs636.si-base"),
            Define("si.newton", "N", "newton", "force",
                new DimensionVector(1, 1, -2, 0, 0, 0, 0, 0), ExactRational.One, "math.rs636.si-derived"),
            Define("si.joule", "J", "joule", "energy",
                new DimensionVector(2, 1, -2, 0, 0, 0, 0, 0), ExactRational.One, "math.rs636.si-derived"),
            Define("si.hertz", "Hz", "hertz", "frequency",
                new DimensionVector(0, 0, -1, 0, 0, 0, 0, 0), ExactRational.One, "math.rs636.si-derived"),
            Define("si.becquerel", "Bq", "becquerel", "activity",
                new DimensionVector(0, 0, -1, 0, 0, 0, 0, 0), ExactRational.One, "math.rs636.si-derived"),
            Define("si.radian", "rad", "radian", "plane-angle",
                DimensionVector.Scalar, ExactRational.One, "math.rs636.si-derived"),
            Define("si.kilonewton", "kN", "kilonewton", "force",
                new DimensionVector(1, 1, -2, 0, 0, 0, 0, 0), new ExactRational(1000, 1), "math.rs636.si-prefix"),
            Define("si.kilojoule", "kJ", "kilojoule", "energy",
                new DimensionVector(2, 1, -2, 0, 0, 0, 0, 0), new ExactRational(1000, 1), "math.rs636.si-prefix"),
            Define("si.kilohertz", "kHz", "kilohertz", "frequency",
                new DimensionVector(0, 0, -1, 0, 0, 0, 0, 0), new ExactRational(1000, 1), "math.rs636.si-prefix"),
            Define("si.kilobecquerel", "kBq", "kilobecquerel", "activity",
                new DimensionVector(0, 0, -1, 0, 0, 0, 0, 0), new ExactRational(1000, 1), "math.rs636.si-prefix"),
            Define("si.milliradian", "mrad", "milliradian", "plane-angle",
                DimensionVector.Scalar, new ExactRational(1, 1000), "math.rs636.si-prefix")
        ]);

    private static ExactLinearCatalogEntry Define(string id, string symbol, string name,
        string kind, DimensionVector dimension, ExactRational scale, string provenance) =>
        new(new UnitDefinition(id, symbol, name, UnitSystem.Si, dimension,
            scale, ExactRational.Zero, UnitTransformKind.Linear), kind, provenance);

    private static void RequireToken(string? value, string parameter)
    {
        if (string.IsNullOrEmpty(value) || value.Length > MaximumTokenLength)
            throw new ArgumentException("Canonical tokens require 1 to 128 ASCII characters.", parameter);
        foreach (var ch in value)
            if (!(ch is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or >= '0' and <= '9' or '.' or '-' or '_'))
                throw new ArgumentException("Invalid canonical token character.", parameter);
    }
}
