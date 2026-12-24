namespace dw.quantities;

/// <summary>Exact nonnegative represented molar mass in kilograms per mole. Default zero is a typed sentinel, not a valid material reference.</summary>
public readonly record struct MolarMass
{
    private static readonly DimensionVector Dimension = new(0, 1, 0, 0, 0, -1, 0, 0);
    private const string Kind = "molar-mass";

    public MolarMass(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "MolarMass must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static MolarMass FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
