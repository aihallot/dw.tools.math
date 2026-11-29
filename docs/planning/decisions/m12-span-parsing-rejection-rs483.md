# M12 — Span parsing experiment rejection (RS483)

[RS482 result](https://github.com/aihallot/dw.tools.math/commit/25181944464e03288dc5e5bed916acae907c25ce) succeeded first-pass. Both isolated builds matched all 1578 historical parsing cases (235 accepted, 1343 refused). The [ledger](../../engineering/m12-span-parsing-evidence-rs482.json) retains eight workload comparisons and the durable markers for 336 samples.

| Workload | Paired latency change | Baseline bytes/op | Candidate bytes/op |
| --- | ---: | ---: | ---: |
| rational-product-small | -33.02% | 0 | 0 |
| rational-product-cross-cancel | -19.46% | 1152 | 1152 |
| rational-product-long | 4.84% | 3296 | 3296 |
| rational-compare-long | 6.81% | 1664 | 1664 |
| rational-parse-small | 15.82% | 72 | 40 |
| rational-parse-decimal-long | -16.78% | 4352 | 4352 |
| rational-parse-fraction-long | -13.30% | 3080 | 912 |
| rational-parse-mixed-long | -38.05% | 4512 | 2280 |

Both long parsing targets meet the 25% allocation reduction and 1.15 latency safety gates. Small decimal parsing has median paired latency ratio 1.1582297977205052, above the predeclared 1.15 ceiling despite reduced allocation and large dispersion between pairs. The decimal safety gate therefore fails. Reject this candidate without relaxing thresholds or integrating production changes.

RS483 independently reconciles the retained source and binary identities, exact parser-only source delta, oracle markers, raw paired sample roster, medians and eligibility; two negative controls reject altered allocations and verdicts. No benchmark replay or publication. GREEN remains in progress. Next evaluate a bounded comparison candidate, preserving exact order and budgeted behavior; any reconsideration of parsing requires a distinct candidate and predeclared protocol.
