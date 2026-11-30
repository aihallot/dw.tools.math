# M12 — Isolated exact rational quantile selection experiment (RS506)

[RS505](https://github.com/aihallot/dw.tools.math/commit/24c3b9783aab2d845c1bca3dfff75a85d626e43c) independently verified grouped finite quantile design interest. Preserve that evidence for a separately authorized API design; no new public API is admitted. RS503's finite single-query selection rejection stands.

Compare the existing exact rational full-sort method with deterministic three-way selection for only the required ranks in a separate isolated candidate. Retain full sort for fewer than 256 observations and on exhausted per-selection work allowance of eight times the sample length; keep the same rank formulas, canonical exact arithmetic, probability/enum/count/operand validation order and 4096-bit intermediate budget sequence. Preserve exact knots, enumeration/disposal and caller immutability. No finite binary64 or production source change.

Use 44 pinned RS499 inputs, two isolated locked audited net11 Release builds and identical benchmark mode/fixture. Seven sizes, six patterns, eight exact probabilities and two conventions give 672 per-build reference cases. Reference ordering uses independent cross products and interpolation computes normalized numerator/denominator with BigInteger. Check exact canonical pairs and input immutability; require the same corpus digest across builds. Eleven separate controls cover typed refusals, count-before-operand, probability-before-enumeration, 4096-bit delta overflow, 8192-observation boundary, and bounded enumeration/disposal. Keep the prior quantile self-tests. Each measured workload has a separate exact reference check outside the timing window.

| Workload | Sample size | Operations per batch |
| --- | ---: | ---: |
| exact-small-type7 | 32 | 32 |
| exact-small-rank | 32 | 32 |
| exact-shuffled-rank | 4096 | 2 |
| exact-shuffled-type7 | 4096 | 2 |
| exact-repeated-type7 | 4096 | 2 |
| exact-long-bits-rank | 4096 | 1 |

Three alternating process pairs, three warmups and seven measured batches per workload/launch produce 252 raw samples. The target is exact-long-bits-rank, with deterministic 160-bit rational operands and seed 506. Material target gain requires at least 25% median allocation reduction or 20% median paired latency reduction; target and all five ordinary same-contract workloads require no median allocation increase and paired median latency ratio at most 1.15. Retain source, binary, oracle and raw measurement identities, aggregate measurement limit 180 seconds and report limit 1 MiB. Correct but ineligible is a successful experiment; require independent retained verification before rejection or integration. No generic dispatch, new API, replay of historical measurements or publication.
