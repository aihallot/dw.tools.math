# M12 — Cross-cancellation experiment rejection (RS481)

[RS480 result](https://github.com/aihallot/dw.tools.math/commit/2b8a9e99ea091b33455107f7b755582caf341ebe) succeeded first-pass. Its [ledger](../../engineering/m12-cross-cancellation-evidence-rs480.json) records 336 measured samples from six processes and the 440-case oracle per build.

| Workload | Paired latency change | Baseline bytes/op | Candidate bytes/op |
| --- | ---: | ---: | ---: |
| rational-product-small | 18.69% | 0 | 0 |
| rational-product-cross-cancel | -27.79% | 1152 | 576 |
| rational-product-long | 19.55% | 3296 | 3296 |
| rational-compare-long | -12.11% | 1664 | 1664 |
| rational-parse-small | 1.49% | 72 | 72 |
| rational-parse-decimal-long | -11.85% | 4352 | 4352 |
| rational-parse-fraction-long | -36.50% | 3080 | 3080 |
| rational-parse-mixed-long | -11.58% | 4512 | 4512 |

The cross-cancelling target achieved the material gain and target safety gates. The median paired ordinary small and long ratios exceed 1.15; the small workload has substantial dispersion. The predeclared gate is authoritative despite that dispersion and despite a lower pooled small median. Reject the candidate; retain the exact current production multiplication. This is a successful experiment, not a failed run or an admitted optimization.

RS481 independently verifies the retained report, source and binary hashes, three paired ratios per workload, pooled allocation medians and the exact eligibility calculation, without rebuilding or rerunning the experiment. Two negative controls reject altered data and verdicts. Next evaluate an isolated span-based parsing candidate focused on fraction and mixed-number allocation; preserve exact parsing, whitespace and sign behavior, and typed refusals. The existing decimal span concatenation remains untouched. GREEN stays in progress. No new public API, production change or publication.
