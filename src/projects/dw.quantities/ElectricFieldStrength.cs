namespace dw.quantities;

/// <summary>Exact signed electric field component in volts per metre, with a caller-declared axis. Default is typed zero.</summary>
public readonly record struct ElectricFieldStrength
{
    private static readonly DimensionVector Dimension = new(1, 1, -3, -1, 0, 0, 0, 0);
    private const string Kind = "electric-field-strength";

    public ElectricFieldStrength(ExactRational baseValue) => BaseValue = baseValue;

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static ElectricFieldStrength FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
