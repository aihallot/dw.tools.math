# RS893 Attempt 001 Payload Operations

- Operations: 44
- Changed: 8
- No change: 0
- Verified: 36
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS892/attempt-001.json` | run=RS892 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS892/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS892/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.temporal/TeachingWeekCountMode.cs` | bytes=251 |
| 6 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.temporal/TeachingDayOperations.cs` | bytes=3034 |
| 7 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.temporal.tests/M14TeachingDayOperationsTests.cs` | bytes=8070 |
| 8 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.temporal.tests/M14AcademicFiscalRedTests.cs` | bytes=4924 |
| 9 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.temporal.tests/M14IndependentTemporalApiTests.cs` | bytes=24343 |
| 10 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m14-teaching-count-green-rs893.md` | bytes=1581 |
| 11 | `files.replace-from-staged` | Changed | `README.md` | bytes=41372 |
| 12 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C02-T1-R state=done |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C02-T1-G state=in-progress |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=in-progress |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=in-progress |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C02 state=in-progress |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C02-T1 state=in-progress |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01 state=done |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01 state=done |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02 state=done |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03 state=done |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04 state=done |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03 state=done |
| 26 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01 state=done |
| 27 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1 state=done |
| 28 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-R state=done |
| 29 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-G state=done |
| 30 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-V state=done |
| 31 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 32 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 33 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 34 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 35 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 36 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=blocked |
| 37 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C02-T1-V state=not-ready |
| 38 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C03 state=not-ready |
| 39 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |
| 40 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W02-C05 state=not-ready |
| 41 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 42 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C04 state=not-ready |
| 43 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17 state=not-ready |
| 44 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS892/attempt-001.json`
- Summary: run=RS892 attempt=1 lineage=exact
- After SHA-256: `622946870a151c66880700a108d4eb786981c1ef3538cdcdf74283be146dd628`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS892/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS892/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.temporal/TeachingWeekCountMode.cs`
- Summary: bytes=251
- After SHA-256: `31606601d364a6f3d5803a53e637f58b002a8f1d699963adf363b7942342a94d`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.temporal/TeachingDayOperations.cs`
- Summary: bytes=3034
- After SHA-256: `1f7d7bc26799a5eff573da8496c5f51c7a0744745735911cfec23a4a1b943426`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.temporal.tests/M14TeachingDayOperationsTests.cs`
- Summary: bytes=8070
- After SHA-256: `80c3e0250243fa6c498926766c4b1a2844072025a2848d4ed59e2aa8207ce4e7`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.temporal.tests/M14AcademicFiscalRedTests.cs`
- Summary: bytes=4924
- Before SHA-256: `60199d52e46c2aae83523917f415d8a302af8acaf391e4d416fa14406401fc33`
- After SHA-256: `eccb2cf986fb4412ddc1bc28ee1d9083364a7e65ded27fc13be16b6eb6325279`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.temporal.tests/M14IndependentTemporalApiTests.cs`
- Summary: bytes=24343
- Before SHA-256: `b18fc5c778443ca2d7209a8d9ea8ad32045e04968432ccac119611617fa31afc`
- After SHA-256: `a4c0ca301e6f514d0e0c137686844d0741a3f2aae482fa41aa56e10d520e343e`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m14-teaching-count-green-rs893.md`
- Summary: bytes=1581
- After SHA-256: `1ffbb3e1e4569139b331b8d5fb6ac60bca98f753e41a4218c87b6aef3b6cfee1`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=41372
- Before SHA-256: `d292dca7d844a27d9d73cea61e4ff557b642b096b2c598439c970fcbe8bdf122`
- After SHA-256: `ff0880b14a1323290fdb563977acfddcc78fc31a2148b43098dfa2f7728b08a2`

## 12. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `ce57f0390c44eb85d4e6b37a2b8a0918ee14374e3594979fae0788d4241d4343`
- After SHA-256: `ae52cfc2ef0d7f388a5efeb38e148875de84a5e37443ff1eba092b7275caff0b`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C02-T1-R state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C02-T1-G state=in-progress
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=in-progress
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=in-progress
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C02 state=in-progress
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C02-T1 state=in-progress
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01 state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01 state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02 state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03 state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04 state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03 state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 26. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01 state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 27. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1 state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 28. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-R state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 29. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-G state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 30. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-V state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 31. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 32. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 33. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 34. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 35. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 36. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=blocked
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 37. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C02-T1-V state=not-ready
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 38. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C03 state=not-ready
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 39. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 40. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 41. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 42. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C04 state=not-ready
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 43. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17 state=not-ready
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 44. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

