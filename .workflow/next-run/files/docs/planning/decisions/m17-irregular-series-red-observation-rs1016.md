# RS1016 — Irregular series RED observation

Baseline: RS1015 d2a7923e6dd9d497f6c416eb4bd346ee3744d855, first-pass success, 600 focused tests, no mutation-boundary violation, plan 0.1.682. C02 RED becomes active, not done.

## Existing reusable responsibilities

- TemporalInstant carries an exact rational epoch coordinate in the explicit uniform-unix-seconds-v1 scale. No ambient clock, zone, tick quantization or leap-second fidelity.
- WindowedSeriesSample64 is an immutable timestamp/value pair; the operation validates the complete input, including outside-window observations.
- WindowedSeriesOperations64.AggregateUnweighted snapshots ordered disjoint positive half-open windows and strictly increasing finite observations, returns absent statistics for empty windows and accounts for excluded samples. No sorting, deduplication, inferred cadence, interpolation, imputation or time weighting. Reuse DescriptiveStatistics64. Maximum windows: 4096; sample bound is the existing statistics limit.
- ZonedCalendarWindowOperations.Build maps explicit ordered civil boundaries once each under a caller-selected versioned zone and resolution policy; rejects nonpositive mapped windows. Calendar labels must not masquerade as an equal elapsed-time grid.
- FiniteUniformSeries64 accepts explicitly uniform arrays and a declared finite positive sample interval; first differences and complete-window moving averages do not resample or interpolate.

## Frozen independent reference reuse

Reuse existing code, not copied test methods.

| Reference | Independent expectation |
|---|---|
| M14IndependentIrregularSeriesTests S01–S08 | literal means, sums, emptiness, duplicate/order/nonfinite refusal, no inferred cadence and replay |
| IS01–IS08 | half-open membership, gap/exclusion accounting, empty versus observed zero, unweighted statistics, exact rational separators |
| IS09–IS18 | whole-input refusal, invalid windows and budgets, nonfinite intermediate, snapshot and replay |
| IS19–IS20 | literal Brussels UTC boundaries with distinct elapsed durations, maximum empty-window count |
| IndependentRationalCoordinateGrid | existing 108 scenarios / 432 buckets with independent integer-coordinate comparisons |
| M14IndependentCalendarWindowTests W01–W08, CW01–CW18 | explicit offsets and exact boundaries, 23/25-hour civil days, strict gap/fold refusal, earlier/later fold resolution and exclusive ends |
| IndependentFullYearMidnightScan | existing independent calendar-window comparison |

Run the independent calendar-window class explicitly in addition to the retained 600-test focused cohort (including the entire temporal statistics test project). The two projects retain their existing dependency boundaries. The listed outcomes are expectations until RS1016 executes locally. No duplicated historical tests or production API changes.

## Unresolved RED contracts

Existing aggregation is not general point resampling. A future contract must specify exact target grid, alignment, explicit missing/observed distinction, interpolation or refusal policy and numeric/work limits. A distance contract must specify comparable units, exact timestamp alignment, missingness and normalization; no implicit join, fill or time warping. Seasonal analysis requires an explicit regular grid and period or a separately justified irregular method, with sufficient observations and qualified boundaries. Do not select or implement those algorithms here. GREEN, VERIFY, C03 and existing HOLDs remain unchanged. No package or Discovery changes.
