namespace dw.quantities;

/// <summary>Exact signed linked magnetic flux in webers, with caller-declared coil orientation. Default is typed zero.</summary>
public readonly record struct FluxLinkage
{
    private static readonly DimensionVector Dimension = new(2, 1, -2, -1, 0, 0, 0, 0);
    private const string Kind = "flux-linkage";

    public FluxLinkage(ExactRational baseValue) => BaseValue = baseValue;

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static FluxLinkage FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
