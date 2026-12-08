namespace dw.quantities;

/// <summary>Nonnegative heat capacity in joules per kelvin; selected laws require positive input.</summary>
public readonly record struct HeatCapacity
{
    private static readonly DimensionVector Dimension = new(2, 1, -2, 0, -1, 0, 0, 0);
    private const string Kind = "heat-capacity";

    public HeatCapacity(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "HeatCapacity must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>Explicit exact dynamic bridge; provenance is a caller declaration, not authentication.</summary>
    public static HeatCapacity FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
