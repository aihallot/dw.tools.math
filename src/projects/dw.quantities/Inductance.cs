namespace dw.quantities;

/// <summary>Exact nonnegative self-inductance in henries; linear storage laws require positivity. Default is typed zero.</summary>
public readonly record struct Inductance
{
    private static readonly DimensionVector Dimension = new(2, 1, -2, -2, 0, 0, 0, 0);
    private const string Kind = "inductance";

    public Inductance(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "Inductance must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static Inductance FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
