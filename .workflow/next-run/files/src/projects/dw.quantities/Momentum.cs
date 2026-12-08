namespace dw.quantities;

/// <summary>Signed linear momentum component in kilogram metres per second along a caller-selected axis. Default is typed zero.</summary>
public readonly record struct Momentum
{
    private static readonly DimensionVector Dimension = new(1, 1, -1, 0, 0, 0, 0, 0);
    private const string Kind = "momentum";

    public Momentum(ExactRational baseValue) => BaseValue = baseValue;

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static Momentum FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
