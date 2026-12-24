namespace dw.quantities;

/// <summary>Exact signed imaginary impedance component in ohms under the exp(+j omega t) convention. Default is typed zero.</summary>
public readonly record struct Reactance
{
    private static readonly DimensionVector Dimension = new(2, 1, -3, -2, 0, 0, 0, 0);
    private const string Kind = "reactance";

    public Reactance(ExactRational baseValue) => BaseValue = baseValue;

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static Reactance FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
