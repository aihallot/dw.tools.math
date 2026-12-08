# M16 C03 — Bounded exact charge and linear storage GREEN (RS705)

RS704 delivered at `138c5997f52cf1067986990aca9518d160b0be0c`, attempt 001, first-pass success, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS704/attempt-001.json) records 49/49 Core and 23/23 Scientific cases, four structural checks and no boundary violations. Preserve the DC slice and continue GREEN under [RS703](m16-electrical-red-closure-and-dc-green-readiness-rs703.md).

Add five exact readonly nominal Core records: ElectricCharge, FluxLinkage and ElectricCurrentRate are signed; Capacitance and Inductance are nonnegative representations. Zero is representable but not admissible as a strictly positive linear element. Each uses the frozen eight-axis dimension, explicit ExactRational constructor and ordinal kind/provenance bridge. Reuse Resistance, Voltage, ElectricCurrent, Duration and signed Energy; stored-energy outputs are nonnegative by law. No new graph, kernel, unit catalogue, provider or wire identities.

## Finite named signatures

| Law | Inputs | Result |
| --- | --- | --- |
| TransportedCharge | ElectricCurrent, Duration | ElectricCharge |
| CurrentFromTransportedCharge | ElectricCharge, Duration | ElectricCurrent |
| DurationFromTransportedCharge | ElectricCharge, ElectricCurrent | Duration |
| CapacitorCharge | Capacitance, Voltage | ElectricCharge |
| VoltageFromCapacitorCharge | ElectricCharge, Capacitance | Voltage |
| CapacitanceFromChargeAndVoltage | ElectricCharge, Voltage | Capacitance |
| InductorFluxLinkage | Inductance, ElectricCurrent | FluxLinkage |
| CurrentFromFluxLinkage | FluxLinkage, Inductance | ElectricCurrent |
| InductanceFromFluxLinkage | FluxLinkage, ElectricCurrent | Inductance |
| InductorVoltage | Inductance, ElectricCurrentRate | Voltage |
| CurrentRateFromInductorVoltage | Voltage, Inductance | ElectricCurrentRate |
| InductanceFromVoltageAndRate | Voltage, ElectricCurrentRate | Inductance |
| RcTimeConstant | Resistance, Capacitance | Duration |
| ResistanceFromRcTimeConstant | Duration, Capacitance | Resistance |
| CapacitanceFromRcTimeConstant | Duration, Resistance | Capacitance |
| CapacitorStoredEnergy | Capacitance, Voltage | Energy |
| InductorStoredEnergy | Inductance, ElectricCurrent | Energy |

Use the shared ExactPhysicalLawArithmetic 4096-bit policy unchanged. Positive elapsed duration, positive known linear elements and positive known RC time constant are explicit model preconditions. Unknown parameter inverses use nonzero divisors and require positive inferred duration, capacitance, inductance or resistance. Direct or known-element quotient model zero refuses ArgumentOutOfRangeException; unknown inverse zero divisor refuses DivideByZeroException; nonpositive inferred parameter refuses ArgumentException; resource refusal ArithmeticException. Stored energy uses bounded component square, element product and exact factor one half, so intermediate budget refusal is conservative. No inverse from energy alone, including principal-root magnitude, is admitted in this slice. No general circuit topology, field integration or transient response.

Use the unchanged [RS702 reference corpus](../evidence/m16-electrical-reference-oracles-rs702.json) (Git blob `88559ef801c1ae0c5b46a39598b245a03b9d1eb5`). Exercise all ten frozen transported-charge, capacitor-charge, inductor-linkage, passive-inductor-voltage and RC time-constant tuples in admissible directions, all four stored-energy rows and seven frozen storage refusals, plus adjacent zero, sign, kind, budget and compiled signature controls. RC zero-element refusal is tested as a time-constant domain, not asserted as transient qualification. Reconcile only the four affected current roster tests: 54 Core, 18 Standard, 81 Scientific. Preserve every prior admitted type and all 72 retained RS704 cases, and keep remaining selected missing names scoped.

| Validation | Expected cases |
| --- | ---: |
| Quantities: 49 retained + 4 new | 53 |
| Scientific: 23 retained + 9 new | 32 |
| Total scoped | 85 |

Counts are expected, not measured success. Four structural checks and locked audited Release tests. Fields/flux, AC, finite RC/RLC, actual compiler controls, complete scoped API/law-ID accounting, independent Discovery and package-only qualification remain open. No AgentCallable/BrokerReady enrollment or publication; M13 and M15 stay blocked. Canonical roadmap revision 0.1.384.
