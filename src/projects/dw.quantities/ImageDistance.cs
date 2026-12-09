namespace dw.quantities;

/// <summary>Signed image distance in metres; positive real and negative virtual image under the selected convention. Default is typed zero; physical-law admission is separate.</summary>
public readonly record struct ImageDistance
{
    private static readonly DimensionVector Dimension = new(1, 0, 0, 0, 0, 0, 0, 0);
    private const string Kind = "image-distance";

    public ImageDistance(ExactRational baseValue)
    {
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>Explicit exact dynamic bridge; provenance is a caller declaration, not authentication.</summary>
    public static ImageDistance FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
