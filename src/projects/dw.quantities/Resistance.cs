namespace dw.quantities;

/// <summary>Exact nonnegative passive electrical resistance in ohms. Default is typed zero.</summary>
public readonly record struct Resistance
{
    private static readonly DimensionVector Dimension = new(2, 1, -3, -2, 0, 0, 0, 0);
    private const string Kind = "resistance";

    public Resistance(ExactRational baseValue)
    {
        if (baseValue < ExactRational.Zero)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "Passive resistance must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static Resistance FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));

    public static Resistance operator +(Resistance left, Resistance right) =>
        new(left.BaseValue + right.BaseValue);

    public static Resistance operator -(Resistance left, Resistance right) =>
        new(left.BaseValue - right.BaseValue);

    public static Voltage operator *(Resistance resistance, ElectricCurrent current) =>
        new(resistance.BaseValue * current.BaseValue);
}
