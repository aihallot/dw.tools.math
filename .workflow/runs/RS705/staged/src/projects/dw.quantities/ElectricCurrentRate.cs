namespace dw.quantities;

/// <summary>Exact signed electric current change per unit time in amperes per second. Default is typed zero.</summary>
public readonly record struct ElectricCurrentRate
{
    private static readonly DimensionVector Dimension = new(0, 0, -1, 1, 0, 0, 0, 0);
    private const string Kind = "electric-current-rate";

    public ElectricCurrentRate(ExactRational baseValue) => BaseValue = baseValue;

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static ElectricCurrentRate FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
