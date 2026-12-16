using System;
using System.Collections.Generic;
using System.Linq;

namespace Dw.Tools.Math.Statistics;

/// <summary>Unweighted finite sample counts, Type-7 median and raw median absolute deviation.</summary>
public sealed record RobustDescriptiveResult64(int ProvidedCount, int IncludedCount, int MissingCount, double Median, double MedianAbsoluteDeviation);

/// <summary>Bounded unweighted robust statistics; no imputation or MAD normalization.</summary>
public static class RobustStatistics64
{
    public const int MaximumRows = 4096;

    public static RobustDescriptiveResult64 Analyze(IEnumerable<double?> observations, MissingObservationPolicy64 missingPolicy)
    {
        ArgumentNullException.ThrowIfNull(observations);
        if (!Enum.IsDefined(missingPolicy)) throw new ArgumentOutOfRangeException(nameof(missingPolicy));
        var input = observations.Take(MaximumRows + 1).ToArray();
        if (input.Length > MaximumRows) throw new ArgumentOutOfRangeException(nameof(observations));
        var values = new List<double>(input.Length);
        foreach (var item in input)
        {
            if (!item.HasValue)
            {
                if (missingPolicy == MissingObservationPolicy64.Reject) throw new ArgumentException("Missing observation.", nameof(observations));
                continue;
            }
            values.Add(DescriptiveStatistics64.RequireFinite(item.Value));
        }
        if (values.Count == 0) throw new ArgumentException("At least one included observation is required.", nameof(observations));
        double median = QuantileStatistics64.Evaluate(values, 0.5d, QuantileConvention64.Type7, MaximumRows);
        var deviations = values.Select(x => global::System.Math.Abs(DescriptiveStatistics64.RequireFinite(x - median)));
        double mad = QuantileStatistics64.Evaluate(deviations, 0.5d, QuantileConvention64.Type7, MaximumRows);
        return new(input.Length, values.Count, input.Length - values.Count, median, mad);
    }
}
