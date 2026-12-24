namespace dw.quantities;

/// <summary>Exact nonnegative ordinary frequency in hertz. Default is typed zero.</summary>
public readonly record struct Frequency
{
    private static readonly DimensionVector Dimension = new(0, 0, -1, 0, 0, 0, 0, 0);
    private const string Kind = "frequency";

    public Frequency(ExactRational baseValue)
    {
        if (baseValue < ExactRational.Zero)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "Frequency must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static Frequency FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));

    public static Frequency operator +(Frequency left, Frequency right) =>
        new(left.BaseValue + right.BaseValue);

    public static Frequency operator -(Frequency left, Frequency right) =>
        new(left.BaseValue - right.BaseValue);
}
