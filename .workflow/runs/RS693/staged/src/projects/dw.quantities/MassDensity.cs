namespace dw.quantities;

/// <summary>Nonnegative mean mass density in kilograms per cubic metre. Default is typed zero.</summary>
public readonly record struct MassDensity
{
    private static readonly DimensionVector Dimension = new(-3, 1, 0, 0, 0, 0, 0, 0);
    private const string Kind = "mass-density";

    public MassDensity(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "MassDensity must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static MassDensity FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
