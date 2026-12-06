# M15 C05 T1 — Close minimal exact wire GREEN (RS645)

RS644 delivered at `5427c6cbfe2209f6a4eeb90e55897e4448ae8ef1`, attempt 001, first-pass success, executor 0.1.82. The durable [report](../../../.aura/workflow/reports/RS644/attempt-001.json) records zero mutation violations, four structural preparation checks and one focused validation, exit code 0, with 12 tests passed. The [implementation scope](m15-minimal-wire-green-implementation-rs644.md), [RS643 RED closure](m15-minimal-wire-red-closure-rs643.md) and [RS640 oracle](../evidence/m15-minimal-wire-oracles-rs640.json) remain intact.

## Actual bounded GREEN observations

| Responsibility | Delivered evidence |
| --- | --- |
| Canonical positive vectors | 12/12: seven rational and five quantity, with independent values, byte equality and replay |
| Negative decode vectors | 35/35 typed FormatException refusals |
| Byte boundary vectors | Four distinct cases applied to both codecs, eight refusals |
| Invalid encode | Three rational and 15 quantity refusals, including null value |
| Closed outer shape | Seven altered quantity envelopes and two empty payload refusals |
| Presentation and culture | Three cultures; base magnitude unchanged; presentation and kind explicit |
| Compiled API | Three public types, four codec method signatures; no IR dependency observed in core or Standard |
| Historical compatibility | Five preserved tests covering exact arithmetic, mass, catalogue, affine and math-ir/1 boundaries |

The original expected-only corpus is an immutable historical oracle; do not rewrite its recorded status. Its actual evaluation is evidenced by the RS644 report. No new dependency or project reference was introduced into production; the only project file delta embeds the existing oracle in the test assembly. Retain the prior exact arithmetic, catalogues, IR codec and all historical archive identities.

Source pins (Git blob SHA-1, not package or DLL hashes):
- ExactRationalWireCodec.cs: `6cb3e23efd2cead9ff9671dca06eb42f25e65658`.
- ExactQuantityWireCodec.cs: `0c2fd6e8431e7f45db581022994ed9929fdc43d8`.
- M15WireGreenTests.cs: `aac2d508c9bdc38f488f53cc66b7cbcba943a513`.
- M15WireRedTests.cs: `2c4525852dc2e3414263000e7a210bc96795bb27`.
- RS640 expected corpus: `693958b8d6024d6accb2daa808cb809a0466d6c5`.

## Independent VERIFY readiness

Close only M15-W01-C05-T1-G and ready M15-W01-C05-T1-V. Keep C05 and T1 in progress; T2 remains not-ready. The next controlled VERIFY must establish independent bounded evidence beyond the first implementation corpus:

- Add test-only M15WireVerifyTests.cs in the existing quantity project. Account for the exact three catalogue rosters, expected 78 unique identities: 75 linear admissions, three affine refusals, all six explicit profiles. Verify independent canonical wire bytes and replay for each admitted unit and refuse catalogue/profile/ordinal identity substitutions and inappropriate kind. Preserve existing exact scale/offset semantics; wire carries base magnitude without conversion.
- Independently exercise both numeral limits, noncanonical input, signed/zero values, nested shape, malformed bytes and asymmetric bounds, without broadening the admitted contract.
- Reconcile the compiled three-type/four-method API delta and the record's public data/constructed members with local source/API ownership; record final Discovery disposition as deferred to M15 C04/M20. No automatic registration, provider or invocation claim. Inspect actual dependency closure and preserve the historical IR contract.
- Run the new focused VERIFY tests and retained M15 GREEN/compatibility checks first. Then run relevant quantity and IR regressions under locked restore and NuGet audit. Refine the exact filters and observed counts before execution. No entire solution certification is required for this bounded source gate.

No package availability, provider, generator, Discovery, publication or production consumer cutover is granted. EXT-MATH-WIRE remains HOLD until both independent contract and package evidence exist. M13 remains blocked on MATH-XR-009; C02/C03/C04 and final Discovery/M20 gates remain intact.
