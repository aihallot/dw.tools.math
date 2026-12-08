namespace dw.quantities;

/// <summary>Exact signed magnetic flux in webers through one oriented surface, distinct from flux linkage. Default is typed zero.</summary>
public readonly record struct MagneticFlux
{
    private static readonly DimensionVector Dimension = new(2, 1, -2, -1, 0, 0, 0, 0);
    private const string Kind = "magnetic-flux";

    public MagneticFlux(ExactRational baseValue) => BaseValue = baseValue;

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static MagneticFlux FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
