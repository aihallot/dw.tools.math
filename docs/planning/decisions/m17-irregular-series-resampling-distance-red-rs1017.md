# RS1017 — Bounded point resampling and series distance RED contracts

Baseline: RS1016 f267e074cda0497f960e40a10dd3c45d8da508a0, executor 0.1.83, first-pass success, 613 focused tests. RED stays active. The following references are prospective; no production API or package is admitted by this run.

## Reuse and scope

Reuse TemporalInstant's exact rational uniform-seconds scale and WindowedSeriesSample64's timestamp/value pair. Keep WindowedSeriesOperations64.AggregateUnweighted unchanged: its half-open interval aggregation is not point interpolation. Calendar window construction remains explicit and versioned. A civil-day grid (including 23/25-hour days) is not an elapsed-uniform grid. No new zone resolver, timestamp type or implicit conversion.

## Point resampling

- Caller supplies a nonempty strictly increasing finite-length sequence of exact target instants, independently of the source. Validate both complete inputs before producing results; source instants are strictly increasing, observations finite, no sorting, coalescing, implicit cadence or timestamp rounding. Empty source is valid and produces all missing targets.
- Default admitted policy is exact match only. An explicit alternative may request linear interpolation between adjacent observations, with an explicit positive exact maximum bracket duration. A matching source observation always wins; outside support, or a bracket wider than the limit, is missing. Equality at the limit is admitted. No extrapolation, forward fill, backward fill or interpolation over an unqualified gap.
- Return one ordered point per target, with explicit Observed / Interpolated / Missing provenance and absent numeric value for Missing (never NaN or zero as sentinel). Expose source bracket provenance for interpolated points; input observations not on the target grid are not silently inserted. Do not equate interpolated points with observations.
- For a strict bracket a < t < b, the reference is y(a) + (y(b)-y(a)) * (t-a)/(b-a), using exact timestamp differences before any conversion to binary64. Implementation may use an algebraically stable equivalent. No claims of a certified error bound. On unrepresentable or nonfinite arithmetic refuse the whole operation, not a partial output. Preserve observed finite values exactly.
- Proposed bounded first slice: caller-supplied positive source/target count budgets, each at most 4096; reject oversize prior to copying or allocating outputs; linear scan after validation; inherited exact-rational resource limits apply. No unbounded grid generation. Source/target snapshots and deterministic replay required.

## Aligned series distance

- Both inputs must represent the same caller-established quantity/unit; scalar numerical operations do not infer units. No automatic unit conversion, calendar matching, positional alignment of unrelated timestamps, nearest-neighbor matching, intersection, resampling, imputation or dynamic time warping.
- First slice requires identical ordered exact timestamps, nonempty support, finite admissible values at every position, and no Missing points. The caller deliberately supplies complete comparable values (including explicitly admitted interpolated values, if any). Misaligned grids, missing values, invalid order or nonfinite observations refuse the entire computation.
- Admit unweighted L1 = sum |a_i-b_i| and L2 = sqrt(sum (a_i-b_i)^2). No hidden mean normalization, time weighting or standardization. The result is in the caller-established common value unit. Identity, nonnegativity and symmetry; no distance on an empty grid. Bound count as above; use stable arithmetic or explicit nonpartial refusal for unsupported numeric ranges. Qualification of stronger floating-point behavior is a GREEN/VERIFY obligation.

## Frozen independent prospective fixtures

The test-only M17IrregularSeriesRedContractTests uses literal small rational/integer references, not a second production resampler. Its arithmetic checks validate the reference values and exact temporal distinguishability, not the as-yet absent production operations.

| ID | Input / expected disposition |
|---|---|
| R01 | source (0,0),(2,6); targets -1,0,1,2,3; exact-only values absent,0,absent,6,absent; observed zero distinct from missing. |
| R02 | source (0,0),(2,6); targets 1/2,1,3/2; explicit linear with max gap 2 gives 1.5,3,4.5; max gap 1 gives all missing. |
| R03 | source (0,4),(1,8),(3,2); targets 1/2,1,2; max gap 1 gives 6 interpolated, 8 observed, missing; max gap 2 gives 6,8,5. |
| R04 | timestamps 1/3 and 2/6 are equal; 1 and 999999999/1000000000 are distinct. Fractional target 1/3 remains exact; no CLR tick quantization. |
| R05 | empty source / two valid targets -> two missing; one source -> match only; targets outside source range -> missing even under linear policy. |
| R06 | duplicate or descending source/target, null entries, empty target, nonfinite value even outside target support, invalid gap limit, zero/excessive budgets, count 4097 -> whole-input refusal. |
| R07 | epoch translation by 1000000000 preserves exact relative fractions and numeric interpolation; a civil label sequence alone cannot supply an elapsed cadence. |
| D01 | same timestamps [0,2,5], values [1,4,0] vs [4,0,0] -> L1=7, L2=5; swap unchanged, identity zero. |
| D02 | same timestamps [0,1], [0,0] vs [3,4] -> L1=7, not 3.5; L2=5, not sqrt(12.5). |
| D03 | same values, timestamps [0,2] vs [0,3] -> refuse, not zero; exact rational equivalence 1/3 vs 2/6 is allowed. |
| D04 | empty, unequal counts, missing point, duplicate/order mismatch, nonfinite observation, incompatible units or over-budget -> refuse, no partial distance. |
| D05 | [double.MaxValue] vs [-double.MaxValue] -> unrepresentable distance must refuse; no success containing infinity. |

Local RED validation executes independent analytic arithmetic and temporal exactness references plus all retained 613 regression tests. R05/R06/D04/D05 and policy-specific dispositions remain frozen negative expectations for actual production tests in GREEN; do not claim they have passed a nonexistent API. No seasonal contract yet; next run freezes seasonal input/grid/period and decomposition references, then RED closure requires all acceptance gates. All existing HOLDs, C02 GREEN/VERIFY and C03 remain unchanged.
