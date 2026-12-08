namespace dw.quantities;

/// <summary>Nonnegative speed magnitude in metres per second. Default is typed zero.</summary>
public readonly record struct Speed
{
    private static readonly DimensionVector Dimension = new(1, 0, -1, 0, 0, 0, 0, 0);
    private const string Kind = "speed";

    public Speed(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "Speed must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static Speed FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
