# RS875 Attempt 001 Payload Operations

- Operations: 49
- Changed: 8
- No change: 0
- Verified: 41
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS874/attempt-001.json` | run=RS874 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS874/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS874/attempt-001.json` | pointer=/validations/0/Id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS874/attempt-001.json` | pointer=/validations/0/ExitCode |
| 5 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS874/attempt-001.json` | pointer=/validations/1/Id |
| 6 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS874/attempt-001.json` | pointer=/validations/1/ExitCode |
| 7 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS874/attempt-001.json` | pointer=/validations/2/Id |
| 8 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS874/attempt-001.json` | pointer=/validations/2/ExitCode |
| 9 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS874/attempt-001.json` | pointer=/validations/3/Id |
| 10 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS874/attempt-001.json` | pointer=/validations/3/ExitCode |
| 11 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS874/attempt-001.json` | pointer=/validations/4/Id |
| 12 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS874/attempt-001.json` | pointer=/validations/4/ExitCode |
| 13 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 14 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.temporal/BusinessWeekdays.cs` | bytes=393 |
| 15 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.temporal/BusinessDayCalendar.cs` | bytes=1460 |
| 16 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.temporal/BusinessDayOperations.cs` | bytes=2153 |
| 17 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.temporal.tests/M14RecurrenceBusinessDayRedTests.cs` | bytes=3678 |
| 18 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.temporal.tests/M14BusinessDayTests.cs` | bytes=6372 |
| 19 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m14-business-day-green-rs875.md` | bytes=1337 |
| 20 | `files.replace-from-staged` | Changed | `README.md` | bytes=41309 |
| 21 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-R state=done |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-G state=in-progress |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=in-progress |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=in-progress |
| 26 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01 state=in-progress |
| 27 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1 state=in-progress |
| 28 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01 state=done |
| 29 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01 state=done |
| 30 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02 state=done |
| 31 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03 state=done |
| 32 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04 state=done |
| 33 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 34 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03 state=done |
| 35 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 36 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 37 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 38 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 39 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 40 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=blocked |
| 41 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-V state=not-ready |
| 42 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C02 state=not-ready |
| 43 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C03 state=not-ready |
| 44 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |
| 45 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W02-C05 state=not-ready |
| 46 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 47 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C04 state=not-ready |
| 48 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17 state=not-ready |
| 49 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS874/attempt-001.json`
- Summary: run=RS874 attempt=1 lineage=exact
- After SHA-256: `e3df4386b62f474edacc7485a4703f865a82283ef3b6e5056db9df3d125f41b8`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS874/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS874/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS874/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS874/attempt-001.json`
- Summary: pointer=/validations/1/Id

## 6. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS874/attempt-001.json`
- Summary: pointer=/validations/1/ExitCode

## 7. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS874/attempt-001.json`
- Summary: pointer=/validations/2/Id

## 8. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS874/attempt-001.json`
- Summary: pointer=/validations/2/ExitCode

## 9. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS874/attempt-001.json`
- Summary: pointer=/validations/3/Id

## 10. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS874/attempt-001.json`
- Summary: pointer=/validations/3/ExitCode

## 11. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS874/attempt-001.json`
- Summary: pointer=/validations/4/Id

## 12. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS874/attempt-001.json`
- Summary: pointer=/validations/4/ExitCode

## 13. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 14. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.temporal/BusinessWeekdays.cs`
- Summary: bytes=393
- After SHA-256: `b481a044936f9a3df3302759e5de87fe227996c59febaf46f1d977389e94eff5`

## 15. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.temporal/BusinessDayCalendar.cs`
- Summary: bytes=1460
- After SHA-256: `bb9cde10f1b3f62d818780f7e5acd48575a0196f31811d301b328126520c5ac9`

## 16. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.temporal/BusinessDayOperations.cs`
- Summary: bytes=2153
- After SHA-256: `f16e76092758b6fe30c05df7e71bea14ae3109e5d508e6f1d6c3a7e4739e5f46`

## 17. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.temporal.tests/M14RecurrenceBusinessDayRedTests.cs`
- Summary: bytes=3678
- Before SHA-256: `de80a9cf7142cff18ef533024aba0f7eb45a4ea3c57ec863b61f66fa1514483b`
- After SHA-256: `9f734528a0a4b7d9da4a557dce754bc9431f84289ef1c9be405dbe9366e076af`

## 18. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.temporal.tests/M14BusinessDayTests.cs`
- Summary: bytes=6372
- After SHA-256: `a1c7db0414ac0b5aff162653fb95198a70fb420f6795aef587b8ece78340b2a2`

## 19. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m14-business-day-green-rs875.md`
- Summary: bytes=1337
- After SHA-256: `03f324bb75808fbba7793f62b5baf61298e87cbb822c57f69c67c05d1098a27b`

## 20. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=41309
- Before SHA-256: `74c6f7f80e1e61a4e9bf90192663c597ca09a26a29f79b1b274673afdfbbbd90`
- After SHA-256: `dd477d60f232724fe2addc8839adb3de1925ac44c85de4aabc1731b31f53b302`

## 21. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `ad01423bed298d46a9e141ab9ed67611cd72353a78282c13a8f56e91cc1ba8e5`
- After SHA-256: `7eebf9751b98d8d0aeedee7f5ae1d0f9f13db6ed5b9f6a26e4985a7a49bccb4a`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-R state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-G state=in-progress
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=in-progress
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=in-progress
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 26. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01 state=in-progress
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 27. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1 state=in-progress
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 28. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01 state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 29. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01 state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 30. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02 state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 31. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03 state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 32. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04 state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 33. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 34. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03 state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 35. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 36. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 37. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 38. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 39. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 40. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=blocked
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 41. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-V state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 42. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C02 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 43. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C03 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 44. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 45. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 46. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 47. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C04 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 48. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 49. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

