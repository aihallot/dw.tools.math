using System;
using System.Linq;
using Dw.Tools.Math.Statistics;
using Xunit;

public sealed class M17DistributionObservationTests
{
    [Fact]
    public void ObserveCompiledDistributionSurface()
    {
        var types = typeof(BernoulliDistribution64).Assembly.GetExportedTypes();
        Assert.Contains(typeof(BernoulliDistribution64), types);
        Assert.Contains(typeof(ContinuousUniformDistribution64), types);
        Assert.Contains(typeof(SplitMix64Random), types);
        foreach (var type in types.OrderBy(t => t.FullName, StringComparer.Ordinal))
            Console.WriteLine(type.FullName);
    }
}
