# M16 C02 — Observe exact mechanics and fluids foundations (RS688)

RS687 delivered at `dd748915f36dd5728755aec381efa62190b51adc`, attempt 001, first-pass success, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS687/attempt-001.json) and [preparation proof](../../../.workflow/runs/RS687/preparation-proof.json) confirm M16 C01 done, C02/T1/RED ready, four structural checks and no boundary violations. M16 and W01 remain in progress.

Activate C02/T1/RED only. Reuse the existing exact kernel and existing quantity test project. The [RS687 readiness decision](m16-metrology-closure-and-mechanics-red-readiness-rs687.md) and RS640 architecture remain authoritative. No production API is added or selected by this run.

## Bounded observations

| Existing primitive or boundary | Independent expected observation |
| --- | --- |
| Displacement divided by time | 15/2 and -15/2 m/s, same velocity dimension; no speed-domain claim. |
| Change in velocity divided by time, mass products | -2 m/s^2, -6 N and -6 kg m/s from literal exact inputs. |
| Dynamic scalar pressure, density, volumetric flow and pressure times time | 3 Pa, 3 kg/m^3, 1/2 m^3/s and 6 Pa s dimensional values, not a constitutive law. |
| Existing dynamic versus nominal semantics | Dimension-only energy/torque addition and negative divisor admitted; zero division and two explicit cross-kind bridges refused. |
| Existing unit definitions and conversions | 90 km/h = 25 m/s, 1000 L = 1 m^3, 2 kN = 2000 N, 3/2 kJ = 1500 J without catalogue merge. |
| Actual compiled core | Retain 30 exported types and observe absence of fifteen selected candidate nominal names in dw.quantities only. |

Six new test methods in `tests/projects/dw.quantities.tests/M16MechanicsRedTests.cs`, plus eight retained nominal verification and eight retained exact-linear catalogue methods (22 expected, actual execution pending). No duplicate law engine or global API absence claim. Preserve current core, scientific, symbolic and statistics implementation, exact package identities, metrology evidence, and Discovery. Next RED slice must inspect the remaining reusable contracts and freeze independent physical-law, unit and inverse-domain oracles with explicitly bounded assumptions before a GREEN implementation decision. M13 and M15 stay blocked. No package publication or provider enrollment. Canonical roadmap revision 0.1.367.
