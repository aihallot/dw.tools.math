namespace dw.quantities;

/// <summary>Exact nonnegative capacitance in farads; linear storage laws require positivity. Default is typed zero.</summary>
public readonly record struct Capacitance
{
    private static readonly DimensionVector Dimension = new(-2, -1, 4, 2, 0, 0, 0, 0);
    private const string Kind = "capacitance";

    public Capacitance(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "Capacitance must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static Capacitance FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
