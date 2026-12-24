using System.Numerics;
using dw.quantities;
using Dw.Tools.Math.Ir;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Ir.Tests;

[TestClass]
public sealed class M12DirectGeneratedJsonTests
{
    private static IrExactScalar One() => new(ExactRational.One);

    [TestMethod]
    public void CanonicalScalarAndHomogeneousMatrixBytesRemainExact()
    {
        Assert.AreEqual("{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"exact\",\"numerator\":\"1\",\"denominator\":\"1\"}}",
            IrCanonicalJsonCodec.Encode(One()));
        var matrix=IrMatrix.Create(1,2,[IrFiniteBinary64Scalar.FromDouble(0.0),IrFiniteBinary64Scalar.FromDouble(-0.0)]);
        Assert.AreEqual("{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"matrix\",\"rows\":1,\"columns\":2,\"elements\":[{\"kind\":\"binary64\",\"bits\":\"0000000000000000\"},{\"kind\":\"binary64\",\"bits\":\"8000000000000000\"}]}}",
            IrCanonicalJsonCodec.Encode(matrix));
    }

    [TestMethod]
    public void EscapingAndNullScopePreserveCanonicalWireOrder()
    {
        var label="x<&\"\\\n\t漢😀";
        var symbol=IrSymbol.Free("id<&\"é",label);
        var expected=new System.Text.Json.Nodes.JsonObject
        {
            ["version"]="math-ir/1",
            ["root"]=new System.Text.Json.Nodes.JsonObject
            {
                ["kind"]="symbol",["identity"]=symbol.Identity,["label"]=label,["domain"]="Real",["scope"]=null,["slot"]=-1
            }
        }.ToJsonString();
        Assert.AreEqual(expected,IrCanonicalJsonCodec.Encode(symbol));
        Assert.AreEqual(expected,IrCanonicalJsonCodec.Encode(IrCanonicalJsonCodec.Decode(expected)));
    }

    [TestMethod]
    public void MaximumDepthAndExpandedGraphRemainAdmissible()
    {
        var one=One();
        IrNode depth=one;
        for(int n=2;n<=IrGraphLimits.MaximumDepth;n++)
            depth=IrApply.Create(IrOperation.Abs,[depth]);
        string expected="{\"kind\":\"exact\",\"numerator\":\"1\",\"denominator\":\"1\"}";
        for(int n=2;n<=IrGraphLimits.MaximumDepth;n++)
            expected="{\"kind\":\"apply\",\"operator\":\"Abs\",\"arguments\":["+expected+"]}";
        Assert.AreEqual("{\"version\":\"math-ir/1\",\"root\":"+expected+"}",IrCanonicalJsonCodec.Encode(depth));
        var branch=IrApply.Create(IrOperation.Add,Enumerable.Repeat<IrNode>(one,32));
        var wide=IrApply.Create(IrOperation.Add,Enumerable.Repeat<IrNode>(branch,30)
            .Append(IrApply.Create(IrOperation.Add,Enumerable.Repeat<IrNode>(one,31))).Append(one));
        var json=IrCanonicalJsonCodec.Encode(wide);
        Assert.AreEqual(json,IrCanonicalJsonCodec.Encode(IrCanonicalJsonCodec.Decode(json)));
    }

    [TestMethod]
    public void ExactOutputBudgetAndTypedRefusalsRemainStable()
    {
        int overhead=IrCanonicalJsonCodec.Encode(One()).Length-1;
        int digits=IrCanonicalJsonCodec.MaximumJsonCharacters-overhead;
        foreach(int delta in new[]{-1,0})
        {
            var model=new IrExactScalar(new ExactRational(BigInteger.Pow(10,digits+delta-1),BigInteger.One));
            Assert.AreEqual(IrCanonicalJsonCodec.MaximumJsonCharacters+delta,IrCanonicalJsonCodec.Encode(model).Length);
        }
        var tooLarge=new IrExactScalar(new ExactRational(BigInteger.Pow(10,digits),BigInteger.One));
        Assert.AreEqual("root",Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>IrCanonicalJsonCodec.Encode(tooLarge)).ParamName);
        Assert.AreEqual("root",Assert.ThrowsExactly<ArgumentNullException>(()=>IrCanonicalJsonCodec.Encode(null!)).ParamName);
        Assert.ThrowsExactly<NotSupportedException>(()=>IrCanonicalJsonCodec.Encode(new UnknownNode()));
    }

    private sealed record UnknownNode:IrNode;
}
