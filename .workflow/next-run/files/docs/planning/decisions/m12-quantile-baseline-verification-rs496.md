# M12 — Independent retained quantile baseline verification (RS496)

[RS495](https://github.com/aihallot/dw.tools.math/commit/457bf7d45e8d260b7edfc977e6bfadb6f4ef708b) succeeded first-pass under DWF 0.1.82. The [ledger](../../engineering/m12-quantile-evidence-rs495.json) projects its exact durable focused output. Authenticate the retained raw report, copied inputs (including admitted budget and decoder deltas), three measured binary identities and consumer copies, recompute the nine workload summaries from all 189 raw measurements, and reconcile three startup observations. Reject altered sample and report digest controls. No measurement replay or rebuild.

Observed medians on this host and protocol:

| Workload | Median ns/op | Median bytes/op |
| --- | ---: | ---: |
| quantile-finite-small-type7 | 5039.84 | 328 |
| quantile-finite-small-rank | 4950.78 | 328 |
| quantile-finite-sorted | 576975.00 | 40072 |
| quantile-finite-reverse | 1088018.75 | 40072 |
| quantile-finite-shuffled | 6666150.00 | 524360 |
| quantile-finite-repeated | 1603150.00 | 524360 |
| quantile-finite-multiple | 598050.00 | 200424 |
| quantile-exact-small | 29956.25 | 1120 |
| quantile-exact-long | 7400950.00 | 131168 |

The spread of elapsed times is large on several workloads; these observations do not establish a performance gain, a universal latency promise or a regression threshold. A grouped operation includes five quantile evaluations and is not comparable to a single query without accounting for the workload. After independent verification, evaluate a bounded selection candidate only with a predeclared paired protocol and signed-zero, finite, exact and refusal parity. Do not silently introduce a multi-query API. Moments and other kernel RED evidence remain open. No GREEN transition, production change or publication.

The new evidence files and verifier command will be reconciled into canonical planning in the next controlled scope update; do not advance the RED lifecycle from this receipt alone.
