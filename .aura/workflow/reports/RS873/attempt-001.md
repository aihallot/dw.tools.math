# RS873 Attempt 001 Payload Operations

- Operations: 46
- Changed: 9
- No change: 0
- Verified: 37
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS872/attempt-001.json` | run=RS872 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS872/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS872/attempt-001.json` | pointer=/validations/0/Id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS872/attempt-001.json` | pointer=/validations/0/ExitCode |
| 5 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS872/attempt-001.json` | pointer=/validations/1/Id |
| 6 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS872/attempt-001.json` | pointer=/validations/1/ExitCode |
| 7 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS872/attempt-001.json` | pointer=/validations/2/Id |
| 8 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS872/attempt-001.json` | pointer=/validations/2/ExitCode |
| 9 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 10 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.temporal/CalendarSystem.cs` | bytes=171 |
| 11 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.temporal/CalendarDate.cs` | bytes=2403 |
| 12 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.temporal/GregorianCalendarOperations.cs` | bytes=2393 |
| 13 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.temporal.tests/M14CalendarCandidateRedTests.cs` | bytes=4586 |
| 14 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.temporal.tests/M14CalendarLabelTests.cs` | bytes=6028 |
| 15 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m14-calendar-label-green-rs873.md` | bytes=1333 |
| 16 | `files.replace-from-staged` | Changed | `README.md` | bytes=41313 |
| 17 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 18 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-G ready->in-progress |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-R state=done |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-G state=in-progress |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=in-progress |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=in-progress |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01 state=in-progress |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1 state=in-progress |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01 state=done |
| 26 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01 state=done |
| 27 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02 state=done |
| 28 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03 state=done |
| 29 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04 state=done |
| 30 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 31 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03 state=done |
| 32 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 33 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 34 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 35 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 36 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 37 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=blocked |
| 38 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-V state=not-ready |
| 39 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C02 state=not-ready |
| 40 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C03 state=not-ready |
| 41 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |
| 42 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W02-C05 state=not-ready |
| 43 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 44 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C04 state=not-ready |
| 45 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17 state=not-ready |
| 46 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS872/attempt-001.json`
- Summary: run=RS872 attempt=1 lineage=exact
- After SHA-256: `b9d6e1606da88b5194e833fe4e5de85ee0e8920aba9039a8dc277d30334af806`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS872/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS872/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS872/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS872/attempt-001.json`
- Summary: pointer=/validations/1/Id

## 6. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS872/attempt-001.json`
- Summary: pointer=/validations/1/ExitCode

## 7. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS872/attempt-001.json`
- Summary: pointer=/validations/2/Id

## 8. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS872/attempt-001.json`
- Summary: pointer=/validations/2/ExitCode

## 9. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.temporal/CalendarSystem.cs`
- Summary: bytes=171
- After SHA-256: `b41e4057a245df7fb85ae258b61bf073768b705d887f1db0e4f85bf689ffdcad`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.temporal/CalendarDate.cs`
- Summary: bytes=2403
- After SHA-256: `721988b614513ebb3087163a14877083629e4434ae40f48f3dc287777de817c5`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.temporal/GregorianCalendarOperations.cs`
- Summary: bytes=2393
- Before SHA-256: `f0b0b1b2a327304926ad742d3c50cd7b0acc5ae96866605642e5b97bfec75eda`
- After SHA-256: `633f82220ac7d45cff626571ea47d601f85eb90957075560314329f0d559bc5d`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.temporal.tests/M14CalendarCandidateRedTests.cs`
- Summary: bytes=4586
- Before SHA-256: `bdf2043b0fc8744bea28be2ddfb3af2c5b18313e506e81a1c0f37e2b661c7c1b`
- After SHA-256: `6e23ef53b01ef9844e2e230c6d0a9ef6157c1d490cf5d36dbfa5906996fca65f`

## 14. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.temporal.tests/M14CalendarLabelTests.cs`
- Summary: bytes=6028
- After SHA-256: `4b8970d35a28afda26937c66a33bda1d52937bdcdede996c2551e2c06ec49d41`

## 15. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m14-calendar-label-green-rs873.md`
- Summary: bytes=1333
- After SHA-256: `f77777ae1cfa7539740bb090877066e894230203566efd5278405af2f7a3a105`

## 16. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=41313
- Before SHA-256: `70c05f98ea7dc513a023b3bc869689016162a07edc9cc32af92f5411e35d82b5`
- After SHA-256: `a33d98fa6a17071f8f142ceece6f1bfe645adf38cd994ea8a4b82eda2a8e4bf8`

## 17. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `1872dd1fd562533baa47f9e20be1604cf11c9e0356c4bfaf5bfe2664d570bc45`
- After SHA-256: `fe2a94795b2f5be80c91b0479141c3b3f709fe7b52f6f65632089a97364e0c7a`

## 18. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-G ready->in-progress
- Before SHA-256: `56b020c69e94e1d9c3ed32b21d384b856fc94062282c64db41e436f91e726a58`
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-R state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-G state=in-progress
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=in-progress
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=in-progress
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01 state=in-progress
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1 state=in-progress
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01 state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 26. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01 state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 27. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02 state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 28. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03 state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 29. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04 state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 30. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 31. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03 state=done
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 32. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 33. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 34. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 35. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 36. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 37. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=blocked
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 38. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-V state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 39. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C02 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 40. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C03 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 41. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 42. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 43. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 44. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C04 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 45. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

## 46. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `be4b879ca19533e6bbb65b0aa9e71ba47d21c4718cbbbe2463979af48e56bed9`

