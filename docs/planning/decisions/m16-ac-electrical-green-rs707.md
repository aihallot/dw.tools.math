# M16 C03 — Bounded exact sinusoidal AC electrical GREEN (RS707)

RS706 delivered at `d2f40ada4929e8f69160a2de1050cfce43d6f5fd`, attempt 001, first-pass success, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS706/attempt-001.json) records 57/57 Core and 40/40 Scientific cases, four structural checks and no boundary violations. Preserve DC, storage and field/flux slices and continue GREEN under [RS703](m16-electrical-red-closure-and-dc-green-readiness-rs703.md).

Add AngularFrequency (nonnegative exact rad/s) and Reactance (signed exact ohms) as readonly nominal Core records with frozen eight-axis dimensions, explicit ExactRational constructors and ordinal kind/provenance bridges. Ordinary Frequency remains distinct from AngularFrequency, and Resistance from Reactance, despite equal dimensions. Impedance is a non-positional readonly record struct with explicit Resistance Real and Reactance Imaginary, no scalar BaseValue, quantity bridge, general complex arithmetic or implicit coercion. Default is the zero pair. Preserve the caller-declared exp(+j omega t) convention. No graph, kernel, unit catalogue, provider or wire identity changes.

## Finite named signatures

| Law | Inputs | Result |
| --- | --- | --- |
| InductiveReactance | AngularFrequency, Inductance | Reactance |
| CapacitiveReactanceMagnitude | AngularFrequency, Capacitance | Reactance |
| SeriesReactance | Reactance, Reactance | Reactance |
| SeriesRlcImpedance | Resistance, Inductance, Capacitance, AngularFrequency | Impedance |
| MagnitudeSquared | Impedance | ExactRational (square ohms) |
| TryGetRationalMagnitude | Impedance, out ExactRational | bool (principal magnitude in ohms) |

The selected model uses positive angular frequency and positive linear L and C; R is nonnegative, including a lossless series circuit. XL=omega L and XC=1/(omega C) are positive magnitudes, not signed capacitive impedance. SeriesReactance admits two strictly positive component magnitudes and calculates signed XL-XC. The exact pair is (R,X); resonance and a zero pair are representable, not current inversion authority. All new operations use the existing ExactPhysicalLawArithmetic 4096-bit budget, conservative ExactRationalBudget.Add and ExactSquareRoot recognition. No budget bypass at resonance, zero or on the real component. Known nonpositive model input refuses ArgumentOutOfRangeException, resource refusal ArithmeticException. MagnitudeSquared returns a nonnegative rational in square ohms. TryGetRationalMagnitude returns a nonnegative rational magnitude in ohms, not a Resistance; false/out-zero is reserved for a nonrational root, not resource refusal. No implicit approximate result, phase, amplitude/RMS/peak, Hz-to-rad/s conversion, active/nonlinear impedance or topology model.

Use the unchanged [RS702 reference corpus](../evidence/m16-electrical-reference-oracles-rs702.json) (Git blob `88559ef801c1ae0c5b46a39598b245a03b9d1eb5`). Exercise all four frozen series RLC rows, all component and squared-magnitude outputs, three rational roots, one nonrational root, both frozen AC domain refusals and adjacent lossless resonance, fractional magnitude, zero, sign, equal-dimension kind, budget and compiled signature controls. Reconcile only the four affected current roster tests: 61 Core, 18 Standard, 83 Scientific. Preserve every prior admitted type and all 97 retained RS706 cases.

| Validation | Expected cases |
| --- | ---: |
| Quantities: 57 retained + 5 new | 62 |
| Scientific: 40 retained + 6 new | 46 |
| Total scoped | 108 |

Counts are expected, not measured success. Four structural checks and locked audited Release tests. Finite RC/RLC response, actual compiler controls, complete scoped API/law-ID accounting, independent Discovery and package-only qualification remain open. No AgentCallable/BrokerReady enrollment or publication; M13 and M15 stay blocked. Canonical roadmap revision 0.1.386.
