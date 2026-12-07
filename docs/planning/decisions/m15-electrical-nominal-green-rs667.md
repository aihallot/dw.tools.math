# M15 C03 — First exact electrical nominal GREEN slice (RS667)

RS666 delivered at `5890e590b235993ddde74939e07613ea7780a784`, attempt 001, first-pass success, executor 0.1.82. The [receipt](../../../.aura/workflow/reports/RS666/attempt-001.json) and [preparation proof](../../../.workflow/runs/RS666/preparation-proof.json) close RED and ready GREEN. RS665 measured 29/29 observations. Follow the [RS666 contract](m15-typed-quantity-red-closure-and-nominal-green-readiness-rs666.md) and [RS640 ADR](m15-quantity-architecture-adr-rs640.md).

Activate GREEN only. Add three public readonly record structs in the existing dw.quantities project, and one internal bridge admission helper. Store a read-only ExactRational base magnitude; default is canonical typed zero. Delegate all arithmetic to ExactRational, with no second arithmetic implementation or dynamic inference.

| Contract | Exact base unit | Domain | Dimension (eight axes) | Ordinal kind |
| --- | --- | --- | --- | --- |
| Resistance | ohm | nonnegative | 2,1,-3,-2,0,0,0,0 | resistance |
| ElectricCurrent | ampere | signed | 0,0,0,1,0,0,0,0 | electric-current |
| Voltage | volt | signed | 2,1,-3,-1,0,0,0,0 | voltage |

Explicit constructors take ExactRational. ToQuantity preserves value and dimension. FromQuantity checks matching dimension, ordinal declared kind and nonblank provenance; null kind/provenance throws ArgumentNullException, whitespace, wrong dimension or kind throws ArgumentException, negative resistance throws ArgumentOutOfRangeException. Provenance is caller declaration only, not persisted or authenticated. R*I and I*R return Voltage; V/R returns ElectricCurrent; V/I returns Resistance; same-kind + and - preserve type and enforce result domain. The existing rational division refuses zero. No implicit promotion, unrestricted law inference or change to the dynamic contract.

Seven new focused methods exercise actual typed assignments, exact values and both inverse operations, same-kind operations, signed and zero defaults, negative and zero-divisor refusal, round trips and independent bridge refusals. The five original RED methods remain selectable; only the obsolete nominal absence observation is superseded by a positive three-type/legacy-shape observation. The other four methods are unchanged. RS665 immutable source and receipt remain the absence evidence. Retain the 24 catalogue/electrochemical cases, for 36 expected total (actual execution pending).

The three additive public types are prospective Documented-only, with formal compiled accounting and independent compiler negative fixtures still pending; no selected Discovery enrollment or complete API accounting claim. The Standard conversions, other nominal semantic kinds, explicitly approximate angle and final verification remain separate. No historical production source modification, new package or dependency, publication, wire admission or sibling mutation. C05 and M13 remain blocked; C04 and M20 remain not ready.

Canonical roadmap revision 0.1.346.
