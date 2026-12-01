using System.Globalization;
using System.Text.Json.Serialization;

namespace Dw.Tools.Math.Ir;

// Internal wire projection only. The public mathematical model and decoder are unchanged.
internal static class IrCanonicalJsonWire
{
    internal static object Project(IrNode node)=>node switch
    {
        IrExactScalar n=>new ExactWire("exact",n.Value.Numerator.ToString(CultureInfo.InvariantCulture),n.Value.Denominator.ToString(CultureInfo.InvariantCulture)),
        IrFiniteBinary64Scalar n=>new BinaryWire("binary64",unchecked((ulong)n.Ieee754Bits).ToString("x16",CultureInfo.InvariantCulture)),
        IrSymbol n=>new SymbolWire("symbol",n.Identity,n.DisplayName,n.Domain.ToString(),n.ScopeId,n.Slot),
        IrQuantityLiteral n=>new QuantityWire("quantity",Project(n.Value),n.CanonicalUnitId,n.System.ToString(),
            [n.Dimension.Length,n.Dimension.Mass,n.Dimension.Time,n.Dimension.ElectricCurrent,n.Dimension.Temperature,n.Dimension.AmountOfSubstance,n.Dimension.LuminousIntensity,n.Dimension.Information],n.Temperature.ToString()),
        IrApply n=>new ApplyWire("apply",n.Operation.ToString(),n.Arguments.Select(x=>Project(x)).ToArray()),
        IrMatrix n=>new MatrixWire("matrix",n.Rows,n.Columns,n.Elements.Select(x=>Project(x)).ToArray()),
        IrRestrictedExpression n=>new RestrictedWire("restricted",Project(n.Expression),n.Assumptions.Conditions.Select(x=>new RelationWire(Project(x.Symbol),x.Kind.ToString(),Project(x.Right))).ToArray()),
        _=>throw new NotSupportedException("Unknown or unsupported IR node.")
    };
}

internal sealed record DirectEnvelope(string Version,object Root);
internal sealed record ExactWire(string Kind,string Numerator,string Denominator);
internal sealed record BinaryWire(string Kind,string Bits);
internal sealed record SymbolWire(string Kind,string Identity,string Label,string Domain,string? Scope,int Slot);
internal sealed record QuantityWire(string Kind,object Value,string Unit,string System,int[] Dimensions,string Temperature);
internal sealed record ApplyWire(string Kind,string Operator,object[] Arguments);
internal sealed record MatrixWire(string Kind,int Rows,int Columns,object[] Elements);
internal sealed record RelationWire(object Symbol,string Relation,object Right);
internal sealed record RestrictedWire(string Kind,object Expression,RelationWire[] Assumptions);
[JsonSourceGenerationOptions(PropertyNamingPolicy=JsonKnownNamingPolicy.CamelCase,DefaultIgnoreCondition=JsonIgnoreCondition.Never)]
[JsonSerializable(typeof(DirectEnvelope))]
[JsonSerializable(typeof(ExactWire))]
[JsonSerializable(typeof(BinaryWire))]
[JsonSerializable(typeof(SymbolWire))]
[JsonSerializable(typeof(QuantityWire))]
[JsonSerializable(typeof(ApplyWire))]
[JsonSerializable(typeof(MatrixWire))]
[JsonSerializable(typeof(RelationWire))]
[JsonSerializable(typeof(RestrictedWire))]
[JsonSerializable(typeof(object))]
internal partial class DirectContext:JsonSerializerContext {}
