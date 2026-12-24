# RS863 Attempt 001 Payload Operations

- Operations: 53
- Changed: 6
- No change: 0
- Verified: 47
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS862/attempt-001.json` | run=RS862 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS862/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS862/preparation-proof.json` | pointer=/preparationValidationIds |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS862/attempt-001.json` | pointer=/validations/0/Id |
| 5 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS862/attempt-001.json` | pointer=/validations/0/ExitCode |
| 6 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS862/attempt-001.json` | pointer=/validations/1/Id |
| 7 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS862/attempt-001.json` | pointer=/validations/1/ExitCode |
| 8 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS862/attempt-001.json` | pointer=/validations/2/Id |
| 9 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS862/attempt-001.json` | pointer=/validations/2/ExitCode |
| 10 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS862/attempt-001.json` | pointer=/validations/3/Id |
| 11 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS862/attempt-001.json` | pointer=/validations/3/ExitCode |
| 12 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 13 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m14-versioned-zone-verify-closure-rs863.md` | bytes=2832 |
| 14 | `files.replace-from-staged` | Changed | `README.md` | bytes=39873 |
| 15 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 16 | `project-plan.converge-node-to-done` | Changed | `.aura/workflow/plan/project.json` | node=M14-W01-C04-T1-V in-progress->implemented->validated->done |
| 17 | `project-plan.converge-node-to-done` | Changed | `.aura/workflow/plan/project.json` | node=M14-W01-C04-T1 in-progress->implemented->validated->done |
| 18 | `project-plan.converge-node-to-done` | Changed | `.aura/workflow/plan/project.json` | node=M14-W01-C04 in-progress->implemented->validated->done |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04-T1-V state=done |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04-T1 state=done |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04 state=done |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01 state=done |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02 state=done |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1 state=done |
| 26 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-R state=done |
| 27 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-G state=done |
| 28 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-V state=done |
| 29 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03 state=done |
| 30 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1 state=done |
| 31 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1-R state=done |
| 32 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1-G state=done |
| 33 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1-V state=done |
| 34 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03 state=done |
| 35 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04-T1-R state=done |
| 36 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04-T1-G state=done |
| 37 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 38 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 39 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 40 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 41 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 42 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=blocked |
| 43 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W02-C05 state=not-ready |
| 44 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 45 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C04 state=not-ready |
| 46 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=not-ready |
| 47 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01 state=not-ready |
| 48 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1 state=not-ready |
| 49 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-R state=not-ready |
| 50 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17 state=not-ready |
| 51 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |
| 52 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=in-progress |
| 53 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01 state=in-progress |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS862/attempt-001.json`
- Summary: run=RS862 attempt=1 lineage=exact
- After SHA-256: `a0a6136f9b9371870e50ff980bee1222add919178ecba41c4450220745543bdb`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS862/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS862/preparation-proof.json`
- Summary: pointer=/preparationValidationIds

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS862/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS862/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 6. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS862/attempt-001.json`
- Summary: pointer=/validations/1/Id

## 7. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS862/attempt-001.json`
- Summary: pointer=/validations/1/ExitCode

## 8. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS862/attempt-001.json`
- Summary: pointer=/validations/2/Id

## 9. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS862/attempt-001.json`
- Summary: pointer=/validations/2/ExitCode

## 10. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS862/attempt-001.json`
- Summary: pointer=/validations/3/Id

## 11. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS862/attempt-001.json`
- Summary: pointer=/validations/3/ExitCode

## 12. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m14-versioned-zone-verify-closure-rs863.md`
- Summary: bytes=2832
- After SHA-256: `0336d31d76a2e99b258e412e7f1032fc115ef8c6696b289bf993c158ea76d54d`

## 14. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=39873
- Before SHA-256: `2bd11b1a9e04ee21c5e60b44b4c1689f9dc855311ffb12448addfe2f16df1c0d`
- After SHA-256: `3cd3829e08581247735b8fc03b49e5ac514e06c27bb9e40861d3b18d5c9c5106`

## 15. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `4f922fda70e6dfc9427a7f8de9f0ecd041014570335be8b61e1c6ed8bb4071bf`
- After SHA-256: `ebcfe68e432d026a2f639736612704ef745f2add10765afbdd650de675fca5cf`

## 16. `project-plan.converge-node-to-done`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04-T1-V in-progress->implemented->validated->done
- Before SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`
- After SHA-256: `cd268a785fb931b4542f59125f7a891e6fdd7bb00279db93e4fc31c645a8b403`

## 17. `project-plan.converge-node-to-done`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04-T1 in-progress->implemented->validated->done
- Before SHA-256: `cd268a785fb931b4542f59125f7a891e6fdd7bb00279db93e4fc31c645a8b403`
- After SHA-256: `e49654de0536af980758f8aacf1038f3eaca28378529c5e215a102f9f19b32e7`

## 18. `project-plan.converge-node-to-done`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04 in-progress->implemented->validated->done
- Before SHA-256: `e49654de0536af980758f8aacf1038f3eaca28378529c5e215a102f9f19b32e7`
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04-T1-V state=done
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04-T1 state=done
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04 state=done
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01 state=done
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02 state=done
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1 state=done
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 26. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-R state=done
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 27. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-G state=done
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 28. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-V state=done
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 29. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03 state=done
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 30. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1 state=done
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 31. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1-R state=done
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 32. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1-G state=done
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 33. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1-V state=done
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 34. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03 state=done
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 35. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04-T1-R state=done
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 36. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04-T1-G state=done
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 37. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 38. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 39. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 40. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 41. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 42. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=blocked
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 43. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 44. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 45. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C04 state=not-ready
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 46. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=not-ready
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 47. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01 state=not-ready
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 48. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1 state=not-ready
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 49. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-R state=not-ready
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 50. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17 state=not-ready
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 51. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 52. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=in-progress
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

## 53. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01 state=in-progress
- After SHA-256: `106100123bcd476a1bd3ba7c221b67d7f505e71efe72338b2c2e020291295eb9`

