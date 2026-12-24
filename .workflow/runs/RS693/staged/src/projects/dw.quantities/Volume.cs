namespace dw.quantities;

/// <summary>Nonnegative volume in cubic metres; selected laws may require positivity. Default is typed zero.</summary>
public readonly record struct Volume
{
    private static readonly DimensionVector Dimension = new(3, 0, 0, 0, 0, 0, 0, 0);
    private const string Kind = "volume";

    public Volume(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "Volume must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static Volume FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
