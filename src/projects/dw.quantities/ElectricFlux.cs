namespace dw.quantities;

/// <summary>Exact signed flux of the electric field in volt metres through an oriented surface. Default is typed zero.</summary>
public readonly record struct ElectricFlux
{
    private static readonly DimensionVector Dimension = new(3, 1, -3, -1, 0, 0, 0, 0);
    private const string Kind = "electric-flux";

    public ElectricFlux(ExactRational baseValue) => BaseValue = baseValue;

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static ElectricFlux FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
