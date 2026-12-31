# RS1071 — Review the bounded M18 larger matrix and norm frontier

## Durable authority and scope

Baseline `97f9594dd01f19e06e4a336be2438ce6aa74b406`: RS1070 delivered on attempt 1, no prior failure or boundary violation. T1 and all three leaves are done. Its 36 passing tests, 8192 independent configurations, four Documented-only members, 32 production directions and exact 878-file source continuity remain binding. Its allocation maxima (CSR import/export 163928/65712, CSC import/export 180336/82120 bytes) concern existing interchange, not capacity evidence for new shapes.

Reviewed pinned sources:
- `src/projects/dw.tools.math.numerics/NumericalMatrices.cs` — `cb9c1a6a2cb8ecabb18e885f67ce7f7d2daa2096`
- `src/projects/dw.tools.math.numerics/BoundedLinearAlgebra64.cs` — `27b51509757a72bc06cbd413191e6b88d931fe99`
- `tests/projects/dw.tools.math.numerics.tests/M3W01C02Tests.cs` — `14ec7aa1cec3d788283803eb7d080b3d3f92a5d3`
- `tests/projects/dw.tools.math.numerics.tests/M3W01C03T2Tests.cs` — `c2e10fd918bcabee87f93298a91b0ad85f1e37f0`
- RS1057 consumer and gap review; RS1058 decomposition; RS1070 task closure, success report and preparation proof.

No product requirement, dependency or lifecycle transition changes. T2 and its three leaves stay planned/not-ready; T3–T5 and all unrelated HOLDs remain unchanged.

## Reuse and gap disposition

| Existing responsibility | Observed boundary and disposition |
| --- | --- |
| FiniteMatrix64 | Positive shape, checked cell budget 4096, immutable row-major storage, finite input/intermediate checks, Add and Multiply; matrix product separately capped at 65536 scalar products. Reuse representation and finite-result policy; do not make a larger duplicate matrix abstraction. |
| FiniteVector64 | Immutable bounded length 1–4096, finite values and Dot; a dot product is not a robust norm when intermediate square/sum overflows or underflows. No vector API expansion. |
| SparseMatrix64 | Canonical coordinate ordering, finite nonzero entries, positive shape/cell cap 4096, four qualified CSR/CSC members; offsets at most 4097, no implicit densification. Reuse Entries and skip implicit zeroes for a future sparse Frobenius norm; do not export CSR/CSC to calculate it. |
| BoundedLinearAlgebra64 | LU/QR/solve retain dimension cap 16; QR column scaling and private two-value HypotFinite demonstrate existing scaled arithmetic. Review shared scalar accumulator reuse before selecting an exact norm implementation; do not replace QR, solve or restricted 2x2 spectrum or alter their thresholds/refusal behavior. Their private helpers are not general public norms. |
| Existing M3 consumers | RS1057 found RegressionStatistics64 intentionally bounded to 16, exact Markov propagation distinct and MCDM draft not accepted. No new downstream need or quantitative capacity demand is established by these sources. |

## Candidate for separate readiness review (not admitted)

The explicit M18-W01-C03-R1 norms obligation supports a minimum provider-neutral Frobenius norm slice on existing dense and sparse matrices. Consider one shared scaled accumulator with two thin representation-specific traversals. Sparse work counts stored values only, not shape area; identical logical matrices must agree within declared tolerance. Frobenius is not an induced spectral norm, a condition estimate, or an enclosure.

Candidate recipe: scan finite magnitudes to obtain scale; return positive zero for all-zero or empty sparse input; otherwise accumulate squares of ratios to nonzero scale in fixed canonical order, multiply scale by square root once and refuse a nonfinite final result under existing ArithmeticException policy. No sum of unscaled squares, implicit exact conversion, provider, copy, sort or dense temporary. Compare this recipe to existing scaled QR/HypotFinite reuse and any existing shared scaled accumulation before selecting exact signatures. No production signature or fixture admitted.

Suggested independent witnesses for a later exact RED recipe:
- 2x3 [3,0,-4,0,0,12] -> 13; sparse independent literal coordinates and CSR/CSC import equivalence; transpose and sign/scale invariance; all-zero dense (including signed zeros) and empty sparse -> positive zero.
- Single positive/negative max finite and minimum positive/negative subnormal -> exact magnitude bits; [max,max] -> nonfinite-result refusal; [1e300,1e300] and [1e-300,1e-300] -> sqrt(2) times independently pinned scale, not infinity or zero; mixed extreme scales.
- Full 1x4096, 4096x1 and 64x64 ones -> 64, one nonzero -> its magnitude and empty -> zero; independent analytic references, not only dense/sparse agreement. Existing over-cap/zero/negative/overflow-shaped creation refusals preserved.
- For non-exact finite references, propose relative error <= 2e-12 with a separate at-most-two-minimum-subnormal absolute allowance only in the subnormal range. Freeze reference bit patterns, nonfinite refusal and numerical tolerance in a separate RED readiness review; no correctly-rounded, universal error or exact-enclosure claim.

Work budget candidate: at most two entry visits per admitted stored element (<=8192 visits), at most 4096 scaled square/accumulate steps, one sqrt and final product; zero auxiliary collection and constant scalar storage. Empty input must not perform ratio arithmetic. Define and observe phase counts, actual per-case allocated bytes with warmups and repeated samples, and justified allocation ceiling before GREEN readiness. Separate candidate observations from production measurements; do not borrow CSR/CSC byte ceilings for norms.

## Larger shapes: separate capacity gate

Retain 4096 cells/entries, 4097 offsets, 65536 matrix-matrix scalar products and M3 factor dimension 16. Even increasing only the cell limit changes dense creation/copy, matrix-vector work, CSR/CSC offset lengths/entry counts, allocation and refusal contracts, and potential consumer/runtime pressure. T1 qualification has no authority beyond its tested cap.

Before any capacity admission require a named consuming operation or specific Math-owned larger-shape reference workload with dimensions, density and necessary result shape; evaluate representation reuse, independent operation-count and allocation ceilings separately for creation/add/product/vector/transport/interchange as applicable; checked dimension and allocation arithmetic, refusal before materialization, maximum/over-budget witnesses, actual runtime measurements and compatibility/discovery gates. No arbitrary new cap, no increase of factorization dimension, no widening of M3 or T1, no provider and no package publication. Larger-shape responsibility remains open within T2; a successful norm slice alone cannot close T2 or C03.

## Exit

Record this frontier review only; replay retained M3W01C02 and M3W01C03T2 fixtures plus T1 qualification, validate the exact backlog-only refinement, unchanged native plan, cost disposition, source graph and 878-file continuity. After durable RS1071, separately decide T2 RED readiness for the minimum named norm slice, preserving the larger-shape HOLD and all other gates. No new test or implementation staged.
