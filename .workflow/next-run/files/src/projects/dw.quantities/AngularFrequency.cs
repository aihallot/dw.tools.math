namespace dw.quantities;

/// <summary>Exact nonnegative angular frequency in radians per second; selected AC laws require positivity. Default is typed zero.</summary>
public readonly record struct AngularFrequency
{
    private static readonly DimensionVector Dimension = new(0, 0, -1, 0, 0, 0, 0, 0);
    private const string Kind = "angular-frequency";

    public AngularFrequency(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "Angular frequency must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static AngularFrequency FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
