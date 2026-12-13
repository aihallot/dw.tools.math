# RS880 Attempt 001 Payload Operations

- Operations: 53
- Changed: 4
- No change: 0
- Verified: 49
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS879/attempt-001.json` | run=RS879 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS879/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS879/attempt-001.json` | pointer=/validations/0/Id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS879/attempt-001.json` | pointer=/validations/0/ExitCode |
| 5 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS879/attempt-001.json` | pointer=/validations/1/Id |
| 6 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS879/attempt-001.json` | pointer=/validations/1/ExitCode |
| 7 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS879/attempt-001.json` | pointer=/validations/2/Id |
| 8 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS879/attempt-001.json` | pointer=/validations/2/ExitCode |
| 9 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS879/attempt-001.json` | pointer=/validations/3/Id |
| 10 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS879/attempt-001.json` | pointer=/validations/3/ExitCode |
| 11 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS879/attempt-001.json` | pointer=/validations/4/Id |
| 12 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS879/attempt-001.json` | pointer=/validations/4/ExitCode |
| 13 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS879/attempt-001.json` | pointer=/validations/5/Id |
| 14 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS879/attempt-001.json` | pointer=/validations/5/ExitCode |
| 15 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS879/attempt-001.json` | pointer=/validations/6/Id |
| 16 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS879/attempt-001.json` | pointer=/validations/6/ExitCode |
| 17 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS879/attempt-001.json` | pointer=/validations/7/Id |
| 18 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS879/attempt-001.json` | pointer=/validations/7/ExitCode |
| 19 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS879/attempt-001.json` | pointer=/validations/8/Id |
| 20 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS879/attempt-001.json` | pointer=/validations/8/ExitCode |
| 21 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 22 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM14CalendarRecurrenceCompilerContracts.cs` | bytes=13179 |
| 23 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m14-calendar-recurrence-compiler-verify-rs880.md` | bytes=1180 |
| 24 | `files.replace-from-staged` | Changed | `README.md` | bytes=41381 |
| 25 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 26 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-R state=done |
| 27 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-G state=done |
| 28 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-V state=in-progress |
| 29 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=in-progress |
| 30 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=in-progress |
| 31 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01 state=in-progress |
| 32 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1 state=in-progress |
| 33 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01 state=done |
| 34 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01 state=done |
| 35 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02 state=done |
| 36 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03 state=done |
| 37 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04 state=done |
| 38 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 39 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03 state=done |
| 40 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 41 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 42 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 43 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 44 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 45 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=blocked |
| 46 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C02 state=not-ready |
| 47 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C03 state=not-ready |
| 48 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |
| 49 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W02-C05 state=not-ready |
| 50 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 51 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C04 state=not-ready |
| 52 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17 state=not-ready |
| 53 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS879/attempt-001.json`
- Summary: run=RS879 attempt=1 lineage=exact
- After SHA-256: `df7b0bb75b94cd9d8a4444fdd265bfcf23a5e8afb029f13cd485f866813bfb37`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS879/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS879/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS879/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS879/attempt-001.json`
- Summary: pointer=/validations/1/Id

## 6. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS879/attempt-001.json`
- Summary: pointer=/validations/1/ExitCode

## 7. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS879/attempt-001.json`
- Summary: pointer=/validations/2/Id

## 8. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS879/attempt-001.json`
- Summary: pointer=/validations/2/ExitCode

## 9. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS879/attempt-001.json`
- Summary: pointer=/validations/3/Id

## 10. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS879/attempt-001.json`
- Summary: pointer=/validations/3/ExitCode

## 11. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS879/attempt-001.json`
- Summary: pointer=/validations/4/Id

## 12. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS879/attempt-001.json`
- Summary: pointer=/validations/4/ExitCode

## 13. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS879/attempt-001.json`
- Summary: pointer=/validations/5/Id

## 14. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS879/attempt-001.json`
- Summary: pointer=/validations/5/ExitCode

## 15. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS879/attempt-001.json`
- Summary: pointer=/validations/6/Id

## 16. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS879/attempt-001.json`
- Summary: pointer=/validations/6/ExitCode

## 17. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS879/attempt-001.json`
- Summary: pointer=/validations/7/Id

## 18. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS879/attempt-001.json`
- Summary: pointer=/validations/7/ExitCode

## 19. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS879/attempt-001.json`
- Summary: pointer=/validations/8/Id

## 20. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS879/attempt-001.json`
- Summary: pointer=/validations/8/ExitCode

## 21. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 22. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/VerifyM14CalendarRecurrenceCompilerContracts.cs`
- Summary: bytes=13179
- After SHA-256: `81463a6626ecc2e8374224a20c7dd3e71ad87a6d7983a029a86b4ef102e60e53`

## 23. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m14-calendar-recurrence-compiler-verify-rs880.md`
- Summary: bytes=1180
- After SHA-256: `8bc9a09f5d0e5176087ed101c2fdb9d68faffe7fccf321e1b149e5d320f1db20`

## 24. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=41381
- Before SHA-256: `c30499ba5b887a586d747482777d92a91548c48f08e3d6f7130fe040298d8861`
- After SHA-256: `5d37b3b343394444f597167c34b73e970eebd8ffbaa12b48f9bc43cd02cb6c6c`

## 25. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `4157a3d598cfb86e650cd76026e5064c33aad5a83fa96f822f30306c75e3365d`
- After SHA-256: `3694a1e5ff3ca6654967d889e851e8a2eb914036f66dfa6792b6e3b947f99df5`

## 26. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-R state=done
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 27. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-G state=done
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 28. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-V state=in-progress
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 29. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=in-progress
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 30. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=in-progress
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 31. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01 state=in-progress
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 32. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1 state=in-progress
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 33. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01 state=done
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 34. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01 state=done
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 35. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02 state=done
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 36. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03 state=done
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 37. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04 state=done
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 38. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 39. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03 state=done
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 40. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 41. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 42. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 43. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 44. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 45. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=blocked
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 46. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C02 state=not-ready
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 47. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C03 state=not-ready
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 48. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 49. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 50. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 51. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C04 state=not-ready
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 52. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17 state=not-ready
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

## 53. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `55587b9293efe59731fa319c03c0adca1490e8bdb1555fcab9626624fb519213`

