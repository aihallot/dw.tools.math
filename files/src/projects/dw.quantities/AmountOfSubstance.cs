namespace dw.quantities;

/// <summary>Exact nonnegative amount of specified entities in moles; default is typed zero. Entity identity is a separate caller declaration.</summary>
public readonly record struct AmountOfSubstance
{
    private static readonly DimensionVector Dimension = new(0, 0, 0, 0, 0, 1, 0, 0);
    private const string Kind = "amount-of-substance";

    public AmountOfSubstance(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "AmountOfSubstance must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static AmountOfSubstance FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
