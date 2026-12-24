namespace dw.quantities;

/// <summary>Nonnegative shear-rate magnitude in reciprocal seconds; not ordinary frequency. Default is typed zero.</summary>
public readonly record struct ShearRate
{
    private static readonly DimensionVector Dimension = new(0, 0, -1, 0, 0, 0, 0, 0);
    private const string Kind = "shear-rate";

    public ShearRate(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "ShearRate must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static ShearRate FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
