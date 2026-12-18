using System.Collections.Immutable;

namespace Dw.Tools.Math.Statistics;

/// <summary>Exact immutable replicate-major index batch and portable start/end provenance.</summary>
public sealed class ResamplingIndexBatch64
{
    internal ResamplingIndexBatch64(int populationSize, int sampleSize, int replicateCount,
        ImmutableArray<int> indices, SplitMix64Position start, SplitMix64Position end, int rawDrawCount, string algorithm)
    {
        PopulationSize = populationSize;
        SampleSize = sampleSize;
        ReplicateCount = replicateCount;
        Indices = indices;
        Start = start;
        End = end;
        RawDrawCount = rawDrawCount;
        Algorithm = algorithm;
    }

    public int PopulationSize { get; }
    public int SampleSize { get; }
    public int ReplicateCount { get; }
    public ImmutableArray<int> Indices { get; }
    public SplitMix64Position Start { get; }
    public SplitMix64Position End { get; }
    public int RawDrawCount { get; }
    public string Algorithm { get; }

    /// <summary>Access a zero-based replicate and position without crossing replicate boundaries.</summary>
    public int At(int replicate, int position)
    {
        if (replicate < 0 || replicate >= ReplicateCount) throw new ArgumentOutOfRangeException(nameof(replicate));
        if (position < 0 || position >= SampleSize) throw new ArgumentOutOfRangeException(nameof(position));
        return Indices[replicate * SampleSize + position];
    }
}

/// <summary>Bounded exact index transformations of a private checkpoint-restored SplitMix64 stream.</summary>
public static class ResamplingStatistics64
{
    public const int MaximumSize = 64;
    public const int MaximumReturnedIndices = 4096;
    public const int MaximumRawDraws = 65536;
    public const string BootstrapAlgorithmId = "bootstrap-indices/v1";
    public const string PermutationAlgorithmId = "fisher-yates-indices/v1";

    /// <summary>Sample positional indices with replacement in replicate-major order.</summary>
    public static ResamplingIndexBatch64 BootstrapIndices(int populationSize, int sampleSize, int replicates,
        SplitMix64Position start, int maxRawDraws) =>
        Generate(populationSize, sampleSize, replicates, start, maxRawDraws, permutation: false);

    /// <summary>Independently initialize and shuffle every replicate via descending Fisher-Yates swaps.</summary>
    public static ResamplingIndexBatch64 PermutationIndices(int populationSize, int replicates,
        SplitMix64Position start, int maxRawDraws) =>
        Generate(populationSize, populationSize, replicates, start, maxRawDraws, permutation: true);

    private static ResamplingIndexBatch64 Generate(int populationSize, int sampleSize, int replicates,
        SplitMix64Position start, int maxRawDraws, bool permutation)
    {
        if (populationSize is < 1 or > MaximumSize) throw new ArgumentOutOfRangeException(nameof(populationSize));
        if (sampleSize is < 1 or > MaximumSize) throw new ArgumentOutOfRangeException(nameof(sampleSize));
        if (replicates is < 1 or > MaximumSize) throw new ArgumentOutOfRangeException(nameof(replicates));
        if (maxRawDraws is < 1 or > MaximumRawDraws) throw new ArgumentOutOfRangeException(nameof(maxRawDraws));
        int length = checked(sampleSize * replicates);
        if (length > MaximumReturnedIndices) throw new ArgumentOutOfRangeException(nameof(replicates));
        var generator = SplitMix64Random.FromSnapshot(start);
        int minimum = checked(replicates * (permutation ? populationSize - 1 : sampleSize));
        if (minimum > maxRawDraws || (ulong)minimum > ulong.MaxValue - start.Counter)
            throw new InvalidOperationException("Insufficient batch raw-draw budget or counter room.");

        int Draw(int bound)
        {
            // Counter is monotonic; the existing generator refuses exhaustion instead of wrapping.
            ulong used = generator.Counter - start.Counter;
            if (used >= (ulong)maxRawDraws)
                throw new InvalidOperationException("Resampling batch raw-draw budget exhausted.");
            int remaining = maxRawDraws - checked((int)used);
            return checked((int)generator.NextBoundedUInt64((ulong)bound, remaining));
        }

        var indices = new int[length];
        for (int replicate = 0; replicate < replicates; replicate++)
        {
            int offset = replicate * sampleSize;
            if (!permutation)
            {
                for (int i = 0; i < sampleSize; i++) indices[offset + i] = Draw(populationSize);
            }
            else
            {
                for (int i = 0; i < populationSize; i++) indices[offset + i] = i;
                for (int i = populationSize - 1; i >= 1; i--)
                {
                    int j = Draw(i + 1);
                    (indices[offset + i], indices[offset + j]) = (indices[offset + j], indices[offset + i]);
                }
            }
        }
        var end = generator.Snapshot();
        return new(populationSize, sampleSize, replicates, indices.ToImmutableArray(), start, end,
            checked((int)(end.Counter - start.Counter)), permutation ? PermutationAlgorithmId : BootstrapAlgorithmId);
    }
}
