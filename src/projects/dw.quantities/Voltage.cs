namespace dw.quantities;

/// <summary>Exact signed electric potential difference in volts. Default is typed zero.</summary>
public readonly record struct Voltage
{
    private static readonly DimensionVector Dimension = new(2, 1, -3, -1, 0, 0, 0, 0);
    private const string Kind = "voltage";

    public Voltage(ExactRational baseValue) => BaseValue = baseValue;

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static Voltage FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));

    public static Voltage operator +(Voltage left, Voltage right) =>
        new(left.BaseValue + right.BaseValue);

    public static Voltage operator -(Voltage left, Voltage right) =>
        new(left.BaseValue - right.BaseValue);

    public static ElectricCurrent operator /(Voltage voltage, Resistance resistance) =>
        new(voltage.BaseValue / resistance.BaseValue);

    public static Resistance operator /(Voltage voltage, ElectricCurrent current) =>
        new(voltage.BaseValue / current.BaseValue);
}
