namespace Dw.Tools.Math.Scientific;

/// <summary>Nonpartial outcome of the selected finite electrical response profile.</summary>
public enum FiniteElectricalResponseStatus64
{
    Success = 1,
    InvalidInput = 2,
    UnsupportedRegime = 3,
    ResourceLimit = 4,
    ConversionRefused = 5,
    OutsideQualifiedRange = 6,
    NonFiniteResult = 7,
    BackendRefused = 8,
    Cancelled = 9
}

/// <summary>One approximate charge/current state, or a refusal with neither value.</summary>
public sealed class FiniteElectricalResponse64
{
    internal FiniteElectricalResponse64(FiniteElectricalResponseStatus64 status, string ruleId,
        double? chargeCoulombs = null, double? currentAmperes = null)
    {
        Status = status;
        RuleId = ruleId;
        ChargeCoulombs = status == FiniteElectricalResponseStatus64.Success ? chargeCoulombs : null;
        CurrentAmperes = status == FiniteElectricalResponseStatus64.Success ? currentAmperes : null;
    }

    public FiniteElectricalResponseStatus64 Status { get; }
    public double? ChargeCoulombs { get; }
    public double? CurrentAmperes { get; }
    public string RuleId { get; }
    public string ProviderId => ManagedBclSpecialFunctionsProvider64.ProviderIdentity;
    public bool ErrorBoundGuaranteed => false;

    public bool Succeeded => Status == FiniteElectricalResponseStatus64.Success &&
        ChargeCoulombs is { } charge && CurrentAmperes is { } current &&
        double.IsFinite(charge) && double.IsFinite(current) &&
        global::System.Math.Abs(charge) <= FiniteElectricalTransient64.ResultLimit &&
        global::System.Math.Abs(current) <= FiniteElectricalTransient64.ResultLimit;
}
