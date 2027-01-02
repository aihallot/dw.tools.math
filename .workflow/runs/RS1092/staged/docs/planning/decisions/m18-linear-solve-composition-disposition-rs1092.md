# RS1092 — Bounded linear solve composition disposition

Baseline fde9dd492cbcb9f4211f04b2917ee4d8861610b0. RS1091 documentary readiness review; no T3 admission.

## Existing source and tests

BoundedLinearAlgebra64.cs (27b51509757a72bc06cbd413191e6b88d931fe99): Solve requires square matrix and matching RHS, calls FactorLu, applies row permutation and forward/back substitution, then recomputes maximum absolute residual. Relative residual is optional when matrixMax*xMax+rightMax is not finite positive; condition estimate is optional and only 2x2. Nonfinite intermediate returns typed refusal without solution. Preserve all existing semantics, threshold and dimension 16.

NumericalMatrices.cs (5992e2b82e56c9edca311a9e63d222c34b48ebae) already exposes SparseMatrix64.ToDense and FiniteMatrix64.Create. Explicit caller composition is possible without new API. Guard square shape and dimension <=16 before conversion in any future bounded caller; no implicit densification. The general storage cap 4096 does not widen solve capacity.

Historical M3W01C03Tests.cs (f63d2ed2ebd7743a71d98e2f47a81a3ed6a0f98f) covers exact hand solves, independent residual, singular/inconsistent/zero systems, permutation, threshold, shape, dimension and nonfinite refusal. M3W01C03T2Tests.cs (c2e10fd918bcabee87f93298a91b0ad85f1e37f0) covers dimension 16, conditioning, scaling and unavailable residual normalizer. Tests inspected, not rerun.

## Bounded observation proposal

No new sparse algorithm is justified by inspected evidence. Compare direct dense and explicit sparse-to-dense composition only on identical matrices and RHS. Candidate corpus: diagonal, tridiagonal, permutation and singular cases at n=1,2,4,8,16; n=17 refused before conversion by candidate caller. Construct b independently from known integer x using exact arithmetic. Include empty row, row swap, dyadic scales and near-singular threshold cases; compare statuses, exact residual, optional metadata and no partial result. Historical RS463 tolerance is corpus-specific; do not extend without independent justification.

Forward/back substitution together perform n(n-1) multiply-subtract pairs, residual n^2 products, and n divisions in back substitution, excluding LU and optional spectrum. At n=16 these are 240, 256 and 16 respectively. These are source-derived loop counts, not measured allocations or full work budget. Dense materialization has at most 256 logical cells (2048 coordinate bytes); actual copies, factorization and output allocations require measurement.

## Disposition

Prefer existing API and explicit composition; defer new sparse solver until named workload exceeds or cannot meet retained bounds. No new named consumer workload established. Recommend a single bounded observation using existing operations if separately admitted, otherwise retain no-change. T3 remains not-ready; no RED, source, tests, package, dependency, provider or plan mutation. Preserve all HOLDs, T4/T5, C02 and M19. Audio remains priority when missing evidence arrives.
