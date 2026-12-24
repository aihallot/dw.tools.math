using System.Numerics;

namespace Dw.Tools.Math.Scientific;

/// <summary>Caller-declared integer electron count per specified entity.
/// Default and nonpositive declarations are refused by the selected law at admission.</summary>
public readonly record struct ElectronStoichiometry
{
    public ElectronStoichiometry(BigInteger count) => Count = count;

    public BigInteger Count { get; }
}
