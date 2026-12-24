using System.Collections.Immutable;
using System.Numerics;

namespace Dw.Tools.Math.Scientific;

/// <summary>Explicit side of a caller-declared conservation equation; zero is not admitted.</summary>
public enum StoichiometricSide
{
    Left = 1,
    Right = 2
}

/// <summary>Immutable input declaration, not itself an admitted equation or authenticated material record.
/// Counts follow the equation's caller-declared component order. Charge must be supplied explicitly,
/// including zero. Admission is performed by ChemicalEquation.TryCreate.</summary>
public sealed class ChemicalSpecies
{
    public ChemicalSpecies(ChemicalDataProvenance? provenance, StoichiometricSide side,
        ImmutableArray<BigInteger> componentCounts, BigInteger? charge)
    {
        Provenance = provenance;
        Side = side;
        ComponentCounts = componentCounts;
        Charge = charge;
    }

    public ChemicalDataProvenance? Provenance { get; }
    public StoichiometricSide Side { get; }
    public ImmutableArray<BigInteger> ComponentCounts { get; }
    public BigInteger? Charge { get; }
}
