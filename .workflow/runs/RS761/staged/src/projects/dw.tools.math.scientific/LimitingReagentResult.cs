using System.Collections.Immutable;
using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Exact limiting extent under a caller-declared complete-conversion model and
/// a verified supplied primitive balance. ExtentInMoles is a reaction coordinate,
/// not an amount of any specified species. All tied limiting identities and remaining
/// inputs/newly produced outputs follow the original equation's left/right order.
/// A refusal never returns a partial extent or inventory.</summary>
public sealed class LimitingReagentResult
{
    internal LimitingReagentResult(StoichiometryStatus status,
        ExactRational? extentInMoles = null,
        ImmutableArray<string> limitingInputIds = default,
        ImmutableArray<StoichiometricAmount> remainingInputs = default,
        ImmutableArray<StoichiometricAmount> producedOutputs = default)
    {
        Status = status;
        if (status == StoichiometryStatus.Success)
        {
            if (extentInMoles is not { } extent || extent.Numerator.Sign < 0 ||
                limitingInputIds.IsDefaultOrEmpty || remainingInputs.IsDefaultOrEmpty ||
                producedOutputs.IsDefaultOrEmpty)
                throw new InvalidOperationException("Successful extent requires a complete nonnegative result.");
            ExtentInMoles = extent;
            LimitingInputIds = limitingInputIds;
            RemainingInputs = remainingInputs;
            ProducedOutputs = producedOutputs;
        }
        else
        {
            ExtentInMoles = null;
            LimitingInputIds = ImmutableArray<string>.Empty;
            RemainingInputs = ImmutableArray<StoichiometricAmount>.Empty;
            ProducedOutputs = ImmutableArray<StoichiometricAmount>.Empty;
        }
    }

    public StoichiometryStatus Status { get; }
    public ExactRational? ExtentInMoles { get; }
    public ImmutableArray<string> LimitingInputIds { get; }
    public ImmutableArray<StoichiometricAmount> RemainingInputs { get; }
    public ImmutableArray<StoichiometricAmount> ProducedOutputs { get; }
}
