using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Numerics.Tests;

[TestClass]
public sealed class M12ContiguousNumericalAccessIntegrationTests
{
    [TestMethod]
    public void RectangularProductsPreserveRowAndColumnOffsets()
    {
        double[] left=[1,2,3,4,5,6];
        double[] right=[7,8,9,10,11,12];
        var a=FiniteMatrix64.Create(2,3,left);
        var b=FiniteMatrix64.Create(3,2,right);
        var result=a.Multiply(b);
        Assert.AreEqual(2,result.Rows);
        Assert.AreEqual(2,result.Columns);
        Assert.AreEqual(58d,result.At(0,0));
        Assert.AreEqual(64d,result.At(0,1));
        Assert.AreEqual(139d,result.At(1,0));
        Assert.AreEqual(154d,result.At(1,1));
        var vector=a.Multiply(FiniteVector64.Create([1d,-2d,3d]));
        Assert.AreEqual(6d,vector.At(0));
        Assert.AreEqual(12d,vector.At(1));
        left[0]=100d;
        right[5]=100d;
        Assert.AreEqual(1d,a.At(0,0));
        Assert.AreEqual(12d,b.At(2,1));
    }

    [TestMethod]
    public void OrderedCancellationAndSignedZeroAreUnchanged()
    {
        var a=FiniteVector64.Create([1e16,1d,-1e16]);
        var b=FiniteVector64.Create([1e16,-1e16,1d]);
        var ones=FiniteVector64.Create([1d,1d,1d]);
        Assert.AreEqual(0L,BitConverter.DoubleToInt64Bits(a.Dot(ones)));
        Assert.AreEqual(1d,b.Dot(ones));
        var matrix=FiniteMatrix64.Create(2,3,[1e16,1d,-1e16,1e16,-1e16,1d]);
        var result=matrix.Multiply(ones);
        Assert.AreEqual(0L,BitConverter.DoubleToInt64Bits(result.At(0)));
        Assert.AreEqual(1d,result.At(1));
        var column=FiniteMatrix64.Create(3,1,[1d,1d,1d]);
        var product=matrix.Multiply(column);
        Assert.AreEqual(0L,BitConverter.DoubleToInt64Bits(product.At(0,0)));
        Assert.AreEqual(1d,product.At(1,0));
        var negativeZero=BitConverter.Int64BitsToDouble(long.MinValue);
        var zero=FiniteVector64.Create([negativeZero]);
        Assert.AreEqual(0L,BitConverter.DoubleToInt64Bits(zero.Dot(FiniteVector64.Create([1d]))));
        Assert.AreEqual(long.MinValue,BitConverter.DoubleToInt64Bits(zero.At(0)));
    }

    [TestMethod]
    public void ProductAndIntermediateSumOverflowRemainRefusals()
    {
        var huge=FiniteVector64.Create([double.MaxValue]);
        Assert.ThrowsExactly<ArithmeticException>(()=>huge.Dot(FiniteVector64.Create([2d])));
        var overflow=FiniteVector64.Create([double.MaxValue,double.MaxValue,-double.MaxValue]);
        var ones=FiniteVector64.Create([1d,1d,1d]);
        Assert.ThrowsExactly<ArithmeticException>(()=>overflow.Dot(ones));
        var matrix=FiniteMatrix64.Create(1,3,[double.MaxValue,double.MaxValue,-double.MaxValue]);
        Assert.ThrowsExactly<ArithmeticException>(()=>matrix.Multiply(ones));
        Assert.ThrowsExactly<ArithmeticException>(()=>matrix.Multiply(FiniteMatrix64.Create(3,1,[1d,1d,1d])));
        Assert.AreEqual(double.MaxValue,matrix.At(0,0));
        Assert.AreEqual(-double.MaxValue,matrix.At(0,2));
    }

    [TestMethod]
    public void MaximumWorkAndVectorBoundsRemainExplicit()
    {
        var a=FiniteMatrix64.Create(32,64,Enumerable.Repeat(1d,2048));
        var b=FiniteMatrix64.Create(64,32,Enumerable.Repeat(2d,2048));
        var result=a.Multiply(b);
        Assert.AreEqual(32,result.Rows);
        Assert.AreEqual(32,result.Columns);
        Assert.AreEqual(128d,result.At(31,31));
        var square=FiniteMatrix64.Create(64,64,Enumerable.Repeat(1d,4096));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>square.Multiply(square));
        var vector=FiniteVector64.Create(Enumerable.Repeat(1d,4096));
        Assert.AreEqual(4096d,vector.Dot(vector));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>vector.At(4096));
        Assert.ThrowsExactly<ArgumentException>(()=>a.Multiply(vector));
    }
}
