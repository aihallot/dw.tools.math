# M14 C03 — Exact uniform Unix count contract refinement and compiled RED observation (RS813)

RS812 delivered at `60cd51e33d8e3395de0dc0890798f7271d1c307c`, corrected attempt 002, executor 0.1.82. The durable report records 717 scoped paths (554 C# and 163 authorities), 5142 lexical rows, 76 frozen proposed rows across nine families, zero product-oracle executions. Zero lexical matches for 29 searched identifiers are observations, not proof of API absence. The original failure and correction are preserved.

## Source-based reuse

- `ExactRational` is the normalized exact substrate. `ExactRationalBudget.TryScaleToInt64` already implements exact integral scaling, nonintegrality/resource/overflow discrimination and absent result on refusal. Reuse it rather than add another scaling kernel.
- `TemporalInstant` owns the explicit uniform scale and 2048-bit normalized scalar budget. `TemporalExactPolicy` retains 4096-bit operation policy. A bounded Int64 wire count is not a bound on all instants.
- `OffsetCivilDateTime` already owns exact civil/offset projection; do not duplicate it. `ExactDecimalFormatter` implements decimal text rounding, but its private rounding routine and unbounded operand contract are not a bounded numeric rounding/loss result. Review reuse/extraction separately before adding temporal rounding; do not treat text formatting as a numeric conversion.
- Existing physical Duration and dated financial contracts remain unchanged.

## Proposed first GREEN slice (not implemented)

Keep the existing temporal project and direct dependency on dw.quantities. Bind proposed public `UnixTimeUnit` enum (Seconds=1, Milliseconds=2, Microseconds=3, Nanoseconds=4) and `UniformUnixTimeConversions` static facade. Exact signatures:
- `TemporalInstant FromCount(long count, UnixTimeUnit unit)`.
- `ExactInt64ScaleResult ToCountExact(TemporalInstant instant, UnixTimeUnit unit)`.

The facade name fixes uniform-unix-seconds-v1 computational scale, not leap-aware UTC. Unit is mandatory, no default parameter or implicit cast. Default/unknown enum refuses ArgumentOutOfRangeException; null instant refuses ArgumentNullException. Import is exact normalized count/divisor (1, 1000, 1000000, 1000000000); export reuses TryScaleToInt64 with corresponding divisor as multiplier and 4096-bit operation budget. Success has a count; NonIntegral, Overflow or ResourceLimit preserve absent Value. Existing status semantics and refusal precedence remain unchanged. Supported C02 instant values and unit multipliers are within the operation budget, so no artificial public resource case is required. Invalid enum is checked before import; for export check null then unit. No BigInteger wire-count admission, rounding, implicit scale conversion, civil range narrowing or physical duration reinterpretation.

The 13 U01–U13 frozen rows remain unchanged; U09 is compile-time omission/type admission, U10–U13 are explicit Int64 boundaries. GREEN must implement the candidate and replay all 13 rows, including missing unit and invalid enum, using bounded focused tests plus actual compiler admission/refusals. The other 63 rows remain active RED obligations; refine Q, K, S, O, E, J, N and X before overall RED closure. No standards compliance claim or admission of ISO/RFC, OLE, Excel, Julian, NTP, GPS/TAI/UTC or zones.

## Actual compiled baseline observation

Adapt the previously qualified RS806 actual-binary harness to nine positive retained-core/substrate controls and four isolated negative compiler cases against three rebuilt net11 assemblies with locked restore, audit and unchanged source/locks. Two missing proposed types must independently refuse CS0246; existing untyped count/instant assignments must refuse CS0029. Missing names are not evidence of future method-level type safety. No product Unix adapter oracle is executed in this RED run; the retained scaling results are substrate witnesses. Local report remains an ignored artifact with durable digest. Actual outcomes belong to the run receipt.

Roadmap 0.1.480. RED remains active; no production, registry, provider or publication mutation.
