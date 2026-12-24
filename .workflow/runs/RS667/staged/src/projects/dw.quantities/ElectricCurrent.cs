namespace dw.quantities;

/// <summary>Exact signed electric current in amperes. Default is typed zero.</summary>
public readonly record struct ElectricCurrent
{
    private static readonly DimensionVector Dimension = new(0, 0, 0, 1, 0, 0, 0, 0);
    private const string Kind = "electric-current";

    public ElectricCurrent(ExactRational baseValue) => BaseValue = baseValue;

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static ElectricCurrent FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));

    public static ElectricCurrent operator +(ElectricCurrent left, ElectricCurrent right) =>
        new(left.BaseValue + right.BaseValue);

    public static ElectricCurrent operator -(ElectricCurrent left, ElectricCurrent right) =>
        new(left.BaseValue - right.BaseValue);

    public static Voltage operator *(ElectricCurrent current, Resistance resistance) =>
        new(current.BaseValue * resistance.BaseValue);
}
