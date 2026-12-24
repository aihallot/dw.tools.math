# M12 — Rational comparison experiment rejection (RS485)

[RS484 result](https://github.com/aihallot/dw.tools.math/commit/c892a1b2369a41864afbb63ad76a10b0f632b190) succeeded first-pass. Each isolated build passed 1089 ordered comparison cases. The [ledger](../../engineering/m12-comparison-evidence-rs484.json) retains ten workload comparisons and durable markers for 420 samples.

| Workload | Paired latency change | Baseline bytes/op | Candidate bytes/op |
| --- | ---: | ---: | ---: |
| rational-product-small | 3.65% | 0 | 0 |
| rational-product-cross-cancel | 1.90% | 1152 | 1152 |
| rational-product-long | 29.32% | 3296 | 3296 |
| rational-compare-long | -91.88% | 1664 | 1152 |
| rational-parse-small | -5.28% | 72 | 72 |
| rational-parse-decimal-long | -0.04% | 4352 | 4352 |
| rational-parse-fraction-long | -8.64% | 3080 | 3080 |
| rational-parse-mixed-long | 22.19% | 4512 | 4512 |
| rational-compare-small-ordinary | 70.18% | 0 | 0 |
| rational-compare-long-ordinary | 105.74% | 1664 | 2240 |

The targeted near-unit comparison met the material and safety gates (median paired ratio 0.08121005036967216). Small ordinary comparison had ratio 1.7018072289156625 and large ordinary comparison ratio 2.05739256880595 with increased allocation. Both ordinary safety gates fail. Reject this candidate under its unchanged predeclared decision rule. Seven non-comparison workloads are diagnostic and do not determine eligibility.

RS485 independently verifies the retained identities, exact comparison-only product delta, identical seven benchmark edits, oracle markers, ten-workload sample roster, medians and decision. Reuse the existing paired-verification logic with explicit comparison scope. A cheap preparation-safe receipt validation compiles the retained verifier without replaying benchmarks or requiring local artifacts; the focused validation checks retained artifacts. Two negative controls reject altered allocations and verdicts. No production change or publication. GREEN remains in progress. Next assess conversion hot paths against exact loss and rounding contracts; a reconsidered comparison candidate requires its own bounded protocol.
