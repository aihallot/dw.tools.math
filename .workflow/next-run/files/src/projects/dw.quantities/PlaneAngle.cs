namespace dw.quantities;

/// <summary>Exact signed plane angle in radians, without wrapping or an irrational conversion. Default is typed zero.</summary>
public readonly record struct PlaneAngle
{
    private const string Kind = "plane-angle";

    public PlaneAngle(ExactRational baseValue) => BaseValue = baseValue;

    public ExactRational BaseValue { get; }

    public Quantity ToQuantity() => new(BaseValue, DimensionVector.Scalar);

    /// <summary>
    /// Admits an exact dynamic value with the required dimension and ordinal kind.
    /// Provenance is a nonblank caller declaration, not authentication or stored metadata.
    /// </summary>
    public static PlaneAngle FromQuantity(Quantity quantity, string declaredKind, string provenance) =>
        new(NominalQuantityContract.RequireBridge(
            quantity, DimensionVector.Scalar, Kind, declaredKind, provenance));

    public static PlaneAngle operator +(PlaneAngle left, PlaneAngle right) =>
        new(left.BaseValue + right.BaseValue);

    public static PlaneAngle operator -(PlaneAngle left, PlaneAngle right) =>
        new(left.BaseValue - right.BaseValue);
}
