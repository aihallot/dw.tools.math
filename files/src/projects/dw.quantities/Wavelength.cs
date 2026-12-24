namespace dw.quantities;

/// <summary>Exact nonnegative wavelength in metres. A periodic-wave law requires strictly positive wavelength; default is typed zero.</summary>
public readonly record struct Wavelength
{
    private static readonly DimensionVector Dimension = new(1, 0, 0, 0, 0, 0, 0, 0);
    private const string Kind = "wavelength";

    public Wavelength(ExactRational baseValue)
    {
        if (baseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(baseValue), "Wavelength must be nonnegative.");
        BaseValue = baseValue;
    }

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, Dimension);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static Wavelength FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(quantity, Dimension, Kind, declaredKind, provenance));
}
