namespace dw.quantities;

/// <summary>Nonnegative length magnitude in metres; its physical role is declared by the selected law. Default is typed zero.</summary>
public readonly record struct Distance
{
    private static readonly DimensionVector Dimension = new(1, 0, 0, 0, 0, 0, 0, 0);
    private const string Kind = "distance";

    public Distance(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "Distance must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static Distance FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
