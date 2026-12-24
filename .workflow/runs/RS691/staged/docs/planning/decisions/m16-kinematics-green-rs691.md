# M16 C02 — First bounded exact kinematics GREEN (RS691)

RS690 delivered at `12acfd2f7b35bab76c80613a7b92d57559e5bb96`, attempt 001, first-pass success, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS690/attempt-001.json) and [preparation proof](../../../.workflow/runs/RS690/preparation-proof.json) confirm RED done, GREEN ready, four structural checks and no boundary violations. Activate GREEN only and implement the first finite slice selected by [RS690](m16-mechanics-red-closure-and-kinematics-green-readiness-rs690.md).

Add six public readonly nominal records in dw.quantities (Distance, Displacement, Duration, Speed, Velocity, Acceleration), using ExactRational and the existing explicit NominalQuantityContract bridge, preserving typed zero, signed versus nonnegative admission, equal-dimension kind distinctions, and exact base units. No implicit conversions, blanket arithmetic operators, new quantity kernel, catalogue change or project/lock/version change.

Add public static ExactKinematics in the existing Scientific assembly with the nine selected signatures: AverageSpeed, PathDistance, ElapsedTimeFromDistance, AverageVelocity, DisplacementFromVelocity, ElapsedTimeFromDisplacement, AverageAccelerationFromVelocityChange, VelocityChange and ElapsedTimeFromVelocityChange. An internal ExactPhysicalLawArithmetic helper delegates to ExactRationalBudget.Multiply with the 4096-bit budget, checks zero and divisor size before reciprocal multiplication, and enforces explicit positive input and derived inverse boundaries. Domain checks precede arithmetic. Nonnegative nominal types allow zero representations, but all six direct average-law methods require strictly positive duration. A zero inverse divisor refuses even when the numerator is zero, and an otherwise finite nonpositive inferred duration refuses. No trajectory reconstruction or model verification.

Use the unchanged [RS689 oracle](../evidence/m16-mechanics-reference-oracles-rs689.json) (Git blob `667219faf85a0d78a4dafe8b141955e995ad5d0a`). Exercise all eight frozen kinematic tuples in all three relation directions where admissible, including all three rest-row inverse refusals, all six frozen kinematics refusal rows, adjacent sign/domain/default and budget cases. Validate the six nominal type shapes and nine exact compiled law signatures, with no public helper. The three historical roster tests are reconciled narrowly: all 30 earlier core types plus six additions, 18 Standard unchanged, all 75 earlier scientific types plus one facade, and only the ten remaining originally selected absent core names. Their old receipts and all other acceptance assertions remain unchanged; current roster and assembly markers identify RS691.

| Validation | Expected cases |
| --- | ---: |
| Quantities: 27 retained plus 5 new | 32 |
| Scientific: 7 retained C01 controls plus 8 new | 15 |
| Total scoped | 47 |

These are expected, not measured counts. Locked audited restore; four structural checks. GREEN stays in progress. Actual compiler-negative fixtures, remaining particle, fluid and shear slices, complete scoped API disposition, independent historical/Discovery and package-consumer qualification remain open. No new AgentCallable/BrokerReady enrollment, package publication, provider or sibling mutation. M13 and M15 stay blocked. Canonical roadmap revision 0.1.370.
