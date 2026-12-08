# M16 C03 — Bounded exact electromagnetic field and flux relations GREEN (RS706)

RS705 delivered at `c7e6acdcbddb23ea99fdeb4078dc4c9b6ab53058`, attempt 001, first-pass success, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS705/attempt-001.json) records 53/53 Core and 32/32 Scientific cases, four structural checks and no boundary violations. Preserve DC and linear storage and continue GREEN under [RS703](m16-electrical-red-closure-and-dc-green-readiness-rs703.md).

Add four signed exact readonly nominal Core records: ElectricFieldStrength (V/m), ElectricFlux (V m), MagneticFluxDensity (T) and MagneticFlux (Wb). Each uses its frozen eight-axis dimension, explicit ExactRational constructor and ordinal kind/provenance bridge, with default typed zero. MagneticFlux denotes one oriented surface; FluxLinkage denotes already linked flux and remains a different kind even at the same dimension. ElectricFlux denotes flux of electric field, not electric displacement flux. Reuse Force, ElectricCharge, Displacement, Voltage, Area, Duration and FluxLinkage. No graph, kernel, unit catalogue, provider or wire identity changes.

## Finite named signatures

| Law | Inputs | Result |
| --- | --- | --- |
| ElectricForce | ElectricFieldStrength, ElectricCharge | Force |
| ElectricFieldFromForce | Force, ElectricCharge | ElectricFieldStrength |
| ChargeFromElectricForce | Force, ElectricFieldStrength | ElectricCharge |
| UniformPotentialDrop | ElectricFieldStrength, Displacement | Voltage |
| ElectricFieldFromPotentialDrop | Voltage, Displacement | ElectricFieldStrength |
| DisplacementFromPotentialDrop | Voltage, ElectricFieldStrength | Displacement |
| UniformElectricFlux | ElectricFieldStrength, Area | ElectricFlux |
| ElectricFieldFromFlux | ElectricFlux, Area | ElectricFieldStrength |
| AreaFromElectricFlux | ElectricFlux, ElectricFieldStrength | Area |
| UniformMagneticFlux | MagneticFluxDensity, Area | MagneticFlux |
| MagneticFluxDensityFromFlux | MagneticFlux, Area | MagneticFluxDensity |
| AreaFromMagneticFlux | MagneticFlux, MagneticFluxDensity | Area |
| AverageInducedEmf | FluxLinkage, Duration | Voltage |
| FluxLinkageChangeFromEmf | Voltage, Duration | FluxLinkage |
| DurationFromInducedEmf | FluxLinkage, Voltage | Duration |

Caller supplies a common axis for electric force, oriented displacement and start-minus-end potential drop, uniform normal field and positive planar area for surface flux, and signed already-linked flux change and positive duration for average induced emf. All products, quotients and sign changes delegate to the existing ExactPhysicalLawArithmetic 4096-bit policy. The selected induction inverses are algebraic inverses of the same average relation: delta linkage = -emf times duration and duration = -delta linkage / emf, with nonzero emf and positive inferred duration. No inference of turn count, geometry, instantaneous field history, vector cross product or general field integration. Voltage here is the signed induced emf, not the passive inductor terminal-voltage law.

Known area/time zero refuses ArgumentOutOfRangeException; unknown divisor zero refuses DivideByZeroException; nonpositive inferred area/time refuses ArgumentException; resource refusal ArithmeticException. Zero signed field, charge, displacement, force and flux are valid in direct models with their declared domains; no unique inverse when the divisor is zero.

Use the unchanged [RS702 reference corpus](../evidence/m16-electrical-reference-oracles-rs702.json) (Git blob `88559ef801c1ae0c5b46a39598b245a03b9d1eb5`). Exercise all eight frozen electric-force, uniform-potential-drop, uniform-electric-flux and uniform-magnetic-flux tuples in admissible directions, both induction rows and five frozen field/induction refusals, plus adjacent zero, sign, equal-dimension kind, budget and compiled signature controls. Reconcile only the four affected current roster tests: 58 Core, 18 Standard, 82 Scientific. Preserve every prior admitted type and all 85 retained RS705 cases.

| Validation | Expected cases |
| --- | ---: |
| Quantities: 53 retained + 4 new | 57 |
| Scientific: 32 retained + 8 new | 40 |
| Total scoped | 97 |

Counts are expected, not measured success. Four structural checks and locked audited Release tests. Exact AC, finite RC/RLC, actual compiler controls, complete scoped API/law-ID accounting, independent Discovery and package-only qualification remain open. No AgentCallable/BrokerReady enrollment or publication; M13 and M15 stay blocked. Canonical roadmap revision 0.1.385.
