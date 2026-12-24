namespace dw.quantities;

/// <summary>Nonnegative tangential traction magnitude in pascals; not normal pressure. Default is typed zero.</summary>
public readonly record struct ShearStress
{
    private static readonly DimensionVector Dimension = new(-1, 1, -2, 0, 0, 0, 0, 0);
    private const string Kind = "shear-stress";

    public ShearStress(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "ShearStress must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static ShearStress FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
