# M17 bounded distribution sampling and replay RED (RS923)

RS922 delivered 97 retained tests (72 statistics, 14 scientific, 11 analysis), first pass, without warnings or boundary violations. All 42 existing proposed references remain unchanged and unexecuted against new distributions.

## Proposed sampling profile

Preserve splitmix64/v1, its high-53-bit half-open mapping and checkpoint codec. Each new sampler has a separate immutable transform identity and explicit positive raw-word budget (candidate maximum 65536), and a separate numerical work budget (candidate maximum 65536 steps). Validate parameters, transform identity and budgets before drawing. Every consumed word, including rejected words, advances the existing counter; exhaustion refuses without returning a partial sample or rolling back. Counter exhaustion cannot wrap. No implicit generator, cache, provider, or hidden retry. Replay binds seed, next counter, transform version, parameters and budgets; bitwise replay is required within a qualified runtime profile, not asserted across platforms for transcendental functions.

Candidate first GREEN slice: exponential evaluation and sampling using U=(raw >> 11)*2^-53, X=-log1p(-U)/rate, with stable small-U evaluation; U=0 returns zero, U never equals one. Finite output and explicit numerical profile checks are mandatory. Do not silently clamp or redraw an out-of-profile sample. Candidate binomial sampler: sum n Bernoulli comparisons on the same stream, including degenerate p, with n=0 consuming zero words; validate budget before drawing if fixed cost exceeds budget. Normal, Poisson, Gamma and beta sampler algorithms remain to be selected and independently qualified; do not imply their readiness from this proposal. Evaluation and sampling profiles are separate; an evaluation bound must not silently truncate the sampling law.

## Proposed independent replay witnesses (not product results)

- Exponential rate 2, U=0: X=0, one word consumed.
- Exponential rate 2, U=1/2: X=ln(2)/2, one word consumed.
- Exponential U=1-2^-53: scaled result 53 ln(2), finite, no endpoint clamp.
- Binomial n=3, p=0 or 1: result 0 or 3, three words consumed.
- Binomial n=0: result 0, zero words consumed.
- Binomial n=3, budget=2: refuse before any draw under fixed-cost preflight.
- Invalid parameter or unknown transform: refuse with unchanged checkpoint.
- Counter exhausted: refuse without wrapping; if exhaustion occurs after a draw, retain consumed words.
- Same checkpoint and transform replay the same next sample and ending counter within the qualified runtime.
- A probability below 1e-15 is not automatically zero; preserve representable direct tails or refuse when accuracy is unsupported. Distinguish true support zero from underflow.

These are proposed contracts, not executed new product tests. Re-run retained RS922 controls and preserve all source, dependency and Discovery boundaries. RED remains active; final numerical kernel ownership, sampler algorithms and closure are separate. All HOLDs remain unchanged.
