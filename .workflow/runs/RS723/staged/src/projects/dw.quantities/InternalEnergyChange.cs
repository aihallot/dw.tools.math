namespace dw.quantities;

/// <summary>Signed internal-energy change in joules.</summary>
public readonly record struct InternalEnergyChange
{
    private static readonly DimensionVector Dimension = new(2, 1, -2, 0, 0, 0, 0, 0);
    private const string Kind = "internal-energy-change";

    public InternalEnergyChange(ExactRational baseValue)
    {
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>Explicit exact dynamic bridge; provenance is a caller declaration, not authentication.</summary>
    public static InternalEnergyChange FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
