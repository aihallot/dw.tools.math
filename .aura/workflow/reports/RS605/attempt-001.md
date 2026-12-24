# RS605 Attempt 001 Payload Operations

- Operations: 12
- Changed: 3
- No change: 0
- Verified: 9
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS604/attempt-001.json` | run=RS604 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C01 state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02 state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1 state=in-progress |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-R state=done |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-G state=in-progress |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-V state=not-ready |
| 8 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 9 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 10 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12NuGetMetadataProvider.cs` | bytes=26561 |
| 11 | `files.replace-from-staged` | Changed | `docs/engineering/fixtures/M13RetainedMathAccountingConsumer.cs` | bytes=30984 |
| 12 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m13-api-inventory-current-projection-rs605.md` | bytes=2255 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS604/attempt-001.json`
- Summary: run=RS604 attempt=1 lineage=exact
- After SHA-256: `38fd16240bf6d010a320470278d9f90264639fb20b44e61d92e5eb6a3c7e30fa`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C01 state=done
- After SHA-256: `3a8c15f021d694fb07df65a0452e7f225529db3514653963b1e0af4191197545`

## 3. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02 state=in-progress
- After SHA-256: `3a8c15f021d694fb07df65a0452e7f225529db3514653963b1e0af4191197545`

## 4. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02-T1 state=in-progress
- After SHA-256: `3a8c15f021d694fb07df65a0452e7f225529db3514653963b1e0af4191197545`

## 5. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02-T1-R state=done
- After SHA-256: `3a8c15f021d694fb07df65a0452e7f225529db3514653963b1e0af4191197545`

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02-T1-G state=in-progress
- After SHA-256: `3a8c15f021d694fb07df65a0452e7f225529db3514653963b1e0af4191197545`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02-T1-V state=not-ready
- After SHA-256: `3a8c15f021d694fb07df65a0452e7f225529db3514653963b1e0af4191197545`

## 8. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version

## 9. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/workflow/manifest.json`
- Summary: pointer=/guidanceVersion

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ProbeM12NuGetMetadataProvider.cs`
- Summary: bytes=26561
- Before SHA-256: `b817e15b23949a96c50104af89fc4249173150134b30ad26e912b63f8bed741e`
- After SHA-256: `83f79d262d36bf23aeb853302db3b8cc80f8984886eb9879373d9fea16354abc`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/fixtures/M13RetainedMathAccountingConsumer.cs`
- Summary: bytes=30984
- Before SHA-256: `c4ede0f1dbe7b7e8a4b6defb3e568a6fe92c8e9cc3c3c39c943e12eca5854694`
- After SHA-256: `894cfc95537997ee8ccb2d8bd6caaf7576196f677bef9ac22b8567f954e74100`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m13-api-inventory-current-projection-rs605.md`
- Summary: bytes=2255
- After SHA-256: `856bc794446369c92cda6208a685545059764e06913543ec180318eabd5dcdc6`

