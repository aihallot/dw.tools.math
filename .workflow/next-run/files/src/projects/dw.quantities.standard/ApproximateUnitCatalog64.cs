using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using dw.quantities;

namespace dw.quantities.standard;

/// <summary>
/// A selected approximate conversion identity. Kind and reference convention
/// are explicit, even when the dimension is scalar.
/// </summary>
public sealed record ApproximateCatalogEntry64(
    string Id,
    string Symbol,
    string QuantityKind,
    DimensionVector Dimension,
    string Transform,
    string ReferenceConvention,
    string Provenance);

/// <summary>
/// An explicitly approximate binary64 result, not an exact quantity or a
/// certified error enclosure. The selected policy is retained on every result.
/// </summary>
public sealed record ApproximateUnitConversion64(
    double Value,
    string CatalogId,
    string CatalogVersion,
    string SourceId,
    string TargetId,
    string QuantityKind,
    string PolicyId)
{
    public bool ErrorBoundGuaranteed => false;
}

/// <summary>
/// Finite, explicitly selected binary64 angle and relative logarithmic
/// conversion policy. Does not extend an exact catalogue or wire contract.
/// </summary>
public sealed class ApproximateUnitCatalog64
{
    private readonly FrozenDictionary<string, ApproximateCatalogEntry64> byId;
    private const double MaximumAngleMagnitude = 1e6;
    private const double MinimumNonzeroAngleMagnitude = 1e-100;
    private const double MinimumRatio = 1e-12;
    private const double MaximumRatio = 1e12;

    public string CatalogId => "math.approximate-unit64";
    public string Version => "2026-12-approximate-v1";
    public string PolicyId => "math.binary64-bounded-unit-v1";
    public ImmutableArray<ApproximateCatalogEntry64> Entries { get; }

    private ApproximateUnitCatalog64(ImmutableArray<ApproximateCatalogEntry64> entries)
    {
        Entries = entries;
        byId = entries.ToFrozenDictionary(entry => entry.Id, StringComparer.Ordinal);
    }

    /// <summary>
    /// Relative dB only: the caller supplies a ratio already normalized to its
    /// chosen reference. Power and amplitude are distinct ratio conventions.
    /// No implicit reference power, voltage, impedance or absolute level.
    /// </summary>
    public static ApproximateUnitCatalog64 V1 { get; } = new(
        [
            new("si.radian", "rad", "plane-angle", DimensionVector.Scalar,
                "binary64-linear", "none", "math.rs661.angle"),
            new("angle.degree", "deg", "plane-angle", DimensionVector.Scalar,
                "binary64-pi-scale", "none", "math.rs661.angle"),
            new("angle.turn", "turn", "plane-angle", DimensionVector.Scalar,
                "binary64-pi-scale", "none", "math.rs661.angle"),
            new("ratio.power", "ratio", "power-ratio", DimensionVector.Scalar,
                "normalized-ratio", "normalized-reference-unity", "math.rs661.relative-log"),
            new("log.power-decibel", "dB", "power-ratio", DimensionVector.Scalar,
                "log10-power", "normalized-reference-unity", "math.rs661.relative-log"),
            new("ratio.amplitude", "ratio", "amplitude-ratio", DimensionVector.Scalar,
                "normalized-ratio", "normalized-reference-unity", "math.rs661.relative-log"),
            new("log.amplitude-decibel", "dB", "amplitude-ratio", DimensionVector.Scalar,
                "log10-amplitude", "normalized-reference-unity", "math.rs661.relative-log")
        ]);

    /// <summary>Ordinal canonical ID only; ambiguous display symbols are not IDs.</summary>
    public bool TryGetById(string id, [NotNullWhen(true)] out ApproximateCatalogEntry64? entry)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        if (id.Length > 128)
            throw new ArgumentOutOfRangeException(nameof(id), "Unit identifiers are limited to 128 characters.");
        return byId.TryGetValue(id, out entry);
    }

    /// <summary>
    /// Converts an explicitly supplied binary64 value within the selected
    /// kind and reference convention. Input and output must be within the
    /// bounded policy. No clamping, wrapping or implicit exact-number conversion.
    /// </summary>
    public ApproximateUnitConversion64 Convert(double value, string sourceId, string targetId)
    {
        if (!TryGetById(sourceId, out var source))
            throw new KeyNotFoundException("Unknown source unit ID: " + sourceId);
        if (!TryGetById(targetId, out var target))
            throw new KeyNotFoundException("Unknown target unit ID: " + targetId);
        if (source.QuantityKind != target.QuantityKind ||
            source.Dimension != target.Dimension ||
            source.ReferenceConvention != target.ReferenceConvention)
            throw new ArgumentException("Source and target require the same declared kind and reference convention.", nameof(targetId));

        if (!IsAdmitted(source, value))
            throw new ArgumentOutOfRangeException(nameof(value), "Input outside the selected finite conversion domain.");

        // Identity conversion must still pass admission. Otherwise use radians
        // or the corresponding normalized positive ratio as the canonical value.
        var converted = source.Id == target.Id ? value : FromCanonical(target, ToCanonical(source, value));
        if (!IsAdmitted(target, converted))
            throw new ArgumentOutOfRangeException(nameof(value), "Converted result outside the selected finite conversion domain.");

        return new(converted, CatalogId, Version, source.Id, target.Id, source.QuantityKind, PolicyId);
    }

    private static bool IsAdmitted(ApproximateCatalogEntry64 entry, double value)
    {
        if (!double.IsFinite(value)) return false;
        return entry.Id switch
        {
            "si.radian" or "angle.degree" or "angle.turn" =>
                Math.Abs(value) <= MaximumAngleMagnitude &&
                (value == 0d || Math.Abs(value) >= MinimumNonzeroAngleMagnitude),
            "ratio.power" or "ratio.amplitude" => value is >= MinimumRatio and <= MaximumRatio,
            "log.power-decibel" => value is >= -120d and <= 120d,
            "log.amplitude-decibel" => value is >= -240d and <= 240d,
            _ => false
        };
    }

    private static double ToCanonical(ApproximateCatalogEntry64 entry, double value) => entry.Id switch
    {
        "si.radian" or "ratio.power" or "ratio.amplitude" => value,
        "angle.degree" => value * (Math.PI / 180d),
        "angle.turn" => value * Math.Tau,
        "log.power-decibel" => Math.Pow(10d, value / 10d),
        "log.amplitude-decibel" => Math.Pow(10d, value / 20d),
        _ => throw new InvalidOperationException("Unadmitted approximate transform.")
    };

    private static double FromCanonical(ApproximateCatalogEntry64 entry, double value) => entry.Id switch
    {
        "si.radian" or "ratio.power" or "ratio.amplitude" => value,
        "angle.degree" => value * (180d / Math.PI),
        "angle.turn" => value / Math.Tau,
        "log.power-decibel" => 10d * Math.Log10(value),
        "log.amplitude-decibel" => 20d * Math.Log10(value),
        _ => throw new InvalidOperationException("Unadmitted approximate transform.")
    };
}
