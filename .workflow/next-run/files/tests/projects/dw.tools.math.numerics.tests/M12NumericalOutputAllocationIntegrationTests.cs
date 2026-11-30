using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Numerics.Tests;

[TestClass]
public sealed class M12NumericalOutputAllocationIntegrationTests
{
    [TestMethod]
    public void AdditionPreservesBitsAndIndependentStorage()
    {
        double negativeZero=BitConverter.Int64BitsToDouble(long.MinValue);
        double[] left=[negativeZero,double.Epsilon,1d,double.MaxValue];
        double[] right=[negativeZero,double.Epsilon,-1d,-double.MaxValue];
        var a=FiniteMatrix64.Create(2,2,left);
        var b=FiniteMatrix64.Create(2,2,right);
        var first=a.Add(b);
        var second=a.Add(b);
        Assert.AreEqual(2,first.Rows);
        Assert.AreEqual(2,first.Columns);
        for(int i=0;i<left.Length;i++)
            Assert.AreEqual(BitConverter.DoubleToInt64Bits(left[i]+right[i]),BitConverter.DoubleToInt64Bits(first.At(i/2,i%2)));
        left[0]=42d;
        right[1]=43d;
        var exported=first.ToProviderArrayCopy();
        exported[0,0]=99d;
        Assert.AreEqual(long.MinValue,BitConverter.DoubleToInt64Bits(a.At(0,0)));
        Assert.AreEqual(double.Epsilon,b.At(0,1));
        Assert.AreEqual(long.MinValue,BitConverter.DoubleToInt64Bits(first.At(0,0)));
        Assert.AreEqual(long.MinValue,BitConverter.DoubleToInt64Bits(second.At(0,0)));
        Assert.AreNotSame(first,second);
    }

    [TestMethod]
    public void RectangularComputedResultsRetainOwnership()
    {
        double[] values=[1d,2d,3d,4d,5d,6d];
        double[] vectorValues=[1d,-2d,3d];
        var a=FiniteMatrix64.Create(2,3,values);
        var vector=FiniteVector64.Create(vectorValues);
        var column=FiniteMatrix64.Create(3,1,vectorValues);
        var product=a.Multiply(column);
        var result=a.Multiply(vector);
        values[0]=99d;
        vectorValues[0]=99d;
        Assert.AreEqual(2,product.Rows);
        Assert.AreEqual(1,product.Columns);
        Assert.AreEqual(2,result.Length);
        Assert.AreEqual(6d,product.At(0,0));
        Assert.AreEqual(12d,product.At(1,0));
        Assert.AreEqual(6d,result.At(0));
        Assert.AreEqual(12d,result.At(1));
        var copy=product.ToProviderArrayCopy();
        copy[1,0]=100d;
        Assert.AreEqual(12d,product.At(1,0));
        Assert.AreEqual(1d,vector.At(0));
        Assert.AreEqual(1d,a.At(0,0));
    }

    [TestMethod]
    public void LateOverflowAndShapeRefusalsPreserveInputs()
    {
        var a=FiniteMatrix64.Create(1,2,[1d,double.MaxValue]);
        var b=FiniteMatrix64.Create(1,2,[2d,double.MaxValue]);
        Assert.ThrowsExactly<ArithmeticException>(()=>a.Add(b));
        var column=FiniteMatrix64.Create(2,1,[1d,2d]);
        Assert.ThrowsExactly<ArithmeticException>(()=>a.Multiply(column));
        Assert.ThrowsExactly<ArithmeticException>(()=>a.Multiply(FiniteVector64.Create([1d,2d])));
        var wrong=FiniteMatrix64.Create(1,1,[1d]);
        Assert.AreEqual("other",Assert.ThrowsExactly<ArgumentException>(()=>a.Add(wrong)).ParamName);
        Assert.AreEqual("other",Assert.ThrowsExactly<ArgumentException>(()=>a.Multiply(wrong)).ParamName);
        Assert.AreEqual("vector",Assert.ThrowsExactly<ArgumentException>(()=>a.Multiply(FiniteVector64.Create([1d]))).ParamName);
        Assert.AreEqual(1d,a.At(0,0));
        Assert.AreEqual(double.MaxValue,a.At(0,1));
        Assert.AreEqual(double.MaxValue,b.At(0,1));
    }

    [TestMethod]
    public void PublicEnumerationAndFiniteBoundariesRemainExplicit()
    {
        int consumed=0,disposed=0;
        IEnumerable<double> Counted()
        {
            try{for(int i=0;i<10000;i++){consumed++;yield return i;}}
            finally{disposed++;}
        }
        Assert.AreEqual("rows",Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>FiniteMatrix64.Create(0,1,Counted())).ParamName);
        Assert.AreEqual(0,consumed);
        Assert.AreEqual("values",Assert.ThrowsExactly<ArgumentException>(()=>FiniteMatrix64.Create(2,2,Counted())).ParamName);
        Assert.AreEqual(5,consumed);
        Assert.AreEqual(1,disposed);
        consumed=0;disposed=0;
        Assert.AreEqual("values",Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>FiniteVector64.Create(Counted())).ParamName);
        Assert.AreEqual(4097,consumed);
        Assert.AreEqual(1,disposed);
        Assert.ThrowsExactly<ArithmeticException>(()=>FiniteMatrix64.Create(1,1,[double.NaN]));
        Assert.ThrowsExactly<ArithmeticException>(()=>FiniteVector64.Create([double.PositiveInfinity]));
    }
}
