namespace Dw.Tools.Math.Temporal;

/// <summary>Explicit count resolution in the uniform Unix-seconds computational model.</summary>
/// <remarks>Zero and unknown enum values are not admitted units.</remarks>
public enum UnixTimeUnit
{
    Seconds = 1,
    Milliseconds = 2,
    Microseconds = 3,
    Nanoseconds = 4,
}
