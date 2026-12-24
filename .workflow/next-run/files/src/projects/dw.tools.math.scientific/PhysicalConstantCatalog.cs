using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Scientific origin, independently of the represented numerical uncertainty.</summary>
public enum PhysicalConstantClassification
{
    ExactDefining = 1,
    ExactDerived = 2,
    MeasuredEstimate = 3
}

/// <summary>A finite, version-pinned physical constant; unit text is descriptive, not a unit identifier.</summary>
public sealed class PhysicalConstantDescriptor
{
    internal PhysicalConstantDescriptor(string id, PhysicalConstantClassification classification,
        QuantityWithStandardUncertainty measurement, string sourceId, string sourceEdition,
        string sourceReference, string unitText, string? condition,
        ImmutableArray<string> factorIds)
    {
        Id = id;
        Classification = classification;
        Measurement = measurement;
        SourceId = sourceId;
        SourceEdition = sourceEdition;
        SourceReference = sourceReference;
        UnitText = unitText;
        Condition = condition;
        FactorIds = factorIds;
    }

    public string Id { get; }
    public PhysicalConstantClassification Classification { get; }
    public QuantityWithStandardUncertainty Measurement { get; }
    public string SourceId { get; }
    public string SourceEdition { get; }
    public string SourceReference { get; }
    public string UnitText { get; }
    public string? Condition { get; }

    /// <summary>Ordered exact defining-constant identities for derived rows; empty otherwise.</summary>
    public ImmutableArray<string> FactorIds { get; }
}

/// <summary>
/// Seven SI defining constants, three CODATA 2022 reported estimates and two exact derived products.
/// No external CODATA covariance, independence assumption, dynamic source lookup or generic unit
/// resolution is supplied by this catalog. Reported digits are exact representations, not exact
/// physical values for measured estimates.
/// </summary>
public static class PhysicalConstantCatalog
{
    private const string SiSourceId = "si-2018-resolution-1";
    private const string SiEdition = "26th CGPM Resolution 1 (2018), effective 2019-05-20";
    private const string SiReference = "https://www.bipm.org/en/committees/cg/cgpm/26-2018/resolution-1";
    private const string CodataSourceId = "codata-2022-sp961";
    private const string CodataEdition = "2022 CODATA adjustment, NIST SP 961, May 2024";
    private const string CodataReference = "https://physics.nist.gov/cuu/pdf/wall_2022.pdf";

    /// <summary>The immutable roster in the pinned reference order.</summary>
    public static ImmutableArray<PhysicalConstantDescriptor> All { get; } = Build();

    private static readonly FrozenDictionary<string, PhysicalConstantDescriptor> ById =
        All.ToFrozenDictionary(row => row.Id, StringComparer.Ordinal);

    /// <summary>Resolves an ordinal, case-sensitive constant ID; unknown IDs refuse.</summary>
    public static PhysicalConstantDescriptor GetById(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        if (id.Length > 128)
            throw new ArgumentOutOfRangeException(nameof(id), "Constant IDs are limited to 128 characters.");
        return ById.TryGetValue(id, out var descriptor)
            ? descriptor
            : throw new KeyNotFoundException("Unknown physical constant ID: " + id);
    }

    private static ImmutableArray<PhysicalConstantDescriptor> Build()
    {
        var caesium = Define("si.caesium-frequency", new ExactRational(9192631770L, 1),
            new DimensionVector(0, 0, -1, 0, 0, 0, 0, 0), "frequency", "Hz",
            "unperturbed ground-state hyperfine transition of caesium-133");
        var light = Define("si.speed-of-light", new ExactRational(299792458, 1),
            new DimensionVector(1, 0, -1, 0, 0, 0, 0, 0), "speed", "m s^-1", "in vacuum");
        var planck = Define("si.planck", new ExactRational(662607015, BigInteger.Pow(10, 42)),
            new DimensionVector(2, 1, -1, 0, 0, 0, 0, 0), "action", "J s");
        var charge = Define("si.elementary-charge", new ExactRational(1602176634, BigInteger.Pow(10, 28)),
            new DimensionVector(0, 0, 1, 1, 0, 0, 0, 0), "electric-charge", "C");
        var boltzmann = Define("si.boltzmann", new ExactRational(1380649, BigInteger.Pow(10, 29)),
            new DimensionVector(2, 1, -2, 0, -1, 0, 0, 0), "energy-per-temperature", "J K^-1");
        var avogadro = Define("si.avogadro", new ExactRational(602214076 * BigInteger.Pow(10, 15), BigInteger.One),
            new DimensionVector(0, 0, 0, 0, 0, -1, 0, 0), "reciprocal-amount", "mol^-1");
        var luminous = Define("si.luminous-efficacy", new ExactRational(683, 1),
            new DimensionVector(-2, -1, 3, 0, 0, 0, 1, 0), "luminous-efficacy", "lm W^-1",
            "monochromatic radiation of frequency 540e12 Hz");
        var gravitation = Estimate("codata.gravitation",
            new ExactRational(667430, BigInteger.Pow(10, 16)), new ExactRational(15, BigInteger.Pow(10, 16)),
            new DimensionVector(3, -1, -2, 0, 0, 0, 0, 0), "gravitation-constant", "m^3 kg^-1 s^-2");
        var fineStructure = Estimate("codata.fine-structure",
            new ExactRational(72973525643L, BigInteger.Pow(10, 13)), new ExactRational(11, BigInteger.Pow(10, 13)),
            DimensionVector.Scalar, "fine-structure-constant", "1");
        var permeability = Estimate("codata.vacuum-permeability",
            new ExactRational(125663706127L, BigInteger.Pow(10, 17)), new ExactRational(20, BigInteger.Pow(10, 17)),
            new DimensionVector(1, 1, -2, -2, 0, 0, 0, 0), "magnetic-permeability", "N A^-2");
        var gas = Derive("si.molar-gas-constant", avogadro, boltzmann,
            "molar-gas-constant", "J mol^-1 K^-1");
        var faraday = Derive("si.faraday-constant", avogadro, charge,
            "faraday-constant", "C mol^-1");
        return [caesium, light, planck, charge, boltzmann, avogadro, luminous,
            gravitation, fineStructure, permeability, gas, faraday];
    }

    private static PhysicalConstantDescriptor Define(string id, ExactRational value,
        DimensionVector dimension, string kind, string unit, string? condition = null) =>
        new(id, PhysicalConstantClassification.ExactDefining,
            Measure(new Quantity(value, dimension), ExactRational.Zero, kind, SiSourceId, SiEdition, SiReference),
            SiSourceId, SiEdition, SiReference, unit, condition, []);

    private static PhysicalConstantDescriptor Estimate(string id, ExactRational value, ExactRational uncertainty,
        DimensionVector dimension, string kind, string unit) =>
        new(id, PhysicalConstantClassification.MeasuredEstimate,
            Measure(new Quantity(value, dimension), uncertainty, kind, CodataSourceId, CodataEdition, CodataReference),
            CodataSourceId, CodataEdition, CodataReference, unit, null, []);

    private static PhysicalConstantDescriptor Derive(string id, PhysicalConstantDescriptor left,
        PhysicalConstantDescriptor right, string kind, string unit)
    {
        // Only the two fixed products of defining constants call this helper.
        var value = left.Measurement.Value.Multiply(right.Measurement.Value);
        return new(id, PhysicalConstantClassification.ExactDerived,
            Measure(value, ExactRational.Zero, kind, SiSourceId, SiEdition, SiReference),
            SiSourceId, SiEdition, SiReference, unit, null, [left.Id, right.Id]);
    }

    private static QuantityWithStandardUncertainty Measure(Quantity value, ExactRational uncertainty,
        string kind, string sourceId, string edition, string reference) =>
        new(value, new Quantity(uncertainty, value.Dimension), kind, sourceId + " | " + edition + " | " + reference);
}
