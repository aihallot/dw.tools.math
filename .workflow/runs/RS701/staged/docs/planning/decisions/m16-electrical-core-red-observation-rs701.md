# M16 C03 — Existing electrical core RED observations (RS701)

RS700 delivered at `ccb9badfb76c82842489d4cd0e76f48e55c87370`, attempt 001, first-pass success, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS700/attempt-001.json) and [preparation proof](../../../.workflow/runs/RS700/preparation-proof.json) attest bounded mechanics C02 completion and C03/T1/RED readiness, four structural checks and no mutation-boundary violations.

Activate C03/T1/RED only. The existing `Resistance`, `ElectricCurrent` and `Voltage` types already provide exact typed Ohm products/inverses. Retain the nonnegative passive resistance and signed current/voltage representations, explicit nominal bridge and zero defaults. Do not duplicate those types or mistake unbudgeted dynamic arithmetic for an admitted physical model. `ElectrochemicalUnitProfile` supplies the exact electrical roots and `ExactPrefixUnitCatalog.V1` supplies selected canonical prefixes in its own snapshot.

The [test-only class](../../../tests/projects/dw.quantities.tests/M16ElectricalRedTests.cs) stages six observations:

- Signed Ohm result -3 V for 5/2 ohm and -6/5 A, two typed products and two inverses.
- Two zero products, two zero-divisor and two negative-resistance refusals.
- Exact typed resistance sum 9 ohm and legacy rational parallel expression 2 ohm; no circuit facade.
- Dynamic dimension/magnitude observations of 12 W, 6 C, 2 F and 9 H, with independently literal eight-axis dimensions; no typed power, charge, capacitance or inductance law admission.
- Four existing prefix conversions (kiloohm, milliampere, millivolt, kilowatt), with the explicitly selected snapshot and actual canonical IDs.
- Retained 47-type compiled Core roster, six admitted electrical/reuse types and ten selected absent Core candidate names only. This is not global absence or a complete API inventory.

Retain eight M15NominalVerificationTests, seven M15ElectricalNominalGreenTests and twelve ElectrochemicalUnitProfileTests cases: 27 retained plus six new, 33 expected. The local result remains prospective.

Target command:

`dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter "FullyQualifiedName~M16ElectricalRedTests|FullyQualifiedName~M15NominalVerificationTests|FullyQualifiedName~M15ElectricalNominalGreenTests|FullyQualifiedName~ElectrochemicalUnitProfileTests" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true`

The next bounded RED work must freeze independently sourced physical and analytic circuit oracles, inspect Scientific and existing numerical/complex reuse, distinguish ideal assumptions and signed/passive, zero/open/short/underdetermined and positive-domain policies, and select exact versus approximate response boundaries before any new law implementation. Preserve the full C03 acceptance recipe, including qualified law IDs and AC/RC/RLC scope. No production mutation, new provider, catalogue identity, registry enrollment, publication or sibling mutation. M13 and M15 stay blocked. Canonical roadmap revision 0.1.380.
