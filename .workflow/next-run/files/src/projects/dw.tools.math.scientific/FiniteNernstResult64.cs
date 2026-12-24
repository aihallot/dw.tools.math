namespace Dw.Tools.Math.Scientific;

/// <summary>Nonpartial outcome of the bounded supplied-quotient Nernst model.</summary>
public enum FiniteNernstStatus64
{
    Success = 1,
    InvalidDeclaration = 2,
    InvalidInput = 3,
    UnsupportedModel = 4,
    ResourceLimit = 5,
    OutsideQualifiedRange = 6,
    ConversionRefused = 7,
    NonFiniteResult = 8,
    BackendRefused = 9,
    Cancelled = 10
}

/// <summary>Finite approximate potential on success; otherwise no numerical result.
/// Retained provenance and convention are caller declarations, not authenticated chemical data.</summary>
public sealed class FiniteNernstResult64
{
    internal FiniteNernstResult64(FiniteNernstStatus64 status, ChemicalDataProvenance? referenceProvenance,
        ChemicalDataProvenance? quotientProvenance, string? conventionId,
        bool equilibriumModelDeclared, double? potentialVolts = null)
    {
        Status = status;
        ReferenceProvenance = referenceProvenance;
        QuotientProvenance = quotientProvenance;
        ConventionId = conventionId;
        EquilibriumModelDeclared = equilibriumModelDeclared;
        PotentialVolts = status == FiniteNernstStatus64.Success && potentialVolts is double value && double.IsFinite(value)
            ? value : null;
    }

    public FiniteNernstStatus64 Status { get; }
    public string RuleId => FiniteNernst64.RuleId;
    public string ModelId => FiniteNernst64.ModelId;
    public ChemicalDataProvenance? ReferenceProvenance { get; }
    public ChemicalDataProvenance? QuotientProvenance { get; }
    public string? ConventionId { get; }
    public bool EquilibriumModelDeclared { get; }
    public double? PotentialVolts { get; }
    public bool ErrorBoundGuaranteed => false;
    public bool Succeeded => Status == FiniteNernstStatus64.Success && PotentialVolts is double value && double.IsFinite(value);
}
