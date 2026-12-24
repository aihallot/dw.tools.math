namespace Dw.Tools.Math.Temporal.Zones;

/// <summary>Explicit local mapping policy; zero and unknown values are not admitted.</summary>
public enum ZoneLocalResolutionPolicy
{
    Strict = 1,
    Earlier = 2,
    Later = 3
}
