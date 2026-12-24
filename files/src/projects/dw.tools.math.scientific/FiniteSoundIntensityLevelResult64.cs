using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Nonpartial outcome of the selected bounded referenced sound intensity level rule.</summary>
public enum FiniteSoundIntensityLevelStatus64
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

/// <summary>Approximate referenced intensity level, ratio and intensity, or a refusal with none
/// of those values. The exact reference and admitted caller identity are input metadata.</summary>
public sealed class FiniteSoundIntensityLevelResult64
{
    internal FiniteSoundIntensityLevelResult64(FiniteSoundIntensityLevelStatus64 status, string ruleId,
        AcousticIntensity referenceIntensity, string? referenceId, double? decibels = null,
        double? ratio = null, double? intensityWattsPerSquareMetre = null)
    {
        Status = status;
        RuleId = ruleId;
        ReferenceIntensity = referenceIntensity;
        ReferenceId = referenceId;
        Decibels = status == FiniteSoundIntensityLevelStatus64.Success ? decibels : null;
        Ratio = status == FiniteSoundIntensityLevelStatus64.Success ? ratio : null;
        IntensityWattsPerSquareMetre = status == FiniteSoundIntensityLevelStatus64.Success
            ? intensityWattsPerSquareMetre : null;
    }

    public FiniteSoundIntensityLevelStatus64 Status { get; }
    public string RuleId { get; }
    public string ProviderId => ManagedBclSpecialFunctionsProvider64.ProviderIdentity;
    public string? ReferenceId { get; }
    public AcousticIntensity ReferenceIntensity { get; }
    public double? Decibels { get; }
    public double? Ratio { get; }
    public double? IntensityWattsPerSquareMetre { get; }
    public bool ErrorBoundGuaranteed => false;

    public bool Succeeded => Status == FiniteSoundIntensityLevelStatus64.Success &&
        ReferenceId is not null && ReferenceIntensity.BaseValue.Numerator.Sign > 0 &&
        Decibels is { } db && Ratio is { } ratio && IntensityWattsPerSquareMetre is { } intensity &&
        double.IsFinite(db) && double.IsFinite(ratio) && double.IsFinite(intensity) &&
        db >= -120d && db <= 120d && ratio >= 1e-12d && ratio <= 1e12d && intensity > 0d;
}
