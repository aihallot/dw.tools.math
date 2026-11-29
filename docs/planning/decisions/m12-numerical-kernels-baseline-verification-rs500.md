# M12 — Independent retained finite numerical kernels baseline verification (RS500)

[RS499](https://github.com/aihallot/dw.tools.math/commit/7ed1fa2bbbde44603d03c65bdbc5f8c1906f8cc3) succeeded first-pass under DWF 0.1.82. The [ledger](../../engineering/m12-numerical-kernels-evidence-rs499.json) projects its exact durable focused output. Extend the existing retained baseline verifier to the expanded project-only benchmark graph, with independently pinned identities and workloads. Historical quantile and moments verification retains its earlier checkout and three-binary roster.

Authenticate the retained report, the 44 expected input identities (31 existing plus 13 pinned IR/Numerics inputs), five binary identities and producer/consumer copies, and the expanded project-only lock graph. Recompute six workload summaries from 126 raw observations and reconcile three startup observations. Reject altered sample and digest controls. No replay or rebuild.

| Workload | Median ns/op | Median bytes/op |
| --- | ---: | ---: |
| numerical-dot-small | 276.95 | 0 |
| numerical-dot-long | 27578.13 | 0 |
| numerical-matrix-add | 95843.75 | 65664 |
| numerical-matrix-vector | 38118.75 | 1144 |
| numerical-matrix-product-small | 21628.13 | 1152 |
| numerical-matrix-product-budget | 251600.00 | 16512 |

Dot products recorded zero allocation in this protocol; the matrix outputs have materially different allocation profiles. These observations do not establish a speedup, a universal allocation guarantee or eligibility of SIMD or a storage candidate. Preserve scalar accumulation order, finite intermediates, signed-zero bits, shape/work limits and immutable input semantics when considering any candidate.

RED remains in progress. Reconcile the evidence and verifier command in the next controlled scope update, then consolidate the candidate hypotheses and explicit dispositions before RED closure. No production change or publication.
