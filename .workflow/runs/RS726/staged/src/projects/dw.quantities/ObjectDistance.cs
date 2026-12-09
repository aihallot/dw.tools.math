namespace dw.quantities;

/// <summary>Nonnegative real object distance in metres; the selected thin-lens law requires strictly positive distance. Default is typed zero; physical-law admission is separate.</summary>
public readonly record struct ObjectDistance
{
    private static readonly DimensionVector Dimension = new(1, 0, 0, 0, 0, 0, 0, 0);
    private const string Kind = "object-distance";

    public ObjectDistance(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "ObjectDistance must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>Explicit exact dynamic bridge; provenance is a caller declaration, not authentication.</summary>
    public static ObjectDistance FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
