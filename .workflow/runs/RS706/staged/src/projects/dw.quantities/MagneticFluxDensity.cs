namespace dw.quantities;

/// <summary>Exact signed magnetic flux density component in teslas, with a caller-declared axis. Default is typed zero.</summary>
public readonly record struct MagneticFluxDensity
{
    private static readonly DimensionVector Dimension = new(0, 1, -2, -1, 0, 0, 0, 0);
    private const string Kind = "magnetic-flux-density";

    public MagneticFluxDensity(ExactRational baseValue) => BaseValue = baseValue;

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static MagneticFluxDensity FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
