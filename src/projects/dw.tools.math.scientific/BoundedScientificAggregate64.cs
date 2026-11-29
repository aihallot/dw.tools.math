namespace Dw.Tools.Math.Scientific;

/// <summary>
/// Stable developer-facing entry for the existing all-or-nothing scientific aggregate.
/// The historical request, outcome and status types and all numerical policies are retained.
/// </summary>
public static class BoundedScientificAggregate64
{
    public static M6W02C03Outcome64 Evaluate(
        M6W02C03Request64? request, CancellationToken cancellationToken = default) =>
        M6W02C03Contract.Evaluate(request, cancellationToken);
}

/// <summary>
/// Stable developer-facing entry for the existing explicit cross-family boundary audits.
/// This adds no new unit, signal or numerical admission policy.
/// </summary>
public static class BoundedScientificBoundaryAggregate64
{
    public static M6W02C03BoundaryOutcome64 Evaluate(
        M6W02C03BoundaryRequest64? request, CancellationToken cancellationToken = default) =>
        M6W02C03BoundaryAggregate64.Evaluate(request, cancellationToken);
}
