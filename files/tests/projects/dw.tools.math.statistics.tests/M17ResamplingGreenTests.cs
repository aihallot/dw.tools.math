using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17ResamplingGreenTests
{
    private static SplitMix64Position Start(ulong seed = 0, ulong counter = 0) => new(SplitMix64Random.AlgorithmId, seed, counter);

    private static void Equal(ResamplingIndexBatch64 first, ResamplingIndexBatch64 second)
    {
        Assert.AreEqual(first.PopulationSize, second.PopulationSize);
        Assert.AreEqual(first.SampleSize, second.SampleSize);
        Assert.AreEqual(first.ReplicateCount, second.ReplicateCount);
        Assert.AreEqual(first.Start, second.Start);
        Assert.AreEqual(first.End, second.End);
        Assert.AreEqual(first.RawDrawCount, second.RawDrawCount);
        Assert.AreEqual(first.Algorithm, second.Algorithm);
        CollectionAssert.AreEqual(first.Indices.ToArray(), second.Indices.ToArray());
    }

    [TestMethod] public void BootstrapSeedZeroMatchesIndependentRawWordReference()
    {
        var start = Start();
        var batch = ResamplingStatistics64.BootstrapIndices(2, 2, 1, start, 2);
        Assert.AreEqual(2, batch.PopulationSize);
        Assert.AreEqual(2, batch.SampleSize);
        Assert.AreEqual(1, batch.ReplicateCount);
        Assert.AreEqual("bootstrap-indices/v1", batch.Algorithm);
        CollectionAssert.AreEqual(new[]{1,0}, batch.Indices.ToArray());
        Assert.AreEqual(1, batch.At(0,0));
        Assert.AreEqual(0, batch.At(0,1));
        Assert.AreEqual(start, batch.Start);
        Assert.AreEqual(Start(counter:2), batch.End);
        Assert.AreEqual(2, batch.RawDrawCount);
        Equal(batch, ResamplingStatistics64.BootstrapIndices(2,2,1,start,2));
    }

    [TestMethod] public void PermutationSeedZeroMatchesIndependentDescendingSwapReference()
    {
        var batch = ResamplingStatistics64.PermutationIndices(3,1,Start(),2);
        Assert.AreEqual(3, batch.SampleSize);
        Assert.AreEqual("fisher-yates-indices/v1", batch.Algorithm);
        CollectionAssert.AreEqual(new[]{2,0,1}, batch.Indices.ToArray());
        Assert.AreEqual(2, batch.RawDrawCount);
        Assert.AreEqual(Start(counter:2), batch.End);
    }

    [TestMethod] public void BootstrapContinuationAndImmutableReplicateMajorStorage()
    {
        var whole = ResamplingStatistics64.BootstrapIndices(7,4,5,Start(19,3),100);
        var first = ResamplingStatistics64.BootstrapIndices(7,4,2,whole.Start,100);
        var checkpoint = SplitMix64PositionCodec.Parse(SplitMix64PositionCodec.Format(first.End));
        var second = ResamplingStatistics64.BootstrapIndices(7,4,3,checkpoint,100);
        CollectionAssert.AreEqual(whole.Indices.ToArray(), first.Indices.Concat(second.Indices).ToArray());
        Assert.AreEqual(whole.End, second.End);
        Assert.AreEqual(whole.RawDrawCount, first.RawDrawCount + second.RawDrawCount);
        for (int r = 0; r < 5; r++)
            for (int i = 0; i < 4; i++) Assert.AreEqual(whole.Indices[r*4+i], whole.At(r,i));
        int value = whole.At(0,0);
        var changed = whole.Indices.SetItem(0,(value+1)%7);
        Assert.AreNotEqual(value, changed[0]);
        Assert.AreEqual(value, whole.At(0,0));
    }

    [TestMethod] public void PermutationContinuationAndEveryReplicateIsBijection()
    {
        var all = ResamplingStatistics64.PermutationIndices(8,5,Start(17,4),100);
        var first = ResamplingStatistics64.PermutationIndices(8,2,all.Start,100);
        var second = ResamplingStatistics64.PermutationIndices(8,3,first.End,100);
        CollectionAssert.AreEqual(all.Indices.ToArray(), first.Indices.Concat(second.Indices).ToArray());
        Assert.AreEqual(all.End, second.End);
        Assert.AreEqual(all.RawDrawCount, first.RawDrawCount + second.RawDrawCount);
        for (int r = 0; r < 5; r++)
            CollectionAssert.AreEqual(Enumerable.Range(0,8).ToArray(), Enumerable.Range(0,8).Select(i=>all.At(r,i)).OrderBy(i=>i).ToArray());
        Equal(all, ResamplingStatistics64.PermutationIndices(8,5,all.Start,100));
    }

    [TestMethod] public void RejectedRawWordCountsAgainstGlobalBatchBudget()
    {
        const ulong seed = 0x61c8864680b583ebUL;
        var start = Start(seed);
        Assert.ThrowsExactly<InvalidOperationException>(() => ResamplingStatistics64.BootstrapIndices(3,1,1,start,1));
        var accepted = ResamplingStatistics64.BootstrapIndices(3,1,1,start,2);
        Assert.AreEqual(1, accepted.At(0,0));
        Assert.AreEqual(2, accepted.RawDrawCount);
        Assert.AreEqual(Start(seed,2), accepted.End);
        Assert.ThrowsExactly<InvalidOperationException>(() => ResamplingStatistics64.BootstrapIndices(3,1,2,start,2));
        var two = ResamplingStatistics64.BootstrapIndices(3,1,2,start,3);
        Assert.AreEqual(3, two.RawDrawCount);
        Assert.AreEqual(Start(seed,3), two.End);
        Assert.AreEqual(Start(seed), start);
        Equal(two, ResamplingStatistics64.BootstrapIndices(3,1,2,start,3));
    }

    [TestMethod] public void PermutationGlobalBudgetCountsRejectionBeforeLaterSwap()
    {
        var start = Start(0x61c8864680b583ebUL);
        Assert.ThrowsExactly<InvalidOperationException>(() => ResamplingStatistics64.PermutationIndices(3,1,start,2));
        var batch = ResamplingStatistics64.PermutationIndices(3,1,start,3);
        CollectionAssert.AreEqual(new[]{2,0,1}, batch.Indices.ToArray());
        Assert.AreEqual(3, batch.RawDrawCount);
        Assert.AreEqual(3UL, batch.End.Counter);
    }

    [TestMethod] public void SingletonBootstrapConsumesWordsButSingletonPermutationDoesNot()
    {
        var boot = ResamplingStatistics64.BootstrapIndices(1,3,2,Start(),6);
        Assert.AreEqual(6, boot.RawDrawCount);
        CollectionAssert.AreEqual(new int[6], boot.Indices.ToArray());
        var exhausted = Start(73,ulong.MaxValue);
        var perm = ResamplingStatistics64.PermutationIndices(1,4,exhausted,1);
        Assert.AreEqual(0, perm.RawDrawCount);
        Assert.AreEqual(exhausted, perm.End);
        CollectionAssert.AreEqual(new int[4], perm.Indices.ToArray());
        Assert.ThrowsExactly<InvalidOperationException>(() => ResamplingStatistics64.BootstrapIndices(1,1,1,exhausted,1));
    }

    [TestMethod] public void CounterRoomAndMinimumBudgetArePreflighted()
    {
        var last = Start(0,ulong.MaxValue-1);
        var batch = ResamplingStatistics64.BootstrapIndices(1,1,1,last,1);
        Assert.AreEqual(ulong.MaxValue, batch.End.Counter);
        Assert.AreEqual(1, batch.RawDrawCount);
        Assert.ThrowsExactly<InvalidOperationException>(() => ResamplingStatistics64.BootstrapIndices(1,2,1,last,2));
        Assert.ThrowsExactly<InvalidOperationException>(() => ResamplingStatistics64.PermutationIndices(3,1,last,2));
        Assert.ThrowsExactly<InvalidOperationException>(() => ResamplingStatistics64.BootstrapIndices(2,2,2,Start(),3));
        Assert.ThrowsExactly<InvalidOperationException>(() => ResamplingStatistics64.PermutationIndices(4,2,Start(),5));
    }

    [TestMethod] public void MaximumBatchAndPermutationSizes()
    {
        var batch = ResamplingStatistics64.BootstrapIndices(64,64,64,Start(),4096);
        Assert.AreEqual(4096, batch.Indices.Length);
        Assert.AreEqual(4096, batch.RawDrawCount);
        Assert.IsTrue(batch.Indices.All(i=>i>=0 && i<64));
        var permutation = ResamplingStatistics64.PermutationIndices(64,64,Start(),65536);
        Assert.AreEqual(4096, permutation.Indices.Length);
        Assert.IsTrue(permutation.RawDrawCount >= 4032 && permutation.RawDrawCount <= 65536);
        for (int r=0;r<64;r++)
            CollectionAssert.AreEqual(Enumerable.Range(0,64).ToArray(), Enumerable.Range(0,64).Select(i=>permutation.At(r,i)).OrderBy(i=>i).ToArray());
    }

    [TestMethod] public void InvalidSizesBudgetCheckpointAndAccessRefuse()
    {
        foreach (int value in new[]{0,65})
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ResamplingStatistics64.BootstrapIndices(value,1,1,Start(),1));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ResamplingStatistics64.BootstrapIndices(1,value,1,Start(),1));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ResamplingStatistics64.BootstrapIndices(1,1,value,Start(),1));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ResamplingStatistics64.PermutationIndices(value,1,Start(),1));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ResamplingStatistics64.PermutationIndices(1,value,Start(),1));
        }
        foreach (int budget in new[]{0,65537})
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ResamplingStatistics64.PermutationIndices(1,1,Start(),budget));
        Assert.ThrowsExactly<ArgumentException>(() => ResamplingStatistics64.BootstrapIndices(1,1,1,new("other/v1",0,0),1));
        Assert.ThrowsExactly<ArgumentException>(() => ResamplingStatistics64.PermutationIndices(1,1,default,1));
        var batch = ResamplingStatistics64.BootstrapIndices(2,2,1,Start(),2);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => batch.At(-1,0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => batch.At(1,0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => batch.At(0,-1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => batch.At(0,2));
    }
}
