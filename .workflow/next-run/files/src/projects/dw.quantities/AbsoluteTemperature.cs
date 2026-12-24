namespace dw.quantities;

/// <summary>Ordinary nonnegative absolute temperature in kelvin; zero is representable.</summary>
public readonly record struct AbsoluteTemperature
{
    private static readonly DimensionVector Dimension = new(0, 0, 0, 0, 1, 0, 0, 0);
    private const string Kind = "absolute-temperature";

    public AbsoluteTemperature(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "AbsoluteTemperature must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>Explicit exact dynamic bridge; provenance is a caller declaration, not authentication.</summary>
    public static AbsoluteTemperature FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));

    /// <summary>Admit an already normalized base-kelvin tagged point; no unit conversion is performed.</summary>
    public static AbsoluteTemperature FromBaseKelvin(TemperatureMeasurement value)
    {
        if (value.Kind != TemperatureKind.Absolute)
            throw new ArgumentException("Expected a tagged absolute base-kelvin measurement.", nameof(value));
        return new(value.Value);
    }

    public TemperatureMeasurement ToBaseKelvin() => TemperatureMeasurement.Absolute(BaseValue);
}
