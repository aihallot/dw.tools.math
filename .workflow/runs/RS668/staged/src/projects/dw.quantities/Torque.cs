namespace dw.quantities;

/// <summary>Exact signed torque component in newton metres relative to a caller-chosen orientation. Default is typed zero.</summary>
public readonly record struct Torque
{
    private static readonly DimensionVector Dimension = new(2, 1, -2, 0, 0, 0, 0, 0);
    private const string Kind = "torque";

    public Torque(ExactRational baseValue) => BaseValue = baseValue;

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static Torque FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));

    public static Torque operator +(Torque left, Torque right) =>
        new(left.BaseValue + right.BaseValue);

    public static Torque operator -(Torque left, Torque right) =>
        new(left.BaseValue - right.BaseValue);
}
