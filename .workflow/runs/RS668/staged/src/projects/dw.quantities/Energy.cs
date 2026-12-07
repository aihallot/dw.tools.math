namespace dw.quantities;

/// <summary>Exact signed energy in joules relative to a caller-chosen reference. Default is typed zero.</summary>
public readonly record struct Energy
{
    private static readonly DimensionVector Dimension = new(2, 1, -2, 0, 0, 0, 0, 0);
    private const string Kind = "energy";

    public Energy(ExactRational baseValue) => BaseValue = baseValue;

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static Energy FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));

    public static Energy operator +(Energy left, Energy right) =>
        new(left.BaseValue + right.BaseValue);

    public static Energy operator -(Energy left, Energy right) =>
        new(left.BaseValue - right.BaseValue);
}
