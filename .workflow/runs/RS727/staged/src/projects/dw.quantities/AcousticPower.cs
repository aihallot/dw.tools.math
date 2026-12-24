namespace dw.quantities;

/// <summary>Nonnegative average acoustic power in watts; distinct from electrical or dissipated power. Default is typed zero.</summary>
public readonly record struct AcousticPower
{
    private static readonly DimensionVector Dimension = new(2, 1, -3, 0, 0, 0, 0, 0);
    private const string Kind = "acoustic-power";

    public AcousticPower(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "AcousticPower must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>Explicit exact dynamic bridge; provenance is a caller declaration, not authentication.</summary>
    public static AcousticPower FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
