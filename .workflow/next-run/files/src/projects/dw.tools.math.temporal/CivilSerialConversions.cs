using System.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Temporal;

/// <summary>Exact rational civil serial coordinates in bounded OLE and Excel date-system profiles.</summary>
/// <remarks>These are civil labels, not instants, binary64 interchange, workbook parsing or provider conformance.</remarks>
public static class CivilSerialConversions
{
    private const int OperationBits = 4096;
    private const int SecondsPerDay = 86400;
    private static readonly CivilDate OleOrigin = new(1899, 12, 30);
    private static readonly CivilDate OleMinimumDate = new(100, 1, 1);
    private static readonly CivilDate Excel1900Origin = new(1899, 12, 31);
    private static readonly CivilDate Excel1900MinimumDate = new(1900, 1, 1);
    private static readonly CivilDate Excel1900March = new(1900, 3, 1);
    private static readonly CivilDate Excel1904Origin = new(1904, 1, 1);

    /// <summary>Decode OLE's signed integer displacement and absolute fractional clock.</summary>
    public static CivilDateTime FromOleExact(ExactRational serial)
    {
        TemporalExactPolicy.Admit(serial);
        if (TemporalExactPolicy.Compare(serial, new ExactRational(-657435, 1)) <= 0 ||
            TemporalExactPolicy.Compare(serial, new ExactRational(2958466, 1)) >= 0)
            throw new ArgumentOutOfRangeException(nameof(serial), "OLE serial is outside the admitted civil range.");

        var whole = BigInteger.DivRem(serial.Numerator, serial.Denominator, out var remainder);
        return Decode(OleOrigin, checked((int)whole),
            new ExactRational(BigInteger.Abs(remainder), serial.Denominator));
    }

    /// <summary>Encode an OLE civil label canonically; origin-day fractions use the nonnegative serial.</summary>
    public static ExactRational ToOleCanonicalExact(CivilDateTime civil)
    {
        ArgumentNullException.ThrowIfNull(civil);
        if (civil.Date.DayNumber < OleMinimumDate.DayNumber)
            throw new ArgumentOutOfRangeException(nameof(civil), "Civil date is outside the admitted OLE range.");

        int days = civil.Date.DayNumber - OleOrigin.DayNumber;
        return Encode(civil, days, days < 0);
    }

    /// <summary>Decode a civil serial with a mandatory Excel date system; the 1900 phantom day refuses.</summary>
    public static CivilDateTime FromExcelExact(ExactRational serial, ExcelDateSystem system)
    {
        var origin = GetExcelOrigin(system);
        TemporalExactPolicy.Admit(serial);
        int minimum = system == ExcelDateSystem.Excel1900 ? 1 : 0;
        int maximumExclusive = system == ExcelDateSystem.Excel1900 ? 2958466 : 2957004;
        if (TemporalExactPolicy.Compare(serial, new ExactRational(minimum, 1)) < 0 ||
            TemporalExactPolicy.Compare(serial, new ExactRational(maximumExclusive, 1)) >= 0)
            throw new ArgumentOutOfRangeException(nameof(serial), "Excel serial is outside the admitted date-system range.");

        var whole = BigInteger.DivRem(serial.Numerator, serial.Denominator, out var remainder);
        int days = checked((int)whole);
        if (system == ExcelDateSystem.Excel1900)
        {
            if (days == 60)
                throw new ArgumentOutOfRangeException(nameof(serial), "Excel's fictional 1900 leap day has no Gregorian civil label.");
            if (days > 60)
                days--;
        }

        return Decode(origin, days, new ExactRational(remainder, serial.Denominator));
    }

    /// <summary>Encode a Gregorian civil label in the explicitly selected Excel date system.</summary>
    public static ExactRational ToExcelExact(CivilDateTime civil, ExcelDateSystem system)
    {
        ArgumentNullException.ThrowIfNull(civil);
        var origin = GetExcelOrigin(system);
        var minimumDate = system == ExcelDateSystem.Excel1900 ? Excel1900MinimumDate : Excel1904Origin;
        if (civil.Date.DayNumber < minimumDate.DayNumber)
            throw new ArgumentOutOfRangeException(nameof(civil), "Civil date is outside the admitted Excel date-system range.");

        int days = civil.Date.DayNumber - origin.DayNumber;
        if (system == ExcelDateSystem.Excel1900 && civil.Date.DayNumber >= Excel1900March.DayNumber)
            days++;

        return Encode(civil, days, false);
    }

    private static CivilDate GetExcelOrigin(ExcelDateSystem system) => system switch
    {
        ExcelDateSystem.Excel1900 => Excel1900Origin,
        ExcelDateSystem.Excel1904 => Excel1904Origin,
        _ => throw new ArgumentOutOfRangeException(nameof(system), "Unsupported Excel date system."),
    };

    private static CivilDateTime Decode(CivilDate origin, int days, ExactRational fraction)
    {
        var seconds = ExactRationalBudget.Multiply(fraction, new ExactRational(SecondsPerDay, 1), OperationBits);
        return new CivilDateTime(origin.AddDays(days), new CivilTime(seconds));
    }

    private static ExactRational Encode(CivilDateTime civil, int days, bool negativeFraction)
    {
        var fraction = ExactRationalBudget.Multiply(civil.Time.SecondsOfDay,
            new ExactRational(negativeFraction ? -1 : 1, SecondsPerDay), OperationBits);
        return TemporalExactPolicy.Admit(ExactRationalBudget.Add(new ExactRational(days, 1), fraction, OperationBits));
    }
}
