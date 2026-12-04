# RS603 Attempt 001 Payload Operations

- Operations: 12
- Changed: 3
- No change: 0
- Verified: 9
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS602/attempt-001.json` | run=RS602 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C01 state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02 state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1 state=in-progress |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-R state=done |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-G state=in-progress |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-V state=not-ready |
| 8 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 9 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 10 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12NuGetMetadataProvider.cs` | bytes=25404 |
| 11 | `files.replace-from-staged` | Changed | `docs/engineering/fixtures/M13FixtureInventoryProjection.cs` | bytes=12372 |
| 12 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m13-api-inventory-fixture-qualification-rs603.md` | bytes=2214 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS602/attempt-001.json`
- Summary: run=RS602 attempt=1 lineage=exact
- After SHA-256: `21f358dabe3d7087dc25f1ee33cb1d09ac2d7b0486c8ded3e6e0eb3235016ecf`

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
- Summary: bytes=25404
- Before SHA-256: `19bbd12f22c0f760ab2f4db1dd157a1a2358a5d67253d435ea89584d1a98de39`
- After SHA-256: `b817e15b23949a96c50104af89fc4249173150134b30ad26e912b63f8bed741e`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/fixtures/M13FixtureInventoryProjection.cs`
- Summary: bytes=12372
- After SHA-256: `fd107264ce41f2325a1cbba6992d6c3e89bfca98a607db12fa864dde96d5ee39`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m13-api-inventory-fixture-qualification-rs603.md`
- Summary: bytes=2214
- After SHA-256: `c164212873b28f44da38b5849df5c484676bcbb533478294f1cf998551a72d20`

