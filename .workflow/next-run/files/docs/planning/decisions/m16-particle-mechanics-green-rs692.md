# M16 C02 — Bounded exact particle mechanics GREEN (RS692)

RS691 delivered at `492f73dbd037ba740ff388f878937fdd1292f8d6`, attempt 001, first-pass success, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS691/attempt-001.json) and [preparation proof](../../../.workflow/runs/RS691/preparation-proof.json) attest 32/32 core and 15/15 Scientific tests, four structural checks and no boundary violations. Accept the measured kinematic slice; GREEN remains in progress. Follow the [selected architecture and domains](m16-mechanics-red-closure-and-kinematics-green-readiness-rs690.md).

Add Mass (nonnegative representation, positive inertial law admission), Force and Momentum (signed one-axis components), using the existing readonly nominal records and explicit dimension/kind/provenance bridge. Add ExactParticleMechanics in the existing Scientific assembly with the nine selected signatures for Newton force, linear momentum and kinetic energy. Preserve Energy's signed reference-relative representation; the kinetic model refuses negative energy. Nonzero inverse divisor and positive inferred mass required, including zero/zero refusal; zero known mass refuses even for zero force, momentum or energy. Kinetic speed recognition calls the existing exact square-root implementation: false with typed-zero sentinel only for nonrational principal root, not for invalid domain or resource exhaustion. No signed speed inference or approximation. Use the existing 4096-bit operation budget for each intermediate, including squaring, multiplying or doubling, so mathematically cancellable oversized intermediates may refuse. No new public arithmetic or project.

Use the unchanged [RS689 oracle](../evidence/m16-mechanics-reference-oracles-rs689.json), blob `667219faf85a0d78a4dafe8b141955e995ad5d0a`. Cover five particle tuples in every admissible direction, four kinetic rows (including nonrational inverse), all six corresponding refusal rows, independent literal inverse and budget controls and compiled public shapes. Retain all prior focused tests, reconciling only current rosters to 39 Core, 18 Standard and 77 Scientific exports. Seven originally selected absent core names remain. Historical receipts stay unchanged.

| Validation | Expected cases |
| --- | ---: |
| Quantities: 32 retained + 4 new | 36 |
| Scientific: 15 retained + 8 new | 23 |
| Total scoped | 59 |

Four structural checks and locked audited restore. These are expectations, not measured RS692 results. Fluid and shear implementation, compiler-negative and independent API/Discovery/package verification remain open. No project, dependency, lock, version, catalogue, wire identity, publication or provider changes. M13 and M15 stay blocked. Roadmap revision 0.1.371.
