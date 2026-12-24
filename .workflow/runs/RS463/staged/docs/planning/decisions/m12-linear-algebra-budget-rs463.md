# M12 — Operation-specific bounded linear algebra budgets (RS463)

[RS462 result](https://github.com/aihallot/dw.tools.math/commit/59a75a12cd74a18a6ff78d2e0d9e28cff1688f3e) and [report](https://github.com/aihallot/dw.tools.math/blob/59a75a12cd74a18a6ff78d2e0d9e28cff1688f3e/.aura/workflow/reports/RS462/attempt-001.json): first-pass, 20 expected IEEE bit fixtures, nine typed refusals and four explicit matrix-policy controls. [Ledger](../../engineering/m12-binary64-conversion-evidence-rs462.json).

Reuse the compatibility verifier and retained Numerics and IR DLLs with the repaired Quantities dependency. Authenticate 294 pinned inputs (two admitted deltas) and ten selected artifacts before and after. No restore, rebuild or production code change.

For each of three positive dyadic scales (2^-100, 1 and 2^100), admit two square 2x2 systems with independently known integer solutions, one requiring a row swap. Separately qualify QR on one square and one tall full-rank matrix. Check the following operation-specific budgets against exact rational arithmetic on the actual binary64 outputs, using independently decoded dyadics rather than production matrix multiplication.

| Quantity | Corpus acceptance bound |
| --- | --- |
| Solve forward component error | 2^-40 |
| Solve exact residual max absolute component, divided by scale | 2^-40 |
| Reported absolute residual divided by scale; reported relative residual | 2^-40 each |
| LU max component of L*(U/scale) - P*A_unscaled | 2^-40 |
| QR max component of Q*(R/scale) - A_unscaled | 2^-40 |
| QR max component of transpose(Q)*Q - I | 2^-40 |
| Diagonal 2x2 spectrum singular values divided by scale; condition ratio | 2^-40 absolute error |

Each dyadic scaling is exactly representable for this finite normal-range corpus. Do not reinterpret the product's relative residual (matrix max element * solution max element + RHS max element) as an induced matrix infinity norm. The independent exact residual and reported floating residual are separately bounded, not assumed bit-identical. The numerical error bounds are distinct from the existing pivot/rank threshold 1e-12 and the maximum permitted threshold 1e-6; do not change these or the 16-dimensional solver/factorization cap. Spectrum is only 2x2, not a full SVD.

Exercise eight typed refusal cases (singular and near-singular solve, solve dimension cap, solve nonfinite intermediate, rank-deficient and near-dependent QR, QR dimension cap, spectrum nonfinite intermediate), three invalid-request exception cases, and two explicit lower-threshold controls, one for solve and one for QR. No partial numeric result on typed refusal. Confirm admissible near-diagonal cases with an explicit lower threshold without widening the default. All tolerances are finite-corpus qualification criteria, not universal forward-error, conditioning, or backward-stability claims. Do not claim all numerical families are qualified. Remaining C03 vocabulary, selected alias compatibility, Discovery and operational documentation require separate disposition; M13 complete API accounting and M11 distribution remain unchanged.
