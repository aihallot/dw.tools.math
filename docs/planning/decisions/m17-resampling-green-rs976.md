# RS976 — Bounded bootstrap and permutation index batches GREEN

RS975 succeeded at 2f7fc05fcba8ce5f9699638535c1c90909feb3ee, first allocated attempt: 333 tests, no warnings or boundary violations. Multiple, polynomial and binary logistic fitting are qualified at GREEN.

Implement RS970 exact index primitives in ResamplingStatistics64. The shared sealed ResamplingIndexBatch64 exposes immutable replicate-major indices, checked At access, population/sample/replicate dimensions, exact SplitMix64 start/end positions, actual raw word count and explicit bootstrap-indices/v1 or fisher-yates-indices/v1 identity. No statistics, p-values, confidence intervals, decision policy or provider ownership.

Reuse the existing checkpoint-restored private SplitMix64 and NextBoundedUInt64. Preflight sizes 1–64, result ceiling 4096, raw word budget 1–65536, checkpoint algorithm, minimum draw budget and counter room. Draw in deterministic replicate-major order; bootstrap with replacement uses one bounded draw per output, even for singleton populations; descending Fisher-Yates independently initializes each permutation, requiring zero draws for singleton permutations. The remaining global budget derives from the exact monotonic counter difference, including rejected words. Insufficient budget or counter exhaustion refuses with no result and no externally mutable generator, even after private partial work.

Ten focused tests exercise the independent seed-zero references, exact rejection witness, batch continuation and replay, immutable order, checked access, per-replicate permutation bijection, singleton and maximum sizes, counter room and malformed arguments. No frequency-based acceptance or independence claim. All three live roster checks now account for 44 types; the original ledgers and Discovery dispositions remain immutable.

GREEN remains active pending local qualification and separate closure; VERIFY remains not-ready. No publication, package version or lock changes, or HOLD lift. Roadmap 0.1.643.
