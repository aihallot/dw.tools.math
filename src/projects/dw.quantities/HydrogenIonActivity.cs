namespace dw.quantities;

/// <summary>Exact nonnegative dimensionless hydrogen-ion activity. Logarithmic pH admission is strictly positive; default is typed zero. No activity convention or provenance is inferred.</summary>
public readonly record struct HydrogenIonActivity
{
    private static readonly DimensionVector Dimension = DimensionVector.Scalar;
    private const string Kind = "hydrogen-ion-activity";

    public HydrogenIonActivity(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "HydrogenIonActivity must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static HydrogenIonActivity FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
