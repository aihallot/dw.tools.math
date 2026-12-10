# RS806 Attempt 001 Payload Operations

- Operations: 35
- Changed: 2
- No change: 0
- Verified: 33
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS805/attempt-001.json` | run=RS805 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS805/attempt-001.json` | pointer=/boundaryViolations |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS805/attempt-001.json` | pointer=/validations/0/Id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS805/attempt-001.json` | pointer=/validations/0/ExitCode |
| 5 | `require.json-value-equals` | Verified | `.workflow/runs/RS805/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W02-C05 state=not-ready |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=blocked |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03 state=done |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C04 state=not-ready |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=in-progress |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01 state=in-progress |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01-T1-A state=done |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=not-ready |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17 state=not-ready |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01-T1-B state=done |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-V state=not-ready |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01 state=done |
| 26 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01-T1 state=done |
| 27 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01-T1-C state=done |
| 28 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02 state=in-progress |
| 29 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1 state=in-progress |
| 30 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-R state=done |
| 31 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-G state=in-progress |
| 32 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS805/attempt-001.json` | pointer=/validations/1/Id |
| 33 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS805/attempt-001.json` | pointer=/validations/1/ExitCode |
| 34 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM14CompleteTemporalCompilerContracts.cs` | bytes=22204 |
| 35 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m14-complete-temporal-compiled-contracts-rs806.md` | bytes=2556 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS805/attempt-001.json`
- Summary: run=RS805 attempt=1 lineage=exact
- After SHA-256: `93d0f24d582fc99f150f62ba8db93bed655e1e61a52c831b58be22c02a94b8e1`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS805/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS805/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS805/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS805/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=blocked
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03 state=done
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C04 state=not-ready
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=in-progress
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01 state=in-progress
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01-T1-A state=done
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=not-ready
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17 state=not-ready
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01-T1-B state=done
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-V state=not-ready
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01 state=done
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 26. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01-T1 state=done
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 27. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01-T1-C state=done
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 28. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02 state=in-progress
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 29. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1 state=in-progress
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 30. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-R state=done
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 31. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-G state=in-progress
- After SHA-256: `96e9edac7c377e0b9e74082ce90faba40a2f323e7abd07b303056c28cf3e5fa1`

## 32. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS805/attempt-001.json`
- Summary: pointer=/validations/1/Id

## 33. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS805/attempt-001.json`
- Summary: pointer=/validations/1/ExitCode

## 34. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/VerifyM14CompleteTemporalCompilerContracts.cs`
- Summary: bytes=22204
- After SHA-256: `65ceddb86fbc8936171f4be876cfce87b8b4548872ca2a00754340bd02ead3b1`

## 35. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m14-complete-temporal-compiled-contracts-rs806.md`
- Summary: bytes=2556
- After SHA-256: `7975ac7b78f0ec9075a4d1bde964a19f75a638771d1fc508ba864fc50c001ced`

