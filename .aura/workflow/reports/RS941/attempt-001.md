# RS941 Attempt 001 Payload Operations

- Operations: 18
- Changed: 5
- No change: 0
- Verified: 13
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS940/attempt-001.json` | run=RS940 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS940/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS940/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.statistics/BetaDistribution64.cs` | bytes=4208 |
| 6 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17BetaEvaluationTests.cs` | bytes=2261 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-beta-evaluation-green-rs941.md` | bytes=637 |
| 8 | `files.replace-from-staged` | Changed | `README.md` | bytes=51850 |
| 9 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C01-T1-R state=done |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C01-T1-G state=in-progress |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C01-T1-V state=not-ready |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=blocked |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=blocked |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS940/attempt-001.json`
- Summary: run=RS940 attempt=1 lineage=exact
- After SHA-256: `5414054eb1fc20f01df23dbe57b8fc359ee5ef3b7fa8d2f297463bff67b741ee`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS940/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS940/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.statistics/BetaDistribution64.cs`
- Summary: bytes=4208
- After SHA-256: `1cdbf162b62fa4d5b17d8dc475ab83d9a4fe82d35f95b3442e583769f0b5132c`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17BetaEvaluationTests.cs`
- Summary: bytes=2261
- After SHA-256: `2a9f7e7e3d9d7a4a6c138a30ed70855f59e2f685e37d0acb23d1e920dd92f12c`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-beta-evaluation-green-rs941.md`
- Summary: bytes=637
- After SHA-256: `49213aa6199fbb48fc55f250ccfac4a6c678f506443f02bdfbd75f0115d53d27`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=51850
- Before SHA-256: `f7db7c49aca59801f700b1debd8a7baaddf90a775c01e0eeed48416c24c5869e`
- After SHA-256: `088f1cdc46b15a3bf88e4751584b61ed472411ce2f22ab9208ae3410fa48cb9b`

## 9. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `983607b14631b1c582bfd93e945d1af10ea05a59881308e90703fd14d3ddca70`
- After SHA-256: `1eedd65cad7355a494d1288b1ddcd592d7c1735266fb75a4e4fe4de123f724f4`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C01-T1-R state=done
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C01-T1-G state=in-progress
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C01-T1-V state=not-ready
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=blocked
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=blocked
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

