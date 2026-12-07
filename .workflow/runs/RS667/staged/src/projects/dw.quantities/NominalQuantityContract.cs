namespace dw.quantities;

/// <summary>Shared nominal admission checks; arithmetic stays in the exact kernel.</summary>
internal static class NominalQuantityContract
{
    internal static ExactRational RequireBridge(
        Quantity quantity, DimensionVector expectedDimension, string expectedKind,
        string declaredKind, string provenance)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(declaredKind);
        ArgumentException.ThrowIfNullOrWhiteSpace(provenance);
        if (quantity.Dimension != expectedDimension)
            throw new ArgumentException("Quantity dimension does not match the nominal contract.", nameof(quantity));
        if (!string.Equals(declaredKind, expectedKind, StringComparison.Ordinal))
            throw new ArgumentException("Declared quantity kind does not match the nominal contract.", nameof(declaredKind));
        return quantity.Value;
    }
}
