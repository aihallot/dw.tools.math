# M14 C03 — Exact uniform Julian and modified Julian day contracts (RS818)

RS817 delivered at `68945f4ec9b4da8ced35e2cede3f5c570ffc0656`, attempt 001, first-pass success, executor 0.1.82. The report attests twelve positive OLE/core controls, four actual compiler refusals, three rebuilt binary references and unchanged sources and locks. No civil serial adapter is admitted yet.

## Scope and frozen reference authority

Preserve J01–J06 and the other seventy frozen proposed oracle rows. The selected convention is the explicit uniform computational day of exactly 86400 seconds, with Unix epoch coordinates JD = 4881175/2 and MJD = 40587. JD minus MJD is 4800001/2. The reference JD 2451545 at 2000-01-01 noon is a computational Gregorian reference in this model, not an assertion about a physical J2000.0 epoch in TT. Neither calendar reform nor an astronomical time-scale conversion is inferred. Signed coordinates, including negative JD/MJD, remain valid if the exact numerical budget permits. No civil year, floating-point, Int64, millisecond or nanosecond restriction is imposed.

These are representation coordinates for the existing uniform scale only. No UT1, TT, TDB, TAI, leap-aware UTC, observatory clock or named zone semantics are admitted. Julian day is not Julian calendar conversion. J06 refuses omission of authority: the explicit method names fix the uniform day and respective origin, and the import requires the exact supported scale identity. There is no generic untyped date-number conversion.

## Proposed exact signatures (not implemented)

One static JulianDayConversions facade in the existing temporal project:

- `TemporalInstant FromUniformJulianDayExact(ExactRational julianDay, string scaleId)`
- `ExactRational ToUniformJulianDayExact(TemporalInstant instant)`
- `TemporalInstant FromUniformModifiedJulianDayExact(ExactRational modifiedJulianDay, string scaleId)`
- `ExactRational ToUniformModifiedJulianDayExact(TemporalInstant instant)`

Import: subtract the respective fixed epoch and multiply by 86400. Export: multiply epoch seconds by 1/86400 and add the respective fixed epoch. Apply these affine operations to normalized rationals, using existing ExactRationalBudget.Add and Multiply with the 4096-bit operation limit. Subtraction is addition of the negative constant, not a new unbudgeted arithmetic implementation. Both input and final normalized output must satisfy the 2048-bit temporal scalar admission policy; intermediate values may use the wider operation budget. Reuse TemporalExactPolicy.Admit for that limit and TemporalInstant for scale identity and instant construction. Do not separately narrow the admitted instant range or route through a civil date. A conversion can refuse at the representation-specific output limit even if its source was admitted.

Null scale or instant refuses ArgumentNullException; unsupported scale refuses ArgumentException; resource refusal uses ArithmeticException. Check scale before arithmetic. No optional arguments, implicit casts, floating-point intermediates, fallback scale or silent rounding. Exact round-trip holds when both directions are admitted; neither representational coverage nor universal success over all admitted core values is promised. No extra generic numerical engine or package dependency.

## Actual compiled RED observation and eventual GREEN

Reuse the actual-binary consumer pattern with locked restore, audit and unchanged source/lock identity. Observe the existing exact bounded rational arithmetic on independent J01–J05 literals, retained Gregorian noon and signed fractional instant witnesses, and actual compiler refusals for the proposed missing facade and implicit conversions. The arithmetic controls are substrate observations, not the implementation of a public adapter. Test the resource boundary on the existing core separately.

GREEN must replay all six frozen J rows, exact inverse and cross-representation results, signed negative coordinates, nonterminating rational fractions, half-day boundaries, the 2048-bit input/output limits and 4096-bit intermediate operation limit. Add null, unsupported scale, omitted scale, wrong-kind and exact compiler witnesses against the implemented facade. Prove no silent rounding, calendar restriction, or astronomy/UTC admission. Preserve all earlier representation contracts and evidence.

Roadmap 0.1.485. NTP era/fraction and GPS/TAI/UTC scale disposition remain RED obligations before closure. No production, registry, provider or publication mutation.
