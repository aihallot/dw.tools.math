using dw.quantities;

namespace Dw.Tools.Math.Temporal;

/// <summary>An exact coordinate within a civil day, not the elapsed duration of a zoned day.</summary>
public sealed record CivilTime
{
    public CivilTime(ExactRational secondsOfDay)
    {
        TemporalExactPolicy.Admit(secondsOfDay);
        if (secondsOfDay.Numerator.Sign < 0 ||
            TemporalExactPolicy.Compare(secondsOfDay, new ExactRational(86400, 1)) >= 0)
            throw new ArgumentOutOfRangeException(nameof(secondsOfDay), "Civil seconds of day must be in [0,86400).");
        SecondsOfDay = secondsOfDay;
    }

    public ExactRational SecondsOfDay { get; }
}
