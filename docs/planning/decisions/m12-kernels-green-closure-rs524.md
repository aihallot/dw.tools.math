# M12 — Measured statistical and numerical kernels GREEN closure (RS524)

The [RED closure](m12-kernels-red-closure-rs501.md) established three independently verified baselines and bounded candidate order. GREEN now has eight measured dispositions. Every retained experiment has an independent successful verification; the grouped-query verification RS505 succeeded after one preselection refusal (no allocated failed attempt).

| Hypothesis | Measured | Independent verification | Disposition |
| --- | --- | --- | --- |
| Finite single-query selection | RS502 | RS503 | Rejected: ordinary small NearestRank regression; keep full sorting. |
| Grouped finite quantile queries | RS504 | RS505 | Design interest only: distinct query contract; separate API design, no public API admitted. |
| Exact quantile selection | RS506 | RS507 | Admitted: RS508 integration independently verified by RS509. |
| Generic Math ordered kernels | RS510 | RS511 | Rejected: target materiality not reached; retain ordered specialized implementation. |
| Streaming moments merge | RS512 | RS513 | Rejected: materiality and non-regression fail; preserve ordered Add and checkpoint semantics. |
| Contiguous numerical access | RS514 | RS515 | Admitted: RS516 integration independently verified by RS517. |
| Immutable numerical output allocation | RS518 | RS519 | Admitted: RS520 integration independently verified by RS521. |
| Elementwise SIMD addition | RS522 | RS523 | Rejected: target ratio 0.9329073482428115 versus required 0.80; preserve scalar addition. |

Eight experiments cover 53 workload definitions and 2,226 raw paired observations across distinct protocols; do not pool these as one performance estimate. The three integrated changes are confined to two product source files. Reordered SIMD/TensorPrimitives reductions are not a same-contract replacement for the existing ordered scalar reductions. No separate TensorPrimitives implementation was measured here; it is outside this ordered-contract admission. Existing independently qualified LU/QR/spectrum boundaries remain unchanged. The grouped-query result is not a production capability.

Authenticate the eleven independent retained verification receipts, including their exact marker and failure lineage, and verify current qualified numerical and quantile source lineage and unchanged streaming moments. Reconcile the final SIMD evidence and decision in canonical planning. Advance only native GREEN to done and verification to ready; reconcile canonical lifecycle after durable delivery.

No new measurements, builds, test replay, production changes, public API, package publication or Discovery exposure. Final integrated acceptance, compatibility and Discovery disposition are separate verification work.
