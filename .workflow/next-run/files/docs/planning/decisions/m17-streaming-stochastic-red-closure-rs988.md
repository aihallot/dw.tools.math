# M17 W01 C04 — Bounded streaming and stochastic RED closure (RS988)

RS983–RS987 establish readiness, independent references and bounded contracts. RS987 delivered 402 tests at 7c7339405c8558ac0ee016e666f8d5df69b2ed01, attempt 2 after CS1717 correction; no boundary violations. No production implementation is claimed.

GREEN sequence: fixed-edge histogram and rank certificate; count windows; separate correctness-only moment combination; exact finite Markov propagation and bounded replay. Retain all reference tests and RS513 performance rejection. No changes to historical streaming checkpoint, exact batch quantiles or temporal windows.

API contracts: additive StreamingHistogram64 with defensive edge copy, Add, immutable histogram result and rank query; use ArgumentOutOfRangeException for invalid finite values/budgets/ranks, ArgumentException for malformed edges, InvalidOperationException for exhausted budget or unavailable accuracy. Count windows reuse FiniteDescriptiveStatistics64, return null until full, refuse arithmetic failures atomically. Separate pure moment combination accepts existing StreamingMomentsResult64 with coherent nullable shape and explicit count budget; validate sample/population consistency with finite binary64 rounding tolerance, no checkpoint or disjointness claim. Qualify against independent references before admitting public API. Markov model uses integer weights and exact rational output, immutable path and final SplitMix64Position; invalid dimensions/row totals refused, invalid bounds refused, exhaustion without partial result. Exact propagation and simulation limits remain those of RS987.

No new package, Discovery admission or HOLD lift. RED closure only; GREEN ready, VERIFY not-ready. Roadmap 0.1.655.
