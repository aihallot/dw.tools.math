namespace dw.quantities;

/// <summary>Nonnegative average acoustic intensity magnitude in watts per square metre; not sound pressure or logarithmic level. Default is typed zero.</summary>
public readonly record struct AcousticIntensity
{
    private static readonly DimensionVector Dimension = new(0, 1, -3, 0, 0, 0, 0, 0);
    private const string Kind = "acoustic-intensity";

    public AcousticIntensity(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "AcousticIntensity must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>Explicit exact dynamic bridge; provenance is a caller declaration, not authentication.</summary>
    public static AcousticIntensity FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
