namespace dw.quantities;

/// <summary>Exact signed electrical power in watts with caller-declared passive sign convention. Default is typed zero.</summary>
public readonly record struct ElectricalPower
{
    private static readonly DimensionVector Dimension = new(2, 1, -3, 0, 0, 0, 0, 0);
    private const string Kind = "electrical-power";

    public ElectricalPower(ExactRational baseValue) => BaseValue = baseValue;

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static ElectricalPower FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
