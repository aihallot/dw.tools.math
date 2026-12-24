using System;
using System.Collections.Generic;
using System.Linq;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Dw.Tools.Math.Statistics.Tests;
[TestClass]
public sealed class M17LikelihoodGreenTests
{
    [TestMethod] public void BernoulliLiteralReferences()
    {
        var r=LikelihoodStatistics64.EvaluateBernoulli(new(0.5d),[1,0,1]);
        Assert.AreEqual(3,r.ObservationCount);Assert.AreEqual(0.125d,r.Likelihood,1e-14);Assert.AreEqual(-2.0794415416798357d,r.LogLikelihood,1e-14);
        r=LikelihoodStatistics64.EvaluateBernoulli(new(0.25d),[1,0]);Assert.AreEqual(0.1875d,r.Likelihood,1e-14);Assert.AreEqual(-1.6739764335716716d,r.LogLikelihood,1e-14);
    }
    [TestMethod] public void ZeroMassAndUnderflowAreDistinct()
    {
        var r=LikelihoodStatistics64.EvaluateBernoulli(new(0d),[0,1]);Assert.AreEqual(double.NegativeInfinity,r.LogLikelihood);Assert.AreEqual(0d,r.Likelihood);Assert.IsTrue(r.HasZeroMass);Assert.IsFalse(r.Underflowed);
        r=LikelihoodStatistics64.EvaluateBernoulli(new(0.5d),Enumerable.Repeat(1,4096));Assert.AreEqual(-2839.130851573536d,r.LogLikelihood,1e-10);Assert.AreEqual(0d,r.Likelihood);Assert.IsFalse(r.HasZeroMass);Assert.IsTrue(r.Underflowed);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>LikelihoodStatistics64.EvaluateBernoulli(new(0d),[1,2]));
    }
    [TestMethod] public void NormalLiteralReferencesAndOverflow()
    {
        var r=LikelihoodStatistics64.EvaluateNormal(new(0d,1d,4097),[0d,1d]);Assert.AreEqual(-2.3378770664093453d,r.LogLikelihood,1e-14);
        r=LikelihoodStatistics64.EvaluateNormal(new(0d,0.1d,4097),[0d]);Assert.AreEqual(3.989422804014327d,r.Likelihood,1e-14);
        Assert.ThrowsExactly<ArithmeticException>(()=>LikelihoodStatistics64.EvaluateNormal(new(0d,1e-100,4097),[0d,0d,0d,0d]));
        Assert.ThrowsExactly<ArithmeticException>(()=>LikelihoodStatistics64.EvaluateNormal(new(0d,1d,4097),[9d]));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>LikelihoodStatistics64.EvaluateNormal(new(0d,1d,4097),[double.NaN]));
    }
    [TestMethod] public void InputBoundAndSingleEnumeration()
    {
        Assert.ThrowsExactly<ArgumentException>(()=>LikelihoodStatistics64.EvaluateBernoulli(new(0.5d),[]));
        Assert.ThrowsExactly<ArgumentNullException>(()=>LikelihoodStatistics64.EvaluateBernoulli(new(0.5d),null!));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>LikelihoodStatistics64.EvaluateBernoulli(new(0.5d),Enumerable.Repeat(1,4097)));
        int calls=0;IEnumerable<int> Input(){if(++calls!=1)throw new InvalidOperationException();yield return 1;}
        Assert.AreEqual(0.5d,LikelihoodStatistics64.EvaluateBernoulli(new(0.5d),Input()).Likelihood,1e-14);Assert.AreEqual(1,calls);
    }
}
