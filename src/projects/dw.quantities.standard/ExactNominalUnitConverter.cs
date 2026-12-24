using dw.quantities;

namespace dw.quantities.standard;

/// <summary>
/// Explicit exact conversion between seven nominal quantity kinds and units
/// in the two admitted Math-owned linear catalogue snapshots. The selected
/// snapshot and ordinal canonical unit ID are mandatory in both directions.
/// No catalogue fallback, inferred kind, approximate or affine conversion.
/// </summary>
public static class ExactNominalUnitConverter
{
    public static Resistance ResistanceFromUnit(
        ExactRational value, ExactLinearUnitCatalog catalogue, string unitId) =>
        FromUnit<Resistance>(value, catalogue, unitId, Resistance.FromQuantity);

    public static ElectricCurrent ElectricCurrentFromUnit(
        ExactRational value, ExactLinearUnitCatalog catalogue, string unitId) =>
        FromUnit<ElectricCurrent>(value, catalogue, unitId, ElectricCurrent.FromQuantity);

    public static Voltage VoltageFromUnit(
        ExactRational value, ExactLinearUnitCatalog catalogue, string unitId) =>
        FromUnit<Voltage>(value, catalogue, unitId, Voltage.FromQuantity);

    public static Energy EnergyFromUnit(
        ExactRational value, ExactLinearUnitCatalog catalogue, string unitId) =>
        FromUnit<Energy>(value, catalogue, unitId, Energy.FromQuantity);

    public static Frequency FrequencyFromUnit(
        ExactRational value, ExactLinearUnitCatalog catalogue, string unitId) =>
        FromUnit<Frequency>(value, catalogue, unitId, Frequency.FromQuantity);

    public static RadioactiveActivity RadioactiveActivityFromUnit(
        ExactRational value, ExactLinearUnitCatalog catalogue, string unitId) =>
        FromUnit<RadioactiveActivity>(value, catalogue, unitId, RadioactiveActivity.FromQuantity);

    public static PlaneAngle PlaneAngleFromUnit(
        ExactRational value, ExactLinearUnitCatalog catalogue, string unitId) =>
        FromUnit<PlaneAngle>(value, catalogue, unitId, PlaneAngle.FromQuantity);

    public static ExactRational ToUnit(
        Resistance value, ExactLinearUnitCatalog catalogue, string unitId) =>
        Present(value.ToQuantity(), "resistance", catalogue, unitId);

    public static ExactRational ToUnit(
        ElectricCurrent value, ExactLinearUnitCatalog catalogue, string unitId) =>
        Present(value.ToQuantity(), "electric-current", catalogue, unitId);

    public static ExactRational ToUnit(
        Voltage value, ExactLinearUnitCatalog catalogue, string unitId) =>
        Present(value.ToQuantity(), "voltage", catalogue, unitId);

    public static ExactRational ToUnit(
        Energy value, ExactLinearUnitCatalog catalogue, string unitId) =>
        Present(value.ToQuantity(), "energy", catalogue, unitId);

    public static ExactRational ToUnit(
        Frequency value, ExactLinearUnitCatalog catalogue, string unitId) =>
        Present(value.ToQuantity(), "frequency", catalogue, unitId);

    public static ExactRational ToUnit(
        RadioactiveActivity value, ExactLinearUnitCatalog catalogue, string unitId) =>
        Present(value.ToQuantity(), "activity", catalogue, unitId);

    public static ExactRational ToUnit(
        PlaneAngle value, ExactLinearUnitCatalog catalogue, string unitId) =>
        Present(value.ToQuantity(), "plane-angle", catalogue, unitId);

    private static T FromUnit<T>(
        ExactRational value, ExactLinearUnitCatalog catalogue, string unitId,
        Func<Quantity, string, string, T> construct)
    {
        var entry = Resolve(catalogue, unitId);
        var definition = entry.Definition;
        var quantity = new Quantity(definition.ToBase(value), definition.Dimension);
        // Reuse the nominal type's own dimension, kind, provenance and domain checks.
        return construct(quantity, entry.QuantityKind, entry.Provenance);
    }

    private static ExactRational Present(
        Quantity quantity, string expectedKind, ExactLinearUnitCatalog catalogue, string unitId)
    {
        var entry = Resolve(catalogue, unitId);
        if (!string.Equals(entry.QuantityKind, expectedKind, StringComparison.Ordinal) ||
            entry.Definition.Dimension != quantity.Dimension)
            throw new ArgumentException("Selected unit does not match the nominal quantity kind and dimension.", nameof(unitId));

        return entry.Definition.FromBase(quantity.Value);
    }

    private static ExactLinearCatalogEntry Resolve(ExactLinearUnitCatalog catalogue, string unitId)
    {
        ArgumentNullException.ThrowIfNull(catalogue);
        // Identity/version labels alone cannot authenticate a caller-created snapshot.
        if (!ReferenceEquals(catalogue, ExactLinearUnitCatalog.SiV1) &&
            !ReferenceEquals(catalogue, ExactPrefixUnitCatalog.V1))
            throw new ArgumentException("Only the selected built-in exact SI and prefix snapshots are admitted.", nameof(catalogue));

        if (!catalogue.TryGetById(unitId, out var entry))
            throw new KeyNotFoundException("Unknown canonical unit ID in the selected snapshot: " + unitId);

        return entry;
    }
}
