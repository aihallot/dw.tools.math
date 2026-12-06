using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using dw.quantities;

namespace dw.quantities.standard;

/// <summary>
/// Explicit immutable snapshot of selected exact thermodynamic temperature
/// scales. All conversion inputs and outputs retain their point/interval tag.
/// </summary>
public sealed class ExactTemperatureUnitCatalog
{
    private readonly FrozenDictionary<string, UnitDefinition> byId;

    private ExactTemperatureUnitCatalog(ImmutableArray<UnitDefinition> units)
    {
        Units = units;
        byId = units.ToFrozenDictionary(unit => unit.Id, StringComparer.Ordinal);
    }

    public string CatalogId => "math.exact-temperature";
    public string Version => "2026-12-temperature-v1";
    public string Provenance => "math.rs660.temperature";
    public ImmutableArray<UnitDefinition> Units { get; }

    /// <summary>
    /// Kelvin, Celsius, Fahrenheit and Rankine. The inherited definitions are
    /// unchanged; Rankine adds an exact 5/9 scale with no origin offset.
    /// </summary>
    public static ExactTemperatureUnitCatalog V1 { get; } = new(
        [
            Inherited("si.kelvin"),
            Inherited("si.celsius"),
            Inherited("us.fahrenheit"),
            new UnitDefinition("us.rankine", "degR", "degree Rankine", UnitSystem.UsCustomary,
                DimensionVector.TemperatureDimension, new ExactRational(5, 9),
                ExactRational.Zero, UnitTransformKind.AbsoluteTemperature)
        ]);

    /// <summary>Looks up only the canonical ordinal unit ID in this version.</summary>
    public bool TryGetById(string id, [NotNullWhen(true)] out UnitDefinition? unit)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        if (id.Length > 128)
            throw new ArgumentOutOfRangeException(nameof(id), "Unit identifiers are limited to 128 characters.");
        return byId.TryGetValue(id, out unit);
    }

    /// <summary>
    /// Uses the existing tagged exact conversion route. This ordinary
    /// thermodynamic profile refuses absolute temperatures below zero kelvin;
    /// signed temperature intervals remain valid. No scalar overload.
    /// </summary>
    public TemperatureMeasurement Convert(TemperatureMeasurement value, string sourceId, string targetId)
    {
        if (!TryGetById(sourceId, out var source))
            throw new KeyNotFoundException("Unknown source temperature unit: " + sourceId);
        if (!TryGetById(targetId, out var target))
            throw new KeyNotFoundException("Unknown target temperature unit: " + targetId);

        var baseValue = source.ToBase(value);
        if (baseValue.Kind == TemperatureKind.Absolute && baseValue.Value < ExactRational.Zero)
            throw new ArgumentOutOfRangeException(nameof(value), "Absolute temperature below zero kelvin is outside this profile.");

        return target.FromBase(baseValue);
    }

    private static UnitDefinition Inherited(string id) =>
        InheritedStandardUnitCatalog.All.Single(unit => unit.Id == id);
}
