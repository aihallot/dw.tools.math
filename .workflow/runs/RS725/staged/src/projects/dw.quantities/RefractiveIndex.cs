namespace dw.quantities;

/// <summary>Exact nonnegative real refractive-index representation. Selected physical laws impose their own positive domain; default is typed zero.</summary>
public readonly record struct RefractiveIndex
{
    private static readonly DimensionVector Dimension = DimensionVector.Scalar;
    private const string Kind = "refractive-index";

    public RefractiveIndex(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "RefractiveIndex must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static RefractiveIndex FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
