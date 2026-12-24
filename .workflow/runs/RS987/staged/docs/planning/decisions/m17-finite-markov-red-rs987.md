# M17 W01 C04 — Finite Markov RED refinement (RS987)

RS986 delivered 398 focused tests first pass at 15254558a5b1437aa49e2708d3a13ec49af914b4. Retain all earlier references.

## Candidate finite process
A homogeneous discrete-time chain has 1..16 states, indexed from zero, and an immutable defensive copy of a square matrix of nonnegative integer weights. Every row must sum exactly to the same explicit denominator D in 1..65536; zero weights are valid, zero rows are not. Validate dimensions, row totals and initial state before work. No implicit normalization, floating probability conversion, continuous time, rewards, policy, stationarity or convergence claims.

For a point initial state, propagate exact integer numerators by row-vector multiplication for 0..128 steps, denominator D^steps. Reuse BigInteger and existing ExactRational where needed; numerator and denominator at most 2049 bits under these bounds. Return immutable ordered probabilities, with exact mass one. No matrix exponentiation or external solver needed. Zero steps returns the point mass.

Sampling takes explicit SplitMix64Position and 0..4096 transitions, with a global raw-word budget 1..65536. Use existing SplitMix64Random.NextBoundedUInt64(D, remaining) and cumulative half-open integer intervals, including zero-weight skips. Each transition consumes a draw even for deterministic rows. Use a private generator reconstructed from the input position; return immutable path including initial state and final position only on complete success. On budget or counter exhaustion refuse without partial path; caller's original checkpoint remains unchanged. A zero-step path consumes no draws. Replay requires identical matrix, state, generator position and budgets; checkpoint alone is not model provenance. No cryptographic or statistical independence claim.

Independent fixtures cover exact two-state evolution, absorbing states, zero weights, frozen raw-word replay and counter exhaustion. These are RED references, not a production implementation. Precise API and refusal mapping remain for RED closure. All HOLDs and RS513 disposition retained.
