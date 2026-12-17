# RS969 Attempt 001 Payload Operations

- Operations: 20
- Changed: 4
- No change: 0
- Verified: 16
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS968/attempt-001.json` | run=RS968 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS968/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS968/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-logistic-regression-contract-rs969.md` | bytes=4162 |
| 6 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.numerics.tests/M17RegressionQrRedTests.cs` | bytes=3452 |
| 7 | `files.replace-from-staged` | Changed | `README.md` | bytes=57451 |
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
- Path: `.aura/workflow/reports/RS968/attempt-001.json`
- Summary: run=RS968 attempt=1 lineage=exact
- After SHA-256: `43417e1b0387d907f8fc3a6e03b711038e9d28be6b0575224aa38c3d51ab6c16`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS968/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS968/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-logistic-regression-contract-rs969.md`
- Summary: bytes=4162
- After SHA-256: `c95371b124718766c6a042ed1035082882a4dbdc9817b80375a274b33d3cccd9`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.numerics.tests/M17RegressionQrRedTests.cs`
- Summary: bytes=3452
- Before SHA-256: `e93128a4d6ab1ac5478f6020896d27dd0fe35c6088eb6b50303e535f880c29aa`
- After SHA-256: `f4e3e8d5caad4410839affdcc5d5440eeff0af4b9c247d0be483fb82f1463fcc`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=57451
- Before SHA-256: `ad362c842dd2e183dfa5cae6505ef34d495bf501ab35fa315ed1fc471a2ae624`
- After SHA-256: `a98b4057ae608a99ef52d2ac65fddf95ff52054184ecfaf151944f885cbbb0b4`

## 8. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `1537d95a73b3153b3767b4dbe5ac391e7fd172f2f8d6e2b24f672450082d9010`
- After SHA-256: `8e0ea12a1f5a45d0452ef9a27a50583c114c3b22f5de6b5c987d7b35777755e3`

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

