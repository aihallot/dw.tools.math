# M15 C03 — Observe the missing nominal typed quantity contract (RS665)

RS664 delivered at `fd06680b8d78716a0f96094bce8cb12e32e4d177`, attempt 001, first-pass success, executor 0.1.82. Its [receipt](../../../.aura/workflow/reports/RS664/attempt-001.json) and [preparation proof](../../../.workflow/runs/RS664/preparation-proof.json) close C02 and ready C03/T1/RED. The [RS664 refinement](m15-catalog-closure-and-typed-quantity-red-readiness-rs664.md) and [RS640 ADR](m15-quantity-architecture-adr-rs640.md) govern this bounded slice.

Activate C03/T1/RED, leaving GREEN and VERIFY not ready. The five new methods in [M15TypedQuantityRedTests.cs](../../../tests/projects/dw.quantities.tests/M15TypedQuantityRedTests.cs) observe the actual compiled and numerical contracts:

| Observation | Expected before local execution |
| --- | --- |
| Missing nominal contract | Five proposed nominal types absent from the compiled core; Quantity has exact magnitude and dimension only. |
| Dynamic Ohm law | 3/2 ohm * 4/3 ampere = 2 volt, both multiplication orders and both inverses; zero divisor refuses in both inverse routes. |
| Selected catalogue and kind | 2 kiloohms and 3 milliamperes normalize to 2000 ohms and 3/1000 amperes, giving 6 volts; kind declarations belong to catalogue entries, and dimension-only legacy energy/torque addition remains possible. |
| Numeric policies | Exact decimal 0.1 differs from exact binary64 0.1; approximate 180 degrees to radians carries its explicit binary64 policy without a certified error bound. |
| Default | Legacy rational default is canonical zero; legacy dynamic default is scalar zero, not typed resistance or another nominal kind. |

Replay twelve electrochemical, seven catalogue verification and five catalogue observation cases. Expected total: 29, subject to the actual durable runner output. The new observations must pass only if the documented missing contract and retained behavior are measured. No substitute nominal implementation is introduced in RED. No production source, catalogue, dependency, package, Discovery or sibling change. No full solution suite.

After actual evidence, review the RED disposition before activating GREEN. The complete C03 acceptance (real compiled nominal operator contracts, explicit checked bridges and exact/approximate policies) remains pending. C05 exact wire promotion and M13 remain blocked; C04 and M20 remain not ready.

Canonical roadmap revision 0.1.344.
