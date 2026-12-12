namespace Dw.Tools.Math.Temporal.Zones;

/// <summary>Exact identity of the versioned CLDR Windows mapping projection, distinct from rule data.</summary>
public sealed record WindowsZoneMappingIdentity
{
    public WindowsZoneMappingIdentity(string version, string mappingTzdbVersion, string contentSha256)
    {
        ZoneRulesetIdentity.ValidateToken(version, nameof(version));
        ZoneRulesetIdentity.ValidateToken(mappingTzdbVersion, nameof(mappingTzdbVersion));
        ZoneRulesetIdentity.ValidateDigest(contentSha256, nameof(contentSha256));
        Version = version;
        MappingTzdbVersion = mappingTzdbVersion;
        ContentSha256 = contentSha256;
    }

    public string Version { get; }
    public string MappingTzdbVersion { get; }
    public string ContentSha256 { get; }
}
