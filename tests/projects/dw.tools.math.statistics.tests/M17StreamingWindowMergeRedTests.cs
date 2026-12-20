using Microsoft.VisualStudio.TestTools.UnitTesting;
using Dw.Tools.Math.Statistics;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17StreamingWindowMergeRedTests
{
    [TestMethod]
    public void FullCountWindowsMatchIndependentLiteralAggregates()
    {
        double[] values = [1,3,5,7,9];
        for (int i=0;i<3;i++)
        {
            var result=DescriptiveStatistics64.Analyze(values.Skip(i).Take(3));
            Assert.AreEqual(3,result.Count);
            Assert.AreEqual(9d+6d*i,result.Sum);
            Assert.AreEqual(3d+2d*i,result.Mean);
            Assert.AreEqual(4d,result.SampleVariance!.Value);
        }
    }

    [TestMethod]
    public void SingletonAndRepeatedValuesRetainExistingShape()
    {
        var singleton=DescriptiveStatistics64.Analyze(new[]{7d});
        Assert.IsNull(singleton.SampleVariance);
        Assert.AreEqual(0d,singleton.PopulationVariance);
        var repeated=DescriptiveStatistics64.Analyze(new[]{7d,7d,7d});
        Assert.AreEqual(0d,repeated.SampleVariance!.Value);
    }

    [TestMethod]
    public void UnequalPartitionsHaveIndependentCombinedMoments()
    {
        var left=DescriptiveStatistics64.Analyze(new[]{1d,3d});
        var right=DescriptiveStatistics64.Analyze(new[]{5d,7d,9d});
        var whole=DescriptiveStatistics64.Analyze(new[]{1d,3d,5d,7d,9d});
        Assert.AreEqual(5d,whole.Mean);
        Assert.AreEqual(8d,whole.PopulationVariance);
        Assert.AreEqual(10d,whole.SampleVariance!.Value);
        double delta=right.Mean-left.Mean;
        double m2=left.Count*left.PopulationVariance+right.Count*right.PopulationVariance+delta*delta*left.Count*right.Count/whole.Count;
        Assert.AreEqual(40d,m2,1e-12);
    }

    [TestMethod]
    public void OrderedCheckpointReplayRemainsSeparateFromPartitionCombination()
    {
        var stream=new StreamingMoments64(5);
        stream.Add(1);stream.Add(3);
        var restored=StreamingMoments64.FromSnapshot(stream.Snapshot());
        foreach(double x in new[]{5d,7d,9d}) {stream.Add(x);restored.Add(x);}
        Assert.AreEqual(stream.Snapshot(),restored.Snapshot());
        Assert.AreEqual(5d,restored.GetResult().Mean!.Value);
    }
}
