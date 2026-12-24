namespace dw.quantities;

/// <summary>Nonnegative normal compressive pressure magnitude in pascals; not signed gauge pressure or shear. Default is typed zero.</summary>
public readonly record struct Pressure
{
    private static readonly DimensionVector Dimension = new(-1, 1, -2, 0, 0, 0, 0, 0);
    private const string Kind = "pressure";

    public Pressure(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "Pressure must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static Pressure FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
