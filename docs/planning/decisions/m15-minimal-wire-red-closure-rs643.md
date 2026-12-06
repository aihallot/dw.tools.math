# M15 C05 T1 — Close minimal exact wire RED (RS643)

RS642 delivered at `53eecd3afedbb370d50383b5a6ddf1395c35d1ad`, attempt 002, executor 0.1.82. Attempt 001 failed with five MSTEST0032 diagnostics; the corrected run retained the same six tests and required analyzer policy. Its actual durable [report](../../../.aura/workflow/reports/RS642/attempt-002.json) records zero mutation violations, four structural preparation checks and one focused validation, exit code 0, with six tests passed. The [observation protocol and correction](m15-minimal-wire-red-observation-rs642.md) remain unchanged. The earlier failed attempt is not represented as a successful first pass.

## Bounded RED observations

| Responsibility | Delivered observation |
| --- | --- |
| Public compiled API | All three proposed types absent: ExactRationalWireCodec, ExactQuantityWireCodec, ExactQuantityWireValue |
| Numeric representation | Normalized 1/2 and canonical 0/1; decimal 1/10 distinct from binary64 3602879701896397/36028797018963968; core admits 257-digit numerals |
| Mass and legacy kind boundary | 250 g maps to exact base 1/4 kg, with si.gram presentation identity and SI profile; legacy addition remains dimension-only |
| Catalogues | Bare cup refused; strict au-metric-cup and inherited au.cup remain distinct |
| Affine temperature | Absolute Celsius zero maps to 27315/100 K; interval one maps to one K without offset |
| Historical IR | math-ir/1 retains canonical bytes, accepts the observed lexical alternative, accepts 1024-character exact component and refuses 1025 |

The six focused tests ran with locked restore and NuGet audit. No source project changed. The new wire was absent, so the [pinned expected corpus](../evidence/m15-minimal-wire-oracles-rs640.json) remains expected-only: 12 positive, 35 negative and four byte-boundary vectors. Neither successful RED observations nor design documents establish wire conformance.

## GREEN admission boundary

Close only M15-W01-C05-T1-R and ready M15-W01-C05-T1-G. Keep C05 and T1 in progress; VERIFY and T2 remain not-ready. The next controlled implementation must follow the [RS640 ADR](m15-quantity-architecture-adr-rs640.md) in the two existing production projects. Replace the test asserting absence with positive public API/signature observations; retain the five other compatibility controls. Add independent exact byte-vector tests for the two codecs, including nested rational, explicit unit/catalogue/version/profile and kind boundary, refusal behavior, deterministic canonical encoding and the pinned numeric/byte limits. Do not copy the existing IR's broader lexical acceptance into the new wire; do not change historical IR or the arithmetic core. No production source changes in RS643.

No package availability, provider, generator, Discovery, production admission or cutover is granted. EXT-MATH-WIRE remains HOLD until both independent contract and package evidence exist. M13 remains blocked on MATH-XR-009; C02/C03/C04 and final Discovery/M20 gates remain intact.
