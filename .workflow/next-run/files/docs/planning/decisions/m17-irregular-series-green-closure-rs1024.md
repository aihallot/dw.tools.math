# RS1024 — Bounded irregular series GREEN closure

Baseline RS1023 532c19776e664fd642c3235b23e0f8209b6f1fa3, first-pass success, 651 focused tests, no boundary violations. RS1020–RS1023 each succeeded first pass. All four implementation slices are present; close GREEN only, not VERIFY.

## Acceptance reconciliation

| Slice | Evidence | Bounded disposition |
|---|---|---|
| RS1020 | 633 tests | Exact point matching, missing distinct from zero, immutable provenance, rational equality, count ceilings |
| RS1021 | 639 tests | Explicit positive bracket duration, exact matches win, no extrapolation, rational weighted interpolation and checked binary64 conversion |
| RS1022 | 645 tests | Identical ordered timestamps, common declared unit, complete values, unnormalized L1/L2, scaled L2 and refusal of nonfinite differences |
| RS1023 | 651 tests | Explicit exact elapsed step and period, centered odd/even trend, centered phase means, edge absence, immutable decomposition |

Retained calendar and irregular aggregation tests continue to execute, including versioned zone context and DST boundaries. Historical aggregation signatures and source pins remain unchanged; live temporal.statistics roster is ten types. No project graph expansion, package publication or Discovery admission. No hidden imputation.

## Independent VERIFY obligations

- Independent rational-coordinate target oracle across multiple source/target sizes, exact equality and near-boundary fractions; compare provenance and bracket endpoints, not just values.
- Independent analytic interpolation with translated epoch, non-dyadic values, gap equality and rejection, null/invalid input and arithmetic refusal; check exact-only behavior remains unchanged.
- Independent integer distance oracle, symmetry and identity, unnormalized values, unequal grids and missingness, extreme finite magnitudes. L1 sums rounded binary64 differences; L2 scaled accumulation is approximate, not a certified norm error bound.
- Independent seasonal references beyond GREEN fixtures: nonzero residual, unequal phase support, reconstruction and zero-sum phases within explicit test tolerance, period and count limits, exact elapsed grid rejection across civil DST boundaries. No certified floating-point error bound.
- Inspect actual compiled signatures and all six new types relative to historical four; source-pin current implementation, document exposure separately, preserve historical Discovery records and no new AgentCallable/BrokerReady.
- Confirm all retained regressions, native roadmap parity and evidence. Any discrepancy requires correction before final closure.

No production changes in RS1024. GREEN done and VERIFY ready only after local success; C03 and all HOLDs remain unchanged.
