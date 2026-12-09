namespace Dw.Tools.Math.Scientific;

/// <summary>Nonpartial outcome of the selected bounded forward real Snell rule.</summary>
public enum FiniteSnellStatus64
{
    Success = 1,
    InvalidInput = 2,
    ResourceLimit = 3,
    OutsideQualifiedRange = 4,
    ConversionRefused = 5,
    NearCritical = 6,
    TotalInternalReflection = 7,
    NonFiniteResult = 8,
    BackendRefused = 9,
    Cancelled = 10
}

/// <summary>One approximate principal transmitted angle in radians and its sine, or a refusal with neither value.</summary>
public sealed class FiniteSnellResult64
{
    internal FiniteSnellResult64(FiniteSnellStatus64 status, double? transmittedSine = null,
        double? transmittedRadians = null)
    {
        Status = status;
        TransmittedSine = status == FiniteSnellStatus64.Success ? transmittedSine : null;
        TransmittedRadians = status == FiniteSnellStatus64.Success ? transmittedRadians : null;
    }

    public FiniteSnellStatus64 Status { get; }
    public string RuleId => FiniteSnellRefraction64.RuleId;
    public string SineProviderId => ManagedBclSpecialFunctionsProvider64.ProviderIdentity;
    public string InverseProviderId => FiniteSnellRefraction64.InverseProviderIdentity;
    public double? TransmittedSine { get; }
    public double? TransmittedRadians { get; }
    public bool ErrorBoundGuaranteed => false;

    public bool Succeeded => Status == FiniteSnellStatus64.Success &&
        TransmittedSine is { } sine && TransmittedRadians is { } radians &&
        double.IsFinite(sine) && double.IsFinite(radians) &&
        sine >= 0d && sine < 1d - FiniteSnellRefraction64.CriticalGuard &&
        radians >= 0d && radians <= global::System.Math.PI / 2d;
}
