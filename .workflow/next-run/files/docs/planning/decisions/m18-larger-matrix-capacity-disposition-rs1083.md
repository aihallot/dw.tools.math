# RS1083 — Dispose the bounded M18 larger matrix capacity obligation

## Durable evidence and scope

Baseline `8c9105cb074f0e6855a82af3536be10474e3cc39`: RS1082 delivered at first pass, executor 0.1.85, without mutation-boundary violations. T2 RED/GREEN/VERIFY are done; T2 itself remains in progress. The exact 70 test identities and 81 production, 80 candidate, one RED, three VERIFY and 166 sparse observation rows reproduce RS1081. The 8192 independent norm configurations, 16384 direct calls, 25 refusals and two Documented-only members remain qualified. The observed 190 successful norm allocation samples are zero bytes at the recorded runtime; they do not justify larger construction or transport budgets.

## Named demand review

Review RS1057 and RS1071 and the current baseline sources, not a conjectured consumer. RegressionStatistics64 calls bounded QR and solve and explicitly refuses rows and predictor counts beyond the 16-dimensional limit (including the intercept). No admitted extension is identified. FiniteMarkovChain64 uses exact integer weights and BigInteger propagation; approximate matrix widening would not substitute for its exact contract. MATH-XR-003-mcdm.md remains an unsent draft and SquareMatrix remains a HOLD, with no accepted recipient shape or operation. The M7 tensor shape deferral remains separate. These are bounded reviewed evidence, not a survey of all external consumers. Neither the accepted CSR/CSC deliverable nor the Frobenius references beyond their existing 4096-cell/entry domain establish a concrete larger-shape workload. No named consuming operation or Math-owned larger workload with dimensions, density and result shape is established by these reviewed records.

## Capacity and operation-specific gate

| Responsibility | Retained limits and costs | Required evidence before widening |
| --- | --- | --- |
| Dense creation, addition, provider copies | positive shape; checked cells <=4096; each dense binary64 scalar payload <=32768 logical bytes, excluding headers, temporaries and copies | independently bound input enumeration, allocation, result area, arithmetic and refusal before materialization |
| Dense matrix product and matrix-vector/dot | result cell cap and independent <=65536 matrix-matrix scalar products; matrix-vector work bounded by admitted cells; vectors <=4096 | exact inner/output dimensions, checked scalar-work equations, independent output-size/byte limits and maximum/over-budget refusal |
| Sparse coordinate creation and ToDense | <=4096 shape cells and entries; ToDense materializes area | separate nnz, shape, sorting/copy and densification budgets; no inference that low density permits a larger logical shape |
| CSR/CSC interchange | offsets <=4097; logical compressed arrays <=65540 bytes (4*4097+12*4096); observed maxima CSR import/export 163928/65712 and CSC import/export 180336/82120 bytes at retained cases | bound major/minor dimensions, offsets, nnz, copies and phase work separately; typed malformed/over-budget refusals; measure actual allocations with warmups |
| Frobenius | dense stored cells or sparse nnz <=4096; at most 8192 visits, 4096 ratios, one sqrt/product on nonzero path; observed zero-byte allocations, constant scalar auxiliary storage | independent witnesses including overflow/subnormal, checked work and actual direct-call allocation on new shapes; no extrapolation of existing samples |
| LU/QR/solve and 2x2 spectrum | factor dimension <=16, existing restricted spectral estimate and thresholds | separate named factorization or solve contract and numerical/work/storage evidence; no implied increase |
| Approximate IR transport | bounded dense cells, explicit finite binary64 conversion and rejected exact rational coercion | separate checked object/serialization and materialization budgets, compatibility and refusal witnesses |

## Disposition: DEFER wider capacity

Keep the original larger-shape obligation visible as deferred with re-entry gates; do not claim it implemented. Require a named consumer or Math-owned workload, dimensions/density/result shape, operation-specific checked work and storage caps, preallocation refusal and overflow boundaries, independently pinned maximum and just-over-cap witnesses, actual measured allocations/work/runtime, compatibility and explicit API/Discovery disposition before future admission. No arbitrary new cap, no new provider, no public package, no AgentCallable/BrokerReady or other HOLD change. Preserve source, tests, metadata, native plan, original acceptance and all other gates. This run records the documentary decision only; a separate durable review must decide T2 closure with explicit retained deferral. No automatic task transition.
