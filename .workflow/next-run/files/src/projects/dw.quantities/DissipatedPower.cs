namespace dw.quantities;

/// <summary>Exact nonnegative dissipated power in watts. Default is typed zero.</summary>
public readonly record struct DissipatedPower
{
    private static readonly DimensionVector Dimension = new(2, 1, -3, 0, 0, 0, 0, 0);
    private const string Kind = "dissipated-power";

    public DissipatedPower(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "Dissipated power must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static DissipatedPower FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
