namespace dw.quantities;

/// <summary>Signed system entropy change in joules per kelvin; the representation alone establishes no process model.</summary>
public readonly record struct EntropyChange
{
    private static readonly DimensionVector Dimension = new(2, 1, -2, 0, -1, 0, 0, 0);
    private const string Kind = "entropy-change";

    public EntropyChange(ExactRational baseValue)
    {
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>Explicit exact dynamic bridge; provenance is a caller declaration, not authentication.</summary>
    public static EntropyChange FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
