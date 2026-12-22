# RS1018 — Bounded seasonal decomposition RED

Baseline RS1017 3f625b1e782957b9d2ede1d84378456031b0b85f: 621 tests, attempt 2, no boundary violations. RED remains active.

## Admission

Reuse exact TemporalInstant differences, explicit missing provenance from RS1017 and retained calendar windows. FiniteUniformSeries64 has complete-window moving averages but a distinct 32-sample domain and no centered seasonal decomposition; do not extend it silently or introduce a scientific dependency into the temporal statistics bridge.

Candidate additive classical decomposition only. Require a complete strictly increasing exact elapsed-uniform grid, explicit positive rational step and integer period p >= 2. Require at least 3p samples, at most 4096, caller count budget and period <= 64. Values finite, absolute magnitude <= 1e6. No inferred cadence, period, missing fill, extrapolation, multiplicative model, forecast or STL. Caller explicitly accepts any interpolated input upstream. Civil days with unequal elapsed duration refuse as a uniform grid.

Trend for odd p: centered p-point mean. For even p: average of the two adjacent p-point means (equivalently half weight at both ends of a p+1-point window). Trend absent at edges without complete support. Compute phase means of x minus trend using only supported indices, phase index i modulo p from the first input. Center phase means by subtracting their unweighted mean; require at least one supported value per phase. Seasonal component repeats these centered phase means over all input indices. Residual x minus trend minus seasonal only where trend exists. No partial result on invalid input or nonfinite arithmetic. No certified floating-point error bound. Preserve exact grid and immutable outputs.

## Independent prospective references

- S01 odd p=3, nine samples of 10 plus repeating [-2,0,2]: trend 10 at indices 1..7, seasonal [-2,0,2] repeated, residual zero at supported indices.
- S02 even p=2, six samples of 10 plus alternating [-3,3]: trend 10 at indices 1..4, seasonal [-3,3], residual zero.
- S03 p=3, nine samples of 2i+5 plus repeating [-2,0,2]: centered trend 2i+5, seasonal [-2,0,2], residual zero.
- S04 exact rational grid step 1/3 and translated epoch retain equal differences; unequal intervals refuse.
- S05 constant input has zero seasonal and residual; phase means sum to zero after centering.
- S06 missing, duplicate, descending, unequal cadence, nonfinite, over-limit, period 1/65, insufficient samples or budget refuse atomically.
- S07 even period p=4 with linear trend and zero-sum repeating [-3,-1,1,3], twelve samples: trend 2i+5 at indices 2..9, seasonal repeats, residual zero.

The new tests validate independent analytic references and exact grid arithmetic, not a nonexistent production API. Negative admission and output provenance must be tested against actual implementation in GREEN. Preserve all HOLDs and historical API/Discovery contracts. No production changes. RED closure is a separate review.
