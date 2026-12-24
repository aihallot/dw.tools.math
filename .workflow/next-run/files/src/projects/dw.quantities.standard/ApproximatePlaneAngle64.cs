namespace dw.quantities.standard;

/// <summary>
/// Explicitly approximate signed plane angle in radians under the selected
/// binary64 catalogue policy. Default is valid zero. No implicit exact bridge,
/// arithmetic operators, angle wrapping or certified error enclosure.
/// </summary>
public readonly record struct ApproximatePlaneAngle64
{
    private const string RadianId = "si.radian";

    private ApproximatePlaneAngle64(double radians) => Radians = radians;

    public double Radians { get; }

    public string CatalogId => ApproximateUnitCatalog64.V1.CatalogId;
    public string CatalogVersion => ApproximateUnitCatalog64.V1.Version;
    public string PolicyId => ApproximateUnitCatalog64.V1.PolicyId;
    public bool ErrorBoundGuaranteed => false;

    /// <summary>
    /// Explicit source unit ID in the selected approximate angle catalogue.
    /// The catalogue checks the source kind, input and normalized output domain.
    /// </summary>
    public static ApproximatePlaneAngle64 FromUnit(double value, string sourceId) =>
        new(ApproximateUnitCatalog64.V1.Convert(value, sourceId, RadianId).Value);

    /// <summary>Convert the stored radians under the same explicit policy.</summary>
    public ApproximateUnitConversion64 ToUnit(string targetId) =>
        ApproximateUnitCatalog64.V1.Convert(Radians, RadianId, targetId);
}
