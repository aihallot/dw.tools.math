# RS1019 — Bounded irregular series RED closure

Baseline RS1018 6d1fe51b5b5c498198207573100ea01440463346, first-pass success, 627 focused tests, no boundary violations. RS1017 succeeded on attempt 2 after correcting three constant MSTest assertions; no production mutation. The RED evidence is sufficient for the bounded candidate, not proof of an implemented API.

## Acceptance reconciliation

- Calendar-aware targets and windows: retain M14 versioned zone mapping, strict gap/fold policy, 23/25-hour days, exact half-open aggregation, 108 irregular scenarios / 432 buckets and independent calendar tests. No new zone dependency.
- Point resampling: RS1017 R01–R07 freeze exact targets, missing versus zero, explicit linear bracket and gap, exact rational alignment, whole-input validation and count bounds.
- Aligned distance: D01–D05 freeze L1/L2, identical timestamps, common caller-established units, no implicit joins or normalization, nonpartial overflow refusal.
- Seasonal analysis: RS1018 S01–S07 freeze exact elapsed grid, explicit period, odd/even centered trend, centered phase means, edge absence and residuals. No hidden imputation or period inference.
- Negative cases against absent production operations remain GREEN obligations. The 627 tests include 14 prospective reference methods, not 14 production API tests.

## First GREEN slice

Keep WindowedSeriesSample64 and TemporalInstant as existing input authorities. Add a separate point resampling operation surface in temporal.statistics rather than modifying AggregateUnweighted. Candidate signatures use IReadOnlyList<WindowedSeriesSample64>, IReadOnlyList<TemporalInstant>, explicit positive source/target budgets <=4096; exact-only overload and separate explicit linear overload with positive exact elapsed maximum bracket duration. Reuse shared private snapshot/order validation where it preserves historical semantics. Output immutable ordered points with timestamp, nullable finite value, explicit observed/interpolated/missing provenance and exact source bracket endpoints for interpolation; no mutable array exposure. Validate all inputs before output; fail with existing argument/arithmetic exception conventions, no partial result. Exact-only first, linear next if necessary; distance and seasonal remain separate bounded slices.

Before each new public type, inspect and explicitly update current exact compiled roster tests without weakening historical signature assertions. Keep existing four types and method signatures, historical source pins and Discovery exposure unchanged until documented disposition. No provider, zone, scientific, AURA or Decision dependency. Calendar targets remain caller supplied. Verify numeric stability and exact rational conversion limits before linear implementation; no silent underflow-to-zero for a nonzero fraction or unrepresentable result. No package publication.

Close RED and ready GREEN only; VERIFY and C03 remain not-ready. All existing HOLDs unchanged. No production changes in RS1019.
