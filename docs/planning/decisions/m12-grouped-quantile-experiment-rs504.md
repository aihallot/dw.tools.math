# M12 — Grouped finite quantile experiment (RS504)

[RS503](https://github.com/aihallot/dw.tools.math/commit/f4d71e37a0fda66c3e0da503678fe4cdda6aa3d0) independently verified that the RS502 isolated selection candidate fails the small NearestRank non-regression gate despite target gains. Retain full sorting. The historical probe and retained identities are unchanged.

## Separate operation contract

Compare one group of independent current finite Evaluate calls with a fresh private sorted copy and repeated rank/interpolation in one benchmark-only group operation. Scope: immutable-for-the-duration finite nonempty sample arrays, valid probabilities and conventions, sample length within the existing finite limit, ordered queries (including duplicates), one result vector or first arithmetic refusal. No shared state between operations, mutation of caller input, deferred evaluation, public API, external enumeration guarantee or exact rational change. Both operations allocate and return the same result-vector shape; candidate validates finite sample values once per group. The experiment cannot establish equivalence for arbitrary changing or lazy enumerables.

Reuse the existing benchmark Measure, host/memory observations, locked audited net11 Release graph (44 RS499 inputs), independent quantile corpus patterns and paired raw observation format. One isolated build; the two modes execute in separate alternating processes using exactly the same binary. Only benchmark mode and fixture are added to the isolated graph; no product source changes. The 77 stable sample groups reuse the 1,540 per-query independent oracle cases (including 10 typed interpolation refusals, mixed signed zeros, extreme and subnormal data); require identical ordered vector or first arithmetic refusal and input bit immutability. The prior oracle digest must match. All six measurement workloads have independent ordered-result oracles checked outside timing. Each measured operation includes copying/sorting and result allocation, not precomputed sorted state.

| Workload | Sample size | Queries/group | Operations/batch |
| --- | ---: | ---: | ---: |
| grouped-small-single | 32 | 1 | 128 |
| grouped-small-eight | 32 | 8 | 64 |
| grouped-medium-four | 1024 | 4 | 16 |
| grouped-sorted-eight | 5000 | 8 | 4 |
| grouped-shuffled-eight | 65536 | 8 | 1 |
| grouped-repeated-sixteen | 65536 | 16 | 1 |

Fixed query roster and deterministic permutation seed 504 are in the fixture. Three alternating pairs, three warmups and seven measured batches per workload/launch; 252 raw samples, aggregate measurement budget 180 seconds, maximum report 1 MiB. Target is shuffled eight. Group-specific design interest requires at least 25% median allocation reduction or 20% median paired latency reduction on target, and no median allocation increase or paired median latency ratio above 1.15 on target and all four other multi-query workloads. Single-query is diagnostic only, not an equivalent public API performance claim. Correct but ineligible is a successful experiment. Preserve retained full report, source and binary identities and verify independently before any disposition; even eligibility would only justify a separate API-design decision, not admission. No publication or general performance claim.

## Attempt 001 correction — unused probe helper

The allocated RS504 attempt 001 applied the bounded payload and passed all ten preparation-safe structural validations. Focused validation stopped at compiler error CS8321 because the isolated probe retained the unused local function Arr from the previous measurement driver. [Durable failure evidence](https://github.com/aihallot/dw.tools.math/commit/3b2a76fc41b38b471d3a4cf709ebd4ed6c7400a0).

Remove only that unused helper; retain all workloads, oracle requirements, resource bounds, allocation and latency gates, and warnings-as-errors. No grouped measurement or candidate disposition was obtained from attempt 001. Preserve the same run, staged mutation provenance and correction history.
