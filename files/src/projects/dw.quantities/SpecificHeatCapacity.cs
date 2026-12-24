namespace dw.quantities;

/// <summary>Nonnegative specific heat capacity in joules per kilogram kelvin; selected laws require positive input.</summary>
public readonly record struct SpecificHeatCapacity
{
    private static readonly DimensionVector Dimension = new(2, 0, -2, 0, -1, 0, 0, 0);
    private const string Kind = "specific-heat-capacity";

    public SpecificHeatCapacity(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "SpecificHeatCapacity must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>Explicit exact dynamic bridge; provenance is a caller declaration, not authentication.</summary>
    public static SpecificHeatCapacity FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
