using System.Buffers;
using System.Text;
using System.Text.Json;
using dw.quantities;

namespace dw.quantities.standard;

/// <summary>
/// Exact base magnitude and explicit presentation identity. Kind is caller-supplied,
/// never inferred from dimension. The codec validates admission at its boundary.
/// </summary>
public sealed record ExactQuantityWireValue(
    Quantity BaseQuantity,
    string CatalogueId,
    string CatalogueVersion,
    string Profile,
    string PresentationUnitId,
    string Kind);

/// <summary>Independent canonical UTF-8 quantity transport for admitted linear units.</summary>
public static class ExactQuantityWireCodec
{
    private const string Version = "math-quantity/1";
    private const int MaximumUtf8Bytes = 16384;
    private const int MaximumIdentifierCharacters = 128;
    private const int MaximumExponent = 64;

    /// <summary>Writes exact base magnitude, not presentation magnitude.</summary>
    public static byte[] Encode(ExactQuantityWireValue value)
    {
        ArgumentNullException.ThrowIfNull(value);
        Validate(value);
        var rational = ExactRationalWireCodec.Encode(value.BaseQuantity.Value);
        var buffer = new ArrayBufferWriter<byte>();
        using (var writer = new Utf8JsonWriter(buffer))
        {
            writer.WriteStartObject();
            writer.WriteString("version", Version);
            writer.WritePropertyName("base");
            writer.WriteRawValue(rational.AsSpan(), skipInputValidation: false);
            writer.WriteStartArray("dimensions");
            foreach (var exponent in Exponents(value.BaseQuantity.Dimension))
                writer.WriteNumberValue(exponent);
            writer.WriteEndArray();
            writer.WriteString("catalogue", value.CatalogueId);
            writer.WriteString("catalogueVersion", value.CatalogueVersion);
            writer.WriteString("profile", value.Profile);
            writer.WriteString("unit", value.PresentationUnitId);
            writer.WriteString("kind", value.Kind);
            writer.WriteEndObject();
            writer.Flush();
        }
        if (buffer.WrittenCount > MaximumUtf8Bytes)
            throw new ArgumentException("Quantity wire byte budget exceeded.", nameof(value));
        return buffer.WrittenSpan.ToArray();
    }

    /// <summary>Accepts only canonical v1 bytes and fully validated presentation identity.</summary>
    public static ExactQuantityWireValue Decode(ReadOnlyMemory<byte> utf8)
    {
        if (utf8.IsEmpty || utf8.Length > MaximumUtf8Bytes)
            throw new FormatException("Invalid quantity wire byte length.");
        // All admitted tokens are ASCII and do not require escape sequences.
        foreach (var b in utf8.Span)
            if (b >= 128 || b == (byte)'\\')
                throw new FormatException("Noncanonical quantity wire character.");

        try
        {
            using var document = JsonDocument.Parse(utf8, new JsonDocumentOptions { MaxDepth = 8 });
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object || ReadString(root, "version") != Version)
                throw new FormatException("Unknown quantity wire envelope.");
            if (!root.TryGetProperty("base", out var rational) || rational.ValueKind != JsonValueKind.Object)
                throw new FormatException("Missing quantity wire base envelope.");
            var exact = ExactRationalWireCodec.Decode(Encoding.UTF8.GetBytes(rational.GetRawText()));
            if (!root.TryGetProperty("dimensions", out var dimensions) ||
                dimensions.ValueKind != JsonValueKind.Array || dimensions.GetArrayLength() != 8)
                throw new FormatException("Quantity wire requires eight dimensional exponents.");
            var exponents = new int[8];
            var index = 0;
            foreach (var exponent in dimensions.EnumerateArray())
            {
                if (exponent.ValueKind != JsonValueKind.Number ||
                    !exponent.TryGetInt32(out var number) || number is < -MaximumExponent or > MaximumExponent)
                    throw new FormatException("Invalid quantity wire dimension exponent.");
                exponents[index++] = number;
            }
            var dimension = new DimensionVector(exponents[0], exponents[1], exponents[2], exponents[3],
                exponents[4], exponents[5], exponents[6], exponents[7]);
            var value = new ExactQuantityWireValue(new Quantity(exact, dimension),
                ReadString(root, "catalogue"), ReadString(root, "catalogueVersion"),
                ReadString(root, "profile"), ReadString(root, "unit"), ReadString(root, "kind"));
            // Encode validates the complete semantic identity, then compares the closed
            // canonical shape (including property order, duplicate/unknown fields and whitespace).
            if (!utf8.Span.SequenceEqual(Encode(value)))
                throw new FormatException("Noncanonical quantity wire bytes.");
            return value;
        }
        catch (JsonException error)
        {
            throw new FormatException("Malformed quantity wire JSON.", error);
        }
        catch (ArgumentException error)
        {
            throw new FormatException("Invalid quantity wire identity or magnitude.", error);
        }
    }

    private static string ReadString(JsonElement root, string name)
    {
        if (!root.TryGetProperty(name, out var item) || item.ValueKind != JsonValueKind.String)
            throw new FormatException("Missing quantity wire string: " + name);
        return item.GetString()!;
    }

    private static bool IsToken(string? text)
    {
        if (string.IsNullOrEmpty(text) || text.Length > MaximumIdentifierCharacters)
            return false;
        foreach (var ch in text)
            if (!(ch is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or >= '0' and <= '9' or '.' or '-' or '_'))
                return false;
        return true;
    }

    private static int[] Exponents(DimensionVector d) =>
        [d.Length, d.Mass, d.Time, d.ElectricCurrent, d.Temperature,
         d.AmountOfSubstance, d.LuminousIntensity, d.Information];

    private static void Validate(ExactQuantityWireValue value)
    {
        if (!IsToken(value.CatalogueId) || !IsToken(value.CatalogueVersion) ||
            !IsToken(value.Profile) || !IsToken(value.PresentationUnitId) || !IsToken(value.Kind))
            throw new ArgumentException("Invalid quantity wire stable token.", nameof(value));
        var dimension = value.BaseQuantity.Dimension;
        if (Exponents(dimension).Any(n => n is < -MaximumExponent or > MaximumExponent))
            throw new ArgumentException("Quantity wire dimension budget exceeded.", nameof(value));

        UnitSystem? system = value.Profile switch
        {
            "si" => UnitSystem.Si,
            "metric-international" => UnitSystem.MetricInternational,
            "us-customary" => UnitSystem.UsCustomary,
            "british-imperial" => UnitSystem.BritishImperial,
            "australian-culinary" => UnitSystem.AustralianCulinary,
            "iec-binary" => UnitSystem.IecBinary,
            _ => null
        };
        if (system is null)
            throw new ArgumentException("Unknown quantity wire profile.", nameof(value));

        UnitDefinition? unit = null;
        bool found = value.CatalogueId switch
        {
            "math.standard" when value.CatalogueVersion == StandardUnitCatalog.CatalogVersion =>
                StandardUnitCatalog.TryGetById(value.PresentationUnitId, out unit),
            "math.inherited-standard" when value.CatalogueVersion == InheritedStandardUnitCatalog.Version =>
                InheritedStandardUnitCatalog.TryGetById(value.PresentationUnitId, out unit),
            "math.si-electrochemical" when value.CatalogueVersion == ElectrochemicalUnitProfile.ProfileVersion =>
                ElectrochemicalUnitProfile.TryGetById(value.PresentationUnitId, out unit),
            _ => false
        };
        if (!found || unit is null ||
            !string.Equals(unit.Id, value.PresentationUnitId, StringComparison.Ordinal) ||
            unit.System != system.Value || unit.Dimension != dimension ||
            unit.TransformKind != UnitTransformKind.Linear || unit.OffsetToBase != ExactRational.Zero ||
            unit.ScaleToBase <= ExactRational.Zero || dimension == DimensionVector.TemperatureDimension)
            throw new ArgumentException("Unadmitted quantity wire catalogue, unit, dimension or transform.", nameof(value));

        if (value.Kind != "unknown" &&
            (value.Kind != "mass" || dimension != DimensionVector.MassDimension))
            throw new ArgumentException("Unadmitted quantity wire kind.", nameof(value));
    }
}
