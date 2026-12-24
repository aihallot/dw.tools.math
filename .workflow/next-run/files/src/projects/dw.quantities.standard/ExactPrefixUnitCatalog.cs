using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using dw.quantities;

namespace dw.quantities.standard;

/// <summary>
/// Explicit, versioned prefix extension over selected existing exact linear roots.
/// Decimal and binary prefixes are not inferred from display text.
/// </summary>
public static class ExactPrefixUnitCatalog
{
    private static readonly (ExactLinearUnitCatalog Catalog,
        FrozenDictionary<(string RootId, string Prefix), ExactLinearCatalogEntry> Prefixed) data = Build();

    /// <summary>
    /// A finite snapshot, separate from all historical catalogues and SiV1.
    /// Mass uses kilogram as base; information uses byte as base.
    /// </summary>
    public static ExactLinearUnitCatalog V1 => data.Catalog;

    /// <summary>
    /// Resolves an explicitly admitted unprefixed root ID and exact prefix symbol.
    /// No alias, case-folding, compound prefix or implicit profile resolution.
    /// </summary>
    public static bool TryGetPrefixed(string rootId, string prefixSymbol,
        [NotNullWhen(true)] out ExactLinearCatalogEntry? entry)
    {
        ArgumentNullException.ThrowIfNull(rootId);
        ArgumentNullException.ThrowIfNull(prefixSymbol);
        return data.Prefixed.TryGetValue((rootId, prefixSymbol), out entry);
    }

    private static (ExactLinearUnitCatalog Catalog,
        FrozenDictionary<(string RootId, string Prefix), ExactLinearCatalogEntry> Prefixed) Build()
    {
        var roots = new ExactLinearCatalogEntry[]
        {
            Inherited("si.metre", "length"),
            Inherited("si.gram", "mass"),
            Inherited("si.second", "time"),
            Electrochemical("si.ampere", "electric-current"),
            Electrochemical("si.mole", "amount-of-substance"),
            Electrochemical("si.volt", "voltage"),
            Electrochemical("si.ohm", "resistance"),
            Electrochemical("si.watt", "power"),
            SiRoot("si.candela"),
            SiRoot("si.newton"),
            SiRoot("si.joule"),
            SiRoot("si.hertz"),
            SiRoot("si.becquerel"),
            SiRoot("si.radian")
        };
        var byteRoot = Inherited("information.byte", "information");
        var decimalPrefixes = new (string Name, string Symbol, int Exponent)[]
        {
            ("quecto", "q", -30), ("ronto", "r", -27), ("yocto", "y", -24),
            ("zepto", "z", -21), ("atto", "a", -18), ("femto", "f", -15),
            ("pico", "p", -12), ("nano", "n", -9), ("micro", "\u00b5", -6),
            ("milli", "m", -3), ("centi", "c", -2), ("deci", "d", -1),
            ("deca", "da", 1), ("hecto", "h", 2), ("kilo", "k", 3),
            ("mega", "M", 6), ("giga", "G", 9), ("tera", "T", 12),
            ("peta", "P", 15), ("exa", "E", 18), ("zetta", "Z", 21),
            ("yotta", "Y", 24), ("ronna", "R", 27), ("quetta", "Q", 30)
        };
        var binaryPrefixes = new (string Name, string Symbol)[]
        {
            ("kibi", "Ki"), ("mebi", "Mi"), ("gibi", "Gi"), ("tebi", "Ti"),
            ("pebi", "Pi"), ("exbi", "Ei"), ("zebi", "Zi"), ("yobi", "Yi"),
            ("robi", "Ri"), ("quebi", "Qi")
        };
        var entries = new List<ExactLinearCatalogEntry>();
        var prefixed = new Dictionary<(string RootId, string Prefix), ExactLinearCatalogEntry>();
        foreach (var root in roots)
        {
            entries.Add(root);
            foreach (var prefix in decimalPrefixes)
                Add(root, prefix.Name, prefix.Symbol, DecimalFactor(prefix.Exponent), UnitSystem.Si,
                    "si.", "math.rs659.si-prefix");
        }
        // Integral byte multiples only in this selected information policy.
        entries.Add(byteRoot);
        foreach (var prefix in decimalPrefixes)
            if (prefix.Exponent >= 3)
                Add(byteRoot, prefix.Name, prefix.Symbol, DecimalFactor(prefix.Exponent), UnitSystem.Si,
                    "si.", "math.rs659.si-prefix");
        for (var index = 0; index < binaryPrefixes.Length; index++)
        {
            var prefix = binaryPrefixes[index];
            Add(byteRoot, prefix.Name, prefix.Symbol,
                new ExactRational(BigInteger.Pow(1024, index + 1), BigInteger.One),
                UnitSystem.IecBinary, "iec.", "math.rs659.iec-binary-prefix");
        }

        return (new ExactLinearUnitCatalog("math.exact-prefix", "2026-12-prefix-v1", entries),
            prefixed.ToFrozenDictionary());

        void Add(ExactLinearCatalogEntry root, string prefixName, string prefixSymbol,
            ExactRational factor, UnitSystem system, string idNamespace, string provenance)
        {
            var unit = root.Definition;
            var id = idNamespace + prefixName + unit.Name;
            var definition = new UnitDefinition(id, prefixSymbol + unit.Symbol,
                prefixName + unit.Name, system, unit.Dimension, unit.ScaleToBase * factor,
                ExactRational.Zero, UnitTransformKind.Linear);
            var entry = new ExactLinearCatalogEntry(definition, root.QuantityKind, provenance);
            entries.Add(entry);
            prefixed.Add((unit.Id, prefixSymbol), entry);
        }
    }

    private static ExactRational DecimalFactor(int exponent) =>
        exponent < 0
            ? new ExactRational(BigInteger.One, BigInteger.Pow(10, -exponent))
            : new ExactRational(BigInteger.Pow(10, exponent), BigInteger.One);

    private static ExactLinearCatalogEntry Inherited(string id, string kind) =>
        new(InheritedStandardUnitCatalog.All.Single(unit => unit.Id == id),
            kind, "math.rs636.inherited-root");

    private static ExactLinearCatalogEntry Electrochemical(string id, string kind) =>
        new(ElectrochemicalUnitProfile.All.Single(unit => unit.Id == id),
            kind, "math.rs636.electrochemical-root");

    private static ExactLinearCatalogEntry SiRoot(string id) =>
        ExactLinearUnitCatalog.SiV1.Entries.Single(entry => entry.Definition.Id == id);
}
