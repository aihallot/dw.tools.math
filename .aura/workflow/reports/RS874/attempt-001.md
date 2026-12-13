# RS874 Attempt 001 Payload Operations

- Operations: 48
- Changed: 9
- No change: 0
- Verified: 39
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS873/attempt-001.json` | run=RS873 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS873/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS873/attempt-001.json` | pointer=/validations/0/Id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS873/attempt-001.json` | pointer=/validations/0/ExitCode |
| 5 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS873/attempt-001.json` | pointer=/validations/1/Id |
| 6 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS873/attempt-001.json` | pointer=/validations/1/ExitCode |
| 7 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS873/attempt-001.json` | pointer=/validations/2/Id |
| 8 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS873/attempt-001.json` | pointer=/validations/2/ExitCode |
| 9 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS873/attempt-001.json` | pointer=/validations/3/Id |
| 10 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS873/attempt-001.json` | pointer=/validations/3/ExitCode |
| 11 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 12 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.temporal/RecurrenceFrequency.cs` | bytes=210 |
| 13 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.temporal/RecurrenceInvalidDatePolicy.cs` | bytes=209 |
| 14 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.temporal/CivilRecurrence.cs` | bytes=1246 |
| 15 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.temporal/CivilRecurrenceOperations.cs` | bytes=3727 |
| 16 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.temporal.tests/M14RecurrenceBusinessDayRedTests.cs` | bytes=3720 |
| 17 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.temporal.tests/M14CivilRecurrenceTests.cs` | bytes=7053 |
| 18 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m14-anchored-recurrence-green-rs874.md` | bytes=1137 |
| 19 | `files.replace-from-staged` | Changed | `README.md` | bytes=41322 |
| 20 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-R state=done |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-G state=in-progress |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=in-progress |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=in-progress |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01 state=in-progress |
| 26 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1 state=in-progress |
| 27 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01 state=done |
| 28 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01 state=done |
| 29 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02 state=done |
| 30 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03 state=done |
| 31 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04 state=done |
| 32 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 33 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03 state=done |
| 34 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 35 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 36 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 37 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 38 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 39 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=blocked |
| 40 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-V state=not-ready |
| 41 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C02 state=not-ready |
| 42 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C03 state=not-ready |
| 43 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |
| 44 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W02-C05 state=not-ready |
| 45 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 46 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C04 state=not-ready |
| 47 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17 state=not-ready |
| 48 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS873/attempt-001.json`
- Summary: run=RS873 attempt=1 lineage=exact
- After SHA-256: `332895f3a16ea40edc7c688cb0882694b94d693c27bf50630fbb98f40c88847b`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS873/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS873/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS873/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS873/attempt-001.json`
- Summary: pointer=/validations/1/Id

## 6. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS873/attempt-001.json`
- Summary: pointer=/validations/1/ExitCode

## 7. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS873/attempt-001.json`
- Summary: pointer=/validations/2/Id

## 8. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS873/attempt-001.json`
- Summary: pointer=/validations/2/ExitCode

## 9. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS873/attempt-001.json`
- Summary: pointer=/validations/3/Id

## 10. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS873/attempt-001.json`
- Summary: pointer=/validations/3/ExitCode

## 11. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.temporal/RecurrenceFrequency.cs`
- Summary: bytes=210
- After SHA-256: `ac2e27cb140fb4b1e8f36ccac2ed1a9a706eec19a1df25d8461f5f0a62a89453`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.temporal/RecurrenceInvalidDatePolicy.cs`
- Summary: bytes=209
- After SHA-256: `f7c9f90e132a4e31881ae18e5fe606582f7e79b1bcf2b1ff9ff902a144203b97`

## 14. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.temporal/CivilRecurrence.cs`
- Summary: bytes=1246
- After SHA-256: `a81231dd15471c842cc112144b5a3132aa717c68a2c3837b06ce7c4b823f4595`

## 15. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.temporal/CivilRecurrenceOperations.cs`
- Summary: bytes=3727
- After SHA-256: `1eb408c9a0a5536b78e1f38da190233cfbcb4f4a8ca0861a806cc995a29601a6`

## 16. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.temporal.tests/M14RecurrenceBusinessDayRedTests.cs`
- Summary: bytes=3720
- Before SHA-256: `3a37fca448f1fb84f65fddfd36360d5eccbda4da32fa3fc8cac0f14a0eb7db94`
- After SHA-256: `de80a9cf7142cff18ef533024aba0f7eb45a4ea3c57ec863b61f66fa1514483b`

## 17. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.temporal.tests/M14CivilRecurrenceTests.cs`
- Summary: bytes=7053
- After SHA-256: `1f3b7dbd22ab7ec8cf83ef8202899a978ff4344364145ef3507ac778d57f3121`

## 18. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m14-anchored-recurrence-green-rs874.md`
- Summary: bytes=1137
- After SHA-256: `598ee9b9cb622de965479789988bab563f66a38b2bb5865387dc2b73a0f999d6`

## 19. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=41322
- Before SHA-256: `a33d98fa6a17071f8f142ceece6f1bfe645adf38cd994ea8a4b82eda2a8e4bf8`
- After SHA-256: `74c6f7f80e1e61a4e9bf90192663c597ca09a26a29f79b1b274673afdfbbbd90`

## 20. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `9e769a01d2c114e17cf28947ed91699aff86735ca34b5f63482270501b67582f`
- After SHA-256: `23e7bdc537e7bc815c044b1c04378c720459279a58fbe42e5caaf13730b59d30`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-R state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-G state=in-progress
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=in-progress
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=in-progress
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01 state=in-progress
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 26. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1 state=in-progress
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 27. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01 state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 28. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01 state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 29. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02 state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 30. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03 state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 31. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04 state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 32. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 33. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03 state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 34. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 35. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 36. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 37. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 38. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 39. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=blocked
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 40. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-V state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 41. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C02 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 42. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C03 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 43. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 44. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 45. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 46. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C04 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 47. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 48. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

