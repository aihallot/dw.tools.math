namespace dw.quantities;

/// <summary>Exact nonnegative amount concentration in moles per cubic metre of solution; default is typed zero. Constituent identity is a separate caller declaration.</summary>
public readonly record struct AmountConcentration
{
    private static readonly DimensionVector Dimension = new(-3, 0, 0, 0, 0, 1, 0, 0);
    private const string Kind = "amount-concentration";

    public AmountConcentration(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "AmountConcentration must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static AmountConcentration FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
