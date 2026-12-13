# RS881 Attempt 001 Payload Operations

- Operations: 56
- Changed: 5
- No change: 0
- Verified: 51
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS880/attempt-001.json` | run=RS880 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS880/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS880/attempt-001.json` | pointer=/validations/0/Id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS880/attempt-001.json` | pointer=/validations/0/ExitCode |
| 5 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS880/attempt-001.json` | pointer=/validations/1/Id |
| 6 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS880/attempt-001.json` | pointer=/validations/1/ExitCode |
| 7 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS880/attempt-001.json` | pointer=/validations/2/Id |
| 8 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS880/attempt-001.json` | pointer=/validations/2/ExitCode |
| 9 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS880/attempt-001.json` | pointer=/validations/3/Id |
| 10 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS880/attempt-001.json` | pointer=/validations/3/ExitCode |
| 11 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS880/attempt-001.json` | pointer=/validations/4/Id |
| 12 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS880/attempt-001.json` | pointer=/validations/4/ExitCode |
| 13 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS880/attempt-001.json` | pointer=/validations/5/Id |
| 14 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS880/attempt-001.json` | pointer=/validations/5/ExitCode |
| 15 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS880/attempt-001.json` | pointer=/validations/6/Id |
| 16 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS880/attempt-001.json` | pointer=/validations/6/ExitCode |
| 17 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS880/attempt-001.json` | pointer=/validations/7/Id |
| 18 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS880/attempt-001.json` | pointer=/validations/7/ExitCode |
| 19 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS880/attempt-001.json` | pointer=/validations/8/Id |
| 20 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS880/attempt-001.json` | pointer=/validations/8/ExitCode |
| 21 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS880/attempt-001.json` | pointer=/validations/9/Id |
| 22 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS880/attempt-001.json` | pointer=/validations/9/ExitCode |
| 23 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 24 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.temporal.tests/M14IndependentTemporalApiTests.cs` | bytes=19359 |
| 25 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.temporal.tests/M14IndependentTemporalRetainedTests.cs` | bytes=23904 |
| 26 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m14-calendar-recurrence-retained-compatibility-rs881.md` | bytes=1490 |
| 27 | `files.replace-from-staged` | Changed | `README.md` | bytes=41373 |
| 28 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 29 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-R state=done |
| 30 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-G state=done |
| 31 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-V state=in-progress |
| 32 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=in-progress |
| 33 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=in-progress |
| 34 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01 state=in-progress |
| 35 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1 state=in-progress |
| 36 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01 state=done |
| 37 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01 state=done |
| 38 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02 state=done |
| 39 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03 state=done |
| 40 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04 state=done |
| 41 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 42 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03 state=done |
| 43 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 44 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 45 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 46 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 47 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 48 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=blocked |
| 49 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C02 state=not-ready |
| 50 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C03 state=not-ready |
| 51 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |
| 52 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W02-C05 state=not-ready |
| 53 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 54 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C04 state=not-ready |
| 55 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17 state=not-ready |
| 56 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS880/attempt-001.json`
- Summary: run=RS880 attempt=1 lineage=exact
- After SHA-256: `6e0511afb84da5b0f5a3f224a0453184c0983db0591a9639cbbd0e689a3ed86d`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS880/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS880/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS880/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS880/attempt-001.json`
- Summary: pointer=/validations/1/Id

## 6. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS880/attempt-001.json`
- Summary: pointer=/validations/1/ExitCode

## 7. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS880/attempt-001.json`
- Summary: pointer=/validations/2/Id

## 8. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS880/attempt-001.json`
- Summary: pointer=/validations/2/ExitCode

## 9. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS880/attempt-001.json`
- Summary: pointer=/validations/3/Id

## 10. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS880/attempt-001.json`
- Summary: pointer=/validations/3/ExitCode

## 11. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS880/attempt-001.json`
- Summary: pointer=/validations/4/Id

## 12. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS880/attempt-001.json`
- Summary: pointer=/validations/4/ExitCode

## 13. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS880/attempt-001.json`
- Summary: pointer=/validations/5/Id

## 14. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS880/attempt-001.json`
- Summary: pointer=/validations/5/ExitCode

## 15. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS880/attempt-001.json`
- Summary: pointer=/validations/6/Id

## 16. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS880/attempt-001.json`
- Summary: pointer=/validations/6/ExitCode

## 17. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS880/attempt-001.json`
- Summary: pointer=/validations/7/Id

## 18. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS880/attempt-001.json`
- Summary: pointer=/validations/7/ExitCode

## 19. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS880/attempt-001.json`
- Summary: pointer=/validations/8/Id

## 20. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS880/attempt-001.json`
- Summary: pointer=/validations/8/ExitCode

## 21. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS880/attempt-001.json`
- Summary: pointer=/validations/9/Id

## 22. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS880/attempt-001.json`
- Summary: pointer=/validations/9/ExitCode

## 23. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 24. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.temporal.tests/M14IndependentTemporalApiTests.cs`
- Summary: bytes=19359
- Before SHA-256: `3ec9c4d6c2b008fb445ce9f4104f7fe007d6043c1f482aadb0a84470ee44f580`
- After SHA-256: `f003f3f8e41489fa5686f2fa0d2b3c3ee61b4fb2358eab3431aab9caeebc2a64`

## 25. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.temporal.tests/M14IndependentTemporalRetainedTests.cs`
- Summary: bytes=23904
- Before SHA-256: `859d6a0b0ba789f15b0cde04c1db64e4218459d0340270778bfe97d3b2e780d6`
- After SHA-256: `4ef267a9f3dff1da6d2c88ff71bc2e250141818d5fcb87b90361e7ee556dde35`

## 26. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m14-calendar-recurrence-retained-compatibility-rs881.md`
- Summary: bytes=1490
- After SHA-256: `eb03c0afb186ba74c4bd0318ee1cd25d4e24ecc1012aa9ab5c09087d79fe6dbd`

## 27. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=41373
- Before SHA-256: `5d37b3b343394444f597167c34b73e970eebd8ffbaa12b48f9bc43cd02cb6c6c`
- After SHA-256: `4cc0f56ca362598086296756151764ec3994c2e79855609d3385c2803f46a8b1`

## 28. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `1406720f84d14dbb80a2912e6b9b80d9c8c801de7e547631b2f24424262e3cb7`
- After SHA-256: `2abf387571dde1388e34c4cfd631495f3c94cc7d961e33918b1893b98a3fcebe`

## 29. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-R state=done
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 30. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-G state=done
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 31. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-V state=in-progress
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 32. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=in-progress
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 33. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=in-progress
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 34. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01 state=in-progress
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 35. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1 state=in-progress
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 36. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01 state=done
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 37. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01 state=done
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 38. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02 state=done
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 39. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03 state=done
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 40. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04 state=done
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 41. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 42. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03 state=done
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 43. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 44. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 45. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 46. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 47. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 48. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=blocked
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 49. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C02 state=not-ready
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 50. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C03 state=not-ready
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 51. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 52. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 53. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 54. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C04 state=not-ready
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 55. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17 state=not-ready
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 56. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

