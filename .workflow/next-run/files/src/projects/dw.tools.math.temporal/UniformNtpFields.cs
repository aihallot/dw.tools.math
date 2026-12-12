namespace Dw.Tools.Math.Temporal;

/// <summary>Explicit signed era and unsigned NTP computational coordinate fields.</summary>
/// <remarks>This is not a raw NTP packet, wire sentinel or leap-aware timestamp.</remarks>
public sealed record UniformNtpFields
{
    public UniformNtpFields(int era, uint seconds, uint fraction)
    {
        Era = era;
        Seconds = seconds;
        Fraction = fraction;
    }

    public int Era { get; }
    public uint Seconds { get; }
    public uint Fraction { get; }
}
