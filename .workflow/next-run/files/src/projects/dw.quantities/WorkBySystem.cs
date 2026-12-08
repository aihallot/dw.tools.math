namespace dw.quantities;

/// <summary>Signed work delivered by the system in joules.</summary>
public readonly record struct WorkBySystem
{
    private static readonly DimensionVector Dimension = new(2, 1, -2, 0, 0, 0, 0, 0);
    private const string Kind = "work-by-system";

    public WorkBySystem(ExactRational baseValue)
    {
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>Explicit exact dynamic bridge; provenance is a caller declaration, not authentication.</summary>
    public static WorkBySystem FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
