# M14 C03 — Exact CLR civil and elapsed tick contract refinement (RS815)

RS814 delivered at `43a42eab7fdeb5e3171999e4786c8525a6165b78`, attempt 001, first-pass success, executor 0.1.82. Its report attests eleven retained rounding/reporting positive controls and four actual compiler refusals, three real assemblies and unchanged sources/locks. The shared numeric rounding helper and explicit Unix loss result remain proposed; RED remains active.

## Reuse and scope

The nine K01–K09 rows frozen in `m14-temporal-representation-oracles.json` distinguish DateTime-style civil ticks (origin 0001-01-01, range 0..3155378975999999999) from signed TimeSpan-style elapsed ticks (full Int64). Both have a 100 ns quantum (10000000 ticks per second), but are not interchangeable. The earlier RS787 BCL observations are retained evidence, not Math adapter admission. No local or unspecified DateTimeKind inference, BCL object conversion, ambient clock, zone, leap-aware UTC or implicit conversion is selected.

Reuse `TemporalInstant`, `SignedElapsedDuration`, `ExactRationalBudget.TryScaleToInt64` and the existing 2048-bit normalized / 4096-bit operation policy. Do not copy rational scaling or require a scientific dependency. The civil epoch offset is the literal 621355968000000000 ticks; civil-relative tick values fit Int64, and the shifted civil count fits the declared civil range. The existing physical Duration remains distinct.

## Proposed exact signatures (not implemented)

One static `ClrTickConversions` facade in the existing temporal project:
- `TemporalInstant FromUniformCivilTicks(long ticks, string scaleId)`: require non-null, exact supported scale identity and civil range before constructing the normalized rational (ticks - epochTicks)/10000000. The explicit method fixes civil origin and zero offset under the uniform computational scale; it is not a UTC leap-second mapping.
- `long ToUniformCivilTicksExact(TemporalInstant instant)`: require non-null admitted instant. Check the exact coordinate range [-62135596800, 2534023007999999999/10000000] before quantization; use checked rational scaling to obtain an exact relative Int64 count and add epochTicks with checked arithmetic. Reject range with ArgumentOutOfRangeException, nonintegrality or resource refusal with ArithmeticException, and integer overflow with OverflowException; no partial or rounded count. Overflow is not expected within the admitted exact civil range. Preserve the broader temporal instant range.
- `SignedElapsedDuration FromElapsedTicks(long ticks)`: normalize ticks/10000000, including signed minimum and maximum, without an epoch.
- `ExactInt64ScaleResult ToElapsedTicksExact(SignedElapsedDuration duration)`: use the existing exact scaling result and status/absent-value contract with 4096-bit operation budget. No civil range restriction.

Scale identity is mandatory on civil import: null refuses ArgumentNullException and unsupported identity refuses ArgumentException; invalid civil count refuses ArgumentOutOfRangeException. No optional parameters, implicit casts or interpretation of an untyped tick count. Export's explicit name and source instant fix the supported scale and epoch. Civil export uses long plus explicit range/refusal because the existing scale result describes unshifted exact scaling, not civil date admission. Keep exact-only semantics; any separate rounding of CLR counts requires its own future admitted loss contract, not inferred from RS814.

GREEN must replay all K01–K09, both exact civil bounds, signed elapsed bounds, invalid scale, exact round-trip, fractional refusal and actual type/omission compiler controls. K09 means the uniform mapping authority is required, not that any local tick label carries its own instant. The strict text profile and other representation families remain RED obligations.

## Actual compiled RED observation

Adapt the retained actual-binary harness to eleven positive BCL/core/substrate controls and four isolated negative compiler cases against the three rebuilt net11 assemblies. The observations distinguish BCL behavior, exact rational scaling and retained temporal kinds from a missing proposed facade. Missing type identity is not future adapter type-safety evidence. Locked restore, audit, unchanged production sources and locks, and bounded local evidence remain required. No product CLR adapter oracle execution is claimed.

Roadmap 0.1.482. Preserve all 76 frozen rows. No production, registry, provider or publication mutation.
