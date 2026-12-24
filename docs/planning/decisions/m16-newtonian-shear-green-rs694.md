# M16 C02 — Bounded exact planar Newtonian shear GREEN (RS694)

RS693 delivered at `8ba88e2e3da198be06697ef2b43c65f3fa1d48eb`, attempt 001, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS693/attempt-001.json) and [preparation proof](../../../.workflow/runs/RS693/preparation-proof.json) attest 40/40 core and 32/32 Scientific tests, four structural checks, first-pass success and no boundary violations. Accept the measured fluid slice; GREEN remains in progress.

Implement three selected readonly nominal magnitudes (DynamicViscosity, ShearRate, ShearStress) and eight named operations on ExactNewtonianShear, following the [RS690 architecture](m16-mechanics-red-closure-and-kinematics-green-readiness-rs690.md). Reuse Distance, Speed, Force and Area without modifying their contracts. Default zero is representation-level only. Positive gap, area and Newtonian dynamic viscosity are required where used; zero shear rate, motion or traction are allowed in forward relations. A zero gradient cannot identify gap or viscosity; zero divisor and nonpositive inferred gap or viscosity refuse. Tangential force magnitude refuses negative signed Force input. No signed traction, general viscous-flow or turbulence model. Shear stress and pressure remain distinct kinds despite equal dimension; shear rate and frequency likewise. Dynamic viscosity is not kinematic viscosity. Reuse ExactPhysicalLawArithmetic without new project edges.

Use the unchanged [RS689 oracle](../evidence/m16-mechanics-reference-oracles-rs689.json), blob `667219faf85a0d78a4dafe8b141955e995ad5d0a`. Cover two frozen shear tuples in every admitted direction, the independent parallel-plate identity in all eight typed directions, both corresponding refusal rows, explicit nominal/default/domain, independent inverse, resource budget and compiled API controls. Preserve earlier focused cases and receipts. Reconcile only the roster checks to 47 Core, 18 Standard and 79 Scientific exports; Length remains the originally selected absent name. All seventeen selected new nominal types and four named facades are now staged across the GREEN slices.

| Validation | Expected cases |
| --- | ---: |
| Quantities: 40 retained + 4 new | 44 |
| Scientific: 32 retained + 8 new | 40 |
| Total scoped | 84 |

Four structural checks and locked audited restore. These are expected, not measured RS694 results. GREEN remains open for actual compiler-negative fixtures and complete scoped public API disposition, followed by independent API, Discovery and diagnostic package consumer qualification. No project, dependency, lock, catalogue, version, publication, provider, wire identity or capability enrollment change. M13 and M15 stay blocked. Roadmap revision 0.1.373.
