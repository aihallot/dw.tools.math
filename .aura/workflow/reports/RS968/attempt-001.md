# RS968 Attempt 001 Payload Operations

- Operations: 20
- Changed: 4
- No change: 0
- Verified: 16
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS967/attempt-001.json` | run=RS967 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS967/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS967/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-regression-linear-polynomial-contract-rs968.md` | bytes=3708 |
| 6 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.numerics.tests/M17RegressionQrRedTests.cs` | bytes=2678 |
| 7 | `files.replace-from-staged` | Changed | `README.md` | bytes=57194 |
| 8 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02 state=done |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C03 state=in-progress |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C03-T1 state=in-progress |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C03-T1-R state=in-progress |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C03-T1-G state=not-ready |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C03-T1-V state=not-ready |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=blocked |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=blocked |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS967/attempt-001.json`
- Summary: run=RS967 attempt=1 lineage=exact
- After SHA-256: `c0ff5b2eb5e4e7689b1d13c81dea6b909994abe347371b5d6c5983e1136be3a7`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS967/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS967/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-regression-linear-polynomial-contract-rs968.md`
- Summary: bytes=3708
- After SHA-256: `aaf1957e33f6a55aa3439928d677bc83cfeae1b1f74254e320d936e09fa6b0e7`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.numerics.tests/M17RegressionQrRedTests.cs`
- Summary: bytes=2678
- After SHA-256: `e93128a4d6ab1ac5478f6020896d27dd0fe35c6088eb6b50303e535f880c29aa`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=57194
- Before SHA-256: `eb7c5ba90b84eb2b3c63d9805a85e64bef947be928896691abfdf3ad75333e27`
- After SHA-256: `ad362c842dd2e183dfa5cae6505ef34d495bf501ab35fa315ed1fc471a2ae624`

## 8. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `fc4cb2d7a1f1b71821ca75474cdf20d4b2c230998faecc7fa608fb5a4dd24043`
- After SHA-256: `2a4e1a8597b067d17e2fe3037eca0a9eefa4c8b5c4319fba737c3f4e90e2d279`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02 state=done
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C03 state=in-progress
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C03-T1 state=in-progress
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C03-T1-R state=in-progress
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C03-T1-G state=not-ready
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C03-T1-V state=not-ready
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=blocked
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=blocked
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

