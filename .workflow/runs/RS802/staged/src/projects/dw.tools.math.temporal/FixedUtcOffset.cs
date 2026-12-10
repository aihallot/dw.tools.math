namespace Dw.Tools.Math.Temporal;

/// <summary>An integral-second fixed offset, not a named zone. Default is zero.</summary>
public readonly record struct FixedUtcOffset
{
    public FixedUtcOffset(int seconds)
    {
        if (seconds is < -64800 or > 64800)
            throw new ArgumentOutOfRangeException(nameof(seconds), "Fixed offset must be within +/-64800 seconds.");
        Seconds = seconds;
    }

    public int Seconds { get; }
}
