using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Nonpartial outcome of the selected bounded approximate pH model.</summary>
public enum FinitePhStatus64
{
    Success = 1,
    InvalidInput = 2,
    ResourceLimit = 3,
    OutsideQualifiedRange = 4,
    ConversionRefused = 5,
    NonFiniteResult = 6,
    BackendRefused = 7,
    Cancelled = 8
}

/// <summary>Approximate pH on success, otherwise no numerical result. Provenance, convention and
/// optional exact reference are caller-declared input metadata, not authenticated material data.</summary>
public sealed class FinitePhResult64
{
    internal FinitePhResult64(FinitePhStatus64 status, string ruleId, string modelId,
        ChemicalDataProvenance? provenance, string? activityConventionId,
        AmountConcentration? referenceConcentration, double? ph = null)
    {
        Status = status;
        RuleId = ruleId;
        ModelId = modelId;
        Provenance = provenance;
        ActivityConventionId = activityConventionId;
        ReferenceConcentration = referenceConcentration;
        Ph = status == FinitePhStatus64.Success ? ph : null;
    }

    public FinitePhStatus64 Status { get; }
    public string RuleId { get; }
    public string ModelId { get; }
    public ChemicalDataProvenance? Provenance { get; }
    public string? ActivityConventionId { get; }
    public AmountConcentration? ReferenceConcentration { get; }
    public double? Ph { get; }
    public bool ErrorBoundGuaranteed => false;
    public bool Succeeded => Status == FinitePhStatus64.Success && Ph is { } value && double.IsFinite(value);
}
