namespace dw.quantities;

/// <summary>Nonnegative area in square metres; selected laws may require positivity. Default is typed zero.</summary>
public readonly record struct Area
{
    private static readonly DimensionVector Dimension = new(2, 0, 0, 0, 0, 0, 0, 0);
    private const string Kind = "area";

    public Area(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "Area must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static Area FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
