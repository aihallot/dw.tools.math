using System.Collections.Immutable;

namespace Dw.Tools.Math.Scientific;

/// <summary>Admitted bounded immutable caller-declared component/charge equation.
/// Identity and composition are declarations, not chemical database or feasibility claims.</summary>
public sealed class ChemicalEquation
{
    internal const int MaximumSpecies = 16;
    internal const int MaximumComponents = 16;

    private ChemicalEquation(ImmutableArray<string> componentIds, ImmutableArray<ChemicalSpecies> species)
    {
        ComponentIds = componentIds;
        Species = species;
    }

    public ImmutableArray<string> ComponentIds { get; }
    public ImmutableArray<ChemicalSpecies> Species { get; }

    /// <summary>Admits a rectangular declaration with explicit sides and charge. Only success returns an equation.</summary>
    public static StoichiometryStatus TryCreate(ImmutableArray<string> componentIds,
        ImmutableArray<ChemicalSpecies> species, out ChemicalEquation? equation,
        CancellationToken cancellationToken = default)
    {
        equation = null;
        if (cancellationToken.IsCancellationRequested) return StoichiometryStatus.Cancelled;
        if (componentIds.IsDefault || species.IsDefault) return StoichiometryStatus.InvalidDeclaration;
        if (componentIds.Length > MaximumComponents || species.Length > MaximumSpecies)
            return StoichiometryStatus.ResourceLimit;
        if (componentIds.IsEmpty || species.Length < 2) return StoichiometryStatus.InvalidDeclaration;

        // Outer shape is bounded before any internal set or matrix is allocated.
        var components = new HashSet<string>(StringComparer.Ordinal);
        foreach (var component in componentIds)
        {
            if (cancellationToken.IsCancellationRequested) return StoichiometryStatus.Cancelled;
            try
            {
                QuantityWithStandardUncertainty.RequireStableToken(component, nameof(componentIds));
            }
            catch (ArgumentException)
            {
                return StoichiometryStatus.InvalidDeclaration;
            }
            if (!components.Add(component)) return StoichiometryStatus.InvalidDeclaration;
        }

        var identities = new HashSet<string>(StringComparer.Ordinal);
        bool hasLeft = false, hasRight = false;
        foreach (var item in species)
        {
            if (cancellationToken.IsCancellationRequested) return StoichiometryStatus.Cancelled;
            if (item is null || item.Provenance is null || !item.Charge.HasValue ||
                item.ComponentCounts.IsDefault || item.ComponentCounts.Length != componentIds.Length ||
                item.Side is not (StoichiometricSide.Left or StoichiometricSide.Right) ||
                !identities.Add(item.Provenance.EntityId))
                return StoichiometryStatus.InvalidDeclaration;
            hasLeft |= item.Side == StoichiometricSide.Left;
            hasRight |= item.Side == StoichiometricSide.Right;
        }
        if (!hasLeft || !hasRight) return StoichiometryStatus.InvalidDeclaration;

        // Check the whole numeric declaration before numeric domain shortcuts.
        foreach (var item in species)
        {
            if (cancellationToken.IsCancellationRequested) return StoichiometryStatus.Cancelled;
            if (!StoichiometryArithmeticContext.IsWithin(item.Charge.GetValueOrDefault()))
                return StoichiometryStatus.ResourceLimit;
            foreach (var count in item.ComponentCounts)
                if (!StoichiometryArithmeticContext.IsWithin(count)) return StoichiometryStatus.ResourceLimit;
        }

        // Separate negative-count refusal from the unsupported component-free model.
        foreach (var item in species)
        {
            if (cancellationToken.IsCancellationRequested) return StoichiometryStatus.Cancelled;
            if (item.ComponentCounts.Any(count => count.Sign < 0))
                return StoichiometryStatus.InvalidDeclaration;
        }
        foreach (var item in species)
        {
            if (cancellationToken.IsCancellationRequested) return StoichiometryStatus.Cancelled;
            if (!item.ComponentCounts.Any(count => count.Sign > 0))
                return StoichiometryStatus.UnsupportedModel;
        }

        if (cancellationToken.IsCancellationRequested) return StoichiometryStatus.Cancelled;
        equation = new ChemicalEquation(componentIds, species);
        return StoichiometryStatus.Success;
    }
}
