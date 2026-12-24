# Bounded robust statistics RED contract (RS952)

RS951 delivered 207 passing tests at 649f5dcd2631eff81730965c2c6f160cf14462d5; the compiled statistics roster and existing missing-input and quantile semantics were observed. RED remains in progress.

## Proposed first GREEN contract

- Add a cohesive unweighted finite binary64 robust descriptive result with provided, included and missing counts, median and raw median absolute deviation (MAD). Use the existing MissingObservationPolicy64 explicitly (Reject or Skip); null alone is missing. Require at least one included value, disallow NaN and infinity regardless of policy, and count skipped rows against the 4096 source-row bound. Refuse an undefined policy, null sequence, empty input, all missing input and a source exceeding the bound. Enumerate the caller sequence once.
- Use QuantileStatistics64.Evaluate with Type7 and probability 0.5 for both the median and median of absolute deviations. Do not duplicate sorting or interpolation. Do not silently substitute nearest rank, apply a normal-consistency factor, reject outliers or compute a standardized score. Constant and singleton samples have raw MAD zero and a valid median.
- Reuse the finite intermediate checks owned by DescriptiveStatistics64. Refuse nonrepresentable deviations or an unrepresentable quantile intermediate rather than silently dropping finite observations or clamping. In particular, the existing Type-7 implementation refuses the overflowing span between -double.MaxValue and double.MaxValue even though the mathematical midpoint is zero; the first robust slice preserves that boundary. A separately justified quantile improvement would require its own compatibility and numerical qualification.
- Negative/refusal cases do not return a partial result. Bounds and mandatory missing policy are explicit. No exact-rational, weighted, streaming or normalized-MAD API is included in this slice.
- The six RS951 observation tests are retained. The compiled roster test measures the 29-type pre-GREEN baseline; when GREEN adds a public surface, explicitly reconcile exact roster assertions and Discovery disposition rather than deleting the observations.

## Independent reference and observation

The companion fixture records explicit hand-derived medians, deviations, counts and refusal conditions. The new RED observation tests exercise the already compiled quantile and missing-policy kernels using literal inputs; they do not implement a second robust-statistics engine or certify the future API. Remaining RED slices must bind likelihood, intervals, comparison and Pearson tests before GREEN is readied. No product mutation, dependency, distribution, or new Discovery admission; all HOLDs remain.
