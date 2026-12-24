using dw.quantities;

namespace dw.quantities.standard;

/// <summary>
/// Explicit Math-owned snapshot of selected imperial and US customary
/// linear units with exact metric comparison roots.
/// </summary>
public static class ExactImperialUnitCatalog
{
    public static ExactLinearUnitCatalog V1 { get; } = Build();

    private static ExactLinearUnitCatalog Build()
    {
        // Keep inherited definitions, systems and presentation identities.
        var entries = new List<ExactLinearCatalogEntry>
        {
            Inherited("si.metre", "length"),
            Inherited("si.square-metre", "area"),
            Inherited("si.kilogram", "mass"),
            Inherited("si.cubic-metre", "volume"),
            Inherited("metric.litre", "volume"),
            Inherited("si.metre-per-second", "speed"),
            Inherited("imperial.inch", "length"),
            Inherited("imperial.foot", "length"),
            Inherited("imperial.yard", "length"),
            Inherited("imperial.mile", "length"),
            Inherited("imperial.square-foot", "area"),
            Inherited("imperial.acre", "area"),
            Inherited("imperial.pound", "mass"),
            Inherited("imperial.ounce", "mass"),
            Inherited("imperial.gallon", "volume"),
            Inherited("imperial.pint", "volume"),
            Inherited("us.gallon", "volume"),
            Inherited("us.pint", "volume"),
            Inherited("us.cup", "volume"),
            Inherited("us.tablespoon", "volume"),
            Inherited("us.teaspoon", "volume"),
            Inherited("us.mile-per-hour", "speed")
        };
        // Derive only explicitly selected units from exact inherited roots.
        // No locale selection, dry-volume equivalence or implicit alias lookup.
        Add("imperial.pound", "imperial.stone", "st", "stone", UnitSystem.BritishImperial,
            new ExactRational(14, 1), "math.rs660.uk-1985");
        Add("imperial.pound", "imperial.long-ton", "imp-ton", "imperial long ton", UnitSystem.BritishImperial,
            new ExactRational(2240, 1), "math.rs660.uk-1985");
        Add("imperial.pound", "us.short-ton", "US-tn", "US short ton", UnitSystem.UsCustomary,
            new ExactRational(2000, 1), "math.rs660.nist-hb44-2024");
        Add("imperial.gallon", "imperial.quart", "imp-qt", "imperial quart", UnitSystem.BritishImperial,
            new ExactRational(1, 4), "math.rs660.uk-1985");
        Add("imperial.gallon", "imperial.fluid-ounce", "imp-fl-oz", "imperial fluid ounce", UnitSystem.BritishImperial,
            new ExactRational(1, 160), "math.rs660.uk-1985");
        Add("us.gallon", "us.quart", "US-qt", "US liquid quart", UnitSystem.UsCustomary,
            new ExactRational(1, 4), "math.rs660.nist-hb133-2026");
        Add("us.gallon", "us.fluid-ounce", "US-fl-oz", "US liquid fluid ounce", UnitSystem.UsCustomary,
            new ExactRational(1, 128), "math.rs660.nist-hb133-2026");

        return new ExactLinearUnitCatalog("math.exact-conventional-linear", "2026-12-conventional-v1", entries);

        void Add(string rootId, string id, string symbol, string name, UnitSystem system,
            ExactRational factor, string provenance)
        {
            var root = entries.Single(entry => entry.Definition.Id == rootId);
            var definition = new UnitDefinition(id, symbol, name, system, root.Definition.Dimension,
                root.Definition.ScaleToBase * factor, ExactRational.Zero, UnitTransformKind.Linear);
            entries.Add(new ExactLinearCatalogEntry(definition, root.QuantityKind, provenance));
        }
    }

    private static ExactLinearCatalogEntry Inherited(string id, string kind) =>
        new(InheritedStandardUnitCatalog.All.Single(unit => unit.Id == id),
            kind, "math.rs660.inherited-root");
}
