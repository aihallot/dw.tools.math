# M15 C03 — Distinct exact nominal kinds with equal dimensions (RS668)

RS667 delivered at `6bf2580b2e375ac5e0b753faec43ae6cb986eec3`, attempt 001, first-pass success, executor 0.1.82. Its [receipt](../../../.aura/workflow/reports/RS667/attempt-001.json) and [preparation proof](../../../.workflow/runs/RS667/preparation-proof.json) attest 36/36 focused cases, eight RS667 markers, four structural checks and no boundary violations. GREEN remains active. Retain the three electrical types and all 36 current tests unchanged.

Follow the RS640 ADR and RS666 refinement. Add four readonly nominal record structs to the existing core, reusing ExactRational and the existing internal NominalQuantityContract helper. No dimension-only promotion or mixed-kind operators.

| Type | Base unit | Kind token | Eight-axis dimension | Domain |
| --- | --- | --- | --- | --- |
| Energy | joule | energy | 2,1,-2,0,0,0,0,0 | signed relative to a chosen reference |
| Torque | newton metre | torque | 2,1,-2,0,0,0,0,0 | signed component relative to a chosen orientation |
| Frequency | hertz | frequency | 0,0,-1,0,0,0,0,0 | nonnegative ordinary frequency |
| RadioactiveActivity | becquerel | activity | 0,0,-1,0,0,0,0,0 | nonnegative radioactive activity |

The name RadioactiveActivity explicitly identifies the physical quantity rather than generic activity or a tracing API. Use the existing ordinal catalogue token activity. The bounded domain treats zero as valid for each type; negative frequency/activity and negative results of their subtraction refuse with ArgumentOutOfRangeException. No signed spectral-frequency interpretation, vector torque, reference/orientation metadata, arbitrary law inference or claim of physical model completeness. Same-kind addition/subtraction assume compatible reference or orientation where required. Constructor, BaseValue, ToQuantity, FromQuantity and same-kind +/- follow the electrical pattern. Runtime bridges require exact dimension, ordinal kind and nonblank caller provenance; no persistence or authentication of provenance.

Six new focused methods qualify signed and nonnegative same-kind arithmetic, typed defaults, six negative rate refusals, equal-dimension cross-kind refusals, dimension/kind/provenance checks, and existing joule/hertz/becquerel declarations. Torque has no newly admitted catalogue entry; do not relabel joule or add a new unit identity. The legacy dimension-only addition remains unchanged. Actual independent compile-negative fixtures remain pending; typed assignment and runtime tests do not establish compiler refusal. Expected total: 42 (36 retained + six new), subject to local results.

The four additive public types are prospective Documented-only, with formal compiled accounting pending. Remaining GREEN work includes exact angle/scalar, explicit approximate angle, selected Standard conversions, actual independent compiler positives/refusals and final API/Discovery verification. No change to historical source, tests, catalogues, wire, dependencies or Discovery; no package publication, provider or sibling mutation. M13 and C05 remain blocked. C04 and M20 remain not ready.

Canonical roadmap revision 0.1.347.
