# M12 — Numerical and statistical kernels RED readiness (RS494)

[RS493](https://github.com/aihallot/dw.tools.math/commit/61ab162203747d08a485bc2631ab9ebdcba19459) completed native C01. Reconcile its three completed nodes from the durable receipt and ready only C02, its task and RED. Preserve the original accepted C02 scope.

## First bounded measurement

Inspect the existing `QuantileStatistics64.Evaluate` and `EvaluateExact` overloads. Both materialize a bounded sample and sort it. Type7 interpolates at (n-1)p; NearestRank selects max(1, ceil(np)). The finite path has a 1,000,000 observation ceiling, the exact path 8,192, and exact operands/intermediates retain their existing bit budget. Reuse M11 larger-sample and independent verification tests; the existing benchmark includes only a repeated-pattern finite median, so it is not sufficient as the new selection baseline.

Next prepare a bounded current-source isolated net11 measurement with locked audited restore, independent hand-derived and sort-based oracles, and measured elapsed time/allocation. Start with finite single-query and repeated-query workloads (same input, multiple probabilities, including endpoints), plus exact rational controls. Include deterministic sorted, reverse, repeated, mixed-sign and representative small/large samples; use a fixed recorded seed for nontrivial permutations. Preserve enumeration order, count/budget refusal, exception type and parameter, nonfinite and interpolation-overflow refusal, exact knots and signed-zero bit patterns. Equal values can compare equal but have distinct zero bits, so selection cannot silently substitute a different equal item. Require caller input preservation and enumeration/disposal behavior. No cancellation guarantee is invented for the existing APIs, which have no cancellation parameter.

Reuse the benchmark tool and existing isolated measurement/report pattern. Refine the exact workload roster, repetition count, oracle controls, commands and timeout in the next RED run. Measure before selecting an implementation; selection, repeated sorting, contiguous storage, Span, Generic Math and SIMD are hypotheses only. Keep streaming moments (fixed-origin shifted Welford, constant state, versioned same-order checkpoint and atomic refusal) and other numerical kernels as subsequent separately bounded evaluations. Merging or reordering floating operations would need explicit compatibility evidence, not silent reassociation.

No production changes, new API, measurement result, candidate eligibility, Discovery exposure or package publication in RS494.
