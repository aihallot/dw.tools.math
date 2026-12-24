namespace Dw.Tools.Math.Temporal;

/// <summary>Ordinal identity of a caller-selected policy snapshot.</summary>
public sealed record CivilYearPolicyIdentity
{
    public CivilYearPolicyIdentity(CivilYearPolicyKind kind, string policyId, string version)
    {
        if (kind is not (CivilYearPolicyKind.Academic or CivilYearPolicyKind.Fiscal))
            throw new ArgumentOutOfRangeException(nameof(kind));
        ArgumentNullException.ThrowIfNull(policyId);
        ArgumentNullException.ThrowIfNull(version);
        if (string.IsNullOrWhiteSpace(policyId))
            throw new ArgumentException("Policy identity must not be blank.", nameof(policyId));
        if (string.IsNullOrWhiteSpace(version))
            throw new ArgumentException("Version must not be blank.", nameof(version));
        Kind = kind;
        PolicyId = policyId;
        Version = version;
    }

    public CivilYearPolicyKind Kind { get; }
    public string PolicyId { get; }
    public string Version { get; }
}
