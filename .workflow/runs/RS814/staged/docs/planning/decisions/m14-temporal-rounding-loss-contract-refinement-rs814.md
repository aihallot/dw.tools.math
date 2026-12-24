# M14 C03 — Bounded numeric rounding and loss provenance refinement (RS814)

RS813 delivered at `0e13f1b75964dfe987f452e07e945b8a8f84ec95`, attempt 001, first-pass success, executor 0.1.82. Its report attests nine retained core/substrate positive controls, four isolated compiler refusals and three actual binary identities, with unchanged source and locks. The proposed exact Unix facade is not implemented. RED remains active.

## Reuse and ownership

`ExactDecimalFormatter.Format` already contains the five signed quotient/remainder rounding decisions in its private ShouldIncrement routine. Its decimal text rendering, 0..100 place limit and unbounded operand policy are not a bounded numeric rounding API. `MeasurementReporting` uses that formatter and reparses text to provide a rounded rational presentation with separate 4096/8192-bit reporting limits; it is not a temporal adapter or a reusable numeric kernel. Do not add a temporal dependency on scientific, and do not use formatter round-trip parsing for a numeric wire count. The proposed GREEN extraction must share the existing private decision in dw.quantities, preserve all five enum values, formatter behavior and public signatures, and verify historical formatting/reporting tests. No second independent rounding decision table.

Propose one generic bounded helper on the existing `ExactRationalBudget`: `BigInteger RoundToInteger(ExactRational value, DecimalRoundingMode rounding, int maxBits)`. Reuse the existing enum and quotient/remainder decision by extracting it into a shared internal helper within the same assembly. Validate maxBits >= 2 and a defined rounding mode; preflight normalized input and returned magnitude with the existing budget rules. Compute magnitude quotient and remainder exactly; the comparison of twice remainder against denominator must avoid an unbudgeted extra-width intermediate (compare remainder to denominator minus remainder). Increment only when required, reject a result exceeding maxBits, restore sign and canonicalize zero. Preserve existing formatter semantics including HalfAwayFromZero and its default enum value; there is no optional rounding argument. The new helper is generic, not time-specific, and is not implemented in RED.

## Proposed temporal result and explicit rounded conversion

Extend the RS813 candidate `UniformUnixTimeConversions` with `UnixTimeRoundedResult ToCountRounded(TemporalInstant instant, UnixTimeUnit unit, DecimalRoundingMode rounding)`. No defaults, no implicit conversion, no rounding on ToCountExact. Proposed immutable result with non-public construction and get-only members:
- `long Count`, `UnixTimeUnit Unit`, `DecimalRoundingMode Rounding`;
- `TemporalInstant Source`, `TemporalInstant Represented`;
- `SignedElapsedDuration Error` (represented minus source, exact rational seconds);
- `ExactRational ResolutionSeconds` (1/unit multiplier);
- `bool IsExact` (error equals zero).

Source is already an exact rational instant, not a sampled or precision-tagged reading. Do not invent source measurement resolution or imply precision from a displayed string. Preserve its exact scale and coordinate as source provenance, and disclose target resolution, policy, represented coordinate and signed error. Return no partial object on failure. Null instant, undefined unit/mode and invalid budget refuse explicitly; use checked 4096-bit scaling and rounding, reject count outside Int64 (OverflowException), exact represented instant construction and exact signed error subtraction under existing temporal policy (ArithmeticException on resource refusal). No rounding of an already rounded count or double rounding. Exact successful input is permitted with zero error even on rounded API. This is a proposed explicit lossy path, not admission of any lossy default. The core Unix computational scale is fixed and leap fidelity is not claimed.

All eight Q01–Q08 frozen rows remain unchanged; Q08 requires actual missing-policy compiler refusal when the candidate exists. X06 distinguishes incomplete loss provenance and must be satisfied by the immutable result shape or explicit refusal; no unsupported source resolution assertion. Add independent later GREEN boundary controls for all five modes, positive/negative half ties, exact values, unit scaling, invalid policy, overflow and result/error invariants. Preserve the existing exact export contract and all 76 frozen rows.

## Compiled RED observation

Reuse the qualified actual-binary harness with eleven positive controls covering the existing formatter modes, retained measurement reporting, signed loss substrate and invalid mode refusal. Four isolated negative cases establish absence of the proposed numeric helper and temporal result type and the existing formatter's non-numeric return and mandatory mode. No product rounded temporal oracle is executed. Missing proposed names do not prove future type safety. Three real net11 assemblies, locked restore, audit and unchanged source/locks remain required.

Roadmap 0.1.481. Other families and RED closure remain open. No production, registry, provider or publication mutation.
