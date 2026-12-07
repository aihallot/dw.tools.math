namespace dw.quantities;

/// <summary>Exact signed dimensionless scalar, distinct from a plane angle or a declared ratio kind. Default is typed zero.</summary>
public readonly record struct DimensionlessScalar
{
    private const string Kind = "scalar";

    public DimensionlessScalar(ExactRational baseValue) => BaseValue = baseValue;

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, DimensionVector.Scalar);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static DimensionlessScalar FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(
            quantity, DimensionVector.Scalar, Kind, declaredKind, provenance));

    public static DimensionlessScalar operator +(DimensionlessScalar left, DimensionlessScalar right) =>
        new(left.BaseValue + right.BaseValue);

    public static DimensionlessScalar operator -(DimensionlessScalar left, DimensionlessScalar right) =>
        new(left.BaseValue - right.BaseValue);
}
