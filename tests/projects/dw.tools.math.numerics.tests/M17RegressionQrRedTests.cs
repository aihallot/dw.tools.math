using Dw.Tools.Math.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Numerics.Tests;

/// <summary>Observes the existing kernels against independent fit references, not a new regression implementation.</summary>
[TestClass]
public sealed class M17RegressionQrRedTests
{
    private static double[] ObserveCoefficients(int rows,int columns,double[] design,double[] response)
    {
        var qr=BoundedLinearAlgebra64.FactorQr(FiniteMatrix64.Create(rows,columns,design),1e-12);
        Assert.IsTrue(qr.Factored);
        var q=qr.Q!;var r=qr.R!;
        var leading=new double[columns*columns];var projected=new double[columns];
        for(int i=0;i<columns;i++)
        {
            for(int k=0;k<rows;k++)projected[i]+=q.At(k,i)*response[k];
            for(int k=0;k<columns;k++)leading[i*columns+k]=r.At(i,k);
        }
        var solve=BoundedLinearAlgebra64.Solve(FiniteMatrix64.Create(columns,columns,leading),FiniteVector64.Create(projected),1e-12);
        Assert.IsTrue(solve.HasUniqueSolution);
        return Enumerable.Range(0,columns).Select(i=>solve.Solution!.At(i)).ToArray();
    }
    private static void Coefficients(double[] expected,double[] observed)
    {
        Assert.AreEqual(expected.Length,observed.Length);
        for(int i=0;i<expected.Length;i++)Assert.AreEqual(expected[i],observed[i],1e-10);
    }

    [TestMethod] public void ExistingQrAndSolveSupportOrthogonalMultipleReference()
    {
        var coefficients=ObserveCoefficients(4,3,[1,-1,-1,1,-1,1,1,1,-1,1,1,1],[1,-3,7,3]);
        Coefficients([2,3,-2],coefficients);
    }

    [TestMethod] public void ExistingQrAndSolveSupportExactQuadraticReference()
    {
        var coefficients=ObserveCoefficients(5,3,[1,-2,4,1,-1,1,1,0,0,1,1,1,1,2,4],[9,2,1,6,17]);
        Coefficients([1,2,3],coefficients);
    }

    [TestMethod] public void OverdeterminedNoisyReferenceHasNonzeroResidual()
    {
        var coefficients=ObserveCoefficients(3,2,[1,-1,1,0,1,1],[1,3,7]);
        Coefficients([11d/3d,3d],coefficients);
        double[] x=[-1,0,1],y=[1,3,7];
        var errors=x.Select((v,i)=>y[i]-coefficients[0]-coefficients[1]*v).ToArray();
        Assert.AreEqual(2d/3d,errors.Sum(e=>e*e),1e-10);
        Assert.AreEqual(0d,errors.Sum(),1e-10);
        Assert.AreEqual(0d,x.Zip(errors,(v,e)=>v*e).Sum(),1e-10);
    }

    [TestMethod] public void DuplicatePredictorColumnsDoNotProduceFactors()
    {
        var qr=BoundedLinearAlgebra64.FactorQr(FiniteMatrix64.Create(4,3,[1,-1,-1,1,0,0,1,1,1,1,2,2]));
        Assert.AreEqual(LinearAlgebraStatus64.RankDeficient,qr.Status);
        Assert.IsNull(qr.Q);
        Assert.IsNull(qr.R);
    }
    [TestMethod] public void ExistingWeightedQrAndSolveSupportFirstGroupedLogisticNewtonStep()
    {
        // At beta=0, p=1/2, sqrt(weight)=1/2, and (y-p)/sqrt(weight)=2y-1.
        var increment=ObserveCoefficients(8,2,
            [0.5,0,0.5,0,0.5,0,0.5,0,0.5,0.5,0.5,0.5,0.5,0.5,0.5,0.5],
            [-1,-1,-1,1,-1,1,1,1]);
        Coefficients([-1,2],increment);
    }

    [TestMethod] public void ExistingQrRejectsNonspanningMixedOutcomeDesign()
    {
        // Mixed outcomes only at x=0 cannot witness span for intercept plus slope.
        var qr=BoundedLinearAlgebra64.FactorQr(FiniteMatrix64.Create(2,2,[1,0,1,0]),1e-12);
        Assert.AreEqual(LinearAlgebraStatus64.RankDeficient,qr.Status);
        Assert.IsNull(qr.Q);
        Assert.IsNull(qr.R);
    }
}
