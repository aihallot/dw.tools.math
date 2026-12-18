# RS975 — Bounded binary logistic regression GREEN

RS974 succeeded at 26145fdc6a001098a94e678b35d8566686fdc333, allocated attempt 2: 323 tests passed, zero warnings and boundary violations. Attempt 1 passed all ten new linear/polynomial tests but missed one retained 39-type observation; the exact compiled roster was subsequently reconciled to 41.

Implement the RS969 contract on the existing RegressionStatistics64 facade. The new sealed LogisticRegressionFitResult64 has immutable coefficients and observed finite log likelihood, score infinity norm, declared tolerances and accepted iteration count. No prediction API, extrapolation, inference or general coefficient accuracy claim.

Reuse the exact bounded design construction and factor/project/solve path from RS974 rather than duplicate QR or solve. Validate all source and policy inputs before iteration: 2–16 rows, 1–16 effective columns, rows >= columns, finite predictors, binary outcomes, rank tolerance in (0,1e-6], score tolerance in [1e-12,1e-6], 1–64 iterations. The existence witness retains each unique exact design row with both binary outcomes and requires those rows to span by existing QR. Refusal means outside the admitted subset, not a diagnosis of separation.

Evaluate sign-split sigmoid and complement, stable log likelihood using LogP1 of the nonpositive-magnitude exponential, finite score and weights. Newton uses the square-root weighted design and residual RHS; attempt full step then up to 16 halvings, accepting only finite nondecreasing likelihood and refusing stagnation before criterion. Zero weight or numerical rank/solve failure refuses. Nonfinite trial candidates cannot be accepted. Return only at observed score infinity norm <= declared tolerance, possibly at initial zero. No partial result on exhaustion or refusal.

Ten focused product tests cover the grouped analytic optimum, no-intercept fit, immutable output, zero-iteration balanced initial solution, exhausted iteration budget, complete/quasi separation and nonspanning/nonreplicated refusal, rank and overflow refusals, malformed input, policy bounds and maximum rows. Retain the ten linear/polynomial controls; three compiled roster checks now account for 42 types. All historical ledgers, Discovery admission, package locks, package versions and HOLDs remain unchanged. No publication.

GREEN remains active; resampling remains open and VERIFY not-ready. Local compilation and validation are required. Roadmap 0.1.642.
