using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.Json;

namespace dw.quantities;

/// <summary>Independent bounded canonical UTF-8 transport for normalized exact rationals.</summary>
public static class ExactRationalWireCodec
{
    private const string Version = "math-rational/1";
    private const int MaximumUtf8Bytes = 16384;
    private const int MaximumMagnitudeDigits = 256;
    private static readonly BigInteger MagnitudeLimit = BigInteger.Pow(10, MaximumMagnitudeDigits);

    /// <summary>Writes the canonical v1 envelope; oversized components are refused.</summary>
    public static byte[] Encode(ExactRational value)
    {
        if (BigInteger.Abs(value.Numerator) >= MagnitudeLimit ||
            value.Denominator <= BigInteger.Zero || value.Denominator >= MagnitudeLimit)
            throw new ArgumentException("Exact rational exceeds the v1 numeral budget.", nameof(value));

        return Encoding.UTF8.GetBytes(
            "{\"version\":\"" + Version + "\",\"numerator\":\"" +
            value.Numerator.ToString(CultureInfo.InvariantCulture) + "\",\"denominator\":\"" +
            value.Denominator.ToString(CultureInfo.InvariantCulture) + "\"}");
    }

    /// <summary>Accepts only canonical normalized v1 bytes; invalid input raises FormatException.</summary>
    public static ExactRational Decode(ReadOnlyMemory<byte> utf8)
    {
        if (utf8.IsEmpty || utf8.Length > MaximumUtf8Bytes)
            throw new FormatException("Invalid rational wire byte length.");
        // The entire admitted grammar is ASCII and never needs JSON escapes.
        // This rejects malformed UTF-8, BOM and escaped spellings before parsing.
        foreach (var b in utf8.Span)
            if (b >= 128 || b == (byte)'\\')
                throw new FormatException("Noncanonical rational wire character.");

        try
        {
            using var document = JsonDocument.Parse(utf8, new JsonDocumentOptions { MaxDepth = 8 });
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object || ReadString(root, "version") != Version)
                throw new FormatException("Unknown rational wire envelope.");

            var numerator = ParseComponent(ReadString(root, "numerator"), allowNegative: true);
            var denominator = ParseComponent(ReadString(root, "denominator"), allowNegative: false);
            if (denominator <= BigInteger.Zero)
                throw new FormatException("Rational wire denominator must be positive.");

            var result = new ExactRational(numerator, denominator);
            if (result.Numerator != numerator || result.Denominator != denominator ||
                !utf8.Span.SequenceEqual(Encode(result)))
                throw new FormatException("Noncanonical rational wire bytes.");
            return result;
        }
        catch (JsonException error)
        {
            throw new FormatException("Malformed rational wire JSON.", error);
        }
    }

    private static string ReadString(JsonElement root, string name)
    {
        if (!root.TryGetProperty(name, out var item) || item.ValueKind != JsonValueKind.String)
            throw new FormatException("Missing rational wire string: " + name);
        return item.GetString()!;
    }

    private static BigInteger ParseComponent(string text, bool allowNegative)
    {
        var negative = text.Length > 0 && text[0] == '-';
        var digits = text.AsSpan(negative ? 1 : 0);
        if ((negative && !allowNegative) || digits.IsEmpty || digits.Length > MaximumMagnitudeDigits ||
            (digits[0] == '0' && (negative || digits.Length != 1)))
            throw new FormatException("Noncanonical rational wire integer.");
        foreach (var digit in digits)
            if (digit is < '0' or > '9')
                throw new FormatException("Rational wire components require decimal integer strings.");

        if (!BigInteger.TryParse(text, NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out var result))
            throw new FormatException("Invalid rational wire integer.");
        return result;
    }
}
