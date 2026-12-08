namespace dw.quantities;

/// <summary>Signed heat transferred into the system in joules, not stored heat.</summary>
public readonly record struct HeatTransfer
{
    private static readonly DimensionVector Dimension = new(2, 1, -2, 0, 0, 0, 0, 0);
    private const string Kind = "heat-transfer";

    public HeatTransfer(ExactRational baseValue)
    {
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>Explicit exact dynamic bridge; provenance is a caller declaration, not authentication.</summary>
    public static HeatTransfer FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
