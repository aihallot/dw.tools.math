namespace Dw.Tools.Math.Temporal.Zones;

/// <summary>Exact syntactic identity of immutable zone rule data; construction does not admit a source.</summary>
public sealed record ZoneRulesetIdentity
{
    public ZoneRulesetIdentity(string datasetId, string version, string contentSha256)
    {
        ValidateToken(datasetId, nameof(datasetId));
        ValidateToken(version, nameof(version));
        ValidateDigest(contentSha256, nameof(contentSha256));
        DatasetId = datasetId;
        Version = version;
        ContentSha256 = contentSha256;
    }

    public string DatasetId { get; }
    public string Version { get; }
    public string ContentSha256 { get; }

    internal static bool IsTokenCharacter(char value) =>
        value is >= 'A' and <= 'Z' or >= 'a' and <= 'z' or >= '0' and <= '9' or '.' or '_' or '-' or '+';

    internal static void ValidateToken(string value, string parameter)
    {
        ArgumentNullException.ThrowIfNull(value, parameter);
        if (value.Length is < 1 or > 128 || !value.All(IsTokenCharacter))
            throw new ArgumentException("Expected a bounded ordinal ASCII authority token.", parameter);
    }

    internal static void ValidateDigest(string value, string parameter)
    {
        ArgumentNullException.ThrowIfNull(value, parameter);
        if (value.Length != 64 || !value.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f'))
            throw new ArgumentException("Expected a lowercase SHA-256 digest.", parameter);
    }
}
