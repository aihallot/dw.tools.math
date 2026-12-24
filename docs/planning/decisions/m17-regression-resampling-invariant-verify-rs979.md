# M17-W01-C03 — Independent regression invariants and resampling replay (RS979)

## Authority and scope

RS978 delivered 352 tests on its first attempt at f88f9ee20354e74fcbfcf7bb92f2714fbe591cf0, executor 0.1.83; [result](../../../.aura/workflow/reports/RS978/attempt-001.json) and [preparation proof](../../../.workflow/runs/RS978/preparation-proof.json). VERIFY remains active. All production code, package locks, historical evidence and HOLD states remain unchanged.

## Independent qualification

The [seven controls](../../../tests/projects/dw.tools.math.statistics.tests/M17RegressionResamplingInvariantVerifyTests.cs) extend the analytic references of RS978:

- Reverse rows and interchange predictor columns: coefficients follow the column permutation, unchanged SSE 4.
- Apply the response transformation 5 - 2y: intercept becomes 1, slopes -6 and 8, SSE becomes 16.
- Shift cubic predictor by one: binomial expansion gives coefficients (2, 2, -5, 2), preserving SSE 70.
- Reverse logistic rows and complement binary outcomes: coefficients negate, likelihood is invariant, observed score remains within the declared tolerance.
- Homogeneous outcomes and one-iteration exhaustion refuse; input arrays are not modified.
- At the final representable draw, seed equal to the generator increment makes the next raw word zero by modular arithmetic. A bound-three rejection cannot wrap; bound two accepts zero from the same immutable checkpoint.
- Serialize the first bootstrap checkpoint and continue into both permutation and bootstrap operations; frozen seed-zero binary choices determine both exact outputs and shared end position.

Numerical comparisons use fixture acceptance tolerances, not certified error bounds. Exact replay does not claim cryptographic security or independently distributed samples.

Retain the 352 prior focused controls, structural validators, graph guard, native plan parity and pinned authority. Local qualification remains pending. Current package-only qualification and API/Discovery disposition remain open; no publication, release, AgentCallable or BrokerReady admission is authorized.
