namespace dw.quantities;

/// <summary>Signed focal length in metres; the finite thin-lens model requires nonzero focal length. Default is typed zero; physical-law admission is separate.</summary>
public readonly record struct FocalLength
{
    private static readonly DimensionVector Dimension = new(1, 0, 0, 0, 0, 0, 0, 0);
    private const string Kind = "focal-length";

    public FocalLength(ExactRational baseValue)
    {
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>Explicit exact dynamic bridge; provenance is a caller declaration, not authentication.</summary>
    public static FocalLength FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
