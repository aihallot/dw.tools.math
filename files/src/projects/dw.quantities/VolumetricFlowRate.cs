namespace dw.quantities;

/// <summary>Nonnegative volumetric throughput in cubic metres per second; not signed net flux or mass flow. Default is typed zero.</summary>
public readonly record struct VolumetricFlowRate
{
    private static readonly DimensionVector Dimension = new(3, 0, -1, 0, 0, 0, 0, 0);
    private const string Kind = "volumetric-flow-rate";

    public VolumetricFlowRate(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "VolumetricFlowRate must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static VolumetricFlowRate FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
