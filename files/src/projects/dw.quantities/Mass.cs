namespace dw.quantities;

/// <summary>Nonnegative mass in kilograms; particle laws require positive inertial mass. Default is typed zero.</summary>
public readonly record struct Mass
{
    private static readonly DimensionVector Dimension = new(0, 1, 0, 0, 0, 0, 0, 0);
    private const string Kind = "mass";

    public Mass(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "Mass must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static Mass FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
