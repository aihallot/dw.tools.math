# M12 — Exact binary64 decoder experiment eligibility (RS487)

[RS486 result](https://github.com/aihallot/dw.tools.math/commit/e5955f882094763542189765d32269a0b5fe0021) succeeded first-pass. Both isolated builds passed 24564 finite cases and six nonfinite refusals. The [ledger](../../engineering/m12-binary64-decode-evidence-rs486.json) retains all twelve workload comparisons and durable markers for 504 samples.

| Workload | Paired latency change | Baseline bytes/op | Candidate bytes/op |
| --- | ---: | ---: | ---: |
| rational-product-small | 39.38% | 0 | 0 |
| rational-product-cross-cancel | -3.53% | 1152 | 1152 |
| rational-product-long | -2.23% | 3296 | 3296 |
| rational-compare-long | 9.87% | 1664 | 1664 |
| rational-parse-small | 30.82% | 72 | 72 |
| rational-parse-decimal-long | 30.91% | 4352 | 4352 |
| rational-parse-fraction-long | 46.56% | 3080 | 3080 |
| rational-parse-mixed-long | 44.95% | 4512 | 4512 |
| binary64-decode-small-ordinary | -3.64% | 160 | 160 |
| binary64-decode-subnormal-ordinary | 6.09% | 480 | 480 |
| binary64-decode-integer-ordinary | 10.54% | 320 | 320 |
| binary64-decode-dyadic-long | -31.78% | 528 | 456 |

The long dyadic target met the material gain via median paired latency ratio 0.6821728691476591, despite allocation reduction below 25%. All four decoder safety gates passed. The eight historical workloads are diagnostics, not eligibility gates; several show dispersion or regression, which prevents extrapolating a global speedup. The candidate is eligible under the unchanged bounded protocol, not integrated or generally certified.

RS487 independently verifies retained identities, exact decoder-only source delta, six identical benchmark edits, oracle markers, the twelve-workload roster, medians and eligibility. Reuse the paired verifier with an explicit decoder decision scope. A preparation-safe receipt validation compiles the verifier without local artifacts. Two negative controls reject altered allocations and a flipped eligibility decision. No rebuild, benchmark replay, production change or publication.

GREEN remains in progress. Before integrating the candidate, separately qualify the forward exact-to-binary64 scalar and atomic matrix contracts against the exact candidate Quantities binary, preserving the RS462 bit, error, refusal and 4096-bit budget oracles. Do not infer improved forward rounding performance. The three preceding rejected candidates remain excluded.
