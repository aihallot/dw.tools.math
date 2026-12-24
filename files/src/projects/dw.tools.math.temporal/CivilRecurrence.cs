namespace Dw.Tools.Math.Temporal;

/// <summary>An immutable Gregorian civil recurrence rule without an ambient clock or zone.</summary>
public sealed record CivilRecurrence
{
    public CivilRecurrence(CivilDate anchor, RecurrenceFrequency frequency, int step,
        RecurrenceInvalidDatePolicy invalidDatePolicy)
    {
        ArgumentNullException.ThrowIfNull(anchor);
        if (frequency is not (RecurrenceFrequency.Daily or RecurrenceFrequency.Weekly or
            RecurrenceFrequency.Monthly or RecurrenceFrequency.Yearly))
            throw new ArgumentOutOfRangeException(nameof(frequency));
        if (step <= 0)
            throw new ArgumentOutOfRangeException(nameof(step));
        if (invalidDatePolicy is not (RecurrenceInvalidDatePolicy.Clamp or
            RecurrenceInvalidDatePolicy.Skip or RecurrenceInvalidDatePolicy.Reject))
            throw new ArgumentOutOfRangeException(nameof(invalidDatePolicy));
        Anchor = anchor;
        Frequency = frequency;
        Step = step;
        InvalidDatePolicy = invalidDatePolicy;
    }

    public CivilDate Anchor { get; }
    public RecurrenceFrequency Frequency { get; }
    public int Step { get; }
    public RecurrenceInvalidDatePolicy InvalidDatePolicy { get; }
}
