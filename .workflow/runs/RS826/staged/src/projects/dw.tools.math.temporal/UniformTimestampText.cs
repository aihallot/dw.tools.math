using System.Globalization;
using System.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Temporal;

/// <summary>A bounded, exact ISO 8601/RFC 3339-inspired text profile for uniform civil coordinates.</summary>
/// <remarks>Not a standards-conformance or leap-aware UTC adapter. Parsing projects a coordinate, not original offset or lexical provenance.</remarks>
public static class UniformTimestampText
{
    private const int FractionDigits = 9;
    private const int FractionScale = 1000000000;

    /// <summary>Parse an exact timestamp with an explicit scale and mandatory zero marker or numeric offset.</summary>
    public static TemporalInstant ParseExact(string text, string scaleId)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(scaleId);
        if (!string.Equals(scaleId, TemporalInstant.UniformUnixSecondsScaleId, StringComparison.Ordinal))
            throw new ArgumentException("Unsupported temporal scale.", nameof(scaleId));

        if (text.Length is < 20 or > 35 ||
            text[4] != '-' || text[7] != '-' || text[10] != 'T' ||
            text[13] != ':' || text[16] != ':')
            throw InvalidText();

        int year = ReadDigits(text, 0, 4);
        int month = ReadDigits(text, 5, 2);
        int day = ReadDigits(text, 8, 2);
        int hour = ReadDigits(text, 11, 2);
        int minute = ReadDigits(text, 14, 2);
        int second = ReadDigits(text, 17, 2);
        if (hour > 23 || minute > 59 || second > 59)
            throw InvalidText();

        int position = 19;
        var fraction = ExactRational.Zero;
        if (text[position] == '.')
        {
            int start = ++position;
            while (position < text.Length && IsAsciiDigit(text[position]))
                position++;
            int digits = position - start;
            if (digits is < 1 or > FractionDigits)
                throw InvalidText();
            fraction = ExactRational.ParseInvariantDecimal("0" + text.Substring(start - 1, digits + 1));
        }

        int offsetSeconds;
        if (position == text.Length - 1 && text[position] == 'Z')
        {
            offsetSeconds = 0;
        }
        else
        {
            if (text.Length - position != 6 ||
                text[position] is not ('+' or '-') || text[position + 3] != ':')
                throw InvalidText();

            int offsetHours = ReadDigits(text, position + 1, 2);
            int offsetMinutes = ReadDigits(text, position + 4, 2);
            if (offsetHours > 18 || offsetMinutes > 59 ||
                (offsetHours == 18 && offsetMinutes != 0))
                throw InvalidText();

            offsetSeconds = offsetHours * 3600 + offsetMinutes * 60;
            if (text[position] == '-')
            {
                if (offsetSeconds == 0)
                    throw InvalidText();
                offsetSeconds = -offsetSeconds;
            }
        }

        CivilDate date;
        try
        {
            date = new CivilDate(year, month, day);
        }
        catch (ArgumentOutOfRangeException error)
        {
            throw new FormatException("Invalid Gregorian date in uniform timestamp.", error);
        }

        var time = new CivilTime(TemporalExactPolicy.Add(
            new ExactRational(hour * 3600 + minute * 60 + second, 1), fraction));
        return new OffsetCivilDateTime(new CivilDateTime(date, time), new FixedUtcOffset(offsetSeconds))
            .ToInstant(scaleId);
    }

    /// <summary>Render the exact admitted coordinate with a canonical zero marker and at most nine fractional digits.</summary>
    public static string FormatExact(TemporalInstant instant)
    {
        ArgumentNullException.ThrowIfNull(instant);
        var label = OffsetCivilDateTime.FromInstant(instant, new FixedUtcOffset(0)).LocalDateTime;
        var coordinate = label.Time.SecondsOfDay;
        var whole = BigInteger.DivRem(coordinate.Numerator, coordinate.Denominator, out var remainder);
        var fraction = new ExactRational(remainder, coordinate.Denominator);

        // Only invoke the presentation formatter after exact representability is proved.
        if (FractionScale % fraction.Denominator != BigInteger.Zero)
            throw new ArithmeticException("Timestamp fraction is not exactly representable in nine decimal places.");

        int seconds = checked((int)whole);
        string prefix = string.Create(CultureInfo.InvariantCulture,
            $"{label.Date.Year:D4}-{label.Date.Month:D2}-{label.Date.Day:D2}T{seconds / 3600:D2}:{seconds / 60 % 60:D2}:{seconds % 60:D2}");
        if (fraction == ExactRational.Zero)
            return prefix + "Z";

        string decimalText = ExactDecimalFormatter.Format(fraction, FractionDigits, DecimalRoundingMode.TowardZero);
        return prefix + decimalText[1..] + "Z";
    }

    private static bool IsAsciiDigit(char value) => value is >= '0' and <= '9';

    private static int ReadDigits(string text, int start, int count)
    {
        int value = 0;
        for (int i = start; i < start + count; i++)
        {
            char digit = text[i];
            if (!IsAsciiDigit(digit))
                throw InvalidText();
            value = value * 10 + digit - '0';
        }
        return value;
    }

    private static FormatException InvalidText() => new("Invalid strict uniform timestamp text.");
}
