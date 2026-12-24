namespace dw.quantities;

/// <summary>Signed dimensionless transverse magnification; negative inverted, positive upright in the selected model. Default is typed zero; physical-law admission is separate.</summary>
public readonly record struct TransverseMagnification
{
    private static readonly DimensionVector Dimension = new(0, 0, 0, 0, 0, 0, 0, 0);
    private const string Kind = "transverse-magnification";

    public TransverseMagnification(ExactRational baseValue)
    {
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>Explicit exact dynamic bridge; provenance is a caller declaration, not authentication.</summary>
    public static TransverseMagnification FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
