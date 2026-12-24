namespace dw.quantities;

/// <summary>Exact nonnegative radioactive activity in becquerels. Default is typed zero.</summary>
public readonly record struct RadioactiveActivity
{
    private static readonly DimensionVector Dimension = new(0, 0, -1, 0, 0, 0, 0, 0);
    private const string Kind = "activity";

    public RadioactiveActivity(ExactRational baseValue)
    {
        if (baseValue < ExactRational.Zero)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "Radioactive activity must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static RadioactiveActivity FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));

    public static RadioactiveActivity operator +(RadioactiveActivity left, RadioactiveActivity right) =>
        new(left.BaseValue + right.BaseValue);

    public static RadioactiveActivity operator -(RadioactiveActivity left, RadioactiveActivity right) =>
        new(left.BaseValue - right.BaseValue);
}
