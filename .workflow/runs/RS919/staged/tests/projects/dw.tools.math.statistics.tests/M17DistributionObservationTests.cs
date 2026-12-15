using System;
using System.Linq;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17DistributionObservationTests
{
    [TestMethod]
    public void ObserveCompiledDistributionSurface()
    {
        var types = typeof(BernoulliDistribution64).Assembly.GetExportedTypes();
        CollectionAssert.Contains(types, typeof(BernoulliDistribution64));
        CollectionAssert.Contains(types, typeof(ContinuousUniformDistribution64));
        CollectionAssert.Contains(types, typeof(SplitMix64Random));
        foreach (var type in types.OrderBy(t => t.FullName, StringComparer.Ordinal))
            Console.WriteLine(type.FullName);
    }
}
