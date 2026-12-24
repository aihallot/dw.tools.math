namespace dw.quantities;

/// <summary>Signed temperature difference in kelvin; no affine offset.</summary>
public readonly record struct TemperatureInterval
{
    private static readonly DimensionVector Dimension = new(0, 0, 0, 0, 1, 0, 0, 0);
    private const string Kind = "temperature-interval";

    public TemperatureInterval(ExactRational baseValue)
    {
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>Explicit exact dynamic bridge; provenance is a caller declaration, not authentication.</summary>
    public static TemperatureInterval FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));

    /// <summary>Admit an already normalized base-kelvin tagged interval; no unit conversion is performed.</summary>
    public static TemperatureInterval FromBaseKelvin(TemperatureMeasurement value)
    {
        if (value.Kind != TemperatureKind.Interval)
            throw new ArgumentException("Expected a tagged interval base-kelvin measurement.", nameof(value));
        return new(value.Value);
    }

    public TemperatureMeasurement ToBaseKelvin() => TemperatureMeasurement.Interval(BaseValue);
}
