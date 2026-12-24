# RS964 Attempt 001 Payload Operations

- Operations: 18
- Changed: 5
- No change: 0
- Verified: 13
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS963/attempt-001.json` | run=RS963 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS963/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS963/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17EstimationApiDispositionTests.cs` | bytes=10128 |
| 6 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-estimation-api-disposition-rs964.md` | bytes=1030 |
| 7 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/m17-estimation-api-disposition-rs964.json` | bytes=6196 |
| 8 | `files.replace-from-staged` | Changed | `README.md` | bytes=56364 |
| 9 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1-R state=done |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1-G state=done |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1-V state=in-progress |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=blocked |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=blocked |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS963/attempt-001.json`
- Summary: run=RS963 attempt=1 lineage=exact
- After SHA-256: `545ffc112dd4039e7afe0c1aa0266f0974b2b097555db28907bd0f7332affa1d`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS963/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS963/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17EstimationApiDispositionTests.cs`
- Summary: bytes=10128
- After SHA-256: `6f0a01fc13be1d601018120a09d9f0f1d9d78879f84f4aa4389c5ce176db37d2`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-estimation-api-disposition-rs964.md`
- Summary: bytes=1030
- After SHA-256: `5d6962f4103f468899ba3a975ff25b96ec3276657ca8a676a990e289ca7c1d0b`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/m17-estimation-api-disposition-rs964.json`
- Summary: bytes=6196
- After SHA-256: `ee86125f5d46937420ada64cb359c6e59a5b42c642250abc2f9ad8c7200b0818`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=56364
- Before SHA-256: `0f0944ad69d1f741725835f856cbcd0e5776233099c58a3cbf80b332760a600c`
- After SHA-256: `4bc8117589ef836bed01c400a9cbeaa0d540917b3ffd206a6f65076dd5a47625`

## 9. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `bf5c4b5a712ff8eb5d80d14bebcad11fdf379efb7c82cfa40159943d24f9caa3`
- After SHA-256: `5a33619f75d549609126f896b7898f8a08a3937980d628d1ce1da826eff80058`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1-R state=done
- After SHA-256: `d379e2589542665c1899553a025f0bbd644dc966e584997590278bf49bddbec9`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1-G state=done
- After SHA-256: `d379e2589542665c1899553a025f0bbd644dc966e584997590278bf49bddbec9`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1-V state=in-progress
- After SHA-256: `d379e2589542665c1899553a025f0bbd644dc966e584997590278bf49bddbec9`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `d379e2589542665c1899553a025f0bbd644dc966e584997590278bf49bddbec9`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=blocked
- After SHA-256: `d379e2589542665c1899553a025f0bbd644dc966e584997590278bf49bddbec9`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=blocked
- After SHA-256: `d379e2589542665c1899553a025f0bbd644dc966e584997590278bf49bddbec9`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `d379e2589542665c1899553a025f0bbd644dc966e584997590278bf49bddbec9`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `d379e2589542665c1899553a025f0bbd644dc966e584997590278bf49bddbec9`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `d379e2589542665c1899553a025f0bbd644dc966e584997590278bf49bddbec9`

