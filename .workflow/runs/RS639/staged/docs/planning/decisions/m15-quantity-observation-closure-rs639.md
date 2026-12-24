# M15 C01 — Bounded Observation closure and Decision readiness (RS639)

RS638 delivered at `4682fc33f3f6b4da7dea38c8d98023517fb54e6d`, attempt 001, first-pass success, executor 0.1.82. The exact focused validation `math-rs638-typed-design` returned exit code 0; seven positive runtime markers and five intended compiler refusals were observed. Its structural source/owner-review and whitespace preparation checks were accepted. Mutation boundary clean. RS639 closes only Observation and readies the existing Decision leaf; no architectural implementation or provider admission.

## Retained observations

| Evidence | Observed outcome | Limit |
| --- | --- | --- |
| [RS635](m15-catalog-observation-rs635.md) | 78 distinct unit IDs, 14 strict / 58 inherited / 6 electrochemical; 75 linear / 3 affine; 13 cross-catalogue conversion-tuple matches; five tests passed | No semantic kind equivalence or implicit profile merge |
| [RS636](m15-si-ucum-reference-comparison-rs636.md) | 22 reference tuples match, seven literal symbol gaps, 19 information-axis rows | Reference comparison, no external code mapping/import; BIPM revision discrepancy retained |
| [RS637](../../coordination/handovers/dt-math-pkg-id-001-rs637.md) | Exact historical private three-package cohort ratified; C05 independent wire phase planned | Wire remains HOLD; no fresh feed read, publication or production cutover |
| [RS638](m15-typed-quantity-design-observation-rs638.md) | Seven positives, five intended compile refusals; four existing Math core files linked | Disposable source experiment, no production static type or generator admitted |

The RS638 positive runtime markers establish nominal Resistance * Current -> Voltage with exact result 2 for 3/2 * 4/3; an explicit generic law gives the same result and dimension. Same-kind addition gives 5 in both experiments. The nominal example permits default zero; the tagged generic example refuses uninitialized default and permits explicit zero. Exact decimal 0.1 is 1/10; the binary64 value is 3602879701896397/36028797018963968; normalized (-1,-2) is 1/2.

| Negative case | Actual diagnostic |
| --- | --- |
| nominal-mixed-kind | CS0019 |
| generic-mixed-kind | CS0019 |
| generic-product-not-inferred | CS0019 |
| nominal-wrong-product | CS0019 |
| implicit-dynamic-kind | CS0029 |

These refusals concern the selected test-owned declarations and operations only. The generic multiplication observation does not establish a language-level impossibility. No unsafe dynamic-to-kind conversion, algebraic completeness, optimized code generation, performance or general scientific validity is inferred. The linked-core and lock preservation assertions are part of the successful probe.

Durable [RS638 receipt](../../../.aura/workflow/reports/RS638/attempt-001.json) records the retained local report at `build/artifacts/m15-rs638-design-68fa9c24e1f3/design-report.json`, SHA-256 `524180360ad8b26d9ccd43a684901c32c50da86bc6bc1448d8806ffd54a05094`. RS639 checks the exact durable validation output and pinned repository evidence, without rereading the ignored report artifact or rerunning the six compiler experiments. The reported digest is retained provenance, not a fresh artifact hash observation.

## Decision criteria, not yet an implementation admission

1. Preserve ExactRational, Quantity, DimensionVector, explicit unit/catalogue identity and existing tagged affine temperature behavior. Separate exact magnitude, dimensions, quantity kind, unit/profile and numeric/transform policy.
2. Consider nominal public facades with explicitly declared result operators for scientific quantities; use reusable generic kind machinery where it demonstrably avoids duplication. Select a bounded law roster, explicit bridge/provenance checks and a default-value policy per kind. Do not equate energy/torque, Hz/Bq or angle/scalar merely through dimensions. Absolute and interval temperatures retain their distinct arithmetic; logarithmic/irrational or approximate modes require separate qualified policies.
3. Retain UnitsNet 5.75.1 and 6.0.0-pre021 as version-pinned source-only alternatives, not admitted dependencies. The former's selected double/decimal representations differ from the Math exact core; the latter's fraction-backed direction is relevant but unqualified. A future adapter or generator requires a concrete need, exact dependency/license/ABI and independent qualification. Do not wait for external provider admission to deliver C05.
4. Prioritize the owner-requested minimal C05 wire: explicit versioned bounded exact rational/base quantity envelopes, stable catalogue/profile/unit identity, explicit unknown-kind state, independent refusal and replay vectors, reuse of exact numerals without an IR runtime dependency. C05 requires only C01, with actual package-only availability qualified separately. The Decision must refine the exact wire RED scope and bounds before readiness, not declare the wire implemented.

No product source change, new public API, package, external catalogue, provider, new Discovery permission or publication. M13 remains blocked on MATH-XR-009; C05 and other subsequent phases remain not-ready. The original C01 ADR requirement is still pending. C01 and the M15 final qualification gate remain incomplete.
