# RS1091 — M18 T3 bounded linear solve reuse readiness

Baseline ec2740ddf11975650d380d9b7d5f4d54596bd4ab. T2 closed; T3 remains planned/not-ready. Audio workload and acquisition evidence pending; independent educational documentary audit completed. Resume existing roadmap without changing priority or gates.

## Retained authority

RS1058 decomposition requires named bounded need, independent references, exact work limits and retained M3 gate before T3 readiness. BoundedLinearAlgebra64.cs (27b51509757a72bc06cbd413191e6b88d931fe99) already exposes FactorLu, Solve, FactorQr and restricted SingularValues2x2. MaximumDimension=16, default relative threshold 1e-12. Reuse existing dense solve before considering a sparse algorithm. CSR/CSC storage is not a solver. No implicit densification or larger dimension admission.

RS463 (docs/planning/decisions/m12-linear-algebra-budget-rs463.md, blob 0a0c25c7e4d90c653ed56c49be4e0f5d473c52e3) retains exact rational residual witnesses at dyadic scales 2^-100, 1, 2^100, finite-corpus 2^-40 acceptance, typed singular/near-singular and nonfinite refusals. Its relative residual convention is not an induced infinity norm. Do not generalize its corpus tolerance.

## Candidate comparison

A: no change, use existing dense solve within 16 dimensions. B: explicitly convert bounded sparse input to dense at caller boundary and reuse existing solve, only after verifying shape, storage and cost; no implicit conversion or new API. C: independent sparse solver only if named workload demonstrates a gap and separate admission. Prefer A/B; no candidate is admitted here.

Independent witnesses for a future observation: A=[[2,1],[1,3]], b=[4,7], x=[1,2]; row-swap A=[[0,1],[2,3]], b=[2,8], same x. Singular A=[[1,2],[2,4]], b=[3,6] has no unique solution; inconsistent b=[3,7] likewise. Near-singular dyadic perturbation and scale cases must preserve existing threshold and refusal semantics. Compare exact rational residual against reported floating residual separately. Test 16 and 17 dimensions, zero/empty sparse rows, nonfinite intermediate and no partial result. Candidate costs include explicit dense materialization (at most 256 cells within factor cap), factorization work, solve work and allocation; exact operation limits and observed costs remain to be established.

## Disposition

No named new workload or measured gap established by this slice. Keep T3 not-ready, T4/T5, C02, M19 and all HOLD/DEFER unchanged. Next inspect exact solve implementation and historical test corpus, reconcile named demand, then choose no-change or bounded observation before any RED. No code, tests, package, dependency, provider or plan mutation.
