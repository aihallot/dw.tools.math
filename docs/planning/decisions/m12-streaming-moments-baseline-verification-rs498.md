# M12 — Independent retained streaming moments baseline verification (RS498)

[RS497](https://github.com/aihallot/dw.tools.math/commit/2e1dcd7dcc23d5fbf159934beab764fd091c5e6b) succeeded first-pass under DWF 0.1.82. The [ledger](../../engineering/m12-streaming-moments-evidence-rs497.json) projects its exact durable focused output. Reuse the statistical retained-baseline verifier for both quantiles and moments with distinct pinned identities and workload rosters. Preserve the historical quantile marker and original checkout scope.

Authenticate the retained moments report, all 31 input identities, three binary identities and producer/consumer copies; recompute the six workload summaries from 126 raw observations and reconcile three startup observations. Reject altered sample and digest controls. No measurement replay or rebuild.

| Workload | Median ns/op | Median bytes/op |
| --- | ---: | ---: |
| moments-small | 1246.09 | 120 |
| moments-pattern | 124293.75 | 120 |
| moments-long | 2093150.00 | 120 |
| moments-shifted | 120393.75 | 120 |
| moments-shifted-reverse | 114456.25 | 120 |
| moments-checkpoint | 11293.75 | 744 |

These are current-host observations. The non-checkpoint operations allocate 120 bytes per operation in this protocol; the checkpoint workload allocates 744 bytes. No inference of universal constant allocation, speedup or eligibility is made. The ordered checkpoint contract and atomic refusal controls remain the authority for future experiments. RED stays open; further numerical kernel observations and candidate dispositions are separate. Reconcile the evidence files and verifier command in the next controlled scope update. No production change or publication.
