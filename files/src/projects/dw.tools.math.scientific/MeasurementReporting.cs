using System.Globalization;
using System.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Exact input and explicit rounded presentation; never a measurement uncertainty claim.</summary>
public sealed class MeasurementReport
{
    internal MeasurementReport(ExactRational originalValue, ExactRational roundedValue, string lexeme,
        int decimalResolutionPower10, int? significantFigures, DecimalRoundingMode rounding)
    {
        OriginalValue = originalValue;
        RoundedValue = roundedValue;
        Lexeme = lexeme;
        DecimalResolutionPower10 = decimalResolutionPower10;
        SignificantFigures = significantFigures;
        Rounding = rounding;
    }

    public ExactRational OriginalValue { get; }
    public ExactRational RoundedValue { get; }
    public string Lexeme { get; }

    /// <summary>The displayed resolution is 10 raised to this signed power.</summary>
    public int DecimalResolutionPower10 { get; }

    /// <summary>Explicit requested significant figures, or null for a decimal-place request.</summary>
    public int? SignificantFigures { get; }
    public DecimalRoundingMode Rounding { get; }
}

/// <summary>
/// Bounded invariant reporting over ExactDecimalFormatter. Input magnitude uses at most
/// 4096 bits per normalized operand; internal exact scaling is bounded to 8192 bits.
/// Significant-figure reporting admits nonzero input decimal orders from -100 to 100;
/// a rounding carry may produce order 101. Zero requires explicit decimal places.
/// </summary>
public static class MeasurementReporting
{
    private const int OperandBits = 4096;
    private const int ScalingBits = 8192;

    public static MeasurementReport ReportDecimalPlaces(ExactRational value, int decimalPlaces,
        DecimalRoundingMode rounding)
    {
        if (decimalPlaces is < 0 or > ExactDecimalFormatter.MaximumDecimalPlaces)
            throw new ArgumentOutOfRangeException(nameof(decimalPlaces));
        RequireInput(value, rounding);
        var trimmed = ExactDecimalFormatter.Format(value, decimalPlaces, rounding);
        var lexeme = PadFixedPlaces(trimmed, decimalPlaces);
        return new(value, ExactRational.ParseInvariantDecimal(trimmed), lexeme, -decimalPlaces, null, rounding);
    }

    public static MeasurementReport ReportSignificantFigures(ExactRational value, int significantFigures,
        DecimalRoundingMode rounding)
    {
        if (significantFigures is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(significantFigures));
        RequireInput(value, rounding);
        if (value.Numerator.IsZero)
            throw new ArgumentException("Zero requires explicit decimal resolution.", nameof(value));

        int order = DecimalOrder(value);
        int mantissaPlaces = significantFigures - 1;
        var normalized = Scale(value, -order);
        var roundedText = ExactDecimalFormatter.Format(normalized, mantissaPlaces, rounding);
        var roundedMantissa = ExactRational.ParseInvariantDecimal(roundedText);
        var ten = new ExactRational(10, 1);
        if (roundedMantissa.Abs() >= ten)
        {
            // The single original rounding already produced the carry; normalize it exactly.
            roundedMantissa = Scale(roundedMantissa, -1);
            roundedText = roundedMantissa.Numerator.Sign < 0 ? "-1" : "1";
            order++;
        }

        var mantissaText = PadFixedPlaces(roundedText, mantissaPlaces);
        int resolutionPower = order - mantissaPlaces;
        string lexeme = resolutionPower is <= 0 and >= -ExactDecimalFormatter.MaximumDecimalPlaces
            ? RenderFixed(mantissaText, order)
            : mantissaText + "E" + order.ToString("+0;-0;0", CultureInfo.InvariantCulture);
        return new(value, Scale(roundedMantissa, order), lexeme, resolutionPower, significantFigures, rounding);
    }

    private static void RequireInput(ExactRational value, DecimalRoundingMode rounding)
    {
        if (!Enum.IsDefined(rounding))
            throw new ArgumentOutOfRangeException(nameof(rounding));
        if (BigInteger.Abs(value.Numerator).GetBitLength() > OperandBits ||
            value.Denominator.GetBitLength() > OperandBits)
            throw new ArithmeticException("Reporting input exceeds the normalized 4096-bit operand budget.");
    }

    private static int DecimalOrder(ExactRational value)
    {
        var numerator = BigInteger.Abs(value.Numerator);
        var denominator = value.Denominator;
        int candidate = numerator.ToString(CultureInfo.InvariantCulture).Length -
            denominator.ToString(CultureInfo.InvariantCulture).Length;
        if (candidate is < -100 or > 101)
            throw new ArgumentOutOfRangeException(nameof(value), "Significant-figure decimal order outside [-100,100].");
        bool atLeast = candidate >= 0
            ? numerator >= denominator * BigInteger.Pow(10, candidate)
            : numerator * BigInteger.Pow(10, -candidate) >= denominator;
        int order = atLeast ? candidate : candidate - 1;
        if (order is < -100 or > 100)
            throw new ArgumentOutOfRangeException(nameof(value), "Significant-figure decimal order outside [-100,100].");
        return order;
    }

    private static ExactRational Scale(ExactRational value, int power)
    {
        var tenPower = BigInteger.Pow(10, System.Math.Abs(power));
        var scale = power >= 0
            ? new ExactRational(tenPower, BigInteger.One)
            : new ExactRational(BigInteger.One, tenPower);
        return ExactRationalBudget.Multiply(value, scale, ScalingBits);
    }

    private static string PadFixedPlaces(string trimmed, int places)
    {
        if (places == 0)
            return trimmed;
        int point = trimmed.IndexOf('.');
        return point < 0
            ? trimmed + "." + new string('0', places)
            : trimmed + new string('0', places - (trimmed.Length - point - 1));
    }

    private static string RenderFixed(string mantissa, int order)
    {
        bool negative = mantissa.StartsWith("-", StringComparison.Ordinal);
        string sign = negative ? "-" : "";
        string digits = (negative ? mantissa[1..] : mantissa).Replace(".", "", StringComparison.Ordinal);
        int point = order + 1;
        if (point <= 0)
            return sign + "0." + new string('0', -point) + digits;
        return point == digits.Length
            ? sign + digits
            : sign + digits.Insert(point, ".");
    }
}
