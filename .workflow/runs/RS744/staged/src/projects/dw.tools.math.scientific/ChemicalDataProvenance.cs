namespace Dw.Tools.Math.Scientific;

/// <summary>Ordinal, caller-declared chemical entity and versioned data source identity.
/// This value is not a chemical database lookup, authentication, or property accuracy claim.</summary>
public sealed record ChemicalDataProvenance
{
    public ChemicalDataProvenance(string entityId, string sourceId, string sourceVersion)
    {
        QuantityWithStandardUncertainty.RequireStableToken(entityId, nameof(entityId));
        QuantityWithStandardUncertainty.RequireStableToken(sourceId, nameof(sourceId));
        QuantityWithStandardUncertainty.RequireStableToken(sourceVersion, nameof(sourceVersion));
        EntityId = entityId;
        SourceId = sourceId;
        SourceVersion = sourceVersion;
    }

    public string EntityId { get; }
    public string SourceId { get; }
    public string SourceVersion { get; }
}
