namespace dw.quantities;

/// <summary>Signed net force component in newtons along a caller-selected axis. Default is typed zero.</summary>
public readonly record struct Force
{
    private static readonly DimensionVector Dimension = new(1, 1, -2, 0, 0, 0, 0, 0);
    private const string Kind = "force";

    public Force(ExactRational baseValue) => BaseValue = baseValue;

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static Force FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
