# M16 C02 — Bounded exact idealized fluid relations GREEN (RS693)

RS692 delivered at `99ba2a7a3cf8a3bcfc2ad3dbe99be876a7072953`, attempt 001, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS692/attempt-001.json) and [preparation proof](../../../.workflow/runs/RS692/preparation-proof.json) attest 36/36 core and 23/23 Scientific tests, four structural checks, no boundary violations and one earlier pre-attempt authoring refusal (first-pass failure; no allocated-attempt failure). Accept the measured particle slice; GREEN remains in progress.

Implement five selected readonly nominal magnitudes (Area, Volume, Pressure, MassDensity, VolumetricFlowRate) and twelve named operations on ExactFluidRelations, following the [RS690 architecture](m16-mechanics-red-closure-and-kinematics-green-readiness-rs690.md). Reuse Mass, Force, Duration and Speed without modifying their contracts. Default zero is representation-level only. Pressure uses nonnegative compressive normal force (signed Force values below zero refuse), positive area, not arbitrary gauge pressure or shear; mean mass density requires positive volume. Average volumetric flow requires positive elapsed time; cross-section flow requires positive area and nonnegative mean normal speed, not signed net flux or mass flow. Nonzero inverse divisor and positive inferred area, volume or duration are required. No equation-of-state or general fluid model. Reuse ExactPhysicalLawArithmetic without new arithmetic or project edges.

Use the unchanged [RS689 oracle](../evidence/m16-mechanics-reference-oracles-rs689.json), blob `667219faf85a0d78a4dafe8b141955e995ad5d0a`. Cover nine frozen fluid tuples in every admitted direction including four zero-divisor cases, all five corresponding refusal rows, explicit nominal/default/domain, independent inverse, resource budget and compiled API controls. Preserve earlier focused cases and receipts. Reconcile only the roster checks to 44 Core, 18 Standard and 78 Scientific exports; two originally selected absent names remain (Length and DynamicViscosity).

| Validation | Expected cases |
| --- | ---: |
| Quantities: 36 retained + 4 new | 40 |
| Scientific: 23 retained + 9 new | 32 |
| Total scoped | 72 |

Four structural checks and locked audited restore. These are expected, not measured RS693 results. GREEN remains open for planar Newtonian shear and actual compiler-negative fixtures, followed by independent API, Discovery and diagnostic package consumer qualification. No project, dependency, lock, catalogue, version, publication, provider, wire identity or capability enrollment change. M13 and M15 stay blocked. Roadmap revision 0.1.372.
