namespace dw.quantities;

/// <summary>Nonnegative dynamic viscosity in pascal seconds; the selected Newtonian model requires positivity. Default is typed zero.</summary>
public readonly record struct DynamicViscosity
{
    private static readonly DimensionVector Dimension = new(-1, 1, -1, 0, 0, 0, 0, 0);
    private const string Kind = "dynamic-viscosity";

    public DynamicViscosity(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "DynamicViscosity must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static DynamicViscosity FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
